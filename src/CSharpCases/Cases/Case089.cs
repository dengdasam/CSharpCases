using System.Text;

namespace CSharpCases.Cases;

/// <summary>
/// 089 解码：字符串与字节序列的编码/解码。
/// 教学点：Encoding.UTF8 / Unicode / ASCII 的差异；
/// ASCII 编码中文会变 '?'（不可逆），UTF-8 每个中文 3 字节；
/// GetString / GetBytes 是对称操作，中间别用错编码。
/// </summary>
public static class Case089
{
    public static string Number => "089";
    public static string Title => "解码";

    public static string Run()
    {
        var sb = new StringBuilder();
        const string text = "Hi 世界";

        sb.AppendLine($"原文：{text}");
        sb.AppendLine();

        sb.AppendLine("编码为字节序列：");
        foreach (var enc in new Encoding[] { Encoding.UTF8, Encoding.Unicode, Encoding.BigEndianUnicode, Encoding.ASCII })
        {
            var bytes = enc.GetBytes(text);
            sb.AppendLine($"  {enc.WebName,-18} {bytes.Length,2} 字节：{Convert.ToHexString(bytes)}");
        }

        sb.AppendLine();
        sb.AppendLine("UTF-8 解码回字符串：");
        var utf8Bytes = Encoding.UTF8.GetBytes(text);
        var decoded = Encoding.UTF8.GetString(utf8Bytes);
        sb.AppendLine($"  {Convert.ToHexString(utf8Bytes)} → \"{decoded}\"  与原串相等：{decoded == text}");

        sb.AppendLine();
        sb.AppendLine("用错编码会怎样：");
        var asciiBytes = Encoding.ASCII.GetBytes(text);
        var asciiBack = Encoding.ASCII.GetString(asciiBytes);
        sb.AppendLine($"  ASCII 编码 \"{text}\" → \"{asciiBack}\"   （中文全变 ?，不可逆）");

        var wrongDecode = Encoding.Latin1.GetString(utf8Bytes);
        sb.AppendLine($"  UTF-8 字节用 Latin1 解 → \"{wrongDecode}\"   （乱码，俗称 mojibake）");

        sb.AppendLine();
        sb.AppendLine("Base64 是编码不是加密：");
        var base64 = Convert.ToBase64String(utf8Bytes);
        sb.AppendLine($"  Base64(UTF-8 bytes) = {base64}");
        sb.AppendLine($"  解回 → \"{Encoding.UTF8.GetString(Convert.FromBase64String(base64))}\"");
        sb.AppendLine("  注意：Base64 只是把二进制转成可打印字符，任何人拿到都能解开。");

        sb.AppendLine();
        sb.AppendLine("常见规则：");
        sb.AppendLine("  · 网络传输 / 文件存储 → UTF-8（.NET 内部 string 是 UTF-16，但 IO 默认 UTF-8）");
        sb.AppendLine("  · 二进制协议字段 → 明确写死编码，别依赖默认值");
        sb.AppendLine("  · 读写文件请用 File.ReadAllText(path, Encoding.UTF8) 显式指定");
        sb.AppendLine("  · 永远不要用 Encoding.Default（.NET Core 起它就是 UTF-8，但老代码可能指望 GBK）");

        return sb.ToString().TrimEnd();
    }
}
