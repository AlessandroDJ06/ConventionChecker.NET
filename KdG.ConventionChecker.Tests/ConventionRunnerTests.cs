using KdG.ConventionChecker.Checks;
using KdG.ConventionChecker.Checks.NLayer;
using KdG.ConventionChecker.Model;

namespace KdG.ConventionChecker.Tests;

public class ConventionRunnerTests
{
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

    [Fact(Skip = "handmatig: opent een browser")]
    public void ShowReport()
    {
        var types = TestTypes.FromNamespace("Fixtures.NLayer.Naming.Bad.BL");
        string path = Path.Combine(Path.GetTempPath(), "convention-report.html");

        ConventionRunner.WithDefaultChecks().RunAndReport(types, path, openInBrowser: true);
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
    public void Run_WithSingleCheck_OnlyRunsThatCheck()
    {
        var types = TestTypes.FromNamespace("Fixtures.NLayer.CrudPrefix.Bad.BL");
        var runner = new ConventionRunner(new List<ICheck> { new CrudPrefixCheck() });

        var findings = runner.Run(types);

        Assert.All(findings, f => Assert.Equal("CrudPrefix", f.Rule));
        Assert.Equal(2, findings.Count);
    }

    [Fact]
    public void Run_WithNoChecks_ReturnsNoFindings()
    {
        var types = TestTypes.FromNamespace("Fixtures.NLayer.CrudPrefix.Bad.BL");
        var runner = new ConventionRunner(new List<ICheck>());

        Assert.Empty(runner.Run(types));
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
}