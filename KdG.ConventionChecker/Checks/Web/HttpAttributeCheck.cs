using System.Reflection;
using KdG.ConventionChecker.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;

namespace KdG.ConventionChecker.Checks.Web;

public class HttpAttributeCheck : ICheck
{
    private const string Rule = "HttpAttribute";
    public string Name { get; } = "API controller actions have an HTTP method attribute";

    public IEnumerable<Finding> Run(IReadOnlyList<Type> types)
    {
        var findings = new List<Finding>();

        foreach (var t in types)
        {
            if (CheckHelpers.IsCompilerGenerated(t)) continue;
            if (!CheckHelpers.IsApiController(t)) continue;
            findings.AddRange(CheckActions(t));
        }
        return findings;
    }

    private List<Finding> CheckActions(Type t)
    {
        var findings = new List<Finding>();
        foreach (var method in t.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
        {
            if (method.IsSpecialName) continue;
            if (method.IsDefined(typeof(NonActionAttribute), true)) continue;
            if (method.IsDefined(typeof(HttpMethodAttribute), true)) continue;

            findings.Add(new Finding(
                Rule,
                Severity.Warning,
                $"{t.FullName}.{method.Name}",
                $"action '{method.Name}' in '{t.Name}' has no HTTP method attribute ([HttpGet], [HttpPost], [HttpPut] or [HttpDelete]); if it is not an action, make it private or mark it [NonAction]"));
        }
        return findings;
    }
}