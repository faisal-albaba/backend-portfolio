using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnMyWay.Data.Entities;

namespace OnMyWay.Data.Configurations;

public class StoreSectionConfiguration : IEntityTypeConfiguration<StoreSection>
{
    public void Configure(EntityTypeBuilder<StoreSection> builder)
    {
        builder.ToTable("StoreSection");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.StoreID)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(x => x.SectionID)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(x => x.IsDeleted)
            .HasColumnType("bit")
            .IsRequired();

        builder.Property(x => x.DeletedAt)
            .HasColumnType("datetime2");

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