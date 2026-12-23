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
        public DbSet<Member> Members { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<MemberShip> MemberShips { get; set; }
        public DbSet<Session> Sessions { get; set; }
    }
}
