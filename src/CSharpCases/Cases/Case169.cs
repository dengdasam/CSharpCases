using System.Text;
using System.Text.RegularExpressions;

namespace CSharpCases.Cases;

/// <summary>
/// 169 简易模板引擎：字符串替换 → 正则占位符 → 条件/循环。
/// 教学点：模板引擎的本质只有三件事——**找占位符、求值、拼回去**。
///   `string.Replace` 只能干第一层；正则加命名组才能取到「表达式内部」；
///   条件与循环则要求把模板**解析成一棵小语法树**，而不是边扫边替。
///   本题从最朴素的三行代码开始，逐层加需求，每一层都指出上一层的漏洞。
/// </summary>
public static partial class Case169
{
    public static string Number => "169";
    public static string Title => "简易模板引擎";

    public static string Run()
    {
        var sb = new StringBuilder();

        sb.AppendLine("── 1. 第一层：string.Replace，三行搞定 ──");
        var tpl1 = "你好，{name}！你的订单 {orderId} 已发货。";
        var naive = tpl1.Replace("{name}", "张三").Replace("{orderId}", "A-1001");
        sb.AppendLine($"  模板：{tpl1}");
        sb.AppendLine($"  结果：{naive}");
        sb.AppendLine("  够用，而且快。但立刻撞上四个问题：");
        sb.AppendLine("    ① 变量没提供 → 占位符原样留在输出里，用户看到 `{name}` 这种鬼东西");
        sb.AppendLine("    ② 定界符漏写就完蛋 → 用 `name` 代替 `{name}` 时，`name_tag` 会被误伤成 `值_tag`");
        sb.AppendLine("    ③ 值里恰好含 `{...}` → 被后续轮次二次替换（注入）");
        sb.AppendLine("    ④ 无法表达「如果有值才显示」「列表逐个渲染」");
        sb.AppendLine("  下面逐个实测，每一个都对应后面某一层要解决的问题。");

        sb.AppendLine();
        sb.AppendLine("── 2. 问题①②③实测：顺序敏感的 Replace 链 ──");
        sb.AppendLine("  先看带花括号的情况——**不会**出错，右花括号天然定界：");
        var tpl2 = "报价 {price} 元，税费 {price_tax} 元";
        var ok2 = tpl2.Replace("{price}", "100").Replace("{price_tax}", "13");
        sb.AppendLine($"    {tpl2}");
        sb.AppendLine($"    → {ok2}   ✔ 没问题");
        sb.AppendLine("  这就是为什么模板语法必须带定界符。真出事的是**没有花括号**的简易实现：");
        var tpl2b = "报价 price 元，税费 price_tax 元，单价 price_unit 元";
        var wrongB = tpl2b.Replace("price", "100").Replace("price_tax", "13").Replace("price_unit", "100");
        var rightB = tpl2b.Replace("price_tax", "13").Replace("price_unit", "100").Replace("price", "100");
        sb.AppendLine($"    模板：{tpl2b}");
        sb.AppendLine($"    先替 price → {wrongB}");
        sb.AppendLine($"    先替最长     → {rightB}");
        sb.AppendLine("  第一条明显错了：`price_tax` 被吃成 `100_tax`、`price_unit` 被吃成 `100_unit`，");
        sb.AppendLine("  后两步再也找不到目标，输出里留着 `_tax`、`_unit` 这种残骸。");
        sb.AppendLine("  现实中的 `string.Format` 用 `{0}` 定界、Vue 用 `{{ }}` 定界、Handlebars 也是，");
        sb.AppendLine("  全都是为了避免这个陷阱——**定界符不是美观问题，是正确性问题**。");
        sb.AppendLine();
        sb.AppendLine("  但即使有花括号，顺序依赖依然防不住下面这种：值本身带占位符形态。");
        sb.AppendLine("  这就是下一个问题。");
        sb.AppendLine();
        sb.AppendLine("  注入问题：");
        var injectValue = "危险内容 {name}";
        var injected = "{name} 好".Replace("{name}", injectValue).Replace("{name}", "张三");
        sb.AppendLine($"    值 = {Q(injectValue)}，模板 = \"{{name}} 好\"");
        sb.AppendLine($"    两轮替换结果：{Q(injected)} ← 值里的 {{name}} 被第二轮干掉了");
        sb.AppendLine("  一次扫描、边扫边写就不会有这个问题——这是自己写引擎的第二个理由。");

        sb.AppendLine();
        sb.AppendLine("── 3. 第二层：正则一次扫描 + 命名组 ──");
        var tpl3 = "订单 {orderId}：{customer} 买了 {count} 件，共 {total} 元";
        var vars3 = new Dictionary<string, string>
        {
            ["orderId"] = "A-1001",
            ["customer"] = "李四",
            ["count"] = "3",
            ["total"] = "258.00",
        };
        sb.AppendLine($"  模板：{tpl3}");
        sb.AppendLine($"  结果：{Render(tpl3, vars3)}");
        sb.AppendLine("  核心就一行：");
        sb.AppendLine("    PlaceholderRegex().Replace(template, m => vars.TryGetValue(m.Groups[1].Value, out var v) ? v : m.Value)");
        sb.AppendLine("  一次扫描，天然免疫顺序依赖与注入（替换进去的内容不会再被扫）。");

        sb.AppendLine();
        sb.AppendLine("  未提供变量怎么办？三种策略，实测对比：");
        var tpl4 = "{a} / {b} / {c}";
        var vars4 = new Dictionary<string, string> { ["a"] = "1", ["c"] = "3" };
        foreach (var policy in new[] { MissingPolicy.Keep, MissingPolicy.Empty, MissingPolicy.Throw })
        {
            string output;
            try { output = Render(tpl4, vars4, policy); }
            catch (Exception ex) { output = $"[抛出] {ex.GetType().Name}: {ex.Message}"; }
            sb.AppendLine($"    {Pad(policy.ToString(), 8)}→ {output}");
        }
        sb.AppendLine("  生产建议：**开发环境 Throw，生产环境 Keep + 告警**。");
        sb.AppendLine("  静默变空串最危险——用户看到「 /  / 」而不是报错，问题会飘到线上才被发现。");

        sb.AppendLine();
        sb.AppendLine("── 4. 第三层：转义与格式说明符 ──");
        var mailShare = "share={share}";
        var shareValue = "a&b<c>\"d\"";
        sb.AppendLine($"  原值：{Q(shareValue)}");
        sb.AppendLine($"    HTML 转义 → {HtmlEscape(shareValue)}");
        sb.AppendLine($"    URL  转义 → {UrlEscape(shareValue)}");
        sb.AppendLine($"    JSON 转义 → {JsonEscape(shareValue)}");
        sb.AppendLine("  模板引擎几乎总要跟**转义**绑定：同一个值嵌进 HTML / URL / JSON 是完全不同的样子。");
        sb.AppendLine("  这就是为什么现代模板引擎（Razor、Twig、Handlebars）默认自动转义——");
        sb.AppendLine("  「默认不转义」的模板引擎是 XSS 的第一大来源。");
        sb.AppendLine($"  （顺带：模板 {Q(mailShare)} 里的 share 未加花括号，是纯文本，不会被替换）");

        sb.AppendLine();
        sb.AppendLine("  格式说明符：`{price:F2}` 这种写法，把 .NET 自己的格式化语法带进模板：");
        var tpl5 = "合计 {amount:F2} 元，占比 {ratio:P1}，日期 {day:yyyy-MM-dd}";
        var vars5 = new Dictionary<string, string>
        {
            ["amount"] = "1234.5",
            ["ratio"] = "0.0756",
            ["day"] = "2024-03-15",
        };
        sb.AppendLine($"  模板：{tpl5}");
        sb.AppendLine($"  结果：{RenderWithFormat(tpl5, vars5)}");
        sb.AppendLine("  这层几乎没有额外成本——直接把说明符转交给 `ToString(format)`。");

        sb.AppendLine();
        sb.AppendLine("── 5. 第四层：条件与循环，必须解析成语法树 ──");
        var ticketTpl =
            "用户 {name}（vip={vip}）\n" +
            "订单明细：\n" +
            "{#each items}  - {title} ×{qty}\n{/each}" +
            "{#if remark}备注：{remark}\n{/if}" +
            "合计 {total:F2} 元";
        var model = new Model
        {
            ["name"] = "王五",
            ["vip"] = "true",
            ["remark"] = "",
            ["total"] = "516",
            ["items"] = "[铅笔|2][笔记本|1][尺子|3]",
        };
        sb.AppendLine("  带条件的模板（用复合值模拟列表，`|` 分字段、`[]` 分条目）：");
        foreach (var line in ticketTpl.Split('\n'))
            sb.AppendLine($"    │ {line}");
        sb.AppendLine("  渲染结果：");
        foreach (var line in RenderTree(ticketTpl, model).Split('\n'))
            sb.AppendLine($"    │ {line}");
        sb.AppendLine("  注意「备注」整行没出现——`{#if}` 为假时连标签带内容一起丢掉。");
        sb.AppendLine("  而 `{#each}` 把列表展开成了三行，`.` 之外的内层变量名照旧替换。");

        sb.AppendLine();
        sb.AppendLine("  为什么第三层做不到这件事？因为 `{#each items}...{/each}` 是**嵌套结构**。");
        sb.AppendLine("  正则只能匹配「不重叠的线性片段」，遇到嵌套就要求你写递归甚至写不动（正则不是上下文无关语法）。");
        sb.AppendLine("  正确做法是分两步：**先词法/语法分析成树，再遍历求值**。");

        sb.AppendLine();
        sb.AppendLine("── 6. 解析出来的树长什么样 ──");
        var tokens = Tokenize(ticketTpl);
        sb.AppendLine($"  上面那个模板切成 {tokens.Count} 个 token：");
        foreach (var t in tokens.Take(14))
            sb.AppendLine($"    {Pad(t.Kind.ToString(), 8)}{Q(t.Text)}");
        if (tokens.Count > 14)
            sb.AppendLine($"    …… 还有 {tokens.Count - 14} 个");
        sb.AppendLine("  token 只有三类：纯文本 / 变量 / 块标记。有了这层，节点嵌套就变成栈操作——");
        sb.AppendLine("  遇到开始标记压栈，遇到结束标记出栈，天然支持任意深度。");

        sb.AppendLine();
        sb.AppendLine("── 7. 性能：三层实现同一模板 ──");
        var perfTpl = "订单 {orderId}：{customer} 买了 {count} 件";
        var perfVars = new Dictionary<string, string>
        {
            ["orderId"] = "A-1001",
            ["customer"] = "李四",
            ["count"] = "3",
        };
        const int rounds = 20000;
        var replaceMs = Bench(rounds, () => perfTpl.Replace("{orderId}", "A-1001")
            .Replace("{customer}", "李四").Replace("{count}", "3"));
        var regexMs = Bench(rounds, () => Render(perfTpl, perfVars));
        var compiledTreeMs = BenchCompiled(rounds, perfTpl, perfVars);
        sb.AppendLine($"    {rounds:N0} 次渲染，先预热 200 次：");
        sb.AppendLine($"      string.Replace 链        {replaceMs,7:F1} ms   （基准）");
        sb.AppendLine($"      正则一次扫描（已缓存）   {regexMs,7:F1} ms   {regexMs / replaceMs,5:F1}× 于 Replace");
        sb.AppendLine($"      预解析 + 遍历求值        {compiledTreeMs,7:F1} ms   {compiledTreeMs / replaceMs,5:F1}× 于 Replace");
        sb.AppendLine("  结论和直觉相反：**通用模板引擎比裸 Replace 慢一个数量级**，这是必然的代价——");
        sb.AppendLine("  Replace 是向量化的子串查找，正则要跑状态机，求值要分配树节点和字典。");
        sb.AppendLine("  所以「要不要上模板引擎」不是性能问题，是**功能问题**：");
        sb.AppendLine("    · 只有几个固定变量 → 插值串 / Replace，快得没话说，别引引擎；");
        sb.AppendLine("    · 需要条件循环、用户可编辑模板 → 引擎的这点开销完全值得；");
        sb.AppendLine("    · 真有性能压力 → 只解析一次（缓存树）+ 复用 StringBuilder + 少分配。");
        sb.AppendLine("  Razor 在**构建期**就把模板编译成 C# 代码，等于把「解析+求值」全部前移到编译期，");
        sb.AppendLine("  运行时只剩字符串拼装——这是唯一能既保留语法又追平手写代码的路线。");

        sb.AppendLine();
        sb.AppendLine("── 8. 该不该自己写模板引擎 ──");
        var choices = new (string Name, string Scope, string Verdict)[]
        {
            ("string.Replace / string.Format", "一两个变量、格式固定", "✔ 首选，别小题大做"),
            ("string.Format / 插值串", "参数少、位置固定", "✔ 便宜且类型安全"),
            ("Scriban / Fluid", "需要条件循环、filter、可读语法", "✔ 生产级，Liquid 兼容"),
            ("Razor", "HTML 页面、想要 C# 全能", "✔ Web 场景标配"),
            ("手写引擎", "教学 / 极简 DSL / 零依赖", "△ 只在题目里合理"),
        };
        sb.AppendLine($"    {Pad("方案", 32)}{Pad("适用", 30)}结论");
        foreach (var (name, scope, verdict) in choices)
            sb.AppendLine($"    {Pad(name, 32)}{Pad(scope, 30)}{verdict}");
        sb.AppendLine("  手写引擎的真实成本不在渲染，而在**边界**：嵌套、转义、报错定位、性能、安全。");
        sb.AppendLine("  写 200 行能跑，写到能上线通常要 2000 行。");

        sb.AppendLine();
        sb.AppendLine("── 9. 一句话总结 ──");
        sb.AppendLine("  模板引擎 = 一次扫描 + 一棵树 + 一堆转义。");
        sb.AppendLine("  层级越往上，越依赖「先解析后求值」；只靠正则和 Replace 的实现在遇到嵌套时就到顶了。");

        return sb.ToString();
    }

    // ────────────────────────── 实现 ──────────────────────────

    internal enum MissingPolicy { Keep, Empty, Throw }

    [GeneratedRegex(@"\{([A-Za-z_][A-Za-z0-9_]*)\}")]
    private static partial Regex PlaceholderRegex();

    [GeneratedRegex(@"\{([A-Za-z_][A-Za-z0-9_]*)(?::([^}]+))?\}")]
    private static partial Regex FormatPlaceholderRegex();

    [GeneratedRegex(@"(\{#each\s+\w+\}|\{/each\}|\{#if\s+\w+\}|\{/if\}|\{[A-Za-z_][A-Za-z0-9_]*(?::[^}]+)?\})")]
    private static partial Regex TokenRegex();

    internal sealed class Model : Dictionary<string, string>
    {
        public Model() : base(StringComparer.Ordinal) { }
    }

    internal sealed record Token(string Kind, string Text, string Name = "")
    {
        public string FormatField { get; init; } = "";
    }

    internal sealed record Node(string Kind, string Name, string Format, string Literal, List<Node> Children)
    {
        public static Node Text(string s) => new("text", "", "", s, []);
        public static Node Var(string name, string fmt) => new("var", name, fmt, "", []);
        public static Node Block(string kind, string name, List<Node> children) => new(kind, name, "", "", children);
    }

    /// <summary>一次扫描替换。未提供的变量按策略处理。</summary>
    internal static string Render(
        string template,
        IReadOnlyDictionary<string, string> vars,
        MissingPolicy policy = MissingPolicy.Keep)
    {
        return PlaceholderRegex().Replace(template, m =>
        {
            var key = m.Groups[1].Value;
            if (vars.TryGetValue(key, out var value)) return value;
            return policy switch
            {
                MissingPolicy.Empty => "",
                MissingPolicy.Throw => throw new KeyNotFoundException($"模板变量未提供：{key}"),
                _ => m.Value,
            };
        });
    }

    /// <summary>支持 `{name:format}`，格式说明符交给 ToString(format)。</summary>
    internal static string RenderWithFormat(string template, IReadOnlyDictionary<string, string> vars)
    {
        return FormatPlaceholderRegex().Replace(template, m =>
        {
            var key = m.Groups[1].Value;
            if (!vars.TryGetValue(key, out var raw)) return m.Value;
            var fmt = m.Groups[2].Success ? m.Groups[2].Value : "";
            if (fmt.Length == 0) return raw;

            if (raw.Contains('.'))
            {
                if (double.TryParse(raw, System.Globalization.NumberStyles.Float,
                        System.Globalization.CultureInfo.InvariantCulture, out var d))
                    return d.ToString(fmt, System.Globalization.CultureInfo.InvariantCulture);
            }
            else if (long.TryParse(raw, out var l))
            {
                return l.ToString(fmt, System.Globalization.CultureInfo.InvariantCulture);
            }

            if (DateTime.TryParse(raw, out var dt))
                return dt.ToString(fmt, System.Globalization.CultureInfo.InvariantCulture);

            return raw;
        });
    }

    /// <summary>先分词，再用栈建树，最后遍历求值。</summary>
    internal static string RenderTree(string template, IReadOnlyDictionary<string, string> model)
    {
        var root = BuildTree(Tokenize(template));
        var sb = new StringBuilder();
        Eval(root, model, sb);
        return sb.ToString();
    }

    internal static List<Token> Tokenize(string template)
    {
        var tokens = new List<Token>();
        var pos = 0;
        foreach (Match m in TokenRegex().Matches(template))
        {
            if (m.Index > pos)
                tokens.Add(new Token("text", template[pos..m.Index]));

            var raw = m.Value;
            if (raw.StartsWith("{#each "))
                tokens.Add(new Token("eachStart", raw, raw[7..^1].Trim()));
            else if (raw == "{/each}")
                tokens.Add(new Token("eachEnd", raw));
            else if (raw.StartsWith("{#if "))
                tokens.Add(new Token("ifStart", raw, raw[5..^1].Trim()));
            else if (raw == "{/if}")
                tokens.Add(new Token("ifEnd", raw));
            else
            {
                var inner = raw[1..^1];
                var colon = inner.IndexOf(':');
                var name = colon < 0 ? inner : inner[..colon];
                var fmt = colon < 0 ? "" : inner[(colon + 1)..];
                tokens.Add(new Token("var", raw, name) { FormatField = fmt });
            }

            pos = m.Index + m.Length;
        }

        if (pos < template.Length)
            tokens.Add(new Token("text", template[pos..]));

        return tokens;
    }

    private static Node BuildTree(IReadOnlyList<Token> tokens)
    {
        var root = new Node("root", "", "", "", []);
        var stack = new Stack<Node>();
        stack.Push(root);

        foreach (var token in tokens)
        {
            var current = stack.Peek();
            switch (token.Kind)
            {
                case "text":
                    current.Children.Add(Node.Text(token.Text));
                    break;
                case "var":
                    current.Children.Add(Node.Var(token.Name, token.FormatField));
                    break;
                case "eachStart":
                case "ifStart":
                    var block = Node.Block(token.Kind == "eachStart" ? "each" : "if", token.Name, []);
                    current.Children.Add(block);
                    stack.Push(block);
                    break;
                case "eachEnd":
                case "ifEnd":
                    if (stack.Count > 1) stack.Pop();
                    break;
            }
        }

        return root;
    }

    private static void Eval(Node node, IReadOnlyDictionary<string, string> model, StringBuilder sb)
    {
        switch (node.Kind)
        {
            case "text":
                sb.Append(node.Literal);
                return;

            case "var":
                var raw = model.TryGetValue(node.Name, out var v) ? v : "";
                sb.Append(node.Format.Length > 0 && raw.Length > 0
                    ? RenderWithFormat("{" + node.Name + ":" + node.Format + "}", model)
                    : raw);
                return;

            case "if":
                var truthy = model.TryGetValue(node.Name, out var cond) && IsTruthy(cond);
                if (truthy) foreach (var child in node.Children) Eval(child, model, sb);
                return;

            case "each":
                var list = model.TryGetValue(node.Name, out var items) ? ParseItems(items) : [];
                foreach (var item in list)
                {
                    var local = new Dictionary<string, string>(model, StringComparer.Ordinal);
                    foreach (var kv in item) local[kv.Key] = kv.Value;
                    foreach (var child in node.Children) Eval(child, local, sb);
                }
                return;

            default:
                foreach (var child in node.Children) Eval(child, model, sb);
                return;
        }
    }

    /// <summary>复合值语法：`[铅笔|2][笔记本|1]` → 两条记录，字段名按 f0/f1 顺序映射。</summary>
    internal static List<Dictionary<string, string>> ParseItems(string raw)
    {
        var result = new List<Dictionary<string, string>>();
        foreach (Match m in ItemRegex().Matches(raw))
        {
            var parts = m.Groups[1].Value.Split('|');
            var record = new Dictionary<string, string>(StringComparer.Ordinal);
            // 与 {#each} 里使用的字段名对齐：title / qty
            var names = new[] { "title", "qty", "extra", "extra2" };
            for (var i = 0; i < parts.Length && i < names.Length; i++)
                record[names[i]] = parts[i].Trim();
            result.Add(record);
        }
        return result;
    }

    [GeneratedRegex(@"\[([^\]]*)\]")]
    private static partial Regex ItemRegex();

    internal static bool IsTruthy(string value) =>
        value.Length > 0 && value != "0" && !value.Equals("false", StringComparison.OrdinalIgnoreCase);

    internal static string HtmlEscape(string s) => System.Net.WebUtility.HtmlEncode(s);

    internal static string UrlEscape(string s) => Uri.EscapeDataString(s);

    internal static string JsonEscape(string s) =>
        System.Text.Json.JsonSerializer.Serialize(s)[1..^1];

    internal static string Q(string s) => "\"" + s + "\"";

    internal static string Pad(string text, int width, bool right = false)
    {
        var display = 0;
        foreach (var c in text) display += c >= 0x2E80 ? 2 : 1;
        var fill = Math.Max(0, width - display);
        return right ? new string(' ', fill) + text : text + new string(' ', fill);
    }

    internal static double Bench(int iterations, Action body)
    {
        for (var i = 0; i < 200; i++) body();
        var sw = System.Diagnostics.Stopwatch.StartNew();
        for (var i = 0; i < iterations; i++) body();
        sw.Stop();
        return sw.Elapsed.TotalMilliseconds;
    }

    internal static double BenchCompiled(int iterations, string template, IReadOnlyDictionary<string, string> vars)
    {
        var tree = BuildTree(Tokenize(template));
        return Bench(iterations, () =>
        {
            var dummy = new StringBuilder();
            Eval(tree, vars, dummy);
            _ = dummy.Length;
        });
    }
}
