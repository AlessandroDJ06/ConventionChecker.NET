using KdG.ConventionChecker.Checks.EF;
using KdG.ConventionChecker.Model;
using KdG.ConventionChecker.Tests.Fixtures.EfCore.Relationship.AutomaticManyToMany;
using KdG.ConventionChecker.Tests.Fixtures.EfCore.Relationship.Good;
using KdG.ConventionChecker.Tests.Fixtures.EfCore.Relationship.MissingNavigation;
using KdG.ConventionChecker.Tests.Fixtures.EfCore.Relationship.OneToOne;
using KdG.ConventionChecker.Tests.Fixtures.EfCore.Relationship.SingleKeyJoinModel;

namespace KdG.ConventionChecker.Tests.EfCore;

public class RelationshipCheckTests
{
    [Fact]
    public void Run_MissingNavigationOnOneSide_ReturnsWarning()
    {
        using var context = new MissingNavigationContext();

        var findings = new RelationshipCheck().Run([], context);

        var finding = Assert.Single(findings);
        Assert.Equal(Severity.Warning, finding.Severity);
        Assert.Equal("Order.Customer", finding.Location);
        Assert.Contains("not navigable", finding.Message);
    }

    [Fact]
    public void Run_AutomaticManyToMany_ReturnsWarning()
    {
        using var context = new AutomaticManyToManyContext();

        var findings = new RelationshipCheck().Run([], context);

        var finding = Assert.Single(findings);
        Assert.Equal(Severity.Warning, finding.Severity);
        Assert.Contains("automatic many-to-many", finding.Message);
    }

    [Fact]
    public void Run_OneToOneWithoutOwnedType_ReturnsWarning()
    {
        using var context = new OneToOneContext();

        var findings = new RelationshipCheck().Run([], context);

        var finding = Assert.Single(findings);
        Assert.Equal(Severity.Warning, finding.Severity);
        Assert.Equal("Passport.Person", finding.Location);
        Assert.Contains("one-to-one", finding.Message);
    }

    [Fact]
    public void Run_JoinModelWithSingleForeignKeyAsKey_ReturnsWarning()
    {
        using var context = new SingleKeyJoinModelContext();

        var findings = new RelationshipCheck().Run([], context);

        var finding = Assert.Single(findings);
        Assert.Equal(Severity.Warning, finding.Severity);
        Assert.Equal("StudentCourse", finding.Location);
        Assert.Contains("join model", finding.Message);
    }

    [Fact]
    public void Run_CorrectRelationships_ReturnsNoFindings()
    {
        using var context = new GoodRelationshipContext();

        Assert.Empty(new RelationshipCheck().Run([], context));
    }
}