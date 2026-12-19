using KdG.ConventionChecker.Checks.EF;
using KdG.ConventionChecker.Model;
using KdG.ConventionChecker.Tests.Fixtures.EfCore.MissingDbSet.Bad;
using GoodContext = KdG.ConventionChecker.Tests.Fixtures.EfCore.MissingDbSet.Good.GoodContext;

namespace KdG.ConventionChecker.Tests.EfCore;

public class DbSetCheckTests
{
    [Fact]
    public void Run_ModelWithoutDbSet_ReturnsWarning()
    {
        using var context = new BadContext();

        var findings = new DbSetCheck().Run([], context);

        var finding = Assert.Single(findings);
        Assert.Equal(Severity.Warning, finding.Severity);
        Assert.Contains("Customer", finding.Location);
    }

    [Fact]
    public void Run_AllModelsHaveDbSet_ReturnsNoFindings()
    {
        using var context = new GoodContext();

        Assert.Empty(new DbSetCheck().Run([], context));
    }
}