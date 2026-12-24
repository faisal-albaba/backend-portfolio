using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnMyWay.Data.Entities;

namespace OnMyWay.Data.Configurations;

public class CartLineConfiguration : IEntityTypeConfiguration<CartLine>
{
    public void Configure(EntityTypeBuilder<CartLine> builder)
    {
        builder.ToTable("CartLine");

        builder.Property(cartLine => cartLine.CreatedAtUtc)
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .HasPrecision(0);
        builder.Property(cartLine => cartLine.UpdatedAtUtc).HasPrecision(0);
        builder.Property(cartLine => cartLine.DeletedAtUtc).HasPrecision(0);
        builder.HasQueryFilter(cartLine => !cartLine.IsDeleted);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CartId)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(x => x.ProductId)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(x => x.Quantity)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(x => x.Note)
            .HasColumnType("nvarchar(200)")
            .HasMaxLength(200);

        builder.HasOne(x => x.Cart)
            .WithMany(c => c.Lines)
            .HasForeignKey(x => x.CartId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Product)
            .WithMany()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
