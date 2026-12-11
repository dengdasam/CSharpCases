namespace CSharpCases.Cases;

/// <summary>
/// 029 反向输出：把一个字符串（或数组）倒序输出。
/// 教学点：Array.Reverse 原地反转、Enumerable.Reverse 惰性、Span 反转三种；
/// 注意 Enumerable.Reverse 返回延迟序列，不 ToArray 就看不出效果。
/// </summary>
public static class Case029
{
    public static string Number => "029";
    public static string Title => "反向输出";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        const string text = "Hello, World!";
        sb.AppendLine($"原文：{text}");

        // 1. char[] + Array.Reverse（原地）
        var chars = text.ToCharArray();
        Array.Reverse(chars);
        sb.AppendLine($"char[] + Array.Reverse：{new string(chars)}");

        // 2. LINQ Reverse（惰性序列）
        sb.AppendLine($"Enumerable.Reverse：   {string.Concat(text.Reverse())}");

        // 3. Span 手动双指针（无额外分配）
        sb.AppendLine($"Span 双指针：          {ReverseSpan(text)}");

        // 4. 按单词反转 vs 按字符反转 —— 需求歧义提醒
        var words = text.Split(' ');
        Array.Reverse(words);
        sb.AppendLine($"按单词反转：           {string.Join(" ", words)}");

        sb.AppendLine();
        sb.AppendLine("提示：Array.Reverse 改原数组；text.Reverse() 返回 IEnumerable，不分配新数组。");
        sb.AppendLine("中文与 emoji 混排时按 char 反转会破坏代理对，需用 StringInfo.GetTextElementEnumerator。");

        const string emoji = "a👍b";
        sb.AppendLine($"  按 char 反转 \"{emoji}\" → \"{string.Concat(emoji.Reverse())}\"（emoji 被拆坏）");
        var elements = System.Globalization.StringInfo.GetTextElementEnumerator(emoji);
        var list = new List<string>();
        while (elements.MoveNext()) list.Add((string)elements.Current);
        list.Reverse();
        sb.AppendLine($"  按文本元素反转 → \"{string.Concat(list)}\"（正确）");

        return sb.ToString().TrimEnd();
    }

    private static string ReverseSpan(string s)
    {
        var chars = s.ToCharArray().AsSpan();
        chars.Reverse();
        return new string(chars);
    }
}
