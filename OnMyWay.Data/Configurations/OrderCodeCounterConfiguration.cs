using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnMyWay.Data.Entities;

namespace OnMyWay.Data.Configurations;

public class OrderCodeCounterConfiguration : IEntityTypeConfiguration<OrderCodeCounter>
{
    public void Configure(EntityTypeBuilder<OrderCodeCounter> builder)
    {
        builder.ToTable("OrderCodeCounter");

        builder.Property(counter => counter.CreatedAtUtc)
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .HasPrecision(0);
        builder.Property(counter => counter.UpdatedAtUtc).HasPrecision(0);
        builder.Property(counter => counter.DeletedAtUtc).HasPrecision(0);
        builder.HasQueryFilter(counter => !counter.IsDeleted);

        builder.HasKey(x => x.YearMonth);

        builder.Property(x => x.YearMonth)
            .HasColumnType("nvarchar(6)")
            .HasMaxLength(6)
            .IsRequired();

        builder.Property(x => x.NextCounter)
            .HasColumnType("int")
            .IsRequired();
    }
}
