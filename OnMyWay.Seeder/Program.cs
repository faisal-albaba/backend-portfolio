using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Bogus;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using OnMyWay.Data;
using OnMyWay.Data.Entities;
using OnMyWay.Data.Enums;
using OnMyWay.Data.Interceptors;

var configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
    .Build();

var connectionString = configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("The connection string DefaultConnection is missing from appsettings.json.");
}

Randomizer.Seed = new Random(1501);
var rand = new Random(1501);
var faker = new Faker("en");
var totalStopwatch = Stopwatch.StartNew();
var phaseStopwatch = Stopwatch.StartNew();
int totalWritten = 0;

void ReportTable(string tableName, int rowCount, double? overrideSeconds = null)
{
    double elapsedSec = overrideSeconds ?? phaseStopwatch.ElapsedMilliseconds / 1000.0;
    totalWritten += rowCount;
    Console.WriteLine($"{tableName,-24} | {rowCount,9:N0} rows | {elapsedSec,6:F2}s");
    phaseStopwatch.Restart();
}

static string Truncate(string value, int maxLength)
    => value.Length <= maxLength ? value : value[..maxLength];

static object DbVal<T>(T? value) where T : struct
    => value.HasValue ? value.Value : DBNull.Value;

static object DbStr(string? value)
    => value is null ? DBNull.Value : value;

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

using var conn = new SqlConnection(connectionString);
await conn.OpenAsync();

// ---------------------------------------------------------------------------
// 1. Coordinates (50 stores + 35,000 addresses)
// ---------------------------------------------------------------------------
var storeCoords = new List<Coordinates>(50);
var addressCoords = new List<Coordinates>(35000);

for (int i = 0; i < 50; i++)
{
    storeCoords.Add(new Coordinates
    {
        Latitude = Math.Round((decimal)(31.90 + rand.NextDouble() * 0.12), 6),
        Longitude = Math.Round((decimal)(35.82 + rand.NextDouble() * 0.14), 6)
    });
}

for (int i = 0; i < 35000; i++)
{
    addressCoords.Add(new Coordinates
    {
        Latitude = Math.Round((decimal)(31.88 + rand.NextDouble() * 0.16), 6),
        Longitude = Math.Round((decimal)(35.80 + rand.NextDouble() * 0.18), 6)
    });
}

context.Coordinates.AddRange(storeCoords);
context.Coordinates.AddRange(addressCoords);
await context.SaveChangesAsync();
ReportTable("Coordinates", storeCoords.Count + addressCoords.Count);

// ---------------------------------------------------------------------------
// 2. StoreTypes (3)
// ---------------------------------------------------------------------------
var storeTypes = new[]
{
    new StoreType { TypeName = "Restaurant" },
    new StoreType { TypeName = "Grocery" },
    new StoreType { TypeName = "Cafe" }
};
context.StoreTypes.AddRange(storeTypes);
await context.SaveChangesAsync();
ReportTable("StoreType", storeTypes.Length);

int restaurantTypeId = storeTypes[0].Id;
int groceryTypeId = storeTypes[1].Id;
int cafeTypeId = storeTypes[2].Id;

// ---------------------------------------------------------------------------
// 3. Sections (20)
// ---------------------------------------------------------------------------
string[] sectionNames =
[
    "Burgers", "Sandwiches", "Grilled", "Pizza", "Sides",
    "Salads", "Desserts", "Breakfast", "Seafood", "Family Meals",
    "Cold Drinks", "Hot Drinks", "Juices", "Bakery", "Dairy",
    "Snacks", "Fresh Produce", "Pantry", "Coffee & Espresso", "Cakes"
];
var sections = sectionNames.Select(name => new Section { Name = name }).ToList();
context.Sections.AddRange(sections);
await context.SaveChangesAsync();
ReportTable("Section", sections.Count);

// ---------------------------------------------------------------------------
// 4. Stores (50)
// ---------------------------------------------------------------------------
string[] restaurantSuffixes = ["Grill", "Kitchen", "Bistro", "Diner", "House", "Eatery"];
string[] grocerySuffixes = ["Market", "Mart", "Grocer", "Basket", "Pantry", "Fresh"];
string[] cafeSuffixes = ["Cafe", "Roastery", "Coffee", "Bakery", "Lounge", "Brew"];
decimal[] fees = [0.500m, 1.000m, 1.500m, 2.000m];

var usedStoreNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
var stores = new List<Store>(50);

for (int i = 0; i < 50; i++)
{
    int typeId = i % 3 == 0 ? restaurantTypeId : i % 3 == 1 ? groceryTypeId : cafeTypeId;
    string[] suffixes = typeId == restaurantTypeId ? restaurantSuffixes
        : typeId == groceryTypeId ? grocerySuffixes : cafeSuffixes;

    string storeName;
    if (i == 0)
    {
        storeName = "Cedar Grill House";
        usedStoreNames.Add(storeName);
    }
    else
    {
        do
        {
            var baseName = $"{faker.Address.CityPrefix()} {faker.Name.LastName()}".Trim();
            storeName = Truncate($"{baseName} {suffixes[rand.Next(suffixes.Length)]}", 50);
        } while (!usedStoreNames.Add(storeName));
    }

    stores.Add(new Store
    {
        Name = storeName,
        IsWorking = true,
        DeliveryFee = fees[rand.Next(fees.Length)],
        CoordinatesID = storeCoords[i].Id,
        StoreTypeID = typeId
    });
}

context.Stores.AddRange(stores);
await context.SaveChangesAsync();
ReportTable("Store", stores.Count);

// ---------------------------------------------------------------------------
// 5. StoreWorkingHours (350)
// ---------------------------------------------------------------------------
var workingHours = new List<StoreWorkingHours>(350);
foreach (var store in stores)
{
    for (int d = 1; d <= 7; d++)
    {
        workingHours.Add(new StoreWorkingHours
        {
            StoreID = store.Id,
            DayOfWeek = (enDayOfWeek)d,
            OpensAt = new TimeOnly(8, 0),
            ClosesAt = new TimeOnly(23, 30)
        });
    }
}
context.StoreWorkingHours.AddRange(workingHours);
await context.SaveChangesAsync();
ReportTable("StoreWorkingHours", workingHours.Count);

// ---------------------------------------------------------------------------
// 6. StoreSections (500: 10 per store)
// ---------------------------------------------------------------------------
var restaurantSections = sections.Take(11).ToList(); // includes Cold Drinks
var grocerySections = sections.Skip(10).Take(8).Concat([sections[6], sections[7]]).ToList();
var cafeSections = sections.Skip(10).Take(10).ToList();

var storeSections = new List<StoreSection>(500);
foreach (var store in stores)
{
    var pool = store.StoreTypeID == restaurantTypeId ? restaurantSections
        : store.StoreTypeID == groceryTypeId ? grocerySections : cafeSections;

    for (int j = 0; j < 10; j++)
    {
        storeSections.Add(new StoreSection
        {
            StoreID = store.Id,
            SectionID = pool[j % pool.Count].Id,
            DisplayOrder = j + 1
        });
    }
}
context.StoreSections.AddRange(storeSections);
await context.SaveChangesAsync();
ReportTable("StoreSection", storeSections.Count);

// ---------------------------------------------------------------------------
// 7. Products (40,000: 800 per store with category-appropriate pricing)
// ---------------------------------------------------------------------------
string[] drinkItems = ["Cola", "Sparkling Water", "Mineral Water", "Lemon Soda", "Orange Soda", "Iced Tea"];
string[] restaurantSides = ["Crispy Fries", "Garlic Bread", "Coleslaw", "Onion Rings", "Mozzarella Sticks", "Caesar Salad", "Fattoush Salad", "Chocolate Cake"];
string[] restaurantMains = ["Classic Burger", "Grilled Chicken Sandwich", "Shawarma Wrap", "Margherita Pizza", "Pepperoni Pizza", "BBQ Chicken Burger", "Crispy Chicken Tenders", "Grilled Kabab Plate"];
string[] restaurantFamily = ["Family Grill Feast", "Family Burger Box", "Mega Shawarma Platter", "Mixed Grill Family Tray", "Party Pizza Combo", "Family Chicken Bucket"];

string[] groceryDrinks = ["Canned Cola", "Spring Water", "Apple Juice Box", "Lemon Iced Tea", "Sparkling Soda"];
string[] groceryStaples = ["Whole Milk 1L", "Greek Yogurt", "Fresh Khobez Bread", "Cheddar Cheese", "Free-Range Eggs 12pc", "Olive Oil 500ml", "Basmati Rice 2kg", "Roma Tomatoes 1kg"];
string[] groceryBulk = ["Extra Virgin Olive Oil 3L", "Premium Rice 10kg", "Family Meat Pack", "Artisan Cheese Platter", "Roasted Nuts Box 1kg"];

string[] cafeDrinks = ["Espresso Shot", "Mineral Water", "Canned Cola", "Mint Lemonade", "Green Tea"];
string[] cafeRegular = ["Iced Spanish Latte", "Caramel Macchiato", "Classic Cappuccino", "Berry Smoothie", "Butter Croissant", "Blueberry Muffin"];
string[] cafeBoxes = ["Whole Pistachio Cake", "Coffee Bean Box 1kg", "Assorted Pastry Gift Box", "Family Brunch Box", "Tiramisu Tray"];

string[] flavors = ["Classic", "Spicy", "Smoky", "Herb", "Roasted", "Golden", "Signature", "Garden", "Homestyle", "Special"];

var products = new List<Product>(40000);
var sectionById = sections.ToDictionary(s => s.Id, s => s.Name);
var storeTypeById = stores.ToDictionary(s => s.Id, s => s.StoreTypeID);
var storeSectionToStore = storeSections.ToDictionary(ss => ss.Id, ss => ss.StoreID);
var sectionsByStore = storeSections.GroupBy(ss => ss.StoreID).ToDictionary(g => g.Key, g => g.ToList());

int productIndex = 0;
foreach (var store in stores)
{
    var ssList = sectionsByStore[store.Id];
    for (int j = 0; j < 800; j++)
    {
        var ss = ssList[j % ssList.Count];
        int stockQty = rand.Next(20, 150);
        bool isAvailable = true;

        if (productIndex % 25 == 0)
        {
            isAvailable = false;
            stockQty = 0;
        }
        else if (productIndex % 40 == 0)
        {
            stockQty = 0;
        }

        string name;
        decimal price;
        int roll = j % 20;

        if (store.StoreTypeID == restaurantTypeId)
        {
            if (roll < 3)
            {
                name = $"{flavors[rand.Next(flavors.Length)]} {drinkItems[rand.Next(drinkItems.Length)]}";
                price = Math.Round(rand.Next(45, 95) / 100m, 3); // under 1 JD
            }
            else if (roll < 8)
            {
                name = $"{flavors[rand.Next(flavors.Length)]} {restaurantSides[rand.Next(restaurantSides.Length)]}";
                price = Math.Round(rand.Next(125, 425) / 100m, 3);
            }
            else if (roll < 17)
            {
                name = $"{flavors[rand.Next(flavors.Length)]} {restaurantMains[rand.Next(restaurantMains.Length)]}";
                price = Math.Round(rand.Next(325, 950) / 100m, 3);
            }
            else
            {
                name = $"{flavors[rand.Next(flavors.Length)]} {restaurantFamily[rand.Next(restaurantFamily.Length)]}";
                price = Math.Round(rand.Next(1000, 2600) / 100m, 3); // 10+ JD
            }
        }
        else if (store.StoreTypeID == groceryTypeId)
        {
            if (roll < 4)
            {
                name = $"{flavors[rand.Next(flavors.Length)]} {groceryDrinks[rand.Next(groceryDrinks.Length)]}";
                price = Math.Round(rand.Next(35, 95) / 100m, 3);
            }
            else if (roll < 15)
            {
                name = groceryStaples[rand.Next(groceryStaples.Length)];
                price = Math.Round(rand.Next(100, 550) / 100m, 3);
            }
            else
            {
                name = groceryBulk[rand.Next(groceryBulk.Length)];
                price = Math.Round(rand.Next(1000, 2200) / 100m, 3);
            }
        }
        else
        {
            if (roll < 5)
            {
                name = cafeDrinks[rand.Next(cafeDrinks.Length)];
                price = Math.Round(rand.Next(45, 95) / 100m, 3);
            }
            else if (roll < 16)
            {
                name = $"{flavors[rand.Next(flavors.Length)]} {cafeRegular[rand.Next(cafeRegular.Length)]}";
                price = Math.Round(rand.Next(150, 475) / 100m, 3);
            }
            else
            {
                name = cafeBoxes[rand.Next(cafeBoxes.Length)];
                price = Math.Round(rand.Next(1000, 2400) / 100m, 3);
            }
        }

        products.Add(new Product
        {
            StoreSectionID = ss.Id,
            Name = Truncate(name, 50),
            Price = price,
            IsAvailable = isAvailable,
            StockQuantity = stockQty
        });
        productIndex++;
    }
}

context.Products.AddRange(products);
await context.SaveChangesAsync();
ReportTable("Product", products.Count);

// ---------------------------------------------------------------------------
// 8. OptionGroups, ProductOptions, ProductAndOptionGroup, ProductAndProductOption
// ---------------------------------------------------------------------------
string[] sizeNames = ["Small", "Regular", "Medium", "Large", "Family Size"];
string[] extraNames = ["Extra Cheese", "Pickles", "Jalapenos", "Mushrooms", "Crispy Onions"];
string[] sauceNames = ["Garlic Sauce", "Ketchup", "Spicy Mayo", "BBQ Sauce", "Honey Mustard"];
string[] thirdGroupTitles = ["Sauce", "Toppings", "Add-ons"];

var optionGroups = new List<OptionGroup>(150);
var storeOptionGroups = new Dictionary<int, List<OptionGroup>>(50);

for (int s = 0; s < stores.Count; s++)
{
    var store = stores[s];
    var list = new List<OptionGroup>
    {
        new() { Name = "Size" },
        new() { Name = "Extras" },
        new() { Name = thirdGroupTitles[s % thirdGroupTitles.Length] }
    };
    storeOptionGroups[store.Id] = list;
    optionGroups.AddRange(list);
}
context.OptionGroups.AddRange(optionGroups);
await context.SaveChangesAsync();
ReportTable("OptionGroup", optionGroups.Count);

var productOptions = new List<ProductOption>();
var optionsByGroup = new Dictionary<int, List<ProductOption>>();

foreach (var og in optionGroups)
{
    int optionCount = rand.Next(2, 6); // 2 to 5 options per group
    string[] sourcePool = og.Name == "Size" ? sizeNames
        : og.Name == "Extras" ? extraNames : sauceNames;

    var list = new List<ProductOption>(optionCount);
    for (int i = 0; i < optionCount; i++)
    {
        var opt = new ProductOption { Name = sourcePool[i % sourcePool.Length] };
        list.Add(opt);
        productOptions.Add(opt);
    }
    optionsByGroup[og.Id] = list;
}
context.ProductOptions.AddRange(productOptions);
await context.SaveChangesAsync();
ReportTable("ProductOption", productOptions.Count);

var productsByStore = products
    .GroupBy(p => storeSectionToStore[p.StoreSectionID])
    .ToDictionary(g => g.Key, g => g.ToList());

var productAndOptionGroups = new List<ProductAndOptionGroup>();
var productAndProductOptions = new List<ProductAndProductOption>();
var productOptionGroupsLookup = new Dictionary<int, List<(int OptionGroupId, byte MinQty, byte MaxQty, List<(int OptionId, string OptionName, decimal Price)> Options)>>();

foreach (var store in stores)
{
    var storeOgs = storeOptionGroups[store.Id];
    foreach (var product in productsByStore[store.Id].Take(150))
    {
        var groupsForProduct = new List<(int, byte, byte, List<(int, string, decimal)>)>();
        foreach (var og in storeOgs.Take(2))
        {
            bool isRequired = og.Name == "Size";
            byte minQty = isRequired ? (byte)1 : (byte)0;
            byte maxQty = isRequired ? (byte)1 : (byte)3;

            productAndOptionGroups.Add(new ProductAndOptionGroup
            {
                ProductID = product.Id,
                OptionGroupID = og.Id,
                MinQty = minQty,
                MaxQty = maxQty,
                IsRequired = isRequired
            });

            var opts = new List<(int, string, decimal)>();
            var groupOpts = optionsByGroup[og.Id];
            for (int i = 0; i < groupOpts.Count; i++)
            {
                var opt = groupOpts[i];
                decimal extraPrice = isRequired && i == 0
                    ? 0m
                    : Math.Round(rand.Next(2, 16) * 0.25m, 3);

                productAndProductOptions.Add(new ProductAndProductOption
                {
                    ProductID = product.Id,
                    ProductOptionID = opt.Id,
                    OptionGroupID = og.Id,
                    Price = extraPrice
                });
                opts.Add((opt.Id, opt.Name, extraPrice));
            }
            groupsForProduct.Add((og.Id, minQty, maxQty, opts));
        }
        productOptionGroupsLookup[product.Id] = groupsForProduct;
    }
}

context.ProductAndOptionGroups.AddRange(productAndOptionGroups);
await context.SaveChangesAsync();
ReportTable("ProductAndOptionGroup", productAndOptionGroups.Count);

context.ProductAndProductOptions.AddRange(productAndProductOptions);
await context.SaveChangesAsync();
ReportTable("ProductAndProductOption", productAndProductOptions.Count);

// ---------------------------------------------------------------------------
// 9. Drivers (200)
// ---------------------------------------------------------------------------
var drivers = new List<Driver>(200);
for (int i = 0; i < 200; i++)
{
    drivers.Add(new Driver
    {
        Name = Truncate(faker.Name.FullName(), 50),
        Phone = $"077{1000000 + i:D7}"
    });
}
context.Drivers.AddRange(drivers);
await context.SaveChangesAsync();
ReportTable("Driver", drivers.Count);

// ---------------------------------------------------------------------------
// 10. Users (20,000)
// ---------------------------------------------------------------------------
var users = new List<User>(20000);
string[] emailDomains = ["example.com", "mail.jo", "onmyway.test", "inbox.jo"];

for (int i = 0; i < 20000; i++)
{
    string first = Truncate(faker.Name.FirstName(), 50);
    string last = Truncate(faker.Name.LastName(), 50);
    string cleanFirst = new string(first.Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant();
    string cleanLast = new string(last.Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant();
    if (string.IsNullOrEmpty(cleanFirst)) cleanFirst = "user";
    if (string.IsNullOrEmpty(cleanLast)) cleanLast = "customer";

    users.Add(new User
    {
        FirstName = first,
        LastName = last,
        PhoneNumber = $"079{1000000 + i:D7}",
        Email = Truncate($"{cleanFirst}.{cleanLast}.{i}@{emailDomains[i % emailDomains.Length]}", 200),
        Gender = (enGender)((i % 2) + 1)
    });
}
context.Users.AddRange(users);
await context.SaveChangesAsync();
ReportTable("User", users.Count);

// ---------------------------------------------------------------------------
// 11. Addresses / UserLocations (35,000 — every user guaranteed >= 1 address)
// ---------------------------------------------------------------------------
string[] locationLabels = ["Home", "Work", "Apartment", "Office"];
string[] areas = ["Abdoun", "Sweifieh", "Khalda", "Shmeisani", "Dabouq", "Ras Al-Ain", "Jabal Amman", "Tla' Al-Ali"];

var addresses = new List<UserLocation>(35000);
for (int i = 0; i < 35000; i++)
{
    int userIdx = i < 20000 ? i : rand.Next(20000);
    addresses.Add(new UserLocation
    {
        LocationName = locationLabels[rand.Next(locationLabels.Length)],
        City = "Amman",
        Area = areas[rand.Next(areas.Length)],
        Street = Truncate(faker.Address.StreetName(), 100),
        BuildingNO = rand.Next(1, 250).ToString(),
        Floor = rand.Next(0, 15).ToString(),
        Notes = rand.NextDouble() < 0.35 ? Truncate(faker.Lorem.Sentence(5), 500) : null,
        CoordinatesID = addressCoords[i].Id,
        UserID = users[userIdx].Id
    });
}
context.UserLocations.AddRange(addresses);
await context.SaveChangesAsync();
ReportTable("UserLocation", addresses.Count);

// Release EF tracked entities before order generation
context.ChangeTracker.Clear();

// ---------------------------------------------------------------------------
// 12. Lookups for 300,000 Orders
// ---------------------------------------------------------------------------
var storeIds = stores.Select(s => s.Id).ToArray();
var storeFeeMap = stores.ToDictionary(s => s.Id, s => s.DeliveryFee);
var driverIds = drivers.Select(d => d.Id).ToArray();
var userIds = users.Select(u => u.Id).ToArray();
var userAddressLookup = addresses
    .GroupBy(a => a.UserID)
    .ToDictionary(g => g.Key, g => g.Select(a => a.Id).ToArray());

var storeProductsLookup = productsByStore.ToDictionary(
    kv => kv.Key,
    kv => kv.Value.Select(p => (p.Id, p.Name, p.Price)).ToArray());

// ~5% weekly power customers (~1,000) get ~25% of orders; ~95% rare customers get ~75%
int powerUserCount = 1000;
int[] powerUserIds = userIds.Take(powerUserCount).ToArray();
int[] regularUserIds = userIds.Skip(powerUserCount).ToArray();

var paymentMethods = new[] { enPaymentMethod.Cash, enPaymentMethod.Card };
string[] declineReasons = ["Store too busy", "Items out of stock", "Kitchen closed early", "Store unable to prepare order"];
string[] cancelReasons = ["Driver could not reach customer", "Customer requested cancellation", "Wrong delivery address", "Customer not at location"];
int[] lineCountChoices = [1, 1, 1, 2, 2, 2, 2, 2, 3, 3, 3, 3, 3, 4, 4, 4, 5, 5, 6, 7, 8]; // avg ~3.05

var nowUtc = DateTime.UtcNow;
var todayStartUtc = nowUtc.Date;
var monthCounter = new Dictionary<string, int>();
var usedOrderCodes = new HashSet<string>();

long orderElapsedMs = 0, lineElapsedMs = 0, optElapsedMs = 0, histElapsedMs = 0;
int totalOrdersCount = 0, totalLinesCount = 0, totalOptionsCount = 0, totalHistoryCount = 0;

int nextOrderId = 1;
int nextLineId = 1;
int nextOptionId = 1;
int nextHistoryId = 1;

const int totalOrdersTarget = 300_000;
const int todayOrdersCount = 1_500;
const int batchSize = 50_000;

for (int batchStart = 0; batchStart < totalOrdersTarget; batchStart += batchSize)
{
    int currentBatchCount = Math.Min(batchSize, totalOrdersTarget - batchStart);

    using var orderTable = CreateOrderTable(currentBatchCount);
    using var lineTable = CreateOrderLineTable(currentBatchCount * 3);
    using var optTable = CreateOrderProductOptionTable(currentBatchCount);
    using var histTable = CreateOrderStatusHistoryTable(currentBatchCount * 4);

    for (int b = 0; b < currentBatchCount; b++)
    {
        int globalOrderIdx = batchStart + b;
        bool isTodayOrder = globalOrderIdx >= (totalOrdersTarget - todayOrdersCount);

        int storeId = storeIds[rand.Next(storeIds.Length)];
        decimal deliveryFee = storeFeeMap[storeId];
        int userId = rand.NextDouble() < 0.25
            ? powerUserIds[rand.Next(powerUserIds.Length)]
            : regularUserIds[rand.Next(regularUserIds.Length)];
        var addrs = userAddressLookup[userId];
        int addressId = addrs[rand.Next(addrs.Length)];

        DateTime placedAtUtc;
        enOrderStatus status;
        if (isTodayOrder)
        {
            double maxMinutesToday = Math.Max(60.0, (nowUtc - todayStartUtc).TotalMinutes - 50);
            placedAtUtc = todayStartUtc.AddMinutes(rand.NextDouble() * maxMinutesToday);

            double r = rand.NextDouble();
            status = r < 0.30 ? enOrderStatus.Pending
                : r < 0.45 ? enOrderStatus.Accepted
                : r < 0.60 ? enOrderStatus.Preparing
                : r < 0.75 ? enOrderStatus.OutForDelivery
                : r < 0.90 ? enOrderStatus.Delivered
                : r < 0.95 ? enOrderStatus.Declined
                : enOrderStatus.Cancelled;
        }
        else
        {
            int daysAgo = rand.Next(1, 366);
            placedAtUtc = todayStartUtc.AddDays(-daysAgo)
                .AddHours(rand.Next(8, 23))
                .AddMinutes(rand.Next(0, 60));

            double r = rand.NextDouble();
            status = r < 0.75 ? enOrderStatus.Delivered
                : r < 0.89 ? enOrderStatus.Declined
                : enOrderStatus.Cancelled;
        }

        string yearMonth = placedAtUtc.ToString("yyMM");
        monthCounter.TryGetValue(yearMonth, out int mCount);
        string orderCode;
        do
        {
            int counterPart = mCount % 1000;
            mCount++;
            int randomMiddle = rand.Next(10000, 100000);
            orderCode = $"{yearMonth}{randomMiddle:D5}{counterPart:D3}";
        } while (!usedOrderCodes.Add(orderCode));
        monthCounter[yearMonth] = mCount;

        int? driverId = status is enOrderStatus.OutForDelivery or enOrderStatus.Delivered or enOrderStatus.Cancelled
            ? driverIds[rand.Next(driverIds.Length)]
            : null;

        int orderId = nextOrderId++;

        // Build lines and options first so ItemsTotal & Total are exact
        var storeProducts = storeProductsLookup[storeId];
        int lineCount = lineCountChoices[rand.Next(lineCountChoices.Length)];
        var pickedIndices = new HashSet<int>();
        decimal itemsTotal = 0m;

        for (int l = 0; l < lineCount; l++)
        {
            int pIdx;
            do
            {
                pIdx = rand.Next(storeProducts.Length);
            } while (!pickedIndices.Add(pIdx));

            var prod = storeProducts[pIdx];
            int qty = rand.Next(1, 4);
            decimal optionsSum = 0m;
            int lineId = nextLineId++;

            if (productOptionGroupsLookup.TryGetValue(prod.Id, out var groups))
            {
                foreach (var (_, minQty, maxQty, groupOpts) in groups)
                {
                    int chooseCount = minQty == maxQty
                        ? Math.Min(minQty, groupOpts.Count)
                        : rand.Next(minQty, Math.Min(maxQty, groupOpts.Count) + 1);

                    if (chooseCount == 0) continue;

                    var chosenOptIndices = new HashSet<int>();
                    for (int c = 0; c < chooseCount; c++)
                    {
                        int optIdx;
                        do
                        {
                            optIdx = rand.Next(groupOpts.Count);
                        } while (!chosenOptIndices.Add(optIdx));

                        var chosenOpt = groupOpts[optIdx];
                        optionsSum += chosenOpt.Price;

                        optTable.Rows.Add(
                            nextOptionId++,
                            lineId,
                            chosenOpt.OptionId,
                            chosenOpt.OptionName,
                            chosenOpt.Price,
                            false,
                            nowUtc,
                            DBNull.Value,
                            DBNull.Value
                        );
                    }
                }
            }

            itemsTotal += (prod.Price + optionsSum) * qty;

            lineTable.Rows.Add(
                lineId,
                prod.Id,
                prod.Price,
                orderId,
                qty,
                prod.Name,
                DBNull.Value,
                false,
                nowUtc,
                DBNull.Value,
                DBNull.Value
            );
        }

        decimal total = itemsTotal + deliveryFee;
        string? orderNote = globalOrderIdx % 10 == 0 ? "Please ring the bell." : null;

        orderTable.Rows.Add(
            orderId,
            (byte)paymentMethods[globalOrderIdx % 2],
            storeId,
            userId,
            DbVal(driverId),
            addressId,
            placedAtUtc,
            (byte)status,
            orderCode,
            itemsTotal,
            deliveryFee,
            total,
            DbStr(orderNote),
            false,
            nowUtc,
            DBNull.Value,
            DBNull.Value
        );

        // Status history: Pending has 0 rows; every step follows OrderStatusRules
        var t = placedAtUtc;
        if (status == enOrderStatus.Declined)
        {
            if (rand.NextDouble() < 0.70)
            {
                t = t.AddMinutes(3);
                AddHistoryRow(histTable, ref nextHistoryId, orderId, enOrderStatus.Pending, enOrderStatus.Declined, t, declineReasons[rand.Next(declineReasons.Length)], nowUtc);
            }
            else
            {
                t = t.AddMinutes(3);
                AddHistoryRow(histTable, ref nextHistoryId, orderId, enOrderStatus.Pending, enOrderStatus.Accepted, t, null, nowUtc);
                t = t.AddMinutes(6);
                AddHistoryRow(histTable, ref nextHistoryId, orderId, enOrderStatus.Accepted, enOrderStatus.Declined, t, declineReasons[rand.Next(declineReasons.Length)], nowUtc);
            }
        }
        else if (status != enOrderStatus.Pending)
        {
            t = t.AddMinutes(3);
            AddHistoryRow(histTable, ref nextHistoryId, orderId, enOrderStatus.Pending, enOrderStatus.Accepted, t, null, nowUtc);

            if (status is enOrderStatus.Preparing or enOrderStatus.OutForDelivery or enOrderStatus.Delivered or enOrderStatus.Cancelled)
            {
                t = t.AddMinutes(8);
                AddHistoryRow(histTable, ref nextHistoryId, orderId, enOrderStatus.Accepted, enOrderStatus.Preparing, t, null, nowUtc);
            }
            if (status is enOrderStatus.OutForDelivery or enOrderStatus.Delivered or enOrderStatus.Cancelled)
            {
                t = t.AddMinutes(14);
                AddHistoryRow(histTable, ref nextHistoryId, orderId, enOrderStatus.Preparing, enOrderStatus.OutForDelivery, t, null, nowUtc);
            }
            if (status == enOrderStatus.Delivered)
            {
                t = t.AddMinutes(20);
                AddHistoryRow(histTable, ref nextHistoryId, orderId, enOrderStatus.OutForDelivery, enOrderStatus.Delivered, t, null, nowUtc);
            }
            else if (status == enOrderStatus.Cancelled)
            {
                t = t.AddMinutes(18);
                AddHistoryRow(histTable, ref nextHistoryId, orderId, enOrderStatus.OutForDelivery, enOrderStatus.Cancelled, t, cancelReasons[rand.Next(cancelReasons.Length)], nowUtc);
            }
        }
    }

    orderElapsedMs += await BulkInsertAsync(conn, "[Order]", orderTable);
    lineElapsedMs += await BulkInsertAsync(conn, "[OrderLine]", lineTable);
    optElapsedMs += await BulkInsertAsync(conn, "[OrderProductOption]", optTable);
    histElapsedMs += await BulkInsertAsync(conn, "[OrderStatusHistory]", histTable);

    totalOrdersCount += orderTable.Rows.Count;
    totalLinesCount += lineTable.Rows.Count;
    totalOptionsCount += optTable.Rows.Count;
    totalHistoryCount += histTable.Rows.Count;
}

ReportTable("Order", totalOrdersCount, orderElapsedMs / 1000.0);
ReportTable("OrderLine", totalLinesCount, lineElapsedMs / 1000.0);
ReportTable("OrderProductOption", totalOptionsCount, optElapsedMs / 1000.0);
ReportTable("OrderStatusHistory", totalHistoryCount, histElapsedMs / 1000.0);

totalStopwatch.Stop();
Console.WriteLine("---------------------------------------------------");
Console.WriteLine($"Total rows written: {totalWritten:N0}");
Console.WriteLine($"Total time:         {totalStopwatch.ElapsedMilliseconds / 1000.0:F2}s");

static void AddHistoryRow(DataTable table, ref int nextId, int orderId, enOrderStatus oldStatus, enOrderStatus newStatus, DateTime changedAtUtc, string? reason, DateTime createdAtUtc)
{
    table.Rows.Add(
        nextId++,
        changedAtUtc,
        reason is null ? DBNull.Value : reason,
        orderId,
        (byte)oldStatus,
        (byte)newStatus,
        false,
        createdAtUtc,
        DBNull.Value,
        DBNull.Value
    );
}

static async Task<long> BulkInsertAsync(SqlConnection conn, string destinationTable, DataTable table)
{
    if (table.Rows.Count == 0) return 0;

    var sw = Stopwatch.StartNew();
    using var bulk = new SqlBulkCopy(conn, SqlBulkCopyOptions.KeepIdentity | SqlBulkCopyOptions.CheckConstraints, null)
    {
        DestinationTableName = destinationTable,
        BatchSize = 50000,
        BulkCopyTimeout = 300
    };
    foreach (DataColumn col in table.Columns)
        bulk.ColumnMappings.Add(col.ColumnName, col.ColumnName);

    await bulk.WriteToServerAsync(table);
    sw.Stop();
    return sw.ElapsedMilliseconds;
}

static DataTable CreateOrderTable(int capacity)
{
    var t = new DataTable { MinimumCapacity = capacity };
    t.Columns.Add("Id", typeof(int));
    t.Columns.Add("PaymentMethod", typeof(byte));
    t.Columns.Add("StoreID", typeof(int));
    t.Columns.Add("UserID", typeof(int));
    t.Columns.Add("DriverID", typeof(int));
    t.Columns.Add("LocationID", typeof(int));
    t.Columns.Add("OrderPlacedAtUtc", typeof(DateTime));
    t.Columns.Add("OrderStatus", typeof(byte));
    t.Columns.Add("OrderCode", typeof(string));
    t.Columns.Add("ItemsTotal", typeof(decimal));
    t.Columns.Add("DeliveryFee", typeof(decimal));
    t.Columns.Add("Total", typeof(decimal));
    t.Columns.Add("Note", typeof(string));
    t.Columns.Add("IsDeleted", typeof(bool));
    t.Columns.Add("CreatedAtUtc", typeof(DateTime));
    t.Columns.Add("UpdatedAtUtc", typeof(DateTime));
    t.Columns.Add("DeletedAtUtc", typeof(DateTime));
    return t;
}

static DataTable CreateOrderLineTable(int capacity)
{
    var t = new DataTable { MinimumCapacity = capacity };
    t.Columns.Add("Id", typeof(int));
    t.Columns.Add("ProductID", typeof(int));
    t.Columns.Add("PriceSnapshot", typeof(decimal));
    t.Columns.Add("OrderID", typeof(int));
    t.Columns.Add("Quantity", typeof(int));
    t.Columns.Add("ProductName", typeof(string));
    t.Columns.Add("Notes", typeof(string));
    t.Columns.Add("IsDeleted", typeof(bool));
    t.Columns.Add("CreatedAtUtc", typeof(DateTime));
    t.Columns.Add("UpdatedAtUtc", typeof(DateTime));
    t.Columns.Add("DeletedAtUtc", typeof(DateTime));
    return t;
}

static DataTable CreateOrderProductOptionTable(int capacity)
{
    var t = new DataTable { MinimumCapacity = capacity };
    t.Columns.Add("Id", typeof(int));
    t.Columns.Add("OrderLineID", typeof(int));
    t.Columns.Add("ProductOptionID", typeof(int));
    t.Columns.Add("OptionName", typeof(string));
    t.Columns.Add("PriceSnapshot", typeof(decimal));
    t.Columns.Add("IsDeleted", typeof(bool));
    t.Columns.Add("CreatedAtUtc", typeof(DateTime));
    t.Columns.Add("UpdatedAtUtc", typeof(DateTime));
    t.Columns.Add("DeletedAtUtc", typeof(DateTime));
    return t;
}

static DataTable CreateOrderStatusHistoryTable(int capacity)
{
    var t = new DataTable { MinimumCapacity = capacity };
    t.Columns.Add("Id", typeof(int));
    t.Columns.Add("ChangedAtUtc", typeof(DateTime));
    t.Columns.Add("Reason", typeof(string));
    t.Columns.Add("CustomerOrderId", typeof(int));
    t.Columns.Add("OldStatus", typeof(byte));
    t.Columns.Add("NewStatus", typeof(byte));
    t.Columns.Add("IsDeleted", typeof(bool));
    t.Columns.Add("CreatedAtUtc", typeof(DateTime));
    t.Columns.Add("UpdatedAtUtc", typeof(DateTime));
    t.Columns.Add("DeletedAtUtc", typeof(DateTime));
    return t;
}
