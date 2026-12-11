using System.Diagnostics;

namespace CSharpCases.Cases;

/// <summary>
/// 036 算素数：把判素数封装成函数并输出结果。
/// 教学点：方法抽离 vs yield return 惰性序列；后者能做到「用多少取多少」，适合无穷序列。
/// </summary>
public static class Case036
{
    public static string Number => "036";
    public static string Title => "算素数";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        sb.AppendLine("1. 普通方法：一次算完列表");
        var first20 = PrimesUpTo(80);
        sb.AppendLine($"   80 以内的素数：{string.Join(" ", first20)}");

        sb.AppendLine();
        sb.AppendLine("2. yield return：惰性序列，Take 多少算多少");
        var lazy = InfinitePrimes().Take(15).ToArray();
        sb.AppendLine($"   前 15 个素数：{string.Join(" ", lazy)}");
        sb.AppendLine($"   与上面的结果一致（前 15 个）：{lazy.SequenceEqual(first20.Take(15))}");

        sb.AppendLine();
        sb.AppendLine("3. 惰性求值验证：只取前 3 个，实际只枚举了 5 个整数（2,3,4,5,6 中筛出 2,3,5）");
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
        sb.AppendLine($"   取到 [{string.Join(", ", three)}]，内部循环只跑了 {counter} 轮");

        sb.AppendLine();
        sb.AppendLine($"4. 第 1000 个素数是 {InfinitePrimes().ElementAt(999)}（ElementAt 内部仍是懒的，但会一路算到目标）");

        return sb.ToString().TrimEnd();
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
