using System.Diagnostics;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 012 题 · 100 到 200 的素数
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case012;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case012
{
    private const int Low = 100;

    private const int High = 200;

    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        var trial = FindByTrialDivision(Low, High);
        ShowCaptured(sb, $"{Low}~{High} 的素数共 {trial.Count} 个：");
        ShowCaptured(sb, string.Join(" ", trial));

        var sixK = Enumerable.Range(Low, High - Low + 1).Where(IsPrime6K).ToList();
        var sieve = Sieve(High).Where(p => p >= Low).ToList();

        ShowCaptured(sb);
        ShowCaptured(sb, $"三种算法结果一致：试除={trial.SequenceEqual(sixK)}，筛法={trial.SequenceEqual(sieve)}");

        // 放大到 10 万测性能
        const int Big = 100_000;
        var sw = Stopwatch.StartNew();
        var a = Enumerable.Range(2, Big - 1).Count(IsPrime6K);
        var t1 = sw.Elapsed.TotalMilliseconds;
        sw.Restart();
        var b = Sieve(Big).Count();
        var t2 = sw.Elapsed.TotalMilliseconds;

        ShowCaptured(sb);
        ShowCaptured(sb, $"放大到 2~{Big}（共 {a} 个素数）：");
        ShowCaptured(sb, $"  6k±1 试除  {t1,8:F2} ms");
        ShowCaptured(sb, $"  埃氏筛     {t2,8:F2} ms   （快 {t1 / Math.Max(t2, 0.001):F0} 倍）");
        ShowCaptured(sb, $"  结果一致：{a == b}");
    }

    internal static bool IsPrime(int n)
        {
            if (n < 2) return false;
            if (n % 2 == 0) return n == 2;
            for (var i = 3; (long)i * i <= n; i += 2)
                if (n % i == 0) return false;
            return true;
        }

    /// <summary>6k±1 优化：大于 3 的素数一定形如 6k-1 或 6k+1。</summary>
        internal static bool IsPrime6K(int n)
        {
            if (n < 2) return false;
            if (n <= 3) return true;
            if (n % 2 == 0 || n % 3 == 0) return false;
            for (var i = 5; (long)i * i <= n; i += 6)
                if (n % i == 0 || n % (i + 2) == 0) return false;
            return true;
        }

    internal static List<int> FindByTrialDivision(int low, int high) =>
            Enumerable.Range(low, high - low + 1).Where(IsPrime).ToList();

    /// <summary>埃氏筛：时间复杂度 O(n log log n)。</summary>
    internal static List<int> Sieve(int limit)
    {
        var isComposite = new bool[limit + 1];
        var primes = new List<int>();
        for (var i = 2; i <= limit; i++)
        {
            if (isComposite[i]) continue;
            primes.Add(i);
            for (long j = (long)i * i; j <= limit; j += i) isComposite[j] = true;
        }
        return primes;
    }
}
