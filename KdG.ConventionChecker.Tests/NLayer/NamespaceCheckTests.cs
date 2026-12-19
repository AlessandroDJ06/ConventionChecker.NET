using KdG.ConventionChecker.Checks.NLayer;
using KdG.ConventionChecker.Model;

namespace KdG.ConventionChecker.Tests.NLayer;

public class NamespaceCheckTests
{
    private const string GoodBase = "Fixtures.NLayer.Namespace.Good.Calculator";
    private const string BadBase = "Fixtures.NLayer.Namespace.Bad.Calculator";

    [Fact]
    public void GoodBl_ReportsNothing()
    {
        var types = TestTypes.FromNamespace($"{GoodBase}.BL");
        var check = new NamespaceCheck(_ => $"{GoodBase}.BL");

        Assert.Empty(check.Run(types).ToList());
    }

    [Fact]
    public void GoodDomain_ReportsNothing()
    {
        var types = TestTypes.FromNamespace($"{GoodBase}.BL.Domain");
        var check = new NamespaceCheck(_ => $"{GoodBase}.BL.Domain");

        Assert.Empty(check.Run(types).ToList());
    }

    [Fact]
    public void GoodDal_ReportsNothing()
    {
        var types = TestTypes.FromNamespace($"{GoodBase}.DAL");
        var check = new NamespaceCheck(_ => $"{GoodBase}.DAL");

        Assert.Empty(check.Run(types).ToList());
    }

    [Fact]
    public void SubNamespaceOfProject_ReportsNothing()
    {
        var types = TestTypes.FromNamespace($"{GoodBase}.BL.Domain");
        var check = new NamespaceCheck(_ => $"{GoodBase}.BL");

        Assert.Empty(check.Run(types).ToList());
    }

    [Fact]
    public void TypeInWrongNamespace_ReportsWarning()
    {
        var types = TestTypes.FromNamespace("Fixtures.NLayer.Namespace.Bad.Wrong");
        var check = new NamespaceCheck(_ => $"{BadBase}.BL");

        var finding = Assert.Single(check.Run(types).ToList());

        Assert.Equal(Severity.Warning, finding.Severity);
        Assert.Contains("Stray", finding.Location);
    }

    [Fact]
    public void NamespaceThatOnlyLooksLikeProject_ReportsWarning()
    {
        var types = TestTypes.FromNamespace($"{BadBase}.BLX");
        var check = new NamespaceCheck(_ => $"{BadBase}.BL");

        var finding = Assert.Single(check.Run(types).ToList());

        Assert.Equal(Severity.Warning, finding.Severity);
        Assert.Contains("Lookalike", finding.Location);
    }

    [Fact]
    public void NonLayerAssembly_IsSkipped()
    {
        var types = TestTypes.FromNamespace("Fixtures.NLayer.Namespace.Bad.Wrong");
        var check = new NamespaceCheck(_ => "KdG.ConventionChecker.Tests");

        Assert.Empty(check.Run(types).ToList());
    }

    [Fact]
    public void DefaultConstructor_SkipsTestAssembly()
    {
        var types = TestTypes.FromNamespace("Fixtures.NLayer.Namespace.Bad.Wrong");

        Assert.Empty(new NamespaceCheck().Run(types).ToList());
    }
}