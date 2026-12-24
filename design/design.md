## Tables

```mermaid
erDiagram
    StoreType {
        int Id PK
        nvarchar(50) TypeName
    }
    Section {
        int Id PK
        nvarchar(50) Name
    }
    OptionGroup {
        int Id PK
        nvarchar(50) Name
    }
    ProductOption {
        int Id PK
        nvarchar(50) Name
    }
    Driver {
        int Id PK
        nvarchar(50) Name
        varchar(20) Phone UK
    }
    User {
        int Id PK
        varchar(20) PhoneNumber UK
        nvarchar(50) FirstName
        nvarchar(50) LastName
        tinyint Gender
    }
    Coordinates {
        int Id PK
        decimal Longitude
        decimal Latitude
        bit IsDeleted
    }
    Store {
        int Id PK
        nvarchar(50) Name
        bit IsWorking
        decimal DeliveryFee
        int CoordinatesId FK
        int StoreTypeId FK
    }
    UserLocation {
        int Id PK
        nvarchar(50) LocationName
        nvarchar(255) City
        nvarchar(50) Area
        nvarchar(100) Street
        nvarchar(10) BuildingNo
        nvarchar(10) Floor
        int CoordinatesId FK
        int UserId FK
        nvarchar(max) Notes
    }
    StoreWorkingHours {
        int Id PK
        int StoreId FK
        tinyint DayOfWeek
        time(0) OpensAt
        time(0) ClosesAt
    }
    StoreScheduleOverride {
        int Id PK
        int StoreId FK
        datetime2(0) DateUtc
        bit IsClosed
        time(0) OpensAt
        time(0) ClosesAt
        nvarchar(100) Name
        datetime2(0) StartRangeUtc
        datetime2(0) EndRangeUtc
    }
    StoreDeliveryZone {
        int Id PK
        int StoreId FK
        nvarchar(100) ZoneName
        decimal DeliveryFees
    }
    StoreSection {
        int Id PK
        int StoreId FK
        int SectionId FK
        int DisplayOrder
        bit IsDeleted
        datetime2(0) DeletedAtUtc
    }
    Product {
        int Id PK
        int StoreSectionId FK
        nvarchar(50) Name
        decimal Price
        bit IsAvailable
        bit IsDeleted
        datetime2(0) DeletedAtUtc
    }
    ProductAndOptionGroup {
        int Id PK
        int OptionGroupId FK
        int ProductId FK
        tinyint MinQty
        tinyint MaxQty
        bit IsRequired
        bit IsDeleted
        datetime2(0) DeletedAtUtc
    }
    ProductAndProductOption {
        int Id PK
        int ProductOptionId FK
        int ProductId FK
        int OptionGroupId FK
        decimal Price
        bit IsDeleted
        datetime2(0) DeletedAtUtc
    }
    Cart {
        int Id PK
        int CustomerId FK, UK
        int StoreId FK
        bit IsDeleted
        datetime2(0) DeletedAtUtc
    }
    CartLine {
        int Id PK
        int CartId FK
        int ProductId FK
        int Quantity
        nvarchar(200) Note
        bit IsDeleted
        datetime2(0) DeletedAtUtc
    }
    CartLineOption {
        int Id PK
        int CartLineId FK
        int ProductOptionId FK
        bit IsDeleted
        datetime2(0) DeletedAtUtc
    }
    Order {
        int Id PK
        tinyint PaymentMethod
        int StoreId FK
        int UserId FK
        int DriverId FK
        int LocationId FK
        datetime2(0) OrderPlacedAtUtc
        tinyint OrderStatus
        decimal DeliveryFee
        nvarchar(200) Note
    }
    OrderLine {
        int Id PK
        int ProductId FK
        decimal PriceSnapshot
        int OrderId FK
        int Quantity
        nvarchar(max) Notes
    }
    OrderProductOption {
        int Id PK
        int OrderLineId FK
        int ProductOptionId FK
        decimal PriceSnapshot
    }
    OrderStatusHistory {
        int Id PK
        int OrderId FK
        tinyint OldStatus
        tinyint NewStatus
        datetime2(0) ChangedAtUtc
        nvarchar(200) Reason
    }

    Coordinates ||--o{ Store : "locates"
    StoreType ||--o{ Store : "categorizes"
    Coordinates ||--o{ UserLocation : "pins"
    User ||--o{ UserLocation : "owns"
    Store ||--o{ StoreWorkingHours : "has"
    Store ||--o{ StoreScheduleOverride : "has"
    Store ||--o{ StoreDeliveryZone : "has"
    Store ||--o{ StoreSection : "has"
    Section ||--o{ StoreSection : "defines"
    StoreSection ||--o{ Product : "contains"
    OptionGroup ||--o{ ProductAndOptionGroup : "grouped_in"
    Product ||--o{ ProductAndOptionGroup : "configures"
    ProductOption ||--o{ ProductAndProductOption : "linked_in"
    Product ||--o{ ProductAndProductOption : "offers"
    OptionGroup ||--o{ ProductAndProductOption : "organizes"
    User ||--o| Cart : "has"
    Store |o--o{ Cart : "holds"
    Cart ||--o{ CartLine : "contains"
    Product ||--o{ CartLine : "added_to"
    CartLine ||--o{ CartLineOption : "includes"
    ProductOption ||--o{ CartLineOption : "chosen_in"
    Store ||--o{ Order : "receives"
    User ||--o{ Order : "places"
    Driver |o--o{ Order : "delivers"
    UserLocation |o--o{ Order : "delivers_to"
    Product ||--o{ OrderLine : "ordered_in"
    Order ||--o{ OrderLine : "contains"
    OrderLine ||--o{ OrderProductOption : "includes"
    ProductOption ||--o{ OrderProductOption : "chosen_in"
    Order ||--o{ OrderStatusHistory : "tracks"
```

---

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
  - **Order table with `IsCart = 1`:** Store carts in `[Order]` and distinguish them with a flag.
  - **Dedicated cart tables (`Cart`, `CartLine`, `CartLineOption`):** Keep active carts separate from placed orders with no price snapshots in the cart.
- **My choice:** Store the cart in the **database** using dedicated tables (`Cart`, `CartLine`, and `CartLineOption`). Sentence from the story: *"My cart remembers. I close the app. An hour later, I open the app on my other phone. My cart is still there, with the same three lines."*
- **Why:** Because `Cart` belongs to `CustomerId` in the database, signing in on another phone shows the exact same cart, and because `CartLine`/`CartLineOption` hold no prices, `GetCart` always reads live menu prices. When she taps Place order:
  1. A new `Order` row (`OrderStatus = Pending`, `LocationId`, `PaymentMethod`, `OrderPlacedAtUtc`, `DeliveryFee`, `ItemsTotal`, `Total`, `Note`) is created.
  2. Each `CartLine` and `CartLineOption` is copied into a new `OrderLine` and `OrderProductOption` under that `Order`, snapshotting live `ProductName`, `OptionName`, and prices (`PriceSnapshot`).
  3. The `CartLineOption` and `CartLine` rows are soft-deleted (`IsDeleted = 1`, `DeletedAtUtc`), and `Cart.StoreId` is cleared to `NULL` while keeping the `Cart` row ready for the next store.
- **What it costs:**
  - Every cart read and write hits the database instead of local device memory.
  - Maintaining separate `Cart`/`CartLine`/`CartLineOption` tables adds three tables and requires copying rows from cart tables into order tables at checkout, though it keeps `Order` clean without an `IsCart` flag or dummy checkout fields.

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
  - Running a real `DELETE FROM dbo.[Product] WHERE Id = 2;` in SQL Server fails because child tables reference `Product` with `NO ACTION`:
    > `Msg 547, Level 16, State 0, Line 1: The DELETE statement conflicted with the REFERENCE constraint "FK_ProductAndOptionGroup_Product". The conflict occurred in database "MiniMyThings", table "dbo.ProductAndOptionGroup", column 'ProductId'.` (And once options are removed or absent, `FK_OrderLine_Product` blocks it the same way.)
  - Sarah's second order still shows Chicken Sandwich (`3.750`) because the `Product` row stays in the table (preserving the foreign key) and `OrderLine` stores `ProductName` and `PriceSnapshot`.
  - A **sold-out** product has `IsDeleted = 0` with `IsAvailable = 0` or `StockQuantity = 0` (stays visible on the menu, cannot be ordered); a **removed** product has `IsDeleted = 1` (hidden from all menus and searches).
- **What it costs:**
  - Deleted rows remain on disk and in indexes forever unless archived.
  - Every catalog query needs a filter (`!IsDeleted` via EF Core global query filter), while historical order queries must remember `IgnoreQueryFilters()` so deleted products don't hide old order lines.
