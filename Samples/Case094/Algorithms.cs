using System.Globalization;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 094 题 · time 模块IV
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case094;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case094
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();
        var dt = new DateTime(2026, 12, 8, 17, 5, 9, 123, DateTimeKind.Local);
        var inv = CultureInfo.InvariantCulture;

        ShowCaptured(sb, $"样例：{dt:O}");
        ShowCaptured(sb);

        ShowCaptured(sb, "格式符号逐个演示（单个字母的 M/d/H/h/m/s 在 .NET 里会被当成「标准格式说明符」，");
        ShowCaptured(sb, "必须加 % 前缀才能当自定义格式，例如 %M 而非 M —— 这是最容易踩的坑）：");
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
            ShowCaptured(sb, $"  {pattern,-6} {meaning,-34} → {dt.ToString(safe, inv)}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "常用组合：");
        ShowCaptured(sb, $"  yyyy-MM-dd              → {dt.ToString("yyyy-MM-dd", inv)}");
        ShowCaptured(sb, $"  yyyy-MM-dd HH:mm:ss     → {dt.ToString("yyyy-MM-dd HH:mm:ss", inv)}");
        ShowCaptured(sb, $"  yyyy-MM-ddTHH:mm:ssK    → {dt.ToString("yyyy-MM-dd'T'HH:mm:ssK", inv)}");
        ShowCaptured(sb, $"  ISO 8601（O）           → {dt.ToString("O", inv)}");
        ShowCaptured(sb, $"  中文习惯                → {dt.ToString("yyyy年M月d日 HH:mm", CultureInfo.GetCultureInfo("zh-CN"))}");

        ShowCaptured(sb);
        ShowCaptured(sb, "UTC 与本地互转（跨时区不变形的前提）：");
        var utc = dt.ToUniversalTime();
        ShowCaptured(sb, $"  本地 {dt:yyyy-MM-dd HH:mm zzz} → UTC {utc:yyyy-MM-dd HH:mm}（Kind={utc.Kind}）");
        ShowCaptured(sb, $"  再转回本地 → {utc.ToLocalTime():yyyy-MM-dd HH:mm zzz}");

        ShowCaptured(sb);
        ShowCaptured(sb, "目标时区换算（TimeZoneInfo）：");
        foreach (var id in new[] { "Asia/Shanghai", "UTC", "America/New_York", "Europe/London" })
        {
            try
            {
                var tz = TimeZoneInfo.FindSystemTimeZoneById(id);
                var converted = TimeZoneInfo.ConvertTime(utc, tz);
                ShowCaptured(sb, $"  {id,-20} → {converted:yyyy-MM-dd HH:mm}  ({tz.BaseUtcOffset})");
            }
            catch (TimeZoneNotFoundException)
            {
                ShowCaptured(sb, $"  {id,-20} → 本机缺少该时区数据");
            }
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "注意：Linux 用 IANA 名（Asia/Shanghai），Windows 老版本用 \"China Standard Time\"。");
        ShowCaptured(sb, ".NET 6+ 在 Windows 上也接受 IANA 名（自动映射），但跨平台部署时最好用 ID 表兜底。");
    }
}
