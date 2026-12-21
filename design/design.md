## Decisions

### Decision 1: How codes are stored

- **The question:** How should codes and statuses (order status, payment method, gender, day of week, store type) be stored in the database?
- **The ways I considered:**
  - **Way A (Enums only):** Store codes as `tinyint` in SQL Server and keep the names in C# `enum` types.
  - **Way B (Enum + code table):** Keep a SQL lookup table for each code with a foreign key, alongside the C# `enum`.
- **My choice:** **Way A (Enums only)** for fixed codes (`enOrderStatus`, `enPaymentMethod`, `enGender`, `enDayOfWeek`), and a table (`StoreType`) for business categories that can grow.
- **Why:** Statuses, payment methods, genders, and days of the week rarely change and are tied directly to application logic (`OrderStatusRules`). Keeping them as `tinyint` avoids extra lookup tables and joins on every order query, while `StoreType` stays in a table so new store types can be added as data.
- **What it costs:**
  - Raw SQL queries on `[Order]` or `[User]` show numbers (`1`, `2`, `4`) instead of human-readable labels unless decoded in a report or `CASE` expression.
  - Adding a new status or payment method requires a code deployment rather than inserting a row.

---

### Decision 2: Where the cart lives, and what happens at checkout

- **The question:** Where is Sarah's cart kept (on her phone or in the database), which tables hold it, and what happens step by step when she places an order?
- **The ways I considered:**
  - **Client/phone only:** Store cart items locally on the device.
  - **Database (`Order` with `IsCart = 1`):** Store the cart in `Order`, `OrderLine`, and `OrderProductOption` (later moved to `Cart`, `CartLine`, and `CartLineOption` in Part C).
- **My choice:** Store the cart in the **database** (`Order` with `IsCart = 1`, `OrderLine`, and `OrderProductOption`). Sentence from the story: *"My cart remembers. I close the app. An hour later, I open the app on my other phone. My cart is still there, with the same three lines."*
- **Why:** Because the cart lives in the database under Sarah's `UserId`, signing in on a second phone shows the exact same cart. When she taps Place order:
  1. The cart row (`IsCart = 1`) stays in `Order`, and a **new** `Order` row (`IsCart = 0`, `OrderStatus = Pending`, `OrderCode`, `LocationId`, `PaymentMethod`, `OrderPlacedAt`, `ItemsTotal`, `DeliveryFee`, `Total`, `Note`) is created.
  2. Each cart `OrderLine` and `OrderProductOption` is copied to a new `OrderLine` and `OrderProductOption` under the new `Order`, snapshotting current prices and names (`ProductName`, `PriceSnapshot`, `OptionName`).
  3. The cart's `OrderLine` and `OrderProductOption` rows are soft-deleted (`IsDeleted = 1`, `DeletedAtUtc`), leaving the empty cart row ready for the next store.
- **What it costs:**
  - Every cart read and add hits the database instead of local device memory.
  - Sharing `[Order]` for both carts and placed orders requires filtering `IsCart` everywhere and keeping dummy/nullable checkout columns (`OrderPlacedAt`, `LocationID`) on cart rows until carts move to their own tables.

---

### Decision 3: What the order keeps

- **The question:** Which values does an order keep a snapshot of at checkout time (with table and column), and when a menu price changes later (`5.000` vs `4.500`), is that one fact stored twice or two different facts under *"Each fact lives in one place"*?
- **The ways I considered:**
  - **Live references only:** Read product/option names, prices, and fees from `Product`, `ProductOption`, `ProductAndProductOption`, and `Store` every time an order is viewed.
  - **Checkout snapshots:** Copy historical values onto the order tables when the order is placed.
- **My choice:** **Snapshot at checkout** across:
  - `Order.ItemsTotal`, `Order.DeliveryFee`, `Order.Total`, `Order.OrderPlacedAt`, `Order.OrderCode`
  - `OrderLine.ProductName`, `OrderLine.PriceSnapshot`
  - `OrderProductOption.OptionName`, `OrderProductOption.PriceSnapshot`
- **Why:** Menu prices (`5.000` vs `4.500`), option names, and delivery fees change over time, and products can be deleted. Those are **two different facts**, not one fact stored twice: `Product.Price` (`5.000`) is today's catalog price, while `OrderLine.PriceSnapshot` (`4.500`) is the historical price Sarah paid on that order.
- **What it costs:**
  - Extra columns and storage on `Order`, `OrderLine`, and `OrderProductOption`.
  - Checkout must query and copy every live price, name, and fee inside one transaction rather than relying on foreign-key joins alone.

---

### Decision 4: When a store removes a product

- **The question:** When Grill House takes Chicken Sandwich off its menu forever, what does your design do to the product's row, how does Sarah's second order still show it, and how does your design tell a sold-out product from one taken off the menu?
- **The ways I considered:**
  - **Hard `DELETE`:** Physically delete the row from `Product` when a store removes it.
  - **Soft delete (`IsDeleted` + `DeletedAtUtc`):** Keep the row in `Product`, mark `IsDeleted = 1` with `DeletedAtUtc`, and hide it from menus and searches.
- **My choice:** **Soft delete** (`IsDeleted = 1`, `DeletedAtUtc` set in UTC) on `Product` (separate from `IsAvailable` / `StockQuantity` for sold-out items).
  - Running a real `DELETE` on Chicken Sandwich in SQL Server fails because `OrderLine` references `Product`:
    > *[Run `USE MiniMyThings; DELETE FROM dbo.[Product] WHERE ID = 2;` in SSMS after Fix 11 and paste SQL Server's exact `Msg 547` foreign-key error line here.]*
  - Sarah's second order still shows Chicken Sandwich (`3.750`) because the `Product` row stays in the table (preserving the foreign key) and `OrderLine` stores `ProductName` and `PriceSnapshot`.
  - A **sold-out** product has `IsDeleted = 0` with `IsAvailable = 0` or `StockQuantity = 0` (stays visible on the menu, cannot be ordered); a **removed** product has `IsDeleted = 1` (hidden from all menus and searches).
- **What it costs:**
  - Deleted rows remain on disk and in indexes forever unless archived.
  - Every catalog query needs a filter (`!IsDeleted` via EF Core global query filter), while historical order queries must remember `IgnoreQueryFilters()` so deleted products don't hide old order lines.
