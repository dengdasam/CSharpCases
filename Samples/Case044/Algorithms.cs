using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 044 题 · 矩阵相加
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case044;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case044
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();
        int[,] a =
        {
            { 1, 2, 3 },
            { 4, 5, 6 },
        };
        int[,] b =
        {
            { 10, 20, 30 },
            { 40, 50, 60 },
        };

        ShowCaptured(sb, "矩阵 A：");
        ShowCaptured(sb, Print(a));
        ShowCaptured(sb, "矩阵 B：");
        ShowCaptured(sb, Print(b));

        var sum = Add(a, b);
        ShowCaptured(sb, "A + B：");
        ShowCaptured(sb, Print(sum));

        ShowCaptured(sb);
        ShowCaptured(sb, $"维度：A 是 {a.GetLength(0)}×{a.GetLength(1)}，a.Length = {a.Length}（元素总数，不是行数！）");

        // 尺寸不符时必须显式抛异常
        int[,] c = { { 1, 2 }, { 3, 4 }, { 5, 6 } };
        try
        {
            Add(a, c);
        }
        catch (ArgumentException ex)
        {
            ShowCaptured(sb, $"尺寸不匹配时抛异常：{ex.Message}");
        }
    }

    internal static int[,] Add(int[,] x, int[,] y)
        {
            if (x.GetLength(0) != y.GetLength(0) || x.GetLength(1) != y.GetLength(1))
                throw new ArgumentException($"矩阵尺寸不一致：{x.GetLength(0)}×{x.GetLength(1)} vs {y.GetLength(0)}×{y.GetLength(1)}");

            var rows = x.GetLength(0);
            var cols = x.GetLength(1);
            var result = new int[rows, cols];
            for (var i = 0; i < rows; i++)
            for (var j = 0; j < cols; j++)
                result[i, j] = x[i, j] + y[i, j];
            return result;
        }

    internal static string Print(int[,] m)
        {
            var sb = new System.Text.StringBuilder();
            for (var i = 0; i < m.GetLength(0); i++)
            {
                sb.Append("  ");
                for (var j = 0; j < m.GetLength(1); j++) sb.Append($"{m[i, j],5}");
                sb.AppendLine();
            }
            return sb.ToString().TrimEnd();
        }
}
