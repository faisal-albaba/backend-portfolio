using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnMyWay.Data.Entities;

namespace OnMyWay.Data.Configurations;

public class OrderLineConfiguration : IEntityTypeConfiguration<OrderLine>
{
    public void Configure(EntityTypeBuilder<OrderLine> builder)
    {
        builder.ToTable("OrderLine");

        builder.Property(orderLine => orderLine.CreatedAtUtc)
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .HasPrecision(0);
        builder.Property(orderLine => orderLine.UpdatedAtUtc).HasPrecision(0);
        builder.Property(orderLine => orderLine.DeletedAtUtc).HasPrecision(0);
        builder.HasQueryFilter(orderLine => !orderLine.IsDeleted);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ProductID)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(x => x.PriceSnapshot)
            .HasColumnType("decimal(18, 3)")
            .IsRequired();

        builder.Property(x => x.OrderID)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(x => x.Quantity)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(x => x.ProductName)
            .HasColumnType("nvarchar(50)")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Notes)
            .HasColumnType("nvarchar(max)");

        builder.HasOne(x => x.Product)
            .WithMany(x => x.OrderLines)
            .HasForeignKey(x => x.ProductID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Order)
            .WithMany(x => x.OrderLines)
            .HasForeignKey(x => x.OrderID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}