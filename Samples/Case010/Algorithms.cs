using System.Globalization;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 010 题 · 给人看的时间
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case010;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case010
{
    public static void Run()
    {
        var now = new DateTime(2026, 12, 8, 17, 5, 9, DateTimeKind.Local);
        var sb = new System.Text.StringBuilder();

        ShowCaptured(sb, "固定样例时间：" + now.ToString("O", CultureInfo.InvariantCulture));
        ShowCaptured(sb);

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

        ShowCaptured(sb, "格式串                 输出");
        foreach (var (label, fmt) in patterns)
        {
            var text = fmt.Length == 0
                ? now.ToString()
                : now.ToString(fmt, CultureInfo.InstalledUICulture);
            ShowCaptured(sb, $"{label,-22} {text}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "改用固定 CultureInfo.InvariantCulture（跨机结果一致）：");
        ShowCaptured(sb, "  " + now.ToString("F", CultureInfo.InvariantCulture));
        ShowCaptured(sb, "  " + now.ToString("ddd dddd", CultureInfo.InvariantCulture));
    }
}
