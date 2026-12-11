using Microsoft.EntityFrameworkCore;
using Final2DtoAmp.Model;

namespace Final2DtoAmp.EF
{
    public class AppDbContext:DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Student> Students { get; set; }
        public DbSet<StudentProfile> Profiles {  get; set; }
    }
}
