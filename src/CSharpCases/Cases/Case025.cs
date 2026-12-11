using System.Numerics;

namespace CSharpCases.Cases;

/// <summary>
/// 025 阶乘求和：求 1! + 2! + ... + 20!。
/// 教学点：20! 约 2.43e18，已超 long.MaxValue（9.22e18 内的 20! 恰好…超出），必须 BigInteger；
/// 同时演示「边乘边加」一次遍历 vs 逐项求阶乘再累加的复杂度差异。
/// </summary>
public static class Case025
{
    public static string Number => "025";
    public static string Title => "阶乘求和";

    private const int N = 20;

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        sb.AppendLine("n      n!                        累计 1!+...+n!");
        BigInteger fact = 1, sum = 0;
        for (var i = 1; i <= N; i++)
        {
            fact *= i;
            sum += fact;
            if (i <= 5 || i % 5 == 0)
                sb.AppendLine($"{i,2}   {fact,-26} {sum}");
        }

        sb.AppendLine();
        sb.AppendLine($"结果 1!+2!+...+{N}! = {sum}");
        sb.AppendLine($"long.MaxValue = {long.MaxValue}");
        sb.AppendLine($"20! = {fact}，超出 long 上限 {fact > long.MaxValue}");

        sb.AppendLine();
        // 逐项独立求阶乘的写法，复杂度 O(n²)，对比用
        BigInteger slow = 0;
        for (var i = 1; i <= N; i++) slow += Factorial(i);
        sb.AppendLine($"逐项独立求阶乘的结果：{slow}");
        sb.AppendLine($"两种写法一致：{slow == sum}");

        return sb.ToString().TrimEnd();
    }

    internal static BigInteger Factorial(int n)
    {
        BigInteger r = 1;
        for (var i = 2; i <= n; i++) r *= i;
        return r;
    }
}
