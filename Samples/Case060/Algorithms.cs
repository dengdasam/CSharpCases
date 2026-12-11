using System.Globalization;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 060 题 · 字符串长度（含 070）
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case060;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case060
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();
        ShowCaptured(sb, "文本                       Length  文本元素数  字节数(UTF-8)");
        ShowCaptured(sb, "--------------------------------------------------------------");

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
            ShowCaptured(sb, $"{Display(s),-24} {units,6}  {elements,9}  {bytes,10}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "结论：");
        ShowCaptured(sb, "  · Length          = UTF-16 code unit 数（C# 内部的存储单位）");
        ShowCaptured(sb, "  · LengthInTextElements = 用户感知的「字符」数（字素簇）");
        ShowCaptured(sb, "  · UTF-8 字节数    = 网络传输 / 数据库字段长度看这个");
        ShowCaptured(sb);
        ShowCaptured(sb, "emoji 组合（如 👨‍👩‍👧）由多个码位 + ZWJ 拼成：Length 可能 8，");
        ShowCaptured(sb, "人眼只看到 1 个图形，所以「按字符截断」用 Length 会把 emoji 切坏。");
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
