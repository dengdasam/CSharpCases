using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 013 题 · 所有水仙花数
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case013;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case013
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        var threeDigit = Enumerable.Range(100, 900).Where(n => IsArmstrong(n, 3)).ToList();
        ShowCaptured(sb, $"三位水仙花数共 {threeDigit.Count} 个：");
        ShowCaptured(sb, string.Join(" ", threeDigit));

        ShowCaptured(sb);
        ShowCaptured(sb, "拆位验证（取模法）：");
        foreach (var n in threeDigit)
        {
            var a = n / 100;
            var b = n / 10 % 10;
            var c = n % 10;
            ShowCaptured(sb, $"  {n} = {a}³+{b}³+{c}³ = {a * a * a}+{b * b * b}+{c * c * c} = {a * a * a + b * b * b + c * c * c}");
        }

        ShowCaptured(sb);
        var four = Enumerable.Range(1000, 9000).Where(n => IsArmstrong(n, 4)).ToList();
        ShowCaptured(sb, $"四位的阿姆斯特朗数共 {four.Count} 个：{string.Join(" ", four)}");

        var five = Enumerable.Range(10000, 90000).Where(n => IsArmstrong(n, 5)).ToList();
        ShowCaptured(sb, $"五位的阿姆斯特朗数共 {five.Count} 个：{string.Join(" ", five)}");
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
