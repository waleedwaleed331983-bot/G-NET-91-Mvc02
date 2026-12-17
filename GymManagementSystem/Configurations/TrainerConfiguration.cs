using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class TrainerConfiguration : PersonConfiguration<Trainers>, IEntityTypeConfiguration<Trainers>
    {
        public new void Configure(EntityTypeBuilder<Trainers> builder)
        {
            base.Configure(builder);
            builder.Property(m => m.CreatedAt).HasDefaultValueSql("GETDATE()").HasColumnName("HireDate");
        }
    }
}
