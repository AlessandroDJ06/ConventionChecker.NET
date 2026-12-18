using KdG.ConventionChecker.Model;

namespace KdG.ConventionChecker.Checks.NLayer;

public class NamingCheck : ICheck
{
    private const string Rule = "Naming";

    public string Name { get; } = "Naming conventions (Manager/Repository)";

    public IEnumerable<Finding> Run(IReadOnlyList<Type> types)
    {
        var findings = new List<Finding>();

        foreach (Type t in types)
        {
            if (!t.IsClass) continue;
            if (t.Name.StartsWith("<")) continue;
            if (t.IsAbstract && t.IsSealed) continue;
            if (t.IsNested) continue;

            if (InNamespace(t, ".BL"))
                findings.AddRange(CheckLayerClass(t, "BL", "Manager", "Repository"));
            else if (InNamespace(t, ".DAL"))
                findings.AddRange(CheckLayerClass(t, "DAL", "Repository", "Manager"));
        }

        return findings;
    }

    private static bool InNamespace(Type t, string suffix)
        => t.Namespace?.EndsWith(suffix) == true;

    private static List<Finding> CheckLayerClass(
        Type t, string layer, string expectedSuffix, string wrongSuffix)
    {
        var findings = new List<Finding>();

        if (t.Name.EndsWith(wrongSuffix))
        {
            findings.Add(new Finding(Rule, Severity.Error, t.FullName!,
                $"'{t.Name}' ends with '{wrongSuffix}' but appears to be in the {layer}-layer."));
        }
        else if (t.Name.EndsWith(expectedSuffix))
        {
            string expectedInterface = "I" + t.Name;
            bool hasInterface = t.GetInterfaces().Any(i => i.Name == expectedInterface);

            if (!hasInterface)
            {
                findings.Add(new Finding(Rule, Severity.Warning, t.FullName!,
                    $"'{t.Name}' does not implement an interface '{expectedInterface}'."));
            }
        }
        else
        {
            findings.Add(new Finding(Rule, Severity.Info, t.FullName!,
                $"'{t.Name}' does not end with '{expectedSuffix}' (if this is a helperClass, ignore this warning) ."));
        }

        return findings;
    }
}