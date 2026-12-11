using System.Globalization;

namespace CSharpCases.Cases;

/// <summary>
/// 094 time 模块IV：时间格式化与时区。
/// 教学点：格式化符号 y/M/d/H/h/m/s/f/tt/zzz 的含义、K 与 zzz 的区别、
/// 以及「UTC 存储 + 展示时本地化」的标准做法。
/// </summary>
public static class Case094
{
    public static string Number => "094";
    public static string Title => "time 模块IV";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();
        var dt = new DateTime(2026, 12, 8, 17, 5, 9, 123, DateTimeKind.Local);
        var inv = CultureInfo.InvariantCulture;

        sb.AppendLine($"样例：{dt:O}");
        sb.AppendLine();

        sb.AppendLine("格式符号逐个演示（单个字母的 M/d/H/h/m/s 在 .NET 里会被当成「标准格式说明符」，");
        sb.AppendLine("必须加 % 前缀才能当自定义格式，例如 %M 而非 M —— 这是最容易踩的坑）：");
        (string Pattern, string Meaning)[] fs =
        [
            ("yyyy",   "四位年"),
            ("yy",     "两位年"),
            ("MM",     "两位月"),
            ("%M",     "不补零月（单字母需 %）"),
            ("dd",     "两位日"),
            ("HH",     "24 小时制"),
            ("hh",     "12 小时制"),
            ("mm",     "分"),
            ("ss",     "秒"),
            ("fff",    "毫秒三位"),
            ("tt",     "AM/PM"),
            ("ddd",    "周几缩写"),
            ("dddd",   "周几全称"),
            ("zzz",    "时区偏移 +08:00"),
            ("%K",     "时区指示（Local → 空，Utc → Z；单字母必须 %K）"),
        ];

        foreach (var (pattern, meaning) in fs)
        {
            // 直接传单字母（M/H/s 等）会抛 FormatException，用 % 前缀规避
            var safe = pattern.Length == 2 && pattern[0] == '%' ? pattern : pattern;
            sb.AppendLine($"  {pattern,-6} {meaning,-34} → {dt.ToString(safe, inv)}");
        }

        sb.AppendLine();
        sb.AppendLine("常用组合：");
        sb.AppendLine($"  yyyy-MM-dd              → {dt.ToString("yyyy-MM-dd", inv)}");
        sb.AppendLine($"  yyyy-MM-dd HH:mm:ss     → {dt.ToString("yyyy-MM-dd HH:mm:ss", inv)}");
        sb.AppendLine($"  yyyy-MM-ddTHH:mm:ssK    → {dt.ToString("yyyy-MM-dd'T'HH:mm:ssK", inv)}");
        sb.AppendLine($"  ISO 8601（O）           → {dt.ToString("O", inv)}");
        sb.AppendLine($"  中文习惯                → {dt.ToString("yyyy年M月d日 HH:mm", CultureInfo.GetCultureInfo("zh-CN"))}");

        sb.AppendLine();
        sb.AppendLine("UTC 与本地互转（跨时区不变形的前提）：");
        var utc = dt.ToUniversalTime();
        sb.AppendLine($"  本地 {dt:yyyy-MM-dd HH:mm zzz} → UTC {utc:yyyy-MM-dd HH:mm}（Kind={utc.Kind}）");
        sb.AppendLine($"  再转回本地 → {utc.ToLocalTime():yyyy-MM-dd HH:mm zzz}");

        sb.AppendLine();
        sb.AppendLine("目标时区换算（TimeZoneInfo）：");
        foreach (var id in new[] { "Asia/Shanghai", "UTC", "America/New_York", "Europe/London" })
        {
            try
            {
                var tz = TimeZoneInfo.FindSystemTimeZoneById(id);
                var converted = TimeZoneInfo.ConvertTime(utc, tz);
                sb.AppendLine($"  {id,-20} → {converted:yyyy-MM-dd HH:mm}  ({tz.BaseUtcOffset})");
            }
            catch (TimeZoneNotFoundException)
            {
                sb.AppendLine($"  {id,-20} → 本机缺少该时区数据");
            }
        }

        sb.AppendLine();
        sb.AppendLine("注意：Linux 用 IANA 名（Asia/Shanghai），Windows 老版本用 \"China Standard Time\"。");
        sb.AppendLine(".NET 6+ 在 Windows 上也接受 IANA 名（自动映射），但跨平台部署时最好用 ID 表兜底。");

        return sb.ToString().TrimEnd();
    }
}
