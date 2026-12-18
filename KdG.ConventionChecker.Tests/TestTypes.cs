namespace KdG.ConventionChecker.Tests;

public static class TestTypes
{
    public static List<Type> FromNamespace(string ns)
    {
        return typeof(TestTypes).Assembly
            .GetTypes()
            .Where(t => t.Namespace == ns)
            .ToList();
    }
}