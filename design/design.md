## Decisions

### Decision 1: How codes are stored

- **The question:** How codes are stored
- **The ways I considered:**
  - using enum + codes table
  - using enums only
- **My choice:** depends
- **Why:**
  - if I want to use the enum only, then it's not always changing thing, like day of week, no items are added everyday.
  - if I want to use the enum + codes table, then it's a daily, or short term changing item.
- **What it costs:**
  - **enums only:** sql reports is plain numbers, with no details to show the numbers meanings. changing the codes require a new version of the code.
  - **code table with enums:** joins makes performance worse. risk of consistency if one updated without the other.




### Decision 2: Where the cart lives, and what happens at checkout

- **The question:** Where is Sarah's cart stored (on her phone/client or in the database), which tables represent it, and what happens step by step when she places the order?
- **The ways I considered:**
  - phone only, in the database
- **My choice:** Store the active cart in the database using `Order` (with `IsCart = 1`), `OrderLine`, and `OrderProductOption`, and transition it to a placed order at checkout.
- **Why:** because the user can have multiple sign ins, from all his phones, he must see the same data. so if it's stored only in his phone, it won't show in other devices he own.
- **What it costs:**
  - **Where is Sarah's cart kept (and sentence from the story):** Kept in the database (associated with her `UserID` via `Order` where `IsCart = 1`, `OrderLine`, and `OrderProductOption`). Story sentence: *"My cart remembers. I close the app. An hour later, I open the app on my other phone. My cart is still there, with the same three lines."*
  - **Which tables hold the cart:** `Order` (with `IsCart = 1`, `UserID`, `StoreID`, etc.), `OrderLine` (`OrderID`, `ProductID`, `Quantity`, `Notes`, `PriceSnapshot`), and `OrderProductOption` (`OrderLineID`, `ProductOptionID`, `PriceSnapshot`).
  - **What happens when Sarah taps Place order (step by step — rows made, values copied, rows deleted):**
    1. **Rows made / updated:** The `Order` row transitions from cart to order (`IsCart` set from `1` to `0`), with checkout/order details set (`LocationID` for the chosen address, `OrderPlacedAt`, `OrderStatus`, `PaymentMethod`, and order notes if stored on the order/status record), and an `OrderStatus` history entry is recorded (`OrderID`, `OldStatus`, `NewStatus`, `Time`, `Notes`).
    2. **Values copied (snapshotted):** Current prices are captured into `OrderLine.PriceSnapshot` and `OrderProductOption.PriceSnapshot` (referencing `ProductID` and `ProductOptionID`), preserving the prices at order time even if `Product.Price` or `ProductAndProductOption.Price` changes later.
    3. **Rows deleted:** No rows must be deleted.



### Decision 3: What the order keeps

- **The question:** Which values does an order keep a snapshot of at checkout time (along with their table and column), and when a menu price later changes (e.g., 5.000 vs. 4.500), is that one fact stored twice or two different facts according to the *"Facts live once"* rule?
- **The ways I considered:**
  - Snapshotting historical prices/values on the order/order-line/order-option records when the order is placed.
- **My choice:** Snapshot historical prices at checkout time on `OrderLine.PriceSnapshot` and `OrderProductOption.PriceSnapshot` (and keep `OrderPlacedAt` on `Order` for when it was placed).
- **Why:** In Section 10 of the story, prices and menu items can change or disappear later (Classic Burger from 4.500 to 5.000, Chicken Sandwich removed), yet past orders must still show what the customer actually paid and ordered at that time.
- **What it costs:**
  - **Snapshot values (table and column):**
    - `OrderLine.PriceSnapshot` (`decimal(18, 3)`) — product price at the time of the order (linked via `OrderLine.ProductID` and `OrderLine.OrderID`).
    - `OrderProductOption.PriceSnapshot` (`decimal(18, 3)`) — option price at the time of the order (linked via `OrderProductOption.OrderLineID` and `OrderProductOption.ProductOptionID`).
    - `Order.OrderPlacedAt` (`datetime2`) — timestamp when the order was placed.
  - **One fact stored twice vs. two different facts ("Facts live once"):** They are **two different facts** (not the same fact duplicated):
    - Current menu price (`Product.Price` = `5.000`) is the **current catalog price** today.
    - Order snapshot price (`OrderLine.PriceSnapshot` = `4.500`) is a **historical fact** about what was charged on that specific past order.
    - Because historical price paid is a distinct fact from today's menu price, storing `PriceSnapshot` does not violate *"Facts live once"*; it adds extra columns (`PriceSnapshot`) and requires writing/maintaining those snapshot values during order creation rather than reading live catalog prices retroactively.









### Decision 4: How item options and customizations are stored

- **The question:** How are product option groups, selectable options, option price add-ons, customer-selected options on an order line, and removed/discontinued catalog or saved records handled so they don't appear in active ordering while keeping history intact?
- **The ways I considered:**
 adding isdeleted, and deletedat fields to local tables.

- **Why:** In the story, multiple products share an option group (like Grill House's Sauce group on Classic Burger and Chicken Sandwich), option rules constrain selections (Size: 1, Extras: up to 3, Sauce: up to 2), different option combinations create separate lines with snapshotted prices, and discontinued items/options (like a removed Chicken Sandwich) or removed addresses/stores must disappear from new ordering without breaking order history.
- **What it costs:**
  - Requires more tables and joins (`OrderLine` -> `OrderProductOption` -> `ProductAndProductOption` / `ProductOption`), enforces selection/quantity rules (`MinQty`, `MaxQty`, `IsRequired`) at the application/validation layer, and adds `IsDeleted` and `DeletedAt` fields to local tables (`Product (local)`, `StoreSection (local)`, `ProductAndOptionGroup (local)`, `ProductAndProductOption (local)`) while filtering soft-deleted records out of regular ordering queries[cite: 5, 6].