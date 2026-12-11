using System.Globalization;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 016 题 · 输出日期
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case016;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case016
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();
        var d = new DateTime(2026, 12, 8);
        var inv = CultureInfo.InvariantCulture;

        ShowCaptured(sb, "格式化输出：");
        ShowCaptured(sb, "  yyyy-MM-dd      → " + d.ToString("yyyy-MM-dd", inv));
        ShowCaptured(sb, "  yyyy/MM/dd      → " + d.ToString("yyyy/MM/dd", inv));
        ShowCaptured(sb, "  dd-MM-yyyy      → " + d.ToString("dd-MM-yyyy", inv));
        ShowCaptured(sb, "  MMM d, yyyy     → " + d.ToString("MMM d, yyyy", inv));
        ShowCaptured(sb, "  dddd            → " + d.ToString("dddd", inv));

        ShowCaptured(sb);
        ShowCaptured(sb, "严格解析（ParseExact，格式不符就抛异常）：");
        (string Input, string Format)[] cases =
        [
            ("2026-12-08", "yyyy-MM-dd"),
            ("08/12/2026", "dd/MM/yyyy"),
            ("20261208",   "yyyyMMdd"),
        ];
        foreach (var (input, fmt) in cases)
        {
            var parsed = DateTime.ParseExact(input, fmt, inv);
            ShowCaptured(sb, $"  \"{input}\" + \"{fmt}\" → {parsed:yyyy-MM-dd} ({(parsed == d ? "等于目标" : "不等")})");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "容错解析（TryParseExact，失败不抛异常，适合用户输入）：");
        var formats = new[] { "yyyy-MM-dd", "yyyy/MM/dd", "yyyyMMdd", "dd.MM.yyyy" };
        foreach (var input in new[] { "2026-12-08", "2026/12/08", "20261208", "08.12.2026", "12-08-2026" })
        {
            if (DateTime.TryParseExact(input, formats, inv, DateTimeStyles.None, out var ok))
                ShowCaptured(sb, $"  \"{input}\" → {ok:yyyy-MM-dd}  ✓");
            else
                ShowCaptured(sb, $"  \"{input}\" → 解析失败  ✗（不在允许的格式列表里）");
        }
    }
}
