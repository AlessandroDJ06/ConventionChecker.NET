using System.Reflection;
using KdG.ConventionChecker.Model;

namespace KdG.ConventionChecker.Checks.NLayer;

public class LooseCouplingCheck : ICheck
{
    private const string Rule = "LooseCoupling";

    public string Name { get; } = "Loose coupling in constructor parameters";

    public IEnumerable<Finding> Run(IReadOnlyList<Type> types)
    {
        var findings = new List<Finding>();

        foreach (var t in types)
        {
            if (!CheckHelpers.IsRegularClass(t)) continue;

            if (CheckHelpers.InNamespace(t, ".BL"))
                findings.AddRange(CheckConstructors(t, ".DAL"));
            else if (CheckHelpers.UiSuffixes.Any(s => CheckHelpers.InNamespace(t, s)))
                findings.AddRange(CheckConstructors(t, ".BL"));
        }

        return findings;
    }

    private static List<Finding> CheckConstructors(Type t, string lowerLayerSuffix)
    {
        var findings = new List<Finding>();

        foreach (ConstructorInfo constructor in t.GetConstructors())
        {
            foreach (ParameterInfo parameter in constructor.GetParameters())
            {
                Type pt = parameter.ParameterType;

                if (pt.IsInterface) continue;
                if (!CheckHelpers.InNamespace(pt, lowerLayerSuffix)) continue;

                findings.Add(new Finding(Rule, Severity.Error,
                    $"{t.FullName}({pt.Name} {parameter.Name})",
                    $"Parameter '{parameter.Name}' is the concrete type '{pt.Name}'. Use an interface instead."));
            }
        }

        return findings;
    }
}