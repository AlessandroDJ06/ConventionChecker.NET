using System.Reflection;
using KdG.ConventionChecker.Model;
using Microsoft.EntityFrameworkCore;

namespace KdG.ConventionChecker.Checks.EF;

public class DomainPollutionCheck : IModelCheck
{
    private const string Rule = "DomainPollution";
    private static readonly string[] EfNamespaces =
    [
        "Microsoft.EntityFrameworkCore",
        "System.ComponentModel.DataAnnotations.Schema"
    ];

    public string Name { get; } = "EF models: no EF attributes on domain classes";

    public IEnumerable<Finding> Run(IReadOnlyList<Type> types, DbContext context)
    {
        var findings = new List<Finding>();
        foreach (var entityType in context.Model.GetEntityTypes())
        {
            if (entityType.HasSharedClrType) continue;

            var t = entityType.ClrType;
            findings.AddRange(CheckMember(t, t.FullName ?? t.Name));
            findings.AddRange(CheckProperties(t));
        }
        return findings;
    }

    private List<Finding> CheckProperties(Type t)
    {
        var findings = new List<Finding>();
        var properties = t.GetProperties(
            BindingFlags.Public | BindingFlags.NonPublic |
            BindingFlags.Instance | BindingFlags.DeclaredOnly);

        foreach (var property in properties)
        {
            findings.AddRange(CheckMember(property, $"{t.FullName}.{property.Name}"));
        }
        return findings;
    }

    private List<Finding> CheckMember(MemberInfo member, string location)
    {
        var findings = new List<Finding>();
        foreach (var attribute in member.GetCustomAttributes(false).Where(IsEfAttribute))
        {
            var attributeName = attribute.GetType().Name.Replace("Attribute", "");
            findings.Add(new Finding(
                Rule,
                Severity.Info,
                location,
                $"[{attributeName}] is an EF attribute and pollutes the domain; configure it with the Fluent API instead"));
        }
        return findings;
    }

    private static bool IsEfAttribute(object attribute) =>
        EfNamespaces.Contains(attribute.GetType().Namespace);
}