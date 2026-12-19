using System.Reflection;
using KdG.ConventionChecker.Model;

namespace KdG.ConventionChecker.Checks.Fundamentals;

public class PublicFieldCheck : ICheck
{
    private const string Rule = "PublicFields";
    public string Name { get; } = "Public Fields in all classes";
    
    
    public IEnumerable<Finding> Run(IReadOnlyList<Type> types)
    {
        var findings = new List<Finding>();
        
        foreach (var t in types)
        {
            if (!CheckHelpers.IsRegularClass(t)) continue;
            findings.AddRange(CheckClassForPublicFields(t));
        }

        return findings;
    }

    private List<Finding> CheckClassForPublicFields(Type t)
    {
        var findings = new List<Finding>();
        FieldInfo[] fields = t.GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
        
        foreach (var field in fields)
        {
            findings.Add(
                new Finding(
                    Rule,
                    Severity.Error,
                    $"{t.FullName} {field.Name}",
                    $"field '{field.Name}' is declared public. Consider using private or auto property")
            );
        }
        
        return findings;
    }
}