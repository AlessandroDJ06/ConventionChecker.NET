using KdG.ConventionChecker.Checks.EF;
using KdG.ConventionChecker.Model;
using KdG.ConventionChecker.Tests.Fixtures.EfCore.ForeignKeyProperty.Bad;
using GoodContext = KdG.ConventionChecker.Tests.Fixtures.EfCore.ForeignKeyProperty.Good.GoodContext;

namespace KdG.ConventionChecker.Tests.EfCore;

public class ForeignKeyPropertyCheckTests
{
    [Fact]
    public void Run_ForeignKeyPropertyDeclared_ReturnsError()
    {
        using var context = new BadContext();

        var findings = new ForeignKeyPropertyCheck().Run([], context);

        var finding = Assert.Single(findings);
        Assert.Equal(Severity.Error, finding.Severity);
        Assert.Equal("Planet.Star", finding.Location);
        Assert.Contains("StarId", finding.Message);
    }

    [Fact]
    public void Run_NavigationPropertyOnly_ReturnsNoFindings()
    {
        using var context = new GoodContext();

        Assert.Empty(new ForeignKeyPropertyCheck().Run([], context));
    }
}