using System.Globalization;

namespace CSharpCases.Cases;

/// <summary>
/// 060 / 070 字符串长度（含原题 070「字符串长度II」）。
/// 教学点：string.Length 数的是 UTF-16 code unit，不是「人眼看到的字符数」；
/// emoji 与生僻汉字（如 𠮷）占 2 个 code unit，要用 StringInfo.LengthInTextElements 才对。
/// </summary>
public static class Case060
{
    public static string Number
        => "060";

    public static string Title => "字符串长度（含 070）";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("文本                       Length  文本元素数  字节数(UTF-8)");
        sb.AppendLine("--------------------------------------------------------------");

        string[] samples =
        [
            "abc",
            "中文",
            "Hello 世界",
            "a👍b",
            "👨‍👩‍👧",
            "𠮷野家",
            "",
        ];

        foreach (var s in samples)
        {
            var units = s.Length;
            var elements = new StringInfo(s).LengthInTextElements;
            var bytes = System.Text.Encoding.UTF8.GetByteCount(s);
            sb.AppendLine($"{Display(s),-24} {units,6}  {elements,9}  {bytes,10}");
        }

        sb.AppendLine();
        sb.AppendLine("结论：");
        sb.AppendLine("  · Length          = UTF-16 code unit 数（C# 内部的存储单位）");
        sb.AppendLine("  · LengthInTextElements = 用户感知的「字符」数（字素簇）");
        sb.AppendLine("  · UTF-8 字节数    = 网络传输 / 数据库字段长度看这个");
        sb.AppendLine();
        sb.AppendLine("emoji 组合（如 👨‍👩‍👧）由多个码位 + ZWJ 拼成：Length 可能 8，");
        sb.AppendLine("人眼只看到 1 个图形，所以「按字符截断」用 Length 会把 emoji 切坏。");

        return sb.ToString().TrimEnd();
    }

    private static string Display(string s) => s.Length == 0 ? "(空)" : s;

    /// <summary>安全的「按人眼字符」截断。</summary>
    internal static string TruncateByTextElement(string s, int maxElements)
    {
        var info = new StringInfo(s);
        return info.LengthInTextElements <= maxElements
            ? s
            : info.SubstringByTextElements(0, maxElements);
    }
}
