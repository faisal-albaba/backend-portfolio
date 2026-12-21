USE MiniMyThings;
GO

-- ============================================================================
-- Reference & Lookup Setup
-- ============================================================================

INSERT INTO StoreType (TypeName) VALUES
    (N'Restaurant'),
    (N'Grocery'),
    (N'Cafe');

-- Coordinates (Longitude, Latitude) for Sarah's Home (1), Sarah's Work (2), and Grill House (3)
INSERT INTO Coordinates (Longitude, Latitude, IsDeleted)
VALUES
    (35.836104, 31.995012, 0),
    (35.898971, 31.972055, 0),
    (35.841006, 31.993120, 0);

-- Sarah (User Id = 1)
INSERT INTO [User] (PhoneNumber, FirstName, LastName, Gender)
VALUES
    ('0795551234', N'Sarah', N'Haddad', 2);

-- Sarah's Locations (UserLocation Id = 1 Home, Id = 2 Work)
INSERT INTO UserLocation (LocationName, City, Area, Street, BuildingNo, Floor, CoordinatesId, UserId, Notes)
VALUES
    (N'Home', N'Amman', N'Khalda',    N'Wasfi Al-Tal Street',     N'12', N'3', 1, 1, N'Ring the bell'),
    (N'Work', N'Amman', N'Shmeisani', N'Al-Shareef Naser Street', N'18', N'5', 2, 1, NULL);

-- Driver: Ahmad Khalil (Driver Id = 1)
INSERT INTO Driver (Name, Phone)
VALUES
    (N'Ahmad Khalil', '0786660001');

-- Grill House (Store Id = 1, StoreTypeId = 1 [Restaurant], CoordinatesId = 3)
INSERT INTO Store (Name, IsWorking, CoordinatesId, StoreTypeId)
VALUES
    (N'Grill House', 1, 3, 1);

GO

-- ============================================================================
-- Menu Setup (Sections, StoreSections, Products, OptionGroups, ProductOptions)
-- ============================================================================

INSERT INTO [Section] (Name)
VALUES
    (N'Burgers'),
    (N'Sandwiches'),
    (N'Sides'),
    (N'Drinks');

INSERT INTO StoreSection (StoreId, SectionId, DisplayOrder, IsDeleted, DeletedAtUtc)
VALUES
    (1, 1, 1, 0, NULL),
    (1, 2, 2, 0, NULL),
    (1, 3, 3, 0, NULL),
    (1, 4, 4, 0, NULL);

INSERT INTO [Product] (StoreSectionId, Name, Price, IsAvailable, IsDeleted, DeletedAtUtc)
VALUES
    (1, N'Classic Burger',   4.500, 1, 0, NULL), -- Id 1
    (2, N'Chicken Sandwich', 3.750, 1, 0, NULL), -- Id 2
    (3, N'Fries',            1.250, 1, 0, NULL), -- Id 3
    (4, N'Cola',             0.750, 1, 0, NULL); -- Id 4

INSERT INTO OptionGroup (Name)
VALUES
    (N'Size'),
    (N'Extras'),
    (N'Sauce');

INSERT INTO ProductOption (Name)
VALUES
    (N'Regular'),    -- Id 1
    (N'Large'),      -- Id 2
    (N'Cheese'),     -- Id 3
    (N'Pickles'),    -- Id 4
    (N'Jalapeños'),  -- Id 5
    (N'Garlic'),     -- Id 6
    (N'Ketchup'),    -- Id 7
    (N'Spicy mayo'); -- Id 8

-- Link each product to its option groups
INSERT INTO ProductAndOptionGroup (ProductId, OptionGroupId, MinQty, MaxQty, IsRequired, IsDeleted, DeletedAtUtc)
VALUES
    (1, 1, 1, 1, 1, 0, NULL), -- Classic Burger -> Size: exactly 1
    (1, 2, 0, 3, 0, 0, NULL), -- Classic Burger -> Extras: 0 to 3
    (2, 3, 0, 3, 0, 0, NULL); -- Chicken Sandwich -> Sauce: 0 to 3

-- Link each option to its product AND its correct group
INSERT INTO ProductAndProductOption (ProductId, ProductOptionId, OptionGroupId, Price, IsDeleted, DeletedAtUtc)
VALUES
    -- Classic Burger: Size group
    (1, 1, 1, 0.000, 0, NULL), -- Regular
    (1, 2, 1, 1.500, 0, NULL), -- Large
    -- Classic Burger: Extras group
    (1, 3, 2, 0.500, 0, NULL), -- Cheese
    (1, 4, 2, 0.250, 0, NULL), -- Pickles
    -- Chicken Sandwich: Sauce group
    (2, 7, 3, 0.000, 0, NULL); -- Ketchup

-- Check query after section 4: stores Sarah can order from on 2026-11-05 19:30 Amman time
SELECT s.Id, s.Name
FROM Store s
WHERE s.IsWorking = 1
  AND EXISTS (
      SELECT 1
      FROM [Product] p
      INNER JOIN StoreSection ss ON p.StoreSectionId = ss.Id
      WHERE ss.StoreId = s.Id
        AND p.IsAvailable = 1
        AND p.IsDeleted = 0
  );

GO

-- ============================================================================
-- Section 5: Cart Setup & Check Queries
-- Target totals: CartProductsTotal = 11.500, CartOptionsTotal = 2.000
-- ============================================================================

-- Sarah's active cart header (Order Id = 1, IsCart = 1)
INSERT INTO [Order] (PaymentMethod, StoreId, UserId, DriverId, LocationId, OrderPlacedAtUtc, OrderStatus, IsCart)
VALUES
    (1, 1, 1, NULL, 1, NULL, 0, 1);

-- Cart items:
-- Line 1: 1 x Classic Burger (4.500) + Large (1.500) + Cheese (0.500)
-- Line 2: 1 x Classic Burger (4.500)
-- Line 3: 2 x Fries (1.250 each = 2.500)
-- Product subtotal = 4.500 + 4.500 + 2.500 = 11.500
INSERT INTO OrderLine (ProductId, PriceSnapshot, OrderId, Quantity, Notes)
VALUES
    (1, 4.500, 1, 1, NULL),         -- OrderLine Id 1
    (1, 4.500, 1, 1, NULL),         -- OrderLine Id 2
    (3, 1.250, 1, 2, N'No salt');  -- OrderLine Id 3

-- Cart options (total = 2.000 across lines)
INSERT INTO OrderProductOption (OrderLineId, ProductOptionId, PriceSnapshot)
VALUES
    (1, 2, 1.500), -- Large on Line 1
    (1, 3, 0.500); -- Cheese on Line 1

-- Check queries after section 5
SELECT COALESCE(SUM(ol.PriceSnapshot * ol.Quantity), 0) AS CartProductsTotal
FROM OrderLine ol
INNER JOIN [Order] o ON ol.OrderId = o.Id
WHERE o.UserId = 1 AND o.IsCart = 1;

SELECT COALESCE(SUM(opo.PriceSnapshot * ol.Quantity), 0) AS CartOptionsTotal
FROM OrderProductOption opo
INNER JOIN OrderLine ol ON opo.OrderLineId = ol.Id
INNER JOIN [Order] o ON ol.OrderId = o.Id
WHERE o.UserId = 1 AND o.IsCart = 1;

GO

-- ============================================================================
-- Section 6: Sarah Places Her First Order (INSERT ... SELECT from Cart)
-- Amman 2026-11-05 19:30 -> UTC 2026-11-05T16:30:00
-- ============================================================================

-- Create placed order from Sarah's active cart row (Order Id = 2)
INSERT INTO [Order] (PaymentMethod, StoreId, UserId, DriverId, LocationId, OrderPlacedAtUtc, OrderStatus, IsCart)
SELECT TOP (1)
    1,                     -- PaymentMethod: 1 = Cash
    o.StoreId,
    o.UserId,
    1,                     -- DriverId: Ahmad Khalil
    o.LocationId,
    '2026-11-05T16:30:00', -- UTC (19:30 Amman - 3h)
    4,                     -- Delivered
    0                      -- Placed order
FROM [Order] o
WHERE o.UserId = 1
  AND o.IsCart = 1
ORDER BY o.Id DESC;

-- Copy cart OrderLine rows into the placed order in one INSERT ... SELECT statement
INSERT INTO OrderLine (ProductId, PriceSnapshot, OrderId, Quantity, Notes)
SELECT
    ol.ProductId,
    ol.PriceSnapshot,
    placed.Id,
    ol.Quantity,
    ol.Notes
FROM OrderLine ol
INNER JOIN [Order] cart
    ON ol.OrderId = cart.Id
CROSS APPLY (
    SELECT TOP (1) o.Id
    FROM [Order] o
    WHERE o.UserId = 1
      AND o.IsCart = 0
      AND o.OrderPlacedAtUtc = '2026-11-05T16:30:00'
    ORDER BY o.Id DESC
) AS placed
WHERE cart.UserId = 1
  AND cart.IsCart = 1;

-- Copy selected product options for the copied order lines in one INSERT ... SELECT statement
WITH oldLines AS (
    SELECT ol.Id,
           ROW_NUMBER() OVER (ORDER BY ol.Id) AS rn
    FROM OrderLine ol
    INNER JOIN [Order] cart ON ol.OrderId = cart.Id
    WHERE cart.UserId = 1 AND cart.IsCart = 1
),
newLines AS (
    SELECT ol.Id,
           ROW_NUMBER() OVER (ORDER BY ol.Id) AS rn
    FROM OrderLine ol
    INNER JOIN [Order] o ON ol.OrderId = o.Id
    WHERE o.UserId = 1 AND o.IsCart = 0 AND o.OrderPlacedAtUtc = '2026-11-05T16:30:00'
)
INSERT INTO OrderProductOption (OrderLineId, ProductOptionId, PriceSnapshot)
SELECT
    newLines.Id,
    opo.ProductOptionId,
    opo.PriceSnapshot
FROM OrderProductOption opo
INNER JOIN oldLines ON opo.OrderLineId = oldLines.Id
INNER JOIN newLines ON oldLines.rn = newLines.rn;

-- Remove child cart line options first so FK_OrderProductOption_OrderLine does not block deletion
DELETE opo
FROM OrderProductOption opo
INNER JOIN OrderLine ol ON opo.OrderLineId = ol.Id
INNER JOIN [Order] cart ON ol.OrderId = cart.Id
WHERE cart.UserId = 1 AND cart.IsCart = 1;

-- Remove copied cart lines from the cart order
DELETE ol
FROM OrderLine ol
INNER JOIN [Order] cart ON ol.OrderId = cart.Id
WHERE cart.UserId = 1 AND cart.IsCart = 1;

-- First order status transitions in UTC (19:32 -> 16:32, 19:50 -> 16:50, 20:05 -> 17:05)
INSERT INTO OrderStatusHistory (OrderId, OldStatus, NewStatus, ChangedAtUtc, Reason)
VALUES
    (2, 1, 2, '2026-11-05T16:32:00', NULL),
    (2, 2, 3, '2026-11-05T16:50:00', NULL),
    (2, 3, 4, '2026-11-05T17:05:00', NULL);

-- Check queries after section 6
SELECT COUNT(*) AS RemainingCartLines
FROM OrderLine ol
INNER JOIN [Order] cart ON ol.OrderId = cart.Id
WHERE cart.UserId = 1 AND cart.IsCart = 1;

SELECT ol.Id, p.Name, ol.Quantity, ol.PriceSnapshot
FROM OrderLine ol
INNER JOIN [Product] p ON ol.ProductId = p.Id
WHERE ol.OrderId = 2
ORDER BY ol.Id;

GO

-- ============================================================================
-- Second Order & Section 10: Menu Price Update + Chicken Sandwich Removal
-- Amman 2026-11-12 13:15 -> UTC 2026-11-12T10:15:00
-- ============================================================================

-- Second order header (Order Id = 3)
INSERT INTO [Order] (PaymentMethod, StoreId, UserId, DriverId, LocationId, OrderPlacedAtUtc, OrderStatus, IsCart)
VALUES
    (2, 1, 1, 1, 1, '2026-11-12T10:15:00', 4, 0);

INSERT INTO OrderLine (ProductId, PriceSnapshot, OrderId, Quantity, Notes)
VALUES
    (2, 3.750, 3, 1, NULL), -- Chicken Sandwich 3.750
    (4, 0.750, 3, 1, NULL); -- Cola 0.750

INSERT INTO OrderProductOption (OrderLineId, ProductOptionId, PriceSnapshot)
SELECT ol.Id, po.Id, 0.000
FROM OrderLine ol
CROSS JOIN ProductOption po
WHERE ol.OrderId = 3
  AND ol.ProductId = 2
  AND po.Name = N'Ketchup';

-- Second order status transitions in UTC (13:16 -> 10:16, 13:30 -> 10:30, 13:45 -> 10:45)
INSERT INTO OrderStatusHistory (OrderId, OldStatus, NewStatus, ChangedAtUtc, Reason)
VALUES
    (3, 1, 2, '2026-11-12T10:16:00', NULL),
    (3, 2, 3, '2026-11-12T10:30:00', NULL),
    (3, 3, 4, '2026-11-12T10:45:00', NULL);

-- Update Classic Burger price to 5.000 while historical OrderLine keeps 4.500 snapshot
UPDATE p
SET p.Price = 5.000
FROM [Product] p
INNER JOIN StoreSection ss ON p.StoreSectionId = ss.Id
WHERE ss.StoreId = 1
  AND p.Name = N'Classic Burger';

-- Section 10: Soft-delete Chicken Sandwich instead of hard DELETE
-- (Test hard DELETE first in a separate query window under USE MiniMyThings; to record SQL Server's response under Decision 4)
UPDATE p
SET
    p.IsAvailable  = 0,
    p.IsDeleted    = 1,
    p.DeletedAtUtc = SYSUTCDATETIME()
FROM [Product] p
INNER JOIN StoreSection ss ON p.StoreSectionId = ss.Id
WHERE ss.StoreId = 1
  AND p.Name = N'Chicken Sandwich';

-- Check queries after section 10
SELECT p.Name, p.Price
FROM [Product] p
INNER JOIN StoreSection ss ON p.StoreSectionId = ss.Id
WHERE ss.StoreId = 1
  AND p.IsDeleted = 0
  AND p.IsAvailable = 1
ORDER BY p.Id;

SELECT ol.Id, p.Name, ol.Quantity, ol.PriceSnapshot
FROM OrderLine ol
INNER JOIN [Product] p ON ol.ProductId = p.Id
WHERE ol.OrderId = 3
ORDER BY ol.Id;
GO
