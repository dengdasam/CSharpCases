using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 031 题 · 字母识词
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case031;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case031
{
    private static readonly string[] Names = ["日", "一", "二", "三", "四", "五", "六"];

    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        ShowCaptured(sb, "DayOfWeek 枚举与中文星期映射：");
        foreach (var d in Enum.GetValues<DayOfWeek>())
            ShowCaptured(sb, $"  {d,-10} (int)={(int)d}  → 星期{Names[(int)d]}   ISO 编号={IsoNumber(d)}");

        ShowCaptured(sb);
        ShowCaptured(sb, "推进 100 天后的星期（今天按固定日期 2026-12-08 算，周二）：");
        var today = new DateTime(2026, 12, 8);
        ShowCaptured(sb, $"  今天 {today:yyyy-MM-dd} 是星期{Names[(int)today.DayOfWeek]}");
        foreach (var offset in new[] { 1, 7, 30, 100, 365 })
        {
            var target = today.AddDays(offset);
            ShowCaptured(sb, $"  +{offset,4} 天 → {target:yyyy-MM-dd} 星期{Names[(int)target.DayOfWeek]}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "业务代码常直接用 DayOfWeek 做英文输出：");
        ShowCaptured(sb, $"  {today:yyyy-MM-dd} = {today.DayOfWeek}（枚举名）");
        ShowCaptured(sb, $"  想显示 ISO 周几（周一=1）要自己转：{IsoNumber(today.DayOfWeek)}");
    }

    /// <summary>ISO 8601：周一 = 1 … 周日 = 7。</summary>
        internal static int IsoNumber(DayOfWeek day) => day == DayOfWeek.Sunday ? 7 : (int)day;

    internal static string ChineseName(DayOfWeek day) => "星期" + Names[(int)day];
}
