namespace KdG.ConventionChecker.Model;

public class CheckReport
{
    public IReadOnlyList<Finding> Findings { get; }

    public CheckReport(IEnumerable<Finding> findings)
    {
        Findings = findings.ToList();
    }

    public int ErrorCount => Count(Severity.Error);
    public int WarningCount => Count(Severity.Warning);
    public int InfoCount => Count(Severity.Info);

    private int Count(Severity severity)
    {
        int count = 0;
        foreach (Finding f in Findings)
        {
            if (f.Severity == severity) count++;
        }
        return count;
    }
}