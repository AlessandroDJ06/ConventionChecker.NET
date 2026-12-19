using System.Reflection;
using KdG.ConventionChecker.Model;

namespace KdG.ConventionChecker.Checks.Fundamentals;

public class CSharpNamingCheck : ICheck
{
    private const string Rule = "CSharpNaming";
    private const BindingFlags AllDeclared =
        BindingFlags.Public | BindingFlags.NonPublic |
        BindingFlags.Instance | BindingFlags.Static |
        BindingFlags.DeclaredOnly;

    public string Name { get; } = "C# naming conventions";

    public IEnumerable<Finding> Run(IReadOnlyList<Type> types)
    {
        var findings = new List<Finding>();
        foreach (var t in types)
        {
            if (CheckHelpers.IsCompilerGenerated(t)) continue;
            findings.AddRange(CheckType(t));
            findings.AddRange(CheckMethods(t));
            findings.AddRange(CheckProperties(t));
            findings.AddRange(CheckPrivateFields(t));
            findings.AddRange(CheckParameters(t));
        }
        return findings;
    }

    private IEnumerable<Finding> CheckType(Type t)
    {
        var findings = new List<Finding>();
        var name = CheckHelpers.StripGenericSuffix(t.Name);
        if (NamingRules.IsPascalCase(name)) return findings;
        findings.Add(new Finding(Rule, Severity.Warning, t.FullName, $"type '{name}' should be PascalCase"));
        return findings;
    }

    private IEnumerable<Finding> CheckMethods(Type t)
    {
        var findings = new List<Finding>();
        var methods = t.GetMethods(AllDeclared)
            .Where(m => !m.IsSpecialName && !CheckHelpers.IsCompilerGenerated(m));

        foreach (var method in methods)
        {
            var name = CheckHelpers.StripGenericSuffix(method.Name);
            if (NamingRules.IsPascalCase(name)) continue;
            findings.Add(new Finding(
                Rule,
                Severity.Warning,
                $"{t.FullName}.{method.Name}",
                $"method '{method.Name}' should be PascalCase"));
        }
        return findings;
    }

    private IEnumerable<Finding> CheckProperties(Type t)
    {
        var findings = new List<Finding>();
        PropertyInfo[] properties = t.GetProperties(AllDeclared);

        foreach (var property in properties)
        {
            if (NamingRules.IsPascalCase(property.Name)) continue;
            findings.Add(new Finding(
                Rule,
                Severity.Warning,
                $"{t.FullName}.{property.Name}",
                $"property '{property.Name}' should be PascalCase"));
        }
        return findings;
    }

    private List<Finding> CheckPrivateFields(Type t)
    {
        var findings = new List<Finding>();
        FieldInfo[] fields = t.GetFields(
            BindingFlags.NonPublic | BindingFlags.Instance |
            BindingFlags.Static | BindingFlags.DeclaredOnly);

        foreach (var field in fields)
        {
            if (!field.IsPrivate) continue;
            if (field.IsLiteral) continue;
            if (CheckHelpers.IsCompilerGenerated(field)) continue;
            if (NamingRules.IsCamelCaseWithUnderscorePattern(field.Name)) continue;

            findings.Add(new Finding(
                Rule,
                Severity.Warning,
                $"{t.FullName}.{field.Name}",
                $"field '{field.Name}' should be camelCase (optionally prefixed with '_')"));
        }
        return findings;
    }

    private IEnumerable<Finding> CheckParameters(Type t)
    {
        var findings = new List<Finding>();
        var methods = t.GetMethods(AllDeclared)
            .Where(m => !m.IsSpecialName && !CheckHelpers.IsCompilerGenerated(m))
            .Cast<MethodBase>();
        var constructors = t.GetConstructors(AllDeclared)
            .Where(c => !CheckHelpers.IsCompilerGenerated(c));

        foreach (var method in methods.Concat(constructors))
        {
            findings.AddRange(CheckParametersOf(t, method));
        }
        return findings;
    }

    private IEnumerable<Finding> CheckParametersOf(Type t, MethodBase method)
    {
        var findings = new List<Finding>();
        foreach (var parameter in method.GetParameters())
        {
            if (parameter.Name is null) continue;
            if (NamingRules.IsCamelCase(parameter.Name)) continue;

            findings.Add(new Finding(
                Rule,
                Severity.Warning,
                $"{t.FullName}.{method.Name}.{parameter.Name}",
                $"parameter '{parameter.Name}' in method '{method.Name}' should be camelCase"));
        }
        return findings;
    }
}