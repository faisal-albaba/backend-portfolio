using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnMyWay.Data.Entities;

namespace OnMyWay.Data.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Order");

        builder.Property(order => order.CreatedAtUtc)
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .HasPrecision(0);
        builder.Property(order => order.UpdatedAtUtc).HasPrecision(0);
        builder.Property(order => order.DeletedAtUtc).HasPrecision(0);
        builder.HasQueryFilter(order => !order.IsDeleted);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.PaymentMethod)
            .HasColumnType("tinyint")
            .IsRequired();

        builder.Property(x => x.StoreID)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(x => x.UserID)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(x => x.DriverID)
            .HasColumnType("int");

        builder.Property(x => x.LocationID)
            .HasColumnType("int");

        builder.Property(x => x.OrderPlacedAt)
            .HasColumnType("datetime2");

        builder.Property(x => x.OrderStatus)
            .HasColumnType("tinyint")
            .IsRequired();

        builder.Property(x => x.IsCart)
            .HasColumnType("bit")
            .IsRequired();

        builder.HasOne(x => x.Store)
            .WithMany(x => x.Orders)
            .HasForeignKey(x => x.StoreID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.User)
            .WithMany(x => x.Orders)
            .HasForeignKey(x => x.UserID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Driver)
            .WithMany(x => x.Orders)
            .HasForeignKey(x => x.DriverID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Location)
            .WithMany(x => x.Orders)
            .HasForeignKey(x => x.LocationID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}