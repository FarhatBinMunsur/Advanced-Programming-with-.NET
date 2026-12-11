using FirstWebApiLab.Models;
using Microsoft.EntityFrameworkCore;

namespace FirstWebApiLab.EF
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Course> Courses { get; set; }
    
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().
                HasMany(u => u.course).
                WithMany(c => c.users).
                UsingEntity(j => j.ToTable("UserCourses"));
        }
    }


}