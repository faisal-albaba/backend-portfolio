## Part 2

**SQL 4:** Using `NOT IN` returned **2 rows** (Jeremy Renner and Clark Gregg), the same as `NOT EXISTS`, because filtering `WHERE DriverID IS NOT NULL` in the subquery removed `NULL` values and prevented three-valued `UNKNOWN` results from hiding matches.

**SQL 3:** Counting "yesterday" as the day before `@NowUtc` (`2026-04-29`, from `>= '2026-04-29 00:00:00'` to `< '2026-04-30 00:00:00'`) returns **0 orders** on our practice data (`SELECT COUNT(*) FROM [Order] WHERE OrderTime >= '2026-04-29' AND OrderTime < '2026-04-30'`), which is wrong because `@NowUtc` (`2026-04-30 22:00:00` UTC) is `2026-05-01 01:00:00` in Amman (UTC+3), so yesterday by the Amman calendar is `2026-04-30` (**15 orders**).

## Part 3

Every foreign-key relationship ends with `DeleteBehavior.Restrict` so deleting a parent row that still has child rows is refused (preserving order/catalog history) and SQL Server does not reject migrations with multiple-cascade-path errors (`1785`) when two paths reach the same table (such as `User` → `Order` directly and through `UserLocation`).

## Part 4

**The Seeder wrote 56 rows** across 7 `Executed DbCommand` lines: 2 existence checks (Store, User) plus 5 insert batches (Coordinates/OptionGroup/ProductOption/Section/StoreType/User; Store/UserLocation; StoreSection; Product; ProductAndOptionGroup/ProductAndProductOption). One `SaveChangesAsync` saves all rows or none because EF Core wraps every insert in a single transaction — if any insert fails, the whole transaction rolls back and the database stays unchanged.

## Part 5

**Soft delete keeps Sarah's old orders whole because removing a product only flips `IsDeleted` to `1` and sets `DeletedAtUtc` — the product row itself stays in the table, so every `OrderLine` foreign key pointing at it remains valid, and historical orders still show the product exactly as it was.**

## Part 6

**Route style:** I chose the action style, `/v1/{Controller}/{Action}?{id}=` (for example `/v1/Customers/GetAddresses?customerId=` and `/v1/Customers/GetAddress?addressId=`), with fixed controller routes like `[Route("v1/Customers")]` and ids passed as query parameters. Every endpoint follows one predictable naming pattern (`Verb` + resource, matching the action method name), so once a client knows one route it can guess all the others.

**Context must be scoped:** `AppDbContext` tracks database changes for one request; if it were a singleton, every request would share the same context, and data from one customer could leak into another's.

## Part 7

**RouteService settings:**

- `BaseAddress` — a value that may change: the OSRM server URL could point at a different test or production server.
- `TimeoutSeconds` — a value that may change: you may need a shorter or longer timeout depending on network conditions.
- `EstimateSpeedKmPerHour` — a value that may change: it is a business decision about average driving speed for the straight-line fallback estimate.

None of these settings is a secret: none holds a password or API key.
