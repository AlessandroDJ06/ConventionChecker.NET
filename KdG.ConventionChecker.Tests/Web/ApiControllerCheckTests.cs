using KdG.ConventionChecker.Checks.Web;
using KdG.ConventionChecker.Model;

namespace KdG.ConventionChecker.Tests.Web;

public class ApiControllerCheckTests
{
    private const string BadNamespace = "KdG.ConventionChecker.Tests.Fixtures.Web.ApiControllerRules.Bad";
    private const string GoodNamespace = "KdG.ConventionChecker.Tests.Fixtures.Web.ApiControllerRules.Good";

    private static List<Finding> RunOn(string ns) =>
        new ApiControllerCheck().Run(TestTypes.FromNamespace(ns)).ToList();

    [Fact]
    public void Run_MissingApiControllerAttribute_ReturnsWarning()
    {
        var finding = Assert.Single(RunOn(BadNamespace), f => f.Location.EndsWith(".NoAttributeController"));

        Assert.Equal(Severity.Warning, finding.Severity);
        Assert.Contains("[ApiController]", finding.Message);
    }

    [Fact]
    public void Run_MissingRoute_ReturnsWarning()
    {
        var finding = Assert.Single(RunOn(BadNamespace), f => f.Location.EndsWith(".NoRouteController"));

        Assert.Equal(Severity.Warning, finding.Severity);
        Assert.Contains("[Route", finding.Message);
    }

    [Fact]
    public void Run_RouteWithoutApiPrefix_ReturnsWarning()
    {
        var finding = Assert.Single(RunOn(BadNamespace), f => f.Location.EndsWith(".WrongPrefixController"));

        Assert.Equal(Severity.Warning, finding.Severity);
        Assert.Contains("[Route", finding.Message);
    }

    [Fact]
    public void Run_SingularResourceName_ReturnsInfo()
    {
        var finding = Assert.Single(RunOn(BadNamespace), f => f.Location.EndsWith(".SingularController"));

        Assert.Equal(Severity.Info, finding.Severity);
        Assert.Contains("plural", finding.Message);
    }

    [Fact]
    public void Run_BadControllers_ReturnsExactlyFourFindings()
    {
        Assert.Equal(4, RunOn(BadNamespace).Count);
    }

    [Fact]
    public void Run_CorrectApiMvcAbstractAndNonControllers_ReturnsNoFindings()
    {
        Assert.Empty(RunOn(GoodNamespace));
    }
}