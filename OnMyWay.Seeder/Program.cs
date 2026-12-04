using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OnMyWay.Data;
using OnMyWay.Data.Entities;
using OnMyWay.Data.Enums;

var builder = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false);
var configuration = builder.Build();

var connectionString = configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("The connection string DefaultConnection is missing from appsettings.json.");
}

var options = new DbContextOptionsBuilder<AppDbContext>()
    .UseSqlServer(connectionString)
    .LogTo(Console.WriteLine, new[] { DbLoggerCategory.Database.Command.Name }, LogLevel.Information)
    .Options;

using var context = new AppDbContext(options);

if (context.Stores.Any() || context.Users.Any())
{
    Console.WriteLine("The database is not empty, so the Seeder writes nothing.");
    return;
}

// ---------------------------------------------------------------------------
// Coordinates (Longitude, Latitude) — one per address and per store
// ---------------------------------------------------------------------------
var sarahHomeCoords = new Coordinates { Longitude = 35.836104m, Latitude = 31.995012m, IsDeleted = false };
var sarahWorkCoords = new Coordinates { Longitude = 35.898971m, Latitude = 31.972055m, IsDeleted = false };
var omarHomeCoords = new Coordinates { Longitude = 35.861530m, Latitude = 31.956090m, IsDeleted = false };
var grillHouseCoords = new Coordinates { Longitude = 35.841006m, Latitude = 31.993120m, IsDeleted = false };
var freshMarketCoords = new Coordinates { Longitude = 35.870200m, Latitude = 31.990500m, IsDeleted = false };

// ---------------------------------------------------------------------------
// Store types
// ---------------------------------------------------------------------------
var restaurant = new StoreType { TypeName = "Restaurant" };
var grocery = new StoreType { TypeName = "Grocery" };

// ---------------------------------------------------------------------------
// Menu sections
// ---------------------------------------------------------------------------
var burgers = new Section { Name = "Burgers" };
var sandwiches = new Section { Name = "Sandwiches" };
var sides = new Section { Name = "Sides" };
var drinks = new Section { Name = "Drinks" };
var dairy = new Section { Name = "Dairy" };

// ---------------------------------------------------------------------------
// Customers (users)
// ---------------------------------------------------------------------------
var sarah = new User
{
    PhoneNumber = "0795551234",
    FirstName = "Sarah",
    LastName = "Haddad",
    Gender = enGender.Female,
    Email = "sarah.haddad@example.com"
};
var omar = new User
{
    PhoneNumber = "0795551235",
    FirstName = "Omar",
    LastName = "Haddad",
    Gender = enGender.Male,
    Email = "omar.haddad@example.com"
};

// ---------------------------------------------------------------------------
// Addresses (user locations)
// ---------------------------------------------------------------------------
var sarahHome = new UserLocation
{
    LocationName = "Home",
    City = "Amman",
    Area = "Khalda",
    Street = "Wasfi Al-Tal Street",
    BuildingNO = 14,
    Floor = 3,
    Notes = "The blue door, next to the pharmacy.",
    Coordinates = sarahHomeCoords,
    User = sarah
};
var sarahWork = new UserLocation
{
    LocationName = "Work",
    City = "Amman",
    Area = "Shmeisani",
    Street = "Al-Shareef Naser Street",
    BuildingNO = 18,
    Floor = 5,
    Notes = null,
    Coordinates = sarahWorkCoords,
    User = sarah
};
var omarHome = new UserLocation
{
    LocationName = "Home",
    City = "Amman",
    Area = "Sweifieh",
    Street = "Wakalat Street",
    BuildingNO = 7,
    Floor = 2,
    Notes = null,
    Coordinates = omarHomeCoords,
    User = omar
};

// ---------------------------------------------------------------------------
// Stores
// ---------------------------------------------------------------------------
var grillHouse = new Store
{
    Name = "Grill House",
    IsWorking = true,
    Coordinates = grillHouseCoords,
    StoreType = restaurant
};
var freshMarket = new Store
{
    Name = "Fresh Market",
    IsWorking = true,
    Coordinates = freshMarketCoords,
    StoreType = grocery
};

// ---------------------------------------------------------------------------
// Store sections (links stores to sections)
// ---------------------------------------------------------------------------
var grillBurgers = new StoreSection { Store = grillHouse, Section = burgers, IsDeleted = false };
var grillSandwiches = new StoreSection { Store = grillHouse, Section = sandwiches, IsDeleted = false };
var grillSides = new StoreSection { Store = grillHouse, Section = sides, IsDeleted = false };
var grillDrinks = new StoreSection { Store = grillHouse, Section = drinks, IsDeleted = false };
var freshDairy = new StoreSection { Store = freshMarket, Section = dairy, IsDeleted = false };

// ---------------------------------------------------------------------------
// Products
// ---------------------------------------------------------------------------
var classicBurger = new Product
{
    StoreSection = grillBurgers,
    Store = grillHouse,
    Name = "Classic Burger",
    Price = 4.500m,
    IsAvailable = true,
    IsDeleted = false,
    DeletedAt = null
};
var chickenSandwich = new Product
{
    StoreSection = grillSandwiches,
    Store = grillHouse,
    Name = "Chicken Sandwich",
    Price = 3.750m,
    IsAvailable = true,
    IsDeleted = false,
    DeletedAt = null
};
var fries = new Product
{
    StoreSection = grillSides,
    Store = grillHouse,
    Name = "Fries",
    Price = 1.250m,
    IsAvailable = true,
    IsDeleted = false,
    DeletedAt = null
};
var cola = new Product
{
    StoreSection = grillDrinks,
    Store = grillHouse,
    Name = "Cola",
    Price = 0.750m,
    IsAvailable = true,
    IsDeleted = false,
    DeletedAt = null
};
var milk = new Product
{
    StoreSection = freshDairy,
    Store = freshMarket,
    Name = "Milk",
    Price = 1.100m,
    IsAvailable = true,
    IsDeleted = false,
    DeletedAt = null
};
var eggs = new Product
{
    StoreSection = freshDairy,
    Store = freshMarket,
    Name = "Eggs",
    Price = 2.400m,
    IsAvailable = false, // sold out
    IsDeleted = false,
    DeletedAt = null
};

// ---------------------------------------------------------------------------
// Option groups (Grill House)
// ---------------------------------------------------------------------------
var sizeGroup = new OptionGroup { Name = "Size" };
var extrasGroup = new OptionGroup { Name = "Extras" };
var sauceGroup = new OptionGroup { Name = "Sauce" };

// ---------------------------------------------------------------------------
// Product options
// ---------------------------------------------------------------------------
var regular = new ProductOption { Name = "Regular" };
var large = new ProductOption { Name = "Large" };
var cheese = new ProductOption { Name = "Cheese" };
var pickles = new ProductOption { Name = "Pickles" };
var jalapenos = new ProductOption { Name = "Jalape\u00f1os" };
var garlic = new ProductOption { Name = "Garlic" };
var ketchup = new ProductOption { Name = "Ketchup" };
var spicyMayo = new ProductOption { Name = "Spicy mayo" };

// ---------------------------------------------------------------------------
// Product <-> OptionGroup links (with MinQty / MaxQty / IsRequired)
// ---------------------------------------------------------------------------
var classicBurgerSize = new ProductAndOptionGroup
{
    OptionGroup = sizeGroup,
    Product = classicBurger,
    MinQty = 1,
    MaxQty = 1,
    IsRequired = true,
    IsDeleted = false,
    DeletedAt = null
};
var classicBurgerExtras = new ProductAndOptionGroup
{
    OptionGroup = extrasGroup,
    Product = classicBurger,
    MinQty = 0,
    MaxQty = 3,
    IsRequired = false,
    IsDeleted = false,
    DeletedAt = null
};
var classicBurgerSauce = new ProductAndOptionGroup
{
    OptionGroup = sauceGroup,
    Product = classicBurger,
    MinQty = 0,
    MaxQty = 2,
    IsRequired = false,
    IsDeleted = false,
    DeletedAt = null
};
var chickenSandwichSauce = new ProductAndOptionGroup
{
    OptionGroup = sauceGroup,
    Product = chickenSandwich,
    MinQty = 0,
    MaxQty = 2,
    IsRequired = false,
    IsDeleted = false,
    DeletedAt = null
};

// ---------------------------------------------------------------------------
// Product <-> ProductOption links (with option prices)
// ---------------------------------------------------------------------------
var classicBurgerRegular = new ProductAndProductOption
{
    ProductOption = regular,
    Product = classicBurger,
    Price = 0.000m,
    IsDeleted = false,
    DeletedAt = null
};
var classicBurgerLarge = new ProductAndProductOption
{
    ProductOption = large,
    Product = classicBurger,
    Price = 1.500m,
    IsDeleted = false,
    DeletedAt = null
};
var classicBurgerCheese = new ProductAndProductOption
{
    ProductOption = cheese,
    Product = classicBurger,
    Price = 0.500m,
    IsDeleted = false,
    DeletedAt = null
};
var classicBurgerPickles = new ProductAndProductOption
{
    ProductOption = pickles,
    Product = classicBurger,
    Price = 0.000m,
    IsDeleted = false,
    DeletedAt = null
};
var classicBurgerJalapenos = new ProductAndProductOption
{
    ProductOption = jalapenos,
    Product = classicBurger,
    Price = 0.350m,
    IsDeleted = false,
    DeletedAt = null
};
var classicBurgerGarlic = new ProductAndProductOption
{
    ProductOption = garlic,
    Product = classicBurger,
    Price = 0.000m,
    IsDeleted = false,
    DeletedAt = null
};
var classicBurgerKetchup = new ProductAndProductOption
{
    ProductOption = ketchup,
    Product = classicBurger,
    Price = 0.000m,
    IsDeleted = false,
    DeletedAt = null
};
var classicBurgerSpicyMayo = new ProductAndProductOption
{
    ProductOption = spicyMayo,
    Product = classicBurger,
    Price = 0.000m,
    IsDeleted = false,
    DeletedAt = null
};
var chickenSandwichGarlic = new ProductAndProductOption
{
    ProductOption = garlic,
    Product = chickenSandwich,
    Price = 0.000m,
    IsDeleted = false,
    DeletedAt = null
};
var chickenSandwichKetchup = new ProductAndProductOption
{
    ProductOption = ketchup,
    Product = chickenSandwich,
    Price = 0.000m,
    IsDeleted = false,
    DeletedAt = null
};
var chickenSandwichSpicyMayo = new ProductAndProductOption
{
    ProductOption = spicyMayo,
    Product = chickenSandwich,
    Price = 0.000m,
    IsDeleted = false,
    DeletedAt = null
};

// ---------------------------------------------------------------------------
// Add everything and save in one transaction
// ---------------------------------------------------------------------------
context.Coordinates.AddRange(
    sarahHomeCoords, sarahWorkCoords, omarHomeCoords, grillHouseCoords, freshMarketCoords);

context.StoreTypes.AddRange(restaurant, grocery);
context.Sections.AddRange(burgers, sandwiches, sides, drinks, dairy);
context.Users.AddRange(sarah, omar);
context.UserLocations.AddRange(sarahHome, sarahWork, omarHome);
context.Stores.AddRange(grillHouse, freshMarket);
context.StoreSections.AddRange(grillBurgers, grillSandwiches, grillSides, grillDrinks, freshDairy);
context.Products.AddRange(classicBurger, chickenSandwich, fries, cola, milk, eggs);
context.OptionGroups.AddRange(sizeGroup, extrasGroup, sauceGroup);
context.ProductOptions.AddRange(regular, large, cheese, pickles, jalapenos, garlic, ketchup, spicyMayo);
context.ProductAndOptionGroups.AddRange(
    classicBurgerSize, classicBurgerExtras, classicBurgerSauce, chickenSandwichSauce);
context.ProductAndProductOptions.AddRange(
    classicBurgerRegular, classicBurgerLarge, classicBurgerCheese, classicBurgerPickles, classicBurgerJalapenos,
    classicBurgerGarlic, classicBurgerKetchup, classicBurgerSpicyMayo,
    chickenSandwichGarlic, chickenSandwichKetchup, chickenSandwichSpicyMayo);

int written = await context.SaveChangesAsync();
Console.WriteLine($"The Seeder wrote {written} rows.");
