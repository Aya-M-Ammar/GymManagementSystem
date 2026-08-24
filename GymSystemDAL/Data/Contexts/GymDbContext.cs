using GymSystemDAL.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemDAL.Data.Contexts
{
    public class GymDbContext:DbContext
    {

        #region To Applay DI
        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
        {

        }


        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("Server=.;Database=GymManagementSystem;Trusted_Connection=true;TrustServerCertificate=true");
        //}

        #endregion
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        public DbSet<Member>  Members { get; set; }
        public DbSet<Trainer>  Trainers { get; set; }
        public DbSet<Plan>  Plan{ get; set; }
        public DbSet<Category>  Category { get; set; }
        public DbSet<Session>  Sessions { get; set; }
        public DbSet<HealthRecord> HealthRecords { get; set; }

        public DbSet<Membership> Memberships { get; set; }

        public DbSet<MemberSession> MemberSessions { get; set; }
    }
}
