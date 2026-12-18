using KdG.ConventionChecker.Model;

namespace KdG.ConventionChecker.Checks;

public interface ICheck
{
    string Name { get; }
    IEnumerable<Finding> Run(IReadOnlyList<Type> types);
}