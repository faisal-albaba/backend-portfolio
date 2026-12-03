## What today is about

You build **Mini-MyThings**, a small food delivery app. People order from stores, and drivers bring the orders. You design its database yourself, from a story. Then you build it as an API, in ten parts:

- Part 0: your repository, and how you work in it.
- Part 1: your design of the database, and its defense.
- Part 2: harder SQL, on a practice database.
- Part 3: your design, written as C# code that builds the database.
- Part 4: a Seeder that fills an empty database with sample rows.
- Part 5: one base class for every table: times and soft delete.
- Part 6: an API for stores, menus and addresses.
- Part 7: a call to another API: the road route from a store to an address.
- Part 8: the cart, with its rules.
- Part 9: a stranger's test of your repository, and the final review.

Day 0 takes the place of the backend basics: 22 short units for beginners. It is for a learner who already knows C#, SQL and Git well. It says what to build, and how to prove that it works. It does not teach each step. A new idea gets one plain sentence, and a link to its official page.

Do the parts in order. Your answers go into one file, `docs/day-00-ground.md`, which Part 0 makes. The **Definition of done**, at the end of this file, lists what Day 0 builds. The rest of the course builds on it.

---

## The law of the day

> **Prove that each part works before you start the next one.**

A part is done when you saw it work.

---

## What you need before you start

- Windows: SQL Server 2025 Developer edition, and SSMS 22.
- Mac/Linux: SQL Server 2022 in Docker, and VS Code with the `mssql` extension. In this file, "Mac" means Mac or Linux. Where it says SSMS, a Mac uses VS Code.
- The .NET 10 SDK. Check it with `dotnet --version`. It must start with `10.`.
- Visual Studio 2026 on Windows. On a Mac, VS Code with the C# Dev Kit extension.
- Git, a GitHub account, and the GitHub CLI `gh`.
- The EF Core tools: `dotnet tool install --global dotnet-ef --version "10.0.*"`.
- Two files from your mentor: `Customer-Journey.md` (the story you design for) and `practice-database.sql` (the practice database of Part 2).

On a Mac, you log in to SQL Server as `sa`: its built-in administrator login. A file that goes to GitHub never holds the real password. Write `YourPassword` in its place.

### How to learn in this course

1. Learn every new idea from a good source first: the official documentation, a good video, or a good course. Never from AI.
2. Then use it yourself: write the code or the query.
3. Only after that may AI help you: to remind you of something you learned, or after you tried and got stuck. Before you ask AI, write down what you tried.
4. In every review, you explain every line you wrote.

### Names in this file

Give your project your own unique name. Use it in place of `YourApp`, everywhere: in commands, in code and in SQL. Any name works, except `MiniMyThings` and `PracticeDelivery`: Parts 1 and 2 use those names for their databases. Part 3 names a database after your project.

Some names in this file are only examples: the names of tables, columns, entities and enums, like `CustomerOrder` and `PlacedAtUtc`. When your design uses another name, use yours. Every other name is fixed: projects, files, routes, DTOs and their properties, services, controllers and other classes. A `[MaxLength]` in this file fits the example's column: give it your own column's length.

---

## Part 0 — Your repository, and how you work in it

**Your goal:** a public repository on GitHub, named `backend-portfolio`, and the five steps of every later part.

This one repository holds all your work, until the last day of the course. The solution and its projects sit at its root.

### The repository

1. Make the folder `projects/backend-portfolio` in your home folder. Open a terminal in it.
2. Make it a Git repository whose first branch is named `main`.
3. Run `dotnet new gitignore` before your first commit. It makes the file `.gitignore`, which keeps `bin` and `obj` out of Git.
4. Add these three lines at the end of `.gitignore`:

   ```
   appsettings.json
   appsettings.*.json
   !appsettings.Example.json
   ```

   The first two lines keep every settings file out of Git, in every folder. A settings file holds your connection string, and later your secrets. The last line lets one file through: `appsettings.Example.json`. It shows a stranger which settings exist, with no real secret in it.
5. Make a file named `README.md` at the root, and add the following inside of it:

   ```markdown
   # Backend Portfolio

   A food delivery backend in C# and SQL Server, built step by step.
   ```

6. Make a folder named `docs` at the root, with a file named `day-00-ground.md` in it. Parts 2 to 7 ask you why something works: write those answers in this file, each under its part's heading, like `## Part 2`.
7. Commit everything. Always give a commit its message with `-m`.
8. Make a public GitHub repository named `backend-portfolio` from this folder, and push `main` to it. With the GitHub CLI: `gh auth login` once, then `gh repo create backend-portfolio --public --source . --push`.

### The five steps of every part

From Part 1 on, every part follows the same five steps. A **pull request** is a request on GitHub to merge one branch into `main`. Its page shows every changed line, so someone can review it first.

1. Start from a fresh `main`: `git checkout main`, then `git pull`.
2. Make the part's branch, and push it: `git checkout -b <branch>`, then `git push -u origin <branch>`. Each part gives its branch name.
3. Commit after each finished piece of work, and push. The first line of the message starts with a verb, like `Add the address endpoints`. It has under 60 characters, and no period.
4. At the end of the part, open a pull request into `main`. Review every file under **Files changed**, like a teammate would. Look for these six mistakes:
    - an `appsettings.json` file, in any folder;
    - a real password in an Example file;
    - a `bin` or `obj` folder;
    - a change by hand inside `YourApp.Data/Migrations`, from Part 3 on;
    - a line left by mistake, like a `Console.WriteLine` added only to check a value;
    - a file that belongs to another part.

   Fix what you find, and push again. Then merge with **Create a merge commit**, and delete the branch on GitHub.
5. On your laptop: `git checkout main`, `git pull`, then `git branch -d <branch>`.

**From Part 1 on, never commit straight to `main`.**

You review and merge your own pull requests during Day 0. Your mentor reviews your design in Part 1, and your whole repository in Part 9.

### Good sources

- The Pro Git book: https://git-scm.com/book/en/v2
- GitHub's pages on pull requests: https://docs.github.com/en/pull-requests/collaborating-with-pull-requests

### Your task

1. Do the eight steps of "The repository".
2. Send the link of your repository on GitHub to your mentor.
3. Run `git status`. It must say that there is nothing to commit. Run `git ls-files`. It must list no `bin` or `obj` folder.

---

## Part 1 — Your design

**Your goal:** design the database of Mini-MyThings from the story. Build it with SQL, and play the whole story on it: write each section of the story as SQL. Then defend it in a talk with your mentor.

Branch: `day-00-design`. Make a folder named `design` at the root of your repository. Your three files of this part go into it: `design.md`, `create-database.sql` and `journey.sql`. A copy of the story goes into it too.

You get no list of tables, only a story: `Customer-Journey.md`, one customer's journey through the app. You find the tables yourself. Every later part builds on this design, so do not hurry here.

### Details, and their five kinds

Each detail of a story is one of five kinds. A small school story shows them: "A student joins clubs. Each club has a name and a meeting day. A student can join many clubs, and a club has many students."

1. A **thing** has its own facts. It can become a table. Here: a student, a club.
2. A **fact** tells you something about a thing. It becomes a column. Here: a club's name, and its meeting day.
3. A **link** connects two things. It becomes a pointer column, or a junction table.
    - A **pointer column** holds the `Id` of a row in another table, like `ClubId`.
    - A **junction table** holds one row for each pair: one student in one club.
    - Here, a student joins a club: that is many-to-many, so it needs a junction table.
4. A **code** is one word from a short list that almost never changes. Each word in the list has a number, and the database keeps that number. Here: the meeting day, from Sunday to Saturday.
5. A **rule** must always be true. Here: a student cannot join the same club twice.

Some details of a story are hidden: "My cart is still there" means that the cart is saved somewhere.

The usual database words: a thing is an entity, and a fact is an attribute. A link is a relationship, and a rule is a constraint.

### The rules of a good design

Your mentor checks every one of these rules.

**The tables and their names:**

- One table holds one kind of thing.
- Each fact lives in one place.
- When one row needs many of something, the many go in their own table. So never `PhoneNumber1`, `PhoneNumber2` and `PhoneNumber3`.
- A table name is singular: `Customer`, not `Customers`.
- Every table has a primary key named `Id`, an `int IDENTITY(1,1)`. SQL Server numbers the rows, so your INSERTs never write the `Id`. A code table, in Decision 1 below, is the one exception.
- A pointer column is named after the table it points at, plus `Id`: `CustomerId`. When the pointer has a special job, the job comes first, like `DeliveryAddressId`.
- Every pointer column is a foreign key. A one-to-one link is a pointer column with its own unique constraint. For example, one student has one locker.
- Every name is in PascalCase: each word starts with a capital letter, with no spaces, like `FirstName`. Every name says exactly what it holds.
- Try not to use a **reserved word** of SQL as a name. A reserved word is one of SQL's own words, like `SELECT` or `ORDER`.
    - A table named `Order`, `Group` or `Option` still works. But every query must then write it in brackets, like `[Order]`.
    - A column named `Floor`, `Type`, `Status`, `Name` or `Note` is fine: none is reserved.
- A foreign key is named after its **child** table, then its **parent** table: `FK_Address_Customer`.
    - The child table holds the pointer column: `Address`, with its `CustomerId`.
    - The parent table is the one it points at: `Customer`.
- A unique constraint is named after its table and what it keeps unique, like `UQ_Customer_PhoneNumber`.

**The types of the columns:**

- A phone number is a `varchar`, never a number type like `int`: an `int` turns 0795551234 into 795551234. A name is an `nvarchar`, so every language fits.
- Money is a `decimal(18,3)`. The Jordanian dinar has 3 decimals.
    - The 18 counts all the digits, and the 3 counts those after the point. So up to 15 digits fit before the point: far more than any order needs.
    - SQL Server stores 10 to 19 digits in the same 9 bytes. So 18 digits cost no more than 10.
- A pin, a place on the map, is two columns: `Latitude` and `Longitude`, each a `decimal(9,6)`.
    - The 9 counts all the digits, and the 6 counts those after the point. Six decimals place a pin to about 10 cm.
    - Why not a `float`? It keeps the nearest number it can hold. That number is often a little different from yours. A `decimal` keeps exactly the digits you saved.
- A **moment** is a date and a time together, like when an order was placed. It is a `datetime2(0)` in UTC, with `Utc` in its name, like `PlacedAtUtc`. Amman is 3 hours ahead of UTC.
    - The 0 means whole seconds: no part of a second is kept.
- A time of day, with no date, is a `time(0)`, like `10:00`. It is Amman time, as on the store's door: never subtract 3 hours from it.
    - Its 0 means whole seconds too.
- A yes-or-no column is a `bit`. Its name asks a yes-or-no question, like `IsSoldOut`. It often starts with `Is`, `Has` or `Can`.
- A code is a small number, like a `tinyint`. Decision 1 below decides where its names live.

### The drawing

You design on a drawing first, and then build the database from it. You draw in **Mermaid**: a text format that GitHub shows as a picture. A Mermaid drawing is text, so your pull request shows every change to it.

Mermaid's `erDiagram` draws tables and the relationships between them. Two tables of the school, and the relationship line between them, are written like this:

````markdown
```mermaid
erDiagram
    Club {
        int Id PK
        nvarchar(50) Name
        tinyint MeetingDay
    }
    StudentClub {
        int Id PK
        int StudentId FK
        int ClubId FK
    }
    Club ||--o{ StudentClub : has
```
````

GitHub, and any Markdown app that knows Mermaid, draws it as this picture:

```mermaid
erDiagram
    Club {
        int Id PK
        nvarchar(50) Name
        tinyint MeetingDay
    }
    StudentClub {
        int Id PK
        int StudentId FK
        int ClubId FK
    }
    Club ||--o{ StudentClub : has
```

Each line inside the curly brackets is one column: first its type, then its name, then its keys. `PK` marks the primary key. `FK` marks a foreign key. `UK` marks a column with its own unique constraint. A column with two keys gets both, with a comma: `FK, UK`.

Some versions of Mermaid cannot read a comma inside a type. So in the drawing, write `decimal` alone, with no numbers after it. Your SQL keeps the full type, like `decimal(18,3)`.

Draw one relationship line for every foreign key. The table that is pointed at goes on the left. The table that holds the pointer column goes on the right.

- On the left, write `||` when the pointer column is `NOT NULL`. Write `|o` when it may be `NULL`.
- On the right, write `o{`: zero or many. When the pointer column has its own unique constraint, write `o|` instead: zero or one.
- A unique constraint on two columns, like `UNIQUE (StudentId, ClubId)`, gets no `UK` and changes no line. Write it as a comment on the column instead: `int ClubId FK "unique with StudentId"`.

Docs: https://mermaid.js.org/syntax/entityRelationshipDiagram.html

### The four decisions

Some parts of the story fit more than one design. Each way has a cost: a problem that comes with it. Choose on purpose. Write each decision under `## Decisions` in `design.md`, in these five parts:

```markdown
### Decision 1: How codes are stored

- The question:
- The ways I considered:
- My choice:
- Why:
- What it costs:
```

#### Decision 1: How codes are stored

Your design has codes or statuses: the status of an order, how Sarah pays, the kind of store, a customer's gender. In the database, a code is a small number. Where do its names live? Take the school's meeting day as the example. There are two ways, and both start with an **enum**: a C# list of names, each with its number.

```csharp
public enum MeetingDay : byte
{
    Sunday = 1,
    Monday = 2,
    Tuesday = 3,
    Wednesday = 4,
    Thursday = 5,
    Friday = 6,
    Saturday = 7
}
```

- **Way A: only the enum.** The column `Club.MeetingDay` holds `2`, and only your C# knows that 2 means Monday.
- **Way B: the enum, and a code table.** A **code table** holds one row for each number, with its name. Its `Id` is the code's own number, a `tinyint` with no IDENTITY. The column becomes a pointer column, `Club.MeetingDayId`, with a foreign key to the code table. Now SQL knows the names too:

```sql
CREATE TABLE MeetingDay
(
    Id tinyint NOT NULL PRIMARY KEY,
    Name nvarchar(20) NOT NULL
);

INSERT INTO MeetingDay (Id, Name)
VALUES (1, N'Sunday'), (2, N'Monday'), (3, N'Tuesday'), (4, N'Wednesday'),
       (5, N'Thursday'), (6, N'Friday'), (7, N'Saturday');

ALTER TABLE Club ADD CONSTRAINT FK_Club_MeetingDay FOREIGN KEY (MeetingDayId) REFERENCES MeetingDay(Id);
```

You may choose different ways for different codes, if you can say why.

#### Decision 2: Where the cart lives, and what happens at checkout

Read sections 5 and 6 of the story again. Then answer:

- Where is Sarah's cart kept: on her phone, or in your database? Copy the sentence of the story that decides it.
- Which tables hold the cart?
- Sarah taps Place order. Which rows are made, which values are copied, and which rows are deleted? List it step by step.

#### Decision 3: What the order keeps

A store can change its prices at any time. In section 10, the Classic Burger costs 5.000 now. But Sarah's first order must still say 4.500: the price she paid. So an order keeps a copy of some values, as they were when Sarah ordered. This copy is called a **snapshot**.

- List every value that your order keeps a copy of, with its table and column. The price is one of them: find the others.
- The menu says 5.000, and the order says 4.500. Is that one fact stored twice, or two different facts? Explain your answer with the rule "Each fact lives in one place".

#### Decision 4: When a store removes a product

In section 10, Grill House takes the Chicken Sandwich off its menu forever. But Sarah's second order must still show it: "Chicken Sandwich, with ketchup, 3.750". In the story, "sold out" and "taken off the menu" are different. A **sold-out** product stays on the menu, as in section 4. Sarah sees it, but cannot add it to her cart.

- What does your design do to the product's row?
- How does Sarah's second order still show the Chicken Sandwich?
- How does your design tell a sold-out product from one taken off the menu?

### The script that builds your database

Make a file named `create-database.sql` in `design`, and add the following inside of it:

```sql
USE master;
GO

IF DB_ID(N'MiniMyThings') IS NOT NULL
BEGIN
    ALTER DATABASE MiniMyThings SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE MiniMyThings;
END;
GO

CREATE DATABASE MiniMyThings COLLATE SQL_Latin1_General_CP1_CI_AS;
GO

USE MiniMyThings;
GO
```

These lines delete `MiniMyThings` if it is there, and build it again, new and empty. Their new words:

- `USE master` moves you to `master`, SQL Server's own database. You cannot delete a database while you are inside it.
- `GO` ends a **batch**: a group of lines that SQL Server reads and runs together. `USE MiniMyThings` must wait until the database exists, so it gets its own batch.
- `DB_ID(N'MiniMyThings')` gives the database's id, or `NULL` when it does not exist. `N'...'` is Unicode text, like an `nvarchar`: every language fits.
- `SET SINGLE_USER WITH ROLLBACK IMMEDIATE` closes every other connection to the database, like another open query window. It rolls back their open transactions. Then `DROP DATABASE` can delete it.
- `COLLATE` sets the database's **collation**: its rules for text. `SQL_Latin1_General_CP1_CI_AS` means:
    - `CI`, case-insensitive: `WHERE Name = 'grill house'` finds `Grill House`. `AS`, accent-sensitive: `é` is not `e`.
    - `Latin1` and `CP1`: a `varchar` column holds only Latin letters. An Arabic name in a `varchar` turns into `????`. That is why a name is an `nvarchar`.
    - Without `COLLATE`, a database takes its server's collation. A server installed on a Windows set to Arabic uses `Arabic_CI_AS`. So the script names its collation, and every laptop gets the same rules.

Below those lines, write one `CREATE TABLE` for every table in your drawing. Give every column its full type, and `NULL` or `NOT NULL`. After all the tables, write one `ALTER TABLE ... ADD CONSTRAINT` for every foreign key. Then write one for every unique constraint. A unique constraint can cover two columns together, like `UNIQUE (StudentId, ClubId)`.

### The script that plays the story

Your design is right only if it can keep the whole story. So you play it: every sign-up, cart and order of the story becomes SQL.

Make a file named `journey.sql` in `design`:

- Its first line is `USE MiniMyThings;`.
- If you have a code table of Way B, its rows come next.
- Then each section of the story gets a comment, like `-- 1. I sign up`. Under the comment go the `INSERT`, `UPDATE` and `DELETE` statements of that section.
- The database starts empty, so you know every `Id`: each table's first row gets 1, the next gets 2. Write those numbers in your pointer columns. A failed `INSERT` can still use up an `Id`. So after an error, fix it, then run `create-database.sql` and `journey.sql` again.

The story does not give every value. Use these:

| What | Value |
|---|---|
| Sarah's Home pin | latitude 31.995012, longitude 35.836104 |
| Sarah's Work address | Amman, Shmeisani, Al-Shareef Naser Street, building 18, floor 5, no note for the driver |
| Sarah's Work pin | latitude 31.972055, longitude 35.898971 |
| Grill House's pin | latitude 31.993120, longitude 35.841006 |
| The driver | Ahmad Khalil, phone 0786660001 |
| The first order, in Amman time | placed 2026-11-05 at 19:30, accepted at 19:32, picked up at 19:50, delivered at 20:05 |
| The second order, in Amman time | placed 2026-11-12 at 13:15, accepted at 13:16, picked up at 13:30, delivered at 13:45 |

Your database keeps moments in UTC. So subtract 3 hours from every time in the table.

In section 6 of the story, Sarah places her first order. Copy her cart's rows into the order's tables with `INSERT … SELECT`: it copies rows from one table into another, in one statement.

In section 10 of the story, Grill House takes the Chicken Sandwich off its menu. First, open another query window, and run `USE MiniMyThings;` in it. A new window may be connected to another database, like `master`. Then try a real `DELETE` of the Chicken Sandwich's row there. Write what SQL Server answers under Decision 4. Then add to `journey.sql` the change that your Decision 4 chose.

### The check queries

A **check query** proves that your tables really hold the story. It is a `SELECT` in `journey.sql`, at the end of a section of the story. It must give exactly the value below. Another value means a mistake in your design, or in your script.

**After section 4:**

- The stores Sarah can order from on 2026-11-05 at 19:30, Amman time → Grill House. A store counts when it is open and not paused. It also needs a product she can buy.

**After section 5:**

- The cart's products: each product's price times its quantity, added up → 11.500.
- The cart's options: each option's price times its line's quantity, added up → 2.000.

**After section 6:**

- Sarah's cart lines → 0.
- The lines of the first order → 3 lines: two Classic Burgers, and one line of 2 Fries.

**After section 10:**

- Each order's products, options and delivery fee → order 1: 11.500 + 2.000 + 1.000 = 14.500. Order 2: 4.500 + 0.000 + 1.000 = 5.500. These are the totals in the story.
- The two burgers of the first order, each with its options → 6.500 and 4.500.
- The menu of Grill House now → Classic Burger 5.000, Fries 1.250, Cola 0.750.
- The lines of the second order → Chicken Sandwich 3.750 with Ketchup, and Cola 0.750.

### The defense

This part ends with a talk: the **design defense**. Your mentor asks you questions about your tables. It goes like this:

1. You open `design.md` on GitHub, with your drawing.
2. You explain your design in 5 minutes: your tables, and your four decisions. For each table, say which sentence of the story it keeps.
3. Your mentor asks "what if" questions. Many start from the story. Some are new.
4. When a question shows a weak spot in your design, say so. Write it down. Fix it after the talk, in all your files.

### Your task

1. Start the branch `day-00-design`, the Part 0 way.
2. Read `Customer-Journey.md` once, from start to end. Copy it into `design`.
3. Make `design/design.md` with a heading `## Tables`, and your Mermaid drawing under it. Draw every table, with every column, its type and its keys. Draw one relationship line for every foreign key. Push it, and open `design.md` on GitHub, on the branch `day-00-design`: the drawing must show, with no error.
4. Add `## Decisions` to `design.md`, with the four decisions, each in its five parts. When a decision changes your tables, change your drawing too.
5. Write `design/create-database.sql`, and run it twice: both runs must end with no error. Then run `SELECT name FROM sys.tables;` and `SELECT name FROM sys.foreign_keys;`. You must see one name for every table and every relationship line of your drawing.
6. Write `design/journey.sql`. Run `create-database.sql`, then `journey.sql`. Both must run with no error, and every check query must give its value. Commit and push.
7. Ask your mentor for the defense. While you wait for it, you may start Part 2: it does not use your design.
8. After the talk, fix every weak spot in all your files. Run both scripts from zero again. Then open the pull request, review it, and merge it.

---

## Part 2 — Harder SQL, on a practice database

**Your goal:** answer six real questions of a delivery company, with SQL on a practice database.

Branch: `day-00-sql`. Make a folder named `sql` at the root of your repository.

### The practice database

`practice-database.sql` builds a small database named `PracticeDelivery`: 12 customers, 22 addresses, 6 stores, 6 drivers, 5 licenses, 7 vehicles and 60 orders. Run the whole file in SSMS. Run it again at any time to reset the database: it deletes `PracticeDelivery` and builds it again.

Its tables have no foreign keys yet. Make a file named `practice-keys.sql` in `sql`, and add the following inside of it:

```sql
USE PracticeDelivery;

UPDATE [Order] SET DriverId = 3 WHERE Id = 21;

ALTER TABLE [Order] ADD CONSTRAINT FK_Order_Customer FOREIGN KEY (CustomerId) REFERENCES Customer(Id);
ALTER TABLE [Order] ADD CONSTRAINT FK_Order_Store FOREIGN KEY (StoreId) REFERENCES Store(Id);
ALTER TABLE [Order] ADD CONSTRAINT FK_Order_Driver FOREIGN KEY (DriverId) REFERENCES Driver(Id);
ALTER TABLE [Order] ADD CONSTRAINT FK_Order_Address FOREIGN KEY (DeliveryAddressId) REFERENCES Address(Id);
ALTER TABLE Store ADD CONSTRAINT FK_Store_Address FOREIGN KEY (AddressId) REFERENCES Address(Id);
ALTER TABLE License ADD CONSTRAINT FK_License_Driver FOREIGN KEY (DriverId) REFERENCES Driver(Id);
ALTER TABLE Vehicle ADD CONSTRAINT FK_Vehicle_Driver FOREIGN KEY (DriverId) REFERENCES Driver(Id);
```

The `UPDATE` fixes order 21, which points at a driver that does not exist. When SQL Server adds a foreign key, it checks every row already in the table. So the keys can be made only after this fix. Run the file once, after `practice-database.sql`. From now on, a reset of the practice database means both files: `practice-database.sql`, then `practice-keys.sql`.

Know these facts about the practice data:

- Its times are Amman time, not UTC.
- `[Order].Status` is a code: 0 Pending, 1 In progress, 2 Delivered, 3 Cancelled. The money of an order is its `Price`.
- `Order` is a reserved word, so the table is always written `[Order]`.
- Its design breaks some rules of Part 1, on purpose. Do not copy it.

### The six questions

Make a file named `day-00-practice.sql` in `sql`. Write each answer in it, under a comment like `-- SQL 1`. Each question says what you must see.

**SQL 1 — The best customer of each store.** Each store wants to thank its best customer. For each store, show the customer who spent the most on its delivered orders. Show the store's name, the customer's name and that amount. When two customers spent the same, take the one with the smaller Id. `ROW_NUMBER()` gives each row a number, in the order of the `ORDER BY` inside `OVER (...)`. `PARTITION BY` starts the numbers again for each group. Number the rows inside each store with `ROW_NUMBER() OVER (PARTITION BY ...)`, in a CTE. A **CTE** (common table expression) is a query with a name. You write it first, after `WITH`. Then the next query uses its name like a table. You must see 5 rows. The row of Burger Spot shows Sarah Connor and 30.750.

**SQL 2 — How often one customer orders.** The marketing team asks how often Michael Brown orders. Show each of his orders, oldest first: its Id, its date, and the number of days since his order before it. Sort by the date, then by the `Id`: a sort that ends with the `Id` never ties. His first order shows `NULL` there. Use `LAG`. `LAG(column)` gives the value of that column in the row before. `OVER (...)` says what "before" means. You must see 6 rows, and the largest number of days is 60. Then show page 2 of his orders, in the same order. Each page holds 2 orders. Use `OFFSET ... FETCH NEXT`. For example, `OFFSET 5 ROWS FETCH NEXT 5 ROWS ONLY` skips 5 rows, and keeps the next 5. Both come at the end of the query, after `ORDER BY`. You must see orders 8 and 26.

**SQL 3 — Yesterday, by the calendar in Amman.** The store owners want yesterday's numbers, by their own calendar in Amman. The server's clock says 2026-04-30 22:00, in UTC. Keep that moment in a variable, `@NowUtc`. Compute every date that the query needs from it. Show how many orders were placed yesterday in Amman, and their money. Use a range that includes the first moment of the day. It stops right before the next day starts: `>= the start AND < the end`. You must see 11 orders.

**SQL 4 — The drivers with no order.** The operations team wants the drivers who never got an order. Write the query twice: first with `NOT IN`, then with `NOT EXISTS`. Keep your first `NOT IN` query, whatever it shows. The right answer has 2 drivers.

**SQL 5 — The drivers of each store, in one line.** Each store wants to know which drivers took its orders. Use every order that has a driver, in any status. For each store, show its name and the first names of those drivers. Put the names in one line, A to Z, each name once, like `Chris, Mark, Tom`. Use `STRING_AGG ... WITHIN GROUP`. You must see 5 rows.

**SQL 6 — A safe fix of real data.** The driver app did not work for an hour. All the in-progress orders of Shawarma Corner were delivered on 2026-04-30 at 20:45. Fix them: set their status to Delivered, and their `DeliveryTime` to that moment. Write one script that can never leave a transaction open:

1. Count the rows that the change must touch, into a variable, `@Expected`.
2. Start a transaction, and make the change. Keep the number of changed rows, from `@@ROWCOUNT`, in `@Changed`. `@@ROWCOUNT` holds the row count of the last statement that ran. So read it right after the `UPDATE`.
3. `COMMIT` only when `@Changed` equals `@Expected`. Else, `ROLLBACK`. Write both as real statements, never as a comment.
4. Roll back on any error too, with `SET XACT_ABORT ON` and a `TRY ... CATCH`.
5. End by showing the expected count, the changed count, and the word `Committed` or `Rolled back`.

You must see 4, 4 and `Committed`. Then reset the practice database.

**A script that starts a transaction must always end it itself.** A transaction **locks** the rows that it changes, until it ends. A transaction that stays open keeps its locks until its query window closes. Every other request that writes those rows waits until then.

### Good sources

- A CTE, with `WITH`: https://learn.microsoft.com/en-us/sql/t-sql/queries/with-common-table-expression-transact-sql
- The `OVER` clause: https://learn.microsoft.com/en-us/sql/t-sql/queries/select-over-clause-transact-sql
- `LAG`: https://learn.microsoft.com/en-us/sql/t-sql/functions/lag-transact-sql
- `OFFSET ... FETCH`, in the `ORDER BY` clause: https://learn.microsoft.com/en-us/sql/t-sql/queries/select-order-by-clause-transact-sql
- `STRING_AGG`: https://learn.microsoft.com/en-us/sql/t-sql/functions/string-agg-transact-sql
- `EXISTS`: https://learn.microsoft.com/en-us/sql/t-sql/language-elements/exists-transact-sql
- `TRY ... CATCH`: https://learn.microsoft.com/en-us/sql/t-sql/language-elements/try-catch-transact-sql
- `SET XACT_ABORT`: https://learn.microsoft.com/en-us/sql/t-sql/statements/set-xact-abort-transact-sql

### Your task

1. Start the branch `day-00-sql`. Make `sql/practice-keys.sql`, and reset the practice database.
2. Write the six answers in `sql/day-00-practice.sql`. Each must give what its question says.
3. Under `## Part 2` in `docs/day-00-ground.md`, answer two questions in one or two sentences each. SQL 4: how many rows did `NOT IN` show, and why? SQL 3: count again, with "yesterday" as the day before the date of `@NowUtc` itself. How many orders do you get, and why is that wrong?
4. Open the pull request, review it, and merge it.

---

## Part 3 — Your design, written as C# code

**Your goal:** a solution of three projects, and your design written as C# classes. One migration builds a new database, `YourApp`. It has the same columns and the same foreign keys as `MiniMyThings`.

Branch: `day-00-solution`.

**Code first** means this: you write C# classes, and EF Core builds the database from them. A **migration** is a C# file that EF Core writes for you. It holds the changes from one version of your classes to the next.

**Never change your tables by hand: change your classes, and let a migration change the tables.** Rows of test data are different: you may change them in SSMS.

### The solution

Run these commands at the root of your repository:

```
dotnet new sln -n YourApp --format sln
dotnet new webapi --use-controllers -o YourApp.Api
dotnet new classlib -o YourApp.Service
dotnet new classlib -o YourApp.Data
dotnet sln add YourApp.Api YourApp.Service YourApp.Data
dotnet add YourApp.Api reference YourApp.Service YourApp.Data
dotnet add YourApp.Service reference YourApp.Data
```

`--format sln` makes the classic `.sln` file. .NET 10 makes the newer `.slnx` file by default. Many tools still expect the classic one.

The references point one way: `YourApp.Api` uses `YourApp.Service` and `YourApp.Data`; `YourApp.Service` uses `YourApp.Data`; `YourApp.Data` uses nothing of yours. Each project has its own job:

- `YourApp.Api`: `Program.cs`, the settings files, the controllers and the middleware.
- `YourApp.Service`: the business rules, the services, their interfaces, the DTOs, the exceptions and the settings classes.
- `YourApp.Data`: the enums, the entities, `AppDbContext`, the configuration classes, the migrations and the interceptors.

Delete the files of the templates that you do not use: `Class1.cs` in `YourApp.Service` and in `YourApp.Data`, and `WeatherForecast.cs`, `Controllers/WeatherForecastController.cs` and `YourApp.Api.http` in `YourApp.Api`. Keep `appsettings.Development.json` and `Properties/launchSettings.json`.

Add the packages:

```
dotnet add YourApp.Data package Microsoft.EntityFrameworkCore.SqlServer --version "10.0.*"
dotnet add YourApp.Api package Microsoft.EntityFrameworkCore.Design --version "10.0.*"
```

EF Core 11 needs .NET 11, so every EF Core package stays on `10.0.*`. The build may show the warnings `NU1902` or `NU1903`. Each one says that a package has a known security problem. Then add the fixed version of the package that the warning names, like `dotnet add YourApp.Data package System.Security.Cryptography.Pkcs --version "10.0.*"`. Never hide a warning. `dotnet build` at the root must end with no error and no warning.

### The classes

Make four folders in `YourApp.Data`: `Enums`, `Entities`, `Configurations` and `Migrations`. `Migrations` stays empty until EF Core fills it.

**The enums.** Write one enum for every code of your design, in `YourApp.Data/Enums`, namespace `YourApp.Data.Enums`. Give each enum `: byte`, so its column is a `tinyint`. Start the numbers at 1. Then a value of 0 shows that nobody set it. For example, a design may have four: `Gender`, `OrderStatus`, `PaymentMethod` and `StoreType`. An order status that follows the story looks like this:

```csharp
namespace YourApp.Data.Enums;

public enum OrderStatus : byte
{
    Placed = 1,
    Accepted = 2,
    OnTheWay = 3,
    Delivered = 4,
    Declined = 5,
    Cancelled = 6
}
```

**The entities.** In C#, an **entity** is a class that EF Core maps to one table. Write one entity for every table of your design, in `YourApp.Data/Entities`, namespace `YourApp.Data.Entities`:

- The class has the name of its table. Each column becomes a property with the same name, in the same order.
- The types follow the columns. A `tinyint` is the enum, or a `byte`. A `bit` is a `bool`. A `time(0)` is a `TimeOnly`, and a `datetime2(0)` is a `DateTime`. A `decimal` stays a `decimal`. An `nvarchar` and a `varchar` are a `string`.
- A column that may be `NULL` gets a `?`, like `string? Floor`. A `string` with no `?` ends with `= null!;`.
- Each foreign key gives two **navigation properties**. The child gets one object, like `Customer Customer` on `Address`. The parent gets one list, like `List<Address> Addresses = new List<Address>();` on `Customer`. A pointer column with its own unique constraint gives one object at both ends: `Cart? Cart` on `Customer`.
- No `partial`, and no `virtual`.

**The context.** The context is the class that connects your code to your database. Every query starts from it. Make a file named `AppDbContext.cs` in `YourApp.Data`, with the class `AppDbContext : DbContext` in the namespace `YourApp.Data`. Its constructor takes `DbContextOptions<AppDbContext> options` and passes it to `base`. It has one `DbSet` for every table, named in the plural, like `Customers` and `CustomerOrders`. A `DbSet` is a table, seen from C#. Its `OnModelCreating` runs one line: `modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);`. That line finds every configuration class in the same project, and runs it. You write those classes next.

**The configuration classes.** Write one configuration class for every entity, in `YourApp.Data/Configurations`, named like `CustomerConfiguration`, each `: IEntityTypeConfiguration<T>`. Every type, length and constraint of your `create-database.sql` gets a line in a configuration class. Each class starts with `builder.ToTable("Customer");`, so the table name stays singular. Without it, EF Core names the table after its `DbSet`, like `Customers`. Then:

| What your SQL says | Its line in the configuration class |
|---|---|
| `nvarchar(50)` | `.HasMaxLength(50)` |
| `varchar(15)` | `.HasMaxLength(15).IsUnicode(false)` |
| `decimal(18,3)` | `.HasPrecision(18, 3)` |
| `decimal(9,6)` | `.HasPrecision(9, 6)` |
| `time(0)` and `datetime2(0)` | `.HasPrecision(0)` |
| A unique constraint | `builder.HasIndex(...).IsUnique();` |
| A foreign key | `builder.HasOne(...).WithMany(...).HasForeignKey(...)`, written in the child's class |
| A pointer column with its own unique constraint | `.WithOne(...)` and `.HasForeignKey<Child>(...)` |

The `Id`, the `int` and `bool` columns and the enums need no line: EF Core's conventions, its built-in default rules, cover them.

Your design may keep the names of a code in a table: Way B of Decision 1. Then give that table its rows in its configuration class, with `builder.HasData(...)`. Its `Id` is a `byte`, like the enum. It takes `.ValueGeneratedNever()`, because each code keeps a fixed number. The migration then writes those rows.

**End every relationship with `.OnDelete(DeleteBehavior.Restrict)`.** Your design's foreign keys refuse to delete a parent that still has children. For a required pointer column, EF Core's default does something else: it deletes the children too. Some tables can be reached by two such paths. For example, a delete of a `Customer` reaches `CustomerOrder` by two paths: directly through `CustomerId`, and through `Address`, then `DeliveryAddressId`. Then SQL Server refuses to build the database, with error 1785.

The business asks for one fact that the story does not have: an optional email for each customer, which no two customers share. Add `Email` to `Customer`, as `nvarchar(200) NULL`, with the line `builder.HasIndex(customer => customer.Email).IsUnique();`. EF Core makes this index skip the customers who have no email. It must: a unique index of SQL Server lets only one row hold `NULL`.

Docs: https://learn.microsoft.com/en-us/ef/core/modeling/ and https://learn.microsoft.com/en-us/ef/core/saving/cascade-delete

### The settings and the first migration

Write `YourApp.Api/appsettings.json` like this. On a Mac, use `Server=localhost;Database=YourApp;User Id=sa;Password=<your password>;TrustServerCertificate=True` as the connection string.

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=YourApp;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

Then make `YourApp.Api/appsettings.Example.json`: a copy of it, with `YourPassword` in place of any real password. In `Program.cs`, right under `builder.Services.AddOpenApi();`, register the context:

```csharp
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
```

Make the first migration, and read its SQL before it runs:

```
dotnet ef migrations add InitialCreate --project YourApp.Data --startup-project YourApp.Api
dotnet ef migrations script --project YourApp.Data --startup-project YourApp.Api --output docs/initial-create.sql
dotnet ef database update --project YourApp.Data --startup-project YourApp.Api
```

Three rules hold for every migration, from now on:

1. Never change a `.Designer.cs` file or `AppDbContextModelSnapshot.cs` by hand. EF Core writes them with each migration. `AppDbContextModelSnapshot.cs` holds your whole model, as your last migration left it. The next `migrations add` compares your code with it.
2. Once a migration reaches `main`, never remove it or change it. Make a new migration instead.
3. The tables are built only by `dotnet ef database update`. Never by hand in SSMS.

Docs: https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/

### Prove that the two databases match

1. Make a file named `compare-databases.sql` in `sql`. In it, write a query that compares the columns of both databases. Use `INFORMATION_SCHEMA.COLUMNS` and `EXCEPT`. `MiniMyThings.INFORMATION_SCHEMA.COLUMNS` starts with the name of a database. So one query reads two databases.
    - It shows each column's table, name, type and length, and its `NULL` rule.
    - It also shows `NUMERIC_PRECISION`, `NUMERIC_SCALE` and `DATETIME_PRECISION`. The last one holds the 0 of a `datetime2(0)`.
    - It shows only the rows that are in one database and not in the other.
2. Write a second query that does the same for the foreign keys: the child table, the pointer column, the parent table and the delete rule. Use `sys.foreign_keys` and `sys.foreign_key_columns`. Take the table and column names from each database's own `sys.tables` and `sys.columns`.
3. The column query may show only these rows: the two columns of the migration history table `__EFMigrationsHistory`, and the new `Customer.Email`. The key query must show no row.
4. Copy `design/journey.sql` to `sql/journey-code-first.sql`. Change its first line to `USE YourApp;`. If you have a code table of Way B, delete its INSERTs from the copy: the migration wrote those rows. Run it. Every check query must give the same value as in Part 1.

### The README, and a merge with a conflict

When two branches change the same lines of one file, Git shows a **conflict**. Make one yourself: you make both changes, one on each branch.

1. Commit your work on `day-00-solution`, and push it.
2. Start a new branch from a fresh `main`, named `readme-requirements`. Add this section at the end of `README.md`:

   ```markdown
   ## Requirements

   - The .NET 10 SDK
   - SQL Server 2025 on Windows, or SQL Server 2022 in Docker on a Mac
   - The EF Core tools: `dotnet tool install --global dotnet-ef --version "10.0.*"`
   ```

   Commit, push, open a pull request, and merge it. Delete the branch.
3. Go back to `day-00-solution`. Add this section at the end of `README.md`, and commit:

   ```markdown
   ## Run it

   1. Clone this repository.
   2. Copy `YourApp.Api/appsettings.Example.json` to `YourApp.Api/appsettings.json`. Write your own connection string into it.
   3. Build the database from the migrations, at the root of the repository: `dotnet ef database update --project YourApp.Data --startup-project YourApp.Api`
   ```
4. Merge `main` into your branch: `git checkout main`, `git pull`, `git checkout day-00-solution`, then `git merge main -m "Merge main into day-00-solution"`. Git shows a conflict in `README.md`.
5. Open `README.md`. Keep both sections, with `## Requirements` above `## Run it`. Remove every conflict marker: `<<<<<<<`, `=======` and `>>>>>>>`. Then run `git add README.md`, and `git commit -m "Merge main into day-00-solution"`. This commit is the merge commit. Push it.

Always solve a conflict on your laptop, never in the web editor of GitHub.

### Your task

1. Build the solution, the classes and the first migration. `dotnet build` ends with no warning.
2. Prove the match with the two queries and the journey.
3. Explain why every relationship ends with `Restrict`. Write one sentence, under `## Part 3` in `docs/day-00-ground.md`.
4. Make the conflict and solve it.
5. Open the pull request of `day-00-solution`, review it, and merge it.

---

## Part 4 — The Seeder: sample rows in one command

**Your goal:** a console project, `YourApp.Seeder`, that fills an empty database with the same sample rows.

Branch: `day-00-seeder`.

To try an API, you need rows in the database. A **Seeder** is a small program that writes those sample rows. It writes the same rows on every laptop. So you and your mentor see the same answers.

**Sample data goes only into an empty database.** Made-up rows look real. Once they are mixed into real rows, nobody can say which rows are real.

### The project

```
dotnet new console -o YourApp.Seeder
dotnet sln add YourApp.Seeder
dotnet add YourApp.Seeder reference YourApp.Data
dotnet add YourApp.Seeder package Microsoft.Extensions.Configuration.Json --version "10.0.*"
```

The Seeder uses `YourApp.Data` only. It has its own settings, because it is its own program:

1. Make `YourApp.Seeder/appsettings.json`, with only `ConnectionStrings:DefaultConnection`. It points at the same database as the Api.
2. Make `YourApp.Seeder/appsettings.Example.json`, a copy with `YourPassword` in place of any real password.
3. The Seeder reads its settings file from the folder of the built program, in `bin`. So the build must copy the file there. Open `YourApp.Seeder/YourApp.Seeder.csproj`, and add these lines right above `</Project>`:

   ```xml
   <ItemGroup>
     <None Update="appsettings.json" CopyToOutputDirectory="PreserveNewest" />
   </ItemGroup>
   ```

### What the Seeder does

`YourApp.Seeder/Program.cs` does six things, in this order:

1. It reads its settings with `new ConfigurationBuilder().AddJsonFile("appsettings.json").Build()`.
2. It reads the connection string. When the string is missing, it stops with this exception: `throw new InvalidOperationException("The connection string DefaultConnection is missing from appsettings.json.");`.
3. It makes the context by hand: `new DbContextOptionsBuilder<AppDbContext>()`, then `.UseSqlServer(connectionString)`, then `.LogTo(Console.WriteLine, new[] { DbLoggerCategory.Database.Command.Name }, LogLevel.Information)`, then `.Options`. `LogTo` prints every SQL command that EF Core sends. Then `using AppDbContext context = new AppDbContext(options);`.
4. It checks that the database is empty: no store and no customer. When it finds one, it prints `The database is not empty, so the Seeder writes nothing.`, and writes nothing.
5. It makes every row of the tables below as a C# object. It saves them all with one `SaveChangesAsync`.
6. It prints `The Seeder wrote 33 rows.`. `SaveChangesAsync` returns that number: the count of the rows it wrote.

### The sample rows

These rows come from the story, plus a second customer and a grocery store. Your design may keep a value in another column or table. Then put it there.

The customers:

| First name | Last name | Phone number | Email | Gender |
|---|---|---|---|---|
| Sarah | Haddad | 0795551234 | sarah.haddad@example.com | Female |
| Omar | Haddad | 0795551235 | omar.haddad@example.com | Male |

The addresses:

| Customer | Name | City | Area | Street | Building | Floor | Note for the driver | Latitude | Longitude |
|---|---|---|---|---|---|---|---|---|---|
| Sarah | Home | Amman | Khalda | Wasfi Al-Tal Street | 14 | 3 | The blue door, next to the pharmacy. | 31.995012 | 35.836104 |
| Sarah | Work | Amman | Shmeisani | Al-Shareef Naser Street | 18 | 5 | none | 31.972055 | 35.898971 |
| Omar | Home | Amman | Sweifieh | Wakalat Street | 7 | 2 | none | 31.956090 | 35.861530 |

The stores. The opening hours are the hours on the store's door, in Amman:

| Name | Kind | Latitude | Longitude | Opens | Closes | Paused | Delivery fee |
|---|---|---|---|---|---|---|---|
| Grill House | Restaurant | 31.993120 | 35.841006 | 10:00 | 23:00 | no | 1.000 |
| Fresh Market | Grocery | 31.990500 | 35.870200 | 08:00 | 22:00 | no | 0.500 |

The menu sections and their products:

| Store | Section, in its order | Product | Price | Sold out |
|---|---|---|---|---|
| Grill House | 1 Burgers | Classic Burger | 4.500 | no |
| Grill House | 2 Sandwiches | Chicken Sandwich | 3.750 | no |
| Grill House | 3 Sides | Fries | 1.250 | no |
| Grill House | 4 Drinks | Cola | 0.750 | no |
| Fresh Market | 1 Dairy | Milk | 1.100 | no |
| Fresh Market | 1 Dairy | Eggs | 2.400 | yes |

The option groups of Grill House, with their options:

| Option group | Smallest number of options | Largest number of options | Options, with their extra price |
|---|---|---|---|
| Size | 1 | 1 | Regular 0.000, Large 1.500 |
| Extras | 0 | 3 | Cheese 0.500, Pickles 0.000, Jalapeños 0.350 |
| Sauce | 0 | 2 | Garlic 0.000, Ketchup 0.000, Spicy mayo 0.000 |

The Classic Burger shows Size, Extras and Sauce. The Chicken Sandwich shows Sauce. The other products show no option group.

That is 33 rows: 2 customers, 3 addresses, 2 stores, 5 menu sections and 6 products. The rest are 3 option groups, 8 options, and 4 links between products and groups. A design with other tables may write another number of rows. Then write your number, and why, under `## Part 4`.

### The README

Rewrite the `## Run it` section of `README.md` with these four steps:

1. Clone this repository.
2. Copy `YourApp.Api/appsettings.Example.json` to `YourApp.Api/appsettings.json`, and `YourApp.Seeder/appsettings.Example.json` to `YourApp.Seeder/appsettings.json`. Write your own connection string into both.
3. Build the database from the migrations, at the root of the repository: `dotnet ef database update --project YourApp.Data --startup-project YourApp.Api`
4. Fill it with sample data, at the root of the repository: `dotnet run --project YourApp.Seeder`. The Seeder writes only into an empty database.

### Your task

1. Your database still holds the journey of Part 3. Empty it: `dotnet ef database drop --force --project YourApp.Data --startup-project YourApp.Api`, then the `database update` command.
2. Build the Seeder. Run it with `dotnet run --project YourApp.Seeder`, at the root. It must print `The Seeder wrote 33 rows.`, or your own number.
3. Run it again. It must print `The database is not empty, so the Seeder writes nothing.`.
4. In the log, count the `Executed DbCommand` lines, and compare that number with the rows. Then explain why one `SaveChangesAsync` saves all rows or none. Write one sentence, under `## Part 4` in `docs/day-00-ground.md`.
5. Update the README, then open the pull request, review it, and merge it.

---

## Part 5 — One base class: times and soft delete

**Your goal:** every table gets the same five columns from one class. One interceptor stamps the times and turns every delete into a soft delete. One filter hides the deleted rows from every query.

Branch: `day-00-base-entity`.

Three ideas are new here:

- A **soft delete** keeps the row, and only marks it as deleted. Old orders still find the product that they point at.
- An **interceptor** is a class that EF Core calls right before it saves. So one class can stamp every row, in every save. No service has to remember it.
- A **query filter** is a condition. EF Core adds it to every query of one table. So no query has to remember to skip the deleted rows.

**Write a rule once, in one place, and no service can forget it.**

### The base class

Make a file named `BaseEntity.cs` in `YourApp.Data/Entities`, and add the following inside of it:

```csharp
namespace YourApp.Data.Entities;

public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
}
```

`BaseEntity` gets no table of its own: it has no `DbSet` and no configuration class. `abstract` means that nobody can make a `BaseEntity` with `new`. Its five properties become five columns of every table.

1. Make every entity inherit `BaseEntity`, and delete its own `Id`. A code table of Way B does not inherit `BaseEntity`: it keeps its `byte` `Id`. Your Decision 4 may have given a table a deleted flag, like `Product.IsDeleted`. The base class takes its place. Its name is `IsDeleted` everywhere.
2. In the configuration class of every `BaseEntity`, under `ToTable`, give `CreatedAtUtc` a database default. Name the lambda's parameter after the entity, like `customer`: `builder.Property(customer => customer.CreatedAtUtc).HasDefaultValueSql("SYSUTCDATETIME()");`. Then a row that SQL writes, with no time, still gets one. Give the three times `.HasPrecision(0)` too, so each one is a `datetime2(0)`.
3. Make the migration: `dotnet ef migrations add AddBaseEntity --project YourApp.Data --startup-project YourApp.Api`. Read its `Up` method, then run `database update`.

### The interceptor

Make a folder named `Interceptors` in `YourApp.Data`. Make the class `AppSaveChangesInterceptor : SaveChangesInterceptor` in it. It overrides `SavingChanges` and `SavingChangesAsync`. The context **tracks** each entity that it read or that you added, with its state: added, changed, deleted or unchanged. Both methods run the same code, for every `BaseEntity` that the context tracks:

- A new row (`EntityState.Added`) gets `CreatedAtUtc = DateTime.UtcNow`.
- A changed row (`EntityState.Modified`) gets `UpdatedAtUtc = DateTime.UtcNow`.
- A row to delete (`EntityState.Deleted`) becomes `EntityState.Modified`, with `IsDeleted = true` and `DeletedAtUtc = DateTime.UtcNow`. So `Remove` never sends a real `DELETE`.

Give it to every context. In `YourApp.Api/Program.cs`, add `.AddInterceptors(new AppSaveChangesInterceptor())` after `UseSqlServer(...)`. In the Seeder, add the same call to the options builder.

No service ever sets `CreatedAtUtc`, `UpdatedAtUtc` or `DeletedAtUtc` by hand. The interceptor is the only place.

Docs: https://learn.microsoft.com/en-us/ef/core/logging-events-diagnostics/interceptors

### The query filter

Under each `CreatedAtUtc` line, add the filter, with the same parameter name: `builder.HasQueryFilter(customer => !customer.IsDeleted);`. From now on, every query of that table skips its deleted rows. A query still sees them when you add `IgnoreQueryFilters()` to it.

The Seeder's empty check of Part 4 counts two tables: stores and customers. A deleted store is still a row, so both counts must see deleted rows. Add `IgnoreQueryFilters()` to both.

Docs: https://learn.microsoft.com/en-us/ef/core/querying/filters

### Prove it

1. Add a few lines of trial code at the end of the Seeder's `Program.cs`. It changes the price of the Fries, and saves. Then it removes the Cola with `context.Products.Remove(...)`, and saves. Then it prints two counts of the products: one with the filter, and one with `IgnoreQueryFilters()`.
2. Rebuild the database: `database drop`, `database update`, then the Seeder. It writes its 33 rows, then runs the trial code.
3. The two counts are 5 and 6.
4. In SSMS, look at both rows. The Fries have an `UpdatedAtUtc`. The Cola is still in the table, with `IsDeleted` 1 and a `DeletedAtUtc`.
5. Delete the trial code from `Program.cs`, and rebuild the database once more.

### Your task

1. Build the base class, the interceptor and the filter.
2. Do the five steps of "Prove it". Before step 5, find the `UPDATE` of the Cola in the SQL log: `Remove` sent no `DELETE`.
3. Explain why a soft delete keeps Sarah's old orders whole. Write one sentence, under `## Part 5` in `docs/day-00-ground.md`.
4. Open the pull request, review it, and merge it.

---

## Part 6 — The API: stores, menus and addresses

**Your goal:** an API that answers with DTOs. It shows the stores, and a store's menu with its option groups. A customer can read, add, change and delete their addresses. Every service sits behind an interface, and every failure answers in one shape.

Branch: `day-00-api`.

A **DTO** (data transfer object) is a small class that only carries data. Requests bring DTOs in, and answers send DTOs out. **Your API sends DTOs, never entities.** An entity is the shape of a table. A DTO is the shape of an answer. Each one can change without breaking the other. And no column leaves the API by accident.

### Your route style: a choice

A **route** is the URL path of an endpoint, like `/v1/Stores/GetMenu`. Teams write routes in two styles, and both are common. Choose one, and use it for every endpoint.

- **The action style**, also called **RPC** (remote procedure call). The route names the version, the controller and the action, like a method call: `GET /v1/Stores/GetMenu?storeId=1`. Every id goes in the query string, with `[FromQuery]`. The examples in this file use this style.
- **The REST style.** The route names things, and the HTTP verb says what to do with them: `GET /v1/stores/1/menu`. An id goes in the path, with `[FromRoute]`. For one customer address, `GET /v1/addresses/3` reads it, `PUT /v1/addresses/3` changes it, and `DELETE /v1/addresses/3` deletes it. Most public APIs use this style.

In both styles:

- Each controller has a fixed route, like `[Route("v1/Stores")]`, with no `[controller]` or `[action]` token. The route stays written in the code, where a search finds it.
- A `POST` answers 201, with an empty body: `CreatedAtAction(..., null)`. Its `Location` header points at the new item. A `PUT` and a `DELETE` answer 204: `NoContent()`.
- A read returns `Task<ActionResult<T>>`. A write returns `Task<IActionResult>`.

The JSON is camelCase, the default of ASP.NET Core: like PascalCase, but the first letter is small, as in `storeId`.

### The endpoints

| Verb | Route | Request body | Answer |
|---|---|---|---|
| GET | `/v1/Stores/GetStores` | none | 200, `List<StoreDto>` |
| GET | `/v1/Stores/GetMenu?storeId=` | none | 200, `StoreMenuDto`; 404 |
| GET | `/v1/Customers/GetAddresses?customerId=` | none | 200, `List<AddressDto>`; 404 |
| GET | `/v1/Customers/GetAddress?addressId=` | none | 200, `AddressDto`; 404 |
| POST | `/v1/Customers/AddAddress?customerId=` | `SaveAddressDto` | 201 and a `Location`; 400; 404 |
| PUT | `/v1/Customers/ChangeAddress?addressId=` | `SaveAddressDto` | 204; 400; 404 |
| DELETE | `/v1/Customers/DeleteAddress?addressId=` | none | 204, a soft delete; 404 |

In the REST style, the same seven use `/v1/stores`, `/v1/stores/{storeId}/menu`, `/v1/customers/{customerId}/addresses` and `/v1/addresses/{addressId}`.

`GetStores` lists every store, open or closed.

The DTOs go in `YourApp.Service/Dtos`, namespace `YourApp.Service.Dtos`, one class per file:

- `StoreDto`: `Id`, the store's name, `OpensAt`, `ClosesAt`, `DeliveryFee`.
- `StoreMenuDto`: `StoreId`, the store's name, and `Sections`, a `List<MenuSectionDto>` in the order of the sections.
- `MenuSectionDto`: `Name`, and `Products`, a `List<ProductDto>`.
- `ProductDto`: `Id`, `Name`, `Price`, `IsSoldOut`, and `OptionGroups`, a `List<OptionGroupDto>`.
- `OptionGroupDto`: `Id`, `Name`, `MinOptions`, `MaxOptions`, and `Options`, a `List<ProductOptionDto>`.
- `ProductOptionDto`: `Id`, `Name`, `ExtraPrice`.
- `AddressDto`: `Id`, `Name`, `City`, `Area`, `Street`, `BuildingNo`, `Floor` (a `string?`), `Latitude`, `Longitude`.
- `SaveAddressDto`: the same, with no `Id`. Its checks are below, under "Request validation".

Both address DTOs leave out the note for the driver: stretch goal 4 adds it.

A sold-out product still shows on the menu, with `IsSoldOut` true. A deleted product never shows: the query filter of Part 5 hides it. Read the whole menu in one query, with `Select`. The log then shows a warning with the number `20504`. It says that this one query loads several lists at once. A warning is not an error: leave the query as it is.

### Services behind interfaces

ASP.NET Core builds every object that a class asks for in its constructor. This is **dependency injection**. A line in `Program.cs` registers each class: it says which class to build, and how long one object lives. That time is its **lifetime**:

- **Transient**: a new object each time.
- **Scoped**: one object for each request.
- **Singleton**: one object for the whole app.

`AppDbContext` is scoped: one context for each request. So a class that holds the context is scoped too. **A singleton must never hold a scoped service, like the context.**

1. Make two services, `StoreService` and `AddressService`. Put them in the root of `YourApp.Service`, namespace `YourApp.Service`, each one behind its interface. `IStoreService` has `GetStores` and `GetMenu`. `IAddressService` has `GetCustomerAddresses`, `GetAddress`, `AddAddress`, `ChangeAddress` and `DeleteAddress`.
2. Register each one with its interface: `builder.Services.AddScoped<IStoreService, StoreService>();`, and the same for `IAddressService`.
3. `StoresController` asks for `IStoreService`, and `CustomersController` asks for `IAddressService`. A controller only takes the request, calls its service, and answers. It holds no `if` and no `NotFound()`.

Docs: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/dependency-injection

### Every failure in one shape

A service says what went wrong with an exception. **It never chooses the status code.** The Api turns each kind of exception into its status code, in one place.

1. Make the folder `YourApp.Service/Exceptions`. Put two classes in it: `AppException`, which is `abstract` and has `protected AppException(string message) : base(message)`; and `NotFoundException : AppException`. A service throws like this: `throw new NotFoundException($"Store {storeId} was not found.");`.
2. Make the folder `YourApp.Api/Middleware`, with the class `ExceptionMiddleware`. A **middleware** is a class that runs for every request, before and after the endpoint. Its constructor takes `RequestDelegate next` and `ILogger<ExceptionMiddleware> logger`. Its method `public async Task Invoke(HttpContext context)` calls `next` inside a `try`.
3. It catches `AppException` first. It picks the status code from the exception's type: `NotFoundException` gives 404. Any other child of `AppException` gives 500, with its own message. It logs a warning.
4. Then it catches every other `Exception`. It logs an error with the whole exception and the request's traceId. It answers 500 with the title `Something went wrong. Give the traceId to support.`. It never sends the stack trace.
5. It answers with a `ProblemDetails`: the standard JSON shape of an error. It sets `Status` and `Title`, and adds `problem.Extensions["traceId"] = Activity.Current?.Id ?? context.TraceIdentifier;`. A **traceId** names this one request, so support can find it in the log. It writes it with `WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json")`.
6. Add it first to the pipeline: the steps that every request goes through. Put `app.UseMiddleware<ExceptionMiddleware>();` right under `var app = builder.Build();`.

A 404 then looks like this: `{"title":"Store 99 was not found.","status":404,"traceId":"00-..."}`.

Docs: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/middleware/

### Request validation

Put data annotations on `SaveAddressDto`: attributes from `System.ComponentModel.DataAnnotations` that each set one rule. `Name`, `City` and `Area` get `[Required]` and `[MaxLength(50)]`. `Street` gets `[Required]` and `[MaxLength(100)]`. `BuildingNo` gets `[Required]` and `[MaxLength(10)]`. `Floor` gets `[MaxLength(10)]`. `Latitude` gets `[Range(-90.0, 90.0)]`, and `Longitude` gets `[Range(-180.0, 180.0)]`.

`[ApiController]` checks them before the action runs. It answers 400, with the name of each wrong field. That answer is a `ProblemDetails` too, with two more fields: `type`, and `errors`.

Entity configuration protects the table, and request validation names the wrong field. You need both. A latitude of 319.58210 fits in a `decimal(9,6)`, so the table alone would save it. Only the `[Range]` refuses it.

Docs: https://learn.microsoft.com/en-us/aspnet/core/mvc/models/validation

### Swagger, and the SQL in the log

1. Add Swagger UI, a page that lists your endpoints and calls them: `dotnet add YourApp.Api package Swashbuckle.AspNetCore.SwaggerUI --version 10.3.1`. In Development only, after `app.MapOpenApi();`, add `app.UseSwaggerUI(options => { options.SwaggerEndpoint("/openapi/v1.json", "YourApp"); });`.
2. In `YourApp.Api/appsettings.json` and its Example file, add `"Microsoft.EntityFrameworkCore": "Warning"` to `Logging:LogLevel`.
3. In `YourApp.Api/appsettings.Development.json`, add `"Microsoft.EntityFrameworkCore.Database.Command": "Information"` to `Logging:LogLevel`. Now the SQL of every query shows in the log, in Development only.
4. Start the API with `dotnet run --project YourApp.Api`. It runs the `http` profile. Open `/swagger` on the port that it prints.
5. Add step 5 to the `## Run it` of the README: "Start the API, at the root of the repository: `dotnet run --project YourApp.Api`. Then open `/swagger`, on the port that it prints."

### Your task

1. Build the seven endpoints, and add step 5 to the README.
2. Call each one with Swagger, and check its answer:
    - `GetStores` answers 2 stores.
    - Grill House's menu has 4 sections, and the Classic Burger shows 3 option groups.
    - Fresh Market's menu shows the Eggs as sold out.
    - Add, change and delete a new address of your own. Keep Sarah's two: Part 7 uses her Home.
3. Make four failures on purpose:
    - the menu of store 99;
    - a new address with a latitude of 319.58210;
    - the details of an address that you deleted;
    - `StoreService` registered with `AddSingleton`, as a short trial. This one stops the API at startup.
4. Under `## Part 6` in `docs/day-00-ground.md`, write your route style, and why you chose it. Then write, in one sentence, why the context must be scoped.
5. Put the `AddScoped` line back. Open the pull request, review it, and merge it.

---

## Part 7 — Your API calls another API: the road route

**Your goal:** a new endpoint with the road distance and time from a store to an address. It asks another API, OSRM. When OSRM fails or is too slow, your API still answers, with an estimate.

Branch: `day-00-route`.

**OSRM** is a free program that finds routes on the roads of OpenStreetMap. OpenStreetMap is a free map of the world. You use a test server that a group named FOSSGIS runs: `routing.openstreetmap.de`. A test server is free for a learning project, but not for a real app. Its rules: send at most one request per second, and a User-Agent that names your app. Give credit to OpenStreetMap. A **User-Agent** is a header of the request. It names the program that sends it.

This command asks OSRM for one route by car, from Grill House to Sarah's Home. Longitude comes first in each pin. On a Mac, type `curl` in place of `curl.exe`:

```
curl.exe -A "YourApp/1.0 (a learning project)" "https://routing.openstreetmap.de/routed-car/route/v1/driving/35.841006,31.993120;35.836104,31.995012?overview=false"
```

The answer holds `"code":"Ok"` and a list of `routes`. Each route has a `distance` in meters and a `duration` in seconds.

### The settings, as a class

A setting goes in `appsettings.json` for one of two reasons. A secret, like a password, stays out of Git. And a value that may change, like a fee, needs no new code. A restart is enough. Name the reason for each setting you add.

1. Add a section to `YourApp.Api/appsettings.json`, and the same to its Example file:

   ```json
   "RouteService": {
     "BaseAddress": "https://routing.openstreetmap.de/routed-car/",
     "TimeoutSeconds": 5,
     "EstimateSpeedKmPerHour": 30
   }
   ```

2. Make the folder `YourApp.Service/Options`, with the class `RouteServiceOptions`, namespace `YourApp.Service.Options`. It has three properties, with checks: `BaseAddress` (a `string`, `[Required]`), `TimeoutSeconds` (an `int`, `[Range(1, 60)]`) and `EstimateSpeedKmPerHour` (an `int`, `[Range(5, 100)]`).
3. Register it, so the API checks it when it starts:

   ```csharp
   builder.Services.AddOptions<RouteServiceOptions>()
       .Bind(builder.Configuration.GetSection("RouteService"))
       .ValidateDataAnnotations()
       .ValidateOnStart();
   ```

4. A class reads its settings by asking for `IOptions<RouteServiceOptions>` in its constructor. No service reads `IConfiguration`.

**A class asks for its settings as a class, checked when the API starts.** This is the **options pattern**. Docs: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration/options

### The typed client

A **typed client** is a class that owns one `HttpClient` for one other API. ASP.NET Core builds that `HttpClient` for it, and reuses its connections. Never write `new HttpClient()` in a service.

1. In `YourApp.Service/Dtos`, add three DTOs that only the client uses:
    - `PinDto`: `Latitude` and `Longitude`;
    - `OsrmResponseDto`: `Code`, a `string`, and `Routes`, a `List<OsrmRouteDto>`;
    - `OsrmRouteDto`: `Distance` in meters and `Duration` in seconds, both `double`.
2. In the root of `YourApp.Service`, make the interface `IRouteClient`, with one method: `Task<OsrmResponseDto?> GetRoute(PinDto fromPin, PinDto toPin);`.
3. Next to it, make the class `RouteClient : IRouteClient`. Its constructor takes `HttpClient httpClient` and `IOptions<RouteServiceOptions> routeServiceOptions`. It sets the client's `BaseAddress`, its `Timeout` from `TimeoutSeconds`, and the User-Agent `YourApp/1.0 (a learning project)`.
4. `GetRoute` builds the URL `route/v1/driving/{longitude},{latitude};{longitude},{latitude}?overview=false`, with `CultureInfo.InvariantCulture`, so a decimal point is never a comma. Without it, C# writes each number by the laptop's region settings. French settings write a comma. Then `GetRoute` returns `await httpClient.GetFromJsonAsync<OsrmResponseDto>(url)`.
5. Register it: `builder.Services.AddHttpClient<IRouteClient, RouteClient>();`.

Docs: https://learn.microsoft.com/en-us/dotnet/core/extensions/httpclient-factory

### The endpoint, and its fallback

`GET /v1/Stores/GetRoute?storeId=&addressId=` answers a `StoreRouteDto`: `StoreId`, `AddressId`, `DistanceKm` (a `decimal`), `DurationMinutes` (an `int`) and `IsEstimate` (a `bool`). Round `DistanceKm` to 1 decimal, and `DurationMinutes` to the nearest minute. In the REST style, this endpoint is `GET /v1/stores/{storeId}/route?addressId=`.

1. Add `GetRoute(int storeId, int addressId)` to `IStoreService`. `StoreService` asks for `IRouteClient`, `ILogger<StoreService>` and `IOptions<RouteServiceOptions>` too.
2. A missing store or address throws `NotFoundException`.
3. Put a `try` around the one call to OSRM, with exactly two `catch` blocks. `HttpRequestException` means no server, or an error status. OSRM answers 400 when no road joins the two pins. `TaskCanceledException` means the timeout. Each one logs a warning that says why, and returns an estimate.
4. The **fallback** is an estimate: the straight line between the two pins, over the Earth: a ball with a radius of 6,371 km. The **haversine formula** finds it: https://en.wikipedia.org/wiki/Haversine_formula. Its time is that distance, driven at `EstimateSpeedKmPerHour`. Its `IsEstimate` is `true`.

**A fallback lets your API still answer, with a guess.** The answer must say so, and the log must say why.

Add a section `## Credits` at the end of the README: "Routes come from OSRM, on the server routing.openstreetmap.de. Map data © OpenStreetMap contributors: https://www.openstreetmap.org/copyright".

### Your task

1. Build the settings class, the client and the endpoint.
2. Ask for the route from Grill House to Sarah's Home. You must get a real route, with `isEstimate` false.
3. Change `BaseAddress` to a server that does not exist, like `https://no-such-server.example/`.
    - Start the API with `dotnet run --project YourApp.Api --no-build`, and ask again.
    - You must get an estimate, and a warning in the log.
    - With `--no-build`, the API runs the code that you built before. So a setting changed the app, with no new code and no new build. A restart was enough.
4. Delete `BaseAddress` from `appsettings.json`, and start the API. It must stop at once, with an error that names `BaseAddress`. Put it back, with the real URL: `https://routing.openstreetmap.de/routed-car/`.
5. Under `## Part 7` in `docs/day-00-ground.md`, name the reason for each setting of `RouteService`: a secret, or a value that may change.
6. Open the pull request, review it, and merge it.

---

## Part 8 — The cart, and its rules

**Your goal:** a cart that the API saves in the database. Each line follows the rules of the option groups. Prices are always today's prices. One cart holds the products of one store only.

Branch: `day-00-cart`.

The story decides where the cart lives: "My cart remembers." Sarah closes the app and opens it on her other phone. Her cart is still there. So the cart lives in your database, in the tables of your Decision 2. This file calls them `Cart`, `CartLine` and `CartLineOption`. One customer has one cart, and `Cart.StoreId` holds its store. If your design has no `Cart` table, add one now, with a migration. Give it a unique `CustomerId` and a `StoreId`. If your `Cart` has no `StoreId`, add it now, with a migration. The code of this part reads it.

### The endpoints

| Verb | Route | Request body | Answer |
|---|---|---|---|
| GET | `/v1/Carts/GetCart?customerId=` | none | 200, `CartDto` (empty when the cart has no line); 404 |
| POST | `/v1/Carts/AddLine?customerId=` | `AddCartLineDto` | 201 and a `Location` that points at the cart; 400; 404; 409; 422 |
| PUT | `/v1/Carts/ChangeQuantity?cartLineId=` | `ChangeCartLineDto` | 204; 400; 404 |
| DELETE | `/v1/Carts/RemoveLine?cartLineId=` | none | 204; 404 |
| DELETE | `/v1/Carts/EmptyCart?customerId=` | none | 204; 404 |

A customer has one cart, so `GetCart` finds it by the customer's id. The `Location` of a new line points at `GetCart`. In the REST style, these use `/v1/customers/{customerId}/cart`, `/v1/customers/{customerId}/cart/lines` and `/v1/cart-lines/{cartLineId}`.

The DTOs:

- `AddCartLineDto`: `ProductId` (`[Range(1, int.MaxValue)]`), `Quantity` (`[Range(1, 20)]`), `OptionIds` (a `List<int>`) and `Note` (a `string?`, `[MaxLength(200)]`).
- `ChangeCartLineDto`: `Quantity` (`[Range(1, 20)]`).
- `CartLineDto`: `CartLineId`, `ProductId`, `ProductName`, `Options` (the names, a `List<string>`), `Note`, `Quantity`, `UnitPrice`, and `LineTotal => UnitPrice * Quantity`.
- `CartDto`: `CustomerId`, `StoreId` (an `int?`), `StoreName` (a `string?`), `Lines`, `ItemsTotal => Lines.Sum(line => line.LineTotal)`, `DeliveryFee`, and `Total => ItemsTotal + DeliveryFee`.
- `NewCartLineDto`: every fact that a rule may read about a new line. It holds `ProductId`, `ProductName`, `IsSoldOut`, `StoreId`, `StoreName` and `StoreIsPaused`. It also holds the product's `OptionGroups` (a `List<OptionGroupDto>`), `ChosenOptionIds` and `Quantity`. Last comes `CartStoreId` (an `int?`).

`ICartService` has `GetCart`, `AddLine`, `ChangeQuantity`, `RemoveLine` and `EmptyCart`. `CartService` asks for `AppDbContext` and `IEnumerable<ICartLineRule>`, and `CartsController` asks for `ICartService`. The cart rules come below, under "The rules, one class each".

### Today's prices

**The cart keeps no price of its own.** `GetCart` reads each line's unit price in its query: the product's `Price`, plus the `ExtraPrice` of each chosen option. The delivery fee is the store's fee. So when a store changes a price, the cart shows the new price at once.

### The rules, one class each

Each rule is one class in the folder `YourApp.Service/CartRules`, namespace `YourApp.Service.CartRules`. Each one implements this interface, which goes in the same folder:

```csharp
public interface ICartLineRule
{
    void Check(NewCartLineDto newLine);
}
```

`AddLine` builds one `NewCartLineDto`. It runs every rule on it with a `foreach`, before it adds anything. The first rule that fails throws, and nothing is saved.

Add two children of `AppException`. In `ExceptionMiddleware`, `ConflictException` gives 409, and `BusinessRuleException` gives 422.

| Rule class | What it checks | When it fails |
|---|---|---|
| `SoldOutRule` | the product is not sold out | `BusinessRuleException`: `{ProductName} is sold out.` |
| `OptionsOfProductRule` | each chosen option is in a group of the product, and none is chosen twice | `BusinessRuleException`: `Option {optionId} is not an option of {ProductName}.` or `Choose each option only once.` |
| `GroupLimitsRule` | in each group, the number of chosen options is between its smallest and largest | `BusinessRuleException`: `Choose exactly {MinOptions} of {Name}.`, `Choose up to {MaxOptions} of {Name}.` or `Choose from {MinOptions} to {MaxOptions} of {Name}.` |
| `OneStoreRule` | the cart holds no product of another store | `ConflictException`: `Your cart holds products of another store. Empty your cart to order from {StoreName}.` |
| `PausedStoreRule` | the store has not paused its orders | `BusinessRuleException`: `{StoreName} has paused its orders.` |

Register the five rules as singletons, in the order of the table: `builder.Services.AddSingleton<ICartLineRule, SoldOutRule>();`, and so on. A rule keeps no data and asks for nothing. So one object for the whole app is enough. Register `CartService` as scoped. It asks for `IEnumerable<ICartLineRule>`. ASP.NET Core then gives it every registered rule, in that order.

A new rule is one new class and one new line in `Program.cs`. No old class changes. This is the **Open/Closed principle**, the O of SOLID: a class is open to new behavior, but closed to changes. SOLID is a set of five rules for classes that are easy to change.

### The cart row

- When the customer has no cart yet, `AddLine` makes one. Until then, `GetCart` answers an empty `CartDto`, like a cart with no line.
- `AddLine` gives the rules a `CartStoreId` only when the cart already has lines. So an empty cart accepts any store. Then it sets `cart.StoreId` to the new line's store.
- The store of a product comes through its menu section, like `product.MenuSection.StoreId`.
- Each `AddLine` adds a new line, even when the cart already holds that product.
- `RemoveLine` and `EmptyCart` remove the chosen options of each line too. These are soft deletes, through the interceptor.
- `EmptyCart` removes the lines, but never the `Cart` row. If it soft-deleted that row, the query filter would hide the row. Then the next `AddLine` would make a second cart. The unique index on `Cart.CustomerId` counts soft-deleted rows too. So that second cart would fail.
- A cart with no line has no store: `StoreId` and `StoreName` are `null`, and the fee and the total are 0.

### Your task

1. Build the five endpoints, the service and the five rules.
2. Fill Sarah's cart with the three lines of the story:
    - a Classic Burger, Large, with Cheese, Pickles and Garlic, and the note "MORE PICKLES";
    - a Classic Burger, Regular;
    - 2 Fries.

   Read the cart. Its lines must show 6.500, 4.500 and 2.500. Its items total is 13.500, its fee 1.000, and its total 14.500.
3. Try each rule once, and read its answer:
    - a Classic Burger with two sizes;
    - Fries with the option Large;
    - the Eggs;
    - a Milk, while the cart holds Grill House's food;
    - a Cola, while Grill House is paused.

   Pause it in SSMS, with `UPDATE Store SET IsPaused = 1 WHERE ...`. Set it back to 0 after.
4. Raise the price of the Fries in SSMS, and read the cart again. The new price must show. Set it back.
5. Empty the cart. In SSMS, the `Cart` row is still there, and its lines have `IsDeleted` 1.
6. Open the pull request, review it, and merge it.

---

## Part 9 — A stranger's test, and the final review

**Your goal:** a stranger can clone your repository and run it with the README alone. Then you check your repository against the list of everything that Day 0 builds.

Branch: `day-00-review`. Your fixes to the README go on it.

**A step that is not in the README is a step no stranger can do.**

### The stranger's test

A stranger has the tools of your README's `## Requirements`: SQL Server, the .NET SDK and the EF Core tools. A stranger has no copy of your database, and no `appsettings.json`: Git holds neither. So your README's `## Run it` builds both. The stranger copies the Example files, and writes their own connection string into the copies. Then `dotnet ef database update` builds the empty database from your migrations, and the Seeder fills it.

You play the stranger, on your own laptop:

1. Push the branch `day-00-review`. Then clone your repository into a new folder, outside your own: run `cd ~/projects`, then `git clone https://github.com/<your-user>/backend-portfolio.git stranger-test`. Run `cd stranger-test`, then `git checkout day-00-review`.
2. Follow only the `## Run it` section of your README, step by step. Do not look at your own folder.
3. In the two copied `appsettings.json` files, use the database name `YourAppClone`. Then your own database stays as it is. The Seeder must print the same number of rows as in Part 4.
4. Start the API of the clone. With Swagger, call every endpoint once, in this order:
    1. the stores;
    2. the menu of Grill House;
    3. the route from Grill House to Sarah's Home;
    4. Sarah's addresses;
    5. a new address for Sarah;
    6. its details, at the `Location` of that answer;
    7. a change of that address;
    8. its delete;
    9. a Large Classic Burger into Sarah's cart;
    10. Sarah's cart;
    11. a change of that line's quantity to 2;
    12. the delete of that line;
    13. the delete of the whole cart.
5. When a step fails, find out why. Fix the README, or the code, in your own folder, then commit and push it. In the clone, run `git pull`, and follow the fixed README. Then start that step again.

### The final review

Read each line of the **Definition of done** below. Check that your repository holds it. A line that is not true yet is work to finish first.

Then read your history: run `git log --oneline --no-merges` in your own folder. From Part 1 on, the first line of every commit must start with a verb. It must be under 60 characters.

### Your task

1. Do the stranger's test, and fix the README until every step works.
2. Do the final review.
3. Open the pull request of `day-00-review`, review it, and merge it.
4. Delete the folder `stranger-test`, and the database `YourAppClone`.
5. Tell your mentor that Day 0 is ready. Your mentor does the stranger's test on their own laptop. Then they review your repository with you.

---

## Definition of done

- [ ] The `backend-portfolio` repository on GitHub, with a solution at its root: `YourApp.Api`, `YourApp.Service` and `YourApp.Data`, whose references point one way, and the `YourApp.Seeder` console project.
- [ ] Your Mini-MyThings design, defended and fixed after the defense. It is built as code-first entities, with one configuration class each. Its foreign keys refuse a delete, and its migrations build the whole database.
- [ ] A `BaseEntity` with stamped times and soft delete. The `AppSaveChangesInterceptor` is used by both the Seeder and the API. A query filter hides deleted rows.
- [ ] A Seeder that fills an empty database with the same sample rows on every laptop.
- [ ] An API that answers DTOs, and is documented in Swagger: the stores, a store's menu with its option groups, and a customer's addresses. The customer can also add, change and delete them.
- [ ] One call to another API: the road route from a store to an address, from OSRM. A typed client asks for it, and `AddHttpClient` registers that client. When OSRM fails, or takes over 5 seconds, a straight-line estimate answers instead.
- [ ] Every service behind an interface, registered with the right lifetime.
- [ ] Settings read through the options pattern, and checked when the API starts. Request validation that names the field. One middleware that turns `AppException` and its children into status codes. Every error answers as a `ProblemDetails`.
- [ ] A working cart: lines with options checked against the group rules, and today's prices and totals. The rule: one store per cart.
- [ ] `appsettings.json` ignored by Git, and an `appsettings.Example.json` on GitHub, for the Api and the Seeder. The README's **Run it** takes a stranger from a fresh clone to a seeded database. Its last step starts the API.
- [ ] A branch and a pull request for each part from Part 1 on. One merge of `main` into a branch, with its conflict solved. Small commits, each with a first line that starts with a verb.
- [ ] The six answers of Part 2 in `sql/day-00-practice.sql`, each giving what its question says.
- [ ] `docs/day-00-ground.md`, with your route style and your answers of Parts 2 to 7.

---

## Stretch goals (optional: skipping them is not failure)

1. Add a `Directory.Build.props` at the root of your repository. The build adds this file's settings to every project in the folders below it.
    - It turns on `<Nullable>enable</Nullable>` and `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>` for all your projects.
    - With warnings as errors, a NuGet security warning (`NU1901` to `NU1904`) stops the build too. Fix it with the fixed version of the package that the warning names. Never hide it.
2. Add two CHECK constraints. A **CHECK constraint** refuses a row that fails a test.
    - A cart line's quantity must be above 0.
    - An option group's smallest number of options must not be bigger than its largest.
    - In a configuration class, a CHECK constraint looks like this: `builder.ToTable("CartLine", table => table.HasCheckConstraint("CK_CartLine_Quantity", "[Quantity] > 0"));`.
    - Prove that each one refuses a bad row in SSMS.
3. Write one more cart rule: a line holds at most 10 of one product. `NewCartLineDto` already holds the `Quantity`. Add the rule with one new class and one new line in `Program.cs`. Change no other class. Like the other rules, it checks new lines only.
4. Add the note for the driver to `SaveAddressDto` and `AddressDto`. Give it your column's length. Save an address with a note, and read it back.
