using System.Globalization;
using System.Text;
using SysDir = System.IO.Directory;

namespace EmergentGravity;

/// <summary>Writes CSV and text diagnostics next to the test project.</summary>
public static class Diagnostics
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static string OutputDirectory()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            var candidate = Path.Combine(dir.FullName, "Scratch", "EmergentGravity", "Diagnostics");
            if (SysDir.Exists(candidate)) return candidate;
            if (SysDir.Exists(Path.Combine(dir.FullName, "Scratch", "EmergentGravity")))
            {
                SysDir.CreateDirectory(candidate);
                return candidate;
            }
            dir = dir.Parent;
        }
        var fallback = Path.Combine(AppContext.BaseDirectory, "Diagnostics");
        SysDir.CreateDirectory(fallback);
        return fallback;
    }

    public static string Csv(string name, string header, IEnumerable<string> rows)
    {
        var path = Path.Combine(OutputDirectory(), name);
        var sb = new StringBuilder();
        sb.AppendLine(header);
        foreach (var r in rows) sb.AppendLine(r);
        File.WriteAllText(path, sb.ToString());
        return path;
    }

    public static string Text(string name, string text)
    {
        var path = Path.Combine(OutputDirectory(), name);
        File.WriteAllText(path, text.Replace("\r\n", "\n"));
        return path;
    }

    public static string Num(double v, int digits = 8) => v.ToString("F" + digits, Inv);
    public static string Sci(double v, int digits = 3) => v.ToString("E" + digits, Inv);
}
