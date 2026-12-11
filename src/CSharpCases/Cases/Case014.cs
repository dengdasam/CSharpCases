namespace CSharpCases.Cases;

/// <summary>
/// 014 分解质因数：把一个正整数写成质数乘积。
/// 教学点：从 2 开始不断除尽，用 List 收集因子；顺便解释为什么试除到 √n 就够。
/// </summary>
public static class Case014
{
    public static string Number => "014";
    public static string Title => "分解质因数";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("数           质因数分解              验证（乘回去）");

        foreach (var n in new[] { 2, 12, 90, 97, 360, 1024, 1001, 999_983 })
        {
            var factors = Factorize(n);
            var product = factors.Aggregate(1L, (acc, f) => acc * f);
            sb.AppendLine($"{n,7}   {Format(factors),-24} {product,10}  {(product == n ? "✓" : "✗")}");
        }

        sb.AppendLine();
        sb.AppendLine("注意：97 是质数，分解结果就是它自身；1001 = 7×11×13 是经典整除题。");
        return sb.ToString().TrimEnd();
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
