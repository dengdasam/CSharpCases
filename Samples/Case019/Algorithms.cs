using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 019 题 · 完数
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case019;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case019
{
    private const int Limit = 1000;

    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        var naive = Enumerable.Range(2, Limit - 1).Where(n => SumDivisorsNaive(n) == n).ToList();
        var fast = Enumerable.Range(2, Limit - 1).Where(n => SumDivisorsFast(n) == n).ToList();

        ShowCaptured(sb, $"{Limit} 以内的完数：{string.Join(" ", naive)}");
        ShowCaptured(sb, $"配对法结果一致：{naive.SequenceEqual(fast)}");
        ShowCaptured(sb);

        foreach (var n in naive)
        {
            var divisors = Divisors(n);
            ShowCaptured(sb, $"  {n} = {string.Join(" + ", divisors)} = {divisors.Sum()}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "已知：6、28、496 是前三个完数，下一个 8128 已超出 1000。");
    }

    /// <summary>真因子：不含自身。</summary>
        internal static List<int> Divisors(int n)
        {
            var list = new List<int>();
            for (var i = 1; i * i <= n; i++)
            {
                if (n % i != 0) continue;
                if (i < n) list.Add(i);
                var other = n / i;
                if (other != i && other < n) list.Add(other);
            }
            list.Sort();
            return list;
        }

    internal static int SumDivisorsNaive(int n)
        {
            var sum = 0;
            for (var i = 1; i < n; i++)
                if (n % i == 0) sum += i;
            return sum;
        }

    internal static int SumDivisorsFast(int n)
        {
            if (n <= 1) return 0;
            var sum = 1;
            for (var i = 2; (long)i * i <= n; i++)
            {
                if (n % i != 0) continue;
                sum += i;
                var other = n / i;
                if (other != i) sum += other;
            }
            return sum;
        }
}
