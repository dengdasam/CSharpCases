using System.Numerics;

namespace CSharpCases.Cases;

/// <summary>
/// 024 斐波那契数列 II：输出前 30 项，每 5 个一行。
/// 教学点：记忆化递归（Dictionary 缓存）把 O(2ⁿ) 降到 O(n)；BigInteger 保底不溢出。
/// </summary>
public static class Case024
{
    public static string Number => "024";
    public static string Title => "斐波那契数列II";

    private const int N = 30;

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        var memo = new Dictionary<int, BigInteger>();
        var values = Enumerable.Range(1, N).Select(i => MemoFib(i, memo)).ToArray();

        sb.AppendLine($"前 {N} 项（每行 5 个）：");
        for (var i = 0; i < N; i += 5)
            sb.AppendLine(string.Join("  ", values.Skip(i).Take(5).Select(v => v.ToString().PadLeft(10))));

        sb.AppendLine();
        sb.AppendLine($"记忆化缓存命中次数：{memo.Count} 个不同 n（无缓存时递归调用次数为 2 的 {N} 次方量级）");
        sb.AppendLine($"末项 F({N}) = {values[^1]}");

        var iterative = Loop(N);
        sb.AppendLine($"与纯循环结果一致：{values.SequenceEqual(iterative)}");
        return sb.ToString().TrimEnd();
    }

    internal static BigInteger MemoFib(int n, Dictionary<int, BigInteger> cache)
    {
        if (n <= 2) return 1;
        if (cache.TryGetValue(n, out var hit)) return hit;
        var value = MemoFib(n - 1, cache) + MemoFib(n - 2, cache);
        cache[n] = value;
        return value;
    }

    private static BigInteger[] Loop(int n)
    {
        var a = new BigInteger[n];
        if (n > 0) a[0] = 1;
        if (n > 1) a[1] = 1;
        for (var i = 2; i < n; i++) a[i] = a[i - 1] + a[i - 2];
        return a;
    }
}
