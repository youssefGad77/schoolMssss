using Microsoft.EntityFrameworkCore;

namespace SchoolMSS.Models.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Student> Students { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Class> Classes { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<StudentProfile> Profiles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>(x =>
            {
                x.HasOne(x => x.StudentProfile).WithOne(x => x.Student).HasForeignKey<StudentProfile>(x => x.StudentID);

                x.HasOne(x => x.Class).WithMany(x => x.Students).HasForeignKey(x => x.ClassID);

                x.HasMany(x => x.Subjects).WithMany(x => x.Students);

            });
            modelBuilder.Entity<Teacher>(x =>
            {
                x.HasMany(x => x.classes).WithOne(x => x.Teacher).HasForeignKey(x => x.TeacherID);
            });
        }
    }
}
