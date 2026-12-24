using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnMyWay.Data.Entities;

namespace OnMyWay.Data.Configurations;

public class UserLocationConfiguration : IEntityTypeConfiguration<UserLocation>
{
    public void Configure(EntityTypeBuilder<UserLocation> builder)
    {
        builder.ToTable("UserLocation");

        builder.Property(userLocation => userLocation.CreatedAtUtc)
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .HasPrecision(0);
        builder.Property(userLocation => userLocation.UpdatedAtUtc).HasPrecision(0);
        builder.Property(userLocation => userLocation.DeletedAtUtc).HasPrecision(0);
        builder.HasQueryFilter(userLocation => !userLocation.IsDeleted);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.LocationName)
            .HasColumnType("nvarchar(50)")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.City)
            .HasColumnType("nvarchar(255)")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(x => x.Area)
            .HasColumnType("nvarchar(50)")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Street)
            .HasColumnType("nvarchar(100)")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.BuildingNO)
            .HasColumnType("nvarchar(10)")
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(x => x.Floor)
            .HasColumnType("nvarchar(10)")
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(x => x.CoordinatesID)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(x => x.UserID)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(x => x.Notes)
            .HasColumnType("nvarchar(max)");

        builder.HasOne(x => x.Coordinates)
            .WithMany(x => x.UserLocations)
            .HasForeignKey(x => x.CoordinatesID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.User)
            .WithMany(x => x.UserLocations)
            .HasForeignKey(x => x.UserID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}