// ReSharper disable All
using Microsoft.EntityFrameworkCore;

namespace KdG.ConventionChecker.Tests.Fixtures.EfCore.DeleteBehavior.Good
{
    public class Customer { public int Id { get; set; } }
    public class Coupon { public int Id { get; set; } }

    public class Order
    {
        public int Id { get; set; }
        public Customer Customer { get; set; } = null!;
        public Coupon? Coupon { get; set; }
    }

    public class GoodContext : DbContext
    {
        public DbSet<Order> Orders => Set<Order>();

        protected override void OnConfiguring(DbContextOptionsBuilder options) =>
            options.UseInMemoryDatabase("delete-behavior-good");
    }
}

namespace KdG.ConventionChecker.Tests.Fixtures.EfCore.DeleteBehavior.Bad
{
    public class Customer { public int Id { get; set; } }
    public class Coupon { public int Id { get; set; } }

    public class Order
    {
        public int Id { get; set; }
        public Customer Customer { get; set; } = null!;
        public Coupon? Coupon { get; set; }
    }

    public class BadContext : DbContext
    {
        public DbSet<Order> Orders => Set<Order>();

        protected override void OnConfiguring(DbContextOptionsBuilder options) =>
            options.UseInMemoryDatabase("delete-behavior-bad");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Customer).WithMany()
                .IsRequired()
                .OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Coupon).WithMany()
                .IsRequired(false)
                .OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.Cascade);
        }
    }
}