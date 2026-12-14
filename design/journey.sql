USE MiniMyThings;
GO

-- ============================================================================
-- Reference & Lookup Setup
-- ============================================================================

INSERT INTO StoreType (TypeName)VALUES
    (N'Restaurant'),
    (N'Grocery'),
    (N'Cafe');

-- Coordinates (Longitude, Latitude) for Sarah's Home (1), Sarah's Work (2), and Grill House (3)
INSERT INTO Coordinates (Longitude, Latitude, IsDeleted)
VALUES
    (35.836104, 31.995012, 0),
    (35.898971, 31.972055, 0),
    (35.841006, 31.993120, 0);

-- Sarah (User ID = 1)
INSERT INTO [User] (PhoneNumber, FirstName, LastName, gender)
VALUES
    (N'0790000000', N'Sarah', NULL, 2);

-- Sarah's Locations (UserLocation ID = 1 Home, ID = 2 Work)
INSERT INTO UserLocation (LocationName, City, Area, Street, BuildingNO, Floor, CoordinatesID, UserID, Notes)
VALUES
    (N'Home', NULL,     NULL,        NULL,                      NULL, NULL, 1, 1, NULL),
    (N'Work', N'Amman', N'Shmeisani', N'Al-Shareef Naser Street', 18,   5,    2, 1, NULL);

-- Driver: Ahmad Khalil (Driver ID = 1)
INSERT INTO Driver (Name, Phone)
VALUES
    (N'Ahmad Khalil', N'0786660001');

-- Grill House (Store ID = 1, StoreTypeID = 1 [Restaurant], CoordinatesID = 3)
INSERT INTO Store (Name, IsWorking, CoordinatesID, StoreTypeID)
VALUES
    (N'Grill House', 1, 3, 1);

GO

-- ============================================================================
-- Menu Setup (Sections, StoreSections, Products, OptionGroups, ProductOptions)
-- Verify exact table/column names against your create-database.sql before running
-- ============================================================================

INSERT INTO [Section] (Name)
VALUES
    (N'Burgers'),
    (N'Sandwiches'),
    (N'Sides'),
    (N'Drinks');

INSERT INTO StoreSection (StoreID, SectionID, IsDeleted, DeletedAt)
VALUES
    (1, 1, 0, NULL),
    (1, 2, 0, NULL),
    (1, 3, 0, NULL),
    (1, 4, 0, NULL);

INSERT INTO [Product] (StoreSectionID, StoreID, Name, Price, IsAvailable, IsDeleted, DeletedAt)
VALUES
    (1, 1, N'Classic Burger',   4.500, 1, 0, NULL), -- ID 1
    (2, 1, N'Chicken Sandwich', 3.750, 1, 0, NULL), -- ID 2
    (3, 1, N'Fries',            1.250, 1, 0, NULL), -- ID 3
    (4, 1, N'Cola',             0.750, 1, 0, NULL); -- ID 4

INSERT INTO OptionGroup (Name)
VALUES
    (N'Size'),
    (N'Extras'),
    (N'Sauce');

INSERT INTO ProductOption (Name)
VALUES
    (N'Regular'),    -- ID 1
    (N'Large'),      -- ID 2
    (N'Cheese'),     -- ID 3
    (N'Pickles'),    -- ID 4
    (N'Jalapeños'),  -- ID 5
    (N'Garlic'),     -- ID 6
    (N'Ketchup'),    -- ID 7
    (N'Spicy mayo'); -- ID 8

-- Link each product to its option groups
INSERT INTO ProductAndOptionGroup (ProductID, OptionGroupID, MinQty, MaxQty, IsRequired)
VALUES
    (1, 1, 1, 1, 1),   -- Classic Burger → Size: exactly 1
    (1, 2, 0, 3, 0),   -- Classic Burger → Extras: 0 to 3
    (2, 3, 0, 3, 0);   -- Chicken Sandwich → Sauce: 0 to 3

-- Link each option to its product AND its correct group
INSERT INTO ProductAndProductOption (ProductID, ProductOptionID, OptionGroupID, Price)
VALUES
    -- Classic Burger: Size group
    (1, 1, 1, 0.000), -- Regular
    (1, 2, 1, 1.500), -- Large
    -- Classic Burger: Extras group
    (1, 3, 2, 0.500), -- Cheese
    (1, 4, 2, 0.250), -- Pickles
    -- Chicken Sandwich: Sauce group
    (2, 7, 3, 0.000); -- Ketchup

-- Check query after section 4: stores Sarah can order from on 2026-11-05 19:30 Amman time
SELECT s.ID, s.Name
FROM Store s
WHERE s.IsWorking = 1
  AND EXISTS (
      SELECT 1
      FROM [Product] p
      WHERE p.StoreID = s.ID
        AND p.IsAvailable = 1
        AND p.IsDeleted = 0
  );

GO

-- ============================================================================
-- Section 5: Cart Setup & Check Queries
-- Target totals: CartProductsTotal = 11.500, CartOptionsTotal = 2.000
-- ============================================================================

-- Sarah's active cart header (Order ID = 1, IsCart = 1)
INSERT INTO [Order] (PaymentMethod, StoreID, UserID, DriverID, LocationID, OrderPlacedAt, OrderStatus, IsCart)
VALUES
    (1, 1, 1, NULL, 1, NULL, 0, 1);

-- Cart items:
-- Line 1: 1 x Classic Burger (4.500) + Large (1.500) + Cheese (0.500)
-- Line 2: 1 x Classic Burger (4.500)
-- Line 3: 2 x Fries (1.250 each = 2.500)
-- Product subtotal = 4.500 + 4.500 + 2.500 = 11.500
INSERT INTO OrderLine (ProductID, PriceSnapshot, OrderID, Quantity, Notes)
VALUES
    (1, 4.500, 1, 1, NULL),         -- OrderLine ID 1
    (1, 4.500, 1, 1, NULL),         -- OrderLine ID 2
    (3, 1.250, 1, 2, N'No salt');  -- OrderLine ID 3

-- Cart options (total = 2.000 across lines)
INSERT INTO OrderProductOption (OrderLineID, ProductOptionID, PriceSnapshot)
VALUES
    (1, 2, 1.500), -- Large on Line 1
    (1, 3, 0.500); -- Cheese on Line 1

-- Check queries after section 5
SELECT COALESCE(SUM(ol.PriceSnapshot * ol.Quantity), 0) AS CartProductsTotal
FROM OrderLine ol
INNER JOIN [Order] o ON ol.OrderID = o.ID
WHERE o.UserID = 1 AND o.IsCart = 1;

SELECT COALESCE(SUM(opo.PriceSnapshot * ol.Quantity), 0) AS CartOptionsTotal
FROM OrderProductOption opo
INNER JOIN OrderLine ol ON opo.OrderLineID = ol.ID
INNER JOIN [Order] o ON ol.OrderID = o.ID
WHERE o.UserID = 1 AND o.IsCart = 1;

GO

-- ============================================================================
-- Section 6: Sarah Places Her First Order (INSERT ... SELECT from Cart)
-- Amman 2026-11-05 19:30 -> UTC 2026-11-05T16:30:00
-- ============================================================================

-- Create placed order from Sarah's active cart row (Order ID = 2)
INSERT INTO [Order] (PaymentMethod, StoreID, UserID, DriverID, LocationID, OrderPlacedAt, OrderStatus, IsCart)
SELECT TOP (1)
    o.PaymentMethod,
    o.StoreID,
    o.UserID,
    1,                     -- DriverID: Ahmad Khalil
    o.LocationID,
    '2026-11-05T16:30:00', -- UTC (19:30 Amman - 3h)
    4,                     -- Delivered
    0                      -- Placed order
FROM [Order] o
WHERE o.UserID = 1
  AND o.IsCart = 1
ORDER BY o.ID DESC;

-- Copy cart OrderLine rows into the placed order in one INSERT ... SELECT statement
INSERT INTO OrderLine (ProductID, PriceSnapshot, OrderID, Quantity, Notes)
SELECT
    ol.ProductID,
    ol.PriceSnapshot,
    placed.ID,
    ol.Quantity,
    ol.Notes
FROM OrderLine ol
INNER JOIN [Order] cart
    ON ol.OrderID = cart.ID
CROSS APPLY (
    SELECT TOP (1) o.ID
    FROM [Order] o
    WHERE o.UserID = 1
      AND o.IsCart = 0
      AND o.OrderPlacedAt = '2026-11-05T16:30:00'
    ORDER BY o.ID DESC
) AS placed
WHERE cart.UserID = 1
  AND cart.IsCart = 1;

-- Copy selected product options for the copied order lines in one INSERT ... SELECT statement
WITH oldLines AS (
    SELECT ol.ID,
           ROW_NUMBER() OVER (ORDER BY ol.ID) AS rn
    FROM OrderLine ol
    INNER JOIN [Order] cart ON ol.OrderID = cart.ID
    WHERE cart.UserID = 1 AND cart.IsCart = 1
),
newLines AS (
    SELECT ol.ID,
           ROW_NUMBER() OVER (ORDER BY ol.ID) AS rn
    FROM OrderLine ol
    INNER JOIN [Order] o ON ol.OrderID = o.ID
    WHERE o.UserID = 1 AND o.IsCart = 0 AND o.OrderPlacedAt = '2026-11-05T16:30:00'
)
INSERT INTO OrderProductOption (OrderLineID, ProductOptionID, PriceSnapshot)
SELECT
    newLines.ID,
    opo.ProductOptionID,
    opo.PriceSnapshot
FROM OrderProductOption opo
INNER JOIN oldLines ON opo.OrderLineID = oldLines.ID
INNER JOIN newLines ON oldLines.rn = newLines.rn;

-- Remove child cart line options first so FK_OrderProductOption_OrderLine does not block deletion
DELETE opo
FROM OrderProductOption opo
INNER JOIN OrderLine ol ON opo.OrderLineID = ol.ID
INNER JOIN [Order] cart ON ol.OrderID = cart.ID
WHERE cart.UserID = 1 AND cart.IsCart = 1;

-- Remove copied cart lines from the cart order
DELETE ol
FROM OrderLine ol
INNER JOIN [Order] cart ON ol.OrderID = cart.ID
WHERE cart.UserID = 1 AND cart.IsCart = 1;

-- First order status transitions in UTC (19:32 -> 16:32, 19:50 -> 16:50, 20:05 -> 17:05)
INSERT INTO OrderStatusHistory (Status, [Time], Notes, OrderID, OldStatus, NewStatus)
VALUES
    (N'Accepted',  '2026-11-05T16:32:00', NULL, 2, 1, 2),
    (N'PickedUp',  '2026-11-05T16:50:00', NULL, 2, 2, 3),
    (N'Delivered', '2026-11-05T17:05:00', NULL, 2, 3, 4);

-- Check queries after section 6
SELECT COUNT(*) AS RemainingCartLines
FROM OrderLine ol
INNER JOIN [Order] cart ON ol.OrderID = cart.ID
WHERE cart.UserID = 1 AND cart.IsCart = 1;

SELECT ol.ID, p.Name, ol.Quantity, ol.PriceSnapshot
FROM OrderLine ol
INNER JOIN [Product] p ON ol.ProductID = p.ID
WHERE ol.OrderID = 2
ORDER BY ol.ID;

GO

-- ============================================================================
-- Second Order & Section 10: Menu Price Update + Chicken Sandwich Removal
-- Amman 2026-11-12 13:15 -> UTC 2026-11-12T10:15:00
-- ============================================================================

-- Second order header (Order ID = 3)
INSERT INTO [Order] (PaymentMethod, StoreID, UserID, DriverID, LocationID, OrderPlacedAt, OrderStatus, IsCart)
VALUES
    (1, 1, 1, 1, 1, '2026-11-12T10:15:00', 4, 0);

INSERT INTO OrderLine (ProductID, PriceSnapshot, OrderID, Quantity, Notes)
VALUES
    (2, 3.750, 3, 1, NULL), -- Chicken Sandwich 3.750
    (4, 0.750, 3, 1, NULL); -- Cola 0.750

INSERT INTO OrderProductOption (OrderLineID, ProductOptionID, PriceSnapshot)
SELECT ol.ID, po.ID, 0.000
FROM OrderLine ol
CROSS JOIN ProductOption po
WHERE ol.OrderID = 3
  AND ol.ProductID = 2
  AND po.Name = N'Ketchup';

-- Second order status transitions in UTC (13:16 -> 10:16, 13:30 -> 10:30, 13:45 -> 10:45)
INSERT INTO OrderStatusHistory (Status, [Time], Notes, OrderID, OldStatus, NewStatus)
VALUES
    (N'Accepted',  '2026-11-12T10:16:00', NULL, 3, 1, 2),
    (N'PickedUp',  '2026-11-12T10:30:00', NULL, 3, 2, 3),
    (N'Delivered', '2026-11-12T10:45:00', NULL, 3, 3, 4);

-- Update Classic Burger price to 5.000 while historical OrderLine keeps 4.500 snapshot
UPDATE [Product]
SET Price = 5.000
WHERE StoreID = 1
  AND Name = N'Classic Burger';

-- Section 10: Soft-delete Chicken Sandwich instead of hard DELETE
-- (Test hard DELETE first in a separate query window under USE MiniMyThings; to record SQL Server's response under Decision 4)
UPDATE [Product]
SET
    IsAvailable = 0,
    IsDeleted   = 1,
    DeletedAt   = SYSUTCDATETIME()
WHERE StoreID = 1
  AND Name = N'Chicken Sandwich';

-- Check queries after section 10
SELECT p.Name, p.Price
FROM [Product] p
WHERE p.StoreID = 1
  AND p.IsDeleted = 0
  AND p.IsAvailable = 1
ORDER BY p.ID;

SELECT ol.ID, p.Name, ol.Quantity, ol.PriceSnapshot
FROM OrderLine ol
INNER JOIN [Product] p ON ol.ProductID = p.ID
WHERE ol.OrderID = 3
ORDER BY ol.ID;