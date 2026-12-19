using KdG.ConventionChecker.Checks.Fundamentals;
using KdG.ConventionChecker.Model;

namespace KdG.ConventionChecker.Tests.Fundamentals;

public class PublicFieldCheckTests
{
    [Fact]
    public void Run_PublicField_ReturnsFinding()
    {
        var types = TestTypes.FromNamespace("KdG.ConventionChecker.Tests.Fixtures.Fundamentals.PublicFields.Bad");
        var findings = new PublicFieldCheck().Run(types);
        var finding = Assert.Single(findings);
        Assert.Equal(Severity.Error, finding.Severity);
        Assert.Contains("Name", finding.Location);
    }

    [Fact]
    public void Run_AutoProperty_ReturnsNoFindings()
    {
        var types = TestTypes.FromNamespace("KdG.ConventionChecker.Tests.Fixtures.Fundamentals.PublicFields.Good");
        var findings = new PublicFieldCheck().Run(types);
        Assert.Empty(findings);
    }
}