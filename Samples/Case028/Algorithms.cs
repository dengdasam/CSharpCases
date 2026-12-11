using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 028 题 · 递归求等差数列
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case028;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case028
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        foreach (var n in new[] { 10, 100, 1000 })
        {
            var rec = SumRecursive(n);
            var formula = SumFormula(n);
            var linq = Enumerable.Range(1, n).Sum();
            ShowCaptured(sb, $"1+2+...+{n,-5} 递归={rec,-10} 公式={formula,-10} LINQ={linq,-10} {(rec == formula && formula == linq ? "✓" : "✗")}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "一般等差数列 a, a+d, a+2d, ... 前 n 项和：");
        foreach (var (a, d, n) in new[] { (1, 1, 100), (2, 3, 10), (5, -1, 5) })
        {
            var byLoop = SumArithmetic(a, d, n);
            var byFormula = n * (2L * a + (n - 1) * d) / 2;
            ShowCaptured(sb, $"  a={a}, d={d}, n={n} → 循环 {byLoop}，公式 {byFormula}，一致={byLoop == byFormula}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "注意：n=100000 时递归会占 10 万层栈，实测改用公式/循环，几个数量级的差距。");
    }

    internal static long SumRecursive(int n) => n <= 1 ? n : n + SumRecursive(n - 1);

    internal static long SumFormula(int n) => (long)n * (n + 1) / 2;

    internal static long SumArithmetic(int a, int d, int n)
    {
        long sum = 0;
        for (var i = 0; i < n; i++) sum += a + (long)i * d;
        return sum;
    }
}
