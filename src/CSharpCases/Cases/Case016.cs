using System.Globalization;

namespace CSharpCases.Cases;

/// <summary>
/// 016 输出日期：指定格式输出今天的日期。
/// 教学点：DateTime.ToString 与 ParseExact/TryParseExact；严格解析必须给 CultureInfo，否则中文机器上 "03/04/2026" 会被当成年月日。
/// </summary>
public static class Case016
{
    public static string Number => "016";
    public static string Title => "输出日期";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();
        var d = new DateTime(2026, 12, 8);
        var inv = CultureInfo.InvariantCulture;

        sb.AppendLine("格式化输出：");
        sb.AppendLine("  yyyy-MM-dd      → " + d.ToString("yyyy-MM-dd", inv));
        sb.AppendLine("  yyyy/MM/dd      → " + d.ToString("yyyy/MM/dd", inv));
        sb.AppendLine("  dd-MM-yyyy      → " + d.ToString("dd-MM-yyyy", inv));
        sb.AppendLine("  MMM d, yyyy     → " + d.ToString("MMM d, yyyy", inv));
        sb.AppendLine("  dddd            → " + d.ToString("dddd", inv));

        sb.AppendLine();
        sb.AppendLine("严格解析（ParseExact，格式不符就抛异常）：");
        (string Input, string Format)[] cases =
        [
            ("2026-12-08", "yyyy-MM-dd"),
            ("08/12/2026", "dd/MM/yyyy"),
            ("20261208",   "yyyyMMdd"),
        ];
        foreach (var (input, fmt) in cases)
        {
            var parsed = DateTime.ParseExact(input, fmt, inv);
            sb.AppendLine($"  \"{input}\" + \"{fmt}\" → {parsed:yyyy-MM-dd} ({(parsed == d ? "等于目标" : "不等")})");
        }

        sb.AppendLine();
        sb.AppendLine("容错解析（TryParseExact，失败不抛异常，适合用户输入）：");
        var formats = new[] { "yyyy-MM-dd", "yyyy/MM/dd", "yyyyMMdd", "dd.MM.yyyy" };
        foreach (var input in new[] { "2026-12-08", "2026/12/08", "20261208", "08.12.2026", "12-08-2026" })
        {
            if (DateTime.TryParseExact(input, formats, inv, DateTimeStyles.None, out var ok))
                sb.AppendLine($"  \"{input}\" → {ok:yyyy-MM-dd}  ✓");
            else
                sb.AppendLine($"  \"{input}\" → 解析失败  ✗（不在允许的格式列表里）");
        }

        return sb.ToString().TrimEnd();
    }
}
