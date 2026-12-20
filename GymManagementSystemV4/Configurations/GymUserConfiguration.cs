using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations;

public class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
{
    public void Configure(EntityTypeBuilder<T> builder)
    {
        builder.Property(x => x.Name).HasColumnType("varchar").HasMaxLength(50);
        builder.Property(x => x.Email).HasColumnType("varchar").HasMaxLength(100);
        builder.Property(x => x.Phone).HasColumnType("varchar").HasMaxLength(11);
        builder.HasIndex(x => x.Email).IsUnique();
        builder.HasIndex(x => x.Phone).IsUnique();
        builder.OwnsOne(x => x.Address);

        // Constraint names must be unique in the database, so prefix with the type name
        builder.ToTable(t =>
        {
            t.HasCheckConstraint($"{typeof(T).Name}_Email_FormatCheck", "Email like '_%@_%._%'");
            t.HasCheckConstraint($"{typeof(T).Name}_Phone_FormatCheck",
                "Len(Phone) = 11 And (Phone like '010%' or Phone like '011%' or Phone like '012%' or Phone like '015%')");
        });
    }
}
