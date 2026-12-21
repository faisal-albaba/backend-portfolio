using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnMyWay.Data.Entities;

namespace OnMyWay.Data.Configurations;

public class StoreDeliveryZoneConfiguration : IEntityTypeConfiguration<StoreDeliveryZone>
{
    public void Configure(EntityTypeBuilder<StoreDeliveryZone> builder)
    {
        builder.ToTable("StoreDeliveryZone");

        builder.Property(storeDeliveryZone => storeDeliveryZone.CreatedAtUtc)
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .HasPrecision(0);
        builder.Property(storeDeliveryZone => storeDeliveryZone.UpdatedAtUtc).HasPrecision(0);
        builder.Property(storeDeliveryZone => storeDeliveryZone.DeletedAtUtc).HasPrecision(0);
        builder.HasQueryFilter(storeDeliveryZone => !storeDeliveryZone.IsDeleted);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.StoreID)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(x => x.ZoneName)
            .HasColumnType("nvarchar(100)")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.DeliveryFees)
            .HasColumnType("decimal(18, 3)")
            .IsRequired();

        builder.HasOne(x => x.Store)
            .WithMany(x => x.DeliveryZones)
            .HasForeignKey(x => x.StoreID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
