using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnMyWay.Data.Entities;

namespace OnMyWay.Data.Configurations;

public class SectionConfiguration : IEntityTypeConfiguration<Section>
{
    public void Configure(EntityTypeBuilder<Section> builder)
    {
        builder.ToTable("Section");

        builder.Property(section => section.CreatedAtUtc)
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .HasPrecision(0);
        builder.Property(section => section.UpdatedAtUtc).HasPrecision(0);
        builder.Property(section => section.DeletedAtUtc).HasPrecision(0);
        builder.HasQueryFilter(section => !section.IsDeleted);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .HasColumnType("nvarchar(50)")
            .HasMaxLength(50)
            .IsRequired();
    }
}