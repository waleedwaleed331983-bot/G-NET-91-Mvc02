using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plans>
    {
        public void Configure(EntityTypeBuilder<Plans> builder)
        {
            builder.Property(s => s.CreatedAt).HasDefaultValueSql("GETDATE()").IsRequired();
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("DurationDays_Check", "DurationDays between 1 AND 365");
                
            });
        }
    }
}
