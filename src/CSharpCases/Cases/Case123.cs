using System.Globalization;

namespace CSharpCases.Cases;

/// <summary>
/// 123 自定义格式化：<see cref="IFormattable"/> + <see cref="IFormatProvider"/>。
/// 教学点：C# 的格式化是「双向协议」——被格式化对象实现 <see cref="IFormattable"/>，
/// 拿到「格式串 + 提供者」两个参数自己决定怎么输出。
/// 这比 Python 的 <c>__format__</c> 多了一个维度（provider 决定了区域性规则），
/// 也正是 <c>string.Format</c>、插值字符串、<c>ToString("C2", culture)</c> 能统一工作的原因。
/// </summary>
public static class Case123
{
    public static string Number => "123";
    public static string Title => "自定义格式化";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();
        var price = new Money(1234.5m, "CNY");
        var inv = CultureInfo.InvariantCulture;

        sb.AppendLine("── 1. 实现 IFormattable 的类型能响应格式串 ──");
        sb.AppendLine($"price.ToString()                    → {price}");
        sb.AppendLine($"price.ToString(\"G\", Invariant)      → {price.ToString("G", inv)}");
        sb.AppendLine($"price.ToString(\"CNY\", Invariant)    → {price.ToString("CNY", inv)}");
        sb.AppendLine($"price.ToString(\"USD\", Invariant)    → {price.ToString("USD", inv)}");
        sb.AppendLine($"price.ToString(\"N2\", Invariant)     → {price.ToString("N2", inv)}");
        sb.AppendLine($"price:{price:0.00}（插值里的冒号后就是格式串）");

        sb.AppendLine();
        sb.AppendLine("── 2. provider 决定区域性行为 ──");
        foreach (var name in new[] { "zh-CN", "en-US", "de-DE" })
        {
            var c = CultureInfo.GetCultureInfo(name);
            sb.AppendLine($"  {name,-7} price.ToString(\"N2\", culture) = {price.ToString("N2", c),-16} 币种符号 = {c.NumberFormat.CurrencySymbol}");
        }

        sb.AppendLine();
        sb.AppendLine("── 3. 内置类型的 IFormattable 也在同一个协议里 ──");
        IFormattable d = 1234.5678m;
        sb.AppendLine($"decimal 1234.5678: F2 → {d.ToString("F2", inv)}，N0 → {d.ToString("N0", inv)}，E2 → {d.ToString("E2", inv)}");
        IFormattable dt = new DateTime(2026, 3, 7, 14, 5, 9);
        sb.AppendLine($"DateTime: yyyy/MM/dd → {dt.ToString("yyyy/MM/dd", inv)}，HH:mm → {dt.ToString("HH:mm", inv)}");

        sb.AppendLine();
        sb.AppendLine("── 4. 自定义 IFormatProvider：给整个格式化链路换语言 ──");
        var zhProvider = new LocalizedFormatProvider(new[] { "元", "万元", "亿元" });
        sb.AppendLine($"price.ToString(\"CNY\", 中文单位 provider)      → {price.ToString("CNY", zhProvider)}");
        sb.AppendLine($"金额 {12345678m:N0} 元 用中文单位             → {new Money(12345678m, "CNY").ToString("CNY", zhProvider)}");

        sb.AppendLine();
        sb.AppendLine("── 5. ICustomFormatter：拦截所有格式化请求 ──");
        var upperProvider = new UpperCaseFormatProvider();
        sb.AppendLine($"string.Format(UpperCaseProvider, \"{{0}} {{1}}\", \"hello\", \"world\") → {string.Format(upperProvider, "{0} {1}", "hello", "world")}");
        sb.AppendLine("ICustomFormatter 的优先级最高：只要 provider 实现了它，任何参数的格式化都先走这里。");

        sb.AppendLine();
        sb.AppendLine("── 6. 为什么这套设计好用 ──");
        var why = new[]
        {
            "被格式化对象只需实现一次 IFormattable，就能被所有调用方（插值、Format、StringBuilder.AppendFormat）复用",
            "区域性规则外置到 provider，业务对象不需要知道当前是哪个国家",
            "新增一种输出格式（如「带货币代码的审计格式」）不用改对象，只加一个格式串分支",
        };
        foreach (var w in why) sb.AppendLine($"  · {w}");

        sb.AppendLine();
        sb.AppendLine("── 7. 与 Python __format__ 的对照 ──");
        var cmp = new (string Dim, string Cs, string Py)[]
        {
            ("协议方法", "IFormattable.ToString(format, provider)", "__format__(self, spec)"),
            ("区域信息", "由 IFormatProvider 显式传入", "locale 参数或全局 locale"),
            ("格式串语法", "标准字母 + 自定义占位符", "PEP 3101 迷你语言"),
            ("全局拦截", "ICustomFormatter（可拦截一切）", "__format__ 各自实现，无统一拦截点"),
        };
        sb.AppendLine(string.Format("{0,-14}{1,-44}{2}", "维度", "C#", "Python"));
        foreach (var (dim, c, p) in cmp) sb.AppendLine(string.Format("{0,-14}{1,-44}{2}", dim, c, p));

        sb.AppendLine();
        sb.AppendLine("── 8. 实战建议 ──");
        sb.AppendLine("· 金额、度量值这类「带单位的数」强烈建议做成 IFormattable，比到处手拼字符串安全得多");
        sb.AppendLine("· 日志用 InvariantCulture，避免日志随服务器区域变化而变得不可解析");
        sb.AppendLine("· 用户界面才用 CurrentCulture，这是唯一该受区域影响的地方");

        return sb.ToString().TrimEnd();
    }

    /// <summary>带货币单位的金额，展示 IFormattable 的价值。</summary>
    internal readonly record struct Money(decimal Amount, string Currency) : IFormattable
    {
        public string ToString(string? format, IFormatProvider? formatProvider)
        {
            format ??= "G";
            formatProvider ??= CultureInfo.CurrentCulture;

            return format.ToUpperInvariant() switch
            {
                "G" => $"{Amount:N2} {Currency}",
                // 注意：格式串 "CNY" 是「格式」，不是币种；这里演示用 provider 决定单位说法
                "CNY" => FormatWithLocalUnits(formatProvider),
                "USD" => $"${Amount:N2} (USD)",
                "N2" or "N0" or "F2" => Amount.ToString(format, formatProvider),
                _ => Amount.ToString(format, formatProvider) + " " + Currency,
            };
        }

        private string FormatWithLocalUnits(IFormatProvider provider)
        {
            var (yuan, wan, yi) = provider.GetFormat(typeof(Money)) as (string, string, string)? ?? ("元", "万元", "亿元");
            var abs = Math.Abs(Amount);
            if (abs >= 100_000_000m) return $"{Amount / 100_000_000m:N2}{yi}";
            if (abs >= 10_000m) return $"{Amount / 10_000m:N2}{wan}";
            return $"{Amount.ToString("N2", provider)}{yuan}";
        }

        public override string ToString() => ToString("G", CultureInfo.CurrentCulture);
    }

    /// <summary>
    /// 自定义 provider：通过 GetFormat 交出「单位词表」，被 Money 请求 typeof(Money) 时返回。
    /// 这是 IFormatProvider 的第二种用法——不一定非得是 ICustomFormatter。
    /// </summary>
    internal sealed class LocalizedFormatProvider(string[] units) : IFormatProvider
    {
        public object? GetFormat(Type? formatType)
            => formatType == typeof(Money) ? (units[0], units[1], units[2]) : null;
    }

    /// <summary>把所有字符串参数转大写的 formatter，演示 ICustomFormatter 的全局拦截能力。</summary>
    internal sealed class UpperCaseFormatProvider : IFormatProvider, ICustomFormatter
    {
        public object? GetFormat(Type? formatType)
            => formatType == typeof(ICustomFormatter) ? this : null;

        public string Format(string? format, object? arg, IFormatProvider? formatProvider)
        {
            if (arg is null) return string.Empty;
            var text = arg.ToString() ?? string.Empty;
            return format?.ToUpperInvariant() == "LOWER" ? text.ToLowerInvariant() : text.ToUpperInvariant();
        }
    }
}
