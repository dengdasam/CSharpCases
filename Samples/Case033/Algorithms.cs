using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 033 题 · 列表转字符串
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case033;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case033
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();
        var list = new List<string> { "apple", "banana", "cherry" };
        var nums = new List<int> { 1, 2, 3, 4, 5 };

        ShowCaptured(sb, "分隔符     输出");
        foreach (var sep in new[] { ",", ", ", " - ", " | ", "", "\n" })
        {
            var shown = sep == "\n" ? "\\n" : $"\"{sep}\"";
            var output = string.Join(sep, list).Replace("\n", "\\n");
            ShowCaptured(sb, $"{shown,-10} {output}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, $"数字列表用 Join 要注意类型：string.Join(\",\", nums) = \"{string.Join(",", nums)}\"");
        var bracketed = string.Join(", ", nums.Select(v => "[" + v + "]"));
        ShowCaptured(sb, $"带格式转换：string.Join(\", \", nums.Select(v => $\"[{{v}}]\")) = {bracketed}");

        ShowCaptured(sb);
        ShowCaptured(sb, "常见坑对照：");
        ShowCaptured(sb, $"  list.ToString()            → \"{list.ToString()}\"   ← 只是类型名，不是内容！");
        ShowCaptured(sb, $"  string.Join(\"\", list)      → \"{string.Join("", list)}\"");
        ShowCaptured(sb, $"  $\"{{list}}\" 插值           → \"{list}\"   ← 同样只给类型名");

        ShowCaptured(sb);
        ShowCaptured(sb, "性能提示：循环里 s += item 每次都要分配新字符串（O(n²)），超过几十个元素就应该用 StringBuilder 或 Join。");
    }
}
