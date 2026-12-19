// ReSharper disable All
using Microsoft.EntityFrameworkCore;

namespace KdG.ConventionChecker.Tests.Fixtures.EfCore.MissingDbSet.Good
{
    public class Customer { public int Id { get; set; } }

    public class Order
    {
        public int Id { get; set; }
        public Customer Customer { get; set; } = null!;
    }

    public class GoodContext : DbContext
    {
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Order> Orders => Set<Order>();

        protected override void OnConfiguring(DbContextOptionsBuilder options) =>
            options.UseInMemoryDatabase("db-set-good");
    }
}

namespace KdG.ConventionChecker.Tests.Fixtures.EfCore.MissingDbSet.Bad
{
    public class Customer { public int Id { get; set; } }

    public class Order
    {
        public int Id { get; set; }
        public Customer Customer { get; set; } = null!;
    }

    public class BadContext : DbContext
    {
        public DbSet<Order> Orders => Set<Order>();

        protected override void OnConfiguring(DbContextOptionsBuilder options) =>
            options.UseInMemoryDatabase("db-set-bad");
    }
}