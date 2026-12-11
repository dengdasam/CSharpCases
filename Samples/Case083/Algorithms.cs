using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 083 题 · 制作奇数
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case083;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case083
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        foreach (var digitsStr in new[] { "12345", "248", "9870", "111", "2468" })
        {
            var result = LargestOdd(digitsStr);
            ShowCaptured(sb, $"输入 \"{digitsStr}\" → {(result is null ? "无解（没有奇数位可用）" : $"\"{result}\"")}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "思路：");
        ShowCaptured(sb, "  1. 找出所有奇数位，取其中最小的放到最后（保证结果末位为奇数）");
        ShowCaptured(sb, "  2. 剩余数字降序排列放前面，得到最大");
        ShowCaptured(sb, "  3. 若一个奇数都没有 → 无解");

        ShowCaptured(sb);
        ShowCaptured(sb, "以 \"248\" 演示：");
        ShowCaptured(sb, "  没有奇数位 → 无解。");
        ShowCaptured(sb);
        ShowCaptured(sb, "以 \"9870\" 演示：");
        var demo = "9870";
        var odds = demo.Where(c => (c - '0') % 2 == 1).ToList();
        ShowCaptured(sb, $"  奇数位：{string.Join(", ", odds)} → 取最小 {odds.Min()}");
        var rest = new List<char>(demo.ToCharArray());
        rest.Remove(odds.Min());
        rest.Sort((a, b) => b.CompareTo(a));
        ShowCaptured(sb, $"  剩余降序：{string.Join("", rest)}");
        ShowCaptured(sb, $"  拼接：{string.Join("", rest)}{odds.Min()}");

        ShowCaptured(sb);
        ShowCaptured(sb, "另一种等价思路：把所有数字降序排好，如果末位是偶数，就从右往左找第一个奇数换到末尾。");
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
