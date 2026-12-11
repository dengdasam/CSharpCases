using System.Text.RegularExpressions;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 062 题 · 查找字符串
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case062;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case062
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();
        const string text = "The quick brown fox jumps over the lazy dog. 快速棕色狐狸跳过懒狗。";

        ShowCaptured(sb, $"文本：{text}");
        ShowCaptured(sb);

        ShowCaptured(sb, "1. IndexOf 系列（返回 -1 表示不存在）：");
        foreach (var needle in new[] { "fox", "FOX", "懒狗", "cat" })
        {
            var exact = text.IndexOf(needle, StringComparison.Ordinal);
            var ignoreCase = text.IndexOf(needle, StringComparison.OrdinalIgnoreCase);
            ShowCaptured(sb, $"   找 \"{needle}\"：Ordinal = {exact,3}   OrdinalIgnoreCase = {ignoreCase,3}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "2. Contains / StartsWith / EndsWith 也都带 StringComparison 重载：");
        ShowCaptured(sb, $"   Contains(\"fox\", OrdinalIgnoreCase) = {text.Contains("FOX", StringComparison.OrdinalIgnoreCase)}");
        ShowCaptured(sb, $"   StartsWith(\"The\") = {text.StartsWith("The", StringComparison.Ordinal)}");
        ShowCaptured(sb, $"   EndsWith(\"。\") = {text.EndsWith("。", StringComparison.Ordinal)}");

        ShowCaptured(sb);
        ShowCaptured(sb, "3. 正则查找：能匹配模式而不只是字面量");
        var wordMatches = Regex.Matches(text, @"\b\w{5}\b").Select(m => m.Value).ToList();
        ShowCaptured(sb, $"   5 个字母的单词：{string.Join(", ", wordMatches)}");
        var chinese = Regex.Match(text, @"[\u4e00-\u9fa5]+").Value;
        ShowCaptured(sb, $"   提取中文片段：{chinese}");

        ShowCaptured(sb);
        ShowCaptured(sb, "4. 性能提醒：");
        ShowCaptured(sb, "   · 默认的 string.IndexOf(string) 走的是文化敏感比较，慢且易出意外匹配");
        ShowCaptured(sb, "   · 确定是字面量就显式传 StringComparison.Ordinal，快 5~10 倍");
        ShowCaptured(sb, "   · 要按「人话习惯」比较（如处理 İ/i 土耳其语）才用 CurrentCulture");

        ShowCaptured(sb);
        ShowCaptured(sb, "5. 查找所有出现位置：");
        var positions = AllIndexes("ababab", "ab");
        ShowCaptured(sb, $"   \"ababab\" 中 \"ab\" 的所有位置：{string.Join(", ", positions)}");
    }

    internal static List<int> AllIndexes(string text, string needle)
        {
            var list = new List<int>();
            if (needle.Length == 0) return list;
            var index = 0;
            while ((index = text.IndexOf(needle, index, StringComparison.Ordinal)) >= 0)
            {
                list.Add(index);
                index += needle.Length;   // 不重叠
            }
            return list;
        }
}
