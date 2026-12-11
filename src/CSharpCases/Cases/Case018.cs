namespace CSharpCases.Cases;

/// <summary>
/// 018 复读机相加：求 s = a + aa + aaa + ... 共 n 项，a 为 1~9 的数字。
/// 教学点：字符串拼接法 vs 数值递推法（t = t*10 + a）；大 n 时用 long/BigInteger。
/// </summary>
public static class Case018
{
    public static string Number => "018";
    public static string Title => "复读机相加";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        foreach (var (a, n) in new[] { (2, 5), (1, 3), (9, 4), (6, 10) })
        {
            var byString = SumByString(a, n);
            var byNumber = SumByNumber(a, n);
            sb.AppendLine($"a={a}, n={n}");
            sb.AppendLine($"  数值法：{string.Join(" + ", Terms(a, n))} = {byNumber}");
            sb.AppendLine($"  字符法：{byString}   一致={(byString == byNumber.ToString())}");
            sb.AppendLine();
        }

        sb.AppendLine("字符法思路：先造出 \"a\", \"aa\", \"aaa\" 再各自解析求和，直观但慢。");
        sb.AppendLine("数值法思路：下一项 = 上一项 * 10 + a，一遍循环搞定。");
        return sb.ToString().TrimEnd();
    }

    internal static IEnumerable<long> Terms(int a, int n)
    {
        long term = 0;
        for (var i = 0; i < n; i++)
        {
            term = term * 10 + a;
            yield return term;
        }
    }

    internal static long SumByNumber(int a, int n) => Terms(a, n).Sum();

    internal static string SumByString(int a, int n)
    {
        long sum = 0;
        var sb = new System.Text.StringBuilder();
        for (var i = 1; i <= n; i++)
        {
            sb.Append(a);
            sum += long.Parse(sb.ToString());
        }
        return sum.ToString();
    }
}
