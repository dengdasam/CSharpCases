namespace CSharpCases.Cases;

/// <summary>
/// 004 这天第几天：输入年月日，判断是这一年的第几天。
/// 教学点：DateTime.DayOfYear 一行搞定 vs 手写累加（闰年判断）两相对照。
/// </summary>
public static class Case004
{
    public static string Number => "004";
    public static string Title => "这天第几天";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("日期            内置 DayOfYear   手写累加   一致");

        (int Y, int M, int D)[] samples =
        [
            (2024, 1, 1), (2024, 2, 29), (2024, 12, 31),
            (2023, 3, 1), (2025, 7, 15), (1900, 3, 1), (2000, 3, 1),
        ];

        foreach (var (y, m, d) in samples)
        {
            var builtin = new DateTime(y, m, d).DayOfYear;
            var manual = ManualDayOfYear(y, m, d);
            sb.AppendLine($"{y}-{m:D2}-{d:D2}      {builtin,6}          {manual,6}     {(builtin == manual ? "✓" : "✗")}");
        }

        sb.AppendLine();
        sb.AppendLine("1900-03-01 = 60（平年），2000-03-01 = 61（闰年，能被 400 整除），验证世纪年规则。");
        return sb.ToString().TrimEnd();
    }

    /// <summary>手写：累加前面月份的天数，2 月按闰年给 29。</summary>
    internal static int ManualDayOfYear(int year, int month, int day)
    {
        int[] days = [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31];
        var sum = day;
        for (var i = 0; i < month - 1; i++) sum += days[i];
        if (month > 2 && IsLeapYear(year)) sum++;
        return sum;
    }

    /// <summary>闰年：能被 4 整除且（不能被 100 整除 或 能被 400 整除）。</summary>
    internal static bool IsLeapYear(int y) => (y % 4 == 0 && y % 100 != 0) || y % 400 == 0;
}
