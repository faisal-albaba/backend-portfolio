using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnMyWay.Data.Entities;

namespace OnMyWay.Data.Configurations;

public class ProductAndProductOptionConfiguration : IEntityTypeConfiguration<ProductAndProductOption>
{
    public void Configure(EntityTypeBuilder<ProductAndProductOption> builder)
    {
        builder.ToTable("ProductAndProductOption");

        builder.Property(productAndProductOption => productAndProductOption.CreatedAtUtc)
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .HasPrecision(0);
        builder.Property(productAndProductOption => productAndProductOption.UpdatedAtUtc).HasPrecision(0);
        builder.Property(productAndProductOption => productAndProductOption.DeletedAtUtc).HasPrecision(0);
        builder.HasQueryFilter(productAndProductOption => !productAndProductOption.IsDeleted);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ProductOptionID)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(x => x.ProductID)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(x => x.OptionGroupID)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(x => x.Price)
            .HasColumnType("decimal(18, 3)")
            .IsRequired();

        builder.HasOne(x => x.ProductOption)
            .WithMany(x => x.ProductOptions)
            .HasForeignKey(x => x.ProductOptionID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Product)
            .WithMany(x => x.ProductOptions)
            .HasForeignKey(x => x.ProductID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.OptionGroup)
            .WithMany(x => x.ProductAndProductOptions)
            .HasForeignKey(x => x.OptionGroupID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
