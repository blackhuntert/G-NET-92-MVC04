using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations;

public class MemberShipConfiguration : IEntityTypeConfiguration<MemberShip>
{
    public void Configure(EntityTypeBuilder<MemberShip> builder)
    {
        builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()");
        builder.HasOne(x => x.Member).WithMany(m => m.MemberShips).HasForeignKey(x => x.MemberId);
        builder.HasOne(x => x.Plan).WithMany(p => p.PlanSubscriptions).HasForeignKey(x => x.PlanId);
    }
}
