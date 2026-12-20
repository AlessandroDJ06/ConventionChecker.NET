// ReSharper disable All
using Microsoft.EntityFrameworkCore;

namespace KdG.ConventionChecker.Tests.Fixtures.EfCore.Relationship.Good
{
    public class Customer
    {
        public int Id { get; set; }
        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public Address Address { get; set; } = new();
    }

    public class Address { public string Street { get; set; } = ""; }

    public class Order
    {
        public int Id { get; set; }
        public Customer Customer { get; set; } = null!;
    }

    public class Student
    {
        public int Id { get; set; }
        public ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
    }

    public class Course
    {
        public int Id { get; set; }
        public ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
    }

    public class StudentCourse
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public Student Student { get; set; } = null!;
        public Course Course { get; set; } = null!;
    }

    public class GoodRelationshipContext : DbContext
    {
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<Student> Students => Set<Student>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<StudentCourse> StudentCourses => Set<StudentCourse>();

        protected override void OnConfiguring(DbContextOptionsBuilder options) =>
            options.UseInMemoryDatabase("relationship-good");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>().OwnsOne(c => c.Address);
            modelBuilder.Entity<StudentCourse>()
                .HasKey(sc => new { sc.StudentId, sc.CourseId });
        }
    }
}

namespace KdG.ConventionChecker.Tests.Fixtures.EfCore.Relationship.MissingNavigation
{
    public class Customer { public int Id { get; set; } }

    public class Order
    {
        public int Id { get; set; }
        public Customer Customer { get; set; } = null!;
    }

    public class MissingNavigationContext : DbContext
    {
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Order> Orders => Set<Order>();

        protected override void OnConfiguring(DbContextOptionsBuilder options) =>
            options.UseInMemoryDatabase("relationship-missing-navigation");
    }
}

namespace KdG.ConventionChecker.Tests.Fixtures.EfCore.Relationship.AutomaticManyToMany
{
    public class Student
    {
        public int Id { get; set; }
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }

    public class Course
    {
        public int Id { get; set; }
        public ICollection<Student> Students { get; set; } = new List<Student>();
    }

    public class AutomaticManyToManyContext : DbContext
    {
        public DbSet<Student> Students => Set<Student>();
        public DbSet<Course> Courses => Set<Course>();

        protected override void OnConfiguring(DbContextOptionsBuilder options) =>
            options.UseInMemoryDatabase("relationship-automatic-many-to-many");
    }
}

namespace KdG.ConventionChecker.Tests.Fixtures.EfCore.Relationship.OneToOne
{
    public class Person
    {
        public int Id { get; set; }
        public Passport? Passport { get; set; }
    }

    public class Passport
    {
        public int Id { get; set; }
        public Person Person { get; set; } = null!;
    }

    public class OneToOneContext : DbContext
    {
        public DbSet<Person> People => Set<Person>();
        public DbSet<Passport> Passports => Set<Passport>();

        protected override void OnConfiguring(DbContextOptionsBuilder options) =>
            options.UseInMemoryDatabase("relationship-one-to-one");

        protected override void OnModelCreating(ModelBuilder modelBuilder) =>
            modelBuilder.Entity<Person>()
                .HasOne(p => p.Passport)
                .WithOne(p => p.Person)
                .HasForeignKey<Passport>("PersonId");
    }
}

namespace KdG.ConventionChecker.Tests.Fixtures.EfCore.Relationship.SingleKeyJoinModel
{
    public class Student
    {
        public int Id { get; set; }
        public ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
    }

    public class Course
    {
        public int Id { get; set; }
        public ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
    }

    public class StudentCourse
    {
        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;
        public Course Course { get; set; } = null!;
    }

    public class SingleKeyJoinModelContext : DbContext
    {
        public DbSet<Student> Students => Set<Student>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<StudentCourse> StudentCourses => Set<StudentCourse>();

        protected override void OnConfiguring(DbContextOptionsBuilder options) =>
            options.UseInMemoryDatabase("relationship-single-key-join-model");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<StudentCourse>().HasKey(sc => sc.StudentId);

            modelBuilder.Entity<StudentCourse>()
                .HasOne(sc => sc.Student)
                .WithMany(s => s.StudentCourses)
                .HasForeignKey(sc => sc.StudentId);

            modelBuilder.Entity<StudentCourse>()
                .HasOne(sc => sc.Course)
                .WithMany(c => c.StudentCourses)
                .HasForeignKey("CourseId");
        }
    }
}