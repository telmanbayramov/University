using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using University.Entities.Auth;

namespace University.DAL.EFCore
{
    public class AppDbContext:IdentityDbContext<AppUser<Guid>>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
        public DbSet<Entities.Student> Students { get; set; }
        public DbSet<Entities.Group> Groups { get; set; }
    }
}
