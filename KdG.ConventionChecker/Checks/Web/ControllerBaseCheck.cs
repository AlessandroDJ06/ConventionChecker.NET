using KdG.ConventionChecker.Model;
using Microsoft.AspNetCore.Mvc;

namespace KdG.ConventionChecker.Checks.Web;

public class ControllerBaseCheck : ICheck
{
    private const string Rule = "ControllerBase";
    public string Name { get; } = "API controllers inherit from ControllerBase";

    public IEnumerable<Finding> Run(IReadOnlyList<Type> types)
    {
        var findings = new List<Finding>();

        foreach (var t in types)
        {
            if(CheckHelpers.IsCompilerGenerated(t)) continue;
            if (!CheckHelpers.IsController(t)) continue;
            if(!t.IsDefined(typeof(ApiControllerAttribute), true)) continue;
            if(!typeof(Controller).IsAssignableFrom(t)) continue;
            findings.Add(new Finding(
                Rule,
                Severity.Warning, 
                t.FullName,
                $"API controller '{t.Name}' should inherit from ControllerBase instead of Controller"
                ));
            
        }
        return findings;
    }
}