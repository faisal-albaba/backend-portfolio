using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnMyWay.Data.Entities;

namespace OnMyWay.Data.Configurations;

public class StoreConfiguration : IEntityTypeConfiguration<Store>
{
    public void Configure(EntityTypeBuilder<Store> builder)
    {
        builder.ToTable("Store");

        builder.Property(store => store.CreatedAtUtc)
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .HasPrecision(0);
        builder.Property(store => store.UpdatedAtUtc).HasPrecision(0);
        builder.Property(store => store.DeletedAtUtc).HasPrecision(0);
        builder.HasQueryFilter(store => !store.IsDeleted);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .HasColumnType("nvarchar(50)")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.IsWorking)
            .HasColumnType("bit")
            .IsRequired();

        builder.Property(x => x.DeliveryFee)
            .HasColumnType("decimal(18, 3)")
            .IsRequired();

        builder.Property(x => x.CoordinatesID)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(x => x.StoreTypeID)
            .HasColumnType("int")
            .IsRequired();

        builder.HasOne(x => x.Coordinates)
            .WithMany(x => x.Stores)
            .HasForeignKey(x => x.CoordinatesID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.StoreType)
            .WithMany(x => x.Stores)
            .HasForeignKey(x => x.StoreTypeID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}