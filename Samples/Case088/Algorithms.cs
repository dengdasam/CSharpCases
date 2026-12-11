using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 088 题 · 打印星号
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case088;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case088
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        ShowCaptured(sb, "1. 直角三角形：");
        foreach (var line in RightTriangle(5))
        ShowCaptured(sb, "   " + line);

        ShowCaptured(sb);
        ShowCaptured(sb, "2. 等腰三角形：");
        foreach (var line in Isosceles(5))
        ShowCaptured(sb, "   " + line);

        ShowCaptured(sb);
        ShowCaptured(sb, "3. 空心正方形（4×4）：");
        foreach (var line in HollowSquare(4))
        ShowCaptured(sb, "   " + line);

        ShowCaptured(sb);
        ShowCaptured(sb, "4. 沙漏：");
        foreach (var line in Hourglass(5))
        ShowCaptured(sb, "   " + line);

        ShowCaptured(sb);
        ShowCaptured(sb, "5. 金字塔（连续星号 + 阶梯）：");
        foreach (var line in Pyramid(5))
        ShowCaptured(sb, "   " + line);
    }

    internal static List<string> RightTriangle(int n) =>
            Enumerable.Range(1, n).Select(i => new string('*', i)).ToList();

    internal static List<string> Isosceles(int n) =>
        Enumerable.Range(1, n).Select(i => new string(' ', n - i) + new string('*', 2 * i - 1)).ToList();

    internal static List<string> HollowSquare(int n)
    {
        var lines = new List<string>();
        for (var i = 0; i < n; i++)
        {
            if (i == 0 || i == n - 1) lines.Add(new string('*', n));
            else lines.Add("*" + new string(' ', n - 2) + "*");
        }
        return lines;
    }

    internal static List<string> Hourglass(int n)
        {
            var lines = new List<string>();
            for (var i = n; i >= 1; i--) lines.Add(new string(' ', n - i) + new string('*', 2 * i - 1));
            for (var i = 2; i <= n; i++) lines.Add(new string(' ', n - i) + new string('*', 2 * i - 1));
            return lines;
        }

    internal static List<string> Pyramid(int n) =>
            Enumerable.Range(1, n).Select(i => new string(' ', n - i) + string.Concat(Enumerable.Repeat("* ", i))).ToList();
}
