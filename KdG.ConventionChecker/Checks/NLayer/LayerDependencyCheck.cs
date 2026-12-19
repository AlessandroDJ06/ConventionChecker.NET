using System.Reflection;
using KdG.ConventionChecker.Model;

namespace KdG.ConventionChecker.Checks.NLayer;

public class LayerDependencyCheck : ICheck
{
    private const string Rule = "LayerDependency";
    public string Name { get; } = "Layer reference check";

    private static readonly Dictionary<string, List<string>> AllowedReferences = new()
    {
        ["UI"]         = [".BL", ".BL.Domain", ".DAL"],
        [".BL"]        = [".DAL", ".BL.Domain"],
        [".DAL"]       = [".BL.Domain"],
        [".BL.Domain"] = []
    };

    public IEnumerable<Finding> Run(IReadOnlyList<Type> types)
    {
        var findings = new List<Finding>();

        foreach (Assembly assembly in types.Select(t => t.Assembly).Distinct())
        {
            string? layer = LayerOf(assembly.GetName().Name!);
            if (layer == null) continue;

            findings.AddRange(CheckLayerDependencies(assembly, layer));
        }

        return findings;
    }

    private static List<Finding> CheckLayerDependencies(Assembly assembly, string layer)
    {
        var findings = new List<Finding>();

        if (!AllowedReferences.TryGetValue(layer, out var allowed)) return findings;

        string myName = assembly.GetName().Name!;

        foreach (AssemblyName reference in assembly.GetReferencedAssemblies())
        {
            string? referencedLayer = LayerOf(reference.Name!);

            if (referencedLayer == null) continue;
            if (referencedLayer == layer) continue;
            if (allowed.Contains(referencedLayer)) continue;

            string allowedText = allowed.Count == 0 ? "nothing" : string.Join(", ", allowed);

            findings.Add(new Finding(Rule, Severity.Error, $"{myName} -> {reference.Name}",
                $"'{myName}' ({layer}) references '{reference.Name}' ({referencedLayer}). This layer may only reference: {allowedText}."));
        }

        return findings;
    }

    private static string? LayerOf(string assemblyName)
    {
        if (CheckHelpers.UiSuffixes.Any(s => assemblyName.EndsWith(s, StringComparison.Ordinal))) return "UI";
        if (assemblyName.EndsWith(".BL.Domain", StringComparison.Ordinal)) return ".BL.Domain";
        if (assemblyName.EndsWith(".BL", StringComparison.Ordinal)) return ".BL";
        if (assemblyName.EndsWith(".DAL", StringComparison.Ordinal)) return ".DAL";

        return null;
    }
}