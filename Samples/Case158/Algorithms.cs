using System.Text;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 158 题 · 日志系统
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case158;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case158
{
    public static void Run()
    {
        var sb = new StringBuilder();

        ShowCaptured(sb, "── 1. 最糟的日志：字符串拼接 ──");
        var userId = "u_1001";
        var orderId = "SO-20240315-001";
        ShowCaptured(sb, $"  log.Info($\"用户 {userId} 下单 {orderId}\")");
        ShowCaptured(sb, "  问题：写进文件是一整行文本，机器无法可靠地从中提取 userId / orderId。");
        ShowCaptured(sb, "  想查「某个订单的全部日志」只能全文搜索，且会被「SO-20240315-0012」这种前缀相同的 ID 误伤。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 结构化日志：模板 + 参数分离 ──");
        var sink2 = new MemorySink();
        var logger = new MiniLogger(sink2, LogLevel.Debug);
        logger.Log(LogLevel.Information, "用户 {UserId} 下单 {OrderId}，金额 {Amount}", userId, orderId, 199.00m);
        ShowCaptured(sb, $"  人看：{sink2.Lines[0].Text}");
        ShowCaptured(sb, $"  机看：{sink2.Entries[0].ToJson()}");
        ShowCaptured(sb, "  模板里的 {UserId} 是**占位符**，不是字符串插值 —— 参数被单独记录成键值对。");
        ShowCaptured(sb, "  控制台里看起来一样，但落到 JSON 里就成了可查询字段（这就是「结构化」）。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 分级与最低级别过滤 ──");
        var levels = new[] { LogLevel.Trace, LogLevel.Debug, LogLevel.Information, LogLevel.Warning, LogLevel.Error };
        ShowCaptured(sb, $"  {"级别",-14}{"数值",-6}{"用途"}");
        foreach (var lv in levels)
            ShowCaptured(sb, $"  {lv,-14}{(int)lv,-6}{Describe(lv)}");
        ShowCaptured(sb);
        foreach (var min in new[] { LogLevel.Debug, LogLevel.Warning })
        {
            var s2 = new MemorySink();
            var l2 = new MiniLogger(s2, min);
            foreach (var lv in levels) l2.Log(lv, "示例消息 {Level}", lv);
            ShowCaptured(sb, $"  以上 5 条在 MinimumLevel={Pad(min.ToString(), 12)} 时的实际输出条数：{s2.Entries.Count} 条");
        }
        ShowCaptured(sb, "  过滤发生在**写入之前**——被过滤掉的日志连字符串格式化都不会执行，这才是关键。");
        ShowCaptured(sb, "  （反例：先 `string.Format` 再判断级别，日志量大时格式化开销会吃掉可观 CPU）");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 惰性格式化：IsEnabled 前置判断 ──");
        var sink3 = new MemorySink();
        var lazyLogger = new MiniLogger(sink3, LogLevel.Warning);

        var eagerCount = 0;
        for (var i = 0; i < 1000; i++)
            lazyLogger.Log(LogLevel.Debug, "昂贵参数 {Value}", Expensive(ref eagerCount));
        ShowCaptured(sb, $"  写法 A：直接传值 → 昂贵表达式执行 {eagerCount} 次");

        var lazyCount = 0;
        for (var i = 0; i < 1000; i++)
            lazyLogger.Log(LogLevel.Debug, "昂贵参数 {Value}", () => Expensive(ref lazyCount));
        ShowCaptured(sb, $"  写法 B：传 Func<object?> 委托 → 昂贵表达式执行 {lazyCount} 次");
        ShowCaptured(sb);
        ShowCaptured(sb, "  先说实话：写法 A 在这里**没有**省下开销。C# 的实参在调方法之前就已经求值完了，");
        ShowCaptured(sb, "  日志方法内部再怎么判 IsEnabled 都来不及——这是和 Python `logger.debug('%s', f())` 一样的问题。");
        ShowCaptured(sb, "  （Python 那边唯一的省法是先 `if logger.isEnabledFor(DEBUG):`，C# 同理）");
        ShowCaptured(sb);
        ShowCaptured(sb, "  所以 C# 里有两条正路：");
        ShowCaptured(sb, "    ① 传轻量参数（字符串/数字），让库去格式化 —— 默认走这条就够了；");
        ShowCaptured(sb, "    ② 参数本身很贵（要序列化、要查库）时，传委托，由库在确认要写时才执行。");
        ShowCaptured(sb, "  结果就是：1000 次 Debug 调用，昂贵的参数构造一次都没跑。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 作用域：traceId 自动带上 ──");
        var sink4 = new MemorySink();
        var scoped = new MiniLogger(sink4, LogLevel.Debug);
        using (scoped.BeginScope(("TraceId", "a1b2c3d4"), ("UserId", userId)))
        {
            scoped.Log(LogLevel.Information, "开始处理订单 {OrderId}", orderId);
            scoped.Log(LogLevel.Warning, "库存不足，触发补货 {Sku}", "SKU-778");
        }
        scoped.Log(LogLevel.Information, "作用域外的日志，不再带 TraceId");
        foreach (var (_, text) in sink4.Lines)
        ShowCaptured(sb, $"    {text}");
        ShowCaptured(sb, "  BeginScope 用 IDisposable + AsyncLocal，作用域内所有日志自动携带上下文。");
        ShowCaptured(sb, "  AsyncLocal 的好处是**跨 await 传递**：async 方法里 await 之后 traceId 还在，不用一路传参。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 输出格式：同一批日志两种渲染 ──");
        var plainSink = new MemorySink();
        var plainLogger = new MiniLogger(plainSink, LogLevel.Debug);
        plainLogger.Log(LogLevel.Information, "用户 {UserId} 登录，IP {Ip}", userId, "10.0.0.7");
        plainLogger.Log(LogLevel.Error, "支付失败 {Reason}", "余额不足");
        ShowCaptured(sb, "  【纯文本（人看）】");
        foreach (var line in plainSink.Lines)
        ShowCaptured(sb, $"    {line.Text}");
        ShowCaptured(sb);
        ShowCaptured(sb, "  【JSON（机器看）】");
        foreach (var entry in plainSink.Entries)
            ShowCaptured(sb, $"    {entry.ToJson()}");
        ShowCaptured(sb, "  一行 JSON 一条日志（JSON Lines / ndjson），机器解析零成本，也方便 `jq` 直接过滤。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 六个常见日志反模式 ──");
        var antiPatterns = new (string Name, string Why)[]
        {
            ("在循环里打日志", "10 万次循环打 10 万行，日志文件 2GB，磁盘 IO 把进程拖死"),
            ("日志里带敏感信息", "手机号/身份证/密码/token 明文落盘，合规事故直接来的"),
            ("Error 里只写 ex.Message", "丢了堆栈。必须 log.Error(ex, \"...\") 传异常对象，不是 ex.ToString() 拼进模板"),
            ("每条日志都 new 一个 Logger", "Logger 该是单例/DI 注入，每 new 一次就多一份缓冲和锁"),
            ("同步写文件", "写日志的 IO 等待会直接加到请求延迟上，业务日志必须异步"),
            ("用日志代替监控", "日志是「事后查」，告警要「事后算」；指标（metrics）才是实时拦人的手段"),
        };
        ShowCaptured(sb, $"  {Pad("反模式", 28)}后果");
        foreach (var (name, why) in antiPatterns)
            ShowCaptured(sb, $"  {Pad(name, 28)}{why}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 与 Python logging 对照 ──");
        var compare = new (string Topic, string Python, string CSharp)[]
        {
            ("抽象", "logging.Logger", "Microsoft.Extensions.Logging.ILogger<T>"),
            ("分级", "DEBUG/INFO/WARNING/ERROR/CRITICAL", "Trace/Debug/Information/Warning/Error/Critical"),
            ("结构化", "logger.info('x %s', v) 或 extra={}", "模板占位符 + 参数数组"),
            ("作用域", "LoggerAdapter / Filter", "BeginScope + AsyncLocal"),
            ("实现", "Handler + Formatter", "ILoggerProvider + ILogger"),
            ("配置", "dictConfig / fileConfig", "appsettings.json + 代码"),
            ("生态", "标准库自带", "官方抽象 + Serilog/NLog 实现"),
        };
        ShowCaptured(sb, $"  {Pad("关注点", 12)}{Pad("Python", 40)}C#");
        foreach (var (topic, py, cs) in compare)
            ShowCaptured(sb, $"  {Pad(topic, 12)}{Pad(py, 40)}{cs}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 生产配置建议 ──");
        ShowCaptured(sb, "  · 开发环境 Debug 级 + 彩色控制台；生产 Information 级 + JSON 文件");
        ShowCaptured(sb, "  · 文件按天/按大小滚动，保留 7~30 天，别让日志把磁盘写满");
        ShowCaptured(sb, "  · 结构化字段至少包含：timestamp / level / traceId / service / message / exception");
        ShowCaptured(sb, "  · 敏感字段在**写入前**脱敏，不要指望事后清洗");
        ShowCaptured(sb, "  · 采样：高频 Info 日志按比例采样，Error 全量保留");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 10. 一句话总结 ──");
        ShowCaptured(sb, "  日志的第一原则是「可被机器查询」，第二原则才是「人能读懂」。");
        ShowCaptured(sb, "  代码里只依赖 ILogger 抽象——今天写控制台，明天换 Serilog 上 ELK，业务代码一行不改。");
    }

    private static string Describe(LogLevel level) => level switch
        {
            LogLevel.Trace => "最细粒度，一般只在本地排障时开",
            LogLevel.Debug => "开发期诊断信息，生产关闭",
            LogLevel.Information => "正常业务流转，生产的主力",
            LogLevel.Warning => "可恢复的异常/降级，需要关注但不告警",
            LogLevel.Error => "功能失败，必须告警",
            LogLevel.Critical => "进程级故障，立刻人工介入",
            _ => "",
        };

    private static int Expensive(ref int counter)
    {
        counter++;
        return counter;
    }

    /// <summary>按显示宽度补空格（汉字占 2 宽）。</summary>
        internal static string Pad(string text, int width)
        {
            var display = text.Sum(c => c >= 0x2E80 ? 2 : 1);
            return text + new string(' ', Math.Max(0, width - display));
        }

    internal enum LogLevel
        {
            Trace = 0,
            Debug = 1,
            Information = 2,
            Warning = 3,
            Error = 4,
            Critical = 5,
        }

    /// <summary>一条已经结构化的日志记录：模板 + 键值对，不预先拼成字符串。</summary>
        internal sealed record LogEntry(
            DateTimeOffset Timestamp,
            LogLevel Level,
            string Template,
            IReadOnlyList<KeyValuePair<string, object?>> Properties,
            IReadOnlyDictionary<string, object?> Scope)
        {
            /// <summary>渲染成人看的单行文本。</summary>
            public string Text
            {
                get
                {
                    var rendered = RenderTemplate(Template, Properties);
                    var scope = Scope.Count == 0
                        ? ""
                        : " [" + string.Join(", ", Scope.Select(kv => $"{kv.Key}={kv.Value}")) + "]";
                    return $"{Timestamp:HH:mm:ss.fff} {Level,-11}{scope} {rendered}";
                }
            }

            /// <summary>渲染成机器看的 JSON 行（不引 System.Text.Json，手拼够用）。</summary>
            public string ToJson()
            {
                var props = string.Join(",", Properties.Select(kv => $"\"{kv.Key}\":{JsonValue(kv.Value)}"));
                var scope = string.Join(",", Scope.Select(kv => $"\"{kv.Key}\":{JsonValue(kv.Value)}"));
                return $"{{\"ts\":\"{Timestamp:O}\",\"level\":\"{Level}\",\"msg\":{JsonValue(RenderTemplate(Template, Properties))}"
                       + (props.Length > 0 ? $",\"props\":{{{props}}}" : "")
                       + (scope.Length > 0 ? $",\"scope\":{{{scope}}}" : "")
                       + "}";
            }

            private static string RenderTemplate(string template, IReadOnlyList<KeyValuePair<string, object?>> properties)
            {
                var json = template;
                foreach (var kv in properties)
                    json = json.Replace("{" + kv.Key + "}", kv.Value?.ToString() ?? "(null)");
                return json;
            }

            private static string JsonValue(object? value) => value switch
            {
                null => "null",
                bool b => b ? "true" : "false",
                decimal or int or long or double or float => Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture) ?? "null",
                _ => "\"" + value.ToString()!.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"",
            };
        }

    /// <summary>日志落地目标。真实项目里这里是 Console / File / Elasticsearch 等 provider。</summary>
        internal interface ILogSink
        {
            void Write(LogEntry entry);
        }

    /// <summary>把日志收进内存，便于测试和本演示输出。</summary>
        internal sealed class MemorySink : ILogSink
        {
            public List<LogEntry> Entries { get; } = [];
            public List<(LogLevel Level, string Text)> Lines { get; } = [];
            public void Write(LogEntry entry)
            {
                Entries.Add(entry);
                Lines.Add((entry.Level, entry.Text));
            }
        }

    /// <summary>
        /// 迷你 ILogger。核心设计点全在 <see cref="Log"/> 的第一步：
        /// **先用 Level 判 IsEnabled，再求值参数** —— 这样被过滤的日志零开销。
        /// </summary>
        internal sealed class MiniLogger(ILogSink sink, LogLevel minimumLevel)
        {
            private readonly AsyncLocal<Dictionary<string, object?>?> _scope = new();

            public bool IsEnabled(LogLevel level) => level >= minimumLevel;

            public IDisposable BeginScope(params (string Key, object? Value)[] items)
            {
                var previous = _scope.Value;
                var next = previous is null
                    ? new Dictionary<string, object?>()
                    : new Dictionary<string, object?>(previous);
                foreach (var (key, value) in items) next[key] = value;
                _scope.Value = next;
                return new ScopeReset(() => _scope.Value = previous);
            }

            public void Log(LogLevel level, string template, params object?[] args)
            {
                if (!IsEnabled(level)) return;                         // ← 关键：进不来就绝不动 args

                var properties = ExtractProperties(template, args);
                var entry = new LogEntry(
                    DateTimeOffset.Now,
                    level,
                    template,
                    properties,
                    _scope.Value is null ? new Dictionary<string, object?>() : new Dictionary<string, object?>(_scope.Value));
                sink.Write(entry);
            }

            /// <summary>
            /// 惰性重载：参数是委托。<see cref="IsEnabled"/> 为 false 时**委托根本不会被调用**，
            /// 所以昂贵的参数构造（序列化、查库、拼大对象）在日志关闭时零成本。
            /// </summary>
            public void Log(LogLevel level, string template, Func<object?> factory)
            {
                if (!IsEnabled(level)) return;
                var value = factory();
                var properties = ExtractProperties(template, [value]);
                var entry = new LogEntry(
                    DateTimeOffset.Now,
                    level,
                    template,
                    properties,
                    _scope.Value is null ? new Dictionary<string, object?>() : new Dictionary<string, object?>(_scope.Value));
                sink.Write(entry);
            }

            /// <summary>从模板里按出现顺序取出占位符名，与 args 一一配对。</summary>
            private static List<KeyValuePair<string, object?>> ExtractProperties(string template, object?[] args)
            {
                var list = new List<KeyValuePair<string, object?>>();
                var index = 0;
                var i = 0;
                while (i < template.Length && index < args.Length)
                {
                    if (template[i] != '{') { i++; continue; }
                    var close = template.IndexOf('}', i);
                    if (close < 0) break;
                    var name = template[(i + 1)..close];
                    list.Add(new KeyValuePair<string, object?>(name, args[index++]));
                    i = close + 1;
                }
                return list;
            }

            private sealed class ScopeReset(Action onDispose) : IDisposable
            {
                private bool _done;
                public void Dispose()
                {
                    if (_done) return;
                    _done = true;
                    onDispose();
                }
            }
        }
}
