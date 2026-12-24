USE master;
GO

IF DB_ID(N'PracticeDelivery') IS NOT NULL
BEGIN
    ALTER DATABASE PracticeDelivery SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE PracticeDelivery;
END;
GO

CREATE DATABASE PracticeDelivery COLLATE SQL_Latin1_General_CP1_CI_AS;
GO

USE PracticeDelivery;
GO

CREATE TABLE Customer (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    PhoneNumber VARCHAR(20) NOT NULL
);

CREATE TABLE Address (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT NULL,
    Name NVARCHAR(50) NOT NULL,
    City NVARCHAR(50) NOT NULL,
    Area NVARCHAR(50) NOT NULL,
    Street NVARCHAR(100) NOT NULL,
    BuildingNo NVARCHAR(20) NOT NULL,
    Floor NVARCHAR(20) NULL
);

CREATE TABLE Store (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    AddressId INT NOT NULL
);

CREATE TABLE Driver (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    PhoneNumber VARCHAR(20) NOT NULL
);

CREATE TABLE License (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    DriverId INT NOT NULL,
    LicenseNumber VARCHAR(30) NOT NULL,
    ExpiryDate DATE NOT NULL
);

CREATE TABLE Vehicle (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    DriverId INT NOT NULL,
    PlateNumber VARCHAR(20) NOT NULL,
    Model NVARCHAR(50) NOT NULL
);

CREATE TABLE [Order] (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT NOT NULL,
    StoreId INT NOT NULL,
    DriverId INT NULL,
    DeliveryAddressId INT NOT NULL,
    OrderTime DATETIME2(0) NOT NULL,
    DeliveryTime DATETIME2(0) NULL,
    Status TINYINT NOT NULL,
    Price DECIMAL(18,3) NOT NULL
);
GO

INSERT INTO Customer (FirstName, LastName, PhoneNumber) VALUES
(N'Sarah',   N'Connor',    '0790000001'),
(N'Michael', N'Brown',     '0790000002'),
(N'Alice',   N'Smith',     '0790000003'),
(N'Bob',     N'Johnson',   '0790000004'),
(N'Charlie', N'Davis',     '0790000005'),
(N'Diana',   N'Prince',    '0790000006'),
(N'Ethan',   N'Hunt',      '0790000007'),
(N'Fiona',   N'Gallagher', '0790000008'),
(N'George',  N'Miller',    '0790000009'),
(N'Hannah',  N'Abbott',    '0790000010'),
(N'Ian',     N'Wright',    '0790000011'),
(N'Julia',   N'Roberts',   '0790000012');

INSERT INTO Address (CustomerId, Name, City, Area, Street, BuildingNo, Floor) VALUES
(1,    N'Home',   N'Amman', N'Khalda',      N'Wasfi Al-Tal St',    N'10', N'2'),
(1,    N'Work',   N'Amman', N'Shmeisani',   N'Abdul Hameed St',    N'15', N'4'),
(2,    N'Home',   N'Amman', N'Sweifieh',    N'Wakalat St',         N'5',  N'1'),
(2,    N'Work',   N'Amman', N'Abdoun',      N'Cairo St',           N'22', N'3'),
(3,    N'Home',   N'Amman', N'Jubeiha',     N'Queen Rania St',     N'8',  N'1'),
(4,    N'Home',   N'Amman', N'Tla Al-Ali',  N'Madina St',          N'12', N'2'),
(5,    N'Home',   N'Amman', N'Dabouq',      N'King Abdullah St',   N'3',  N'1'),
(6,    N'Home',   N'Amman', N'Marj',        N'Airport Rd',         N'19', N'5'),
(7,    N'Home',   N'Amman', N'Weibdeh',     N'Paris Square',       N'4',  N'2'),
(8,    N'Home',   N'Amman', N'Jabal Amman', N'Rainbow St',         N'7',  N'1'),
(9,    N'Home',   N'Amman', N'Rabieh',      N'Makkah St',          N'11', N'3'),
(10,   N'Home',   N'Amman', N'Um Uthaina',  N'Shatt Al-Arab St',   N'14', N'2'),
(11,   N'Home',   N'Amman', N'Gardens',     N'Wasfi Al-Tal St',    N'30', N'4'),
(12,   N'Home',   N'Amman', N'Deir Ghbar',  N'Hussain Bin Ali St', N'9',  N'1'),
(3,    N'Work',   N'Amman', N'Shmeisani',   N'Thaqafa St',         N'2',  N'6'),
(4,    N'Work',   N'Amman', N'Abdali',      N'Boulevard',          N'1',  N'8'),
(NULL, N'Branch', N'Amman', N'Sweifieh',    N'Paris St',           N'20', NULL),
(NULL, N'Branch', N'Amman', N'Khalda',      N'Makkah St',          N'45', NULL),
(NULL, N'Branch', N'Amman', N'Abdoun',      N'Princess Basma',     N'12', NULL),
(NULL, N'Branch', N'Amman', N'Gardens',     N'Gardens St',         N'88', NULL),
(NULL, N'Branch', N'Amman', N'Jubeiha',     N'University St',      N'33', NULL),
(NULL, N'Branch', N'Amman', N'Dabouq',      N'Dabouq Plaza',       N'7',  NULL);

INSERT INTO Store (Name, AddressId) VALUES
(N'Burger Spot',     17),
(N'Shawarma Corner', 18),
(N'Pizza Palace',    19),
(N'Sushi Bar',       20),
(N'Taco Fiesta',     21),
(N'Fresh Market',    22);

INSERT INTO Driver (FirstName, LastName, PhoneNumber) VALUES
(N'Chris',  N'Evans',   '0780000001'),
(N'Mark',   N'Ruffalo', '0780000002'),
(N'Tom',    N'Holland', '0780000003'),
(N'Paul',   N'Rudd',    '0780000004'),
(N'Jeremy', N'Renner',  '0780000005'),
(N'Clark',  N'Gregg',   '0780000006');

INSERT INTO License (DriverId, LicenseNumber, ExpiryDate) VALUES
(1, 'LIC-1001', '2028-05-01'),
(2, 'LIC-1002', '2028-06-15'),
(3, 'LIC-1003', '2027-11-20'),
(4, 'LIC-1004', '2029-01-10'),
(5, 'LIC-1005', '2028-09-30');

INSERT INTO Vehicle (DriverId, PlateNumber, Model) VALUES
(1, '10-11111', N'Toyota Prius'),
(2, '10-22222', N'Hyundai Elantra'),
(3, '10-33333', N'Kia Cerato'),
(4, '10-44444', N'Nissan Sunny'),
(5, '10-55555', N'Honda Civic'),
(6, '10-66666', N'Mitsubishi Lancer'),
(1, '10-77777', N'Yamaha Scooter');

INSERT INTO [Order] (CustomerId, StoreId, DriverId, DeliveryAddressId, OrderTime, DeliveryTime, Status, Price) VALUES
(1,  1, 1,    1,  '2026-01-10 12:00:00', '2026-01-10 12:30:00', 2, 10.250), -- 1
(1,  1, 2,    1,  '2026-01-15 14:00:00', '2026-01-15 14:35:00', 2, 10.500), -- 2
(1,  1, 3,    2,  '2026-01-20 18:00:00', '2026-01-20 18:40:00', 2, 10.000), -- 3
(3,  2, 1,    5,  '2026-04-30 19:10:00', NULL,                  1, 6.500),  -- 4
(4,  2, 2,    6,  '2026-04-30 19:20:00', NULL,                  1, 8.000),  -- 5
(5,  2, 3,    7,  '2026-04-30 19:30:00', NULL,                  1, 5.250),  -- 6
(6,  2, 4,    8,  '2026-04-30 19:40:00', NULL,                  1, 9.750),  -- 7
(2,  3, 1,    3,  '2026-03-01 13:00:00', '2026-03-01 13:30:00', 2, 14.000), -- 8
(3,  2, 1,    5,  '2026-02-05 12:00:00', '2026-02-05 12:25:00', 2, 22.000), -- 9
(4,  2, 2,    6,  '2026-02-06 13:00:00', '2026-02-06 13:30:00', 2, 15.000), -- 10
(5,  3, 2,    7,  '2026-02-10 19:00:00', '2026-02-10 19:40:00', 2, 25.500), -- 11
(6,  3, 3,    8,  '2026-02-11 20:00:00', '2026-02-11 20:30:00', 2, 18.000), -- 12
(7,  4, 3,    9,  '2026-02-15 18:00:00', '2026-02-15 18:45:00', 2, 42.000), -- 13
(8,  4, 4,    10, '2026-02-16 19:00:00', '2026-02-16 19:35:00', 2, 30.000), -- 14
(9,  5, 1,    11, '2026-02-20 15:00:00', '2026-02-20 15:30:00', 2, 19.500), -- 15
(10, 5, 4,    12, '2026-02-21 16:00:00', '2026-02-21 16:25:00', 2, 12.000), -- 16
(11, 1, 2,    13, '2026-02-25 12:00:00', '2026-02-25 12:30:00', 2, 20.000), -- 17
(12, 1, 3,    14, '2026-02-26 13:00:00', '2026-02-26 13:30:00', 2, 15.000), -- 18
(3,  3, 1,    15, '2026-02-27 14:00:00', '2026-02-27 14:30:00', 2, 16.000), -- 19
(4,  4, 2,    16, '2026-02-28 15:00:00', '2026-02-28 15:30:00', 2, 28.000), -- 20
(5,  5, 99,   7,  '2026-03-02 17:00:00', '2026-03-02 17:30:00', 2, 11.000), -- 21
(2,  1, 1,    3,  '2026-01-01 12:00:00', '2026-01-01 12:30:00', 2, 12.000), -- 22
(2,  2, 2,    4,  '2025-12-31 12:00:00', '2025-12-31 12:30:00', 2, 9.500),  -- 23
(2,  1, 2,    3,  '2026-03-31 14:00:00', '2026-03-31 14:30:00', 2, 15.000), -- 24
(2,  4, 3,    3,  '2026-04-30 00:30:00', '2026-04-30 01:00:00', 2, 21.000), -- 25
(2,  5, 4,    4,  '2026-04-30 11:00:00', '2026-04-30 11:30:00', 2, 13.500), -- 26
(1,  2, 1,    1,  '2026-04-30 02:00:00', '2026-04-30 02:30:00', 2, 8.500),  -- 27
(3,  3, 2,    5,  '2026-04-30 05:15:00', '2026-04-30 05:45:00', 2, 17.000), -- 28
(4,  4, 3,    6,  '2026-04-30 09:00:00', '2026-04-30 09:30:00', 2, 24.000), -- 29
(5,  5, 4,    7,  '2026-04-30 12:30:00', '2026-04-30 13:00:00', 2, 11.500), -- 30
(6,  1, 1,    8,  '2026-04-30 15:00:00', '2026-04-30 15:30:00', 2, 14.000), -- 31
(7,  2, 2,    9,  '2026-04-30 18:00:00', '2026-04-30 18:30:00', 2, 7.500),  -- 32
(8,  3, NULL, 10, '2026-04-30 21:15:00', NULL,                  0, 19.000), -- 33
(9,  4, NULL, 11, '2026-04-30 22:45:00', NULL,                  0, 26.000), -- 34
(10, 5, 3,    12, '2026-04-30 23:50:00', '2026-05-01 00:20:00', 2, 13.000), -- 35
(3,  1, 1,    5,  '2026-03-10 12:00:00', '2026-03-10 12:30:00', 2, 10.000), -- 36
(4,  1, 2,    6,  '2026-03-11 12:00:00', '2026-03-11 12:30:00', 2, 11.000), -- 37
(5,  2, 3,    7,  '2026-03-12 12:00:00', '2026-03-12 12:30:00', 2, 7.000),  -- 38
(6,  2, 4,    8,  '2026-03-13 12:00:00', '2026-03-13 12:30:00', 2, 8.000),  -- 39
(7,  3, 1,    9,  '2026-03-14 12:00:00', '2026-03-14 12:30:00', 2, 15.000), -- 40
(8,  3, 2,    10, '2026-03-15 12:00:00', '2026-03-15 12:30:00', 2, 16.000), -- 41
(9,  4, 3,    11, '2026-03-16 12:00:00', '2026-03-16 12:30:00', 2, 22.000), -- 42
(10, 4, 4,    12, '2026-03-17 12:00:00', '2026-03-17 12:30:00', 2, 23.000), -- 43
(11, 5, 1,    13, '2026-03-18 12:00:00', '2026-03-18 12:30:00', 2, 12.000), -- 44
(12, 5, 2,    14, '2026-03-19 12:00:00', '2026-03-19 12:30:00', 2, 13.000), -- 45
(1,  3, 3,    1,  '2026-03-20 12:00:00', '2026-03-20 12:30:00', 2, 14.000), -- 46
(1,  4, 4,    2,  '2026-03-21 12:00:00', '2026-03-21 12:30:00', 2, 25.000), -- 47
(3,  5, 1,    5,  '2026-03-22 12:00:00', '2026-03-22 12:30:00', 2, 11.000), -- 48
(4,  1, 2,    6,  '2026-03-23 12:00:00', NULL,                  3, 12.000), -- 49
(5,  2, 3,    7,  '2026-03-24 12:00:00', NULL,                  3, 6.000),  -- 50
(6,  3, 4,    8,  '2026-03-25 12:00:00', '2026-03-25 12:30:00', 2, 17.000), -- 51
(7,  4, 1,    9,  '2026-03-26 12:00:00', '2026-03-26 12:30:00', 2, 29.000), -- 52
(8,  5, 2,    10, '2026-03-27 12:00:00', '2026-03-27 12:30:00', 2, 10.500), -- 53
(9,  1, 3,    11, '2026-03-28 12:00:00', '2026-03-28 12:30:00', 2, 13.500), -- 54
(10, 2, 4,    12, '2026-03-29 12:00:00', '2026-03-29 12:30:00', 2, 9.000),  -- 55
(11, 3, 1,    13, '2026-04-01 12:00:00', '2026-04-01 12:30:00', 2, 18.500), -- 56
(12, 4, 2,    14, '2026-04-02 12:00:00', '2026-04-02 12:30:00', 2, 27.000), -- 57
(3,  5, 3,    15, '2026-04-03 12:00:00', '2026-04-03 12:30:00', 2, 14.500), -- 58
(4,  1, 4,    16, '2026-04-04 12:00:00', '2026-04-04 12:30:00', 2, 12.500), -- 59
(5,  2, 1,    7,  '2026-05-01 00:30:00', NULL,                  0, 8.000);  -- 60
GO