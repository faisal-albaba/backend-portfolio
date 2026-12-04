using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnMyWay.Data.Entities;

namespace OnMyWay.Data.Configurations;

public class StoreScheduleOverrideConfiguration : IEntityTypeConfiguration<StoreScheduleOverride>
{
    public void Configure(EntityTypeBuilder<StoreScheduleOverride> builder)
    {
        builder.ToTable("StoreScheduleOverride");

        builder.Property(storeScheduleOverride => storeScheduleOverride.CreatedAtUtc)
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .HasPrecision(0);
        builder.Property(storeScheduleOverride => storeScheduleOverride.UpdatedAtUtc).HasPrecision(0);
        builder.Property(storeScheduleOverride => storeScheduleOverride.DeletedAtUtc).HasPrecision(0);
        builder.HasQueryFilter(storeScheduleOverride => !storeScheduleOverride.IsDeleted);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.StoreID)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(x => x.Date)
            .HasColumnType("datetime2")
            .IsRequired();

        builder.Property(x => x.IsClosed)
            .HasColumnType("bit")
            .IsRequired();

        builder.Property(x => x.OpensAt)
            .HasColumnType("time")
            .IsRequired();

        builder.Property(x => x.ClosesAt)
            .HasColumnType("time")
            .IsRequired();

        builder.Property(x => x.Name)
            .HasColumnType("nvarchar(max)")
            .IsRequired();

        builder.Property(x => x.StartRange)
            .HasColumnType("datetime2")
            .IsRequired();

        builder.Property(x => x.EndRange)
            .HasColumnType("datetime2")
            .IsRequired();

        builder.HasOne(x => x.Store)
            .WithMany(x => x.ScheduleOverrides)
            .HasForeignKey(x => x.StoreID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}