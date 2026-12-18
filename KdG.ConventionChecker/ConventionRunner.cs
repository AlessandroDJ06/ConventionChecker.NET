using KdG.ConventionChecker.Checks;
using KdG.ConventionChecker.Checks.NLayer;
using KdG.ConventionChecker.Model;

namespace KdG.ConventionChecker;

public class ConventionRunner
{
    private readonly IReadOnlyList<ICheck> _checks;

    public ConventionRunner(IReadOnlyList<ICheck> checks)
    {
        _checks = checks;
    }

    public static ConventionRunner WithDefaultChecks()
    {
        return new ConventionRunner(new List<ICheck>
        {
            new NamingCheck()
        });
    }

    public List<Finding> Run(IReadOnlyList<Type> types)
    {
        var findings = new List<Finding>();

        foreach (ICheck check in _checks)
        {
            findings.AddRange(check.Run(types));
        }

        return findings;
    }
}