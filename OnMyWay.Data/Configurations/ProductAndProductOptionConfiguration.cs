using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnMyWay.Data.Entities;

namespace OnMyWay.Data.Configurations;

public class ProductAndProductOptionConfiguration : IEntityTypeConfiguration<ProductAndProductOption>
{
    public void Configure(EntityTypeBuilder<ProductAndProductOption> builder)
    {
        builder.ToTable("ProductAndProductOption");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ProductOptionID)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(x => x.ProductID)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(x => x.Price)
            .HasColumnType("decimal(18, 3)")
            .IsRequired();

        builder.Property(x => x.IsDeleted)
            .HasColumnType("bit")
            .IsRequired();

        builder.Property(x => x.DeletedAt)
            .HasColumnType("datetime2");

        builder.HasOne(x => x.ProductOption)
            .WithMany(x => x.ProductOptions)
            .HasForeignKey(x => x.ProductOptionID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Product)
            .WithMany(x => x.ProductOptions)
            .HasForeignKey(x => x.ProductID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
