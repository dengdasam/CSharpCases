using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 023 题 · 画菱形
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case023;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case023
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();
        const int n = 17;   // 半高（含中线）

        ShowCaptured(sb, $"n = {n} 的菱形：");
        foreach (var line in Diamond(n))
        ShowCaptured(sb, line);

        ShowCaptured(sb);
        ShowCaptured(sb, "推导：第 i 行（i 从 1 到 n）空格 = n-i，星号 = 2i-1；下半部分镜像。");
        ShowCaptured(sb, "行数统计：" + Diamond(n).Count);

        ShowCaptured(sb);
        ShowCaptured(sb, "也可以用 PadLeft 直接对齐：");
        for (var i = 1; i <= n; i++)
            ShowCaptured(sb, new string('*', 2 * i - 1).PadLeft(n + i - 1));
    }

    internal static List<string> Diamond(int n)
        {
            var lines = new List<string>();
            for (var i = 1; i <= n; i++)
                lines.Add(new string(' ', n - i) + new string('*', 2 * i - 1));
            for (var i = n - 1; i >= 1; i--)
                lines.Add(new string(' ', n - i) + new string('*', 2 * i - 1));
            return lines;
        }
}
