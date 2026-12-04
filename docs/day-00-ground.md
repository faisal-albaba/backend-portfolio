## Part 2

**SQL 4:** Using `NOT IN` returned **2 rows** (Jeremy Renner and Clark Gregg), the same as `NOT EXISTS`, because filtering `WHERE DriverID IS NOT NULL` in the subquery removed `NULL` values and prevented three-valued `UNKNOWN` results from hiding matches.

**SQL 3:** Counting "yesterday" as the day before `@NowUtc` (`2026-04-29`, from `>= '2026-04-29 00:00:00'` to `< '2026-04-30 00:00:00'`) returns **15 orders** (confirm with `SELECT COUNT(*) FROM [Order] WHERE OrderTime >= '2026-04-29' AND OrderTime < '2026-04-30'`), which is wrong because `@NowUtc` (`2026-04-30 22:00:00` UTC) is `2026-05-01 01:00:00` in Amman (UTC+3), so yesterday by the Amman calendar is `2026-04-30` (11 orders).