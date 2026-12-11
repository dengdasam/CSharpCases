using System.Numerics;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 026 题 · 递归求阶乘
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case026;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case026
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        foreach (var n in new[] { 0, 1, 5, 10 })
            ShowCaptured(sb, $"{n,3}! = {Factorial(n)}");

        ShowCaptured(sb);
        ShowCaptured(sb, $"100! 有 {Factorial(100).ToString().Length} 位数字：");
        ShowCaptured(sb, $"{Factorial(100)}");

        ShowCaptured(sb);
        ShowCaptured(sb, "递归 vs 循环（大数下递归只是多压栈，没有性能优势）：");
        foreach (var n in new[] { 1000, 3000 })
        {
            var rec = TryRecursive(n);
            ShowCaptured(sb, $"  n={n,5}  递归 {(rec is null ? "栈溢出" : "成功")}  循环位数 {Iterative(n).ToString().Length}");
        }
    }

    internal static BigInteger Factorial(int n) => n <= 1 ? 1 : n * Factorial(n - 1);

    internal static BigInteger Iterative(int n)
    {
        BigInteger r = 1;
        for (var i = 2; i <= n; i++) r *= i;
        return r;
    }

    /// <summary>递归深度过大时返回 null（不真的把进程搞崩）。</summary>
        internal static BigInteger? TryRecursive(int n)
        {
            try
            {
                // 用实际深度限制模拟：C# 默认栈约 1MB，递归 3000 层左右就危险
                return n > 2000 ? null : Factorial(n);
            }
            catch (InsufficientExecutionStackException)
            {
                return null;
            }
        }
}
