namespace CSharpCases.Cases;

/// <summary>
/// 030 回文数：判断一个数（或字符串）是否正读反读都一样。
/// 教学点：字符串反转法简单但分配内存；数值取位法 O(log n) 且无分配；负数不算回文是常见约定。
/// </summary>
public static class Case030
{
    public static string Number => "030";
    public static string Title => "回文数";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("数        字符串法   数值法   一致");

        foreach (var n in new[] { 121, -121, 10, 0, 12321, 123321, 1234, 1000000001 })
        {
            var byString = IsPalindromeByString(n);
            var byNumber = IsPalindromeByNumber(n);
            sb.AppendLine($"{n,12}   {byString,-8}   {byNumber,-8}   {(byString == byNumber ? "✓" : "✗")}");
        }

        sb.AppendLine();
        sb.AppendLine("字符串回文（忽略大小写与非字母数字）：");
        foreach (var s in new[] { "A man, a plan, a canal: Panama", "race a car", "上海自来水来自海上" })
            sb.AppendLine($"  \"{s}\" → {IsPalindromeText(s)}");

        sb.AppendLine();
        sb.AppendLine("数值法思路：只反转后一半，与前一半比较，不用把整个数转置（避免溢出）。");
        return sb.ToString().TrimEnd();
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
