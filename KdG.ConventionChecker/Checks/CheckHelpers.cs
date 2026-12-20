using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Mvc;

namespace KdG.ConventionChecker.Checks;

public class CheckHelpers
{
    public static readonly string[] UiSuffixes = [".UI.CA", ".UI.WF", ".UI.WPF", ".UI.Web"];

    public static bool InNamespace(Type t, string suffix)
    {
        return t.Namespace?.EndsWith(suffix) == true;
    }
    
    public static bool IsRegularClass(Type type)
    {
        if (!type.IsClass) return false;
        if (type.Name.StartsWith('<')) return false; 
        if (type.IsAbstract && type.IsSealed) return false;  
        if (type.IsNested) return false;

        return true;
    }
    
    public static string StripGenericSuffix(string name)
    {
        var tickIndex = name.IndexOf('`');
        return tickIndex < 0 ? name : name[..tickIndex];
    }

    public static bool IsCompilerGenerated(MemberInfo member)
    {
        return member.IsDefined(typeof(CompilerGeneratedAttribute), false);
    }

    public static bool IsController(Type t)
    {
        return !t.IsAbstract && typeof(ControllerBase).IsAssignableFrom(t);
    }
    
    public static bool IsApiController(Type t) =>
        IsController(t) && !typeof(Controller).IsAssignableFrom(t);
        
}