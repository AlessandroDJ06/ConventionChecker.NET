using KdG.ConventionChecker.Checks.NLayer;
using KdG.ConventionChecker.Model;

namespace KdG.ConventionChecker.Tests.NLayer;

public class NamingCheckTests
{
    [Fact]
    public void GoodBl_ReportsNothing()
    {
        var types = TestTypes.FromNamespace("Fixtures.NLayer.Naming.Good.BL");
        var findings = new NamingCheck().Run(types).ToList();
        Assert.Empty(findings);
    }

    [Fact]
    public void DalHelperClass_ReportsOnlyInfo()
    {
        var types = TestTypes.FromNamespace("Fixtures.NLayer.Naming.Good.DAL");
        var findings = new NamingCheck().Run(types).ToList();
        var finding = Assert.Single(findings);
        Assert.Equal(Severity.Info, finding.Severity);
        Assert.Contains("DataSeeder", finding.Location);
    }

    [Fact]
    public void RepositoryInBl_ReportsError()
    {
        var types = TestTypes.FromNamespace("Fixtures.NLayer.Naming.Bad.BL");
        var findings = new NamingCheck().Run(types).ToList();
        var finding = Assert.Single(findings, f => f.Location.Contains("UserRepository"));
        Assert.Equal(Severity.Error, finding.Severity);
    }

    [Fact]
    public void ManagerWithoutInterface_ReportsWarning()
    {
        var types = TestTypes.FromNamespace("Fixtures.NLayer.Naming.Bad.BL");
        var findings = new NamingCheck().Run(types).ToList();
        var finding = Assert.Single(findings, f => f.Location.Contains("ArticleManager"));
        Assert.Equal(Severity.Warning, finding.Severity);
    }
}