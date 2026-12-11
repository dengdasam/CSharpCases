using System.Globalization;

namespace CSharpCases.Cases;

/// <summary>
/// 101 字符串插值与格式：<c>$"{x:N2}"</c> 一族格式串的全景。
/// 教学点：格式串分三段——对齐（<c>,10</c> 正数右对齐、<c>,-10</c> 负数左对齐）、
/// 格式说明符（<c>N/F/C/P/E/X/D</c> 各有含义）、以及它们都受 <see cref="CultureInfo"/> 影响。
/// 同一个数字在不同文化下打印出来完全不同，这是从 Python 迁移过来最容易踩的坑。
/// </summary>
public static class Case101
{
    public static string Number => "101";
    public static string Title => "字符串插值与格式";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();
        var inv = CultureInfo.InvariantCulture;

        sb.AppendLine("── 1. 常用格式说明符（InvariantCulture）──");
        sb.AppendLine($"{"说明",-14}{"格式串",-10}{"输出",-24}备注");
        sb.AppendLine(new string('─', 72));

        var value = 1234.5678m;
        sb.AppendLine($"{"定点小数",-14}{"F2",-10}{value.ToString("F2", inv),-24}默认 2 位，四舍五入（ bankers 除外）");
        sb.AppendLine($"{"数字千分位",-14}{"N2",-10}{value.ToString("N2", inv),-24}自动加千分位，小数点永远不进小数位");
        sb.AppendLine($"{"通用",-14}{"G4",-10}{value.ToString("G4", inv),-24}按有效位数截断，不用末尾 0");
        sb.AppendLine($"{"科学计数",-14}{"E3",-10}{value.ToString("E3", inv),-24}指数 3 位，工程/仪表常用");

        var rate = 0.2567m;
        sb.AppendLine($"{"百分比",-14}{"P1",-10}{rate.ToString("P1", inv),-24}内部先 ×100 再补 %");

        var money = 1234.5m;
        sb.AppendLine($"{"货币",-14}{"C2",-10}{money.ToString("C2", inv),-24}用 culture 的币种符号，Invariant 下是 ¤");

        var n = 255;
        sb.AppendLine($"{"十六进制",-14}{"X4",-10}{n.ToString("X4", inv),-24}补前导 0 到 4 位，大小写由 X/x 区分");
        sb.AppendLine($"{"十进制补零",-14}{"D6",-10}{n.ToString("D6", inv),-24}只对整数有效，负数保留符号");

        sb.AppendLine();
        sb.AppendLine("── 2. 对齐：, 正数右对齐 / 负数左对齐 ──");
        sb.AppendLine("|" + $"{42,10}" + "|" + $"{42,-10}" + "|" + $"{42,10:N0}" + "|");
        sb.AppendLine("|" + "右对齐 10".PadLeft(10) + "|" + "左对齐 10".PadRight(10) + "|" + "对齐+格式可组合".PadLeft(10)[^10..] + "|");

        sb.AppendLine();
        sb.AppendLine("── 3. 自定义格式串：0 与 # 的区别 ──");
        sb.AppendLine($"{"####.##",-10}→ {123.4m.ToString("####.##", inv),-12}（# 是「有就显示」，缺位不补）");
        sb.AppendLine($"{"0000.00",-10}→ {123.4m.ToString("0000.00", inv),-12}（0 是「没也补 0」）");
        sb.AppendLine($"{"#,##0.00",-10}→ {1234567.891m.ToString("#,##0.00", inv),-12}（千分位分组符可自定义）");
        sb.AppendLine($"{"0.0%",-10}→ {rate.ToString("0.0%", inv),-12}（自定义百分号）");
        sb.AppendLine($"{"(###) ###-####",-10}→ {13800138000L.ToString("(###) ###-####", inv),-12}（只对数字类型生效，string 没有这个方法）");

        sb.AppendLine();
        sb.AppendLine("── 4. 日期时间格式 ──");
        var dt = new DateTime(2026, 3, 7, 14, 5, 9, 123);
        sb.AppendLine($"{"标准格式",-12}{"含义",-18}输出");
        sb.AppendLine($"{"d",-12}{"短日期",-18}{dt.ToString("d", inv)}");
        sb.AppendLine($"{"D",-12}{"长日期",-18}{dt.ToString("D", inv)}");
        sb.AppendLine($"{"t",-12}{"短时间",-18}{dt.ToString("t", inv)}");
        sb.AppendLine($"{"s",-12}{"可排序 ISO",-18}{dt.ToString("s", inv)}");
        sb.AppendLine($"{"o",-12}{"往返 round-trip",-18}{dt.ToString("o", inv)}");
        sb.AppendLine($"{"yyyy-MM-dd HH:mm:ss.fff",-12}{"自定义",-18}{dt.ToString("yyyy-MM-dd HH:mm:ss.fff", inv)}");
        sb.AppendLine($"{"yyyy/MM/dd ddd",-12}{"含星期缩写",-18}{dt.ToString("yyyy/MM/dd ddd", inv)}");

        sb.AppendLine();
        sb.AppendLine("── 5. 同一个数在不同 culture 下的样子 ──");
        var cultures = new[] { "en-US", "de-DE", "fr-FR", "zh-CN" };
        sb.AppendLine($"{"culture",-8}{"N2",-16}{"C2",-16}小数分隔符");
        foreach (var name in cultures)
        {
            var c = CultureInfo.GetCultureInfo(name);
            sb.AppendLine($"{name,-8}{value.ToString("N2", c),-16}{money.ToString("C2", c),-16}{c.NumberFormat.NumberDecimalSeparator}");
        }

        sb.AppendLine();
        sb.AppendLine("结论：格式化一律显式传 culture ——不传就走 CurrentCulture，");
        sb.AppendLine("      同一份代码在服务器上可能输出 \"1,234.57\"，在客户机上可能输出 \"1.234,57\"。");

        return sb.ToString().TrimEnd();
    }

    /// <summary>测试用：按 InvariantCulture 格式化金额，避免受机器区域设置影响。</summary>
    internal static string FormatMoney(decimal amount) => amount.ToString("N2", CultureInfo.InvariantCulture);

    /// <summary>测试用：格式化百分比。</summary>
    internal static string FormatPercent(decimal ratio) => ratio.ToString("P1", CultureInfo.InvariantCulture);
}
