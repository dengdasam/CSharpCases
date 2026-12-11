namespace CSharpCases.Cases;

/// <summary>
/// 019 完数：找出 1000 以内的所有完数（真因子之和等于自身）。
/// 教学点：纯真数完美数用 int 就够；顺带讲约数配对求和能把 O(n²) 降到 O(n√n)。
/// </summary>
public static class Case019
{
    public static string Number => "019";
    public static string Title => "完数";

    private const int Limit = 1000;

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        var naive = Enumerable.Range(2, Limit - 1).Where(n => SumDivisorsNaive(n) == n).ToList();
        var fast = Enumerable.Range(2, Limit - 1).Where(n => SumDivisorsFast(n) == n).ToList();

        sb.AppendLine($"{Limit} 以内的完数：{string.Join(" ", naive)}");
        sb.AppendLine($"配对法结果一致：{naive.SequenceEqual(fast)}");
        sb.AppendLine();

        foreach (var n in naive)
        {
            var divisors = Divisors(n);
            sb.AppendLine($"  {n} = {string.Join(" + ", divisors)} = {divisors.Sum()}");
        }

        sb.AppendLine();
        sb.AppendLine("已知：6、28、496 是前三个完数，下一个 8128 已超出 1000。");
        return sb.ToString().TrimEnd();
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
