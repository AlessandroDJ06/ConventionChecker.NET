using System.Reflection;
using KdG.ConventionChecker.Model;
using Microsoft.AspNetCore.Mvc;

namespace KdG.ConventionChecker.Checks.Web;

public class ApiControllerCheck : ICheck
{
    private const string Rule = "ApiController";
    private const string ApiPrefix = "api/";
    public string Name { get; } = "API controllers: [ApiController], api/ route and plural resource name";

    public IEnumerable<Finding> Run(IReadOnlyList<Type> types)
    {
        var findings = new List<Finding>();

        foreach (var t in types)
        {
            if (CheckHelpers.IsCompilerGenerated(t)) continue;
            if (!CheckHelpers.IsApiController(t)) continue;

            if (!t.IsDefined(typeof(ApiControllerAttribute), true))
                findings.Add(CreateFindingMissingApiController(t));

            findings.AddRange(CheckRoute(t));
        }

        return findings;
    }

    private List<Finding> CheckRoute(Type t)
    {
        var findings = new List<Finding>();
        var template = t.GetCustomAttributes<RouteAttribute>().FirstOrDefault()?.Template;

        if (template is null || !template.StartsWith(ApiPrefix, StringComparison.OrdinalIgnoreCase))
        {
            findings.Add(CreateFindingMissingRouteAttribute(t));
            return findings;
        }

        var resource = ResourceName(t, template);
        if (IsPlural(resource)) return findings;

        findings.Add(CreateFindingNoPluralName(t, resource));
        return findings;
    }

    private static string ResourceName(Type t, string template)
    {
        var segment = template[ApiPrefix.Length..].Split('/')[0];
        if (!segment.Equals("[controller]", StringComparison.OrdinalIgnoreCase)) return segment;

        return t.Name.EndsWith("Controller", StringComparison.Ordinal)
            ? t.Name[..^"Controller".Length]
            : t.Name;
    }

    private static bool IsPlural(string name) =>
        name.EndsWith("s", StringComparison.OrdinalIgnoreCase);

    private Finding CreateFindingMissingApiController(Type t)
    {
        return new Finding(Rule, Severity.Warning, t.FullName, $"API controller '{t.Name}' is missing [ApiController]");
    }

    private Finding CreateFindingMissingRouteAttribute(Type t)
    {
        return new Finding(Rule, Severity.Warning, t.FullName, $"API controller '{t.Name}' should have a [Route(\"api/...\")]");
    }

    private Finding CreateFindingNoPluralName(Type t, string resourceName)
    {
        return new Finding(Rule, Severity.Info, t.FullName, $"route resource '{resourceName}' should be plural");
    }
}