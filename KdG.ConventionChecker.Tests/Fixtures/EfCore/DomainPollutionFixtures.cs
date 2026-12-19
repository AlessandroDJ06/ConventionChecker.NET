// ReSharper disable All
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KdG.ConventionChecker.Tests.Fixtures.EfCore.DomainPollution.Good
{
    public class Customer
    {
        [Key] public int CustomerKey { get; set; }
        [Required, MaxLength(50)] public string Name { get; set; } = "";
    }

    public class GoodContext : DbContext
    {
        public DbSet<Customer> Customers => Set<Customer>();

        protected override void OnConfiguring(DbContextOptionsBuilder options) =>
            options.UseInMemoryDatabase("domain-pollution-good");
    }
}

namespace KdG.ConventionChecker.Tests.Fixtures.EfCore.DomainPollution.Bad
{
    [Table("tbl_customer")]
    public class Customer
    {
        public int Id { get; set; }
        [Column("naam")] public string Name { get; set; } = "";
    }

    public class BadContext : DbContext
    {
        public DbSet<Customer> Customers => Set<Customer>();

        protected override void OnConfiguring(DbContextOptionsBuilder options) =>
            options.UseInMemoryDatabase("domain-pollution-bad");
    }
}