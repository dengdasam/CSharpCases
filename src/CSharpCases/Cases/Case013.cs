namespace CSharpCases.Cases;

/// <summary>
/// 013 所有水仙花数：三位数中各位数字立方和等于自身的数（阿姆斯特朗数）。
/// 教学点：取模拆位 vs 字符串拆位，顺带推广到 4 位、5 位（各自的幂次不同，不能混用）。
/// </summary>
public static class Case013
{
    public static string Number => "013";
    public static string Title => "所有水仙花数";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        var threeDigit = Enumerable.Range(100, 900).Where(n => IsArmstrong(n, 3)).ToList();
        sb.AppendLine($"三位水仙花数共 {threeDigit.Count} 个：");
        sb.AppendLine(string.Join(" ", threeDigit));

        sb.AppendLine();
        sb.AppendLine("拆位验证（取模法）：");
        foreach (var n in threeDigit)
        {
            var a = n / 100;
            var b = n / 10 % 10;
            var c = n % 10;
            sb.AppendLine($"  {n} = {a}³+{b}³+{c}³ = {a * a * a}+{b * b * b}+{c * c * c} = {a * a * a + b * b * b + c * c * c}");
        }

        sb.AppendLine();
        var four = Enumerable.Range(1000, 9000).Where(n => IsArmstrong(n, 4)).ToList();
        sb.AppendLine($"四位的阿姆斯特朗数共 {four.Count} 个：{string.Join(" ", four)}");

        var five = Enumerable.Range(10000, 90000).Where(n => IsArmstrong(n, 5)).ToList();
        sb.AppendLine($"五位的阿姆斯特朗数共 {five.Count} 个：{string.Join(" ", five)}");

        return sb.ToString().TrimEnd();
    }

    /// <summary>判断 n 是否为 digits 位的阿姆斯特朗数（各位的 digits 次幂之和）。</summary>
    internal static bool IsArmstrong(int n, int digits)
    {
        long sum = 0;
        var x = n;
        while (x > 0)
        {
            var d = x % 10;
            sum += (long)Math.Pow(d, digits);
            x /= 10;
            if (sum > n) return false;   // 提前剪枝
        }
        return sum == n;
    }
}
