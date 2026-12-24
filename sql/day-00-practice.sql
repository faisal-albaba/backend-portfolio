--SQL 1: 
-- Inner Query
select c.FirstName+ ' ' + c.LastName as CustomerName, s.Name as StoreName, x.TotalSpent from 
(select 
    CustomerID, 
    StoreID, 
    sum(Price) as TotalSpent, 
    ROW_NUMBER() OVER (PARTITION BY StoreId ORDER BY SUM(Price) DESC, CustomerId ASC) AS RowNum 
    
    from [order] 
    where Status = 2
    group by 
        CustomerID, 
        StoreID 
)
as x 
left join Store s on x.StoreID = s.ID 
left join Customer c on x.CustomerId = c.ID

where x.RowNum = 1;

-- CTE
with x as (
    select 
    CustomerID, 
    StoreID, 
    sum(Price) as TotalSpent, 
    ROW_NUMBER() OVER (PARTITION BY StoreId ORDER BY SUM(Price) DESC, CustomerId ASC) AS RowNum 
    
    from [order] 
    where Status = 2
    group by 
        CustomerID, 
        StoreID 
)
select c.FirstName+ ' ' + c.LastName as CustomerName, s.Name as StoreName, x.TotalSpent from x
left join Store s on x.StoreID = s.ID 
left join Customer c on x.CustomerId = c.ID

where x.RowNum = 1;







--SQL 2: 

-- Full list of Michael Brown's orders (every status, oldest first)
SELECT
    c.Id AS CustomerId,
    c.FirstName,
    c.LastName,
    c.PhoneNumber,
    o.Id AS OrderId,
    o.OrderTime,
    DATEDIFF(DAY, LAG(o.OrderTime) OVER (ORDER BY o.OrderTime ASC, o.Id ASC), o.OrderTime) AS DaysSincePreviousOrder
FROM [Order] o
INNER JOIN Customer c ON c.Id = o.CustomerId
WHERE c.FirstName = N'Michael'
  AND c.LastName = N'Brown'
ORDER BY o.OrderTime ASC, o.Id ASC;

-- Page 2 (2 orders per page)
SELECT
    c.Id AS CustomerId,
    c.FirstName,
    c.LastName,
    c.PhoneNumber,
    o.Id AS OrderId,
    o.OrderTime,
    DATEDIFF(DAY, LAG(o.OrderTime) OVER (ORDER BY o.OrderTime ASC, o.Id ASC), o.OrderTime) AS DaysSincePreviousOrder
FROM [Order] o
INNER JOIN Customer c ON c.Id = o.CustomerId
WHERE c.FirstName = N'Michael'
  AND c.LastName = N'Brown'
ORDER BY o.OrderTime ASC, o.Id ASC
OFFSET 2 ROWS FETCH NEXT 2 ROWS ONLY;



--SQL 3: 

DECLARE @NowUtc DATETIME2(0) = '2026-04-30 22:00:00';

DECLARE @NowAmman DATETIME2(0) = DATEADD(HOUR, 3, @NowUtc);
DECLARE @YesterdayStart DATETIME2(0) = CAST(CAST(DATEADD(DAY, -1, @NowAmman) AS DATE) AS DATETIME2(0));
DECLARE @YesterdayEnd DATETIME2(0) = CAST(CAST(@NowAmman AS DATE) AS DATETIME2(0));

SELECT
    COUNT(*) AS OrderCount,
    COALESCE(SUM(Price), CAST(0 AS DECIMAL(18,3))) AS TotalMoney
FROM [Order]
WHERE OrderTime >= @YesterdayStart
  AND OrderTime < @YesterdayEnd;


--SQL 4: 
select * from driver where ID not in (select distinct DriverID from [order] where DriverID is not null);


select *  from Driver d where not exists (select 1 from [Order] o where o.DriverId = d.Id);


--SQL 5: 

SELECT
    x.StoreName,
    STRING_AGG(x.FirstName, N', ') WITHIN GROUP (ORDER BY x.FirstName ASC) AS Drivers
FROM (
    SELECT DISTINCT
        s.Id AS StoreId,
        s.Name AS StoreName,
        d.FirstName
    FROM [Order] o
    INNER JOIN Store s ON s.Id = o.StoreId
    INNER JOIN Driver d ON d.Id = o.DriverId
    WHERE o.DriverId IS NOT NULL
) AS x
GROUP BY x.StoreId, x.StoreName
ORDER BY x.StoreName;




--SQL 6: 


SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @StoreId INT = (SELECT Id FROM Store WHERE Name = N'Shawarma Corner');
DECLARE @DeliveredStatus TINYINT = 2;
DECLARE @InProgressStatus TINYINT = 1;
DECLARE @DeliveryTime DATETIME2(0) = '2026-04-30 20:45:00';

DECLARE @Expected INT;
DECLARE @Changed INT = 0;
DECLARE @Outcome VARCHAR(20);

SELECT @Expected = COUNT(*)
FROM [Order]
WHERE StoreId = @StoreId
  AND Status = @InProgressStatus;

BEGIN TRY
    BEGIN TRANSACTION;

    UPDATE [Order]
    SET Status = @DeliveredStatus,
        DeliveryTime = @DeliveryTime
    WHERE StoreId = @StoreId
      AND Status = @InProgressStatus;

    SET @Changed = @@ROWCOUNT;

    IF @Changed = @Expected
    BEGIN
        COMMIT TRANSACTION;
        SET @Outcome = 'Committed';
    END
    ELSE
    BEGIN
        ROLLBACK TRANSACTION;
        SET @Outcome = 'Rolled back';
    END
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    SET @Outcome = 'Rolled back';
END CATCH;

SELECT
    @Expected AS ExpectedCount,
    @Changed AS ChangedCount,
    @Outcome AS ResultStatus;







