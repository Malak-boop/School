using Microsoft.EntityFrameworkCore;
using Schoo.Models;

namespace Schoo.DataBase
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions options):base(options)
        {

        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Laptop> Laptops { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Student>
                ().HasMany(c => c.teachers)
                .WithMany(c => c.students);

            modelBuilder.Entity<Student>
                ().HasOne(l => l.Laptop)
                .WithOne(l => l.Student);

            modelBuilder.Entity<Subject>
                ().HasMany(t => t.teachers)
                .WithOne(s => s.subject);
        }
    }
}
