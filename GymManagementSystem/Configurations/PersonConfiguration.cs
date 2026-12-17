using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Configurations
{
    public class PersonConfiguration<T> : IEntityTypeConfiguration<T> where T : Person
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<T> builder)
        {
            builder.Property(p => p.Name).HasColumnType("varchar").HasMaxLength(50);
            builder.Property(p => p.Phone).HasColumnType("varchar").HasMaxLength(11);
            builder.HasIndex(p => p.Phone).IsUnique();
            builder.HasIndex(p => p.Email).IsUnique();
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("Email_FormatCheck", "Email LIKE '_%@_%._%'");
                t.HasCheckConstraint("Phone_FormatCheck", "Len(Phone) = 11 and (Phone like '010%' or Phone like '011%' or Phone like '012%' or Phone like '015%')");
            });
            builder.ComplexProperty(p => p.Address);
        }
    }
}
