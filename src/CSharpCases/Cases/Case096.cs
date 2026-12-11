namespace CSharpCases.Cases;

/// <summary>
/// 096 计算复读次数：统计一段文本里某个片段重复出现的次数。
/// 教学点：IndexOf 循环（允许重叠 vs 不重叠）、正则 Match 计数、Split 计数；
/// 三种方法在重叠场景下结果不同，必须明确口径。
/// </summary>
public static class Case096
{
    public static string Number => "096";
    public static string Title => "计算复读次数";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        (string Text, string Needle)[] samples =
        [
            ("aaaa", "aa"),
            ("abcabcabc", "abc"),
            ("想你想你想你", "想你"),
            ("hello", "l"),
            ("hello", "z"),
        ];

        sb.AppendLine("文本            片段   重叠计数   不重叠计数   正则    Split");
        sb.AppendLine("----------------------------------------------------------------");

        foreach (var (text, needle) in samples)
        {
            var overlapping = CountOverlapping(text, needle);
            var nonOverlapping = CountNonOverlapping(text, needle);
            var regex = System.Text.RegularExpressions.Regex.Matches(text,
                System.Text.RegularExpressions.Regex.Escape(needle)).Count;
            var bySplit = needle.Length == 0 ? 0 : text.Split(needle).Length - 1;

            sb.AppendLine($"{text,-14} {needle,-5} {overlapping,8} {nonOverlapping,12} {regex,7} {bySplit,7}");
        }

        sb.AppendLine();
        sb.AppendLine("口径说明（这是本题真正的考点）：");
        sb.AppendLine("  · 重叠计数：\"aaaa\" 里 \"aa\" 出现 3 次（位置 0,1,2）");
        sb.AppendLine("  · 不重叠计数：只算 2 次（位置 0,2），Split 也是这个口径");
        sb.AppendLine("  · 正则 Regex.Matches 默认不重叠");
        sb.AppendLine("  · 问「出现了几次」时一定要先说清重不重叠，否则代码对、结果错");

        sb.AppendLine();
        sb.AppendLine("典型应用：统计日志里某个错误码出现的次数（用不重叠口径）");
        const string log = "E1001 ok E1001 warn E10010 E1001";
        sb.AppendLine($"  \"{log}\"");
        sb.AppendLine($"  精确匹配 \"E1001\" 次数 → {CountNonOverlapping(log, "E1001")}");
        sb.AppendLine("  注意 \"E10010\" 里的 \"E1001\" 也会被当成命中 —— 需要正则边界：");
        var bounded = System.Text.RegularExpressions.Regex.Matches(log, @"\bE1001\b").Count;
        sb.AppendLine($"  加词边界 \\bE1001\\b → {bounded} 次（正确）");

        return sb.ToString().TrimEnd();
    }

    /// <summary>允许重叠：每次命中后只前移 1 个字符。</summary>
    internal static int CountOverlapping(string text, string needle)
    {
        if (needle.Length == 0) return 0;
        var count = 0;
        var index = 0;
        while ((index = text.IndexOf(needle, index, StringComparison.Ordinal)) >= 0)
        {
            count++;
            index++;
        }
        return count;
    }

    /// <summary>不重叠：命中后前移 needle.Length。</summary>
    internal static int CountNonOverlapping(string text, string needle)
    {
        if (needle.Length == 0) return 0;
        var count = 0;
        var index = 0;
        while ((index = text.IndexOf(needle, index, StringComparison.Ordinal)) >= 0)
        {
            count++;
            index += needle.Length;
        }
        return count;
    }
}
