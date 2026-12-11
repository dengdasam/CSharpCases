using System.Text;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 089 题 · 解码
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case089;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case089
{
    public static void Run()
    {
        var sb = new StringBuilder();
        const string text = "Hi 世界";

        ShowCaptured(sb, $"原文：{text}");
        ShowCaptured(sb);

        ShowCaptured(sb, "编码为字节序列：");
        foreach (var enc in new Encoding[] { Encoding.UTF8, Encoding.Unicode, Encoding.BigEndianUnicode, Encoding.ASCII })
        {
            var bytes = enc.GetBytes(text);
            ShowCaptured(sb, $"  {enc.WebName,-18} {bytes.Length,2} 字节：{Convert.ToHexString(bytes)}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "UTF-8 解码回字符串：");
        var utf8Bytes = Encoding.UTF8.GetBytes(text);
        var decoded = Encoding.UTF8.GetString(utf8Bytes);
        ShowCaptured(sb, $"  {Convert.ToHexString(utf8Bytes)} → \"{decoded}\"  与原串相等：{decoded == text}");

        ShowCaptured(sb);
        ShowCaptured(sb, "用错编码会怎样：");
        var asciiBytes = Encoding.ASCII.GetBytes(text);
        var asciiBack = Encoding.ASCII.GetString(asciiBytes);
        ShowCaptured(sb, $"  ASCII 编码 \"{text}\" → \"{asciiBack}\"   （中文全变 ?，不可逆）");

        var wrongDecode = Encoding.Latin1.GetString(utf8Bytes);
        ShowCaptured(sb, $"  UTF-8 字节用 Latin1 解 → \"{wrongDecode}\"   （乱码，俗称 mojibake）");

        ShowCaptured(sb);
        ShowCaptured(sb, "Base64 是编码不是加密：");
        var base64 = Convert.ToBase64String(utf8Bytes);
        ShowCaptured(sb, $"  Base64(UTF-8 bytes) = {base64}");
        ShowCaptured(sb, $"  解回 → \"{Encoding.UTF8.GetString(Convert.FromBase64String(base64))}\"");
        ShowCaptured(sb, "  注意：Base64 只是把二进制转成可打印字符，任何人拿到都能解开。");

        ShowCaptured(sb);
        ShowCaptured(sb, "常见规则：");
        ShowCaptured(sb, "  · 网络传输 / 文件存储 → UTF-8（.NET 内部 string 是 UTF-16，但 IO 默认 UTF-8）");
        ShowCaptured(sb, "  · 二进制协议字段 → 明确写死编码，别依赖默认值");
        ShowCaptured(sb, "  · 读写文件请用 File.ReadAllText(path, Encoding.UTF8) 显式指定");
        ShowCaptured(sb, "  · 永远不要用 Encoding.Default（.NET Core 起它就是 UTF-8，但老代码可能指望 GBK）");
    }
}
