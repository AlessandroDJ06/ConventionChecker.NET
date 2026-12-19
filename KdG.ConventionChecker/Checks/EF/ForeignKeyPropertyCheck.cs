using KdG.ConventionChecker.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace KdG.ConventionChecker.Checks.EF;

public class ForeignKeyPropertyCheck : IModelCheck
{
    private const string Rule = "ForeignKeyProperty";
    public string Name { get; } = "EF models: no foreign key properties";

    public IEnumerable<Finding> Run(IReadOnlyList<Type> types, DbContext context)
    {
        var findings = new List<Finding>();

        foreach (var entity in context.Model.GetEntityTypes())
        {
            if (entity.IsOwned() || entity.HasSharedClrType) continue;
            findings.AddRange(CheckRelationsOfEntity(entity));
        }

        return findings;
    }

    private IEnumerable<Finding> CheckRelationsOfEntity(IEntityType entityType)
    {
        var findings = new List<Finding>();

        foreach (var fk in entityType.GetDeclaredForeignKeys())
        {
            if (fk.IsOwnership) continue;

            var relation = RelationName(entityType, fk);
            foreach (var property in fk.Properties)
            {
                if (property.IsShadowProperty()) continue;
                if (property.IsPrimaryKey()) continue;

                findings.Add(new Finding(
                    Rule,
                    Severity.Error,
                    relation,
                    $"relation '{relation}' uses FK property '{property.Name}'; use the navigation property only"));
            }
        }
        return findings;
    }

    private static string RelationName(IEntityType entityType, IForeignKey fk)
    {
        var navigation = fk.DependentToPrincipal?.Name
                         ?? fk.PrincipalEntityType.DisplayName();
        return $"{entityType.DisplayName()}.{navigation}";
    }
}