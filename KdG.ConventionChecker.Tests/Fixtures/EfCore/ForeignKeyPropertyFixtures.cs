// ReSharper disable All
using Microsoft.EntityFrameworkCore;

namespace KdG.ConventionChecker.Tests.Fixtures.EfCore.ForeignKeyProperty.Good
{
    public class Star { public int Id { get; set; } }

    public class Planet
    {
        public int Id { get; set; }
        public Star Star { get; set; } = null!;
    }

    public class Student { public int Id { get; set; } }
    public class Course { public int Id { get; set; } }

    public class StudentCourse
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public Student Student { get; set; } = null!;
        public Course Course { get; set; } = null!;
    }

    public class GoodContext : DbContext
    {
        public DbSet<Star> Stars => Set<Star>();
        public DbSet<Planet> Planets => Set<Planet>();
        public DbSet<Student> Students => Set<Student>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<StudentCourse> StudentCourses => Set<StudentCourse>();

        protected override void OnConfiguring(DbContextOptionsBuilder options) =>
            options.UseInMemoryDatabase("foreign-key-property-good");

        protected override void OnModelCreating(ModelBuilder modelBuilder) =>
            modelBuilder.Entity<StudentCourse>()
                .HasKey(sc => new { sc.StudentId, sc.CourseId });
    }
}

namespace KdG.ConventionChecker.Tests.Fixtures.EfCore.ForeignKeyProperty.Bad
{
    public class Star { public int Id { get; set; } }

    public class Planet
    {
        public int Id { get; set; }
        public int StarId { get; set; }
        public Star Star { get; set; } = null!;
    }

    public class BadContext : DbContext
    {
        public DbSet<Star> Stars => Set<Star>();
        public DbSet<Planet> Planets => Set<Planet>();

        protected override void OnConfiguring(DbContextOptionsBuilder options) =>
            options.UseInMemoryDatabase("foreign-key-property-bad");
    }
}