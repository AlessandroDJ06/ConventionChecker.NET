using KdG.ConventionChecker.Checks;
using KdG.ConventionChecker.Checks.NLayer;
using KdG.ConventionChecker.Model;

namespace KdG.ConventionChecker.Tests;

public class ConventionRunnerTests
{
    private const string FakeBlAssembly = "Calculator.BL";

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
        var types = TestTypes.FromNamespace("Fixtures.NLayer.CrudPrefix.Bad.BL")
            .Concat(TestTypes.FromNamespace("Fixtures.NLayer.Namespace.Bad.Wrong"))
            .Concat(TestTypes.FromNamespace("Fixtures.NLayer.Naming.Good.DAL"))
            .ToList();

        var runner = new ConventionRunner(new List<ICheck>
        {
            new NamingCheck(),
            new CrudPrefixCheck(),
            new NamespaceCheck(_ => FakeBlAssembly)
        });

        string path = Path.Combine(Path.GetTempPath(), "convention-report.html");

        runner.RunAndReport(types, path, openInBrowser: true);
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
    public void Run_WithSingleCheck_OnlyRunsThatCheck()
    {
        var types = TestTypes.FromNamespace("Fixtures.NLayer.CrudPrefix.Bad.BL");
        var runner = new ConventionRunner(new List<ICheck> { new CrudPrefixCheck() });

        var findings = runner.Run(types);

        Assert.All(findings, f => Assert.Equal("CrudPrefix", f.Rule));
        Assert.Equal(2, findings.Count);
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