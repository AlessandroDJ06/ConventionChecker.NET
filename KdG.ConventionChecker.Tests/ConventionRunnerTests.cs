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
    
    [Fact]
    public void ShowReport()
    {
        var types = TestTypes.FromNamespace("Fixtures.NLayer.Naming.Bad.BL");
        string path = Path.Combine(Path.GetTempPath(), "convention-report.html");

        ConventionRunner.WithDefaultChecks().RunAndReport(types, path, openInBrowser: true);
    }
}