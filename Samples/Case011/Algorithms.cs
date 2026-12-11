using System.Numerics;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 011 题 · 养兔子
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case011;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case011
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();
        ShowCaptured(sb, "月份    兔子对数（Fibonacci）");
        foreach (var m in new[] { 1, 2, 3, 6, 12, 24, 36, 60, 100 })
            ShowCaptured(sb, $"{m,4}    {Pairs(m)}");

        ShowCaptured(sb);
        ShowCaptured(sb, $"第 93 个月的对数 {Pairs(93)} 已超过 long.MaxValue（{long.MaxValue}），");
        ShowCaptured(sb, "所以本题必须用 BigInteger，用 long 会在 94 个月时静默溢出成负数。");

        ShowCaptured(sb);
        ShowCaptured(sb, $"递推验证：pairs(100) = pairs(99) + pairs(98) → {Pairs(100) == Pairs(99) + Pairs(98)}");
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
