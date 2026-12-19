// ReSharper disable All
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace KdG.ConventionChecker.Tests.Fixtures.EfCore.ModelRestriction.Good
{
    public class BaseEntity { public int Id { get; set; } }

    public class Item : BaseEntity { public string Name { get; set; } = ""; }

    public class Address { public string Street { get; set; } = ""; }

    public class Customer
    {
        public int Id { get; set; }
        public Address Address { get; set; } = new();
    }

    public class Order { public int OrderId { get; set; } }

    public class Product { [Key] public string Code { get; set; } = ""; }

    public class GoodContext : DbContext
    {
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Item> Items => Set<Item>();

        protected override void OnConfiguring(DbContextOptionsBuilder options) =>
            options.UseInMemoryDatabase("model-restriction-good");

        protected override void OnModelCreating(ModelBuilder modelBuilder) =>
            modelBuilder.Entity<Customer>().OwnsOne(c => c.Address);
    }
}

namespace KdG.ConventionChecker.Tests.Fixtures.EfCore.ModelRestriction.Bad
{
    public class BadProduct { public string Code { get; set; } = ""; }

    public class BadContext : DbContext
    {
        public DbSet<BadProduct> Products => Set<BadProduct>();

        protected override void OnConfiguring(DbContextOptionsBuilder options) =>
            options.UseInMemoryDatabase("model-restriction-bad");

        protected override void OnModelCreating(ModelBuilder modelBuilder) =>
            modelBuilder.Entity<BadProduct>().HasKey(p => p.Code);
    }
}