using System.Text;

namespace Local;

/// <summary>
/// 控制台输出小工具。用 <c>using static Local.Helpers;</c> 引入后，
/// 正文可以直接写 <c>Show("累计: " + total)</c>。
/// 刻意只提供「写一行 / 写一段」两个方法，不提供格式化重载——
/// 想控制格式就在调用处用插值串，别指望它替你补默认格式。
/// </summary>
public static class Helpers
{
    /// <summary>写一行；传 null 或空串就是空行。</summary>
    public static void Show(string? text = null) => Console.WriteLine(text);

    /// <summary>只写内容、不换行。</summary>
    public static void Write(string text) => Console.Write(text);

    /// <summary>写一行，同时把原文追加进一个 StringBuilder（给「边输出边攒字符串」的题目用）。</summary>
    public static void ShowCaptured(StringBuilder sb, string? text = null)
    {
        Console.WriteLine(text);
        sb.AppendLine(text);
    }

    /// <summary>写内容不换行，同时追加进 StringBuilder。</summary>
    public static void WriteCaptured(StringBuilder sb, string text)
    {
        Console.Write(text);
        sb.Append(text);
    }
}
