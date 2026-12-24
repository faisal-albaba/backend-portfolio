using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnMyWay.Data.Entities;

namespace OnMyWay.Data.Configurations;

public class CartConfiguration : IEntityTypeConfiguration<Cart>
{
    public void Configure(EntityTypeBuilder<Cart> builder)
    {
        builder.ToTable("Cart");

        builder.Property(cart => cart.CreatedAtUtc)
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .HasPrecision(0);
        builder.Property(cart => cart.UpdatedAtUtc).HasPrecision(0);
        builder.Property(cart => cart.DeletedAtUtc).HasPrecision(0);
        builder.HasQueryFilter(cart => !cart.IsDeleted);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CustomerId)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(x => x.StoreId)
            .HasColumnType("int");

        builder.HasIndex(x => x.CustomerId).IsUnique();

        builder.HasOne(x => x.Customer)
            .WithOne(u => u.Cart)
            .HasForeignKey<Cart>(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Store)
            .WithMany()
            .HasForeignKey(x => x.StoreId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
