## What today is about

Your project takes real orders today, and then it grows to real size. The day has two halves.

The first half is the life of an order. Stores ask for one more step in an order's life. So every change of status gets its history. Products get a stock count. Orders get a code that a customer can say on the phone. Then the customer's cart turns into an order, all at once or not at all. The store moves it from step to step.

The second half is real size. Your Seeder fills the database with 300,000 orders that look real. The searches do their paging inside SQL Server, and you prove it. A store's dashboard answers in under one second. And every request writes one line to a log that you can read.

**With three orders, you cannot see the mistakes that 300,000 orders show.** That is why you build the big data today, and keep it from now on.

Do the parts in order. Each part builds on the one before it.

---

## The law of the day

> **Every rule is written in one place, and the database checks it.**

---

## The rules of every day, from today on

1. **A stranger can clone your repository, follow the README, and run it.** Every new setting goes into `appsettings.Example.json` in the same commit.
2. You choose your libraries, and you defend each choice. "The tutorial used it" is not a reason.
3. No entity leaves the API. Every endpoint takes and returns DTOs, one DTO per file.
4. Stuck for more than 45 minutes on the same error? Write down the three things you tried, and what each one told you. Put it in your **write-up**, the file of the day's work, under the part. Then keep going. These notes are part of the job.
5. A name says what the thing is. The options of a product are `ProductOption`, never `Extra` or `Addon`.

---

## What you need before you start

Your repository, as the basics or Day 0 left it. It holds these four things:

- The solution `YourApp`, with `YourApp.Api`, `YourApp.Service`, `YourApp.Data` and `YourApp.Seeder`. You built it in B10 and B12, or in Day 0.
- Your design in code, with `BaseEntity`, the `AppSaveChangesInterceptor` and the query filters. You met them in B13 and B14, or in Day 0.
- The Seeder, which fills an empty database with sample rows. You met it in B15 and B18, or in Day 0.
- The API: stores, menus, addresses, the route and the cart. It has DTOs, services behind interfaces, `AppException` and its children, request validation and Swagger. You met it in B16 to B22, or in Day 0.

Where this file says SSMS, a Mac uses VS Code with the `mssql` extension.

This file uses the names of the course's examples, like `CustomerOrder` and `PlacedAtUtc`. Your design may use other names. Then use yours. The new names that this file gives are fixed. Use them exactly: other parts of the course build on them.

Replace `YourApp` with your own project name.

### Where your work goes

Branch: `day-01-orders`. Make it from a fresh `main`, and push it. Commit after each finished piece of work. At the end of the day, open one pull request: your mentor reviews it. Merge it after the review.

Your write-up is one file, `docs/day-01-orders.md`. Each **Your task** below says what to write in it. It names the heading too, like `## Part 2`. Parts 5, 6 and 7 ask for no write-up.

---

## Part 0 — The stores ask for one more step

**Your goal:** the stores want a new step for when the kitchen starts on the food. See where your design must change.

The stores asked for one more step in an order's life: **Preparing**. Accepted means that the store said yes. Preparing means that the kitchen started on the food. The customer's app now shows five steps, not four.

The team also agreed on one name in code for each status. The app keeps its own words for the customer:

| The app shows | The name in code |
|---|---|
| Placed | `Pending` |
| Accepted | `Accepted` |
| Preparing | `Preparing` (new) |
| On the way | `OutForDelivery` |
| Delivered | `Delivered` |
| Declined | `Declined` |
| Cancelled | `Cancelled` |

An order may move only along this map:

| From | It may move to |
|---|---|
| `Pending` | `Accepted` or `Declined` |
| `Accepted` | `Preparing` or `Declined` |
| `Preparing` | `OutForDelivery` or `Declined` |
| `OutForDelivery` | `Delivered` or `Cancelled` |
| `Delivered` | nothing: it is final |
| `Declined` | nothing: it is final |
| `Cancelled` | nothing: it is final |

There are two ways to stop an order, and they are not the same. **Declined** stops an order before it leaves the store. For example, the store is too busy. **Cancelled** stops an order after a driver took it. For example, the driver cannot reach the customer.

### Your task

Look at your order table. The course's examples keep one time for each step, in its own column: `AcceptedAtUtc`, `PickedUpAtUtc`, `DeliveredAtUtc` and `EndedAtUtc`.

1. Under `## Part 0` in `docs/day-01-orders.md`, list every change that Preparing needs in your current design. Think of the columns, the code and the queries.
2. Think of the other design. It has a table with one row for each status change of an order. Write what Preparing needs in that design.
3. Write one sentence for each design. What does it cost when the business adds one more step?

---

## Part 1 — The new steps in code, and their history

**Your goal:** your order status uses the team's names, with Preparing. Every change of status writes one row in a new table, `OrderStatusHistory`. The time columns of the steps are gone.

### The status names

1. In your `OrderStatus` enum, rename `Placed` to `Pending`, and `OnTheWay` to `OutForDelivery`. Keep the number of every member. If your names differ, match them to the team's names by their meaning.
2. Add `Preparing`, with the next free number: 7 in the course's examples.

**Never change the number of a code that the database already stores.** The database keeps only the numbers. Change one, and every old row with that number changes its meaning. In the course's examples, `OutForDelivery` is 3. If `Preparing` took 3, every old `OutForDelivery` order would show as `Preparing`.

Your design may keep the status names in a table too. That is Way B of Decision 1, in B05 or Day 0's Part 1. Then its `HasData` rows must match the enum: rename two, and add one for `Preparing`. Rows made from `Enum.GetValues` follow the enum by themselves. This part's migration then makes the same changes in the table.

### The history table

Make the entity `OrderStatusHistory : BaseEntity` in `YourApp.Data/Entities`. Does your design already have a table of status changes? Then change that table into `OrderStatusHistory`, in place of a new one. Each row records one change of one order:

| Property | Type | What it holds |
|---|---|---|
| `CustomerOrderId` | `int` | the order that changed |
| `OldStatus` | `OrderStatus` | the status before the change |
| `NewStatus` | `OrderStatus` | the status after the change |
| `ChangedAtUtc` | `DateTime`, a `datetime2(0)` | the moment of the change, in UTC |
| `Reason` | `string?`, an `nvarchar(200)` | why the order stopped, for `Declined` and `Cancelled` |

For example, the store accepts order 1 at 09:05 UTC. One row then holds: order 1, `Pending`, `Accepted`, 09:05, and no reason.

1. Give it a navigation property, `CustomerOrder CustomerOrder`. Give `CustomerOrder` the list `List<OrderStatusHistory> StatusHistory = new List<OrderStatusHistory>();`.
2. Write `OrderStatusHistoryConfiguration`, like every other configuration class. It has the table name, the `CreatedAtUtc` default and the query filter. It sets the precision, the length, and the relationship with `Restrict`.
3. Add the `DbSet<OrderStatusHistory> OrderStatusHistories` to `AppDbContext`.

A history row is written once, and never changed or deleted. Placing an order writes no history row: `PlacedAtUtc` already says when the order was placed. The history starts with the first change.

### The old time columns

Delete these properties from `CustomerOrder`, and their lines from its configuration: `AcceptedAtUtc`, `PickedUpAtUtc`, `DeliveredAtUtc`, `EndedAtUtc` and `EndReason`. The history holds all of them now.

Keep `PlacedAtUtc`. It is the order's own date, and every list of orders sorts by it. Keep `DriverId` too.

### The migration

1. Make it: `dotnet ef migrations add AddOrderStatusHistory --project YourApp.Data --startup-project YourApp.Api`. EF warns: `An operation was scaffolded that may result in the loss of data.` The paragraph under step 3 explains it.
2. Read only its SQL: `dotnet ef migrations script AddBaseEntity AddOrderStatusHistory --project YourApp.Data --startup-project YourApp.Api`. The two names say where the script starts and ends. It starts after `AddBaseEntity`, and ends with `AddOrderStatusHistory`. Use the name of the migration before it, if it is not `AddBaseEntity`. It drops five columns first, then makes the new table.
3. Run `database update`.

Your database holds no orders yet, so dropping these columns loses nothing. A live database, one that real customers use, would hold orders. Then this migration must first copy each old time column into history rows. Only then may it drop the columns. `INSERT … SELECT` copies rows from one table into another. You met it in B05, or in the design part of Day 0.

### Your task

1. Rename the statuses, add `Preparing`, build the history table, and delete the old columns.
2. Search the `.cs` files of your solution for `Placed` and `OnTheWay`, as whole words. No old status name may stay in your code. `PlacedAtUtc` stays: it is not a status. Old migrations keep the old names: leave them.
3. Write the SQL that would copy the times on a live database. Write one `INSERT … SELECT` for each of the four old time columns. `EndReason` goes into `Reason`, with `EndedAtUtc`. Put it under `## Part 1` in `docs/day-01-orders.md`. Write which `OldStatus` and `NewStatus` each one uses.

---

## Part 2 — Stock, the order code, and the order's totals

**Your goal:** each product has a stock count. Each order gets a unique 12-digit code, and keeps its own totals.

### The stock count

Give `Product` a new property, `StockQuantity` (an `int`, never `NULL`). A store sells some products by count, like 40 bottles of milk. Each order lowers the count, in Part 4.

A **CHECK constraint** refuses a row that fails a test. Add one that refuses a stock below 0. Put it in `ProductConfiguration`, in place of its `ToTable` line:

```csharp
builder.ToTable("Product", table => table.HasCheckConstraint("CK_Product_StockQuantity", "[StockQuantity] >= 0"));
```

From now on, a product is sold out in two cases. Either `IsSoldOut` is true, or its `StockQuantity` is 0. `IsSoldOut` stays: the store sets it by hand, when the kitchen runs out.

1. **The menu.** `ProductDto.IsSoldOut` now uses both. Add the field `StockQuantity` to `ProductDto` too. **Never rename or remove a field of an answer.** An app on a phone may still read it. Add new fields only.
2. **The cart.** `SoldOutRule` now uses both too. Add a sixth rule class, `StockRule`. It refuses a new line whose `Quantity` is above the product's `StockQuantity`. It throws `BusinessRuleException` with the message `Only {StockQuantity} {ProductName} left.`. Give `NewCartLineDto` the product's `StockQuantity`. Register the rule right after `SoldOutRule`.

### The order code

A customer reads their order code to support, on the phone. So it is short, and made of digits only. Give `CustomerOrder` a new property, `OrderCode`: 12 digits, made of three parts.

1. The first 4 digits: the year and the month of `PlacedAtUtc`. `2607` is July 2026.
2. The next 5 digits: random.
3. The last 3 digits: a counter. Each order gets the next value: `...400`, `...401`, `...402`. After `999`, it goes back to `000`.

So `2607` + `84913` + `402` gives `260784913402`.

The middle is random on purpose. A code made only of a counter shows anyone how many orders the company gets. A competitor orders once today and once next week, and subtracts the two codes. The random middle makes that difference mean nothing. The last 3 digits still count up, but they go back to 000 after 999.

**The database makes sure that no two orders share a code.** Add a unique index on `OrderCode`, with `HasIndex(...).IsUnique()`, like the unique constraints of your design. Part 11 explains what an index is. Where the next counter value comes from is your design problem. The type of the column is your choice too.

### The order's totals

Give `CustomerOrder` two new properties: `ItemsTotal` and `Total`. Each one holds money, so it gets your money type, like `decimal(18,3)`. At the checkout, the order copies the cart's totals. `ItemsTotal` adds up every line with its options. `Total` adds the delivery fee to it.

Your design keeps each fact in one place. And `ItemsTotal` can be added up from the lines. So these two columns are a copy, kept on purpose. A copy of a fact, kept on purpose for speed, is called **denormalization**. Here it helps in two ways:

1. Every list of orders, and the dashboard, reads one column instead of thousands of lines.
2. The amount that the customer paid can never change later, not even by mistake.

Its cost: two places must agree. So the checkout copies the totals that the cart's code computes. Nothing changes them after the checkout.

### The Seeder, and the migration

1. Make the migration `AddStockOrderCodeAndTotals`, read its SQL, and run `database update`.
2. Your Seeder gives every product a `StockQuantity` of 50. It also writes one driver: Ahmad Khalil, phone `0786660001`.
3. Rebuild your database: `database drop`, `database update`, then the Seeder.

### Your task

1. Build the stock count, the code column and the two totals, as this part says.
2. Try to set a product's stock to -1 in SSMS. SQL Server refuses it, with an error that names `CK_Product_StockQuantity`.
3. In SSMS, set the stock of one product to 3, like the Fries. Add 5 of it to a cart. You get a 422, with the message `Only 3 Fries left.`. Set the stock back to 50.
4. Under `## Part 2` in `docs/day-01-orders.md`, write the type you chose for `OrderCode`, and why. Then write where your counter's next value comes from.

---

## Part 3 — Write down the rules of your API

**Your goal:** one page, `docs/api-guidelines.md`, with the rules that every endpoint of your API follows.

A team adds many endpoints, over months. Today, `GetOrders` and `SearchProducts` both answer pages. Without a written rule, one may take `pageNumber`, and the other `page`. With one page of rules, anyone can add the next one in the same style. **Today you add eleven endpoints, and each one follows this page.**

Your API already follows most of the rules below. You met them in B16, B17, B21 and B22, or in Day 0. The paging rule is new: Parts 5 and 10 use it. Write them down, as rules a new teammate can follow:

1. **Routes.** Your route style, and the route of each controller. Write how an action is named, and where the ids go.
2. **Verbs.** What `GET`, `POST`, `PUT` and `DELETE` each do in your API.
3. **Status codes.** Which code means what: 200, 201 with its `Location`, 204, 400, 404, 409, 422 and 500. Write which exception gives which code.
4. **Error bodies.** The two shapes: your middleware's `ProblemDetails`, and the automatic 400 of `[ApiController]`, with its `errors`.
5. **Paging.** The query parameters `page` and `pageSize`. The first page is 1, and a request with no `page` gets page 1. A page size is 10, 20 or 50. It is 20 when the request gives none. A paged answer is one DTO, `PagedResultDto<T>`, with `Items`, `TotalCount`, `Page` and `PageSize`.
6. **JSON.** camelCase: a small first letter, then a capital for each new word, as in `storeId`. The automatic 400 differs: its `errors` uses the C# names, like `PaymentMethod`. And DTOs only, one per file.
7. **The answer to a `POST`.** A `POST` answers 201 with an empty body. Write the one exception that comes today. Placing an order answers with the order's code, because the app shows it at once.

Each rule is one or two short lines. For example: "404: no row has this id. `NotFoundException` gives it."

**The routes in this file use the action style**, like `GET /v1/Stores/GetMenu?storeId=1`. The basics use it too. Each part also gives the REST form, like `GET /v1/stores/1/menu`. Write each new route in your API's own style, as your page says.

### Your task

1. Write `docs/api-guidelines.md`, with the seven parts above. Keep it to one page.
2. Read about the REST style, where the ids sit in the path, like `/v1/stores/1/menu`. Microsoft describes it here: https://learn.microsoft.com/en-us/azure/architecture/best-practices/api-design. Under `## Part 3` in `docs/day-01-orders.md`, write two sentences. Why does a team keep one style, even when another style is common?

---

## Part 4 — Place the order from the cart

**Your goal:** the customer taps Place order. Their cart turns into an order, all at once or not at all.

This is the most important part of the day. You decided what happens at the checkout in Decision 2 of your design. You made it in B05, or in Day 0's Part 1. Now your API does it. One thing may differ from your decision: the `Cart` row stays, as with `EmptyCart`.

### The endpoint

`POST /v1/Orders/PlaceOrder?customerId=` takes a `PlaceOrderDto`:

- `DeliveryAddressId`: an `int`, with `[Range(1, int.MaxValue)]`.
- `PaymentMethod`: your `PaymentMethod` enum, with `[EnumDataType(typeof(PaymentMethod))]`. It refuses a number that is not in the enum. So a 0 or a 9 gets a 400. Without it, request validation lets a 9 through.
- `Note`: a `string?`, with `[MaxLength(200)]`. It is the note for the whole order, like "Please ring the bell twice."

It answers 201. Its `Location` points at `/v1/Orders/GetOrderDetails?orderId=`, and its body is a `PlacedOrderDto`: `OrderId`, `OrderCode` and `Total`.

`GetOrderDetails` comes in Part 5, so `CreatedAtAction` cannot point at it yet. Write the `Location` yourself, with `Created`:

```csharp
return Created($"/v1/Orders/GetOrderDetails?orderId={placedOrder.OrderId}", placedOrder);
```

Do not use `CreatedAtAction` with the string `"GetOrderDetails"` either. It builds, but fails after the save. The order is made, and the app gets a 500.

Make `IOrderService` and `OrderService` in `YourApp.Service`, registered as scoped, and `OrdersController` with the route `v1/Orders`.

In the REST style, the order is placed with `POST /v1/customers/{customerId}/orders`. Its `Location` is `/v1/orders/{orderId}`.

### The checkout, step by step

1. The customer exists: else `NotFoundException`. The address exists, and belongs to this customer: else `NotFoundException` too. An address of another customer is not found, for this customer.
2. The cart has at least one line: else `BusinessRuleException`, with `Your cart is empty.`.
3. Read the cart the way `GetCart` does: today's prices, the chosen options, and the totals.
4. Check again what may have changed since each line went into the cart:
    - The store has not paused its orders: else `BusinessRuleException`, and its message names the store.
    - No product is deleted or sold out: else `BusinessRuleException`, and its message names the product.
    - The query filter hides a deleted product, so `GetCart` skips its line. Read the cart's products with `IgnoreQueryFilters()` for this check. You met it in B14, or in Day 0.
    - Each product has enough stock: else `Only {StockQuantity} {ProductName} left.`.
    - When two lines hold the same product, add their quantities before the stock check.
5. Make the order. It gets the customer, the cart's store and the address. It also gets the status `Pending`, the payment method and the note. It gets `PlacedAtUtc` from the clock, in UTC, and a new `OrderCode`. It copies the store's `DeliveryFee`, and the cart's `ItemsTotal` and `Total`.
6. Make one `OrderLine` for each cart line. It copies the `ProductId`, the `ProductName`, today's `ProductPrice`, the `Quantity` and the `Note`. Make one `OrderLineOption` for each chosen option. It copies the `ProductOptionId`, the `OptionName` and the `ExtraPrice`.
7. Lower each product's `StockQuantity` by its quantity.
8. Empty the cart the way `EmptyCart` does. Its lines and their options are removed, and the `Cart` row stays.
9. Save it all together, or nothing.

**Prices come from the database, never from the request.** `PlaceOrderDto` has no price field at all.

### Your task

1. Build the endpoint and the checkout, as this part says.
2. Fill a customer's cart with three lines of one store, and read the cart. Then place the order.
3. Check five things in SSMS:
    - the order's totals equal the cart's totals;
    - the lines and the options hold the copied names and prices;
    - each stock went down by its quantity;
    - the cart's lines have `IsDeleted` 1;
    - the `Cart` row is still there.
4. Make it fail. Put 2 of one product into the cart. Then, in SSMS, set that product's stock to 1, and place the order. You get a 422. Then check that nothing changed. No new order was made, and the stock is still 1. The cart still holds its lines. Last, set the stock back to what it was. This failure comes before any write. So it does not test the all-or-nothing save.
5. Find the line of your code that makes the checkout all or nothing. Under `## Part 4` in `docs/day-01-orders.md`, copy it, and explain in one sentence why it does.

---

## Part 5 — The order after it is placed

**Your goal:** a customer reads their orders. The store moves an order from step to step, along the map of Part 0.

This part adds three endpoints to `OrdersController`. In the REST style, they are `GET /v1/orders/{orderId}`, `GET /v1/customers/{customerId}/orders` and `PUT /v1/orders/{orderId}/status`.

### Read one order

`GET /v1/Orders/GetOrderDetails?orderId=` answers an `OrderDetailsDto`:

- `OrderId`, `OrderCode`, `PlacedAtUtc`, `StoreName`, `Note`, `ItemsTotal`, `DeliveryFee` and `Total`.
- `Status` and `PaymentMethod` as their names, like `"Pending"` and `"Cash"`: a `string` from `ToString()`.
- `DeliveryAddress`: an `AddressDto`. `DriverName`: a `string?`, `null` until a driver takes the order.
- `Lines`: a list of `OrderLineDto`. Each one has `ProductName`, `ProductPrice`, `Quantity`, `Note`, `LineTotal` and `Options`. `Options` is a list of `OrderLineOptionDto`, each with `OptionName` and `ExtraPrice`. `LineTotal` is `ProductPrice` plus the `ExtraPrice` of its options, times `Quantity`, like a cart line.
- `StatusHistory`: a list of `OrderStatusChangeDto`, oldest first. Each one has `OldStatus` and `NewStatus` as their names, like `Status`, then `ChangedAtUtc` and `Reason`.

**An old order shows what was true when it was placed.** Its lines show their copied names and prices, never today's product. In section 10 of the story, the Classic Burger goes from 4.500 to 5.000. The first order still shows 4.500. And a store may delete a product later, or a customer may delete an address. The order must still show whole.

The query filters of B14, or of Day 0, hide deleted rows from every query. That is right for a menu, and wrong for an old order. So both reads of this part use `IgnoreQueryFilters()`: `GetOrderDetails` here, and `GetOrders` below.

`GetOrderDetails` reads two lists: the lines and the history. So the log shows warning `20504`, as the menu did in B16 or Day 0. Leave the query as it is.

### Read a customer's orders, one page at a time

`GET /v1/Orders/GetOrders?customerId=&page=&pageSize=` answers a `PagedResultDto<OrderSummaryDto>`. Each `OrderSummaryDto` has `OrderId`, `OrderCode`, `PlacedAtUtc`, `Status` as its name, `StoreName`, `LineCount` and `Total`. A customer that does not exist gives `NotFoundException`.

1. Make `PagedResultDto<T>` in `YourApp.Service/Dtos`, with `Items`, `TotalCount`, `Page` and `PageSize`, as your API rules say. `T` is the type of one item. A `PagedResultDto<OrderSummaryDto>` holds a list of `OrderSummaryDto` in `Items`.
2. Check the two parameters. `page` is an `int` with the default 1, and gets `[Range(1, 100000)]`. With `int.MaxValue`, `(page - 1) * pageSize` grows past the largest `int`, and the API answers 500. `pageSize` is an `int?` with the default 20. `[AllowedValues(10, 20, 50)]` on it refuses every other value. On a plain `int`, a request with no `pageSize` gets a 400.
3. The newest order comes first: sort by `PlacedAtUtc`, then by `Id`, both descending. You met this in B15, or in Day 0's SQL. A sort that ends with the `Id` never ties.
4. SQL Server filters, sorts and pages. It sends back only the rows of the page. Then it counts every order of the customer, for `TotalCount`.
    - In EF Core, `Skip` and `Take` make the page. They become `OFFSET` and `FETCH` in the SQL.
    - You met `Skip` and `Take` in B15, or `OFFSET` and `FETCH` in Day 0's SQL.

### Move an order from step to step

`PUT /v1/Orders/ChangeStatus?orderId=` takes a `ChangeOrderStatusDto`: `NewStatus` (an `OrderStatus`, with `[EnumDataType(typeof(OrderStatus))]`), `Reason` (a `string?`, with `[MaxLength(200)]`) and `DriverId` (an `int?`). It answers 204.

Your code keeps the map of Part 0 in one place. Make a static class, `OrderStatusRules`, in `YourApp.Service`. It holds one dictionary: from each status to the statuses that may follow it. It has two methods: `CanTransition(OrderStatus from, OrderStatus to)` and `AllowedNext(OrderStatus from)`. No `if` chain and no `switch` anywhere else decides a move.

1. A move that the map refuses throws `BusinessRuleException`. Its message names both statuses, and the moves that are allowed. For example: `An order cannot move from Delivered to Pending. Allowed next: none.`
2. A move to `Declined` or `Cancelled` needs a `Reason`: else `BusinessRuleException`. Section 7 of the story, `Customer-Journey.md`, says the app tells the customer when, and why.
3. A move to `OutForDelivery` needs a `DriverId`: else `BusinessRuleException`. A driver that does not exist gives `NotFoundException`. The order keeps it in `DriverId`.
4. Each move writes one `OrderStatusHistory` row: the old status, the new one, the moment, and the reason.
5. **The stock comes back only when the food never left the store.** A move to `Declined` adds each line's quantity back to its product's stock. A move to `Cancelled` gives nothing back, because the driver already has the food.
6. Each move is saved all together, or not at all.

### Your task

1. Build the three endpoints, as this part says.
2. Move one order from `Pending` to `Delivered`, through every step. Its details show four history rows.
3. Try two moves that the map refuses. Both answer 422.
    - Move a `Delivered` order to `Pending`. The message is `An order cannot move from Delivered to Pending. Allowed next: none.`
    - Move a new order from `Pending` to `Cancelled`. The message names the two moves that are allowed: `Accepted` and `Declined`.
4. Decline a new order, and read its products' `StockQuantity` in SSMS before and after. For example, an order of 2 Cola takes Cola from 50 to 48. The decline brings it back to 50. Then move another order to `OutForDelivery`, and cancel it. Its stock does not come back.
5. In SSMS, soft delete one product of an order, and the order's address. Set `IsDeleted` to 1 on both rows. Read that order. It still shows its address, and the line with its copied name and price.

---

## Part 6 — Customers sign up, and change their details

**Your goal:** a new customer signs up, and can read and change their details. A phone or an email that another customer already has is refused.

Section 1 of the story: the customer gives a phone, a first name, a last name and a gender. The email is optional: you added it in B11, or in Day 0.

### The endpoints

`CustomersController` already holds the addresses. Add three endpoints to it, and a new service, `ICustomerService` with `CustomerService`:

| Verb | Route | Request body | Answer |
|---|---|---|---|
| POST | `/v1/Customers/AddCustomer` | `SaveCustomerDto` | 201, with a `Location` that points at the details; 400; 409 |
| GET | `/v1/Customers/GetCustomer?customerId=` | none | 200, `CustomerDto`; 404 |
| PUT | `/v1/Customers/ChangeCustomer?customerId=` | `SaveCustomerDto` | 204; 400; 404; 409 |

In the REST style, the same three use `/v1/customers` and `/v1/customers/{customerId}`.

`SaveCustomerDto` has five fields, with their checks:

- `FirstName` and `LastName`: `[Required]` and `[MaxLength(50)]`.
- `PhoneNumber`: `[Required]`, and `[RegularExpression("^[0-9]{10,15}$", ErrorMessage = "Use 10 to 15 digits only.")]`. A **regular expression** is a pattern that a text must match. This one allows 10 to 15 digits, and nothing else.
- `Email`: a `string?`, with `[EmailAddress]` and `[MaxLength(200)]`.
- `Gender`: your `Gender` enum, with `[EnumDataType(typeof(Gender))]`.

`CustomerDto` has `Id`, the same five fields, and `Gender` as its name.

### Two customers never share a phone, or an email

**A phone or an email that another customer has gives `ConflictException`, which is a 409.** The message names the value, like `Another customer has the phone 0795551234.`. The service checks first, and throws `ConflictException`: your middleware answers a clear 409. Two sign-ups with the same phone may come at the same moment. Then both checks find no other customer. The unique index of your design still refuses the second one, with a 500.

### Your task

1. Build the three endpoints, as this part says.
2. Sign up a new customer, and read their details at the `Location` of the answer.
3. Make three failures on purpose, and check each answer.
    - Sign up a second customer with the same phone. You get a 409, like `Another customer has the phone 0795551234.`.
    - Sign up one with the email `hello`. You get a 400. Its `errors` say `The Email field is not a valid e-mail address.`.
    - Change the first customer's email to the email of another customer. You get a 409 that names that email.

---

## Part 7 — The whole story in one file

**Your goal:** one file, `requests.http`, that plays the whole story through your API, from top to bottom.

An `.http` file is a text file of HTTP requests. Visual Studio 2026 sends each request with one click on **Send request**, above it. On a Mac, VS Code does the same with the REST Client extension.

Make a file named `requests.http` at the root of your repository. Start it with your variables:

```http
@baseUrl = http://localhost:5261
@customerId = 1
@addressId = 1
@storeId = 1
@productId = 1
@orderId = 1
@driverId = 1
```

Use your own port, and your own ids. After you rebuild the database, the ids may change: then change these lines. Under the variables, write each request after a line of `###` and its name. A request uses a variable inside two curly brackets. `{{baseUrl}}` stands for the value of `@baseUrl`. A request with a body looks like this:

```http
### Sign up a customer
POST {{baseUrl}}/v1/Customers/AddCustomer
Content-Type: application/json

{
  "firstName": "Lina",
  "lastName": "Saleh",
  "phoneNumber": "0795551299",
  "email": "lina.saleh@example.com",
  "gender": 2
}
```

**A stranger plays this file from top to bottom, and sees the whole story work.**

### Your task

1. Write `requests.http` with these requests, in this order:
    1. sign up a customer;
    2. add an address for them;
    3. read a store's menu;
    4. add three lines to their cart;
    5. read the cart;
    6. place the order;
    7. read its details;
    8. move it to `Accepted`, then `Preparing`, then `OutForDelivery` with the driver, then `Delivered`;
    9. read the customer's orders.
2. Rebuild your database, set the ids, and play the whole file. Each request answers what it should.

---

## Part 8 — Logs that you can read

**Your goal:** every request writes one line to the log, with its time in milliseconds. The log goes to the console, and to a new file every day.

From here on, you measure before you change anything. For example, Part 11 needs the time of each dashboard call. To measure, you need a log.

**Serilog** is a logging library. Inside Serilog, each value of a log line is a named field. For example, `{Elapsed}` holds the milliseconds that a request took. A JSON file keeps these fields. This part's console and file write plain text, with no fields. Docs: https://github.com/serilog/serilog-aspnetcore

### Set it up

1. Add the package: `dotnet add YourApp.Api package Serilog.AspNetCore --version 10.0.0`. It brings the console and the file outputs with it.
2. In `Program.cs`, right under `var builder = WebApplication.CreateBuilder(args);`, add: `builder.Services.AddSerilog((services, configuration) => configuration.ReadFrom.Configuration(builder.Configuration).ReadFrom.Services(services));`. Add `using Serilog;` at the top of `Program.cs` too.
3. Right under `var app = builder.Build();`, add `app.UseSerilogRequestLogging();`, above your `ExceptionMiddleware` line. Then each request's line shows the status code that your middleware chose.
4. In `YourApp.Api/appsettings.json`, delete the `Logging` section, and add this section in its place. Copy it into the Example file too.

   ```json
   "Serilog": {
     "Using": [ "Serilog.Sinks.Console", "Serilog.Sinks.File" ],
     "MinimumLevel": {
       "Default": "Information",
       "Override": {
         "Microsoft.AspNetCore": "Warning",
         "Microsoft.EntityFrameworkCore": "Warning"
       }
     },
     "WriteTo": [
       { "Name": "Console" },
       { "Name": "File", "Args": { "path": "logs/yourapp-.log", "rollingInterval": "Day" } }
     ]
   }
   ```

5. Keep the SQL in the log in Development. In `appsettings.Development.json`, delete the `Logging` section. Git ignores this file, so its settings stay on your laptop. Then give the SQL commands of EF Core the level `Information` in Serilog: `"Serilog": { "MinimumLevel": { "Override": { "Microsoft.EntityFrameworkCore.Database.Command": "Information" } } }`.
6. Add the line `logs/` to `.gitignore`. A log file never goes to Git.

### Your task

1. Set up Serilog, as this part says.
2. Call three endpoints. Each request writes one line like `HTTP GET /v1/Stores/GetStores responded 200 in 12.3456 ms`.
3. Open the newest file in `YourApp.Api/logs`. The same lines are in it.
4. Ask for the menu of a store that does not exist. The log shows your middleware's warning, then the request's line with 404.
5. Under `## Part 8` in `docs/day-01-orders.md`, copy the line of step 4. Then write, in one sentence, why a log line keeps named fields.

---

## Part 9 — Real size: the big seed

**Your goal:** in under about 3 minutes, your Seeder fills an empty database with 300,000 real-looking orders.

With a few rows, you cannot see a slow query. From today, you work on big data that looks real. Your Seeder now writes the big data, in place of the small sample.

**Bogus** makes made-up data that looks real: names, phones, streets and dates. You met it in B15. If you came through Day 0, it is new: read its README first, https://github.com/bchavez/Bogus. Add it to the Seeder if it is not there yet: `dotnet add YourApp.Seeder package Bogus --version 35.6.5`. Give Bogus a fixed **random seed**, like `Randomizer.Seed = new Random(1501);`. A random seed is the number that its random values start from. So every run gets the same random numbers, in the same order. A line that reads the clock, like `DateTime.UtcNow`, can still change the rows. This "seed" is only a number. The big seed of this part is something else: the rows that your Seeder writes.

### The rows

| Table                                                   | Rows                                                                                   |
| ------------------------------------------------------- | -------------------------------------------------------------------------------------- |
| `Store`                                                 | 50: restaurants, groceries and cafes                                                   |
| `MenuSection`                                           | about 500: about 10 for each store                                                     |
| `Product`                                               | about 40,000: about 800 for each store                                                 |
| `OptionGroup`, `ProductOption` and `ProductOptionGroup` | a few groups for each store, each with 2 to 5 options. Some of its products show them. |
| `Customer`                                              | 20,000                                                                                 |
| `Address`                                               | about 35,000                                                                           |
| `Driver`                                                | 200                                                                                    |
| `CustomerOrder`                                         | 300,000                                                                                |
| `OrderLine`                                             | about 900,000: 1 to 8 lines in each order, 3 on average                                |
| `OrderLineOption`                                       | for the lines whose product has option groups                                          |
| `OrderStatusHistory`                                    | one row for each change of each order                                                  |

### The data must look real

- The orders spread over the last 12 months, up to today. Some are from today, and a few of those are still in progress.
- A few customers order every week. Most order rarely.
- Most orders are `Delivered`. Some are `Declined`, a few are `Cancelled`, and a few are still in progress.
- Each order's history follows the map of Part 0, with its times in order. A cancelled order's history passes through `OutForDelivery`. Every order that reached `OutForDelivery` has a driver. Every `Declined` or `Cancelled` row has a `Reason`.
- Each order's copies agree. `ItemsTotal` adds up its lines and their options, and `Total` adds the fee.
- Each `OrderCode` has 12 digits, and is unique. It starts with the year and month of `PlacedAtUtc`.
- Prices fit the kind of store. A cola costs under one dinar, and a family meal 10 dinars or more. Do not give every product a random price from the same range.
- Some products have a stock of 0.
- No row breaks a rule of your database. The rules are the unique phones and emails, the CHECK constraint and the foreign keys.

### The speed

A full seed must finish in under about 3 minutes on your laptop. It logs the rows and the seconds of each table.

**The first way that you write it will be too slow.** Making it fast is today's lesson. Find out why it is slow, and what your options are. Then defend the way you chose.

The empty-database rule stays. A reset is still `database drop`, then `database update`, then the Seeder. Add one line to the **Run it** part of your README. It says how long the Seeder takes now.

### Your task

1. Build the big seed, as this part says.
2. Run a full reset, and time it.
3. Write two SQL checks under `## Part 9` in `docs/day-01-orders.md`, and run them. Both must find 0 orders.
    - The first finds every order whose `ItemsTotal` differs from its lines and options. It also finds every order whose `Total` is not `ItemsTotal` plus `DeliveryFee`.
    - The second looks at each order's last history row. It finds every order whose `Status` differs from that row's `NewStatus`. Leave out the `Pending` orders: they have no history row yet.
4. Under `## Part 9` in `docs/day-01-orders.md`, write the table of your log: the rows and the seconds of each table. Write why your first way was slow, and what made it fast.
5. After the big seed, the ids in `requests.http` point at other rows. Change its variables, and the product and option ids in its bodies. Then play the whole file.

---

## Part 10 — Find it fast: searches that page in SQL

**Your goal:** three reads that stay fast on the big data. They find stores by name, show one store's details, and search products with filters. The two searches filter, sort and page inside SQL Server, and you prove it.

A customer types "grill" to find a store. Then they look for chicken under 3 dinars. The store has about 800 products.

### The stores

1. `GET /v1/Stores/SearchStores?name=&page=&pageSize=` answers a `PagedResultDto<StoreDto>`. It lists the stores whose name holds the text, sorted by name, then by `Id`.
2. `GET /v1/Stores/GetStoreDetails?storeId=` answers a `StoreDetailsDto`. It holds the store's `Id`, its name, its `Type` as a name, `OpensAt` and `ClosesAt`. It also holds `IsPaused`, `DeliveryFee`, and `ProductCount`: the number of its products on the menu.

In the REST style, these two are `GET /v1/stores/search` and `GET /v1/stores/{storeId}`.

**Never change the shape of an answer that apps already read.** `GET /v1/Stores/GetStores` keeps its plain list, exactly as it is. An app that is already on a phone still reads it. A new shape would break it. A new shape gets a new endpoint. A new field is still fine, as Part 2 says.

### The products

`GET /v1/Products/SearchProducts` answers a `PagedResultDto<ProductSearchItemDto>`. In the REST style, it is `GET /v1/products`. Make `ProductsController` with the route `v1/Products`, and `IProductService` with `ProductService`.

Every filter is optional, and they combine:

- `storeId`: the products of one store.
- `text`: the products whose name holds the text.
- `minPrice` and `maxPrice`: the price range.
- `inStockOnly`: when `true`, only products that are not sold out.
- `sortBy`: `name` or `price`, and any other value gets a 400. It is `name` when the request gives none.
- `descending`: `true` or `false`. It is `false` when the request gives none.
- `page` and `pageSize`, as your API rules say.

Each `ProductSearchItemDto` has `ProductId`, `Name`, `Price`, `StockQuantity`, `IsSoldOut`, `StoreId`, `StoreName` and `MenuSectionName`. Every sort ends with the `Id`, so two pages never share a product.

### The proof

**The filtering, the sorting and the paging all happen inside SQL Server.** The database sends back only the rows of the page. Your log shows the SQL of every query, in Development. Use it as your proof.

### Your task

1. Build the three endpoints, as this part says.
2. Search the products of one store, with a text, a price range and `inStockOnly`. Sort them by price, and ask for page 3.
3. Under `## Part 10` in `docs/day-01-orders.md`, paste the SQL of that search, from your log. Mark its `WHERE`, its `ORDER BY` and its `OFFSET ... FETCH`. Next to each one, write the request parameters that it comes from. Then copy the request's line from the log, with its milliseconds.
4. Add a store search and a product search to `requests.http`.

---

## Part 11 — The store's dashboard, in under one second

**Your goal:** one endpoint that a store owner opens many times a day. On 300,000 orders, it answers in under one second.

### The endpoint

`GET /v1/Stores/GetDashboard?storeId=` answers a `StoreDashboardDto`. In the REST style, it is `GET /v1/stores/{storeId}/dashboard`. Every field except `ActiveOrders` leaves out `Declined` and `Cancelled` orders:

- `TodayOrderCount` and `TodayRevenue`: the orders placed today, and the sum of their `Total`. "Today" is today by the calendar in Amman, from midnight to midnight. You met Amman time and UTC in B12, or in Day 0's Part 2.
- `AverageOrderValue`: the average `Total` of the orders of the last 30 days.
- `TopProducts`: the 5 products with the most quantity sold in the last 30 days. Each has its `ProductName` and its `Quantity`.
- `ActiveOrders`: the number of the store's orders in each active status: `Pending`, `Accepted`, `Preparing` and `OutForDelivery`.

Use as few queries as you can defend.

### Indexes

An **index** is a sorted copy of some columns of a table. Each entry points at its row. So SQL Server finds the rows it needs, without reading the whole table. Every index costs something too: each insert and each update must change it. Docs: https://learn.microsoft.com/en-us/sql/relational-databases/indexes/clustered-and-nonclustered-indexes-described

To see what SQL Server does with your query, run it in SSMS:

1. Turn on **Include Actual Execution Plan** (Ctrl+M). After the query runs, the plan shows each step, and the rows it read.
2. Run `SET STATISTICS IO ON;` and `SET STATISTICS TIME ON;` first. SQL Server keeps every table in pages, blocks of 8 KB. These are not the pages of a paged answer. Then the **Messages** tab shows how many pages the query read from each table. It calls them `logical reads`, and it shows the time too.

### Your task

1. Build the dashboard, as this part says. Call it a few times for one store, and read the times in your log. The first call after a start is slower.
2. Copy its SQL from your log into SSMS, and give its parameters values with `DECLARE`. You met it in B09. If you came through Day 0, it is new. `DECLARE @storeId int = 6;` makes a variable, `@storeId`, with the value 6.
    - Read its plan, and the pages that it read from each table.
    - Find the index that makes the query read the fewest pages.
    - Add it: a line in a configuration class, and a migration. Never add an index by hand in SSMS.
3. Under `## Part 11` in `docs/day-01-orders.md`, write a small table. It shows the time and the pages read, before and after your index. Then write why your index has its columns in that order.
4. Add the dashboard to `requests.http`.

---

## Definition of done

- [ ] The order status uses the team's names, with `Preparing` as a new number. No old number changed.
- [ ] `OrderStatusHistory` holds one row for each change of status. The old time columns are gone.
- [ ] `StockQuantity`, with its CHECK constraint. A product is sold out by hand, or by a stock of 0. The menu shows the stock, and the cart refuses more than the stock.
- [ ] `OrderCode`: 12 digits, unique in the database.
- [ ] `docs/api-guidelines.md`, and every new endpoint follows it.
- [ ] Placing an order is all or nothing. The prices come from the database. The order keeps copies of the names, the prices and the totals. The stock goes down, and the cart is emptied, with its row kept.
- [ ] One dictionary decides every move of status. A refused move answers 422, with the allowed moves. Each move writes a history row, and only a decline gives the stock back.
- [ ] An order's details and the paged list of a customer's orders. Both show old orders whole.
- [ ] Customers sign up and change their details. A phone or an email of another customer gives 409.
- [ ] `requests.http` plays the whole story.
- [ ] Serilog writes one line for each request, with its milliseconds. The lines go to the console and to a daily file. The SQL shows in the log in Development.
- [ ] The big seed writes the rows of Part 9, real-looking, in under about 3 minutes. It logs the time of each table. Its two SQL checks find 0 orders.
- [ ] The store search and the product search both page inside SQL Server, with the proof. The store details answer.
- [ ] The dashboard answers in under one second on the full data. The write-up has numbers before and after.
- [ ] Every new setting in `appsettings.Example.json`, and a README that still works for a stranger.
- [ ] `docs/day-01-orders.md`, with the write-up of every part that asks for one. The pull request is reviewed and merged.

---

## Stretch goals (optional: skipping them is not failure)

1. Run SQL Server in Docker instead of a local install, if you do not already. Write the exact `docker run` command in the README.
2. Give the Seeder a `--scale` argument. `--scale 3` makes three times as many rows of each table.
3. An **extension method** is a static method that you call like another type's own method. Write one, `ToPagedResultAsync<T>()`, that every paged endpoint calls on its query.
4. Add a `/health` endpoint that really checks the connection to the database.
5. Each configuration class of a `BaseEntity` repeats two lines. One is the `CreatedAtUtc` default. The other is the query filter, like `builder.HasQueryFilter(product => !product.IsDeleted);`. A new entity that misses that line shows every deleted row. Write the two lines once, for every `BaseEntity`:
    - At the end of `AppDbContext.OnModelCreating`, loop over `modelBuilder.Model.GetEntityTypes()`. Skip each type that does not inherit `BaseEntity`.
    - The `Expression` class builds a lambda for any type, while the program runs. Build each filter with its methods `Parameter`, `Property`, `Not` and `Lambda`.
    - Delete the two lines from every configuration class.
    - Run `dotnet ef migrations has-pending-model-changes`: it must find no change. It compares your model with your last migration. You met it in B11. If you came through Day 0, it is new.

---

Your project now holds a year of orders. Every day after this one builds on them.
