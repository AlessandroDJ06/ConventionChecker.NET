using System.Runtime.CompilerServices;
using KdG.ConventionChecker.Model;

namespace KdG.ConventionChecker.Checks.NLayer;

public class NamespaceCheck : ICheck
{
    private const string Rule = "Namespace";

    private static readonly string[] LayerSuffixes =
        [".BL.Domain", ".BL", ".DAL", ".UI.CA", ".UI.WF", ".UI.WPF", ".UI.Web"];

    private readonly Func<Type, string> _assemblyNameOf;

    public string Name { get; } = "Namespaces match layers";

    public NamespaceCheck() : this(t => t.Assembly.GetName().Name!)
    {
    }

    public NamespaceCheck(Func<Type, string> assemblyNameOf)
    {
        _assemblyNameOf = assemblyNameOf;
    }

    public IEnumerable<Finding> Run(IReadOnlyList<Type> types)
    {
        var findings = new List<Finding>();

        foreach (Type t in types)
        {
            if (t.Name.StartsWith('<')) continue;
            if (t.IsNested) continue;
            if (t.IsDefined(typeof(CompilerGeneratedAttribute), false)) continue;

            string assemblyName = _assemblyNameOf(t);
            if (!IsLayerAssembly(assemblyName)) continue;

            if (t.Namespace == null)
            {
                findings.Add(new Finding(Rule, Severity.Warning, t.FullName!,
                    $"'{t.Name}' has no namespace. Expected '{assemblyName}'."));
                continue;
            }

            if (!MatchesAssembly(t.Namespace, assemblyName))
            {
                findings.Add(new Finding(Rule, Severity.Warning, t.FullName!,
                    $"Namespace '{t.Namespace}' of '{t.Name}' does not start with the project namespace '{assemblyName}'."));
            }
        }

        return findings;
    }

    private static bool IsLayerAssembly(string assemblyName)
    {
        return LayerSuffixes.Any(s => assemblyName.EndsWith(s, StringComparison.Ordinal));
    }

    private static bool MatchesAssembly(string ns, string assemblyName)
    {
        return ns == assemblyName || ns.StartsWith(assemblyName + ".", StringComparison.Ordinal);
    }
}