using KdG.ConventionChecker.Checks.Fundamentals;
using KdG.ConventionChecker.Model;

namespace KdG.ConventionChecker.Tests.Fundamentals;

public class CSharpNamingCheckTests
{
    private const string BadNamespace = "KdG.ConventionChecker.Tests.Fixtures.Fundamentals.CSharpNaming.Bad";
    private const string GoodNamespace = "KdG.ConventionChecker.Tests.Fixtures.Fundamentals.CSharpNaming.Good";

    private static List<Finding> RunOn(string ns) =>
        new CSharpNamingCheck().Run(TestTypes.FromNamespace(ns)).ToList();

    [Fact]
    public void Run_LowercaseTypeName_ReturnsFinding()
    {
        var findings = RunOn(BadNamespace);
        var finding = Assert.Single(findings, f => f.Location.EndsWith(".badType"));
        Assert.Equal(Severity.Warning, finding.Severity);
    }

    [Fact]
    public void Run_NonPascalCaseMethod_ReturnsFinding()
    {
        var findings = RunOn(BadNamespace);
        Assert.Single(findings, f => f.Location.EndsWith("BadMembers.doStuff"));
    }

    [Fact]
    public void Run_NonPascalCaseProperty_ReturnsFinding()
    {
        var findings = RunOn(BadNamespace);
        Assert.Single(findings, f => f.Location.EndsWith("BadMembers.badProperty"));
    }

    [Fact]
    public void Run_NonCamelCasePrivateField_ReturnsFinding()
    {
        var findings = RunOn(BadNamespace);
        Assert.Single(findings, f => f.Location.EndsWith("BadMembers.BadField"));
    }

    [Fact]
    public void Run_NonCamelCaseParameter_ReturnsFinding()
    {
        var findings = RunOn(BadNamespace);
        Assert.Single(findings, f => f.Location.EndsWith("BadMembers.Save.UserName"));
    }

    [Fact]
    public void Run_BadFixtures_ReturnsExactlyFiveFindings()
    {
        var findings = RunOn(BadNamespace);
        Assert.Equal(5, findings.Count);
    }

    [Fact]
    public void Run_CorrectNaming_ReturnsNoFindings()
    {
        var findings = RunOn(GoodNamespace);
        Assert.Empty(findings);
    }
}