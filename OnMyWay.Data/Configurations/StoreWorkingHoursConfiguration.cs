using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnMyWay.Data.Entities;

namespace OnMyWay.Data.Configurations;

public class StoreWorkingHoursConfiguration : IEntityTypeConfiguration<StoreWorkingHours>
{
    public void Configure(EntityTypeBuilder<StoreWorkingHours> builder)
    {
        builder.ToTable("StoreWorkingHours");

        builder.Property(storeWorkingHours => storeWorkingHours.CreatedAtUtc)
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .HasPrecision(0);
        builder.Property(storeWorkingHours => storeWorkingHours.UpdatedAtUtc).HasPrecision(0);
        builder.Property(storeWorkingHours => storeWorkingHours.DeletedAtUtc).HasPrecision(0);
        builder.HasQueryFilter(storeWorkingHours => !storeWorkingHours.IsDeleted);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.StoreID)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(x => x.DayOfWeek)
            .HasColumnType("tinyint")
            .IsRequired();

        builder.Property(x => x.OpensAt)
            .HasColumnType("time(0)")
            .IsRequired();

        builder.Property(x => x.ClosesAt)
            .HasColumnType("time(0)")
            .IsRequired();

        builder.HasOne(x => x.Store)
            .WithMany(x => x.WorkingHours)
            .HasForeignKey(x => x.StoreID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}