using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnMyWay.Data.Entities;

namespace OnMyWay.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Product", table => table.HasCheckConstraint("CK_Product_StockQuantity", "[StockQuantity] >= 0"));

        builder.Property(product => product.CreatedAtUtc)
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .HasPrecision(0);
        builder.Property(product => product.UpdatedAtUtc).HasPrecision(0);
        builder.Property(product => product.DeletedAtUtc).HasPrecision(0);
        builder.HasQueryFilter(product => !product.IsDeleted);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.StoreSectionID)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(x => x.StoreID)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(x => x.Name)
            .HasColumnType("nvarchar(50)")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Price)
            .HasColumnType("decimal(18, 3)")
            .IsRequired();

        builder.Property(x => x.IsAvailable)
            .HasColumnType("bit")
            .IsRequired();

        builder.HasOne(x => x.StoreSection)
            .WithMany(x => x.Products)
            .HasForeignKey(x => x.StoreSectionID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Store)
            .WithMany(x => x.Products)
            .HasForeignKey(x => x.StoreID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}