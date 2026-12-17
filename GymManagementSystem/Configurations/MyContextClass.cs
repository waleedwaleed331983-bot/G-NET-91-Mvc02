using Microsoft.EntityFrameworkCore;
using GymManagementSystem.Entities;
using System.Reflection;
namespace GymManagementSystem.Contexts
{
    public class MyContextClass: DbContext
    {
        public MyContextClass(DbContextOptions<MyContextClass> options) : base(options)
        {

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
