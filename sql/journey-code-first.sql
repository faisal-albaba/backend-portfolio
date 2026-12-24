USE OnMyWay;
GO

-- ============================================================================
-- Reference lookup setup
-- ============================================================================

INSERT INTO StoreType (TypeName, IsDeleted) VALUES
    (N'Restaurant', 0),
    (N'Grocery',    0),
    (N'Cafe',       0);

-- ============================================================================
-- 1. I sign up
-- ============================================================================

INSERT INTO [User] (PhoneNumber, FirstName, LastName, Gender, Email, IsDeleted)
VALUES
    ('0795551234', N'Sarah', N'Haddad', 2, NULL, 0); -- Id 1

-- ============================================================================
-- 2. I save my addresses
-- ============================================================================

-- Coordinates (Longitude, Latitude) for Sarah's Home (1), Sarah's Work (2), and Grill House (3)
INSERT INTO Coordinates (Longitude, Latitude, IsDeleted)
VALUES
    (35.836104, 31.995012, 0), -- Id 1: Sarah Home
    (35.898971, 31.972055, 0), -- Id 2: Sarah Work
    (35.841006, 31.993120, 0); -- Id 3: Grill House

INSERT INTO UserLocation (LocationName, City, Area, Street, BuildingNO, Floor, CoordinatesID, UserID, Notes, IsDeleted)
VALUES
    (N'Home', N'Amman', N'Khalda',    N'Wasfi Al-Tal Street',     N'14', N'3', 1, 1, N'The blue door, next to the pharmacy.', 0),
    (N'Work', N'Amman', N'Shmeisani', N'Al-Shareef Naser Street', N'18', N'5', 2, 1, NULL, 0);

-- ============================================================================
-- 3. I find a store
-- ============================================================================

-- Grill House (Store Id = 1, StoreTypeID = 1 [Restaurant], CoordinatesID = 3, DeliveryFee = 1.000)
INSERT INTO Store (Name, IsWorking, DeliveryFee, CoordinatesID, StoreTypeID, IsDeleted)
VALUES
    (N'Grill House', 1, 1.000, 3, 1, 0);

-- Opening hours: 10:00 to 23:00 every day (DayOfWeek 1 = Sunday ... 7 = Saturday)
INSERT INTO StoreWorkingHours (StoreID, DayOfWeek, OpensAt, ClosesAt, IsDeleted)
VALUES
    (1, 1, '10:00:00', '23:00:00', 0),
    (1, 2, '10:00:00', '23:00:00', 0),
    (1, 3, '10:00:00', '23:00:00', 0),
    (1, 4, '10:00:00', '23:00:00', 0),
    (1, 5, '10:00:00', '23:00:00', 0), -- Thursday (2026-11-05)
    (1, 6, '10:00:00', '23:00:00', 0),
    (1, 7, '10:00:00', '23:00:00', 0);

-- ============================================================================
-- 4. I look at the menu
-- ============================================================================

INSERT INTO [Section] (Name, IsDeleted)
VALUES
    (N'Burgers',    0),
    (N'Sandwiches', 0),
    (N'Sides',      0),
    (N'Drinks',     0);

INSERT INTO StoreSection (StoreID, SectionID, DisplayOrder, IsDeleted, DeletedAtUtc)
VALUES
    (1, 1, 1, 0, NULL),
    (1, 2, 2, 0, NULL),
    (1, 3, 3, 0, NULL),
    (1, 4, 4, 0, NULL);

INSERT INTO [Product] (StoreSectionID, Name, Price, IsAvailable, StockQuantity, IsDeleted, DeletedAtUtc)
VALUES
    (1, N'Classic Burger',   4.500, 1, 50, 0, NULL), -- Id 1
    (2, N'Chicken Sandwich', 3.750, 1, 50, 0, NULL), -- Id 2
    (3, N'Fries',            1.250, 1, 50, 0, NULL), -- Id 3
    (4, N'Cola',             0.750, 1, 50, 0, NULL); -- Id 4

INSERT INTO OptionGroup (Name, IsDeleted)
VALUES
    (N'Size',   0), -- Id 1
    (N'Extras', 0), -- Id 2
    (N'Sauce',  0); -- Id 3

INSERT INTO ProductOption (Name, IsDeleted)
VALUES
    (N'Regular',    0), -- Id 1
    (N'Large',      0), -- Id 2
    (N'Cheese',     0), -- Id 3
    (N'Pickles',    0), -- Id 4
    (N'Jalapeños',  0), -- Id 5
    (N'Garlic',     0), -- Id 6
    (N'Ketchup',    0), -- Id 7
    (N'Spicy mayo', 0); -- Id 8

-- Link each product to its option groups
INSERT INTO ProductAndOptionGroup (ProductID, OptionGroupID, MinQty, MaxQty, IsRequired, IsDeleted, DeletedAtUtc)
VALUES
    (1, 1, 1, 1, 1, 0, NULL), -- Classic Burger -> Size: exactly 1
    (1, 2, 0, 3, 0, 0, NULL), -- Classic Burger -> Extras: 0 to 3
    (1, 3, 0, 2, 0, 0, NULL), -- Classic Burger -> Sauce: 0 to 2
    (2, 3, 0, 2, 0, 0, NULL); -- Chicken Sandwich -> Sauce: 0 to 2

-- Link each option to its product and group
INSERT INTO ProductAndProductOption (ProductID, ProductOptionID, OptionGroupID, Price, IsDeleted, DeletedAtUtc)
VALUES
    -- Classic Burger: Size group
    (1, 1, 1, 0.000, 0, NULL), -- Regular
    (1, 2, 1, 1.500, 0, NULL), -- Large
    -- Classic Burger: Extras group
    (1, 3, 2, 0.500, 0, NULL), -- Cheese
    (1, 4, 2, 0.000, 0, NULL), -- Pickles
    (1, 5, 2, 0.350, 0, NULL), -- Jalapeños
    -- Classic Burger: Sauce group
    (1, 6, 3, 0.000, 0, NULL), -- Garlic
    (1, 7, 3, 0.000, 0, NULL), -- Ketchup
    (1, 8, 3, 0.000, 0, NULL), -- Spicy mayo
    -- Chicken Sandwich: Sauce group
    (2, 6, 3, 0.000, 0, NULL), -- Garlic
    (2, 7, 3, 0.000, 0, NULL), -- Ketchup
    (2, 8, 3, 0.000, 0, NULL); -- Spicy mayo

-- Check query after section 4: stores Sarah can order from on 2026-11-05 at 19:30 Amman time (Thursday = DayOfWeek 5)
SELECT s.Id, s.Name
FROM Store s
INNER JOIN StoreWorkingHours wh
    ON wh.StoreID = s.Id
   AND wh.DayOfWeek = 5
   AND wh.IsDeleted = 0
WHERE s.IsWorking = 1
  AND s.IsDeleted = 0
  AND CAST('19:30:00' AS time(0)) BETWEEN wh.OpensAt AND wh.ClosesAt
  AND EXISTS (
      SELECT 1
      FROM [Product] p
      INNER JOIN StoreSection ss ON p.StoreSectionID = ss.Id
      WHERE ss.StoreID = s.Id
        AND p.IsAvailable = 1
        AND p.StockQuantity > 0
        AND p.IsDeleted = 0
  );

GO

-- ============================================================================
-- 5. I fill my cart
-- ============================================================================

-- Sarah's cart header (Cart Id = 1, StoreId = 1)
INSERT INTO Cart (CustomerId, StoreId, IsDeleted, DeletedAtUtc)
VALUES
    (1, 1, 0, NULL);

-- Cart items (cart stores no prices of its own):
-- Line 1: 1 x Classic Burger (4.500) + Large (1.500) + Cheese (0.500) + Pickles (0.000) + Garlic (0.000), note "MORE PICKLES"
-- Line 2: 1 x Classic Burger (4.500) + Regular (0.000)
-- Line 3: 2 x Fries (1.250 each = 2.500)
INSERT INTO CartLine (CartId, ProductId, Quantity, Note, IsDeleted, DeletedAtUtc)
VALUES
    (1, 1, 1, N'MORE PICKLES', 0, NULL), -- CartLine Id 1
    (1, 1, 1, NULL,            0, NULL), -- CartLine Id 2
    (1, 3, 2, NULL,            0, NULL); -- CartLine Id 3

-- Cart options (no prices stored in CartLineOption)
INSERT INTO CartLineOption (CartLineId, ProductOptionId, IsDeleted, DeletedAtUtc)
VALUES
    (1, 2, 0, NULL), -- Large on Line 1
    (1, 3, 0, NULL), -- Cheese on Line 1
    (1, 4, 0, NULL), -- Pickles on Line 1
    (1, 6, 0, NULL), -- Garlic on Line 1
    (2, 1, 0, NULL); -- Regular on Line 2

-- Check queries after section 5 (computed from live Product & ProductAndProductOption prices)
SELECT COALESCE(SUM(p.Price * cl.Quantity), 0) AS CartProductsTotal
FROM CartLine cl
INNER JOIN Cart c ON cl.CartId = c.Id
INNER JOIN [Product] p ON cl.ProductId = p.Id
WHERE c.CustomerId = 1 AND cl.IsDeleted = 0;

SELECT COALESCE(SUM(ppo.Price * cl.Quantity), 0) AS CartOptionsTotal
FROM CartLineOption clo
INNER JOIN CartLine cl ON clo.CartLineId = cl.Id
INNER JOIN Cart c ON cl.CartId = c.Id
INNER JOIN ProductAndProductOption ppo
    ON ppo.ProductID = cl.ProductId
   AND ppo.ProductOptionID = clo.ProductOptionId
WHERE c.CustomerId = 1 AND cl.IsDeleted = 0 AND clo.IsDeleted = 0;

GO

-- ============================================================================
-- 6. I place my order
-- Amman 2026-11-05 19:30 -> UTC 2026-11-05T16:30:00
-- ============================================================================

-- Create placed order from Sarah's cart (Order Id = 1)
INSERT INTO [Order] (PaymentMethod, StoreID, UserID, DriverID, LocationID, OrderPlacedAtUtc, OrderStatus, OrderCode, ItemsTotal, DeliveryFee, Total, Note, IsDeleted)
SELECT TOP (1)
    1,                     -- PaymentMethod: 1 = Cash
    c.StoreId,
    c.CustomerId,
    NULL,
    1,                     -- Home address
    '2026-11-05T16:30:00', -- UTC (19:30 Amman - 3h)
    1,                     -- Pending
    N'261100000001',
    13.500,
    s.DeliveryFee,
    13.500 + s.DeliveryFee,
    N'Please ring the bell twice.',
    0
FROM Cart c
INNER JOIN Store s ON s.Id = c.StoreId
WHERE c.CustomerId = 1
  AND c.IsDeleted = 0;

-- Copy CartLine rows into OrderLine in one INSERT ... SELECT statement
INSERT INTO OrderLine (ProductID, ProductName, PriceSnapshot, OrderID, Quantity, Notes, IsDeleted)
SELECT
    cl.ProductId,
    p.Name,
    p.Price,
    placed.Id,
    cl.Quantity,
    cl.Note,
    0
FROM CartLine cl
INNER JOIN Cart c ON cl.CartId = c.Id
INNER JOIN [Product] p ON cl.ProductId = p.Id
CROSS APPLY (
    SELECT TOP (1) o.Id
    FROM [Order] o
    WHERE o.UserID = 1
      AND o.OrderPlacedAtUtc = '2026-11-05T16:30:00'
    ORDER BY o.Id DESC
) AS placed
WHERE c.CustomerId = 1
  AND cl.IsDeleted = 0;

-- Copy selected cart options into OrderProductOption matched by row order
WITH oldLines AS (
    SELECT cl.Id,
           cl.ProductId,
           ROW_NUMBER() OVER (ORDER BY cl.Id) AS rn
    FROM CartLine cl
    INNER JOIN Cart c ON cl.CartId = c.Id
    WHERE c.CustomerId = 1 AND cl.IsDeleted = 0
),
newLines AS (
    SELECT ol.Id,
           ROW_NUMBER() OVER (ORDER BY ol.Id) AS rn
    FROM OrderLine ol
    INNER JOIN [Order] o ON ol.OrderID = o.Id
    WHERE o.UserID = 1 AND o.OrderPlacedAtUtc = '2026-11-05T16:30:00'
)
INSERT INTO OrderProductOption (OrderLineID, ProductOptionID, OptionName, PriceSnapshot, IsDeleted)
SELECT
    newLines.Id,
    clo.ProductOptionId,
    po.Name,
    ppo.Price,
    0
FROM CartLineOption clo
INNER JOIN oldLines ON clo.CartLineId = oldLines.Id
INNER JOIN newLines ON oldLines.rn = newLines.rn
INNER JOIN ProductOption po ON clo.ProductOptionId = po.Id
INNER JOIN ProductAndProductOption ppo
    ON ppo.ProductID = oldLines.ProductId
   AND ppo.ProductOptionID = clo.ProductOptionId
WHERE clo.IsDeleted = 0;

-- Empty cart: soft-delete lines & options, keep Cart row with StoreId = NULL
UPDATE clo
SET
    clo.IsDeleted    = 1,
    clo.DeletedAtUtc = SYSUTCDATETIME()
FROM CartLineOption clo
INNER JOIN CartLine cl ON clo.CartLineId = cl.Id
INNER JOIN Cart c ON cl.CartId = c.Id
WHERE c.CustomerId = 1 AND clo.IsDeleted = 0;

UPDATE cl
SET
    cl.IsDeleted    = 1,
    cl.DeletedAtUtc = SYSUTCDATETIME()
FROM CartLine cl
INNER JOIN Cart c ON cl.CartId = c.Id
WHERE c.CustomerId = 1 AND cl.IsDeleted = 0;

UPDATE Cart
SET StoreId = NULL
WHERE CustomerId = 1;

-- Check queries after section 6
SELECT COUNT(*) AS RemainingCartLines
FROM CartLine cl
INNER JOIN Cart c ON cl.CartId = c.Id
WHERE c.CustomerId = 1 AND cl.IsDeleted = 0;

SELECT ol.Id, p.Name, ol.Quantity, ol.PriceSnapshot
FROM OrderLine ol
INNER JOIN [Product] p ON ol.ProductID = p.Id
WHERE ol.OrderID = 1
ORDER BY ol.Id;

-- ============================================================================
-- 7. I follow my order  &  8. The driver brings my food
-- ============================================================================

INSERT INTO Driver (Name, Phone, IsDeleted)
VALUES
    (N'Ahmad Khalil', '0786660001', 0); -- Driver Id 1

UPDATE [Order]
SET
    DriverID    = 1,
    OrderStatus = 4 -- Delivered
WHERE Id = 1;

-- First order status transitions in UTC (19:32 -> 16:32, 19:50 -> 16:50, 20:05 -> 17:05)
INSERT INTO OrderStatusHistory (CustomerOrderId, OldStatus, NewStatus, ChangedAtUtc, Reason, IsDeleted)
VALUES
    (1, 1, 2, '2026-11-05T16:32:00', NULL, 0), -- Pending -> Accepted
    (1, 2, 3, '2026-11-05T16:50:00', NULL, 0), -- Accepted -> OutForDelivery
    (1, 3, 4, '2026-11-05T17:05:00', NULL, 0); -- OutForDelivery -> Delivered

GO

-- ============================================================================
-- 9. A week later
-- Amman 2026-11-12 13:15 -> UTC 2026-11-12T10:15:00
-- Goes to Work (LocationID = 2), paid by Card (PaymentMethod = 2)
-- ============================================================================

INSERT INTO [Order] (PaymentMethod, StoreID, UserID, DriverID, LocationID, OrderPlacedAtUtc, OrderStatus, OrderCode, ItemsTotal, DeliveryFee, Total, Note, IsDeleted)
SELECT
    2,                     -- PaymentMethod: 2 = Card
    1,
    1,
    1,
    2,                     -- Work address
    '2026-11-12T10:15:00', -- UTC (13:15 Amman - 3h)
    4,                     -- Delivered
    N'261100000002',
    4.500,
    s.DeliveryFee,
    4.500 + s.DeliveryFee,
    NULL,
    0
FROM Store s
WHERE s.Id = 1; -- Order Id = 2

INSERT INTO OrderLine (ProductID, ProductName, PriceSnapshot, OrderID, Quantity, Notes, IsDeleted)
VALUES
    (2, N'Chicken Sandwich', 3.750, 2, 1, NULL, 0), -- Chicken Sandwich 3.750
    (4, N'Cola',             0.750, 2, 1, NULL, 0); -- Cola 0.750

INSERT INTO OrderProductOption (OrderLineID, ProductOptionID, OptionName, PriceSnapshot, IsDeleted)
SELECT ol.Id, po.Id, po.Name, 0.000, 0
FROM OrderLine ol
CROSS JOIN ProductOption po
WHERE ol.OrderID = 2
  AND ol.ProductID = 2
  AND po.Name = N'Ketchup';

-- Second order status transitions in UTC (13:16 -> 10:16, 13:30 -> 10:30, 13:45 -> 10:45)
INSERT INTO OrderStatusHistory (CustomerOrderId, OldStatus, NewStatus, ChangedAtUtc, Reason, IsDeleted)
VALUES
    (2, 1, 2, '2026-11-12T10:16:00', NULL, 0),
    (2, 2, 3, '2026-11-12T10:30:00', NULL, 0),
    (2, 3, 4, '2026-11-12T10:45:00', NULL, 0);

-- ============================================================================
-- 10. A month later
-- ============================================================================

-- Raise Classic Burger price to 5.000 while historical OrderLine keeps 4.500 snapshot
UPDATE p
SET p.Price = 5.000
FROM [Product] p
INNER JOIN StoreSection ss ON p.StoreSectionID = ss.Id
WHERE ss.StoreID = 1
  AND p.Name = N'Classic Burger';

-- Soft-delete Chicken Sandwich instead of hard DELETE
UPDATE p
SET
    p.IsAvailable  = 0,
    p.IsDeleted    = 1,
    p.DeletedAtUtc = SYSUTCDATETIME()
FROM [Product] p
INNER JOIN StoreSection ss ON p.StoreSectionID = ss.Id
WHERE ss.StoreID = 1
  AND p.Name = N'Chicken Sandwich';

-- Check queries after section 10:
-- 1. Totals of both orders (14.500 and 5.500)
SELECT
    o.Id AS OrderId,
    COALESCE(SUM(ol.PriceSnapshot * ol.Quantity), 0) AS ProductsTotal,
    COALESCE(SUM(optSum.OptionsTotal * ol.Quantity), 0) AS OptionsTotal,
    o.DeliveryFee,
    COALESCE(SUM(ol.PriceSnapshot * ol.Quantity), 0)
        + COALESCE(SUM(optSum.OptionsTotal * ol.Quantity), 0)
        + o.DeliveryFee AS OrderTotal
FROM [Order] o
INNER JOIN OrderLine ol ON ol.OrderID = o.Id
OUTER APPLY (
    SELECT COALESCE(SUM(opo.PriceSnapshot), 0) AS OptionsTotal
    FROM OrderProductOption opo
    WHERE opo.OrderLineID = ol.Id
) AS optSum
GROUP BY o.Id, o.DeliveryFee
ORDER BY o.Id;

-- 2. The two burgers of the first order, each with its options (6.500 and 4.500)
SELECT
    ol.Id AS OrderLineId,
    p.Name AS ProductName,
    (ol.PriceSnapshot + COALESCE(SUM(opo.PriceSnapshot), 0)) * ol.Quantity AS BurgerLineTotal
FROM OrderLine ol
INNER JOIN [Product] p ON ol.ProductID = p.Id
LEFT JOIN OrderProductOption opo ON opo.OrderLineID = ol.Id
WHERE ol.OrderID = 1
  AND p.Name = N'Classic Burger'
GROUP BY ol.Id, p.Name, ol.PriceSnapshot, ol.Quantity
ORDER BY ol.Id;

-- 3. Active Grill House menu now (Classic Burger 5.000, Fries 1.250, Cola 0.750)
SELECT p.Name, p.Price
FROM [Product] p
INNER JOIN StoreSection ss ON p.StoreSectionID = ss.Id
WHERE ss.StoreID = 1
  AND p.IsDeleted = 0
  AND p.IsAvailable = 1
ORDER BY p.Id;

-- 4. Lines of the second order (Chicken Sandwich 3.750 with Ketchup, and Cola 0.750)
SELECT
    ol.Id AS OrderLineId,
    p.Name AS ProductName,
    ol.Quantity,
    ol.PriceSnapshot,
    STRING_AGG(po.Name, N', ') WITHIN GROUP (ORDER BY opo.Id) AS Options
FROM OrderLine ol
INNER JOIN [Product] p ON ol.ProductID = p.Id
LEFT JOIN OrderProductOption opo ON opo.OrderLineID = ol.Id
LEFT JOIN ProductOption po ON opo.ProductOptionID = po.Id
WHERE ol.OrderID = 2
GROUP BY ol.Id, p.Name, ol.Quantity, ol.PriceSnapshot
ORDER BY ol.Id;
GO
