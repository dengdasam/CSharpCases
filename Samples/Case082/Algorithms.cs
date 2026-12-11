using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 082 题 · 八进制转十进制
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case082;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case082
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();
        ShowCaptured(sb, "八进制   手写累加    Convert.ToInt32(s,8)   一致");
        ShowCaptured(sb, "------------------------------------------------");

        foreach (var octal in new[] { "0", "7", "10", "17", "777", "12345" })
        {
            var manual = FromOctalManual(octal);
            var builtin = Convert.ToInt32(octal, 8);
            ShowCaptured(sb, $"{octal,-8} {manual,10}   {builtin,20}   {(manual == builtin ? "✓" : "✗")}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "手写过程（以 12345₈ 为例）：");
        var demo = "12345";
        long acc = 0;
        for (var i = 0; i < demo.Length; i++)
        {
            var digit = demo[i] - '0';
            var before = acc;
            acc = acc * 8 + digit;
            ShowCaptured(sb, $"  第 {i + 1} 位 '{demo[i]}' → {before} × 8 + {digit} = {acc}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "同一数值的不同进制表示（255）：");
        ShowCaptured(sb, $"  十进制 255    八进制 {Convert.ToString(255, 8)}    十六进制 {Convert.ToString(255, 16)}    二进制 {Convert.ToString(255, 2)}");

        ShowCaptured(sb);
        ShowCaptured(sb, "Convert.ToInt64 的 fromBase 只支持 2 / 8 / 10 / 16（没有 36 进制）：");
        foreach (var (value, radix) in new[] { ("ff", 16), ("1010", 2), ("777", 8) })
            ShowCaptured(sb, $"  \"{value}\" 按 {radix} 进制 → 十进制 {Convert.ToInt64(value, radix)}");
        ShowCaptured(sb, $"  Convert.ToInt64(\"ff\", 16) = {Convert.ToInt64("ff", 16)}；想支持任意进制（最高 36）得自己写解析。");

        ShowCaptured(sb);
        ShowCaptured(sb, "非法输入会抛 FormatException：");
        try
        {
            _ = Convert.ToInt32("8", 8);   // 8 不是合法八进制数字
        }
        catch (FormatException)
        {
            ShowCaptured(sb, "  Convert.ToInt32(\"8\", 8) → FormatException（八进制不含 8）");
        }
        try
        {
            _ = Convert.ToInt64("zz", 36);   // 不支持 36 进制
        }
        catch (ArgumentException)
        {
            ShowCaptured(sb, "  Convert.ToInt64(\"zz\", 36) → ArgumentException: Invalid Base（fromBase 只支持 2/8/10/16）");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "提醒：以 0 开头的数字字面量在 C# 里不是八进制！");
        ShowCaptured(sb, "  C# 用 0x 表示十六进制、0b 表示二进制，八进制必须写 Convert.ToInt32(s, 8)。");
        ShowCaptured(sb, "  （Java / C 支持 0123 表示八进制，C# 刻意不支持，避免 0123 被误读。）");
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
