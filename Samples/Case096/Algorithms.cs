using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 096 题 · 计算复读次数
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case096;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case096
{
    public static void Run()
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

        ShowCaptured(sb, "文本            片段   重叠计数   不重叠计数   正则    Split");
        ShowCaptured(sb, "----------------------------------------------------------------");

        foreach (var (text, needle) in samples)
        {
            var overlapping = CountOverlapping(text, needle);
            var nonOverlapping = CountNonOverlapping(text, needle);
            var regex = System.Text.RegularExpressions.Regex.Matches(text,
                System.Text.RegularExpressions.Regex.Escape(needle)).Count;
            var bySplit = needle.Length == 0 ? 0 : text.Split(needle).Length - 1;

            ShowCaptured(sb, $"{text,-14} {needle,-5} {overlapping,8} {nonOverlapping,12} {regex,7} {bySplit,7}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "口径说明（这是本题真正的考点）：");
        ShowCaptured(sb, "  · 重叠计数：\"aaaa\" 里 \"aa\" 出现 3 次（位置 0,1,2）");
        ShowCaptured(sb, "  · 不重叠计数：只算 2 次（位置 0,2），Split 也是这个口径");
        ShowCaptured(sb, "  · 正则 Regex.Matches 默认不重叠");
        ShowCaptured(sb, "  · 问「出现了几次」时一定要先说清重不重叠，否则代码对、结果错");

        ShowCaptured(sb);
        ShowCaptured(sb, "典型应用：统计日志里某个错误码出现的次数（用不重叠口径）");
        const string log = "E1001 ok E1001 warn E10010 E1001";
        ShowCaptured(sb, $"  \"{log}\"");
        ShowCaptured(sb, $"  精确匹配 \"E1001\" 次数 → {CountNonOverlapping(log, "E1001")}");
        ShowCaptured(sb, "  注意 \"E10010\" 里的 \"E1001\" 也会被当成命中 —— 需要正则边界：");
        var bounded = System.Text.RegularExpressions.Regex.Matches(log, @"\bE1001\b").Count;
        ShowCaptured(sb, $"  加词边界 \\bE1001\\b → {bounded} 次（正确）");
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
