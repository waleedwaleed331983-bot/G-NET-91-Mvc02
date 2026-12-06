using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class MemberConfiguration : PersonConfiguration<Members>, IEntityTypeConfiguration<Members>
    {
        public new void Configure(EntityTypeBuilder<Members> builder)
        {
            base.Configure(builder);    
            builder.Property(m => m.CreatedAt).HasDefaultValueSql("GETDATE()").HasColumnName("JoinDate");
        }
    }
}
