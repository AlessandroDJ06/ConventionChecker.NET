using System.Reflection;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace KdG.ConventionChecker;

internal static class SolutionLoader
{
    private static readonly string[] DefaultExclude = ["KdG.ConventionChecker"];

    public static IReadOnlyList<Type> LoadTypes(string[] exclude)
    {
        var solutionFile = FindSolutionFile()
            ?? throw new InvalidOperationException(
                $"No .sln or .slnx found above '{AppContext.BaseDirectory}'. " +
                "Solution() only works on a development machine.");

        var skip = DefaultExclude.Concat(exclude).ToList();
        var assemblies = new List<Assembly>();

        foreach (var projectPath in ReadProjectPaths(solutionFile))
        {
            var name = Path.GetFileNameWithoutExtension(projectPath);

            if (IsExcluded(name, skip)) continue;

            var assembly = LoadAssembly(name, projectPath);
            if (assembly is null)
            {
                Console.WriteLine($"[ConventionChecker] No built DLL for '{name}', skipped. Build the solution first.");
                continue;
            }
            assemblies.Add(assembly);
        }

        Console.WriteLine("[ConventionChecker] Checking: " +
                          string.Join(", ", assemblies.Select(a => a.GetName().Name)));

        return assemblies
            .DistinctBy(a => a.FullName)
            .SelectMany(SafeGetTypes)
            .ToList();
    }

    private static bool IsExcluded(string name, List<string> skip) =>
        name.EndsWith("Tests", StringComparison.OrdinalIgnoreCase)
        || name.EndsWith("Test", StringComparison.OrdinalIgnoreCase)
        || skip.Any(s => name.Equals(s, StringComparison.OrdinalIgnoreCase));

    private static string? FindSolutionFile()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            var file = dir.GetFiles("*.sln").Concat(dir.GetFiles("*.slnx")).FirstOrDefault();
            if (file is not null) return file.FullName;
            dir = dir.Parent;
        }
        return null;
    }

    private static IEnumerable<string> ReadProjectPaths(string solutionFile)
    {
        var solutionDir = Path.GetDirectoryName(solutionFile)!;

        IEnumerable<string?> relative = solutionFile.EndsWith(".slnx", StringComparison.OrdinalIgnoreCase)
            ? XDocument.Load(solutionFile).Descendants("Project")
                .Select(p => (string?)p.Attribute("Path"))
                .Where(p => p is not null)!
            : Regex.Matches(File.ReadAllText(solutionFile),
                    "Project\\(\"\\{[^}]+\\}\"\\)\\s*=\\s*\"[^\"]*\",\\s*\"([^\"]+\\.csproj)\"")
                .Select(m => m.Groups[1].Value);

        return relative
            .Where(p => p.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase))
            .Select(p => Path.GetFullPath(Path.Combine(solutionDir, p.Replace('\\', Path.DirectorySeparatorChar))));
    }

    private static Assembly? LoadAssembly(string name, string projectPath)
    {
        var loaded = AppDomain.CurrentDomain.GetAssemblies()
            .FirstOrDefault(a => a.GetName().Name == name);
        if (loaded is not null) return loaded;
        try { return Assembly.Load(new AssemblyName(name)); }
        catch (FileNotFoundException) { }
        var bin = Path.Combine(Path.GetDirectoryName(projectPath)!, "bin");
        if (!Directory.Exists(bin)) return null;

        var dll = Directory.GetFiles(bin, $"{name}.dll", SearchOption.AllDirectories)
            .OrderByDescending(File.GetLastWriteTimeUtc)
            .FirstOrDefault();

        return dll is null ? null : Assembly.LoadFrom(dll);
    }

    private static IEnumerable<Type> SafeGetTypes(Assembly assembly)
    {
        try { return assembly.GetTypes(); }
        catch (ReflectionTypeLoadException ex) { return ex.Types.Where(t => t is not null)!; }
    }
}