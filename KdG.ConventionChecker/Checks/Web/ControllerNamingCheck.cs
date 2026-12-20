using KdG.ConventionChecker.Model;
using Microsoft.AspNetCore.Mvc;

namespace KdG.ConventionChecker.Checks.Web;

public class ControllerNamingCheck : ICheck
{
    private const string Rule = "ControllerNaming";
    public string Name { get; } = "Controller classes end with 'Controller'";

    public IEnumerable<Finding> Run(IReadOnlyList<Type> types)
    {
        var findings = new List<Finding>();

        foreach (var t in types)
        {
            if (CheckHelpers.IsCompilerGenerated(t)) continue;
            if (!CheckHelpers.IsController(t)) continue;
            if (t.Name.EndsWith("Controller", StringComparison.Ordinal)) continue;

            findings.Add(new Finding(
                Rule,
                Severity.Warning,
                t.FullName,
                $"controller '{t.Name}' should end with 'Controller' (rename to '{t.Name}Controller')"));
        }
        
        return findings;
    }
}