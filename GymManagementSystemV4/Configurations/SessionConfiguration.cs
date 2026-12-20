using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations;

public class SessionConfiguration : IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()");
        builder.ToTable(t =>
        {
            t.HasCheckConstraint("Session_Capacity_Check", "Capacity between 1 and 25");
            t.HasCheckConstraint("Session_Date_Check", "EndDate > StartDate");
        });
    }
}
