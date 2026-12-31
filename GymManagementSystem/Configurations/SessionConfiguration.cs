using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Session> builder)
        {
            builder.Property(s => s.CreatedAt).HasDefaultValueSql("GETDATE()").IsRequired();
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("Session_Cpacity_Constrain", "Capacity between 1 AND 25");
                t.HasCheckConstraint("Session_StartEndCheck", "StartDate < EndDate");
            });
            builder.HasOne(s => s.Trainer).WithMany(t => t.Sessions).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
