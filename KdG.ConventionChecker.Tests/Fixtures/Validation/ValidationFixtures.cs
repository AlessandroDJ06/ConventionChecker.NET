// ReSharper disable All
using System.ComponentModel.DataAnnotations;

namespace KdG.ConventionChecker.Tests.Fixtures.Validation.Bad
{
    public class BadAttributes
    {
        [MaxLength(5)] public List<string> Tags { get; set; } = new();
        [StringLength(10)] public int Age { get; set; }
        [Required] public int Id { get; set; }
        [EmailAddress] public int Mail { get; set; }
    }
}

namespace KdG.ConventionChecker.Tests.Fixtures.Validation.Good
{
    public class GoodAttributes
    {
        [MaxLength(5)] public string[] Tags { get; set; } = [];
        [StringLength(10)] public string Name { get; set; } = "";
        [Required] public string Title { get; set; } = "";
        [Required] public int? OptionalId { get; set; }
        [EmailAddress] public string Mail { get; set; } = "";
    }
}