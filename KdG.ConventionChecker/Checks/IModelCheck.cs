using KdG.ConventionChecker.Model;
using Microsoft.EntityFrameworkCore;

namespace KdG.ConventionChecker.Checks;

public interface IModelCheck
{
    string Name { get; }
    IEnumerable<Finding> Run(IReadOnlyList<Type> types, DbContext context);
}