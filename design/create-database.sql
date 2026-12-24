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
    [Id] int IDENTITY(1,1) NOT NULL,
    [TypeName] nvarchar(50) NOT NULL,
    CONSTRAINT [PK_StoreType] PRIMARY KEY ([Id])
);

CREATE TABLE dbo.[Section]
(
    [Id] int IDENTITY(1,1) NOT NULL,
    [Name] nvarchar(50) NOT NULL,
    CONSTRAINT [PK_Section] PRIMARY KEY ([Id])
);

CREATE TABLE dbo.[OptionGroup]
(
    [Id] int IDENTITY(1,1) NOT NULL,
    [Name] nvarchar(50) NOT NULL,
    CONSTRAINT [PK_OptionGroup] PRIMARY KEY ([Id])
);

CREATE TABLE dbo.[ProductOption]
(
    [Id] int IDENTITY(1,1) NOT NULL,
    [Name] nvarchar(50) NOT NULL,
    CONSTRAINT [PK_ProductOption] PRIMARY KEY ([Id])
);

CREATE TABLE dbo.[Driver]
(
    [Id] int IDENTITY(1,1) NOT NULL,
    [Name] nvarchar(50) NOT NULL,
    [Phone] varchar(20) NOT NULL,
    CONSTRAINT [PK_Driver] PRIMARY KEY ([Id])
);

CREATE TABLE dbo.[User]
(
    [Id] int IDENTITY(1,1) NOT NULL,
    [PhoneNumber] varchar(20) NOT NULL,
    [FirstName] nvarchar(50) NOT NULL,
    [LastName] nvarchar(50) NOT NULL,
    [Gender] tinyint NOT NULL,
    CONSTRAINT [PK_User] PRIMARY KEY ([Id])
);

CREATE TABLE dbo.[Coordinates]
(
    [Id] int IDENTITY(1,1) NOT NULL,
    [Longitude] decimal(9,6) NOT NULL,
    [Latitude] decimal(9,6) NOT NULL,
    [IsDeleted] bit NOT NULL,
    CONSTRAINT [PK_Coordinates] PRIMARY KEY ([Id])
);

CREATE TABLE dbo.[Store]
(
    [Id] int IDENTITY(1,1) NOT NULL,
    [Name] nvarchar(50) NOT NULL,
    [IsWorking] bit NOT NULL,
    [DeliveryFee] decimal(18,3) NOT NULL,
    [CoordinatesId] int NOT NULL,
    [StoreTypeId] int NOT NULL,
    CONSTRAINT [PK_Store] PRIMARY KEY ([Id])
);

CREATE TABLE dbo.[UserLocation]
(
    [Id] int IDENTITY(1,1) NOT NULL,
    [LocationName] nvarchar(50) NOT NULL,
    [City] nvarchar(255) NOT NULL,
    [Area] nvarchar(50) NOT NULL,
    [Street] nvarchar(100) NOT NULL,
    [BuildingNo] nvarchar(10) NOT NULL,
    [Floor] nvarchar(10) NOT NULL,
    [CoordinatesId] int NOT NULL,
    [UserId] int NOT NULL,
    [Notes] nvarchar(max) NULL,
    CONSTRAINT [PK_UserLocation] PRIMARY KEY ([Id])
);

CREATE TABLE dbo.[StoreWorkingHours]
(
    [Id] int IDENTITY(1,1) NOT NULL,
    [StoreId] int NOT NULL,
    [DayOfWeek] tinyint NOT NULL,
    [OpensAt] time(0) NOT NULL,
    [ClosesAt] time(0) NOT NULL,
    CONSTRAINT [PK_StoreWorkingHours] PRIMARY KEY ([Id])
);

CREATE TABLE dbo.[StoreScheduleOverride]
(
    [Id] int IDENTITY(1,1) NOT NULL,
    [StoreId] int NOT NULL,
    [DateUtc] datetime2(0) NOT NULL,
    [IsClosed] bit NOT NULL,
    [OpensAt] time(0) NOT NULL,
    [ClosesAt] time(0) NOT NULL,
    [Name] nvarchar(100) NOT NULL,
    [StartRangeUtc] datetime2(0) NOT NULL,
    [EndRangeUtc] datetime2(0) NOT NULL,
    CONSTRAINT [PK_StoreScheduleOverride] PRIMARY KEY ([Id])
);

CREATE TABLE dbo.[StoreDeliveryZone]
(
    [Id] int IDENTITY(1,1) NOT NULL,
    [StoreId] int NOT NULL,
    [ZoneName] nvarchar(100) NOT NULL,
    [DeliveryFees] decimal(18,3) NOT NULL,
    CONSTRAINT [PK_StoreDeliveryZone] PRIMARY KEY ([Id])
);

CREATE TABLE dbo.[StoreSection]
(
    [Id] int IDENTITY(1,1) NOT NULL,
    [StoreId] int NOT NULL,
    [SectionId] int NOT NULL,
    [DisplayOrder] int NOT NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedAtUtc] datetime2(0) NULL,
    CONSTRAINT [PK_StoreSection] PRIMARY KEY ([Id])
);

CREATE TABLE dbo.[Product]
(
    [Id] int IDENTITY(1,1) NOT NULL,
    [StoreSectionId] int NOT NULL,
    [Name] nvarchar(50) NOT NULL,
    [Price] decimal(18,3) NOT NULL,
    [IsAvailable] bit NOT NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedAtUtc] datetime2(0) NULL,
    CONSTRAINT [PK_Product] PRIMARY KEY ([Id])
);

CREATE TABLE dbo.[ProductAndOptionGroup]
(
    [Id] int IDENTITY(1,1) NOT NULL,
    [OptionGroupId] int NOT NULL,
    [ProductId] int NOT NULL,
    [MinQty] tinyint NOT NULL,
    [MaxQty] tinyint NOT NULL,
    [IsRequired] bit NOT NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedAtUtc] datetime2(0) NULL,
    CONSTRAINT [PK_ProductAndOptionGroup] PRIMARY KEY ([Id])
);

CREATE TABLE dbo.[ProductAndProductOption]
(
    [Id] int IDENTITY(1,1) NOT NULL,
    [ProductOptionId] int NOT NULL,
    [ProductId] int NOT NULL,
    [OptionGroupId] int NOT NULL,
    [Price] decimal(18,3) NOT NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedAtUtc] datetime2(0) NULL,
    CONSTRAINT [PK_ProductAndProductOption] PRIMARY KEY ([Id])
);

CREATE TABLE dbo.[Cart]
(
    [Id] int IDENTITY(1,1) NOT NULL,
    [CustomerId] int NOT NULL,
    [StoreId] int NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedAtUtc] datetime2(0) NULL,
    CONSTRAINT [PK_Cart] PRIMARY KEY ([Id])
);

CREATE TABLE dbo.[CartLine]
(
    [Id] int IDENTITY(1,1) NOT NULL,
    [CartId] int NOT NULL,
    [ProductId] int NOT NULL,
    [Quantity] int NOT NULL,
    [Note] nvarchar(200) NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedAtUtc] datetime2(0) NULL,
    CONSTRAINT [PK_CartLine] PRIMARY KEY ([Id])
);

CREATE TABLE dbo.[CartLineOption]
(
    [Id] int IDENTITY(1,1) NOT NULL,
    [CartLineId] int NOT NULL,
    [ProductOptionId] int NOT NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedAtUtc] datetime2(0) NULL,
    CONSTRAINT [PK_CartLineOption] PRIMARY KEY ([Id])
);

CREATE TABLE dbo.[Order]
(
    [Id] int IDENTITY(1,1) NOT NULL,
    [PaymentMethod] tinyint NOT NULL,
    [StoreId] int NOT NULL,
    [UserId] int NOT NULL,
    [DriverId] int NULL,
    [LocationId] int NULL,
    [OrderPlacedAtUtc] datetime2(0) NULL,
    [OrderStatus] tinyint NOT NULL,
    [DeliveryFee] decimal(18,3) NOT NULL,
    [Note] nvarchar(200) NULL,
    CONSTRAINT [PK_Order] PRIMARY KEY ([Id])
);

CREATE TABLE dbo.[OrderLine]
(
    [Id] int IDENTITY(1,1) NOT NULL,
    [ProductId] int NOT NULL,
    [PriceSnapshot] decimal(18,3) NOT NULL,
    [OrderId] int NOT NULL,
    [Quantity] int NOT NULL,
    [Notes] nvarchar(max) NULL,
    CONSTRAINT [PK_OrderLine] PRIMARY KEY ([Id])
);

CREATE TABLE dbo.[OrderProductOption]
(
    [Id] int IDENTITY(1,1) NOT NULL,
    [OrderLineId] int NOT NULL,
    [ProductOptionId] int NOT NULL,
    [PriceSnapshot] decimal(18,3) NOT NULL,
    CONSTRAINT [PK_OrderProductOption] PRIMARY KEY ([Id])
);

CREATE TABLE dbo.[OrderStatusHistory]
(
    [Id] int IDENTITY(1,1) NOT NULL,
    [OrderId] int NOT NULL,
    [OldStatus] tinyint NOT NULL,
    [NewStatus] tinyint NOT NULL,
    [ChangedAtUtc] datetime2(0) NOT NULL,
    [Reason] nvarchar(200) NULL,
    CONSTRAINT [PK_OrderStatusHistory] PRIMARY KEY ([Id])
);

-- Foreign keys
ALTER TABLE dbo.[Store] ADD CONSTRAINT [FK_Store_Coordinates] FOREIGN KEY ([CoordinatesId]) REFERENCES dbo.[Coordinates]([Id]);
ALTER TABLE dbo.[Store] ADD CONSTRAINT [FK_Store_StoreType] FOREIGN KEY ([StoreTypeId]) REFERENCES dbo.[StoreType]([Id]);

ALTER TABLE dbo.[UserLocation] ADD CONSTRAINT [FK_UserLocation_Coordinates] FOREIGN KEY ([CoordinatesId]) REFERENCES dbo.[Coordinates]([Id]);
ALTER TABLE dbo.[UserLocation] ADD CONSTRAINT [FK_UserLocation_User] FOREIGN KEY ([UserId]) REFERENCES dbo.[User]([Id]);

ALTER TABLE dbo.[StoreWorkingHours] ADD CONSTRAINT [FK_StoreWorkingHours_Store] FOREIGN KEY ([StoreId]) REFERENCES dbo.[Store]([Id]);
ALTER TABLE dbo.[StoreScheduleOverride] ADD CONSTRAINT [FK_StoreScheduleOverride_Store] FOREIGN KEY ([StoreId]) REFERENCES dbo.[Store]([Id]);
ALTER TABLE dbo.[StoreDeliveryZone] ADD CONSTRAINT [FK_StoreDeliveryZone_Store] FOREIGN KEY ([StoreId]) REFERENCES dbo.[Store]([Id]);

ALTER TABLE dbo.[StoreSection] ADD CONSTRAINT [FK_StoreSection_Store] FOREIGN KEY ([StoreId]) REFERENCES dbo.[Store]([Id]);
ALTER TABLE dbo.[StoreSection] ADD CONSTRAINT [FK_StoreSection_Section] FOREIGN KEY ([SectionId]) REFERENCES dbo.[Section]([Id]);

ALTER TABLE dbo.[Product] ADD CONSTRAINT [FK_Product_StoreSection] FOREIGN KEY ([StoreSectionId]) REFERENCES dbo.[StoreSection]([Id]);

ALTER TABLE dbo.[ProductAndOptionGroup] ADD CONSTRAINT [FK_ProductAndOptionGroup_OptionGroup] FOREIGN KEY ([OptionGroupId]) REFERENCES dbo.[OptionGroup]([Id]);
ALTER TABLE dbo.[ProductAndOptionGroup] ADD CONSTRAINT [FK_ProductAndOptionGroup_Product] FOREIGN KEY ([ProductId]) REFERENCES dbo.[Product]([Id]);

ALTER TABLE dbo.[ProductAndProductOption] ADD CONSTRAINT [FK_ProductAndProductOption_ProductOption] FOREIGN KEY ([ProductOptionId]) REFERENCES dbo.[ProductOption]([Id]);
ALTER TABLE dbo.[ProductAndProductOption] ADD CONSTRAINT [FK_ProductAndProductOption_Product] FOREIGN KEY ([ProductId]) REFERENCES dbo.[Product]([Id]);
ALTER TABLE dbo.[ProductAndProductOption] ADD CONSTRAINT [FK_ProductAndProductOption_OptionGroup] FOREIGN KEY ([OptionGroupId]) REFERENCES dbo.[OptionGroup]([Id]);

ALTER TABLE dbo.[Cart] ADD CONSTRAINT [FK_Cart_User] FOREIGN KEY ([CustomerId]) REFERENCES dbo.[User]([Id]);
ALTER TABLE dbo.[Cart] ADD CONSTRAINT [FK_Cart_Store] FOREIGN KEY ([StoreId]) REFERENCES dbo.[Store]([Id]);

ALTER TABLE dbo.[CartLine] ADD CONSTRAINT [FK_CartLine_Cart] FOREIGN KEY ([CartId]) REFERENCES dbo.[Cart]([Id]);
ALTER TABLE dbo.[CartLine] ADD CONSTRAINT [FK_CartLine_Product] FOREIGN KEY ([ProductId]) REFERENCES dbo.[Product]([Id]);

ALTER TABLE dbo.[CartLineOption] ADD CONSTRAINT [FK_CartLineOption_CartLine] FOREIGN KEY ([CartLineId]) REFERENCES dbo.[CartLine]([Id]);
ALTER TABLE dbo.[CartLineOption] ADD CONSTRAINT [FK_CartLineOption_ProductOption] FOREIGN KEY ([ProductOptionId]) REFERENCES dbo.[ProductOption]([Id]);

ALTER TABLE dbo.[Order] ADD CONSTRAINT [FK_Order_Store] FOREIGN KEY ([StoreId]) REFERENCES dbo.[Store]([Id]);
ALTER TABLE dbo.[Order] ADD CONSTRAINT [FK_Order_User] FOREIGN KEY ([UserId]) REFERENCES dbo.[User]([Id]);
ALTER TABLE dbo.[Order] ADD CONSTRAINT [FK_Order_Driver] FOREIGN KEY ([DriverId]) REFERENCES dbo.[Driver]([Id]);
ALTER TABLE dbo.[Order] ADD CONSTRAINT [FK_Order_UserLocation] FOREIGN KEY ([LocationId]) REFERENCES dbo.[UserLocation]([Id]);

ALTER TABLE dbo.[OrderLine] ADD CONSTRAINT [FK_OrderLine_Product] FOREIGN KEY ([ProductId]) REFERENCES dbo.[Product]([Id]);
ALTER TABLE dbo.[OrderLine] ADD CONSTRAINT [FK_OrderLine_Order] FOREIGN KEY ([OrderId]) REFERENCES dbo.[Order]([Id]);

ALTER TABLE dbo.[OrderProductOption] ADD CONSTRAINT [FK_OrderProductOption_OrderLine] FOREIGN KEY ([OrderLineId]) REFERENCES dbo.[OrderLine]([Id]);
ALTER TABLE dbo.[OrderProductOption] ADD CONSTRAINT [FK_OrderProductOption_ProductOption] FOREIGN KEY ([ProductOptionId]) REFERENCES dbo.[ProductOption]([Id]);

ALTER TABLE dbo.[OrderStatusHistory] ADD CONSTRAINT [FK_OrderStatusHistory_Order] FOREIGN KEY ([OrderId]) REFERENCES dbo.[Order]([Id]);

-- Unique constraints
ALTER TABLE dbo.[User] ADD CONSTRAINT [UQ_User_PhoneNumber] UNIQUE ([PhoneNumber]);
ALTER TABLE dbo.[Driver] ADD CONSTRAINT [UQ_Driver_Phone] UNIQUE ([Phone]);
ALTER TABLE dbo.[Cart] ADD CONSTRAINT [UQ_Cart_CustomerId] UNIQUE ([CustomerId]);
GO
