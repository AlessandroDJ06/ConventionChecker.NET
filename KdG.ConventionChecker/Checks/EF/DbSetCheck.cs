using System.Reflection;
using KdG.ConventionChecker.Model;
using Microsoft.EntityFrameworkCore;

namespace KdG.ConventionChecker.Checks.EF;

public class DbSetCheck : IModelCheck
{
    private const string Rule = "DbSet";
    public string Name { get; } = "EF context: DbSet for every model";

    public IEnumerable<Finding> Run(IReadOnlyList<Type> types, DbContext context)
    {
        var findings = new List<Finding>();
        var declaredTypes = DeclaredDbSetTypes(context);

        foreach (var entityType in context.Model.GetEntityTypes())
        {
            if (entityType.IsOwned() || entityType.HasSharedClrType) continue;
            if (declaredTypes.Contains(entityType.ClrType)) continue;

            var modelName = entityType.ClrType.Name;
            findings.Add(new Finding(
                Rule,
                Severity.Warning,
                entityType.DisplayName(),
                $"model '{modelName}' has no DbSet<{modelName}> in '{context.GetType().Name}'"));
        }
        return findings;
    }

    private static HashSet<Type> DeclaredDbSetTypes(DbContext context)
    {
        return context.GetType()
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.PropertyType.IsGenericType
                        && p.PropertyType.GetGenericTypeDefinition() == typeof(DbSet<>))
            .Select(p => p.PropertyType.GenericTypeArguments[0])
            .ToHashSet();
    }
}