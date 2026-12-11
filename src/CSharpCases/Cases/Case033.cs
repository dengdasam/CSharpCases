namespace CSharpCases.Cases;

/// <summary>
/// 033 列表转字符串：把一个列表拼成字符串。
/// 教学点：string.Join 是首选；`+` 在循环里会 O(n²)；Select 做元素转换再 Join；
/// 集合的 ToString() 只返回类型名，这是个高频坑。
/// </summary>
public static class Case033
{
    public static string Number => "033";
    public static string Title => "列表转字符串";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();
        var list = new List<string> { "apple", "banana", "cherry" };
        var nums = new List<int> { 1, 2, 3, 4, 5 };

        sb.AppendLine("分隔符     输出");
        foreach (var sep in new[] { ",", ", ", " - ", " | ", "", "\n" })
        {
            var shown = sep == "\n" ? "\\n" : $"\"{sep}\"";
            var output = string.Join(sep, list).Replace("\n", "\\n");
            sb.AppendLine($"{shown,-10} {output}");
        }

        sb.AppendLine();
        sb.AppendLine($"数字列表用 Join 要注意类型：string.Join(\",\", nums) = \"{string.Join(",", nums)}\"");
        var bracketed = string.Join(", ", nums.Select(v => "[" + v + "]"));
        sb.AppendLine($"带格式转换：string.Join(\", \", nums.Select(v => $\"[{{v}}]\")) = {bracketed}");

        sb.AppendLine();
        sb.AppendLine("常见坑对照：");
        sb.AppendLine($"  list.ToString()            → \"{list.ToString()}\"   ← 只是类型名，不是内容！");
        sb.AppendLine($"  string.Join(\"\", list)      → \"{string.Join("", list)}\"");
        sb.AppendLine($"  $\"{{list}}\" 插值           → \"{list}\"   ← 同样只给类型名");

        sb.AppendLine();
        sb.AppendLine("性能提示：循环里 s += item 每次都要分配新字符串（O(n²)），超过几十个元素就应该用 StringBuilder 或 Join。");
        return sb.ToString().TrimEnd();
    }
}
