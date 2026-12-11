using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 029 题 · 反向输出
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case029;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case029
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        const string text = "Hello, World!";
        ShowCaptured(sb, $"原文：{text}");

        // 1. char[] + Array.Reverse（原地）
        var chars = text.ToCharArray();
        Array.Reverse(chars);
        ShowCaptured(sb, $"char[] + Array.Reverse：{new string(chars)}");

        // 2. LINQ Reverse（惰性序列）
        ShowCaptured(sb, $"Enumerable.Reverse：   {string.Concat(text.Reverse())}");

        // 3. Span 手动双指针（无额外分配）
        ShowCaptured(sb, $"Span 双指针：          {ReverseSpan(text)}");

        // 4. 按单词反转 vs 按字符反转 —— 需求歧义提醒
        var words = text.Split(' ');
        Array.Reverse(words);
        ShowCaptured(sb, $"按单词反转：           {string.Join(" ", words)}");

        ShowCaptured(sb);
        ShowCaptured(sb, "提示：Array.Reverse 改原数组；text.Reverse() 返回 IEnumerable，不分配新数组。");
        ShowCaptured(sb, "中文与 emoji 混排时按 char 反转会破坏代理对，需用 StringInfo.GetTextElementEnumerator。");

        const string emoji = "a👍b";
        ShowCaptured(sb, $"  按 char 反转 \"{emoji}\" → \"{string.Concat(emoji.Reverse())}\"（emoji 被拆坏）");
        var elements = System.Globalization.StringInfo.GetTextElementEnumerator(emoji);
        var list = new List<string>();
        while (elements.MoveNext()) list.Add((string)elements.Current);
        list.Reverse();
        ShowCaptured(sb, $"  按文本元素反转 → \"{string.Concat(list)}\"（正确）");
    }

    private static string ReverseSpan(string s)
        {
            var chars = s.ToCharArray().AsSpan();
            chars.Reverse();
            return new string(chars);
        }
}
