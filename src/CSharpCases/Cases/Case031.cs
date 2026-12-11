namespace CSharpCases.Cases;

/// <summary>
/// 031 字母识词：输入某天是星期几，判断这一天往前/往后推若干天是星期几。
/// 教学点：DayOfWeek 枚举值是 Sunday=0，和中文「星期一=1」差位；用 (int) 映射时要显式换算。
/// </summary>
public static class Case031
{
    public static string Number => "031";
    public static string Title => "字母识词";

    private static readonly string[] Names = ["日", "一", "二", "三", "四", "五", "六"];

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        sb.AppendLine("DayOfWeek 枚举与中文星期映射：");
        foreach (var d in Enum.GetValues<DayOfWeek>())
            sb.AppendLine($"  {d,-10} (int)={(int)d}  → 星期{Names[(int)d]}   ISO 编号={IsoNumber(d)}");

        sb.AppendLine();
        sb.AppendLine("推进 100 天后的星期（今天按固定日期 2026-12-08 算，周二）：");
        var today = new DateTime(2026, 12, 8);
        sb.AppendLine($"  今天 {today:yyyy-MM-dd} 是星期{Names[(int)today.DayOfWeek]}");
        foreach (var offset in new[] { 1, 7, 30, 100, 365 })
        {
            var target = today.AddDays(offset);
            sb.AppendLine($"  +{offset,4} 天 → {target:yyyy-MM-dd} 星期{Names[(int)target.DayOfWeek]}");
        }

        sb.AppendLine();
        sb.AppendLine("业务代码常直接用 DayOfWeek 做英文输出：");
        sb.AppendLine($"  {today:yyyy-MM-dd} = {today.DayOfWeek}（枚举名）");
        sb.AppendLine($"  想显示 ISO 周几（周一=1）要自己转：{IsoNumber(today.DayOfWeek)}");

        return sb.ToString().TrimEnd();
    }

    /// <summary>ISO 8601：周一 = 1 … 周日 = 7。</summary>
    internal static int IsoNumber(DayOfWeek day) => day == DayOfWeek.Sunday ? 7 : (int)day;

    internal static string ChineseName(DayOfWeek day) => "星期" + Names[(int)day];
}
