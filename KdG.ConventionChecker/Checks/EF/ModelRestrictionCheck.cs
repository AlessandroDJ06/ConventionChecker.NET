using System.ComponentModel.DataAnnotations;
using System.Reflection;
using KdG.ConventionChecker.Model;
using Microsoft.EntityFrameworkCore;

namespace KdG.ConventionChecker.Checks.EF;

public class ModelRestrictionCheck : IModelCheck
{
    private const string Rule = "ModelRestriction";
    public string Name { get; } = "EF models: classes with unique identifier";

    public IEnumerable<Finding> Run(IReadOnlyList<Type> types, DbContext context)
    {
        var findings = new List<Finding>();
        foreach (var entityType in context.Model.GetEntityTypes())
        {
            if (entityType.HasSharedClrType) continue;
            if (entityType.HasSharedClrType || entityType.IsOwned()) continue;
            findings.AddRange(CheckIsClass(entityType.ClrType));
            findings.AddRange(CheckHasIdentifier(entityType.ClrType));
        }
        return findings;
    }

    private List<Finding> CheckIsClass(Type t)
    {
        var findings = new List<Finding>();
        if (!t.IsValueType) return findings;

        findings.Add(new Finding(
            Rule,
            Severity.Error,
            t.FullName,
            $"model '{t.Name}' is a struct; EF models should be classes"));
        return findings;
    }
    private static bool IsIdentifier(Type t, PropertyInfo property)
    {
        if (property.Name.Equals("Id",StringComparison.Ordinal)) return true;
        if (property.Name.Equals($"{t.Name}Id", StringComparison.Ordinal)) return true;
        if (property.IsDefined(typeof(KeyAttribute), false)) return true;
        return false;
    }

    private List<Finding> CheckHasIdentifier(Type t)
    {
        var findings = new List<Finding>();
        var properties = t.GetProperties(BindingFlags.Public | BindingFlags.Instance);
        if (properties.Any(p => IsIdentifier(t, p))) return findings;

        findings.Add(new Finding(
            Rule,
            Severity.Error,
            t.FullName,
            $"model '{t.Name}' has no unique identifier; add 'Id', '{t.Name}Id' or a [Key] property"));
        return findings;
    }
}