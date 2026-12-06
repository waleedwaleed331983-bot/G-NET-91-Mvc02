using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class MemberShipConfiguration : IEntityTypeConfiguration<MemberShips>
    {
        public void Configure(EntityTypeBuilder<MemberShips> builder)
        {
            builder.Property(ms => ms.CreatedAt).HasDefaultValueSql("GETDATE()").IsRequired();
            builder.HasKey(ms => ms.Id);
            builder.HasOne(ms => ms.Plan).WithMany(p => p.MemberShips).HasForeignKey(ms => ms.PlanId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(ms => ms.Member).WithMany(m => m.MemberShips).HasForeignKey(ms => ms.MemberId).OnDelete(DeleteBehavior.Restrict);
            builder.Ignore(ms => ms.Status);
        }
    }
}
