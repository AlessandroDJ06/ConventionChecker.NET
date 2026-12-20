using KdG.ConventionChecker.Checks.Web;
using KdG.ConventionChecker.Model;

namespace KdG.ConventionChecker.Tests.Web;

public class ControllerBaseCheckTests
{
    private const string BadNamespace = "KdG.ConventionChecker.Tests.Fixtures.Web.ControllerBaseInheritance.Bad";
    private const string GoodNamespace = "KdG.ConventionChecker.Tests.Fixtures.Web.ControllerBaseInheritance.Good";

    [Fact]
    public void Run_ApiControllerInheritingController_ReturnsWarning()
    {
        var types = TestTypes.FromNamespace(BadNamespace);

        var findings = new ControllerBaseCheck().Run(types);

        var finding = Assert.Single(findings);
        Assert.Equal(Severity.Warning, finding.Severity);
        Assert.EndsWith(".ProductsController", finding.Location);
        Assert.Contains("ControllerBase", finding.Message);
    }

    [Fact]
    public void Run_CorrectInheritanceMvcAbstractAndNonControllers_ReturnsNoFindings()
    {
        var types = TestTypes.FromNamespace(GoodNamespace);

        var findings = new ControllerBaseCheck().Run(types);

        Assert.Empty(findings);
    }
}