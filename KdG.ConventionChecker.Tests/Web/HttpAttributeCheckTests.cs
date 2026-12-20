using KdG.ConventionChecker.Checks.Web;
using KdG.ConventionChecker.Model;

namespace KdG.ConventionChecker.Tests.Web;

public class HttpAttributeCheckTests
{
    private const string BadNamespace = "KdG.ConventionChecker.Tests.Fixtures.Web.HttpAttributeRules.Bad";
    private const string GoodNamespace = "KdG.ConventionChecker.Tests.Fixtures.Web.HttpAttributeRules.Good";

    [Fact]
    public void Run_ActionWithoutHttpAttribute_ReturnsWarning()
    {
        var types = TestTypes.FromNamespace(BadNamespace);

        var findings = new HttpAttributeCheck().Run(types);

        var finding = Assert.Single(findings);
        Assert.Equal(Severity.Warning, finding.Severity);
        Assert.EndsWith(".ProductsController.GetAll", finding.Location);
        Assert.Contains("GetAll", finding.Message);
    }

    [Fact]
    public void Run_AllActionsAttributedOrExcluded_ReturnsNoFindings()
    {
        var types = TestTypes.FromNamespace(GoodNamespace);

        var findings = new HttpAttributeCheck().Run(types);

        Assert.Empty(findings);
    }
}