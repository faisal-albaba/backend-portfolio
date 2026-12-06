using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnMyWay.Data.Entities;

namespace OnMyWay.Data.Configurations;

public class DriverConfiguration : IEntityTypeConfiguration<Driver>
{
    public void Configure(EntityTypeBuilder<Driver> builder)
    {
        builder.ToTable("Driver");

        builder.Property(driver => driver.CreatedAtUtc)
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .HasPrecision(0);
        builder.Property(driver => driver.UpdatedAtUtc).HasPrecision(0);
        builder.Property(driver => driver.DeletedAtUtc).HasPrecision(0);
        builder.HasQueryFilter(driver => !driver.IsDeleted);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .HasColumnType("nvarchar(50)")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Phone)
            .HasColumnType("nvarchar(20)")
            .HasMaxLength(20)
            .IsRequired();
    }
}