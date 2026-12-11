using System.Numerics;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 006 题 · 斐波那契数列
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case006;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case006
{
    private const int N = 20;

    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        var loop = Loop(N);
        ShowCaptured(sb, $"递推（循环）前 {N} 项：");
        ShowCaptured(sb, string.Join(" ", loop));

        var recursive = Enumerable.Range(1, N).Select(i => Recursive(i)).ToArray();
        ShowCaptured(sb, $"递归结果一致：{loop.SequenceEqual(recursive)}");

        var span = new long[N];
        FillWithSpan(span);
        ShowCaptured(sb, $"Span 填表一致：{loop.Select(x => (long)x).SequenceEqual(span)}");

        // 第 93 项超出 long（9.22e18），演示 BigInteger
        ShowCaptured(sb);
        ShowCaptured(sb, $"long 上限 {long.MaxValue}，第 93 项已溢出；改用 BigInteger：");
        ShowCaptured(sb, $"F(93) = {BigFib(93)}");
    }

    /// <summary>F(1)=1, F(2)=1, F(3)=2 ...</summary>
        internal static BigInteger[] Loop(int n)
        {
            var result = new BigInteger[n];
            if (n > 0) result[0] = 1;
            if (n > 1) result[1] = 1;
            for (var i = 2; i < n; i++) result[i] = result[i - 1] + result[i - 2];
            return result;
        }

    /// <summary>朴素递归，指数级复杂度，只适合小 n。</summary>
        internal static BigInteger Recursive(int n) => n <= 2 ? 1 : Recursive(n - 1) + Recursive(n - 2);

    internal static void FillWithSpan(Span<long> buffer)
    {
        if (buffer.Length > 0) buffer[0] = 1;
        if (buffer.Length > 1) buffer[1] = 1;
        for (var i = 2; i < buffer.Length; i++) buffer[i] = buffer[i - 1] + buffer[i - 2];
    }

    private static BigInteger BigFib(int n)
        {
            BigInteger a = 1, b = 1;
            for (var i = 3; i <= n; i++) (a, b) = (b, a + b);
            return n <= 2 ? 1 : b;
        }
}
