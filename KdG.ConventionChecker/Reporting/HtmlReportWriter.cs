using System.Net;
using System.Text;
using KdG.ConventionChecker.Model;

namespace KdG.ConventionChecker.Reporting;

public class HtmlReportWriter
{
    public string Write(CheckReport report)
    {
        var sb = new StringBuilder();

        sb.AppendLine("<!DOCTYPE html>");
        sb.AppendLine("<html lang=\"en\"><head><meta charset=\"utf-8\">");
        sb.AppendLine("<title>Convention report</title>");
        sb.AppendLine("<style>");
        sb.AppendLine("body { font-family: Arial, sans-serif; font-size: 14px; color: #222; margin: 0; padding: 24px; min-height: 100vh; display: flex; flex-direction: column; box-sizing: border-box; }");
        sb.AppendLine("h1 { font-size: 20px; margin: 0 0 4px; }");
        sb.AppendLine(".meta { color: #666; margin-bottom: 16px; }");
        sb.AppendLine(".summary { margin-bottom: 16px; }");
        sb.AppendLine("table { border-collapse: collapse; width: 100%; }");
        sb.AppendLine("th, td { border-bottom: 1px solid #ddd; padding: 6px 8px; text-align: left; vertical-align: top; }");
        sb.AppendLine("th { border-bottom: 2px solid #999; font-weight: bold; }");
        sb.AppendLine("td.loc { font-family: Consolas, monospace; font-size: 13px; }");
        sb.AppendLine(".Error { color: #b00020; font-weight: bold; }");
        sb.AppendLine(".Warning { color: #b26a00; font-weight: bold; }");
        sb.AppendLine(".Info { color: #555; }");
        sb.AppendLine("footer { margin-top: auto; padding-top: 24px; color: #888; font-size: 12px; }");
        sb.AppendLine("</style></head><body>");

        sb.AppendLine("<h1>Convention report</h1>");
        sb.AppendLine($"<div class=\"meta\">Generated on {DateTime.Now:dd-MM-yyyy HH:mm}</div>");
        sb.AppendLine($"<div class=\"summary\">{report.ErrorCount} errors, {report.WarningCount} warnings, {report.InfoCount} info</div>");

        if (report.Findings.Count == 0)
        {
            sb.AppendLine("<p>No problems found.</p>");
        }
        else
        {
            sb.AppendLine("<table>");
            sb.AppendLine("<tr><th>Severity</th><th>Rule</th><th>Location</th><th>Message</th></tr>");

            var sorted = report.Findings.OrderByDescending(f => f.Severity);

            foreach (Finding f in sorted)
            {
                sb.AppendLine("<tr>");
                sb.AppendLine($"<td class=\"{f.Severity}\">{f.Severity}</td>");
                sb.AppendLine($"<td>{Encode(f.Rule)}</td>");
                sb.AppendLine($"<td class=\"loc\">{Encode(f.Location)}</td>");
                sb.AppendLine($"<td>{Encode(f.Message)}</td>");
                sb.AppendLine("</tr>");
            }

            sb.AppendLine("</table>");
        }

        sb.AppendLine("<footer>KdG Convention Checker &middot; made by Alessandro</footer>");
        sb.AppendLine("</body></html>");
        return sb.ToString();
    }

    public void WriteToFile(CheckReport report, string path)
    {
        File.WriteAllText(path, Write(report));
    }

    private static string Encode(string text)
    {
        return WebUtility.HtmlEncode(text);
    }
}