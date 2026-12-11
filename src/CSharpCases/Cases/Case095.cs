using System.Globalization;

namespace CSharpCases.Cases;

/// <summary>
/// 095 转换时间格式：在多种时间格式之间转换。
/// 教学点：ParseExact 严格、TryParseExact 容错、TryParse 宽松；
/// 多格式数组是处理「用户可能输入任意格式」的标准做法。
/// </summary>
public static class Case095
{
    public static string Number => "095";
    public static string Title => "转换时间格式";

    // 允许的输入格式，按优先级排列
    private static readonly string[] Formats =
    [
        "yyyy-MM-dd HH:mm:ss",
        "yyyy-MM-dd HH:mm",
        "yyyy-MM-dd",
        "yyyy/MM/dd HH:mm:ss",
        "yyyy/MM/dd",
        "yyyyMMddHHmmss",
        "yyyyMMdd",
        "dd/MM/yyyy",
        "MM/dd/yyyy",
        "yyyy年M月d日 HH时mm分",
        "yyyy-MM-ddTHH:mm:ss",
        "yyyy-MM-ddTHH:mm:ssK",
    ];

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();
        var inv = CultureInfo.InvariantCulture;

        sb.AppendLine("输入                         解析结果                 输出统一格式");
        sb.AppendLine("-----------------------------------------------------------------------");

        string[] inputs =
        [
            "2026-12-08 17:30:00",
            "2026-12-08",
            "2026/12/08",
            "20261208",
            "20261208173000",
            "08/12/2026",
            "2026年12月8日 17时30分",
            "2026-12-08T17:30:00Z",
            "2026-13-45",          // 非法日期
            "not a date",          // 完全不是日期
        ];

        foreach (var input in inputs)
        {
            if (DateTime.TryParseExact(input, Formats, inv, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var parsed))
                sb.AppendLine($"{input,-28} {parsed:yyyy-MM-dd HH:mm:ss}        {parsed.ToUniversalTime():yyyy-MM-dd'T'HH:mm:ss'Z'}");
            else if (DateTime.TryParse(input, inv, DateTimeStyles.None, out var loose))
                sb.AppendLine($"{input,-28} {loose:yyyy-MM-dd HH:mm:ss}（宽松解析命中）  {loose:yyyy-MM-dd'T'HH:mm:ss'Z'}");
            else
                sb.AppendLine($"{input,-28} 解析失败");
        }

        sb.AppendLine();
        sb.AppendLine($"允许的格式共 {Formats.Length} 种：");
        foreach (var f in Formats) sb.AppendLine($"  {f}");

        sb.AppendLine();
        sb.AppendLine("格式转换（把一种格式改写成另一种）：");
        var src = "2026/12/08 17:30:00";
        var dt = DateTime.ParseExact(src, "yyyy/MM/dd HH:mm:ss", inv);
        sb.AppendLine($"  \"{src}\" → \"{dt:yyyy-MM-dd HH:mm:ss}\" → \"{dt:dd MMM yyyy, HH:mm}\"（英文月份）");

        sb.AppendLine();
        sb.AppendLine("三个 API 的严格程度：");
        sb.AppendLine("  ParseExact     最严，格式必须完全匹配，失败抛 FormatException");
        sb.AppendLine("  TryParseExact  同上但不抛，返回 bool —— 处理用户输入首选");
        sb.AppendLine("  TryParse       最宽松，能识别区域文化格式，但也最容易「猜错」");
        sb.AppendLine();
        sb.AppendLine("陷阱：\"08/12/2026\" 在 dd/MM 和 MM/dd 两种格式下都能解析，结果差 4 个月；");
        sb.AppendLine("      格式列表有歧义时，TryParseExact 会按数组顺序取第一个匹配项 —— 顺序即语义。");

        return sb.ToString().TrimEnd();
    }
}
