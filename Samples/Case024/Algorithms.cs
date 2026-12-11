using System.Numerics;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 024 题 · 斐波那契数列II
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case024;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case024
{
    private const int N = 30;

    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        var memo = new Dictionary<int, BigInteger>();
        var values = Enumerable.Range(1, N).Select(i => MemoFib(i, memo)).ToArray();

        ShowCaptured(sb, $"前 {N} 项（每行 5 个）：");
        for (var i = 0; i < N; i += 5)
            ShowCaptured(sb, string.Join("  ", values.Skip(i).Take(5).Select(v => v.ToString().PadLeft(10))));

        ShowCaptured(sb);
        ShowCaptured(sb, $"记忆化缓存命中次数：{memo.Count} 个不同 n（无缓存时递归调用次数为 2 的 {N} 次方量级）");
        ShowCaptured(sb, $"末项 F({N}) = {values[^1]}");

        var iterative = Loop(N);
        ShowCaptured(sb, $"与纯循环结果一致：{values.SequenceEqual(iterative)}");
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
