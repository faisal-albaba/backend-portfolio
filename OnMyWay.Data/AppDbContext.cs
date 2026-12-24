using Microsoft.EntityFrameworkCore;
using OnMyWay.Data.Entities;

namespace OnMyWay.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Coordinates> Coordinates => Set<Coordinates>();
    public DbSet<UserLocation> UserLocations => Set<UserLocation>();
    public DbSet<User> Users => Set<User>();
    public DbSet<StoreType> StoreTypes => Set<StoreType>();
    public DbSet<Store> Stores => Set<Store>();
    public DbSet<StoreWorkingHours> StoreWorkingHours => Set<StoreWorkingHours>();
    public DbSet<StoreScheduleOverride> StoreScheduleOverrides => Set<StoreScheduleOverride>();
    public DbSet<Section> Sections => Set<Section>();
    public DbSet<StoreSection> StoreSections => Set<StoreSection>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<OptionGroup> OptionGroups => Set<OptionGroup>();
    public DbSet<ProductOption> ProductOptions => Set<ProductOption>();
    public DbSet<ProductAndOptionGroup> ProductAndOptionGroups => Set<ProductAndOptionGroup>();
    public DbSet<ProductAndProductOption> ProductAndProductOptions => Set<ProductAndProductOption>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderLine> OrderLines => Set<OrderLine>();
    public DbSet<OrderProductOption> OrderProductOptions => Set<OrderProductOption>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartLine> CartLines => Set<CartLine>();
    public DbSet<CartLineOption> CartLineOptions => Set<CartLineOption>();
    public DbSet<OrderStatusHistory> OrderStatusHistories => Set<OrderStatusHistory>();
    public DbSet<Driver> Drivers => Set<Driver>();
    public DbSet<OrderCodeCounter> OrderCodeCounters => Set<OrderCodeCounter>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}