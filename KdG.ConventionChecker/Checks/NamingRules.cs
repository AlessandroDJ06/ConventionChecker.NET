using System.Text.RegularExpressions;

namespace KdG.ConventionChecker.Checks;

public class NamingRules
{
    public static bool IsPascalCase(string name)
    {
        Regex regex = new Regex("^[A-Z][a-zA-Z0-9]*$");
        return regex.IsMatch(name);
    }

    public static bool IsCamelCase(string name)
    {
        Regex regex = new Regex("^[a-z][a-zA-Z0-9]*$");
        return regex.IsMatch(name);
    }

    public static bool IsCamelCaseWithUnderscorePattern(string name)
    {
        Regex regex = new Regex("^_?[a-z][a-zA-Z0-9]*$");
        return regex.IsMatch(name);
    }
}