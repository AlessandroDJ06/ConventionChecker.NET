namespace KdG.ConventionChecker.Checks;

public class CheckHelpers
{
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
}