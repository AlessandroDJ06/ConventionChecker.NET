using KdG.ConventionChecker.Checks.EF;
using KdG.ConventionChecker.Model;
using KdG.ConventionChecker.Tests.Fixtures.EfCore.ModelRestriction.Bad;
using KdG.ConventionChecker.Tests.Fixtures.EfCore.ModelRestriction.Good;

namespace KdG.ConventionChecker.Tests.EfCore;

public class ModelRestrictionCheckTests
{
    [Fact]
    public void Run_ModelWithoutConventionKey_ReturnsError()
    {
        using var context = new BadContext();

        var findings = new ModelRestrictionCheck().Run([], context);

        var finding = Assert.Single(findings);
        Assert.Equal(Severity.Error, finding.Severity);
        Assert.Contains(nameof(BadProduct), finding.Location);
    }

    [Fact]
    public void Run_ValidModels_ReturnsNoFindings()
    {
        using var context = new GoodContext();

        var findings = new ModelRestrictionCheck().Run([], context);

        Assert.Empty(findings);
    }
}