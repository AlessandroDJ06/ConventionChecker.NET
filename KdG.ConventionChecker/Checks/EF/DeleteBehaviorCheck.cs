using KdG.ConventionChecker.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace KdG.ConventionChecker.Checks.EF;

public class DeleteBehaviorCheck : IModelCheck
{
    private const string Rule = "DeleteBehavior";
    public string Name { get; } = "EF relations: default delete behavior";

    public IEnumerable<Finding> Run(IReadOnlyList<Type> types, DbContext context)
    {
        var findings = new List<Finding>();
        foreach (var entityType in context.Model.GetEntityTypes())
        {
            if (entityType.IsOwned()) continue;
            findings.AddRange(CheckForeignKeys(entityType));
        }
        return findings;
    }

    private List<Finding> CheckForeignKeys(IEntityType entityType)
    {
        var findings = new List<Finding>();
        foreach (var foreignKey in entityType.GetDeclaredForeignKeys())
        {
            if (foreignKey.IsOwnership) continue;

            var expected = ExpectedBehavior(foreignKey);
            if (foreignKey.DeleteBehavior == expected) continue;

            var relation = RelationName(entityType, foreignKey);
            var kind = foreignKey.IsRequired ? "required" : "optional";
            findings.Add(new Finding(
                Rule,
                Severity.Info,
                relation,
                $"relation '{relation}' is {kind}: expected {expected} but is {foreignKey.DeleteBehavior}"));
        }
        return findings;
    }

    private static DeleteBehavior ExpectedBehavior(IForeignKey foreignKey) =>
        foreignKey.IsRequired ? DeleteBehavior.Cascade : DeleteBehavior.ClientSetNull;

    private static string RelationName(IEntityType entityType, IForeignKey foreignKey)
    {
        var navigation = foreignKey.DependentToPrincipal?.Name
                         ?? foreignKey.PrincipalEntityType.DisplayName();
        return $"{entityType.DisplayName()}.{navigation}";
    }
}