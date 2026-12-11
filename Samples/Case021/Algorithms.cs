using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 021 题 · 猴子偷桃
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case021;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case021
{
    private const int Days = 10;

    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        ShowCaptured(sb, "逆推过程（第 10 天早上剩 1 个）：");
        ShowCaptured(sb, "  天次   当天吃之前应有   当天吃掉 = 一半+1");

        var cur = 1;
        var trace = new List<(int Day, int Before, int Eaten)>();
        for (var day = Days; day > 1; day--)
        {
            var before = (cur + 1) * 2;
            trace.Add((day - 1, before, before - cur));
            cur = before;
        }

        foreach (var (day, before, eaten) in trace.OrderBy(t => t.Day))
            ShowCaptured(sb, $"  第{day,2}天   {before,10}   {eaten,10}");

        ShowCaptured(sb);
        ShowCaptured(sb, $"最初桃子总数 = {Peaches(Days)}");

        // 正向验证一遍：按逆推值模拟，看第 10 天早上是否剩 1
        var remain = Peaches(Days);
        for (var d = 1; d < Days; d++) remain = remain / 2 - 1;
        ShowCaptured(sb, $"正向验证：第 {Days} 天早上剩 {remain} 个，{(remain == 1 ? "✓" : "✗")}");
    }

    /// <summary>第 days 天早上剩 1 个时，最初桃子数。</summary>
        internal static int Peaches(int days)
        {
            var n = 1;
            for (var i = 1; i < days; i++) n = (n + 1) * 2;
            return n;
        }
}
