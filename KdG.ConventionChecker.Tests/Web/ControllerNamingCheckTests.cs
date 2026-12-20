using KdG.ConventionChecker.Checks.Web;
using KdG.ConventionChecker.Model;

namespace KdG.ConventionChecker.Tests.Web;

public class ControllerNamingCheckTests
{
    private const string BadNamespace = "KdG.ConventionChecker.Tests.Fixtures.Web.ControllerNaming.Bad";
    private const string GoodNamespace = "KdG.ConventionChecker.Tests.Fixtures.Web.ControllerNaming.Good";

    [Fact]
    public void Run_ControllerWithoutSuffix_ReturnsWarning()
    {
        var types = TestTypes.FromNamespace(BadNamespace);

        var findings = new ControllerNamingCheck().Run(types);

        var finding = Assert.Single(findings);
        Assert.Equal(Severity.Warning, finding.Severity);
        Assert.EndsWith(".Home", finding.Location);
        Assert.Contains("HomeController", finding.Message);
    }

    [Fact]
    public void Run_CorrectNamesAbstractBaseAndNonControllers_ReturnsNoFindings()
    {
        var types = TestTypes.FromNamespace(GoodNamespace);

        var findings = new ControllerNamingCheck().Run(types);

        Assert.Empty(findings);
    }
}