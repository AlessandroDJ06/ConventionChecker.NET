namespace KdG.ConventionChecker.Model;

public class Finding
{
    public string Rule { get; }
    public Severity Severity { get; }
    public string Location { get; }
    public string Message { get; }

    public Finding(string rule, Severity severity, string location, string message)
    {
        Rule = rule;
        Severity = severity;
        Location = location;
        Message = message;
    }
}