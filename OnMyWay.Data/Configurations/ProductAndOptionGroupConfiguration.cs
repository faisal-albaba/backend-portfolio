using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnMyWay.Data.Entities;

namespace OnMyWay.Data.Configurations;

public class ProductAndOptionGroupConfiguration : IEntityTypeConfiguration<ProductAndOptionGroup>
{
    public void Configure(EntityTypeBuilder<ProductAndOptionGroup> builder)
    {
        builder.ToTable("ProductAndOptionGroup");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.OptionGroupID)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(x => x.ProductID)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(x => x.MinQty)
            .HasColumnType("tinyint")
            .IsRequired();

        builder.Property(x => x.MaxQty)
            .HasColumnType("tinyint")
            .IsRequired();

        builder.Property(x => x.IsRequired)
            .HasColumnType("bit")
            .IsRequired();

        builder.Property(x => x.IsDeleted)
            .HasColumnType("bit")
            .IsRequired();

        builder.Property(x => x.DeletedAt)
            .HasColumnType("datetime2");

        builder.HasOne(x => x.OptionGroup)
            .WithMany(x => x.ProductOptionGroups)
            .HasForeignKey(x => x.OptionGroupID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Product)
            .WithMany(x => x.ProductOptionGroups)
            .HasForeignKey(x => x.ProductID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}