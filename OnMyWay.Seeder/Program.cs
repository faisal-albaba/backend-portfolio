using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Bogus;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using OnMyWay.Data;
using OnMyWay.Data.Entities;
using OnMyWay.Data.Enums;
using OnMyWay.Data.Interceptors;

var builder = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false);
var configuration = builder.Build();

var connectionString = configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("The connection string DefaultConnection is missing from appsettings.json.");
}

Randomizer.Seed = new Random(1501);
var _rand = new Random(1501);
var stopwatch = Stopwatch.StartNew();
int totalWritten = 0;

static void Report(string phase, int count, Stopwatch sw)
{
    Console.WriteLine($"{phase}: wrote {count:N0} rows in {sw.ElapsedMilliseconds / 1000.0:F1}s");
}

using var conn = new SqlConnection(connectionString);
await conn.OpenAsync();

var options = new DbContextOptionsBuilder<AppDbContext>()
    .UseSqlServer(connectionString)
    .AddInterceptors(new AppSaveChangesInterceptor())
    .Options;
using var context = new AppDbContext(options);
context.ChangeTracker.AutoDetectChangesEnabled = false;

if (context.Stores.IgnoreQueryFilters().Any() || context.Users.IgnoreQueryFilters().Any())
{
    Console.WriteLine("The database is not empty, so the Seeder writes nothing.");
    return;
}

// ---------------------------------------------------------------------------
// Coordinates
// ---------------------------------------------------------------------------
var storeCoords = new List<Coordinates>();
var addressCoords = new List<Coordinates>();
for (int i = 0; i < 50; i++)
    storeCoords.Add(new Coordinates { Longitude = (decimal)(_rand.NextDouble() * 0.1) + 35.8m, Latitude = (decimal)(_rand.NextDouble() * 0.1) + 31.9m });
for (int i = 0; i < 35000; i++)
    addressCoords.Add(new Coordinates { Longitude = (decimal)(_rand.NextDouble() * 0.1) + 35.8m, Latitude = (decimal)(_rand.NextDouble() * 0.1) + 31.9m });

context.Coordinates.AddRange(storeCoords);
context.Coordinates.AddRange(addressCoords);
await context.SaveChangesAsync();
totalWritten += storeCoords.Count + addressCoords.Count;
Report("Coordinates", totalWritten, stopwatch);

// ---------------------------------------------------------------------------
// Store types
// ---------------------------------------------------------------------------
var storeTypes = new[]
{
    new StoreType { TypeName = "Restaurant" },
    new StoreType { TypeName = "Grocery" },
    new StoreType { TypeName = "Cafe" }
};
context.StoreTypes.AddRange(storeTypes);
await context.SaveChangesAsync();
totalWritten += storeTypes.Length;
Report("StoreTypes", totalWritten, stopwatch);

var restaurantTypeId = storeTypes[0].Id;
var groceryTypeId = storeTypes[1].Id;
var cafeTypeId = storeTypes[2].Id;

// ---------------------------------------------------------------------------
// Sections
// ---------------------------------------------------------------------------
var sectionNames = new[] { "Burgers", "Sandwiches", "Sides", "Drinks", "Dairy", "Pizza", "Salads", "Desserts", "Breakfast", "Seafood" };
var sections = new List<Section>();
for (int i = 0; i < 30; i++)
    sections.Add(new Section { Name = sectionNames[_rand.Next(sectionNames.Length)] });
context.Sections.AddRange(sections);
await context.SaveChangesAsync();
totalWritten += sections.Count;
Report("Sections", totalWritten, stopwatch);

// ---------------------------------------------------------------------------
// Stores (50)
// ---------------------------------------------------------------------------
var stores = new List<Store>();
for (int i = 0; i < 50; i++)
{
    var type = i % 3 == 0 ? restaurantTypeId : i % 3 == 1 ? groceryTypeId : cafeTypeId;
    stores.Add(new Store
    {
        Name = $"Store {i + 1}",
        IsWorking = true,
        DeliveryFee = 1.000m,
        CoordinatesID = storeCoords[i].Id,
        StoreTypeID = type
    });
}
context.Stores.AddRange(stores);
await context.SaveChangesAsync();
totalWritten += stores.Count;
Report("Stores", totalWritten, stopwatch);

// ---------------------------------------------------------------------------
// Store sections (~500)
// ---------------------------------------------------------------------------
var storeSections = new List<StoreSection>();
int sectionIndex = 0;
foreach (var store in stores)
{
    for (int j = 0; j < 10; j++)
    {
        storeSections.Add(new StoreSection
        {
            StoreID = store.Id,
            SectionID = sections[sectionIndex % sections.Count].Id,
            DisplayOrder = j + 1
        });
        sectionIndex++;
    }
}
context.StoreSections.AddRange(storeSections);
await context.SaveChangesAsync();
totalWritten += storeSections.Count;
Report("StoreSections", totalWritten, stopwatch);

// ---------------------------------------------------------------------------
// Products (~40,000)
// ---------------------------------------------------------------------------
var products = new List<Product>();
int productIndex = 0;
var priceRand = new Random(1501);
var nameRand = new Random(1502);

foreach (var store in stores)
{
    var storeSectionsForStore = storeSections.Where(ss => ss.StoreID == store.Id).ToList();
    for (int j = 0; j < 800; j++)
    {
        var section = storeSectionsForStore[j % storeSectionsForStore.Count];
        bool isAvailable = true;
        int stockQty = 50;

        if (productIndex % 20 == 0) { isAvailable = false; stockQty = 0; }
        else if (productIndex % 50 == 0) { stockQty = 0; isAvailable = false; }

        decimal price = store.StoreTypeID == restaurantTypeId
            ? Math.Round(priceRand.Next(500, 5000) / 100m, 3)
            : store.StoreTypeID == groceryTypeId
                ? Math.Round(priceRand.Next(100, 2000) / 100m, 3)
                : Math.Round(priceRand.Next(50, 1500) / 100m, 3);

        products.Add(new Product
        {
            StoreSectionID = section.Id,
            Name = store.StoreTypeID == restaurantTypeId ? $"Dish {nameRand.Next(1, 10000)}"
                : store.StoreTypeID == groceryTypeId ? $"Item {nameRand.Next(1, 10000)}"
                : $"Drink {nameRand.Next(1, 10000)}",
            Price = price,
            IsAvailable = isAvailable,
            StockQuantity = stockQty
        });
        productIndex++;
    }
}
context.Products.AddRange(products);
await context.SaveChangesAsync();
totalWritten += products.Count;
Report("Products", totalWritten, stopwatch);

// ---------------------------------------------------------------------------
// Option groups, product options, links
// ---------------------------------------------------------------------------
var optionGroups = new List<OptionGroup>();
var productOptions = new List<ProductOption>();
var productAndOptionGroups = new List<ProductAndOptionGroup>();
var productAndProductOptions = new List<ProductAndProductOption>();

string[] groupNames = { "Size", "Extras", "Sauce", "Toppings", "Drink Size" };
string[] optionNames = { "Small", "Medium", "Large", "Extra Cheese", "Pickles", "Jalape\u00f1os", "Garlic Sauce", "Ketchup", "Spicy Mayo", "BBQ Sauce" };

var storeOptionGroups = new Dictionary<int, List<OptionGroup>>();
int optGroupCounter = 0;
foreach (var store in stores)
{
    var groupsForStore = new List<OptionGroup>
    {
        new() { Name = "Size" },
        new() { Name = "Extras" },
        new() { Name = groupNames[2 + (optGroupCounter++ % (groupNames.Length - 2))] }
    };
    storeOptionGroups[store.Id] = groupsForStore;
    optionGroups.AddRange(groupsForStore);
}
context.OptionGroups.AddRange(optionGroups);
await context.SaveChangesAsync();
totalWritten += optionGroups.Count;
Report("OptionGroups", totalWritten, stopwatch);

var optionsByGroup = new Dictionary<int, List<ProductOption>>();
var optCountRand = new Random(1503);
int optCounter = 0;
foreach (var og in optionGroups)
{
    int optionCount = optCountRand.Next(2, 6);
    var groupOptions = new List<ProductOption>(optionCount);
    for (int o = 0; o < optionCount; o++)
    {
        var opt = new ProductOption
        {
            Name = optionNames[optCounter % optionNames.Length] + $" {o + 1}"
        };
        groupOptions.Add(opt);
        productOptions.Add(opt);
        optCounter++;
    }
    optionsByGroup[og.Id] = groupOptions;
}
context.ProductOptions.AddRange(productOptions);
await context.SaveChangesAsync();
totalWritten += productOptions.Count;
Report("ProductOptions", totalWritten, stopwatch);

foreach (var store in stores)
{
    var storeSectionIds = storeSections.Where(ss => ss.StoreID == store.Id).Select(ss => ss.Id).ToHashSet();
    var storeProducts = products.Where(p => storeSectionIds.Contains(p.StoreSectionID)).ToList();
    var storeOGs = storeOptionGroups[store.Id];
    foreach (var product in storeProducts.Take(100))
    {
        foreach (var og in storeOGs.Take(2))
        {
            bool isSize = og.Name is "Size" or "Drink Size";
            productAndOptionGroups.Add(new ProductAndOptionGroup
            {
                ProductID = product.Id,
                OptionGroupID = og.Id,
                MinQty = isSize ? (byte)1 : (byte)0,
                MaxQty = isSize ? (byte)1 : (byte)3,
                IsRequired = isSize
            });
        }
    }
}
context.ProductAndOptionGroups.AddRange(productAndOptionGroups);
await context.SaveChangesAsync();
totalWritten += productAndOptionGroups.Count;
Report("ProductAndOptionGroups", totalWritten, stopwatch);

var prodOptRand = new Random(1504);
foreach (var store in stores)
{
    var storeSectionIds = storeSections.Where(ss => ss.StoreID == store.Id).Select(ss => ss.Id).ToHashSet();
    var storeProducts = products.Where(p => storeSectionIds.Contains(p.StoreSectionID)).Take(100).ToList();
    var storeOGs = storeOptionGroups[store.Id].Take(2).ToList();
    foreach (var product in storeProducts)
    {
        foreach (var og in storeOGs)
        {
            foreach (var opt in optionsByGroup[og.Id])
            {
                productAndProductOptions.Add(new ProductAndProductOption
                {
                    ProductID = product.Id,
                    ProductOptionID = opt.Id,
                    OptionGroupID = og.Id,
                    Price = Math.Round(prodOptRand.Next(0, 200) / 100m, 3)
                });
            }
        }
    }
}
context.ProductAndProductOptions.AddRange(productAndProductOptions);
await context.SaveChangesAsync();
totalWritten += productAndProductOptions.Count;
Report("ProductAndProductOptions", totalWritten, stopwatch);

// ---------------------------------------------------------------------------
// Drivers (200)
// ---------------------------------------------------------------------------
int driverCounter = 0;
var drivers = new List<Driver>();
for (int i = 0; i < 200; i++)
    drivers.Add(new Driver { Name = $"Driver {i + 1}", Phone = $"07{driverCounter++.ToString("D8")}" });
context.Drivers.AddRange(drivers);
await context.SaveChangesAsync();
totalWritten += drivers.Count;
Report("Drivers", totalWritten, stopwatch);

// ---------------------------------------------------------------------------
// Users (20,000)
// ---------------------------------------------------------------------------
var users = new List<User>();
for (int i = 0; i < 20000; i++)
    users.Add(new User
    {
        PhoneNumber = $"07{i.ToString("D8")}",
        FirstName = $"First{i}",
        LastName = $"Last{i}",
        Gender = (enGender)(i % 2 + 1),
        Email = $"user{i}@example.com"
    });
context.Users.AddRange(users);
await context.SaveChangesAsync();
totalWritten += users.Count;
Report("Users", totalWritten, stopwatch);

// ---------------------------------------------------------------------------
// Addresses (~35,000)
// ---------------------------------------------------------------------------
var userIds = context.Users.IgnoreQueryFilters().Select(u => u.Id).ToList();
var addresses = new List<UserLocation>();
int addrCoordIndex = 0;
int addrUserIndex = 0;
string[] locationNames = { "Home", "Work", "Apartment", "Office" };
string[] areas = { "Khalda", "Shmeisani", "Sweifieh", "Ras Al-Ain", "Jabal Amman" };
string[] streets = { "Wasfi Al-Tal Street", "Rainbow Street", "Wakalat Street", "Al-Shareef Naser Street" };

for (int i = 0; i < 35000; i++)
{
    addresses.Add(new UserLocation
    {
        LocationName = locationNames[_rand.Next(locationNames.Length)],
        City = "Amman",
        Area = areas[_rand.Next(areas.Length)],
        Street = streets[_rand.Next(streets.Length)],
        BuildingNO = _rand.Next(1, 200).ToString(),
        Floor = _rand.Next(1, 20).ToString(),
        Notes = _rand.NextDouble() < 0.3 ? "Please ring the bell." : null,
        CoordinatesID = addressCoords[addrCoordIndex++ % addressCoords.Count].Id,
        UserID = userIds[addrUserIndex++ % userIds.Count]
    });
}
context.UserLocations.AddRange(addresses);
await context.SaveChangesAsync();
totalWritten += addresses.Count;
Report("Addresses", totalWritten, stopwatch);

// ---------------------------------------------------------------------------
// Store working hours
// ---------------------------------------------------------------------------
var workingHours = new List<StoreWorkingHours>();
foreach (var store in stores)
    for (int d = 1; d <= 7; d++)
        workingHours.Add(new StoreWorkingHours
        {
            StoreID = store.Id,
            DayOfWeek = (enDayOfWeek)d,
            OpensAt = new TimeOnly(8, 0),
            ClosesAt = new TimeOnly(23, 0)
        });
context.StoreWorkingHours.AddRange(workingHours);
await context.SaveChangesAsync();
totalWritten += workingHours.Count;
Report("StoreWorkingHours", totalWritten, stopwatch);

// ---------------------------------------------------------------------------
// Prepare lookups for orders
// ---------------------------------------------------------------------------
var storeList = context.Stores.IgnoreQueryFilters()
    .Select(s => new { s.Id, s.StoreTypeID, s.DeliveryFee })
    .ToList();
var allUsers = context.Users.IgnoreQueryFilters().Select(u => u.Id).ToList();
var allAddresses = context.UserLocations.IgnoreQueryFilters()
    .Select(a => new { a.Id, a.UserID })
    .ToList();
var allDrivers = context.Drivers.IgnoreQueryFilters().Select(d => d.Id).ToList();
var allProducts = context.Products.IgnoreQueryFilters()
    .Select(p => new { p.Id, p.StoreSection.StoreID, p.Price })
    .ToList();
var productByStore = allProducts.GroupBy(p => p.StoreID).ToDictionary(g => g.Key, g => g.ToList());
var productOptionLinks = context.ProductAndProductOptions.IgnoreQueryFilters()
    .Select(ppo => new { ppo.ProductID, ppo.ProductOptionID, ppo.Price, OptionName = ppo.ProductOption.Name })
    .ToList();

Console.WriteLine($"Lookup data: {storeList.Count} stores, {allUsers.Count} users, {allDrivers.Count} drivers, {allProducts.Count} products, {allAddresses.Count} addresses");

// Pre-compute lookups
var productPriceLookup = allProducts.ToDictionary(p => p.Id, p => p.Price);
var userAddressLookup = allAddresses
    .GroupBy(a => a.UserID)
    .ToDictionary(g => g.Key, g => g.Select(a => a.Id).ToArray());
var productOptionLookup = productOptionLinks
    .GroupBy(opo => opo.ProductID)
    .ToDictionary(g => g.Key, g => g.Select(opo => new { opo.ProductOptionID, opo.Price, opo.OptionName }).ToArray());

// ---------------------------------------------------------------------------
// Order status distribution
// ---------------------------------------------------------------------------
var statusDistribution = new (enOrderStatus status, double weight)[]
{
    (enOrderStatus.Delivered, 0.70),
    (enOrderStatus.Declined, 0.15),
    (enOrderStatus.Cancelled, 0.10),
    (enOrderStatus.Pending, 0.02),
    (enOrderStatus.Accepted, 0.01),
    (enOrderStatus.Preparing, 0.01),
    (enOrderStatus.OutForDelivery, 0.01)
};

var paymentMethods = new[] { enPaymentMethod.Cash, enPaymentMethod.Card };
var declineReasons = new[] { "Store too busy", "Out of stock", "Customer cancelled", "Payment failed" };
var cancelReasons = new[] { "Driver could not reach customer", "Customer not home", "Address wrong", "Customer cancelled" };

var startDate = DateTime.UtcNow.AddMonths(-12);
var monthCounter = new Dictionary<string, int>();
var usedOrderCodes = new HashSet<string>();

// ---------------------------------------------------------------------------
// Orders (300,000) - SqlBulkCopy for speed
// ---------------------------------------------------------------------------
Console.WriteLine("Starting Orders...");
var orderStopwatch = Stopwatch.StartNew();

int batchSize = 50000;
int orderIndex = 0;

while (orderIndex < 300000)
{
    // ---- Generate orders ----
    var orderBatch = new List<Order>(batchSize);

    for (int b = 0; b < batchSize && orderIndex < 300000; b++, orderIndex++)
    {
        var store = storeList[orderIndex % storeList.Count];
        var userId = allUsers[orderIndex % allUsers.Count];

        var userAddrs = userAddressLookup.TryGetValue(userId, out var addrs) ? addrs : null;
        if (userAddrs == null || userAddrs.Length == 0)
        {
            orderIndex++;
            b--;
            continue;
        }
        var addressId = userAddrs[_rand.Next(userAddrs.Length)];

        var daysOffset = _rand.Next(0, 365);
        var placedAtUtc = startDate.AddDays(daysOffset)
            .AddHours(_rand.Next(0, 23))
            .AddMinutes(_rand.Next(0, 60));

        var randVal = _rand.NextDouble();
        double cumulative = 0;
        enOrderStatus status = enOrderStatus.Pending;
        foreach (var (s, w) in statusDistribution)
        {
            cumulative += w;
            if (randVal <= cumulative)
            {
                status = s;
                break;
            }
        }

        var yearMonth = placedAtUtc.ToString("yyMM");
        if (!monthCounter.ContainsKey(yearMonth))
            monthCounter[yearMonth] = 0;

        string orderCode;
        do
        {
            var counter = monthCounter[yearMonth] % 1000;
            monthCounter[yearMonth]++;
            var randomMiddle = _rand.Next(10000, 99999);
            orderCode = $"{yearMonth}{randomMiddle:D5}{counter:D3}";
        } while (!usedOrderCodes.Add(orderCode));

        int? driverId = null;
        if (status == enOrderStatus.OutForDelivery || status == enOrderStatus.Delivered || status == enOrderStatus.Cancelled)
            driverId = allDrivers[orderIndex % allDrivers.Count];

        orderBatch.Add(new Order
        {
            UserID = userId,
            StoreID = store.Id,
            LocationID = addressId,
            DriverID = driverId,
            OrderPlacedAtUtc = placedAtUtc,
            OrderStatus = status,
            PaymentMethod = paymentMethods[orderIndex % 2],
            IsCart = false,
            IsDeleted = false,
            OrderCode = orderCode,
            ItemsTotal = 0,
            DeliveryFee = store.DeliveryFee,
            Total = 0,
            Note = orderIndex % 10 == 0 ? "Please ring the bell." : null
        });
    }

    // SqlBulkCopy orders into temp table
    var orderTable = new DataTable();
    orderTable.Columns.Add("Id", typeof(int));
    orderTable.Columns.Add("UserID", typeof(int));
    orderTable.Columns.Add("StoreID", typeof(int));
    orderTable.Columns.Add("LocationID", typeof(int));
    orderTable.Columns.Add("DriverID", typeof(int));
    orderTable.Columns.Add("OrderPlacedAtUtc", typeof(DateTime));
    orderTable.Columns.Add("OrderStatus", typeof(byte));
    orderTable.Columns.Add("PaymentMethod", typeof(byte));
    orderTable.Columns.Add("IsCart", typeof(bool));
    orderTable.Columns.Add("IsDeleted", typeof(bool));
    orderTable.Columns.Add("OrderCode", typeof(string));
    orderTable.Columns.Add("ItemsTotal", typeof(decimal));
    orderTable.Columns.Add("DeliveryFee", typeof(decimal));
    orderTable.Columns.Add("Total", typeof(decimal));
    orderTable.Columns.Add("Note", typeof(string));
    orderTable.Columns.Add("CreatedAtUtc", typeof(DateTime));
    orderTable.Columns.Add("UpdatedAtUtc", typeof(DateTime));
    orderTable.Columns.Add("DeletedAtUtc", typeof(DateTime));

    int orderIdCounter = 0;
    foreach (var order in orderBatch)
    {
        orderTable.Rows.Add(
            ++orderIdCounter,
            order.UserID,
            order.StoreID,
            order.LocationID,
            order.DriverID,
            order.OrderPlacedAtUtc,
            (byte)order.OrderStatus,
            (byte)order.PaymentMethod,
            false,
            false,
            order.OrderCode,
            0m,
            order.DeliveryFee,
            0m,
            order.Note,
            DateTime.UtcNow,
            DateTime.UtcNow,
            DBNull.Value
        );
    }

    using var bulkCopy = new SqlBulkCopy(conn);
    bulkCopy.DestinationTableName = "#TempOrders";
    bulkCopy.BatchSize = batchSize;
    bulkCopy.BulkCopyTimeout = 300;
    bulkCopy.ColumnMappings.Add("Id", "Id");
    bulkCopy.ColumnMappings.Add("UserID", "UserID");
    bulkCopy.ColumnMappings.Add("StoreID", "StoreID");
    bulkCopy.ColumnMappings.Add("LocationID", "LocationID");
    bulkCopy.ColumnMappings.Add("DriverID", "DriverID");
    bulkCopy.ColumnMappings.Add("OrderPlacedAtUtc", "OrderPlacedAtUtc");
    bulkCopy.ColumnMappings.Add("OrderStatus", "OrderStatus");
    bulkCopy.ColumnMappings.Add("PaymentMethod", "PaymentMethod");
    bulkCopy.ColumnMappings.Add("IsCart", "IsCart");
    bulkCopy.ColumnMappings.Add("IsDeleted", "IsDeleted");
    bulkCopy.ColumnMappings.Add("OrderCode", "OrderCode");
    bulkCopy.ColumnMappings.Add("ItemsTotal", "ItemsTotal");
    bulkCopy.ColumnMappings.Add("DeliveryFee", "DeliveryFee");
    bulkCopy.ColumnMappings.Add("Total", "Total");
    bulkCopy.ColumnMappings.Add("Note", "Note");
    bulkCopy.ColumnMappings.Add("CreatedAtUtc", "CreatedAtUtc");
    bulkCopy.ColumnMappings.Add("UpdatedAtUtc", "UpdatedAtUtc");
    bulkCopy.ColumnMappings.Add("DeletedAtUtc", "DeletedAtUtc");
    await bulkCopy.WriteToServerAsync(orderTable);

    // INSERT from temp table into [Order] with OUTPUT INSERTED.Id
    var maxOrderIdBefore = await ExecScalar<int>("SELECT ISNULL(MAX(Id), 0) FROM [Order]");
    await ExecNonQuery("INSERT INTO [Order] (Id, UserID, StoreID, LocationID, DriverID, OrderPlacedAtUtc, OrderStatus, PaymentMethod, IsCart, IsDeleted, OrderCode, ItemsTotal, DeliveryFee, Total, Note, CreatedAtUtc, UpdatedAtUtc, DeletedAtUtc) SELECT Id, UserID, StoreID, LocationID, DriverID, OrderPlacedAtUtc, OrderStatus, PaymentMethod, IsCart, IsDeleted, OrderCode, ItemsTotal, DeliveryFee, Total, Note, CreatedAtUtc, UpdatedAtUtc, DeletedAtUtc FROM #TempOrders");
    var maxOrderIdAfter = await ExecScalar<int>("SELECT ISNULL(MAX(Id), 0) FROM [Order]");
    await ExecNonQuery("DROP TABLE #TempOrders");

    // Map order batch index to actual OrderId
    var orderIdMap = new Dictionary<int, int>();
    for (int i = 0; i < orderBatch.Count; i++)
        orderIdMap[i] = maxOrderIdBefore + i + 1;

    // ---- Generate lines, options, history using known OrderIds ----
    var lineBatch = new List<OrderLine>(batchSize * 3);
    var optBatch = new List<OrderProductOption>(batchSize);
    var histBatch = new List<OrderStatusHistory>(batchSize * 4);
    var optsPerLine = new List<int>(batchSize * 3);

    foreach (var order in orderBatch)
    {
        var store = storeList.First(s => s.Id == order.StoreID);
        var storeProducts = productByStore.TryGetValue(store.Id, out var ps) ? ps : allProducts;
        int lineCount = _rand.Next(1, 9);
        if (lineCount > storeProducts.Count) lineCount = storeProducts.Count;

        var selectedProductIds = new List<int>();
        var usedIndices = new HashSet<int>();
        while (selectedProductIds.Count < lineCount)
        {
            var idx = _rand.Next(storeProducts.Count);
            if (usedIndices.Add(idx))
                selectedProductIds.Add(storeProducts[idx].Id);
        }

        decimal itemsTotal = 0;

        var histTime = order.OrderPlacedAtUtc.Value.AddMinutes(5);
        histBatch.Add(new OrderStatusHistory
        {
            CustomerOrderId = order.Id,
            OldStatus = enOrderStatus.Pending,
            NewStatus = order.OrderStatus,
            ChangedAtUtc = histTime,
            Reason = (order.OrderStatus == enOrderStatus.Declined || order.OrderStatus == enOrderStatus.Cancelled)
                ? (order.OrderStatus == enOrderStatus.Declined ? declineReasons[_rand.Next(declineReasons.Length)] : cancelReasons[_rand.Next(cancelReasons.Length)])
                : null
        });

        if (order.OrderStatus == enOrderStatus.Delivered)
        {
            histBatch.Add(new OrderStatusHistory { CustomerOrderId = order.Id, OldStatus = enOrderStatus.Pending, NewStatus = enOrderStatus.Accepted, ChangedAtUtc = histTime.AddMinutes(10), Reason = null });
            histBatch.Add(new OrderStatusHistory { CustomerOrderId = order.Id, OldStatus = enOrderStatus.Accepted, NewStatus = enOrderStatus.Preparing, ChangedAtUtc = histTime.AddMinutes(20), Reason = null });
            histBatch.Add(new OrderStatusHistory { CustomerOrderId = order.Id, OldStatus = enOrderStatus.Preparing, NewStatus = enOrderStatus.OutForDelivery, ChangedAtUtc = histTime.AddMinutes(30), Reason = null });
            histBatch.Add(new OrderStatusHistory { CustomerOrderId = order.Id, OldStatus = enOrderStatus.OutForDelivery, NewStatus = enOrderStatus.Delivered, ChangedAtUtc = histTime.AddMinutes(45), Reason = null });
        }
        else if (order.OrderStatus == enOrderStatus.Cancelled)
        {
            histBatch.Add(new OrderStatusHistory { CustomerOrderId = order.Id, OldStatus = enOrderStatus.Pending, NewStatus = enOrderStatus.Accepted, ChangedAtUtc = histTime.AddMinutes(10), Reason = null });
            histBatch.Add(new OrderStatusHistory { CustomerOrderId = order.Id, OldStatus = enOrderStatus.Accepted, NewStatus = enOrderStatus.OutForDelivery, ChangedAtUtc = histTime.AddMinutes(20), Reason = null });
            histBatch.Add(new OrderStatusHistory { CustomerOrderId = order.Id, OldStatus = enOrderStatus.OutForDelivery, NewStatus = enOrderStatus.Cancelled, ChangedAtUtc = histTime.AddMinutes(30), Reason = cancelReasons[_rand.Next(cancelReasons.Length)] });
        }
        else if (order.OrderStatus == enOrderStatus.Accepted)
            histBatch.Add(new OrderStatusHistory { CustomerOrderId = order.Id, OldStatus = enOrderStatus.Pending, NewStatus = enOrderStatus.Accepted, ChangedAtUtc = histTime.AddMinutes(10), Reason = null });
        else if (order.OrderStatus == enOrderStatus.Preparing)
        {
            histBatch.Add(new OrderStatusHistory { CustomerOrderId = order.Id, OldStatus = enOrderStatus.Pending, NewStatus = enOrderStatus.Accepted, ChangedAtUtc = histTime.AddMinutes(10), Reason = null });
            histBatch.Add(new OrderStatusHistory { CustomerOrderId = order.Id, OldStatus = enOrderStatus.Accepted, NewStatus = enOrderStatus.Preparing, ChangedAtUtc = histTime.AddMinutes(20), Reason = null });
        }
        else if (order.OrderStatus == enOrderStatus.OutForDelivery)
        {
            histBatch.Add(new OrderStatusHistory { CustomerOrderId = order.Id, OldStatus = enOrderStatus.Pending, NewStatus = enOrderStatus.Accepted, ChangedAtUtc = histTime.AddMinutes(10), Reason = null });
            histBatch.Add(new OrderStatusHistory { CustomerOrderId = order.Id, OldStatus = enOrderStatus.Accepted, NewStatus = enOrderStatus.Preparing, ChangedAtUtc = histTime.AddMinutes(20), Reason = null });
            histBatch.Add(new OrderStatusHistory { CustomerOrderId = order.Id, OldStatus = enOrderStatus.Preparing, NewStatus = enOrderStatus.OutForDelivery, ChangedAtUtc = histTime.AddMinutes(30), Reason = null });
        }

        foreach (var pid in selectedProductIds)
        {
            var price = productPriceLookup[pid];
            var qty = _rand.Next(1, 4);
            itemsTotal += price * qty;
            lineBatch.Add(new OrderLine
            {
                OrderID = order.Id,
                ProductID = pid,
                ProductName = $"Product {pid}",
                Quantity = qty,
                PriceSnapshot = price,
                Notes = null,
                IsDeleted = false
            });

            int numOpts = 0;
            if (_rand.NextDouble() < 0.3f)
            {
                numOpts = _rand.Next(1, 3);
                var optsForProduct = productOptionLookup.TryGetValue(pid, out var opts) ? opts : Array.Empty<dynamic>();
                int actualOpts = 0;
                foreach (var opo in optsForProduct.Take(numOpts))
                {
                    optBatch.Add(new OrderProductOption
                    {
                        OrderLineID = 0,
                        ProductOptionID = opo.ProductOptionID,
                        OptionName = opo.OptionName,
                        PriceSnapshot = opo.Price,
                        IsDeleted = false
                    });
                    actualOpts++;
                }
                optsPerLine.Add(actualOpts);
            }
            else
            {
                optsPerLine.Add(0);
            }
        }

        order.ItemsTotal = itemsTotal;
        order.Total = itemsTotal + store.DeliveryFee;
    }

    // Save lines using raw SQL bulk insert
    var lineTable = new DataTable();
    lineTable.Columns.Add("Id", typeof(int));
    lineTable.Columns.Add("OrderID", typeof(int));
    lineTable.Columns.Add("ProductID", typeof(int));
    lineTable.Columns.Add("ProductName", typeof(string));
    lineTable.Columns.Add("Quantity", typeof(int));
    lineTable.Columns.Add("PriceSnapshot", typeof(decimal));
    lineTable.Columns.Add("Notes", typeof(string));
    lineTable.Columns.Add("IsDeleted", typeof(bool));
    lineTable.Columns.Add("CreatedAtUtc", typeof(DateTime));
    lineTable.Columns.Add("UpdatedAtUtc", typeof(DateTime));
    lineTable.Columns.Add("DeletedAtUtc", typeof(DateTime));

    int lineIdCounter = 0;
    foreach (var line in lineBatch)
    {
        lineTable.Rows.Add(
            ++lineIdCounter,
            line.OrderID,
            line.ProductID,
            line.ProductName,
            line.Quantity,
            line.PriceSnapshot,
            line.Notes,
            line.IsDeleted,
            DateTime.UtcNow,
            DateTime.UtcNow,
            DBNull.Value
        );
    }

    using var lineBulkCopy = new SqlBulkCopy(conn);
    lineBulkCopy.DestinationTableName = "#TempOrderLines";
    lineBulkCopy.BatchSize = batchSize * 3;
    lineBulkCopy.BulkCopyTimeout = 300;
    lineBulkCopy.ColumnMappings.Add("Id", "Id");
    lineBulkCopy.ColumnMappings.Add("OrderID", "OrderID");
    lineBulkCopy.ColumnMappings.Add("ProductID", "ProductID");
    lineBulkCopy.ColumnMappings.Add("ProductName", "ProductName");
    lineBulkCopy.ColumnMappings.Add("Quantity", "Quantity");
    lineBulkCopy.ColumnMappings.Add("PriceSnapshot", "PriceSnapshot");
    lineBulkCopy.ColumnMappings.Add("Notes", "Notes");
    lineBulkCopy.ColumnMappings.Add("IsDeleted", "IsDeleted");
    lineBulkCopy.ColumnMappings.Add("CreatedAtUtc", "CreatedAtUtc");
    lineBulkCopy.ColumnMappings.Add("UpdatedAtUtc", "UpdatedAtUtc");
    lineBulkCopy.ColumnMappings.Add("DeletedAtUtc", "DeletedAtUtc");
    await lineBulkCopy.WriteToServerAsync(lineTable);

    var maxLineIdBefore = await ExecScalar<int>("SELECT ISNULL(MAX(Id), 0) FROM [OrderLine]");
    await ExecNonQuery("INSERT INTO [OrderLine] (Id, OrderID, ProductID, ProductName, Quantity, PriceSnapshot, Notes, IsDeleted, CreatedAtUtc, UpdatedAtUtc, DeletedAtUtc) SELECT Id, OrderID, ProductID, ProductName, Quantity, PriceSnapshot, Notes, IsDeleted, CreatedAtUtc, UpdatedAtUtc, DeletedAtUtc FROM #TempOrderLines");
    var maxLineIdAfter = await ExecScalar<int>("SELECT ISNULL(MAX(Id), 0) FROM [OrderLine]");
    await ExecNonQuery("DROP TABLE #TempOrderLines");

    // Fix option OrderLineIDs
    int optIdx = 0;
    for (int i = 0; i < lineBatch.Count; i++)
    {
        var line = lineBatch[i];
        for (int o = 0; o < optsPerLine[i]; o++)
        {
            optBatch[optIdx].OrderLineID = maxLineIdBefore + lineBatch.IndexOf(line) + 1;
            optIdx++;
        }
    }

    // Insert options using raw SQL bulk insert
    var optTable = new DataTable();
    optTable.Columns.Add("Id", typeof(int));
    optTable.Columns.Add("OrderLineID", typeof(int));
    optTable.Columns.Add("ProductOptionID", typeof(int));
    optTable.Columns.Add("OptionName", typeof(string));
    optTable.Columns.Add("PriceSnapshot", typeof(decimal));
    optTable.Columns.Add("IsDeleted", typeof(bool));
    optTable.Columns.Add("CreatedAtUtc", typeof(DateTime));
    optTable.Columns.Add("UpdatedAtUtc", typeof(DateTime));
    optTable.Columns.Add("DeletedAtUtc", typeof(DateTime));

    int optIdCounter = 0;
    foreach (var opt in optBatch)
    {
        optTable.Rows.Add(
            ++optIdCounter,
            opt.OrderLineID,
            opt.ProductOptionID,
            opt.OptionName,
            opt.PriceSnapshot,
            false,
            DateTime.UtcNow,
            DateTime.UtcNow,
            DBNull.Value
        );
    }

    using var optBulkCopy = new SqlBulkCopy(conn);
    optBulkCopy.DestinationTableName = "#TempOrderProductOptions";
    optBulkCopy.BatchSize = batchSize;
    optBulkCopy.BulkCopyTimeout = 300;
    optBulkCopy.ColumnMappings.Add("Id", "Id");
    optBulkCopy.ColumnMappings.Add("OrderLineID", "OrderLineID");
    optBulkCopy.ColumnMappings.Add("ProductOptionID", "ProductOptionID");
    optBulkCopy.ColumnMappings.Add("OptionName", "OptionName");
    optBulkCopy.ColumnMappings.Add("PriceSnapshot", "PriceSnapshot");
    optBulkCopy.ColumnMappings.Add("IsDeleted", "IsDeleted");
    optBulkCopy.ColumnMappings.Add("CreatedAtUtc", "CreatedAtUtc");
    optBulkCopy.ColumnMappings.Add("UpdatedAtUtc", "UpdatedAtUtc");
    optBulkCopy.ColumnMappings.Add("DeletedAtUtc", "DeletedAtUtc");
    await optBulkCopy.WriteToServerAsync(optTable);

    await ExecNonQuery("INSERT INTO [OrderProductOption] (Id, OrderLineID, ProductOptionID, OptionName, PriceSnapshot, IsDeleted, CreatedAtUtc, UpdatedAtUtc, DeletedAtUtc) SELECT Id, OrderLineID, ProductOptionID, OptionName, PriceSnapshot, IsDeleted, CreatedAtUtc, UpdatedAtUtc, DeletedAtUtc FROM #TempOrderProductOptions");
    await ExecNonQuery("DROP TABLE #TempOrderProductOptions");

    // Insert history using raw SQL bulk insert
    var histTable = new DataTable();
    histTable.Columns.Add("Id", typeof(int));
    histTable.Columns.Add("CustomerOrderID", typeof(int));
    histTable.Columns.Add("OldStatus", typeof(byte));
    histTable.Columns.Add("NewStatus", typeof(byte));
    histTable.Columns.Add("ChangedAtUtc", typeof(DateTime));
    histTable.Columns.Add("Reason", typeof(string));
    histTable.Columns.Add("CreatedAtUtc", typeof(DateTime));
    histTable.Columns.Add("UpdatedAtUtc", typeof(DateTime));
    histTable.Columns.Add("DeletedAtUtc", typeof(DateTime));

    int histIdCounter = 0;
    foreach (var h in histBatch)
    {
        histTable.Rows.Add(
            ++histIdCounter,
            h.CustomerOrderId,
            h.OldStatus,
            h.NewStatus,
            h.ChangedAtUtc,
            h.Reason,
            DateTime.UtcNow,
            DateTime.UtcNow,
            DBNull.Value
        );
    }

    using var histBulkCopy = new SqlBulkCopy(conn);
    histBulkCopy.DestinationTableName = "#TempOrderStatusHistory";
    histBulkCopy.BatchSize = batchSize * 4;
    histBulkCopy.BulkCopyTimeout = 300;
    histBulkCopy.ColumnMappings.Add("Id", "Id");
    histBulkCopy.ColumnMappings.Add("CustomerOrderID", "CustomerOrderID");
    histBulkCopy.ColumnMappings.Add("OldStatus", "OldStatus");
    histBulkCopy.ColumnMappings.Add("NewStatus", "NewStatus");
    histBulkCopy.ColumnMappings.Add("ChangedAtUtc", "ChangedAtUtc");
    histBulkCopy.ColumnMappings.Add("Reason", "Reason");
    histBulkCopy.ColumnMappings.Add("CreatedAtUtc", "CreatedAtUtc");
    histBulkCopy.ColumnMappings.Add("UpdatedAtUtc", "UpdatedAtUtc");
    histBulkCopy.ColumnMappings.Add("DeletedAtUtc", "DeletedAtUtc");
    await histBulkCopy.WriteToServerAsync(histTable);

    await ExecNonQuery("INSERT INTO [OrderStatusHistory] (Id, CustomerOrderID, OldStatus, NewStatus, ChangedAtUtc, Reason, CreatedAtUtc, UpdatedAtUtc, DeletedAtUtc) SELECT Id, CustomerOrderID, OldStatus, NewStatus, ChangedAtUtc, Reason, CreatedAtUtc, UpdatedAtUtc, DeletedAtUtc FROM #TempOrderStatusHistory");
    await ExecNonQuery("DROP TABLE #TempOrderStatusHistory");

    totalWritten += orderBatch.Count + lineBatch.Count + optBatch.Count + histBatch.Count;
    Report($"Orders ({orderIndex - batchSize + 1}-{orderIndex})", totalWritten, stopwatch);
}

orderStopwatch.Stop();
Console.WriteLine($"\nTotal orders time: {orderStopwatch.ElapsedMilliseconds / 1000.0:F1}s");
Console.WriteLine($"\n=== SEEDER COMPLETE ===");
Console.WriteLine($"Total rows written: {totalWritten:N0}");
Console.WriteLine($"Total time: {stopwatch.ElapsedMilliseconds / 1000.0:F1}s");
