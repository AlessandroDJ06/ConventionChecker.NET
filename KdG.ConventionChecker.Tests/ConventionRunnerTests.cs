using KdG.ConventionChecker.Checks;
using KdG.ConventionChecker.Checks.EF;
using KdG.ConventionChecker.Checks.Fundamentals;
using KdG.ConventionChecker.Checks.NLayer;
using KdG.ConventionChecker.Checks.Validation;
using KdG.ConventionChecker.Model;
using KdG.ConventionChecker.Tests.Fixtures.EfCore.ModelRestriction.Bad;

namespace KdG.ConventionChecker.Tests;

public class ConventionRunnerTests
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

    private static List<Type> GoodLayerTypes()
    {
        return
        [
            typeof(Good.BL.Domain.Item),
            typeof(Good.DAL.Repo),
            typeof(Good.BL.Manager),
            typeof(Good.UI.CA.Screen)
        ];
    }

    [Fact]
    public void RunAndReport_WritesHtmlFile_AndReturnsReport()
    {
        var types = TestTypes.FromNamespace("Fixtures.NLayer.Naming.Bad.BL");
        string path = Path.Combine(Path.GetTempPath(), $"report-{Guid.NewGuid()}.html");

        try
        {
            var report = ConventionRunner.WithDefaultChecks().RunAndReport(types, path);
            Assert.True(File.Exists(path));
            Assert.Equal(1, report.ErrorCount);
            Assert.Equal(1, report.WarningCount);
            Assert.Contains("UserRepository", File.ReadAllText(path));
        }
        finally
        {
            if (File.Exists(path)) File.Delete(path);
        }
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
            "KdG.ConventionChecker.Tests.Fixtures.Validation.Bad");
        types.AddRange(BadLayerTypes());
        types.Add(typeof(BadDomainDal.BL.Domain.Item));

        var runner = new ConventionRunner(
            new List<ICheck>
            {
                new NamingCheck(),
                new CrudPrefixCheck(),
                new NamespaceCheck(_ => FakeBlAssembly),
                new LooseCouplingCheck(),
                new LayerDependencyCheck(),
                new PublicFieldCheck(),
                new CSharpNamingCheck(),
                new ValidationAttributeCheck()
            },
            new List<IModelCheck>
            {
                new ModelRestrictionCheck()
            });

        using var context = new BadContext();

        string path = Path.Combine(Path.GetTempPath(), "convention-report.html");

        runner.RunAndReport(types, path, openInBrowser: true, context: context);
    }

    [Fact]
    public void Run_WithDefaultChecks_CombinesFindingsOfAllChecks()
    {
        var types = TestTypes.FromNamespace("Fixtures.NLayer.CrudPrefix.Bad.BL");

        var findings = ConventionRunner.WithDefaultChecks().Run(types);

        Assert.Contains(findings, f => f.Rule == "Naming");
        Assert.Contains(findings, f => f.Rule == "CrudPrefix");
        Assert.Equal(4, findings.Count);
    }

    [Fact]
    public void Run_WithDefaultChecks_DoesNotReportNamespaceFindingsForTestAssembly()
    {
        var types = TestTypes.FromNamespace("Fixtures.NLayer.Namespace.Bad.Wrong");

        var findings = ConventionRunner.WithDefaultChecks().Run(types);

        Assert.DoesNotContain(findings, f => f.Rule == "Namespace");
    }

    [Fact]
    public void Run_WithDefaultChecks_DoesNotReportLayerDependencyForTestAssembly()
    {
        var types = TestTypes.FromNamespace("Fixtures.NLayer.CrudPrefix.Bad.BL");

        var findings = ConventionRunner.WithDefaultChecks().Run(types);

        Assert.DoesNotContain(findings, f => f.Rule == "LayerDependency");
    }

    [Fact]
    public void Run_WithDefaultChecks_IncludesLooseCouplingCheck()
    {
        var types = Types(
            "Fixtures.NLayer.LooseCoupling.Bad.DAL",
            "Fixtures.NLayer.LooseCoupling.Bad.BL",
            "Fixtures.NLayer.LooseCoupling.Bad.UI.CA");

        var findings = ConventionRunner.WithDefaultChecks().Run(types);

        Assert.Equal(2, findings.Count(f => f.Rule == "LooseCoupling"));
        Assert.All(
            findings.Where(f => f.Rule == "LooseCoupling"),
            f => Assert.Equal(Severity.Error, f.Severity));
    }

    [Fact]
    public void Run_WithDefaultChecks_IncludesLayerDependencyCheck()
    {
        var types = BadLayerTypes();

        var findings = ConventionRunner.WithDefaultChecks().Run(types);

        Assert.Equal(3, findings.Count(f => f.Rule == "LayerDependency"));
        Assert.All(
            findings.Where(f => f.Rule == "LayerDependency"),
            f => Assert.Equal(Severity.Error, f.Severity));
    }

    [Fact]
    public void Run_WithDefaultChecks_GoodLooseCouplingTypes_ReportNothing()
    {
        var types = Types(
            "Fixtures.NLayer.LooseCoupling.Good.DAL",
            "Fixtures.NLayer.LooseCoupling.Good.BL",
            "Fixtures.NLayer.LooseCoupling.Good.UI.CA");

        var findings = ConventionRunner.WithDefaultChecks().Run(types);

        Assert.Empty(findings);
    }

    [Fact]
    public void Run_WithSingleCheck_OnlyRunsThatCheck()
    {
        var types = TestTypes.FromNamespace("Fixtures.NLayer.CrudPrefix.Bad.BL");
        var runner = new ConventionRunner(new List<ICheck> { new CrudPrefixCheck() });

        var findings = runner.Run(types);

        Assert.All(findings, f => Assert.Equal("CrudPrefix", f.Rule));
        Assert.Equal(2, findings.Count);
    }

    [Fact]
    public void Run_WithLooseCouplingCheckOnly_ReportsOnlyLooseCoupling()
    {
        var types = Types(
            "Fixtures.NLayer.LooseCoupling.Bad.DAL",
            "Fixtures.NLayer.LooseCoupling.Bad.BL",
            "Fixtures.NLayer.LooseCoupling.Bad.UI.CA");
        var runner = new ConventionRunner(new List<ICheck> { new LooseCouplingCheck() });

        var findings = runner.Run(types);

        Assert.Equal(2, findings.Count);
        Assert.All(findings, f => Assert.Equal("LooseCoupling", f.Rule));
        Assert.Contains(findings, f => f.Location.Contains("Bad.BL.UserManager"));
        Assert.Contains(findings, f => f.Location.Contains("Bad.UI.CA.ConsoleUi"));
    }

    [Fact]
    public void Run_WithLayerDependencyCheckOnly_ReportsOnlyLayerDependency()
    {
        var types = BadLayerTypes();
        var runner = new ConventionRunner(new List<ICheck> { new LayerDependencyCheck() });

        var findings = runner.Run(types);

        Assert.Equal(3, findings.Count);
        Assert.All(findings, f => Assert.Equal("LayerDependency", f.Rule));
        Assert.Contains(findings, f => f.Location.Contains("BadDalUi.DAL"));
        Assert.Contains(findings, f => f.Location.Contains("BadDalBl.DAL"));
        Assert.Contains(findings, f => f.Location.Contains("BadBlUi.BL"));
    }

    [Fact]
    public void Run_WithLayerDependencyCheckOnly_GoodAssemblies_ReportNothing()
    {
        var types = GoodLayerTypes();
        var runner = new ConventionRunner(new List<ICheck> { new LayerDependencyCheck() });

        Assert.Empty(runner.Run(types));
    }

    [Fact]
    public void Run_WithNamespaceCheckOnly_ReportsNamespaceWarning()
    {
        var types = TestTypes.FromNamespace("Fixtures.NLayer.Namespace.Bad.Wrong");
        var runner = new ConventionRunner(new List<ICheck> { new NamespaceCheck(_ => FakeBlAssembly) });

        var finding = Assert.Single(runner.Run(types));

        Assert.Equal("Namespace", finding.Rule);
        Assert.Equal(Severity.Warning, finding.Severity);
        Assert.Contains("Stray", finding.Location);
    }

    [Fact]
    public void Run_WithThreeChecks_CombinesAllRules()
    {
        var types = TestTypes.FromNamespace("Fixtures.NLayer.CrudPrefix.Bad.BL");
        var runner = new ConventionRunner(new List<ICheck>
        {
            new NamingCheck(),
            new CrudPrefixCheck(),
            new NamespaceCheck(_ => FakeBlAssembly)
        });

        var findings = runner.Run(types);

        Assert.Equal(6, findings.Count);
        Assert.Equal(2, findings.Count(f => f.Rule == "Naming"));
        Assert.Equal(2, findings.Count(f => f.Rule == "CrudPrefix"));
        Assert.Equal(2, findings.Count(f => f.Rule == "Namespace"));
    }

    [Fact]
    public void Run_WithAllFourChecks_CombinesAllRules()
    {
        var types = Types(
            "Fixtures.NLayer.LooseCoupling.Bad.DAL",
            "Fixtures.NLayer.LooseCoupling.Bad.BL",
            "Fixtures.NLayer.LooseCoupling.Bad.UI.CA");
        var runner = new ConventionRunner(new List<ICheck>
        {
            new NamingCheck(),
            new CrudPrefixCheck(),
            new NamespaceCheck(),
            new LooseCouplingCheck()
        });

        var findings = runner.Run(types);

        Assert.Equal(2, findings.Count(f => f.Rule == "LooseCoupling"));
        Assert.Equal(2, findings.Count(f => f.Rule == "Naming"));
        Assert.DoesNotContain(findings, f => f.Rule == "CrudPrefix");
        Assert.DoesNotContain(findings, f => f.Rule == "Namespace");
    }

    [Fact]
    public void Run_WithNoChecks_ReturnsNoFindings()
    {
        var types = TestTypes.FromNamespace("Fixtures.NLayer.CrudPrefix.Bad.BL");
        var runner = new ConventionRunner(new List<ICheck>());

        Assert.Empty(runner.Run(types));
    }

    [Fact]
    public void Run_WithNoTypes_ReturnsNoFindings()
    {
        var findings = ConventionRunner.WithDefaultChecks().Run(new List<Type>());

        Assert.Empty(findings);
    }

    [Fact]
    public void Run_WithGoodTypes_ReportsNothing()
    {
        var types = TestTypes.FromNamespace("Fixtures.NLayer.Naming.Good.BL");

        var findings = ConventionRunner.WithDefaultChecks().Run(types);

        Assert.Empty(findings);
    }

    [Fact]
    public void RunAndReport_CountsSeveritiesAcrossChecks()
    {
        var types = TestTypes.FromNamespace("Fixtures.NLayer.CrudPrefix.Bad.BL");
        string path = Path.Combine(Path.GetTempPath(), $"report-{Guid.NewGuid()}.html");

        try
        {
            var report = ConventionRunner.WithDefaultChecks().RunAndReport(types, path);

            Assert.Equal(1, report.ErrorCount);
            Assert.Equal(3, report.WarningCount);
            Assert.Contains("DeleteArticle", File.ReadAllText(path));
        }
        finally
        {
            if (File.Exists(path)) File.Delete(path);
        }
    }

    [Fact]
    public void RunAndReport_IncludesLooseCouplingFindings()
    {
        var types = Types(
            "Fixtures.NLayer.LooseCoupling.Bad.DAL",
            "Fixtures.NLayer.LooseCoupling.Bad.BL",
            "Fixtures.NLayer.LooseCoupling.Bad.UI.CA");
        string path = Path.Combine(Path.GetTempPath(), $"report-{Guid.NewGuid()}.html");

        try
        {
            var report = ConventionRunner.WithDefaultChecks().RunAndReport(types, path);
            string html = File.ReadAllText(path);

            Assert.Equal(2, report.ErrorCount);
            Assert.Equal(2, report.WarningCount);
            Assert.Contains("LooseCoupling", html);
            Assert.Contains("ConsoleUi", html);
        }
        finally
        {
            if (File.Exists(path)) File.Delete(path);
        }
    }

    [Fact]
    public void RunAndReport_IncludesLayerDependencyFindings()
    {
        var types = BadLayerTypes();
        string path = Path.Combine(Path.GetTempPath(), $"report-{Guid.NewGuid()}.html");

        try
        {
            var report = ConventionRunner.WithDefaultChecks().RunAndReport(types, path);
            string html = File.ReadAllText(path);

            Assert.Equal(3, report.ErrorCount);
            Assert.Contains("LayerDependency", html);
            Assert.Contains("BadDalUi.DAL -&gt; Shared.UI.CA", html);
        }
        finally
        {
            if (File.Exists(path)) File.Delete(path);
        }
    }

    [Fact]
    public void RunAndReport_WithoutFindings_WritesNoProblemsMessage()
    {
        var types = TestTypes.FromNamespace("Fixtures.NLayer.Naming.Good.BL");
        string path = Path.Combine(Path.GetTempPath(), $"report-{Guid.NewGuid()}.html");

        try
        {
            var report = ConventionRunner.WithDefaultChecks().RunAndReport(types, path);

            Assert.Equal(0, report.ErrorCount);
            Assert.Equal(0, report.WarningCount);
            Assert.Contains("No problems found.", File.ReadAllText(path));
        }
        finally
        {
            if (File.Exists(path)) File.Delete(path);
        }
    }

    [Fact]
    public void RunAndReport_ListsErrorsBeforeWarnings()
    {
        var types = TestTypes.FromNamespace("Fixtures.NLayer.CrudPrefix.Bad.BL");
        string path = Path.Combine(Path.GetTempPath(), $"report-{Guid.NewGuid()}.html");

        try
        {
            ConventionRunner.WithDefaultChecks().RunAndReport(types, path);
            string html = File.ReadAllText(path);

            int firstError = html.IndexOf("<td class=\"Error\">", StringComparison.Ordinal);
            int firstWarning = html.IndexOf("<td class=\"Warning\">", StringComparison.Ordinal);

            Assert.True(firstError >= 0);
            Assert.True(firstWarning >= 0);
            Assert.True(firstError < firstWarning);
        }
        finally
        {
            if (File.Exists(path)) File.Delete(path);
        }
    }

    [Fact]
    public void RunAndReport_DoesNotOpenBrowserByDefault_AndCreatesFileInGivenPath()
    {
        var types = TestTypes.FromNamespace("Fixtures.NLayer.Naming.Good.BL");
        string path = Path.Combine(Path.GetTempPath(), $"report-{Guid.NewGuid()}.html");

        try
        {
            ConventionRunner.WithDefaultChecks().RunAndReport(types, path);

            Assert.True(File.Exists(path));
        }
        finally
        {
            if (File.Exists(path)) File.Delete(path);
        }
    }
}