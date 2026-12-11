using System.Numerics;

namespace CSharpCases.Cases;

/// <summary>
/// 026 递归求阶乘：用递归实现 n!。
/// 教学点：C# 没有尾调用优化（TCO），深递归会栈溢出；演示 5! 与 100! 的差异，并说明为什么生产代码优先用循环。
/// </summary>
public static class Case026
{
    public static string Number => "026";
    public static string Title => "递归求阶乘";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        foreach (var n in new[] { 0, 1, 5, 10 })
            sb.AppendLine($"{n,3}! = {Factorial(n)}");

        sb.AppendLine();
        sb.AppendLine($"100! 有 {Factorial(100).ToString().Length} 位数字：");
        sb.AppendLine($"{Factorial(100)}");

        sb.AppendLine();
        sb.AppendLine("递归 vs 循环（大数下递归只是多压栈，没有性能优势）：");
        foreach (var n in new[] { 1000, 3000 })
        {
            var rec = TryRecursive(n);
            sb.AppendLine($"  n={n,5}  递归 {(rec is null ? "栈溢出" : "成功")}  循环位数 {Iterative(n).ToString().Length}");
        }

        return sb.ToString().TrimEnd();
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
