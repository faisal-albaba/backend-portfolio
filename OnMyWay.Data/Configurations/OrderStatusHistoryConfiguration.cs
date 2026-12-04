using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnMyWay.Data.Entities;

namespace OnMyWay.Data.Configurations;

public class OrderStatusHistoryConfiguration : IEntityTypeConfiguration<OrderStatusHistory>
{
    public void Configure(EntityTypeBuilder<OrderStatusHistory> builder)
    {
        builder.ToTable("OrderStatusHistory");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Status)
            .HasColumnType("nvarchar(20)")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.Time)
            .HasColumnType("datetime2")
            .IsRequired();

        builder.Property(x => x.Notes)
            .HasColumnType("nvarchar(max)");

        builder.Property(x => x.OrderID)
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
            .HasForeignKey(x => x.OrderID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
