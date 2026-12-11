using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 018 题 · 复读机相加
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case018;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case018
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        foreach (var (a, n) in new[] { (2, 5), (1, 3), (9, 4), (6, 10) })
        {
            var byString = SumByString(a, n);
            var byNumber = SumByNumber(a, n);
            ShowCaptured(sb, $"a={a}, n={n}");
            ShowCaptured(sb, $"  数值法：{string.Join(" + ", Terms(a, n))} = {byNumber}");
            ShowCaptured(sb, $"  字符法：{byString}   一致={(byString == byNumber.ToString())}");
            ShowCaptured(sb);
        }

        ShowCaptured(sb, "字符法思路：先造出 \"a\", \"aa\", \"aaa\" 再各自解析求和，直观但慢。");
        ShowCaptured(sb, "数值法思路：下一项 = 上一项 * 10 + a，一遍循环搞定。");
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
