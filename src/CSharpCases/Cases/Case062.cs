using System.Text.RegularExpressions;

namespace CSharpCases.Cases;

/// <summary>
/// 062 查找字符串：在文本中查找子串/模式。
/// 教学点：IndexOf（大小写/文化敏感参数）、Contains、正则三种；
/// StringComparison.Ordinal 与 OrdinalIgnoreCase 的区别是性能与正确性的分水岭。
/// </summary>
public static class Case062
{
    public static string Number => "062";
    public static string Title => "查找字符串";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();
        const string text = "The quick brown fox jumps over the lazy dog. 快速棕色狐狸跳过懒狗。";

        sb.AppendLine($"文本：{text}");
        sb.AppendLine();

        sb.AppendLine("1. IndexOf 系列（返回 -1 表示不存在）：");
        foreach (var needle in new[] { "fox", "FOX", "懒狗", "cat" })
        {
            var exact = text.IndexOf(needle, StringComparison.Ordinal);
            var ignoreCase = text.IndexOf(needle, StringComparison.OrdinalIgnoreCase);
            sb.AppendLine($"   找 \"{needle}\"：Ordinal = {exact,3}   OrdinalIgnoreCase = {ignoreCase,3}");
        }

        sb.AppendLine();
        sb.AppendLine("2. Contains / StartsWith / EndsWith 也都带 StringComparison 重载：");
        sb.AppendLine($"   Contains(\"fox\", OrdinalIgnoreCase) = {text.Contains("FOX", StringComparison.OrdinalIgnoreCase)}");
        sb.AppendLine($"   StartsWith(\"The\") = {text.StartsWith("The", StringComparison.Ordinal)}");
        sb.AppendLine($"   EndsWith(\"。\") = {text.EndsWith("。", StringComparison.Ordinal)}");

        sb.AppendLine();
        sb.AppendLine("3. 正则查找：能匹配模式而不只是字面量");
        var wordMatches = Regex.Matches(text, @"\b\w{5}\b").Select(m => m.Value).ToList();
        sb.AppendLine($"   5 个字母的单词：{string.Join(", ", wordMatches)}");
        var chinese = Regex.Match(text, @"[\u4e00-\u9fa5]+").Value;
        sb.AppendLine($"   提取中文片段：{chinese}");

        sb.AppendLine();
        sb.AppendLine("4. 性能提醒：");
        sb.AppendLine("   · 默认的 string.IndexOf(string) 走的是文化敏感比较，慢且易出意外匹配");
        sb.AppendLine("   · 确定是字面量就显式传 StringComparison.Ordinal，快 5~10 倍");
        sb.AppendLine("   · 要按「人话习惯」比较（如处理 İ/i 土耳其语）才用 CurrentCulture");

        sb.AppendLine();
        sb.AppendLine("5. 查找所有出现位置：");
        var positions = AllIndexes("ababab", "ab");
        sb.AppendLine($"   \"ababab\" 中 \"ab\" 的所有位置：{string.Join(", ", positions)}");

        return sb.ToString().TrimEnd();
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
