using System.Diagnostics;

namespace KdG.ConventionChecker.Reporting;

public static class ReportOpener
{
    public static void Open(string path)
    {
        string fullPath = Path.GetFullPath(path);
        Process.Start(new ProcessStartInfo(fullPath) { UseShellExecute = true });
    }
}