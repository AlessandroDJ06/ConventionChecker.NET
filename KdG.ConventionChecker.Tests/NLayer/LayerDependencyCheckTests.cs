using KdG.ConventionChecker.Checks.NLayer;
using KdG.ConventionChecker.Model;

namespace KdG.ConventionChecker.Tests.NLayer;

public class LayerDependencyCheckTests
{
    private static List<Type> Types(params Type[] types)
    {
        return types.ToList();
    }

    [Fact]
    public void GoodDomain_ReportsNothing()
    {
        var types = Types(typeof(Good.BL.Domain.Item));
        var findings = new LayerDependencyCheck().Run(types).ToList();
        Assert.Empty(findings);
    }

    [Fact]
    public void GoodDal_ReportsNothing()
    {
        var types = Types(typeof(Good.DAL.Repo));
        var findings = new LayerDependencyCheck().Run(types).ToList();
        Assert.Empty(findings);
    }

    [Fact]
    public void GoodBl_ReportsNothing()
    {
        var types = Types(typeof(Good.BL.Manager));
        var findings = new LayerDependencyCheck().Run(types).ToList();
        Assert.Empty(findings);
    }

    [Fact]
    public void GoodUiReferencingBlAndDal_ReportsNothing()
    {
        var types = Types(typeof(Good.UI.CA.Screen));
        var findings = new LayerDependencyCheck().Run(types).ToList();
        Assert.Empty(findings);
    }

    [Fact]
    public void AllGoodAssembliesTogether_ReportNothing()
    {
        var types = Types(
            typeof(Good.BL.Domain.Item),
            typeof(Good.DAL.Repo),
            typeof(Good.BL.Manager),
            typeof(Good.UI.CA.Screen));
        var findings = new LayerDependencyCheck().Run(types).ToList();
        Assert.Empty(findings);
    }

    [Fact]
    public void SharedAssembliesWithoutReferences_ReportNothing()
    {
        var types = Types(
            typeof(Shared.UI.CA.Marker),
            typeof(Shared.BL.Marker),
            typeof(Shared.DAL.Marker));
        var findings = new LayerDependencyCheck().Run(types).ToList();
        Assert.Empty(findings);
    }

    [Fact]
    public void DalReferencingUi_ReportsError()
    {
        var types = Types(typeof(BadDalUi.DAL.Repo));
        var findings = new LayerDependencyCheck().Run(types).ToList();
        var finding = Assert.Single(findings);
        Assert.Equal(Severity.Error, finding.Severity);
        Assert.Equal("LayerDependency", finding.Rule);
        Assert.Contains("BadDalUi.DAL", finding.Location);
        Assert.Contains("Shared.UI.CA", finding.Location);
    }

    [Fact]
    public void DalReferencingBl_ReportsError()
    {
        var types = Types(typeof(BadDalBl.DAL.Repo));
        var findings = new LayerDependencyCheck().Run(types).ToList();
        var finding = Assert.Single(findings);
        Assert.Equal(Severity.Error, finding.Severity);
        Assert.Contains("BadDalBl.DAL", finding.Location);
        Assert.Contains("Shared.BL", finding.Location);
    }

    [Fact]
    public void BlReferencingUi_ReportsError()
    {
        var types = Types(typeof(BadBlUi.BL.Manager));
        var findings = new LayerDependencyCheck().Run(types).ToList();
        var finding = Assert.Single(findings);
        Assert.Equal(Severity.Error, finding.Severity);
        Assert.Contains("BadBlUi.BL", finding.Location);
        Assert.Contains("Shared.UI.CA", finding.Location);
    }

    [Fact]
    public void DomainReferencingDal_ReportsError()
    {
        var types = Types(typeof(BadDomainDal.BL.Domain.Item));
        var findings = new LayerDependencyCheck().Run(types).ToList();
        var finding = Assert.Single(findings);
        Assert.Equal(Severity.Error, finding.Severity);
        Assert.Contains("nothing", finding.Message);
    }

    [Fact]
    public void ErrorMessage_NamesTheAllowedLayers()
    {
        var types = Types(typeof(BadDalUi.DAL.Repo));
        var findings = new LayerDependencyCheck().Run(types).ToList();
        var finding = Assert.Single(findings);
        Assert.Contains(".BL.Domain", finding.Message);
    }

    [Fact]
    public void MultipleBadAssemblies_ReportOneFindingEach()
    {
        var types = Types(
            typeof(BadDalUi.DAL.Repo),
            typeof(BadDalBl.DAL.Repo),
            typeof(BadBlUi.BL.Manager));
        var findings = new LayerDependencyCheck().Run(types).ToList();
        Assert.Equal(3, findings.Count);
        Assert.All(findings, f => Assert.Equal(Severity.Error, f.Severity));
    }

    [Fact]
    public void TypesOfSameAssembly_ReportFindingOnlyOnce()
    {
        var types = Types(typeof(BadDalUi.DAL.Repo), typeof(BadDalUi.DAL.Other));
        var findings = new LayerDependencyCheck().Run(types).ToList();
        Assert.Single(findings);
    }

    [Fact]
    public void TestAssembly_IsSkipped()
    {
        var types = TestTypes.FromNamespace("Fixtures.NLayer.Naming.Good.BL");
        var findings = new LayerDependencyCheck().Run(types).ToList();
        Assert.Empty(findings);
    }

    [Fact]
    public void NoTypes_ReportsNothing()
    {
        var findings = new LayerDependencyCheck().Run(new List<Type>()).ToList();
        Assert.Empty(findings);
    }
}