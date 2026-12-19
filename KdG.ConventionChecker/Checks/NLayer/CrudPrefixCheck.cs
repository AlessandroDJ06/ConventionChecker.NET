using System.Reflection;
using KdG.ConventionChecker.Model;

namespace KdG.ConventionChecker.Checks.NLayer;

public class CrudPrefixCheck : ICheck
{
    private const string Rule = "CrudPrefix";

    public string Name { get; } = "CRUD method prefixes (BL/DAL)";
    
    private readonly List<string> _bl = ["Add", "Get", "Change", "Remove"];
    private readonly List<string> _dal = ["Create", "Read", "Update", "Delete"];

    public IEnumerable<Finding> Run(IReadOnlyList<Type> types)
    {
        var findings = new List<Finding>();

        foreach (var t in types)
        {
            if (!CheckHelpers.IsRegularClass(t)) continue;
            
            if (CheckHelpers.InNamespace(t, ".BL") && t.Name.EndsWith("Manager", StringComparison.Ordinal))
                findings.AddRange(CheckCrudMethods(t, "BL", _bl, _dal));
            else if (CheckHelpers.InNamespace(t, ".DAL") && t.Name.EndsWith("Repository", StringComparison.Ordinal))
                findings.AddRange(CheckCrudMethods(t, "DAL", _dal, _bl));
        }

        return findings;
    }
    
    private static bool HasPrefix(string name, string prefix)
    {
        return name.StartsWith(prefix, StringComparison.Ordinal)
               && (name.Length == prefix.Length || char.IsUpper(name[prefix.Length]));
    }

    private static List<Finding> CheckCrudMethods(
        Type t, string layer, List<string> correctMethodPrefixesList,
        List<string> wrongPrefixesList)
    {
        var findings = new List<Finding>();

        var flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly;
        var methods = t.GetMethods(flags).Where(m => !m.IsSpecialName);

        foreach (var method in methods)
        {
            string location = $"{t.FullName!}.{method.Name}";
            bool currentMethodFlaggedByCheck = false;

            for (int i = 0; i < correctMethodPrefixesList.Count; i++)
            {
                if (HasPrefix(method.Name,wrongPrefixesList[i]))
                {
                    findings.Add(
                        new Finding(Rule, Severity.Error, location,
                            $"'{method.Name}' has the wrong CRUD prefix for the {layer} layer. It needs to be '{correctMethodPrefixesList[i]}'."));
                    currentMethodFlaggedByCheck = true;
                    break;
                }

                if (HasPrefix(method.Name,correctMethodPrefixesList[i]))
                {
                    currentMethodFlaggedByCheck = true;
                    break;
                }
            }

            if (!currentMethodFlaggedByCheck)
            {
                findings.Add(new Finding(Rule, Severity.Warning, location,
                    $"'{method.Name}' appears to have no CRUD prefix. (if it is a helper method you can ignore this warning)"));
            }
        }

        return findings;
    }
}