using KdG.ConventionChecker.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace KdG.ConventionChecker.Checks.EF;

public class RelationshipCheck : IModelCheck
{
    private const string Rule = "Relationship";
    public string Name { get; } = "EF relations: navigation properties on both sides";

    public IEnumerable<Finding> Run(IReadOnlyList<Type> types, DbContext context)
    {
        var findings = new List<Finding>();
        var entityTypes = context.Model.GetEntityTypes()
            .Where(e => !e.IsOwned() && !e.HasSharedClrType)
            .ToList();

        foreach (var entityType in entityTypes)
        {
            findings.AddRange(CheckForeignKeys(entityType));
            findings.AddRange(CheckJoinModelKey(entityType));
        }

        var skipNavigations = entityTypes
            .SelectMany(e => e.GetDeclaredSkipNavigations())
            .ToList();
        findings.AddRange(CheckAutomaticJoinEntities(skipNavigations));

        return findings;
    }

    private List<Finding> CheckForeignKeys(IEntityType entityType)
    {
        var findings = new List<Finding>();
        foreach (var fk in entityType.GetDeclaredForeignKeys())
        {
            if (fk.IsOwnership) continue;
            findings.AddRange(CheckNavigations(entityType, fk));
            findings.AddRange(CheckOneToOne(entityType, fk));
        }
        return findings;
    }

    private List<Finding> CheckNavigations(IEntityType entityType, IForeignKey fk)
    {
        var findings = new List<Finding>();
        if (fk.DependentToPrincipal is not null && fk.PrincipalToDependent is not null) return findings;

        var dependent = entityType.DisplayName();
        var principal = fk.PrincipalEntityType.DisplayName();
        var missing = fk.DependentToPrincipal is null
            ? $"'{dependent}' has no navigation property to '{principal}'"
            : $"'{principal}' has no navigation property to '{dependent}'";
        var relation = RelationName(entityType, fk);

        findings.Add(new Finding(
            Rule,
            Severity.Warning,
            relation,
            $"relation '{relation}' is not navigable from both sides: {missing}"));
        return findings;
    }

    private List<Finding> CheckOneToOne(IEntityType entityType, IForeignKey fk)
    {
        var findings = new List<Finding>();
        if (!fk.IsUnique) return findings;

        var relation = RelationName(entityType, fk);
        findings.Add(new Finding(
            Rule,
            Severity.Warning,
            relation,
            $"relation '{relation}' is one-to-one; model it as an owned type"));
        return findings;
    }

    private List<Finding> CheckAutomaticJoinEntities(IReadOnlyList<ISkipNavigation> skipNavigations)
    {
        var findings = new List<Finding>();
        var automatic = skipNavigations
            .Where(s => s.JoinEntityType.HasSharedClrType)
            .GroupBy(s => s.JoinEntityType)
            .Select(group => group.First());

        foreach (var skip in automatic)
        {
            var relation = $"{skip.DeclaringEntityType.DisplayName()}.{skip.Name}";
            findings.Add(new Finding(
                Rule,
                Severity.Warning,
                relation,
                $"relation '{relation}' is an automatic many-to-many; use an explicit join model"));
        }
        return findings;
    }

    private List<Finding> CheckJoinModelKey(IEntityType entityType)
    {
        var findings = new List<Finding>();
        var key = entityType.FindPrimaryKey();
        if (key is null || key.Properties.Count != 1) return findings;
        if (entityType.GetDeclaredForeignKeys().Count() < 2) return findings;
        if (!key.Properties[0].IsForeignKey()) return findings;

        findings.Add(new Finding(
            Rule,
            Severity.Warning,
            entityType.DisplayName(),
            $"join model '{entityType.DisplayName()}' has a single foreign key as primary key; use a composite key or its own Id"));
        return findings;
    }

    private static string RelationName(IEntityType entityType, IForeignKey fk)
    {
        var navigation = fk.DependentToPrincipal?.Name
                         ?? fk.PrincipalEntityType.DisplayName();
        return $"{entityType.DisplayName()}.{navigation}";
    }
}