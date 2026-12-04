IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [Coordinates] (
    [Id] int NOT NULL IDENTITY,
    [Longitude] decimal(9,6) NOT NULL,
    [Latitude] decimal(9,6) NOT NULL,
    [IsDeleted] bit NOT NULL,
    CONSTRAINT [PK_Coordinates] PRIMARY KEY ([Id])
);

CREATE TABLE [Driver] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(50) NOT NULL,
    [Phone] nvarchar(20) NOT NULL,
    CONSTRAINT [PK_Driver] PRIMARY KEY ([Id])
);

CREATE TABLE [OptionGroup] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(50) NOT NULL,
    CONSTRAINT [PK_OptionGroup] PRIMARY KEY ([Id])
);

CREATE TABLE [ProductOption] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(50) NOT NULL,
    CONSTRAINT [PK_ProductOption] PRIMARY KEY ([Id])
);

CREATE TABLE [Section] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(50) NOT NULL,
    CONSTRAINT [PK_Section] PRIMARY KEY ([Id])
);

CREATE TABLE [StoreType] (
    [Id] int NOT NULL IDENTITY,
    [TypeName] nvarchar(50) NOT NULL,
    CONSTRAINT [PK_StoreType] PRIMARY KEY ([Id])
);

CREATE TABLE [User] (
    [Id] int NOT NULL IDENTITY,
    [PhoneNumber] nvarchar(20) NOT NULL,
    [FirstName] nvarchar(50) NOT NULL,
    [LastName] nvarchar(50) NOT NULL,
    [gender] tinyint NOT NULL,
    [Email] nvarchar(200) NULL,
    CONSTRAINT [PK_User] PRIMARY KEY ([Id])
);

CREATE TABLE [Store] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(50) NOT NULL,
    [IsWorking] bit NOT NULL,
    [CoordinatesID] int NOT NULL,
    [StoreTypeID] int NOT NULL,
    CONSTRAINT [PK_Store] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Store_Coordinates_CoordinatesID] FOREIGN KEY ([CoordinatesID]) REFERENCES [Coordinates] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Store_StoreType_StoreTypeID] FOREIGN KEY ([StoreTypeID]) REFERENCES [StoreType] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [UserLocation] (
    [Id] int NOT NULL IDENTITY,
    [LocationName] nvarchar(50) NOT NULL,
    [City] nvarchar(255) NOT NULL,
    [Area] nvarchar(50) NOT NULL,
    [Street] nvarchar(100) NOT NULL,
    [BuildingNO] int NOT NULL,
    [Floor] int NOT NULL,
    [CoordinatesID] int NOT NULL,
    [UserID] int NOT NULL,
    [Notes] nvarchar(max) NULL,
    CONSTRAINT [PK_UserLocation] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_UserLocation_Coordinates_CoordinatesID] FOREIGN KEY ([CoordinatesID]) REFERENCES [Coordinates] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_UserLocation_User_UserID] FOREIGN KEY ([UserID]) REFERENCES [User] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [StoreDeliveryZone] (
    [Id] int NOT NULL IDENTITY,
    [StoreID] int NOT NULL,
    [ZoneName] nvarchar(100) NOT NULL,
    [DeliveryFees] int NOT NULL,
    CONSTRAINT [PK_StoreDeliveryZone] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_StoreDeliveryZone_Store_StoreID] FOREIGN KEY ([StoreID]) REFERENCES [Store] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [StoreScheduleOverride] (
    [Id] int NOT NULL IDENTITY,
    [StoreID] int NOT NULL,
    [Date] datetime2 NOT NULL,
    [IsClosed] bit NOT NULL,
    [OpensAt] time NOT NULL,
    [ClosesAt] time NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    [StartRange] datetime2 NOT NULL,
    [EndRange] datetime2 NOT NULL,
    CONSTRAINT [PK_StoreScheduleOverride] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_StoreScheduleOverride_Store_StoreID] FOREIGN KEY ([StoreID]) REFERENCES [Store] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [StoreSection] (
    [Id] int NOT NULL IDENTITY,
    [StoreID] int NOT NULL,
    [SectionID] int NOT NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedAt] datetime2 NULL,
    CONSTRAINT [PK_StoreSection] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_StoreSection_Section_SectionID] FOREIGN KEY ([SectionID]) REFERENCES [Section] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_StoreSection_Store_StoreID] FOREIGN KEY ([StoreID]) REFERENCES [Store] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [StoreWorkingHours] (
    [Id] int NOT NULL IDENTITY,
    [StoreID] int NOT NULL,
    [DayOfWeek] tinyint NOT NULL,
    [OpensAt] time NOT NULL,
    [ClosesAt] time NOT NULL,
    CONSTRAINT [PK_StoreWorkingHours] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_StoreWorkingHours_Store_StoreID] FOREIGN KEY ([StoreID]) REFERENCES [Store] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Order] (
    [Id] int NOT NULL IDENTITY,
    [PaymentMethod] tinyint NOT NULL,
    [StoreID] int NOT NULL,
    [UserID] int NOT NULL,
    [DriverID] int NULL,
    [LocationID] int NULL,
    [OrderPlacedAt] datetime2 NULL,
    [OrderStatus] tinyint NOT NULL,
    [IsCart] bit NOT NULL,
    CONSTRAINT [PK_Order] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Order_Driver_DriverID] FOREIGN KEY ([DriverID]) REFERENCES [Driver] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Order_Store_StoreID] FOREIGN KEY ([StoreID]) REFERENCES [Store] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Order_UserLocation_LocationID] FOREIGN KEY ([LocationID]) REFERENCES [UserLocation] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Order_User_UserID] FOREIGN KEY ([UserID]) REFERENCES [User] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Product] (
    [Id] int NOT NULL IDENTITY,
    [StoreSectionID] int NOT NULL,
    [StoreID] int NOT NULL,
    [Name] nvarchar(50) NOT NULL,
    [Price] decimal(18,3) NOT NULL,
    [IsAvailable] bit NOT NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedAt] datetime2 NULL,
    CONSTRAINT [PK_Product] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Product_StoreSection_StoreSectionID] FOREIGN KEY ([StoreSectionID]) REFERENCES [StoreSection] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Product_Store_StoreID] FOREIGN KEY ([StoreID]) REFERENCES [Store] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [OrderStatusHistory] (
    [Id] int NOT NULL IDENTITY,
    [Status] nvarchar(20) NOT NULL,
    [Time] datetime2 NOT NULL,
    [Notes] nvarchar(max) NULL,
    [OrderID] int NOT NULL,
    [OldStatus] tinyint NOT NULL,
    [NewStatus] tinyint NOT NULL,
    CONSTRAINT [PK_OrderStatusHistory] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_OrderStatusHistory_Order_OrderID] FOREIGN KEY ([OrderID]) REFERENCES [Order] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [OrderLine] (
    [Id] int NOT NULL IDENTITY,
    [ProductID] int NOT NULL,
    [PriceSnapshot] decimal(18,3) NOT NULL,
    [OrderID] int NOT NULL,
    [Quantity] int NOT NULL,
    [Notes] nvarchar(max) NULL,
    CONSTRAINT [PK_OrderLine] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_OrderLine_Order_OrderID] FOREIGN KEY ([OrderID]) REFERENCES [Order] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_OrderLine_Product_ProductID] FOREIGN KEY ([ProductID]) REFERENCES [Product] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [ProductAndOptionGroup] (
    [Id] int NOT NULL IDENTITY,
    [OptionGroupID] int NOT NULL,
    [ProductID] int NOT NULL,
    [MinQty] tinyint NOT NULL,
    [MaxQty] tinyint NOT NULL,
    [IsRequired] bit NOT NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedAt] datetime2 NULL,
    CONSTRAINT [PK_ProductAndOptionGroup] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ProductAndOptionGroup_OptionGroup_OptionGroupID] FOREIGN KEY ([OptionGroupID]) REFERENCES [OptionGroup] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductAndOptionGroup_Product_ProductID] FOREIGN KEY ([ProductID]) REFERENCES [Product] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [ProductAndProductOption] (
    [Id] int NOT NULL IDENTITY,
    [ProductOptionID] int NOT NULL,
    [ProductID] int NOT NULL,
    [Price] decimal(18,3) NOT NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedAt] datetime2 NULL,
    CONSTRAINT [PK_ProductAndProductOption] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ProductAndProductOption_ProductOption_ProductOptionID] FOREIGN KEY ([ProductOptionID]) REFERENCES [ProductOption] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductAndProductOption_Product_ProductID] FOREIGN KEY ([ProductID]) REFERENCES [Product] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [OrderProductOption] (
    [Id] int NOT NULL IDENTITY,
    [OrderLineID] int NOT NULL,
    [ProductOptionID] int NOT NULL,
    [PriceSnapshot] decimal(18,3) NOT NULL,
    CONSTRAINT [PK_OrderProductOption] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_OrderProductOption_OrderLine_OrderLineID] FOREIGN KEY ([OrderLineID]) REFERENCES [OrderLine] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_OrderProductOption_ProductOption_ProductOptionID] FOREIGN KEY ([ProductOptionID]) REFERENCES [ProductOption] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_Order_DriverID] ON [Order] ([DriverID]);

CREATE INDEX [IX_Order_LocationID] ON [Order] ([LocationID]);

CREATE INDEX [IX_Order_StoreID] ON [Order] ([StoreID]);

CREATE INDEX [IX_Order_UserID] ON [Order] ([UserID]);

CREATE INDEX [IX_OrderLine_OrderID] ON [OrderLine] ([OrderID]);

CREATE INDEX [IX_OrderLine_ProductID] ON [OrderLine] ([ProductID]);

CREATE INDEX [IX_OrderProductOption_OrderLineID] ON [OrderProductOption] ([OrderLineID]);

CREATE INDEX [IX_OrderProductOption_ProductOptionID] ON [OrderProductOption] ([ProductOptionID]);

CREATE INDEX [IX_OrderStatusHistory_OrderID] ON [OrderStatusHistory] ([OrderID]);

CREATE INDEX [IX_Product_StoreID] ON [Product] ([StoreID]);

CREATE INDEX [IX_Product_StoreSectionID] ON [Product] ([StoreSectionID]);

CREATE INDEX [IX_ProductAndOptionGroup_OptionGroupID] ON [ProductAndOptionGroup] ([OptionGroupID]);

CREATE INDEX [IX_ProductAndOptionGroup_ProductID] ON [ProductAndOptionGroup] ([ProductID]);

CREATE INDEX [IX_ProductAndProductOption_ProductID] ON [ProductAndProductOption] ([ProductID]);

CREATE INDEX [IX_ProductAndProductOption_ProductOptionID] ON [ProductAndProductOption] ([ProductOptionID]);

CREATE INDEX [IX_Store_CoordinatesID] ON [Store] ([CoordinatesID]);

CREATE INDEX [IX_Store_StoreTypeID] ON [Store] ([StoreTypeID]);

CREATE INDEX [IX_StoreDeliveryZone_StoreID] ON [StoreDeliveryZone] ([StoreID]);

CREATE INDEX [IX_StoreScheduleOverride_StoreID] ON [StoreScheduleOverride] ([StoreID]);

CREATE INDEX [IX_StoreSection_SectionID] ON [StoreSection] ([SectionID]);

CREATE INDEX [IX_StoreSection_StoreID] ON [StoreSection] ([StoreID]);

CREATE INDEX [IX_StoreWorkingHours_StoreID] ON [StoreWorkingHours] ([StoreID]);

CREATE UNIQUE INDEX [IX_User_Email] ON [User] ([Email]) WHERE [Email] IS NOT NULL;

CREATE INDEX [IX_UserLocation_CoordinatesID] ON [UserLocation] ([CoordinatesID]);

CREATE INDEX [IX_UserLocation_UserID] ON [UserLocation] ([UserID]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261203181242_InitialCreate', N'10.0.15');

COMMIT;
GO

