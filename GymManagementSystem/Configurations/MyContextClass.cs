using Microsoft.EntityFrameworkCore;
using GymManagementSystem.Entities;
using System.Reflection;
using GymManagementSystem.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
namespace GymManagementSystem.Contexts
{
    public class MyContextClass: IdentityDbContext<ApplicationUser>
    {
        public MyContextClass(DbContextOptions<MyContextClass> options) : base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(modelBuilder);
        }
        #region DbSets
        


        public DbSet<Member> Members { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<MemberShip> MemberShips { get; set; }
        public DbSet<Session> Sessions { get; set; }
        #endregion
    }
}
