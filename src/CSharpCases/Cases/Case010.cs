using System.Globalization;

namespace CSharpCases.Cases;

/// <summary>
/// 010 给人看的时间：把时间格式化成易读形式。
/// 教学点：DateTime 标准格式串（"F"/"s"/"O"）与自定义格式串的取舍；
/// 跨机一致要显式传 CultureInfo.InvariantCulture，否则中文机器会输出「2026年12月8日」。
/// </summary>
public static class Case010
{
    public static string Number => "010";
    public static string Title => "给人看的时间";

    public static string Run()
    {
        var now = new DateTime(2026, 12, 8, 17, 5, 9, DateTimeKind.Local);
        var sb = new System.Text.StringBuilder();

        sb.AppendLine("固定样例时间：" + now.ToString("O", CultureInfo.InvariantCulture));
        sb.AppendLine();

        (string Label, string Format)[] patterns =
        [
            ("默认 ToString()", ""),
            ("yyyy-MM-dd",        "yyyy-MM-dd"),
            ("yyyy年M月d日",       "yyyy年M月d日"),
            ("HH:mm:ss",          "HH:mm:ss"),
            ("hh:mm:ss tt",       "hh:mm:ss tt"),
            ("yyyy-MM-dd HH:mm:ss","yyyy-MM-dd HH:mm:ss"),
            ("ddd / dddd",        "ddd / dddd"),
            ("完整日期时间 (F)",    "F"),
            ("可排序 (s)",         "s"),
            ("往返 (O)",           "O"),
        ];

        sb.AppendLine("格式串                 输出");
        foreach (var (label, fmt) in patterns)
        {
            var text = fmt.Length == 0
                ? now.ToString()
                : now.ToString(fmt, CultureInfo.InstalledUICulture);
            sb.AppendLine($"{label,-22} {text}");
        }

        sb.AppendLine();
        sb.AppendLine("改用固定 CultureInfo.InvariantCulture（跨机结果一致）：");
        sb.AppendLine("  " + now.ToString("F", CultureInfo.InvariantCulture));
        sb.AppendLine("  " + now.ToString("ddd dddd", CultureInfo.InvariantCulture));

        return sb.ToString().TrimEnd();
    }
}
