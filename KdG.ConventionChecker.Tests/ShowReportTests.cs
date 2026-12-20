using KdG.ConventionChecker.Checks;
using KdG.ConventionChecker.Checks.EF;
using KdG.ConventionChecker.Checks.Fundamentals;
using KdG.ConventionChecker.Checks.NLayer;
using KdG.ConventionChecker.Checks.Validation;
using KdG.ConventionChecker.Checks.Web;
using KdG.ConventionChecker.Model;
using KdG.ConventionChecker.Reporting;
using KdG.ConventionChecker.Tests.Fixtures.EfCore.Relationship.AutomaticManyToMany;
using KdG.ConventionChecker.Tests.Fixtures.EfCore.Relationship.MissingNavigation;
using KdG.ConventionChecker.Tests.Fixtures.EfCore.Relationship.OneToOne;
using KdG.ConventionChecker.Tests.Fixtures.EfCore.Relationship.SingleKeyJoinModel;
using Microsoft.EntityFrameworkCore;
using ModelRestrictionBadContext = KdG.ConventionChecker.Tests.Fixtures.EfCore.ModelRestriction.Bad.BadContext;
using DeleteBehaviorBadContext = KdG.ConventionChecker.Tests.Fixtures.EfCore.DeleteBehavior.Bad.BadContext;
using DbSetBadContext = KdG.ConventionChecker.Tests.Fixtures.EfCore.MissingDbSet.Bad.BadContext;
using DomainPollutionBadContext = KdG.ConventionChecker.Tests.Fixtures.EfCore.DomainPollution.Bad.BadContext;
using ForeignKeyPropertyBadContext = KdG.ConventionChecker.Tests.Fixtures.EfCore.ForeignKeyProperty.Bad.BadContext;

namespace KdG.ConventionChecker.Tests;

public class ShowReportTests
{
    private const string FakeBlAssembly = "Calculator.BL";

    private static List<Type> Types(params string[] namespaces)
    {
        return namespaces.SelectMany(TestTypes.FromNamespace).ToList();
    }

    private static List<Type> BadLayerTypes()
    {
        return
        [
            typeof(BadDalUi.DAL.Repo),
            typeof(BadDalBl.DAL.Repo),
            typeof(BadBlUi.BL.Manager)
        ];
    }
    
    
    
    [Fact]
    public void ShowReport()
    {
        var types = Types(
            "Fixtures.NLayer.CrudPrefix.Bad.BL",
            "Fixtures.NLayer.Namespace.Bad.Wrong",
            "Fixtures.NLayer.Naming.Good.DAL",
            "Fixtures.NLayer.LooseCoupling.Bad.DAL",
            "Fixtures.NLayer.LooseCoupling.Bad.BL",
            "Fixtures.NLayer.LooseCoupling.Bad.UI.CA",
            "KdG.ConventionChecker.Tests.Fixtures.Fundamentals.PublicFields.Bad",
            "KdG.ConventionChecker.Tests.Fixtures.Fundamentals.PublicFields.Good",
            "KdG.ConventionChecker.Tests.Fixtures.Fundamentals.CSharpNaming.Bad",
            "KdG.ConventionChecker.Tests.Fixtures.Validation.Bad",
            "KdG.ConventionChecker.Tests.Fixtures.Web.ControllerNaming.Bad",
            "KdG.ConventionChecker.Tests.Fixtures.Web.ControllerBaseInheritance.Bad",
            "KdG.ConventionChecker.Tests.Fixtures.Web.ApiControllerRules.Bad",
            "KdG.ConventionChecker.Tests.Fixtures.Web.HttpAttributeRules.Bad");
        types.AddRange(BadLayerTypes());
        types.Add(typeof(BadDomainDal.BL.Domain.Item));

        var runner = new ConventionRunner(new List<ICheck>
        {
            new NamingCheck(),
            new CrudPrefixCheck(),
            new NamespaceCheck(_ => FakeBlAssembly),
            new LooseCouplingCheck(),
            new LayerDependencyCheck(),
            new PublicFieldCheck(),
            new CSharpNamingCheck(),
            new ValidationAttributeCheck(),
            new ControllerNamingCheck(),
            new ControllerBaseCheck(),
            new ApiControllerCheck(),
            new HttpAttributeCheck()
        });

        string path = Path.Combine(Path.GetTempPath(), "convention-report.html");

        runner.RunAndReport(types, path, openInBrowser: true);
    }
    
    [Fact]
    public void ShowEfReport()
    {
        using var modelRestrictionContext = new ModelRestrictionBadContext();
        using var deleteBehaviorContext = new DeleteBehaviorBadContext();
        using var dbSetContext = new DbSetBadContext();
        using var domainPollutionContext = new DomainPollutionBadContext();
        using var foreignKeyPropertyContext = new ForeignKeyPropertyBadContext();
        using var missingNavigationContext = new MissingNavigationContext();
        using var automaticManyToManyContext = new AutomaticManyToManyContext();
        using var oneToOneContext = new OneToOneContext();
        using var singleKeyJoinModelContext = new SingleKeyJoinModelContext();
        
        var findings = new List<Finding>();
        findings.AddRange(RunModelCheck(new ModelRestrictionCheck(), modelRestrictionContext));
        findings.AddRange(RunModelCheck(new DeleteBehaviorCheck(), deleteBehaviorContext));
        findings.AddRange(RunModelCheck(new DbSetCheck(), dbSetContext));
        findings.AddRange(RunModelCheck(new DomainPollutionCheck(), domainPollutionContext));
        findings.AddRange(RunModelCheck(new ForeignKeyPropertyCheck(), foreignKeyPropertyContext));
        findings.AddRange(RunModelCheck(new RelationshipCheck(), missingNavigationContext));
        findings.AddRange(RunModelCheck(new RelationshipCheck(), automaticManyToManyContext));
        findings.AddRange(RunModelCheck(new RelationshipCheck(), oneToOneContext));
        findings.AddRange(RunModelCheck(new RelationshipCheck(), singleKeyJoinModelContext));
        

        WriteAndOpenReport(findings, "convention-report-ef.html");
    }

    private static List<Finding> RunModelCheck(IModelCheck check, DbContext context)
    {
        var runner = new ConventionRunner(new List<ICheck>(), new List<IModelCheck> { check });
        return runner.Run([], context);
    }

    private static void WriteAndOpenReport(List<Finding> findings, string fileName)
    {
        string path = Path.Combine(Path.GetTempPath(), fileName);
        new HtmlReportWriter().WriteToFile(new CheckReport(findings), path);
        ReportOpener.Open(path);
    }
}