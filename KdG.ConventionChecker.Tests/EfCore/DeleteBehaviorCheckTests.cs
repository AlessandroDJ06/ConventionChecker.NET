using KdG.ConventionChecker.Checks.EF;
using KdG.ConventionChecker.Model;
using KdG.ConventionChecker.Tests.Fixtures.EfCore.DeleteBehavior.Bad;
using GoodContext = KdG.ConventionChecker.Tests.Fixtures.EfCore.DeleteBehavior.Good.GoodContext;

namespace KdG.ConventionChecker.Tests.EfCore;

public class DeleteBehaviorCheckTests
{
    [Fact]
    public void Run_RequiredRelationWithRestrict_ReturnsInfo()
    {
        using var context = new BadContext();

        var findings = new DeleteBehaviorCheck().Run([], context);

        var finding = Assert.Single(findings, f => f.Message.Contains("required"));
        Assert.Equal(Severity.Info, finding.Severity);
        Assert.Contains("Customer", finding.Location);
    }

    [Fact]
    public void Run_OptionalRelationWithCascade_ReturnsInfo()
    {
        using var context = new BadContext();

        var findings = new DeleteBehaviorCheck().Run([], context);

        var finding = Assert.Single(findings, f => f.Message.Contains("optional"));
        Assert.Equal(Severity.Info, finding.Severity);
        Assert.Contains("Coupon", finding.Location);
    }

    [Fact]
    public void Run_BadContext_ReturnsExactlyTwoFindings()
    {
        using var context = new BadContext();

        Assert.Equal(2, new DeleteBehaviorCheck().Run([], context).Count());
    }

    [Fact]
    public void Run_DefaultBehavior_ReturnsNoFindings()
    {
        using var context = new GoodContext();

        Assert.Empty(new DeleteBehaviorCheck().Run([], context));
    }
}