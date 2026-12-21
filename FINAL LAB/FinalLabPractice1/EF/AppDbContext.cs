using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using FinalLabPractice1.Models;

namespace FinalLabPractice1.EF
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Course> Courses {  get; set; }
        public DbSet<Section> Sections {  get; set; }
    }
}
