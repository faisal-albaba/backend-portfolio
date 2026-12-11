using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnMyWay.Data.Entities;

namespace OnMyWay.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("User");

        builder.Property(user => user.CreatedAtUtc)
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .HasPrecision(0);
        builder.Property(user => user.UpdatedAtUtc).HasPrecision(0);
        builder.Property(user => user.DeletedAtUtc).HasPrecision(0);
        builder.HasQueryFilter(user => !user.IsDeleted);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.PhoneNumber)
            .HasColumnType("nvarchar(20)")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.FirstName)
            .HasColumnType("nvarchar(50)")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.LastName)
            .HasColumnType("nvarchar(50)")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Gender)
            .HasColumnName("gender")
            .HasColumnType("tinyint")
            .IsRequired();

            builder.Property(x => x.Email)
            .HasColumnType("nvarchar(200)")
            .HasMaxLength(200);

        builder.HasIndex(user => user.Email).IsUnique();
        builder.HasIndex(user => user.PhoneNumber).IsUnique();
    }
}