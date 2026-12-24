using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnMyWay.Data.Entities;

namespace OnMyWay.Data.Configurations;

public class OrderProductOptionConfiguration : IEntityTypeConfiguration<OrderProductOption>
{
    public void Configure(EntityTypeBuilder<OrderProductOption> builder)
    {
        builder.ToTable("OrderProductOption");

        builder.Property(orderProductOption => orderProductOption.CreatedAtUtc)
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .HasPrecision(0);
        builder.Property(orderProductOption => orderProductOption.UpdatedAtUtc).HasPrecision(0);
        builder.Property(orderProductOption => orderProductOption.DeletedAtUtc).HasPrecision(0);
        builder.HasQueryFilter(orderProductOption => !orderProductOption.IsDeleted);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.OrderLineID)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(x => x.ProductOptionID)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(x => x.OptionName)
            .HasColumnType("nvarchar(50)")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.PriceSnapshot)
            .HasColumnType("decimal(18, 3)")
            .IsRequired();

        builder.HasOne(x => x.OrderLine)
            .WithMany(x => x.OrderProductOptions)
            .HasForeignKey(x => x.OrderLineID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ProductOption)
            .WithMany(x => x.OrderProductOptions)
            .HasForeignKey(x => x.ProductOptionID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}