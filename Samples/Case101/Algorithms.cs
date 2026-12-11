using System.Globalization;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 101 题 · 字符串插值与格式
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case101;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case101
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();
        var inv = CultureInfo.InvariantCulture;

        ShowCaptured(sb, "── 1. 常用格式说明符（InvariantCulture）──");
        ShowCaptured(sb, $"{"说明",-14}{"格式串",-10}{"输出",-24}备注");
        ShowCaptured(sb, new string('─', 72));

        var value = 1234.5678m;
        ShowCaptured(sb, $"{"定点小数",-14}{"F2",-10}{value.ToString("F2", inv),-24}默认 2 位，四舍五入（ bankers 除外）");
        ShowCaptured(sb, $"{"数字千分位",-14}{"N2",-10}{value.ToString("N2", inv),-24}自动加千分位，小数点永远不进小数位");
        ShowCaptured(sb, $"{"通用",-14}{"G4",-10}{value.ToString("G4", inv),-24}按有效位数截断，不用末尾 0");
        ShowCaptured(sb, $"{"科学计数",-14}{"E3",-10}{value.ToString("E3", inv),-24}指数 3 位，工程/仪表常用");

        var rate = 0.2567m;
        ShowCaptured(sb, $"{"百分比",-14}{"P1",-10}{rate.ToString("P1", inv),-24}内部先 ×100 再补 %");

        var money = 1234.5m;
        ShowCaptured(sb, $"{"货币",-14}{"C2",-10}{money.ToString("C2", inv),-24}用 culture 的币种符号，Invariant 下是 ¤");

        var n = 255;
        ShowCaptured(sb, $"{"十六进制",-14}{"X4",-10}{n.ToString("X4", inv),-24}补前导 0 到 4 位，大小写由 X/x 区分");
        ShowCaptured(sb, $"{"十进制补零",-14}{"D6",-10}{n.ToString("D6", inv),-24}只对整数有效，负数保留符号");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 对齐：, 正数右对齐 / 负数左对齐 ──");
        ShowCaptured(sb, "|" + $"{42,10}" + "|" + $"{42,-10}" + "|" + $"{42,10:N0}" + "|");
        ShowCaptured(sb, "|" + "右对齐 10".PadLeft(10) + "|" + "左对齐 10".PadRight(10) + "|" + "对齐+格式可组合".PadLeft(10)[^10..] + "|");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 自定义格式串：0 与 # 的区别 ──");
        ShowCaptured(sb, $"{"####.##",-10}→ {123.4m.ToString("####.##", inv),-12}（# 是「有就显示」，缺位不补）");
        ShowCaptured(sb, $"{"0000.00",-10}→ {123.4m.ToString("0000.00", inv),-12}（0 是「没也补 0」）");
        ShowCaptured(sb, $"{"#,##0.00",-10}→ {1234567.891m.ToString("#,##0.00", inv),-12}（千分位分组符可自定义）");
        ShowCaptured(sb, $"{"0.0%",-10}→ {rate.ToString("0.0%", inv),-12}（自定义百分号）");
        ShowCaptured(sb, $"{"(###) ###-####",-10}→ {13800138000L.ToString("(###) ###-####", inv),-12}（只对数字类型生效，string 没有这个方法）");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 日期时间格式 ──");
        var dt = new DateTime(2026, 3, 7, 14, 5, 9, 123);
        ShowCaptured(sb, $"{"标准格式",-12}{"含义",-18}输出");
        ShowCaptured(sb, $"{"d",-12}{"短日期",-18}{dt.ToString("d", inv)}");
        ShowCaptured(sb, $"{"D",-12}{"长日期",-18}{dt.ToString("D", inv)}");
        ShowCaptured(sb, $"{"t",-12}{"短时间",-18}{dt.ToString("t", inv)}");
        ShowCaptured(sb, $"{"s",-12}{"可排序 ISO",-18}{dt.ToString("s", inv)}");
        ShowCaptured(sb, $"{"o",-12}{"往返 round-trip",-18}{dt.ToString("o", inv)}");
        ShowCaptured(sb, $"{"yyyy-MM-dd HH:mm:ss.fff",-12}{"自定义",-18}{dt.ToString("yyyy-MM-dd HH:mm:ss.fff", inv)}");
        ShowCaptured(sb, $"{"yyyy/MM/dd ddd",-12}{"含星期缩写",-18}{dt.ToString("yyyy/MM/dd ddd", inv)}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 同一个数在不同 culture 下的样子 ──");
        var cultures = new[] { "en-US", "de-DE", "fr-FR", "zh-CN" };
        ShowCaptured(sb, $"{"culture",-8}{"N2",-16}{"C2",-16}小数分隔符");
        foreach (var name in cultures)
        {
            var c = CultureInfo.GetCultureInfo(name);
            ShowCaptured(sb, $"{name,-8}{value.ToString("N2", c),-16}{money.ToString("C2", c),-16}{c.NumberFormat.NumberDecimalSeparator}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "结论：格式化一律显式传 culture ——不传就走 CurrentCulture，");
        ShowCaptured(sb, "      同一份代码在服务器上可能输出 \"1,234.57\"，在客户机上可能输出 \"1.234,57\"。");
    }

    /// <summary>测试用：按 InvariantCulture 格式化金额，避免受机器区域设置影响。</summary>
        internal static string FormatMoney(decimal amount) => amount.ToString("N2", CultureInfo.InvariantCulture);

    /// <summary>测试用：格式化百分比。</summary>
    internal static string FormatPercent(decimal ratio) => ratio.ToString("P1", CultureInfo.InvariantCulture);
}
