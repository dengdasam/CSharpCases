using System.Diagnostics;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 036 题 · 算素数
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case036;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case036
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        ShowCaptured(sb, "1. 普通方法：一次算完列表");
        var first20 = PrimesUpTo(80);
        ShowCaptured(sb, $"   80 以内的素数：{string.Join(" ", first20)}");

        ShowCaptured(sb);
        ShowCaptured(sb, "2. yield return：惰性序列，Take 多少算多少");
        var lazy = InfinitePrimes().Take(15).ToArray();
        ShowCaptured(sb, $"   前 15 个素数：{string.Join(" ", lazy)}");
        ShowCaptured(sb, $"   与上面的结果一致（前 15 个）：{lazy.SequenceEqual(first20.Take(15))}");

        ShowCaptured(sb);
        ShowCaptured(sb, "3. 惰性求值验证：只取前 3 个，实际只枚举了 5 个整数（2,3,4,5,6 中筛出 2,3,5）");
        var counter = 0;
        IEnumerable<int> Tracked()
        {
            for (var i = 2; ; i++)
            {
                counter++;
                if (IsPrime(i)) yield return i;
            }
        }

        var three = Tracked().Take(3).ToArray();
        ShowCaptured(sb, $"   取到 [{string.Join(", ", three)}]，内部循环只跑了 {counter} 轮");

        ShowCaptured(sb);
        ShowCaptured(sb, $"4. 第 1000 个素数是 {InfinitePrimes().ElementAt(999)}（ElementAt 内部仍是懒的，但会一路算到目标）");
    }

    internal static bool IsPrime(int n)
        {
            if (n < 2) return false;
            if (n % 2 == 0) return n == 2;
            for (var i = 3; (long)i * i <= n; i += 2)
                if (n % i == 0) return false;
            return true;
        }

    internal static List<int> PrimesUpTo(int limit) =>
            Enumerable.Range(2, Math.Max(0, limit - 1)).Where(IsPrime).ToList();

    /// <summary>无穷素数序列（惰性，调用方必须 Take/First 限制数量）。</summary>
    internal static IEnumerable<int> InfinitePrimes()
    {
        yield return 2;
        for (var i = 3; ; i += 2)
            if (IsPrime(i)) yield return i;
    }
}
