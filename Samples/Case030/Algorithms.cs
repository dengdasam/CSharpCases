using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 030 题 · 回文数
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case030;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case030
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();
        ShowCaptured(sb, "数        字符串法   数值法   一致");

        foreach (var n in new[] { 121, -121, 10, 0, 12321, 123321, 1234, 1000000001 })
        {
            var byString = IsPalindromeByString(n);
            var byNumber = IsPalindromeByNumber(n);
            ShowCaptured(sb, $"{n,12}   {byString,-8}   {byNumber,-8}   {(byString == byNumber ? "✓" : "✗")}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "字符串回文（忽略大小写与非字母数字）：");
        foreach (var s in new[] { "A man, a plan, a canal: Panama", "race a car", "上海自来水来自海上" })
            ShowCaptured(sb, $"  \"{s}\" → {IsPalindromeText(s)}");

        ShowCaptured(sb);
        ShowCaptured(sb, "数值法思路：只反转后一半，与前一半比较，不用把整个数转置（避免溢出）。");
    }

    internal static bool IsPalindromeByString(int n) =>
            n >= 0 && n.ToString() == string.Concat(n.ToString().Reverse());

    /// <summary>只反转后一半，避免 int 反转溢出；负数一律 false。</summary>
    internal static bool IsPalindromeByNumber(int n)
    {
        if (n < 0) return false;
        if (n < 10) return true;
        if (n % 10 == 0) return false;   // 末尾 0 的（除 0 本身）不可能是回文

        var reversed = 0;
        while (n > reversed)
        {
            reversed = reversed * 10 + n % 10;
            n /= 10;
        }
        return n == reversed || n == reversed / 10;   // 偶数位 / 奇数位（中间位无需比较）
    }

    internal static bool IsPalindromeText(string s)
        {
            var filtered = s.Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant).ToArray();
            var i = 0;
            var j = filtered.Length - 1;
            while (i < j)
            {
                if (filtered[i] != filtered[j]) return false;
                i++;
                j--;
            }
            return true;
        }
}
