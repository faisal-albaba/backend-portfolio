using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnMyWay.Data.Entities;

namespace OnMyWay.Data.Configurations;

public class StoreTypeConfiguration : IEntityTypeConfiguration<StoreType>
{
    public void Configure(EntityTypeBuilder<StoreType> builder)
    {
        builder.ToTable("StoreType");

        builder.Property(storeType => storeType.CreatedAtUtc)
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .HasPrecision(0);
        builder.Property(storeType => storeType.UpdatedAtUtc).HasPrecision(0);
        builder.Property(storeType => storeType.DeletedAtUtc).HasPrecision(0);
        builder.HasQueryFilter(storeType => !storeType.IsDeleted);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.TypeName)
            .HasColumnType("nvarchar(50)")
            .HasMaxLength(50)
            .IsRequired();
    }
}
