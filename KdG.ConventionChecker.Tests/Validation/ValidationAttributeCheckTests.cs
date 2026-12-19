using KdG.ConventionChecker.Checks.Validation;
using KdG.ConventionChecker.Model;

namespace KdG.ConventionChecker.Tests.Validation;

public class ValidationAttributeCheckTests
{
    private const string BadNamespace = "KdG.ConventionChecker.Tests.Fixtures.Validation.Bad";
    private const string GoodNamespace = "KdG.ConventionChecker.Tests.Fixtures.Validation.Good";

    private static List<Finding> RunOn(string ns) =>
        new ValidationAttributeCheck().Run(TestTypes.FromNamespace(ns)).ToList();

    [Fact]
    public void Run_LengthAttributeOnList_ReturnsWarning()
    {
        var finding = Assert.Single(RunOn(BadNamespace), f => f.Location.EndsWith(".Tags"));
        Assert.Equal(Severity.Warning, finding.Severity);
    }

    [Fact]
    public void Run_StringLengthOnInt_ReturnsWarning()
    {
        var finding = Assert.Single(RunOn(BadNamespace), f => f.Location.EndsWith(".Age"));
        Assert.Equal(Severity.Warning, finding.Severity);
    }

    [Fact]
    public void Run_RequiredOnNonNullableValueType_ReturnsInfo()
    {
        var finding = Assert.Single(RunOn(BadNamespace), f => f.Location.EndsWith(".Id"));
        Assert.Equal(Severity.Info, finding.Severity);
    }

    [Fact]
    public void Run_EmailAddressOnInt_ReturnsWarning()
    {
        var finding = Assert.Single(RunOn(BadNamespace), f => f.Location.EndsWith(".Mail"));
        Assert.Equal(Severity.Warning, finding.Severity);
    }

    [Fact]
    public void Run_BadFixtures_ReturnsExactlyFourFindings()
    {
        Assert.Equal(4, RunOn(BadNamespace).Count);
    }

    [Fact]
    public void Run_CorrectAttributes_ReturnsNoFindings()
    {
        Assert.Empty(RunOn(GoodNamespace));
    }
}