using KdG.ConventionChecker.Checks.EF;
using KdG.ConventionChecker.Model;
using KdG.ConventionChecker.Tests.Fixtures.EfCore.DomainPollution.Bad;
using GoodContext = KdG.ConventionChecker.Tests.Fixtures.EfCore.DomainPollution.Good.GoodContext;

namespace KdG.ConventionChecker.Tests.EfCore;

public class DomainPollutionCheckTests
{
    [Fact]
    public void Run_TableAttributeOnClass_ReturnsInfo()
    {
        using var context = new BadContext();

        var findings = new DomainPollutionCheck().Run([], context);

        var finding = Assert.Single(findings, f => f.Message.Contains("[Table]"));
        Assert.Equal(Severity.Info, finding.Severity);
    }

    [Fact]
    public void Run_ColumnAttributeOnProperty_ReturnsInfo()
    {
        using var context = new BadContext();

        var findings = new DomainPollutionCheck().Run([], context);

        var finding = Assert.Single(findings, f => f.Message.Contains("[Column]"));
        Assert.EndsWith("Customer.Name", finding.Location);
    }

    [Fact]
    public void Run_BadContext_ReturnsExactlyTwoFindings()
    {
        using var context = new BadContext();

        Assert.Equal(2, new DomainPollutionCheck().Run([], context).Count());
    }

    [Fact]
    public void Run_ValidationAttributesOnly_ReturnsNoFindings()
    {
        using var context = new GoodContext();

        Assert.Empty(new DomainPollutionCheck().Run([], context));
    }
}