using System.Numerics;

namespace CSharpCases.Cases;

/// <summary>
/// 006 斐波那契数列：输出前 20 项。
/// 教学点：递推（O(n)）、朴素递归（O(2ⁿ)）、BigInteger 防溢出、Span 就地填表。
/// </summary>
public static class Case006
{
    public static string Number => "006";
    public static string Title => "斐波那契数列";

    private const int N = 20;

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        var loop = Loop(N);
        sb.AppendLine($"递推（循环）前 {N} 项：");
        sb.AppendLine(string.Join(" ", loop));

        var recursive = Enumerable.Range(1, N).Select(i => Recursive(i)).ToArray();
        sb.AppendLine($"递归结果一致：{loop.SequenceEqual(recursive)}");

        var span = new long[N];
        FillWithSpan(span);
        sb.AppendLine($"Span 填表一致：{loop.Select(x => (long)x).SequenceEqual(span)}");

        // 第 93 项超出 long（9.22e18），演示 BigInteger
        sb.AppendLine();
        sb.AppendLine($"long 上限 {long.MaxValue}，第 93 项已溢出；改用 BigInteger：");
        sb.AppendLine($"F(93) = {BigFib(93)}");
        return sb.ToString().TrimEnd();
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
