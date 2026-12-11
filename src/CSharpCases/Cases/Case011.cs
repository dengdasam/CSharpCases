using System.Numerics;

namespace CSharpCases.Cases;

/// <summary>
/// 011 养兔子：古典兔子问题，每月兔子对数构成斐波那契数列，求第 N 个月。
/// 教学点：递归会指数爆炸、long 会溢出，改用 BigInteger 递推才是正解。
/// </summary>
public static class Case011
{
    public static string Number => "011";
    public static string Title => "养兔子";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("月份    兔子对数（Fibonacci）");
        foreach (var m in new[] { 1, 2, 3, 6, 12, 24, 36, 60, 100 })
            sb.AppendLine($"{m,4}    {Pairs(m)}");

        sb.AppendLine();
        sb.AppendLine($"第 93 个月的对数 {Pairs(93)} 已超过 long.MaxValue（{long.MaxValue}），");
        sb.AppendLine("所以本题必须用 BigInteger，用 long 会在 94 个月时静默溢出成负数。");

        sb.AppendLine();
        sb.AppendLine($"递推验证：pairs(100) = pairs(99) + pairs(98) → {Pairs(100) == Pairs(99) + Pairs(98)}");
        return sb.ToString().TrimEnd();
    }

    /// <summary>第 m 个月的对数，m 从 1 开始，结果序列为 1,1,2,3,5,...</summary>
    internal static BigInteger Pairs(int month)
    {
        if (month <= 0) return 0;
        BigInteger a = 1, b = 1;
        if (month <= 2) return 1;
        for (var i = 3; i <= month; i++) (a, b) = (b, a + b);
        return b;
    }
}
