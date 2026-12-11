namespace CSharpCases.Cases;

/// <summary>
/// 082 八进制转十进制：把八进制字符串转成十进制整数。
/// 教学点：Convert.ToInt32(s, 8) 一行搞定 vs 手写按位累加；
/// 顺便演示二进制、十六进制、任意基数（2~36）的通用转换。
/// </summary>
public static class Case082
{
    public static string Number => "082";
    public static string Title => "八进制转十进制";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("八进制   手写累加    Convert.ToInt32(s,8)   一致");
        sb.AppendLine("------------------------------------------------");

        foreach (var octal in new[] { "0", "7", "10", "17", "777", "12345" })
        {
            var manual = FromOctalManual(octal);
            var builtin = Convert.ToInt32(octal, 8);
            sb.AppendLine($"{octal,-8} {manual,10}   {builtin,20}   {(manual == builtin ? "✓" : "✗")}");
        }

        sb.AppendLine();
        sb.AppendLine("手写过程（以 12345₈ 为例）：");
        var demo = "12345";
        long acc = 0;
        for (var i = 0; i < demo.Length; i++)
        {
            var digit = demo[i] - '0';
            var before = acc;
            acc = acc * 8 + digit;
            sb.AppendLine($"  第 {i + 1} 位 '{demo[i]}' → {before} × 8 + {digit} = {acc}");
        }

        sb.AppendLine();
        sb.AppendLine("同一数值的不同进制表示（255）：");
        sb.AppendLine($"  十进制 255    八进制 {Convert.ToString(255, 8)}    十六进制 {Convert.ToString(255, 16)}    二进制 {Convert.ToString(255, 2)}");

        sb.AppendLine();
        sb.AppendLine("Convert.ToInt64 的 fromBase 只支持 2 / 8 / 10 / 16（没有 36 进制）：");
        foreach (var (value, radix) in new[] { ("ff", 16), ("1010", 2), ("777", 8) })
            sb.AppendLine($"  \"{value}\" 按 {radix} 进制 → 十进制 {Convert.ToInt64(value, radix)}");
        sb.AppendLine($"  Convert.ToInt64(\"ff\", 16) = {Convert.ToInt64("ff", 16)}；想支持任意进制（最高 36）得自己写解析。");

        sb.AppendLine();
        sb.AppendLine("非法输入会抛 FormatException：");
        try
        {
            _ = Convert.ToInt32("8", 8);   // 8 不是合法八进制数字
        }
        catch (FormatException)
        {
            sb.AppendLine("  Convert.ToInt32(\"8\", 8) → FormatException（八进制不含 8）");
        }
        try
        {
            _ = Convert.ToInt64("zz", 36);   // 不支持 36 进制
        }
        catch (ArgumentException)
        {
            sb.AppendLine("  Convert.ToInt64(\"zz\", 36) → ArgumentException: Invalid Base（fromBase 只支持 2/8/10/16）");
        }

        sb.AppendLine();
        sb.AppendLine("提醒：以 0 开头的数字字面量在 C# 里不是八进制！");
        sb.AppendLine("  C# 用 0x 表示十六进制、0b 表示二进制，八进制必须写 Convert.ToInt32(s, 8)。");
        sb.AppendLine("  （Java / C 支持 0123 表示八进制，C# 刻意不支持，避免 0123 被误读。）");

        return sb.ToString().TrimEnd();
    }

    internal static int FromOctalManual(string octal)
    {
        var result = 0;
        foreach (var ch in octal)
        {
            if (ch is < '0' or > '7') throw new FormatException($"'{ch}' 不是合法八进制数字");
            result = result * 8 + (ch - '0');
        }
        return result;
    }
}
