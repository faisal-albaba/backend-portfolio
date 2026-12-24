## Part 0

### 1. Changes needed for `Preparing` in a fixed step-column design (`AcceptedAtUtc`, `PickedUpAtUtc`, `DeliveredAtUtc`, `EndedAtUtc`)

- **Database / Entity columns:** Add a new nullable `datetime2(0)` column `PreparingAtUtc` to `[Order]` and create a new migration.
- **Code:** Update `enOrderStatus` with `Preparing`, update status-transition checks to set `order.PreparingAtUtc = DateTime.UtcNow` when transitioning from `Accepted` to `Preparing`, and add `PreparingAtUtc` to `OrderDetailsDto` and `OrderSummaryDto` mappings.
- **Queries:** Update every timeline projection, admin report, or SQL query that reconstructs order steps to select `PreparingAtUtc` alongside `AcceptedAtUtc`, `PickedUpAtUtc`, and `DeliveredAtUtc`.

### 2. Changes needed in an `OrderStatusHistory` design

- Add `Preparing = 7` to `enOrderStatus`.
- Update the allowed transitions map in `OrderStatusRules` (`Accepted -> Preparing` or `Declined`, `Preparing -> OutForDelivery` or `Declined`).
- No table change, no new columns, no migration, and no change to history queries: `OrderStatusHistory` already records `(OldStatus, NewStatus, ChangedAtUtc, Reason)` for every step.

### 3. Cost of adding one more step (one sentence each)

- **Fixed columns:** Every new order status forces an `ALTER TABLE` schema migration, entity/DTO changes, and updates to every write and read query that enumerates step columns.
- **History table (`OrderStatusHistory`):** Adding a new step only adds one enum value and updates the transition rules dictionary, with zero schema changes and full auditability of every transition and reason.

---

## Part 1

The database held no live orders yet when `AddOrderStatusHistory` ran, so dropping the old columns lost nothing. On a live database where the old `OrderStatusHistory` table still held `OrderID`, `Status` (`nvarchar(20)`), `Time` (`datetime2`), and `Notes` (`nvarchar(max)`), you add the new columns first (`ChangedAtUtc`, `Reason`, `OldStatus`, `NewStatus`), copy valid historical data before dropping `Time`, `Notes`, and `Status`, and never invent forbidden transitions:

### Migrating `Time` and `Notes` before dropping old columns

```sql
UPDATE h
SET h.ChangedAtUtc = CAST(h.[Time] AS datetime2(0)),
    h.Reason       = LEFT(h.Notes, 200),
    h.NewStatus    = CASE h.[Status]
                         WHEN N'Pending'        THEN 1
                         WHEN N'Accepted'       THEN 2
                         WHEN N'OutForDelivery' THEN 3
                         WHEN N'Delivered'      THEN 4
                         WHEN N'Declined'       THEN 5
                         WHEN N'Cancelled'      THEN 6
                     END
FROM [OrderStatusHistory] AS h
WHERE h.[Time] IS NOT NULL;
```

- **Notes longer than 200 characters:** `Reason` is `nvarchar(200)`, so `LEFT(h.Notes, 200)` truncates any longer legacy note to 200 characters (preserving the prefix without failing the update with string-truncation error 2628).
- **Valid transitions only:** Only real transitions along `Pending (1) -> Accepted (2) -> OutForDelivery (3) -> Delivered (4)` (and `Declined (5)` / `Cancelled (6)`) exist; `Pending` orders have no history row yet, and final-to-final moves like `Declined -> Declined` are never written.
- Then `AddOrderStatusHistory` renames `OrderID` to `CustomerOrderId` and drops `Time`, `Notes`, and `Status`.

---

## Part 2

### `OrderCode` type

The column type is `nvarchar(12)`, storing exactly 12 numeric digits (e.g., `261234540000`) read by customers on the phone. It is `nvarchar(12)` instead of `int` because:
- Every code starts with the 4-digit year-month (`2612...`), so a 12-digit number (~261 billion) exceeds the 32-bit `int` maximum (`2,147,483,647`).
- An order code is an identifier, not a quantity — no arithmetic is ever done on it.

### Where the counter's next value comes from

The counter does not come from scanning `OrderCode`. The middle 5 digits are random on purpose, so `MAX(OrderCode)` or `RIGHT(OrderCode, 3)` after sorting by time breaks when two concurrent orders generate codes or when the 3-digit counter wraps around (`999 -> 000`).

Instead, `OrderCodeCounter` holds one row per `YearMonth` (`nvarchar(6)` PK) with `NextCounter` (`int`, `0`–`999`). Inside `PlaceOrder`, the service computes `YearMonth` (`yyMM`), builds `YearMonth + 5 random digits + NextCounter:D3`, and increments `NextCounter = (NextCounter + 1) % 1000`, saving the order and counter in the same transaction. (Under high concurrency, locking that single counter row with `UPDLOCK, HOLDLOCK` avoids table-wide locks on `[Order]`.)

---

## Part 3

A team keeps one route style (`/v1/{Controller}/{Action}`) so every endpoint looks and behaves the same, even when REST-style routing is also common. Consistency lets a teammate add the next endpoint without guessing route shapes, parameter binding, or error responses.

---

## Part 4

### All-or-nothing checkout

`OrderService.PlaceOrder` calls `SaveChangesAsync()` twice — first to insert the `Order` and get its generated `Id`, and second to insert `OrderLine`s, `OrderProductOption`s, decrement `Product.StockQuantity`, and empty the cart (`CartLine`, `CartLineOption`, `Cart.StoreId = null`). What makes both saves commit or roll back atomically is the explicit database transaction wrapping both calls in [OrderService.cs](file:///home/faisal/Desktop/backend-portfolio/OnMyWay.Service/OrderService.cs#L145-L216):

```csharp
using (var transaction = await _context.Database.BeginTransactionAsync())
{
    try
    {
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        // create OrderLines, OrderProductOptions, lower StockQuantity, empty Cart
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
    }
    catch
    {
        await transaction.RollbackAsync();
        throw;
    }
}
```

If either `SaveChangesAsync()` fails (for example, `CK_Product_StockQuantity` rejects a negative stock count), `RollbackAsync()` undoes the inserted `Order` and every partial change together.

---

## Part 8

Serilog writes one structured line per request to the console and to a daily file (`logs/onmyway-.log`).

Calling `GET /v1/Stores/GetStores` (`200`) and then requesting a missing store menu (`GET /v1/Stores/GetMenu?storeId=999`, `404`) writes these lines to `OnMyWay.Api/logs/OnMyWay-20261224.log`:

```
2026-12-24 13:32:36.285 +03:00 [INF] HTTP GET /v1/Stores/GetStores responded 200 in 2305.8672 ms
...
2026-12-24 13:32:36.679 +03:00 [WRN] AppException: Store 999 was not found.
OnMyWay.Service.Exceptions.NotFoundException: Store 999 was not found.
   at OnMyWay.Service.StoreService.GetMenu(Int32 storeId) in /home/faisal/Desktop/backend-portfolio/OnMyWay.Service/StoreService.cs:line 259
...
2026-12-24 13:32:36.795 +03:00 [INF] HTTP GET /v1/Stores/GetMenu responded 404 in 494.1904 ms
```

The `ExceptionMiddleware` warning records *why* the request failed (`NotFoundException`); Serilog's request summary records the method, path, HTTP status code, and elapsed milliseconds.

A log line keeps named fields (like `{Elapsed}`, `{StatusCode}`, `{RequestPath}`) so each value stays searchable and structured — you can filter by status code, sort by duration, or group by endpoint without parsing free text.

---

## Part 9

### Check 1 — Order totals match lines, options, and delivery fee (0 rows)

```sql
WITH OptionTotals AS (
    SELECT ol.OrderID,
           SUM(opo.PriceSnapshot * ol.Quantity) AS OptionsSum
    FROM [OrderLine] ol
    INNER JOIN [OrderProductOption] opo ON opo.OrderLineID = ol.Id
    GROUP BY ol.OrderID
),
LineTotals AS (
    SELECT ol.OrderID,
           SUM(ol.PriceSnapshot * ol.Quantity) AS LinesSum
    FROM [OrderLine] ol
    GROUP BY ol.OrderID
)
SELECT o.Id, o.ItemsTotal, o.DeliveryFee, o.Total
FROM [Order] o
INNER JOIN LineTotals lt ON lt.OrderID = o.Id
LEFT JOIN OptionTotals ot ON ot.OrderID = o.Id
WHERE o.ItemsTotal <> lt.LinesSum + ISNULL(ot.OptionsSum, 0)
   OR o.Total <> o.ItemsTotal + o.DeliveryFee;
```

Result on the seeded database: **0 rows**.

### Check 2 — Order status matches latest history row, excluding `Pending` (0 rows)

```sql
WITH LatestHistory AS (
    SELECT CustomerOrderId,
           NewStatus,
           ROW_NUMBER() OVER (
               PARTITION BY CustomerOrderId
               ORDER BY ChangedAtUtc DESC, Id DESC
           ) AS rn
    FROM [OrderStatusHistory]
)
SELECT o.Id, o.OrderStatus, lh.NewStatus AS LatestHistoryStatus
FROM [Order] o
LEFT JOIN LatestHistory lh ON lh.CustomerOrderId = o.Id AND lh.rn = 1
WHERE o.OrderStatus <> 1
  AND (lh.NewStatus IS NULL OR o.OrderStatus <> lh.NewStatus);
```

Result on the seeded database: **0 rows**.

### Seeder log (rows and time per table)

| Table | Rows | Seconds |
|---|---|---|
| `Coordinates` | 35,050 | 12.02s |
| `StoreType` | 3 | 0.10s |
| `Section` | 20 | 0.15s |
| `Store` | 50 | 0.41s |
| `StoreWorkingHours` | 350 | 0.38s |
| `StoreSection` | 500 | 0.45s |
| `Product` | 40,000 | 14.39s |
| `OptionGroup` | 150 | 0.16s |
| `ProductOption` | 532 | 0.24s |
| `ProductAndOptionGroup` | 15,000 | 5.13s |
| `ProductAndProductOption` | 53,550 | 18.94s |
| `Driver` | 200 | 0.24s |
| `User` | 20,000 | 7.14s |
| `UserLocation` | 35,000 | 17.24s |
| `Order` | 300,000 | 28.87s |
| `OrderLine` | 1,012,848 | 41.54s |
| `OrderProductOption` | 452,113 | 14.75s |
| `OrderStatusHistory` | 1,084,249 | 20.16s |
| **Total** | **3,049,615** | **190.11s** |

### Why the slow way was slow, and what made it fast

Inserting 300,000 orders with ~1.01M lines, ~452K options, and ~1.08M history rows through EF Core `AddRange` + `SaveChangesAsync` forces the change tracker to track millions of objects, compute relationship fixups, generate individual SQL `INSERT` statements with `OUTPUT INSERTED.Id` round-trips, and fire `AppSaveChangesInterceptor` across thousands of batches — taking well over 15–30 minutes.

Using `Microsoft.Data.SqlClient.SqlBulkCopy` in 50,000-order batches streams binary tabular data (`DataTable`) directly into SQL Server using `SqlBulkCopyOptions.KeepIdentity | SqlBulkCopyOptions.CheckConstraints` with precomputed deterministic IDs, totals, and timestamps (`CreatedAtUtc`). This bypasses EF change tracking and SQL parsing overhead for the 2.85M order-graph rows while keeping EF Core for the smaller catalog/user tables and interceptor behavior, completing all ~3.05M rows in ~3 minutes.

---

## Part 10

### Store search — SQL proof

Request: `GET /v1/Stores/SearchStores?name=Cedar&page=1&pageSize=20`
Log line: `2026-12-24 13:27:12.349 +03:00 [INF] HTTP GET /v1/Stores/SearchStores responded 200 in 510.5923 ms`

**WHERE** — from `name=Cedar`:
```sql
SELECT COUNT(*)
FROM [Store] AS [s]
WHERE [s].[IsDeleted] = CAST(0 AS bit) AND [s].[Name] LIKE @name_contains ESCAPE N'\'
```

**ORDER BY** + **OFFSET ... FETCH** — from `page=1, pageSize=20` sorted by `Name, Id`:
```sql
SELECT [s1].[Id], [s1].[Name], [s2].[TypeName], [s1].[IsWorking], COALESCE((
    SELECT TOP(1) [s3].[OpensAt]
    FROM [StoreWorkingHours] AS [s3]
    WHERE [s3].[IsDeleted] = CAST(0 AS bit) AND [s1].[Id] = [s3].[StoreID] AND [s3].[DayOfWeek] = @today AND [s3].[IsDeleted] = CAST(0 AS bit)), '00:00:00') AS [OpensAt], COALESCE((
    SELECT TOP(1) [s4].[ClosesAt]
    FROM [StoreWorkingHours] AS [s4]
    WHERE [s4].[IsDeleted] = CAST(0 AS bit) AND [s1].[Id] = [s4].[StoreID] AND [s4].[DayOfWeek] = @today AND [s4].[IsDeleted] = CAST(0 AS bit)), '00:00:00') AS [ClosesAt], [s1].[DeliveryFee]
FROM (
    SELECT [s].[Id], [s].[DeliveryFee], [s].[IsWorking], [s].[Name], [s].[StoreTypeID]
    FROM [Store] AS [s]
    WHERE [s].[IsDeleted] = CAST(0 AS bit) AND [s].[Name] LIKE @name_contains ESCAPE N'\'
    ORDER BY [s].[Name], [s].[Id]
    OFFSET @p ROWS FETCH NEXT @p2 ROWS ONLY
) AS [s1]
INNER JOIN (
    SELECT [s0].[Id], [s0].[TypeName]
    FROM [StoreType] AS [s0]
    WHERE [s0].[IsDeleted] = CAST(0 AS bit)
) AS [s2] ON [s1].[StoreTypeID] = [s2].[Id]
ORDER BY [s1].[Name], [s1].[Id]
```

---

### Product search — SQL proof

Request (`requests.http` item 16): `GET /v1/Products/SearchProducts?storeId=1&text=Burger&minPrice=10&maxPrice=30&inStockOnly=true&sortBy=price&descending=true&page=1&pageSize=20`
Log line: `2026-12-24 13:27:12.592 +03:00 [INF] HTTP GET /v1/Products/SearchProducts responded 200 in 240.3970 ms`

**WHERE** — from `storeId=1`, `text=Burger`, `minPrice=10`, `maxPrice=30`, `inStockOnly=true`:
```sql
SELECT COUNT(*)
FROM [Product] AS [p]
INNER JOIN (
    SELECT [s].[Id], [s].[StoreID]
    FROM [StoreSection] AS [s]
    WHERE [s].[IsDeleted] = CAST(0 AS bit)
) AS [s0] ON [p].[StoreSectionID] = [s0].[Id]
WHERE [p].[IsDeleted] = CAST(0 AS bit)
  AND [s0].[StoreID] = @storeId_Value
  AND [p].[Name] LIKE @text_contains ESCAPE N'\'
  AND [p].[Price] >= @minPrice_Value
  AND [p].[Price] <= @maxPrice_Value
  AND [p].[IsAvailable] = CAST(1 AS bit)
  AND [p].[StockQuantity] > 0
```

**ORDER BY** + **OFFSET ... FETCH** — from `sortBy=price`, `descending=true`, `page=1`, `pageSize=20`:
```sql
SELECT [s2].[Id] AS [ProductId], [s2].[Name], [s2].[Price], [s2].[StockQuantity], CASE
    WHEN [s2].[IsAvailable] = CAST(0 AS bit) OR [s2].[StockQuantity] = 0 THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END AS [IsSoldOut], [s2].[StoreID] AS [StoreId], [s3].[Name] AS [StoreName], [s5].[Name] AS [MenuSectionName]
FROM (
    SELECT [p].[Id], [p].[IsAvailable], [p].[Name], [p].[Price], [p].[StockQuantity], [s0].[SectionID], [s0].[StoreID]
    FROM [Product] AS [p]
    INNER JOIN (
        SELECT [s].[Id], [s].[SectionID], [s].[StoreID]
        FROM [StoreSection] AS [s]
        WHERE [s].[IsDeleted] = CAST(0 AS bit)
    ) AS [s0] ON [p].[StoreSectionID] = [s0].[Id]
    WHERE [p].[IsDeleted] = CAST(0 AS bit) AND [s0].[StoreID] = @storeId_Value AND [p].[Name] LIKE @text_contains ESCAPE N'\' AND [p].[Price] >= @minPrice_Value AND [p].[Price] <= @maxPrice_Value AND [p].[IsAvailable] = CAST(1 AS bit) AND [p].[StockQuantity] > 0
    ORDER BY [p].[Price] DESC, [p].[Id] DESC
    OFFSET @p ROWS FETCH NEXT @p5 ROWS ONLY
) AS [s2]
INNER JOIN (
    SELECT [s1].[Id], [s1].[Name]
    FROM [Store] AS [s1]
    WHERE [s1].[IsDeleted] = CAST(0 AS bit)
) AS [s3] ON [s2].[StoreID] = [s3].[Id]
INNER JOIN (
    SELECT [s4].[Id], [s4].[Name]
    FROM [Section] AS [s4]
    WHERE [s4].[IsDeleted] = CAST(0 AS bit)
) AS [s5] ON [s2].[SectionID] = [s5].[Id]
ORDER BY [s2].[Price] DESC, [s2].[Id] DESC
```

The filtering (`WHERE`), sorting (`ORDER BY [p].[Price] DESC, [p].[Id] DESC`), and paging (`OFFSET ... FETCH`) all run inside SQL Server. Only the requested page of rows returns to the API.

---

## Part 11

### Store dashboard — SQL proof

Request: `GET /v1/Stores/GetDashboard?storeId=1`
Log line (warm call): `2026-12-24 13:32:37.698 +03:00 [INF] HTTP GET /v1/Stores/GetDashboard responded 200 in 350.6406 ms` (first cold call: `975.2212 ms`)

**Query 1 — Today's count & revenue, and 30-day average (`GroupBy(o => 1)`):**

```sql
SELECT TOP(1) COUNT(CASE
    WHEN [o0].[OrderPlacedAtUtc] >= @todayStartUtc THEN 1
END) AS [TodayOrderCount], COALESCE(SUM(CASE
    WHEN [o0].[OrderPlacedAtUtc] >= @todayStartUtc THEN [o0].[Total]
    ELSE 0.0
END), 0.0) AS [TodayRevenue], AVG([o0].[Total]) AS [AverageOrderValue]
FROM (
    SELECT [o].[OrderPlacedAtUtc], [o].[Total], 1 AS [Key]
    FROM [Order] AS [o]
    WHERE [o].[IsDeleted] = CAST(0 AS bit)
      AND [o].[StoreID] = @storeId
      AND [o].[OrderPlacedAtUtc] >= @thirtyDaysStartUtc
      AND [o].[OrderPlacedAtUtc] < @todayEndUtc
      AND [o].[OrderStatus] NOT IN (CAST(5 AS tinyint), CAST(6 AS tinyint))
) AS [o0]
GROUP BY [o0].[Key]
```

**Query 2 — Top 5 products by quantity in the last 30 days:**

```sql
SELECT TOP(@p) [o].[ProductName], COALESCE(SUM([o].[Quantity]), 0) AS [Quantity]
FROM [OrderLine] AS [o]
INNER JOIN (
    SELECT [o0].[Id], [o0].[OrderPlacedAtUtc], [o0].[OrderStatus], [o0].[StoreID]
    FROM [Order] AS [o0]
    WHERE [o0].[IsDeleted] = CAST(0 AS bit)
) AS [o1] ON [o].[OrderID] = [o1].[Id]
WHERE [o].[IsDeleted] = CAST(0 AS bit)
  AND [o1].[StoreID] = @storeId
  AND [o1].[OrderPlacedAtUtc] >= @thirtyDaysStartUtc
  AND [o1].[OrderPlacedAtUtc] < @todayEndUtc
  AND [o1].[OrderStatus] NOT IN (CAST(5 AS tinyint), CAST(6 AS tinyint))
GROUP BY [o].[ProductName]
ORDER BY COALESCE(SUM([o].[Quantity]), 0) DESC
```

**Query 3 — Active orders per active status:**

```sql
SELECT [o].[OrderStatus] AS [Status], COUNT(*) AS [Count]
FROM [Order] AS [o]
WHERE [o].[IsDeleted] = CAST(0 AS bit)
  AND [o].[StoreID] = @storeId
  AND [o].[OrderStatus] IN (CAST(1 AS tinyint), CAST(2 AS tinyint), CAST(7 AS tinyint), CAST(3 AS tinyint))
GROUP BY [o].[OrderStatus]
```

### Before vs. After Index (`IX_Order_StoreID_OrderPlacedAtUtc`)

Measured on `Order` (`300,000` rows) for Query 1 using `SET STATISTICS IO ON` and `SET STATISTICS TIME ON` (`StoreID = 1`, 30-day window):

| Plan | `Order` logical reads | SQL Server elapsed time | Wall time |
|---|---|---|---|
| **Before (`PK_Order` clustered scan)** | `5,193` | `71 ms` | `163 ms` |
| **After (`IX_Order_StoreID_OrderPlacedAtUtc`)** | `1,562` | `2 ms` | `10 ms` |

**Index column order:** `StoreID` first (equality filter `o.StoreID = @storeId`), then `OrderPlacedAtUtc` second (range filter `@thirtyDaysStartUtc <= o.OrderPlacedAtUtc < @todayEndUtc`). Putting the equality column before the range column lets SQL Server seek directly to one store's recent slice of orders instead of scanning all 300,000 rows (`5,193` pages down to `1,562` pages with key lookups for `IsDeleted`, `OrderStatus`, and `Total`).
