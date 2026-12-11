## Part 1

The database holds no orders yet, so dropping the old time columns loses nothing. On a live database, each old time column must first be copied into `OrderStatusHistory` rows before the columns are dropped.

### INSERT … SELECT for AcceptedAtUtc

```sql
INSERT INTO OrderStatusHistory (CustomerOrderId, OldStatus, NewStatus, ChangedAtUtc, Reason)
SELECT Id, 1, 2, AcceptedAtUtc, NULL
FROM [Order]
WHERE AcceptedAtUtc IS NOT NULL;
```

OldStatus: `Pending` (1), NewStatus: `Accepted` (2).

### INSERT … SELECT for PickedUpAtUtc

```sql
INSERT INTO OrderStatusHistory (CustomerOrderId, OldStatus, NewStatus, ChangedAtUtc, Reason)
SELECT Id, 2, 3, PickedUpAtUtc, NULL
FROM [Order]
WHERE PickedUpAtUtc IS NOT NULL;
```

OldStatus: `Accepted` (2), NewStatus: `OutForDelivery` (3). `Preparing` did not exist before, so this step skips it.

### INSERT … SELECT for DeliveredAtUtc

```sql
INSERT INTO OrderStatusHistory (CustomerOrderId, OldStatus, NewStatus, ChangedAtUtc, Reason)
SELECT Id, 3, 4, DeliveredAtUtc, NULL
FROM [Order]
WHERE DeliveredAtUtc IS NOT NULL;
```

OldStatus: `OutForDelivery` (3), NewStatus: `Delivered` (4).

### INSERT … SELECT for EndedAtUtc

```sql
INSERT INTO OrderStatusHistory (CustomerOrderId, OldStatus, NewStatus, ChangedAtUtc, Reason)
SELECT Id,
       CASE WHEN OrderStatus = 5 THEN 5 ELSE 2 END,
       CASE WHEN OrderStatus = 5 THEN 5 ELSE 6 END,
       EndedAtUtc, EndReason
FROM [Order]
WHERE EndedAtUtc IS NOT NULL;
```

OldStatus: depends on the current status of the order. NewStatus: `Declined` (5) or `Cancelled` (6). `Reason` is `EndReason`.

## Part 2

### OrderCode type

The column type is `nvarchar(12)`, exactly 12 digits. A code is digits only, read by customers on the phone. The type is `nvarchar(12)` instead of an integer because:
- Leading zeros matter (`...001`, `...002`) — an integer would drop them.
- A code is an identifier, not a quantity — no arithmetic is done on it.

### Where the counter's next value comes from

The counter does not come from scanning `OrderCode`. The middle 5 digits are random on purpose, so `MAX(OrderCode)` or `RIGHT(OrderCode, 3)` after sorting by time would break: two concurrent orders could read the same "last" counter and generate duplicate codes, and the unique index would reject one. Counter wrap-around (`999 → 000`) also breaks time-sorted approaches.

Instead, a separate table `OrderCodeCounter` holds the next counter value per month:

| Column | Type | Meaning |
|---|---|---|
| `YearMonth` | `nvarchar(6)` PK | e.g., `2607` for July 2026 |
| `NextCounter` | `int` | the next counter value to issue, 0–999 |

When placing an order, inside the checkout transaction:
1. Compute `YearMonth` from `PlacedAtUtc` (`2607`).
2. Read or insert the row for that month, lock it (`UPDLOCK, HOLDLOCK`).
3. Build the code: `YearMonth` + `5 random digits` + `NextCounter.ToString("D3")`.
4. Increment `NextCounter = (NextCounter + 1) % 1000`.
5. Save the order and the counter together — all or nothing.

This keeps the counter reliable across random middle digits and counter wrap-around, without locking the whole `Order` table.

## Part 3

A team keeps one style so every endpoint looks and behaves the same, even when another style like REST is common. Consistency lets a new teammate add the next endpoint without guessing parameter names, verb usage, or error shapes.

## Part 4

### All-or-nothing checkout

```csharp
await _context.SaveChangesAsync();
```

EF Core wraps `SaveChangesAsync` in a single transaction: every write — the order, its lines and options, the stock decrements, the cart soft-deletes, and the counter increment — either all commit together, or SQL Server rolls back all of them if any write fails.

## Part 8

Serilog writes one line per request to the console and to a daily log file (`logs/OnMyWay-.log`).

After calling three endpoints, the console and the newest log file both show lines like:

```
HTTP GET /v1/Stores/GetStores responded 200 in 12.3456 ms
```

Asking for the menu of a store that does not exist (`GET /v1/Stores/999/menu`) produces:

```
warn: OnMyWay.Api.Middleware.ExceptionMiddleware[0]
      Store 999 was not found.
info: Microsoft.AspNetCore.Hosting.Diagnostics[2]
      HTTP GET /v1/Stores/999/menu responded 404 in 4.5678 ms
```

The middleware's warning explains *why* the error happened; Serilog's request line records *what* happened with the status code and duration.

A log line keeps named fields (like `{Elapsed}`, `{StatusCode}`, `{RequestPath}`) so each value stays searchable and structured — you can filter by status code, sort by duration, or group by endpoint without parsing free text.


## Part 10

### Store search — SQL proof

Request: `GET /Stores/SearchStores?name=grill&page=1&pageSize=20`
Log line: `HTTP GET /Stores/SearchStores responded 200 in 77.1486 ms`

**WHERE** — from `name=grill`:
```sql
SELECT COUNT(*)
FROM [Store] AS [s]
WHERE [s].[IsDeleted] = CAST(0 AS bit) AND [s].[Name] LIKE @name_contains ESCAPE N'\'
```

**OFFSET ... FETCH** — from `page=1, pageSize=20`:
```sql
SELECT [s1].[Id], [s1].[Name], [s2].[TypeName], [s1].[IsWorking]
FROM (
    SELECT [s].[Id], [s].[IsWorking], [s].[Name], [s].[StoreTypeID]
    FROM [Store] AS [s]
    WHERE [s].[IsDeleted] = CAST(0 AS bit) AND [s].[Name] LIKE @name_contains ESCAPE N'\'
    ORDER BY [s].[Name], [s].[Id]
    OFFSET @p ROWS FETCH NEXT @p2 ROWS ONLY
) AS [s1]
INNER JOIN ...
ORDER BY [s1].[Name], [s1].[Id]
```

**ORDER BY** — from sort `name`, then `Id`:
`ORDER BY [s].[Name], [s].[Id]` (inside the inner query) and `ORDER BY [s1].[Name], [s1].[Id]` (outer).

---

### Store details — SQL proof

Request: `GET /Stores/GetStoreDetails?storeId=1`
Log line: `HTTP GET /Stores/GetStoreDetails responded 200 in 656.1369 ms`

```sql
SELECT [s3].[Id], [s3].[Name], ... , [p0].[Name] AS [MenuSectionName]
FROM (
    SELECT TOP(1) [s].[Id], [s].[Name], ...
    FROM [Store] AS [s]
    INNER JOIN (...) AS [s1] ON [s].[StoreTypeID] = [s1].[Id]
    WHERE [s].[IsDeleted] = CAST(0 AS bit) AND [s].[Id] = @storeId AND [s].[IsDeleted] = CAST(0 AS bit)
) AS [s3]
LEFT JOIN (...) AS [s4] ON [s3].[Id] = [s4].[StoreID]
LEFT JOIN (...) AS [p0] ON [s3].[Id] = [p0].[StoreID]
ORDER BY [s3].[Id], [s3].[Id0], [s4].[Id]
```

---

### Product search — SQL proof

Request: `GET /v1/Products/SearchProducts?storeId=1&page=3&pageSize=20&sortBy=price&descending=true`
Log line: `HTTP GET /v1/Products/SearchProducts responded 200 in 84.1085 ms`

**WHERE** — from `storeId=1`:
```sql
SELECT COUNT(*)
FROM [Product] AS [p]
WHERE [p].[IsDeleted] = CAST(0 AS bit) AND [p].[StoreID] = @storeId_Value
```

**ORDER BY** — from `sortBy=price`, `descending=true`:
`ORDER BY [p].[Price] DESC, [p].[Id] DESC`

**OFFSET ... FETCH** — from `page=3, pageSize=20`:
```sql
SELECT [p0].[Id] AS [ProductId], [p0].[Name], ...
FROM (
    SELECT [p].[Id], [p].[Name], ...
    FROM [Product] AS [p]
    WHERE [p].[IsDeleted] = CAST(0 AS bit) AND [p].[StoreID] = @storeId_Value
    ORDER BY [p].[Name], [p].[Id]
    OFFSET @p ROWS FETCH NEXT @p2 ROWS ONLY
) AS [p0]
INNER JOIN ...
ORDER BY [p0].[Name], [p0].[Id]
```

The filtering (`WHERE`), the sorting (`ORDER BY`), and the paging (`OFFSET ... FETCH`) all happen inside SQL Server. The database sends back only the rows of the page — never the full table.

## Part 11

### Store dashboard — SQL proof

Request: `GET /Stores/GetDashboard?storeId=1`
Log line: `HTTP GET /Stores/GetDashboard responded 200 in XXX ms`

**Three queries run against SQL Server:**

**Query 1 — Today's count & revenue, and 30-day average (single scan):**

```sql
SELECT [o].[StoreID],
       COUNT(CASE WHEN [o].[OrderPlacedAt] >= @todayStartUtc THEN 1 END) AS TodayOrderCount,
       SUM(CASE WHEN [o].[OrderPlacedAt] >= @todayStartUtc THEN [o].[Total] ELSE 0 END) AS TodayRevenue,
       AVG([o].[Total]) AS AverageOrderValue
FROM [Order] AS [o]
WHERE [o].[StoreID] = @storeId
  AND [o].[OrderPlacedAt] >= @thirtyDaysStartUtc
  AND [o].[OrderPlacedAt] < @todayEndUtc
  AND [o].[OrderStatus] <> 5
  AND [o].[OrderStatus] <> 6
GROUP BY [o].[StoreID]
```

- `WHERE` — from `storeId` and Amman-today window (`thirtyDaysStartUtc`, `todayEndUtc`)
- The Amman-today window converts Amman midnight-to-midnight to UTC using the +3h offset

**Query 2 — Top 5 products by quantity in last 30 days:**

```sql
SELECT TOP(5) [o0].[ProductName], SUM([o0].[Quantity]) AS Quantity
FROM [OrderLine] AS [o0]
INNER JOIN [Order] AS [o] ON [o0].[OrderID] = [o].[Id]
WHERE [o].[StoreID] = @storeId
  AND [o].[OrderPlacedAt] >= @thirtyDaysStartUtc
  AND [o].[OrderPlacedAt] < @todayEndUtc
  AND [o].[OrderStatus] <> 5
  AND [o].[OrderStatus] <> 6
GROUP BY [o0].[ProductName]
ORDER BY Quantity DESC
```

**Query 3 — Active orders per active status:**

```sql
SELECT [o].[OrderStatus], COUNT(*) AS Count
FROM [Order] AS [o]
WHERE [o].[StoreID] = @storeId
  AND [o].[OrderStatus] IN (1, 2, 7, 3)
GROUP BY [o].[OrderStatus]
```

**Index:** `IX_Order_StoreID_OrderPlacedAt` on `Order(StoreID, OrderPlacedAt)` — added via migration `AddDashboardIndex`. The composite index lets SQL Server seek directly to a store's orders within the time window, avoiding a full table scan of the `Order` table.

The index column order matters: `StoreID` first (equality filter), then `OrderPlacedAt` (range filter). This matches the dashboard's `WHERE StoreID = @storeId AND OrderPlacedAt >= ... AND OrderPlacedAt < ...` pattern.

