using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnMyWay.Data.Entities;

namespace OnMyWay.Data.Configurations;

public class StoreSectionConfiguration : IEntityTypeConfiguration<StoreSection>
{
    public void Configure(EntityTypeBuilder<StoreSection> builder)
    {
        builder.ToTable("StoreSection");

        builder.Property(storeSection => storeSection.CreatedAtUtc)
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .HasPrecision(0);
        builder.Property(storeSection => storeSection.UpdatedAtUtc).HasPrecision(0);
        builder.Property(storeSection => storeSection.DeletedAtUtc).HasPrecision(0);
        builder.HasQueryFilter(storeSection => !storeSection.IsDeleted);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.StoreID)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(x => x.SectionID)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(x => x.DisplayOrder)
            .HasColumnType("int")
            .IsRequired();

        builder.HasOne(x => x.Store)
            .WithMany(x => x.StoreSections)
            .HasForeignKey(x => x.StoreID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Section)
            .WithMany(x => x.StoreSections)
            .HasForeignKey(x => x.SectionID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}