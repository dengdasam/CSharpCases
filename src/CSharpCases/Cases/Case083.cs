namespace CSharpCases.Cases;

/// <summary>
/// 083 制作奇数：把一串数字拼接成最大的奇数。
/// 经典题：给定数字，重排使结果最大且为奇数。
/// 教学点：排序 + 贪心；末尾必须是奇数才成立，没有奇数则无解。
/// </summary>
public static class Case083
{
    public static string Number => "083";
    public static string Title => "制作奇数";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        foreach (var digitsStr in new[] { "12345", "248", "9870", "111", "2468" })
        {
            var result = LargestOdd(digitsStr);
            sb.AppendLine($"输入 \"{digitsStr}\" → {(result is null ? "无解（没有奇数位可用）" : $"\"{result}\"")}");
        }

        sb.AppendLine();
        sb.AppendLine("思路：");
        sb.AppendLine("  1. 找出所有奇数位，取其中最小的放到最后（保证结果末位为奇数）");
        sb.AppendLine("  2. 剩余数字降序排列放前面，得到最大");
        sb.AppendLine("  3. 若一个奇数都没有 → 无解");

        sb.AppendLine();
        sb.AppendLine("以 \"248\" 演示：");
        sb.AppendLine("  没有奇数位 → 无解。");
        sb.AppendLine();
        sb.AppendLine("以 \"9870\" 演示：");
        var demo = "9870";
        var odds = demo.Where(c => (c - '0') % 2 == 1).ToList();
        sb.AppendLine($"  奇数位：{string.Join(", ", odds)} → 取最小 {odds.Min()}");
        var rest = new List<char>(demo.ToCharArray());
        rest.Remove(odds.Min());
        rest.Sort((a, b) => b.CompareTo(a));
        sb.AppendLine($"  剩余降序：{string.Join("", rest)}");
        sb.AppendLine($"  拼接：{string.Join("", rest)}{odds.Min()}");

        sb.AppendLine();
        sb.AppendLine("另一种等价思路：把所有数字降序排好，如果末位是偶数，就从右往左找第一个奇数换到末尾。");

        return sb.ToString().TrimEnd();
    }

    /// <summary>用给定数字重排成最大的奇数，无解返回 null。</summary>
    internal static string? LargestOdd(string digits)
    {
        var odds = digits.Where(c => (c - '0') % 2 == 1).ToList();
        if (odds.Count == 0) return null;

        var last = odds.Min();
        var rest = new List<char>(digits.ToCharArray());
        rest.Remove(last);        // 只移除一个，保持其余
        rest.Sort((a, b) => b.CompareTo(a));

        var sb = new System.Text.StringBuilder();
        foreach (var c in rest) sb.Append(c);
        sb.Append(last);

        // 去掉前导零（只剩一个 0 时保留）
        var result = sb.ToString().TrimStart('0');
        return result.Length == 0 ? "0" : result;
    }
}
