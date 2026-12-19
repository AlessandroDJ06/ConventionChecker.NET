using KdG.ConventionChecker.Checks.NLayer;
using KdG.ConventionChecker.Model;

namespace KdG.ConventionChecker.Tests.NLayer;

public class CrudPrefixCheckTests
{
    [Fact]
    public void GoodBl_ReportsNothing()
    {
        var types = TestTypes.FromNamespace("Fixtures.NLayer.CrudPrefix.Good.BL");
        var findings = new CrudPrefixCheck().Run(types).ToList();
        Assert.Empty(findings);
    }

    [Fact]
    public void GoodDal_ReportsNothing()
    {
        var types = TestTypes.FromNamespace("Fixtures.NLayer.CrudPrefix.Good.DAL");
        var findings = new CrudPrefixCheck().Run(types).ToList();
        Assert.Empty(findings);
    }

    [Fact]
    public void DalPrefixInBl_ReportsError()
    {
        var types = TestTypes.FromNamespace("Fixtures.NLayer.CrudPrefix.Bad.BL");
        var findings = new CrudPrefixCheck().Run(types).ToList();
        var finding = Assert.Single(findings, f => f.Location.Contains("DeleteArticle"));
        Assert.Equal(Severity.Error, finding.Severity);
        Assert.Contains("Remove", finding.Message); 
    }

    [Fact]
    public void MethodWithoutCrudPrefix_ReportsWarning()
    {
        var types = TestTypes.FromNamespace("Fixtures.NLayer.CrudPrefix.Bad.BL");
        var findings = new CrudPrefixCheck().Run(types).ToList();
        var finding = Assert.Single(findings, f => f.Location.Contains("ProcessOrder"));
        Assert.Equal(Severity.Warning, finding.Severity);
    }

    [Fact]
    public void BlPrefixInDal_ReportsError()
    {
        var types = TestTypes.FromNamespace("Fixtures.NLayer.CrudPrefix.Bad.DAL");
        var findings = new CrudPrefixCheck().Run(types).ToList();
        var finding = Assert.Single(findings);
        Assert.Equal(Severity.Error, finding.Severity);
        Assert.Contains("AddArticle", finding.Location);
        Assert.Contains("Create", finding.Message);
    }

    [Fact]
    public void BadBl_ReportsExactlyOneFindingPerMethod()
    {
        var types = TestTypes.FromNamespace("Fixtures.NLayer.CrudPrefix.Bad.BL");
        var findings = new CrudPrefixCheck().Run(types).ToList();
        Assert.Equal(2, findings.Count);
    }
    
    [Fact]
    public void ShowReport()
    {
        var types = TestTypes.FromNamespace("Fixtures.NLayer.CrudPrefix.Bad.BL");
        string path = Path.Combine(Path.GetTempPath(), "convention-report.html");

        ConventionRunner.WithDefaultChecks().RunAndReport(types, path, openInBrowser: true);
    }
}