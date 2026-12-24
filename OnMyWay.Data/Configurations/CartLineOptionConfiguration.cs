using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnMyWay.Data.Entities;

namespace OnMyWay.Data.Configurations;

public class CartLineOptionConfiguration : IEntityTypeConfiguration<CartLineOption>
{
    public void Configure(EntityTypeBuilder<CartLineOption> builder)
    {
        builder.ToTable("CartLineOption");

        builder.Property(cartLineOption => cartLineOption.CreatedAtUtc)
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .HasPrecision(0);
        builder.Property(cartLineOption => cartLineOption.UpdatedAtUtc).HasPrecision(0);
        builder.Property(cartLineOption => cartLineOption.DeletedAtUtc).HasPrecision(0);
        builder.HasQueryFilter(cartLineOption => !cartLineOption.IsDeleted);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CartLineId)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(x => x.ProductOptionId)
            .HasColumnType("int")
            .IsRequired();

        builder.HasOne(x => x.CartLine)
            .WithMany(cl => cl.Options)
            .HasForeignKey(x => x.CartLineId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ProductOption)
            .WithMany()
            .HasForeignKey(x => x.ProductOptionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
