using KdG.ConventionChecker.Checks;
using KdG.ConventionChecker.Checks.Fundamentals;
using KdG.ConventionChecker.Checks.NLayer;
using KdG.ConventionChecker.Checks.Validation;
using KdG.ConventionChecker.Model;
using KdG.ConventionChecker.Reporting;

namespace KdG.ConventionChecker;

public class ConventionRunner
{
    private readonly IReadOnlyList<ICheck> _checks;

    public ConventionRunner(IReadOnlyList<ICheck> checks)
    {
        _checks = checks;
    }

    public static ConventionRunner WithDefaultChecks()
    {
        return new(CodeChecks());  
    }

    public static ConventionRunner WithCodeChecks()
    {
        return new(CodeChecks());
    } 

    private static List<ICheck> CodeChecks() =>
    [
        new NamingCheck(),
        new CrudPrefixCheck(),
        new NamespaceCheck(),
        new LooseCouplingCheck(),
        new LayerDependencyCheck(),
        new PublicFieldCheck(),
        new CSharpNamingCheck(),
        new ValidationAttributeCheck()
    ];

    public List<Finding> Run(IReadOnlyList<Type> types)
    {
        var findings = new List<Finding>();
        foreach (ICheck check in _checks)
        {
            findings.AddRange(check.Run(types));
        }
        return findings;
    }

    public CheckReport RunAndReport(IReadOnlyList<Type> types, string path, bool openInBrowser = false)
    {
        var report = new CheckReport(Run(types));
        new HtmlReportWriter().WriteToFile(report, path);
        if (openInBrowser) ReportOpener.Open(path);
        return report;
    }
}