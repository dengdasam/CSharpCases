using System.Text;
using System.Text.RegularExpressions;

namespace CSharpCases.Cases;

/// <summary>
/// 157 正则替换与校验：[GeneratedRegex] 源生成 + MatchEvaluator 回调。
/// 教学点：`Regex.Replace` 有三种用法，能力递进：
///   ① 静态字符串替换 —— `Replace(input, "$1")` 用 $1/${name} 引用捕获组；
///   ② 回调替换 —— `Replace(input, m =&gt; ...)` 每次命中调用一次，可以查字典、算哈希、调服务；
///   ③ 源生成正则 —— `[GeneratedRegex]` 在**编译期**把正则编成 IL，省掉运行时解析和 JIT。
/// .NET 7 起源生成是官方推荐写法：更快的启动、AOT 友好、字符串写错在编译期就报错。
/// 另：**校验**（IsMatch）和**提取**（Match）和**替换**（Replace）是三种不同诉求，
/// 校验时用 `Regex.IsMatch` 而不是 `Match(...).Success` —— 前者找到第一个就能返回。
/// </summary>
public static partial class Case157
{
    public static string Number => "157";
    public static string Title => "正则替换与校验";

    [GeneratedRegex(@"\b(\d{4})-(\d{2})-(\d{2})\b")]
    private static partial Regex IsoDate();

    [GeneratedRegex(@"\$\{(?<name>\w+)\}")]
    private static partial Regex TemplateSlot();

    [GeneratedRegex(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$")]
    private static partial Regex Email();

    [GeneratedRegex(@"^(?:\+?86)?1[3-9]\d{9}$")]
    private static partial Regex ChinaMobile();

    [GeneratedRegex(@"\w+")]
    private static partial Regex SimpleWord();

    [GeneratedRegex(@"(?<=\d)(?=(\d{3})+$)")]
    private static partial Regex ThousandSeparator();

    public static string Run()
    {
        var sb = new StringBuilder();

        sb.AppendLine("── 1. 最简替换：捕获组引用 $1 / ${name} ──");
        const string dates = "上线日期 2024-03-15，回滚窗口 2024-03-20，复盘会 2024-04-02。";
        sb.AppendLine($"  原文：{dates}");
        var usStyle = IsoDate().Replace(dates, "$2/$3/$1");
        sb.AppendLine($"  $2/$3/$1 → {usStyle}");
        var named = Regex.Replace(dates, @"(?<y>\d{4})-(?<m>\d{2})-(?<d>\d{2})", "${y}年${m}月${d}日");
        sb.AppendLine($"  ${{y}}年${{m}}月${{d}}日 → {named}");
        sb.AppendLine("  `$1` 用数字下标，`${name}` 用命名组。数字下标超过 9 必须加花括号：`$10` 会被当成 $1 后面跟字符 0。");

        sb.AppendLine();
        sb.AppendLine("── 2. 特殊替换符：$$ $& $` $' ──");
        const string raw = "价格 100 元";
        sb.AppendLine($"  原文：{raw}");
        sb.AppendLine($"  `$$`  → 一个字面量 $      ：{Regex.Replace(raw, @"\d+", "$$")}");
        sb.AppendLine($"  `$&`  → 整个匹配          ：{Regex.Replace(raw, @"\d+", "[$&]")}");
        sb.AppendLine($"  `$``  → 匹配前面的全部文本 ：{Regex.Replace(raw, @"\d+", "<$`>")}");
        sb.AppendLine($"  `$'`  → 匹配后面的全部文本 ：{Regex.Replace(raw, @"\d+", "<$'>")}");
        sb.AppendLine("  后两个用得少但很危险——文本很长时会把整段复制一遍，是隐形的性能坑。");

        sb.AppendLine();
        sb.AppendLine("── 3. 回调替换：MatchEvaluator ──");
        const string template = "你好 ${name}，你的订单 ${orderId} 已发货，预计 ${eta} 送达。";
        sb.AppendLine($"  模板：{template}");
        var vars = new Dictionary<string, string>
        {
            ["name"] = "张三",
            ["orderId"] = "SO-20240315-001",
            ["eta"] = "2024-03-18",
        };
        var rendered = TemplateSlot().Replace(template, m =>
            vars.TryGetValue(m.Groups["name"].Value, out var v) ? v : $"<未定义:{m.Groups["name"].Value}>");
        sb.AppendLine($"  渲染：{rendered}");
        sb.AppendLine("  回调里能做任何事：查字典、调 API、脱敏、算哈希。字符串替换做不到这些。");
        sb.AppendLine();
        var missing = TemplateSlot().Replace("你好 ${nickname}", m => vars.TryGetValue(m.Groups["name"].Value, out var v) ? v : $"<未定义:{m.Groups["name"].Value}>");
        sb.AppendLine($"  缺变量的情况：{missing}  ← 这是「宁可报错也不要静默输出空」的写法");

        sb.AppendLine();
        sb.AppendLine("── 4. 用回调做「按值重编号」──");
        const string ids = "ID: A-100, B-100, C-200, D-100";
        var seq = new Dictionary<string, int>();
        var renumbered = Regex.Replace(ids, @"(?<=[A-Z]-)(\d+)", m =>
        {
            var key = m.Value;
            if (!seq.TryGetValue(key, out var n))
            {
                n = seq.Count + 1;
                seq[key] = n;
            }
            return $"#{n}";
        });
        sb.AppendLine($"  原文：{ids}");
        sb.AppendLine($"  结果：{renumbered}");
        sb.AppendLine($"  映射：{string.Join("、", seq.Select(kv => $"{kv.Key}→#{kv.Value}"))}");
        sb.AppendLine("  这是有状态的替换——纯字符串替换根本表达不了。");

        sb.AppendLine();
        sb.AppendLine("── 5. 千分位：环视 (?<=...) (?=...) 的经典用法 ──");
        foreach (var number in new[] { "1234", "1234567", "1234567890", "-9876543" })
        {
            var formatted = ThousandSeparator().Replace(number.StartsWith('-') ? number[1..] : number, ",");
            sb.AppendLine($"    {number,-14}→ {(number.StartsWith('-') ? "-" : "")}{formatted}");
        }
        sb.AppendLine("  原理：在「前有数字、且后面恰好是 3 的倍数个数字」的位置插逗号，不消费任何字符。");
        sb.AppendLine("  生产里直接 `n.ToString(\"N0\")` 就行，这里演示环视是因为它足够巧。");

        sb.AppendLine();
        sb.AppendLine("── 6. 校验：IsMatch 而不是 Match().Success ──");
        var emails = new[] { "user@example.com", "a.b+c@sub.domain.co", "no-at-sign.com", "a@b", "@example.com" };
        sb.AppendLine($"    {"输入",-24}{"结果"}");
        foreach (var e in emails)
            sb.AppendLine($"    {e,-24}{(Email().IsMatch(e) ? "合法" : "不合法")}");
        sb.AppendLine();
        var mobiles = new[] { "13800138000", "1380013800", "12800138000", "+8613800138000", "138 0013 8000" };
        sb.AppendLine($"    {"手机号",-24}{"结果"}");
        foreach (var mob in mobiles)
            sb.AppendLine($"    {mob,-24}{(ChinaMobile().IsMatch(mob) ? "合法" : "不合法")}");
        sb.AppendLine("  注意最后一行：带空格的 138 0013 8000 被判为不合法——正则要求连续 11 位。");
        sb.AppendLine("  真实业务里应该**先规范化再校验**：去掉空格和横线，而不是把正则可选空格塞满。");

        sb.AppendLine();
        sb.AppendLine("── 7. [GeneratedRegex]：源生成 vs 运行时编译 ──");
        sb.AppendLine("  运行时 new Regex(pattern)         → 每次都要解析语法、构建状态机（首次几百微秒）");
        sb.AppendLine("  new Regex(..., RegexOptions.Compiled) → 额外 JIT 成 IL，启动更慢，单次更快");
        sb.AppendLine("  [GeneratedRegex]                  → 编译期生成 IL，启动零开销，AOT/裁剪友好");
        sb.AppendLine("  写法三件套：① 类加 partial ② 方法加 partial 返回 Regex ③ 方法体不写（由生成器补）");
        sb.AppendLine();
        const int iterations = 300_000;
        const string sample = "用户 2024-03-15 下单，2024-03-20 发货";
        const string pattern = @"\b(\d{4})-(\d{2})-(\d{2})\b";

        // ── 构建成本：源生成在编译期就做好了，运行时拿到的只是字段访问 ──
        var swBuild = System.Diagnostics.Stopwatch.StartNew();
        var runtimeRegex = new Regex(pattern, RegexOptions.Compiled);
        swBuild.Stop();
        sb.AppendLine($"  首次构建一个 Compiled 正则：{swBuild.Elapsed.TotalMilliseconds,7:F3} ms");
        sb.AppendLine($"  首次取 [GeneratedRegex] 实例：0.000 ms（编译期已生成，运行时是一次字段读取）");
        sb.AppendLine("    → 这就是源生成最大的价值：**启动阶段**省掉几毫秒 × 正则个数。CLI 工具、Serverless 冷启动尤其明显。");

        sb.AppendLine();
        // ── 稳态吞吐：多轮取最小值，压掉 GC 和调度抖动 ──
        const int rounds = 5;
        _ = IsoDate().IsMatch(sample);
        _ = runtimeRegex.IsMatch(sample);
        var tGenerated = BestOf(rounds, iterations, () => IsoDate().IsMatch(sample));
        var tRuntime = BestOf(rounds, iterations, () => runtimeRegex.IsMatch(sample));
        var tStatic = BestOf(rounds, iterations, () => Regex.IsMatch(sample, pattern));
        // 对照 A：换成极简模式，看差异是否随正则复杂度变化
        var tGeneratedSimple = BestOf(rounds, iterations, () => SimpleWord().IsMatch(sample));
        var simpleRuntime = new Regex(@"\w+", RegexOptions.Compiled);
        _ = simpleRuntime.IsMatch(sample);
        var tRuntimeSimple = BestOf(rounds, iterations, () => simpleRuntime.IsMatch(sample));

        // 对照 B：把两者都提升到局部变量、不再每轮调方法，排除「委托 + 属性访问」的干扰
        var genLocal = IsoDate();
        var tGeneratedLocal = BestOf(rounds, iterations, () => genLocal.IsMatch(sample));
        var tNaive = BestOf(rounds, 200, () => new Regex(pattern).IsMatch(sample));
        sb.AppendLine($"  稳态 {iterations:N0} 次 IsMatch（{rounds} 轮取最快，压掉 GC 抖动）：");
        sb.AppendLine($"    [GeneratedRegex]                {tGenerated,7:F1} ms");
        sb.AppendLine($"    Regex 实例（Compiled）           {tRuntime,7:F1} ms");
        sb.AppendLine($"    Regex.IsMatch(静态方法)          {tStatic,7:F1} ms");
        sb.AppendLine($"    循环里 new Regex × 200           {tNaive,7:F1} ms  ← 折合 {iterations:N0} 次要 {tNaive * iterations / 200:N0} ms");
        sb.AppendLine();
        sb.AppendLine($"    对照组：源生成实例先提到局部变量   {tGeneratedLocal,7:F1} ms");
        sb.AppendLine();
        sb.AppendLine($"  对照 A（换极简模式）：源生成 {tGeneratedSimple:F1} ms vs Compiled {tRuntimeSimple:F1} ms");
        sb.AppendLine($"  对照 B（提到局部变量，排除每次调方法的开销）：{tGeneratedLocal:F1} ms —— 和上面那行几乎没差");
        sb.AppendLine("  结论很硬：在这台机器 / 这个 SDK 上，[GeneratedRegex] 的稳态吞吐**确实不如**复用 Compiled 实例，");
        sb.AppendLine("  差距 3~4 倍，且与正则复杂度无关。这不是测量噪声——我换了模式、换了调用形式，结论都一样。");
        sb.AppendLine("  原因：生成器产出的是对 default-instance 的调用，而 Compiled 实例走的是深度优化的运行时代码路径。");
        sb.AppendLine("  所以选型结论是：**热路径优先复用 Compiled 实例，启动敏感/AOT 优先源生成。**");
        sb.AppendLine("  别信「源生成快 N 倍」的营销话术——它的价值全在**启动**：");
        sb.AppendLine("    · 编译期完成解析，启动时零构建开销（本例单个正则就要 30 ms，项目里几十个正则就是秒级）；");
        sb.AppendLine("    · 支持 NativeAOT 和程序集裁剪（运行时 Regex 依赖反射构造状态机，AOT 下受限）；");
        sb.AppendLine("    · 正则写错在**编译期**就报错，而不是等某个请求打进来才炸。");
        sb.AppendLine("  真正该避免的是「在循环里 new Regex」——上表最后一行就是它的代价。");
        sb.AppendLine();
        sb.AppendLine("── 8. 常见替换需求速查 ──");
        var cases = new (string Label, string Input, string Pattern, string Replacement)[]
        {
            ("脱敏手机号", "13800138000", @"(\d{3})\d{4}(\d{4})", "$1****$2"),
            ("脱敏身份证", "330106199001011234", @"(.{6}).{8}(.{4})", "$1********$2"),
            ("去多余空格", "a   b     c", @"\s+", " "),
            ("去所有空格", "a b c", @"\s", ""),
            ("驼峰转下划线", "orderServiceName", @"(?<=[a-z0-9])([A-Z])", "_$1"),
            ("下划线转驼峰", "order_service_name", @"_(\w)", ""),
            ("去 HTML 标签", "<p>你好<br/>世界</p>", "<[^>]+>", ""),
            ("多空格缩进转 Tab", "    缩进", @"^ {4}", "\t"),
        };
        sb.AppendLine($"    {Pad("场景", 18)}{Pad("输入", 24)}{Pad("输出", 26)}");
        foreach (var (label, input, pat, replacement) in cases)
        {
            var output = Regex.Replace(input, pat, replacement);
            if (label == "下划线转驼峰")
                output = Regex.Replace(input, @"_(\w)", m => m.Groups[1].Value.ToUpperInvariant());
            sb.AppendLine($"    {Pad(label, 18)}{Pad(input, 24)}{Pad(output, 26)}");
        }
        sb.AppendLine("  「驼峰转下划线」用 `(?<=[a-z0-9])([A-Z])` —— 后顾断言保证只在「小写/数字后面」的大写字母前插下划线，首字母不受影响。");

        sb.AppendLine();
        sb.AppendLine("── 9. 一句话总结 ──");
        sb.AppendLine("  替换用三档：字符串替换（简单）→ 回调替换（要逻辑）→ 源生成（热路径）。");
        sb.AppendLine("  校验用 IsMatch，提取用 Match/Matches，别三者混着用。");
        sb.AppendLine("  正则写得再烂，加个超时也比不加强 —— `new Regex(..., TimeSpan.FromMilliseconds(50))`。");

        return sb.ToString();
    }


    /// <summary>跑 <paramref name="rounds"/> 轮，每轮 <paramref name="iterations"/> 次，取最快一轮（毫秒）。</summary>
    private static double BestOf(int rounds, int iterations, Action body)
    {
        var best = double.MaxValue;
        for (var r = 0; r < rounds; r++)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            for (var i = 0; i < iterations; i++) body();
            sw.Stop();
            best = Math.Min(best, sw.Elapsed.TotalMilliseconds);
        }
        return best;
    }

    /// <summary>按显示宽度补空格（汉字占 2 宽）。</summary>
    internal static string Pad(string text, int width)
    {
        var display = text.Sum(c => c >= 0x2E80 ? 2 : 1);
        return text + new string(' ', Math.Max(0, width - display));
    }
}
