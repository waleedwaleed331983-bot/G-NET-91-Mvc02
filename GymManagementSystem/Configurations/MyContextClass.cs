using Microsoft.EntityFrameworkCore;
using GymManagementSystem.Entities;
using System.Reflection;
namespace GymManagementSystem.Contexts
{
    public class MyContextClass: DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=GymManagementSystem;Trusted_Connection=true;TrustServerCertificate=true;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
        public DbSet<Members> Members { get; set; }
        public DbSet<Trainers> Trainers { get; set; }
        public DbSet<Plans> Plans { get; set; }
        public DbSet<MemberShips> MemberShips { get; set; }
        public DbSet<Sessions> Sessions { get; set; }
    }
}
