using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnMyWay.Data.Entities;

namespace OnMyWay.Data.Configurations;

public class OrderStatusHistoryConfiguration : IEntityTypeConfiguration<OrderStatusHistory>
{
    public void Configure(EntityTypeBuilder<OrderStatusHistory> builder)
    {
        builder.ToTable("OrderStatusHistory");

        builder.Property(orderStatusHistory => orderStatusHistory.CreatedAtUtc)
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .HasPrecision(0);
        builder.Property(orderStatusHistory => orderStatusHistory.UpdatedAtUtc).HasPrecision(0);
        builder.Property(orderStatusHistory => orderStatusHistory.DeletedAtUtc).HasPrecision(0);
        builder.HasQueryFilter(orderStatusHistory => !orderStatusHistory.IsDeleted);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ChangedAtUtc)
            .HasColumnType("datetime2(0)")
            .IsRequired();

        builder.Property(x => x.Reason)
            .HasColumnType("nvarchar(200)");

        builder.Property(x => x.CustomerOrderId)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(x => x.OldStatus)
            .HasColumnType("tinyint")
            .IsRequired();

        builder.Property(x => x.NewStatus)
            .HasColumnType("tinyint")
            .IsRequired();

        builder.HasOne(x => x.Order)
            .WithMany(x => x.StatusHistory)
            .HasForeignKey(x => x.CustomerOrderId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
