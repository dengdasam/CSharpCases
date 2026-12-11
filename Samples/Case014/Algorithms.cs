using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 014 题 · 分解质因数
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case014;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case014
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();
        ShowCaptured(sb, "数           质因数分解              验证（乘回去）");

        foreach (var n in new[] { 2, 12, 90, 97, 360, 1024, 1001, 999_983 })
        {
            var factors = Factorize(n);
            var product = factors.Aggregate(1L, (acc, f) => acc * f);
            ShowCaptured(sb, $"{n,7}   {Format(factors),-24} {product,10}  {(product == n ? "✓" : "✗")}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "注意：97 是质数，分解结果就是它自身；1001 = 7×11×13 是经典整除题。");
    }

    /// <summary>返回升序质因数列表，重复因子保留（12 → 2,2,3）。</summary>
        internal static List<int> Factorize(int n)
        {
            var result = new List<int>();
            if (n < 2) return result;

            for (var p = 2; (long)p * p <= n; p++)
            {
                while (n % p == 0)
                {
                    result.Add(p);
                    n /= p;
                }
            }
            if (n > 1) result.Add(n);   // 剩下的必是质数
            return result;
        }

    internal static string Format(List<int> factors)
        {
            if (factors.Count == 0) return "(无)";
            var groups = factors.GroupBy(f => f)
                .Select(g => g.Count() == 1 ? g.Key.ToString() : $"{g.Key}^{g.Count()}");
            return string.Join(" × ", groups);
        }
}
