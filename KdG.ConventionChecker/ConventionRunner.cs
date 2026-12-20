using KdG.ConventionChecker.Checks;
using KdG.ConventionChecker.Checks.EF;
using KdG.ConventionChecker.Checks.Fundamentals;
using KdG.ConventionChecker.Checks.NLayer;
using KdG.ConventionChecker.Checks.Validation;
using KdG.ConventionChecker.Checks.Web;
using KdG.ConventionChecker.Model;
using KdG.ConventionChecker.Reporting;
using Microsoft.EntityFrameworkCore;

namespace KdG.ConventionChecker;

public class ConventionRunner
{
    private readonly IReadOnlyList<ICheck> _checks;
    private readonly IReadOnlyList<IModelCheck> _modelChecks;

    public ConventionRunner(IReadOnlyList<ICheck> checks, IReadOnlyList<IModelCheck>? modelChecks = null)
    {
        _checks = checks;
        _modelChecks = modelChecks ?? [];
    }

    public static ConventionRunner WithDefaultChecks()
    {
        return new(CodeChecks());
    }

    public static ConventionRunner WithCodeChecks()
    {
        return new(CodeChecks());
    }

    public static ConventionRunner WithAllChecks()
    {
        return new(CodeChecks(), EfChecks());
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
        new ValidationAttributeCheck(),
        new ControllerNamingCheck(),
        new ControllerBaseCheck(),
        new ApiControllerCheck(),
        new HttpAttributeCheck(),
        new DeferredExecutionCheck()
    ];

    private static List<IModelCheck> EfChecks() =>
    [
        new ModelRestrictionCheck(),
        new DeleteBehaviorCheck(),
        new DomainPollutionCheck(),
        new ForeignKeyPropertyCheck(),
        new RelationshipCheck(),
        new DbSetCheck()
    ];

    public List<Finding> Run(IReadOnlyList<Type> types, DbContext? context = null)
    {
        var findings = new List<Finding>();
        foreach (ICheck check in _checks)
        {
            findings.AddRange(check.Run(types));
        }

        if (context is null) return findings;

        foreach (IModelCheck check in _modelChecks)
        {
            findings.AddRange(check.Run(types, context));
        }
        return findings;
    }

    public CheckReport RunAndReport(IReadOnlyList<Type> types, string path, bool openInBrowser = false, DbContext? context = null)
    {
        var report = new CheckReport(Run(types, context));
        new HtmlReportWriter().WriteToFile(report, path);
        if (openInBrowser) ReportOpener.Open(path);
        return report;
    }

    public static IReadOnlyList<Type> Solution(params string[] exclude)
    {
        return SolutionLoader.LoadTypes(exclude);
    }
        
}