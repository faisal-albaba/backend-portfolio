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





CREATE TABLE dbo.[StoreType]
(
    [ID] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [TypeName] nvarchar(50) NULL
);


CREATE TABLE dbo.[Section]
(
    [ID] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Name] nvarchar(50) NULL
);


CREATE TABLE dbo.[OptionGroup]
(
    [ID] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Name] nvarchar(50) NULL
);


CREATE TABLE dbo.[ProductOption]
(
    [ID] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Name] nvarchar(50) NULL
);


CREATE TABLE dbo.[Driver]
(
    [ID] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Name] nvarchar(50) NULL,
    [Phone] nvarchar(20) NULL
);


CREATE TABLE dbo.[User]
(
    [ID] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [PhoneNumber] nvarchar(20) NULL,
    [FirstName] nvarchar(50) NULL,
    [LastName] nvarchar(50) NULL,
    [gender] tinyint NULL
);


CREATE TABLE dbo.[Coordinates]
(
    [ID] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Longitude] decimal(9,6) NULL,
    [Latitude] decimal(9,6) NULL,
    [IsDeleted] bit NULL
);


CREATE TABLE dbo.[Store]
(
    [ID] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Name] nvarchar(50) NULL,
    [IsWorking] bit NULL,
    [CoordinatesID] int NULL,
    [StoreTypeID] int NULL,
    FOREIGN KEY ([CoordinatesID]) REFERENCES dbo.[Coordinates]([ID]),
    FOREIGN KEY ([StoreTypeID]) REFERENCES dbo.[StoreType]([ID])
);


CREATE TABLE dbo.[UserLocation]
(
    [ID] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [LocationName] nvarchar(50) NULL,
    [City] nvarchar(255) NULL,
    [Area] nvarchar(50) NULL,
    [Street] nvarchar(100) NULL,
    [BuildingNO] nvarchar(10) NULL,
    [Floor] nvarchar(10) NULL,
    [CoordinatesID] int NULL,
    [UserID] int NULL,
    [Notes] nvarchar(max) NULL,
    FOREIGN KEY ([CoordinatesID]) REFERENCES dbo.[Coordinates]([ID]),
    FOREIGN KEY ([UserID]) REFERENCES dbo.[User]([ID])
);


CREATE TABLE dbo.[StoreWorkingHours]
(
    [ID] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [StoreID] int NULL,
    [DayOfWeek] tinyint NULL,
    [OpensAt] time NULL,
    [ClosesAt] time NULL,
    FOREIGN KEY ([StoreID]) REFERENCES dbo.[Store]([ID])
);


CREATE TABLE dbo.[StoreScheduleOverride]
(
    [ID] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [StoreID] int NULL,
    [Date] datetime2 NULL,
    [IsClosed] bit NULL,
    [OpensAt] time NULL,
    [ClosesAt] time NULL,
    [Name] nvarchar(max) NULL,
    [StartRange] datetime2 NULL,
    [EndRange] datetime2 NULL,
    FOREIGN KEY ([StoreID]) REFERENCES dbo.[Store]([ID])
);


CREATE TABLE dbo.[StoreDeliveryZone]
(
    [ID] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [StoreID] int NULL,
    [ZoneName] nvarchar(100) NULL,
    [DeliveryFees] int NULL,
    FOREIGN KEY ([StoreID]) REFERENCES dbo.[Store]([ID])
);


CREATE TABLE dbo.[StoreSection]
(
    [ID] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [StoreID] int NULL,
    [SectionID] int NULL,
    [DisplayOrder] int NULL,
    [IsDeleted] bit NULL,
    [DeletedAt] datetime2 NULL,
    FOREIGN KEY ([StoreID]) REFERENCES dbo.[Store]([ID]),
    FOREIGN KEY ([SectionID]) REFERENCES dbo.[Section]([ID])
);


CREATE TABLE dbo.[Product]
(
    [ID] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [StoreSectionID] int NULL,
    [StoreID] int NULL,
    [Name] nvarchar(50) NULL,
    [Price] decimal(18,3) NULL,
    [IsAvailable] bit NULL,
    [IsDeleted] bit NULL,
    [DeletedAt] datetime2 NULL,
    FOREIGN KEY ([StoreSectionID]) REFERENCES dbo.[StoreSection]([ID]),
    FOREIGN KEY ([StoreID]) REFERENCES dbo.[Store]([ID])
);


CREATE TABLE dbo.[ProductAndOptionGroup]
(
    [ID] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [OptionGroupID] int NULL,
    [ProductID] int NULL,
    [MinQty] tinyint NULL,
    [MaxQty] tinyint NULL,
    [IsRequired] bit NULL,
    [IsDeleted] bit NULL,
    [DeletedAt] datetime2 NULL,
    FOREIGN KEY ([OptionGroupID]) REFERENCES dbo.[OptionGroup]([ID]),
    FOREIGN KEY ([ProductID]) REFERENCES dbo.[Product]([ID])
);


CREATE TABLE dbo.[ProductAndProductOption]
(
    [ID] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [ProductOptionID] int NULL,
    [ProductID] int NULL,
    [OptionGroupID] int NULL,
    [Price] decimal(18,3) NULL,
    [IsDeleted] bit NULL,
    [DeletedAt] datetime2 NULL,
    FOREIGN KEY ([ProductOptionID]) REFERENCES dbo.[ProductOption]([ID]),
    FOREIGN KEY ([ProductID]) REFERENCES dbo.[Product]([ID]),
    FOREIGN KEY ([OptionGroupID]) REFERENCES dbo.[OptionGroup]([ID])
);


CREATE TABLE dbo.[Order]
(
    [ID] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [PaymentMethod] tinyint NULL,
    [StoreID] int NULL,
    [UserID] int NULL,
    [DriverID] int NULL,
    [LocationID] int NULL,
    [OrderPlacedAt] datetime2 NULL,
    [OrderStatus] tinyint NULL,
    [IsCart] bit NULL,
    FOREIGN KEY ([StoreID]) REFERENCES dbo.[Store]([ID]),
    FOREIGN KEY ([UserID]) REFERENCES dbo.[User]([ID]),
    FOREIGN KEY ([DriverID]) REFERENCES dbo.[Driver]([ID]),
    FOREIGN KEY ([LocationID]) REFERENCES dbo.[UserLocation]([ID])
);


CREATE TABLE dbo.[OrderLine]
(
    [ID] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [ProductID] int NULL,
    [PriceSnapshot] decimal(18,3) NULL,
    [OrderID] int NULL,
    [Quantity] int NULL,
    [Notes] nvarchar(max) NULL,
    FOREIGN KEY ([ProductID]) REFERENCES dbo.[Product]([ID]),
    FOREIGN KEY ([OrderID]) REFERENCES dbo.[Order]([ID])
);


CREATE TABLE dbo.[OrderProductOption]
(
    [ID] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [OrderLineID] int NULL,
    [ProductOptionID] int NULL,
    [PriceSnapshot] decimal(18,3) NULL,
    FOREIGN KEY ([OrderLineID]) REFERENCES dbo.[OrderLine]([ID]),
    FOREIGN KEY ([ProductOptionID]) REFERENCES dbo.[ProductOption]([ID])
);


CREATE TABLE dbo.[OrderStatusHistory]
(
    [ID] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Status] nvarchar(20) NULL,
    [Time] datetime2 NULL,
    [Notes] nvarchar(max) NULL,
    [OrderID] int NULL,
    [OldStatus] tinyint NULL,
    [NewStatus] tinyint NULL,
    FOREIGN KEY ([OrderID]) REFERENCES dbo.[Order]([ID])
);