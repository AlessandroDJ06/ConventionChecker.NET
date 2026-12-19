using KdG.ConventionChecker.Checks.NLayer;
using KdG.ConventionChecker.Model;

namespace KdG.ConventionChecker.Tests.NLayer;

public class LooseCouplingCheckTests
{
    private static List<Type> Types(params string[] namespaces)
    {
        return namespaces.SelectMany(TestTypes.FromNamespace).ToList();
    }

    [Fact]
    public void GoodLayers_ReportNothing()
    {
        var types = Types(
            "Fixtures.NLayer.LooseCoupling.Good.DAL",
            "Fixtures.NLayer.LooseCoupling.Good.BL",
            "Fixtures.NLayer.LooseCoupling.Good.UI.CA");

        Assert.Empty(new LooseCouplingCheck().Run(types).ToList());
    }

    [Fact]
    public void BlManagerWithConcreteRepository_ReportsError()
    {
        var types = Types(
            "Fixtures.NLayer.LooseCoupling.Bad.DAL",
            "Fixtures.NLayer.LooseCoupling.Bad.BL");

        var finding = Assert.Single(new LooseCouplingCheck().Run(types).ToList());

        Assert.Equal(Severity.Error, finding.Severity);
        Assert.Contains("Bad.BL.UserManager", finding.Location);
        Assert.Contains("UserRepository", finding.Message);
    }

    [Fact]
    public void UiWithConcreteManager_ReportsError()
    {
        var types = Types(
            "Fixtures.NLayer.LooseCoupling.Bad.BL",
            "Fixtures.NLayer.LooseCoupling.Bad.UI.CA");

        var findings = new LooseCouplingCheck().Run(types).ToList();

        var finding = Assert.Single(findings, f => f.Location.Contains("ConsoleUi"));
        Assert.Equal(Severity.Error, finding.Severity);
    }

    [Fact]
    public void PrimitiveAndDomainParameters_AreIgnored()
    {
        var types = Types("Fixtures.NLayer.LooseCoupling.Good.BL");

        Assert.Empty(new LooseCouplingCheck().Run(types).ToList());
    }
}