namespace CSharpCases.Cases;

/// <summary>
/// 021 猴子偷桃：第一天吃一半多一个，第二天吃剩下的一半多一个……到第 10 天只剩 1 个，求最初有多少个。
/// 教学点：逆推 (prev = (cur + 1) * 2)；for 递减循环容易写错边界。
/// </summary>
public static class Case021
{
    public static string Number => "021";
    public static string Title => "猴子偷桃";

    private const int Days = 10;

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        sb.AppendLine("逆推过程（第 10 天早上剩 1 个）：");
        sb.AppendLine("  天次   当天吃之前应有   当天吃掉 = 一半+1");

        var cur = 1;
        var trace = new List<(int Day, int Before, int Eaten)>();
        for (var day = Days; day > 1; day--)
        {
            var before = (cur + 1) * 2;
            trace.Add((day - 1, before, before - cur));
            cur = before;
        }

        foreach (var (day, before, eaten) in trace.OrderBy(t => t.Day))
            sb.AppendLine($"  第{day,2}天   {before,10}   {eaten,10}");

        sb.AppendLine();
        sb.AppendLine($"最初桃子总数 = {Peaches(Days)}");

        // 正向验证一遍：按逆推值模拟，看第 10 天早上是否剩 1
        var remain = Peaches(Days);
        for (var d = 1; d < Days; d++) remain = remain / 2 - 1;
        sb.AppendLine($"正向验证：第 {Days} 天早上剩 {remain} 个，{(remain == 1 ? "✓" : "✗")}");
        return sb.ToString().TrimEnd();
    }

    /// <summary>第 days 天早上剩 1 个时，最初桃子数。</summary>
    internal static int Peaches(int days)
    {
        var n = 1;
        for (var i = 1; i < days; i++) n = (n + 1) * 2;
        return n;
    }
}
