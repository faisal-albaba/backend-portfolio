using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnMyWay.Data.Entities;

namespace OnMyWay.Data.Configurations;

public class CoordinatesConfiguration : IEntityTypeConfiguration<Coordinates>
{
    public void Configure(EntityTypeBuilder<Coordinates> builder)
    {
        builder.ToTable("Coordinates");

        builder.Property(coordinates => coordinates.CreatedAtUtc)
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .HasPrecision(0);
        builder.Property(coordinates => coordinates.UpdatedAtUtc).HasPrecision(0);
        builder.Property(coordinates => coordinates.DeletedAtUtc).HasPrecision(0);
        builder.HasQueryFilter(coordinates => !coordinates.IsDeleted);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Longitude)
            .HasColumnType("decimal(9, 6)")
            .IsRequired();

        builder.Property(x => x.Latitude)
            .HasColumnType("decimal(9, 6)")
            .IsRequired();

        builder.Property(x => x.IsDeleted)
            .HasColumnType("bit")
            .IsRequired();
    }
}