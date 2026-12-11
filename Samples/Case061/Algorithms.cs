using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 061 题 · 杨辉三角
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case061;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case061
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();
        const int n = 10;

        ShowCaptured(sb, $"前 {n} 行（二维数组版）：");
        var grid = BuildGrid(n);
        for (var i = 0; i < n; i++)
        {
            var row = string.Join("  ", Enumerable.Range(0, i + 1).Select(j => grid[i, j].ToString().PadLeft(4)));
            ShowCaptured(sb, new string(' ', (n - i - 1) * 2) + row);
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "单行滚动版（只占 O(n) 内存）：");
        foreach (var row in Roll(n).Take(5))
            ShowCaptured(sb, "  " + string.Join("  ", row.Select(v => v.ToString().PadLeft(4))));

        ShowCaptured(sb);
        ShowCaptured(sb, $"两种解法一致：{GridRows(n).SequenceEqual(Roll(n))}");

        ShowCaptured(sb);
        ShowCaptured(sb, "性质抽查（第 n 行 = 二项式系数 C(n-1, k)）：");
        var last = Roll(n).Last().ToList();
        for (var k = 0; k < last.Count; k++)
            if (k <= 3 || k >= last.Count - 2)
                ShowCaptured(sb, $"  C({n - 1},{k}) = {last[k]}，与 Binomial({n - 1},{k}) = {Binomial(n - 1, k)} 一致={last[k] == Binomial(n - 1, k)}");

        ShowCaptured(sb, $"  行和 = {last.Sum()}，应为 2^{n - 1} = {1L << (n - 1)}");
    }

    internal static int[,] BuildGrid(int n)
        {
            var g = new int[n, n];
            for (var i = 0; i < n; i++)
            {
                g[i, 0] = 1;
                g[i, i] = 1;
                for (var j = 1; j < i; j++) g[i, j] = g[i - 1, j - 1] + g[i - 1, j];
            }
            return g;
        }

    internal static IEnumerable<int[]> GridRows(int n)
        {
            var g = BuildGrid(n);
            for (var i = 0; i < n; i++) yield return Enumerable.Range(0, i + 1).Select(j => g[i, j]).ToArray();
        }

    /// <summary>单行滚动：从右往左加，避免覆盖还没用到的值。</summary>
        internal static IEnumerable<int[]> Roll(int n)
        {
            var row = new int[n];
            for (var i = 0; i < n; i++)
            {
                row[i] = 1;
                for (var j = i - 1; j >= 1; j--) row[j] += row[j - 1];
                yield return row.Take(i + 1).ToArray();
            }
        }

    internal static long Binomial(int n, int k)
        {
            long r = 1;
            for (var i = 0; i < k; i++) r = r * (n - i) / (i + 1);
            return r;
        }
}
