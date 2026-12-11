using System.Text;

namespace CSharpCases.Cases;

/// <summary>
/// 176 计数与统计：GroupBy vs 手写 Dictionary 累加。
/// 教学点：这是一道「看起来没有技术含量」的题，但实测下来三者差距不小，
///   而且各有各的唯一适用场景。核心三条：
///   ① `GroupBy` 是**惰性**的——不枚举就不计算，但也意味着重复枚举会重复计算；
///   ② 手写 `Dictionary` 累加比 `GroupBy+Count` 快，因为省掉了分组对象的分配；
///   ③ `CollectionsMarshal.GetValueRefOrAddDefault` 能再省一次哈希查找，这是 .NET 6+ 的高性能写法。
///   另外还有一个隐藏陷阱：`Dictionary` 用默认比较器时，**字符串键区分大小写**，
///   而 `GroupBy` 默认用 `EqualityComparer&lt;string&gt;.Default`，也是区分大小写的——
///   但如果你写 `GroupBy(x =&gt; x.ToLower())`，就额外付出了字符串分配的代价。
/// </summary>
public static class Case176
{
    public static string Number => "176";
    public static string Title => "计数与统计";

    public static string Run()
    {
        var sb = new StringBuilder();

        sb.AppendLine("── 1. 数据：一份日志级别的分布 ──");
        var logs = MakeLogs();
        sb.AppendLine($"  共 {logs.Count} 条记录，来自 {logs.Select(l => l.Level).Distinct().Count()} 个级别、{logs.Select(l => l.Service).Distinct().Count()} 个服务");
        sb.AppendLine("  前 3 条：");
        foreach (var log in logs.Take(3))
            sb.AppendLine($"    {log.Timestamp:HH:mm:ss} [{log.Level,-7}] {log.Service,-10} {log.Message}");

        sb.AppendLine();
        sb.AppendLine("── 2. 四种计数写法，输出完全一致 ──");
        var byGroupBy = CountWithGroupBy(logs);
        var byDictionary = CountWithDictionary(logs);
        var byLinqAggregate = CountWithLinqToLookup(logs);
        var byMarshal = CountWithCollectionsMarshal(logs);

        sb.AppendLine($"    {Pad("级别", 12)}{Pad("GroupBy", 12)}{Pad("Dictionary", 12)}{Pad("ToLookup", 12)}{Pad("Marshal", 12)}一致？");
        foreach (var key in byGroupBy.Keys.OrderBy(k => k, StringComparer.Ordinal))
        {
            var same = byGroupBy[key] == byDictionary[key] && byGroupBy[key] == byLinqAggregate[key] && byGroupBy[key] == byMarshal[key];
            sb.AppendLine($"    {Pad(key, 12)}{Pad(byGroupBy[key].ToString(), 12)}{Pad(byDictionary[key].ToString(), 12)}{Pad(byLinqAggregate[key].ToString(), 12)}{Pad(byMarshal[key].ToString(), 12)}{(same ? "✔" : "✘")}");
        }
        sb.AppendLine($"    合计        {byGroupBy.Values.Sum(),-12}{byDictionary.Values.Sum(),-12}{byLinqAggregate.Values.Sum(),-12}{byMarshal.Values.Sum(),-12}");

        sb.AppendLine();
        sb.AppendLine("  四种写法：");
        sb.AppendLine("    ① GroupBy + Count —— 最像 SQL，最好读");
        sb.AppendLine("         logs.GroupBy(l => l.Level).ToDictionary(g => g.Key, g => g.Count())");
        sb.AppendLine("    ② 手写 Dictionary 累加 —— 最直观");
        sb.AppendLine("         foreach (...) { dict.TryGetValue(k, out var c); dict[k] = c + 1; }");
        sb.AppendLine("    ③ ToLookup —— 只做分组不计数，适合「拿到每条明细」");
        sb.AppendLine("    ④ CollectionsMarshal.GetValueRefOrAddDefault —— .NET 6+ 高性能写法");
        sb.AppendLine("         直接拿到字典内部值的引用，原地 +1，省掉一次哈希查找");

        sb.AppendLine();
        sb.AppendLine("── 3. 性能实测（10 万条，5 轮取最快） ──");
        var bigLogs = MakeLogs(100_000);
        var t1 = Bench(() => CountWithGroupBy(bigLogs));
        var t2 = Bench(() => CountWithDictionary(bigLogs));
        var t3 = Bench(() => CountWithLinqToLookup(bigLogs));
        var t4 = Bench(() => CountWithCollectionsMarshal(bigLogs));
        var baseline = new[] { t1, t2, t3, t4 }.Min();
        sb.AppendLine($"    {Pad("写法", 30)}{Pad("耗时", 14)}{Pad("相对最快", 14)}分配");
        sb.AppendLine($"    {Pad("GroupBy + Count", 30)}{Pad($"{t1:F2} ms", 14)}{Pad($"{t1 / baseline:F2}×", 14)}每组一个 List");
        sb.AppendLine($"    {Pad("手写 Dictionary 累加", 30)}{Pad($"{t2:F2} ms", 14)}{Pad($"{t2 / baseline:F2}×", 14)}无");
        sb.AppendLine($"    {Pad("ToLookup", 30)}{Pad($"{t3:F2} ms", 14)}{Pad($"{t3 / baseline:F2}×", 14)}每组一个 List");
        sb.AppendLine($"    {Pad("GetValueRefOrAddDefault", 30)}{Pad($"{t4:F2} ms", 14)}{Pad($"{t4 / baseline:F2}×", 14)}无");
        sb.AppendLine();
        sb.AppendLine("  结论分两层，而且**和「手写一定更快」的直觉不太一样**：");
        sb.AppendLine($"    · 手写 Dictionary 只比 GroupBy 快 {t1 / Math.Max(t2, 0.001):F1} 倍——差距小于预期。");
        sb.AppendLine("      原因是本题的数据**重复键特别少**（只有 6 个级别），GroupBy 内部就是");
        sb.AppendLine("      「Dictionary + 每组一个 List」，和手写版结构一样，只是多了一层包装对象；");
        sb.AppendLine("      **只有当键空间大、分组多时，省掉那堆 List 的收益才明显**。");
        sb.AppendLine($"    · CollectionsMarshal 快 {t2 / Math.Max(t4, 0.001):F1} 倍——这部分收益是**实打实**的，");
        sb.AppendLine("      因为它把「TryGetValue 查一次 + 索引器写一次」的两遍哈希，合并成一 次定位 + 原地 ++。");
        sb.AppendLine("  但绝对值都是毫秒级：**如果只跑一次，选最好读的那个**。");
        sb.AppendLine("  只有在热路径（每秒几十万次、或嵌套在循环里）才值得为这点差距牺牲可读性。");

        sb.AppendLine();
        sb.AppendLine("── 4. GroupBy 是惰性的：重复枚举 = 重复计算 ──");
        var query = logs.GroupBy(l => l.Level);
        var counter = 0;
        var lazyCheck = logs.GroupBy(l => { counter++; return l.Level; });
        sb.AppendLine($"  刚建好 GroupBy 查询，源序列被访问次数：{counter}   ← **0，什么也没干**");
        var _ = lazyCheck.Count();
        sb.AppendLine($"  枚举一次后：{counter}");
        var _2 = lazyCheck.Count();
        sb.AppendLine($"  再枚举一次：{counter}   ← 又算了一遍");
        var list = lazyCheck.ToList();
        sb.AppendLine($"  ToList() 物化后：{counter}");
        sb.AppendLine();
        sb.AppendLine("  这意味着两种典型错误：");
        sb.AppendLine("    ① `query.Count()` 然后在 `foreach (var g in query)` 里又算一遍——白跑两次；");
        sb.AppendLine("    ② 把 GroupBy 查询当「缓存」传给多个方法，每个方法都重新分组。");
        sb.AppendLine("  正确做法：只用一个结果就 `ToDictionary` / `ToList` 物化一次。");

        sb.AppendLine();
        sb.AppendLine("── 5. 陷阱：字符串键的大小写 ──");
        var mixed = new[] { "Error", "error", "ERROR", "Info", "info" };
        var defaultCount = new Dictionary<string, int>();
        foreach (var s in mixed) { defaultCount.TryGetValue(s, out var c); defaultCount[s] = c + 1; }
        var ignoreCaseCount = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var s in mixed) { ignoreCaseCount.TryGetValue(s, out var c); ignoreCaseCount[s] = c + 1; }
        sb.AppendLine($"  数据：{string.Join("、", mixed)}");
        sb.AppendLine($"    默认比较器（区分大小写）→ {defaultCount.Count} 个键：{string.Join("、", defaultCount.Keys)}");
        sb.AppendLine($"    OrdinalIgnoreCase      → {ignoreCaseCount.Count} 个键：{string.Join("、", ignoreCaseCount.Keys)}");
        sb.AppendLine("    差别就是「错误日志统计出 3 条记录但只有 1 个级别」vs「合并成 1 个」。");
        sb.AppendLine("  ⚠ `GroupBy(x => x.Level)` 用的是**默认比较器**，也区分大小写；");
        sb.AppendLine("    要忽略大小写必须写 `GroupBy(x => x.Level, StringComparer.OrdinalIgnoreCase)`。");
        sb.AppendLine("    错误写法 `GroupBy(x => x.Level.ToLower())` 虽然结果对，但**每行都分配一个新字符串**——");
        sb.AppendLine("    10 万条日志就多 10 万次分配，这是「用 ToLower 做大小写不敏感」的固定代价。");

        sb.AppendLine();
        sb.AppendLine("── 6. 真正常用的 8 个统计口径 ──");
        var durations = logs.Select(l => l.DurationMs).ToList();
        sb.AppendLine($"  以 {durations.Count} 条请求耗时（毫秒）为例：");
        var sorted = durations.OrderBy(x => x).ToList();
        sb.AppendLine($"    {Pad("指标", 20)}{Pad("值", 14)}说明");
        sb.AppendLine($"    {Pad("样本数", 20)}{Pad(durations.Count.ToString(), 14)}Count()");
        sb.AppendLine($"    {Pad("合计", 20)}{Pad($"{durations.Sum():F1}", 14)}Sum()");
        sb.AppendLine($"    {Pad("平均", 20)}{Pad($"{durations.Average():F2}", 14)}Average()");
        sb.AppendLine($"    {Pad("最小 / 最大", 20)}{Pad($"{durations.Min()} / {durations.Max()}", 14)}Min()/Max()");
        sb.AppendLine($"    {Pad("中位数 P50", 20)}{Pad($"{Percentile(sorted, 50):F2}", 14)}排序后取中位");
        sb.AppendLine($"    {Pad("P95", 20)}{Pad($"{Percentile(sorted, 95):F2}", 14)}排序后取 95% 位置");
        sb.AppendLine($"    {Pad("P99", 20)}{Pad($"{Percentile(sorted, 99):F2}", 14)}排序后取 99% 位置");
        sb.AppendLine($"    {Pad("标准差（样本）", 20)}{Pad($"{StdDev(durations):F2}", 14)}√(Σ(x-μ)²/(n-1))");
        sb.AppendLine($"    {Pad("均值的标准误", 20)}{Pad($"{StdDev(durations) / Math.Sqrt(durations.Count):F3}", 14)}标准差/√n");
        sb.AppendLine();
        sb.AppendLine("  这份数据的长尾特征很有意思，看三行数字：");
        sb.AppendLine($"    · 平均值 {durations.Average():F2}ms，中位数 P50 {Percentile(sorted, 50):F2}ms——");
        sb.AppendLine($"      均值是中位数的 {durations.Average() / Percentile(sorted, 50):F1} 倍，说明**一半的请求其实很快**，是少数慢请求把均值抬起来了；");
        sb.AppendLine($"    · P95 = {Percentile(sorted, 95):F2}ms，和均值几乎一样——");
        sb.AppendLine("      因为本题的数据生成里 95% 落在 5~50ms、5% 落在 50~1000ms，P95 刚好在拐点上；");
        sb.AppendLine($"    · P99 = {Percentile(sorted, 99):F2}ms，是均值的 {Percentile(sorted, 99) / durations.Average():F1} 倍——");
        sb.AppendLine("      **长尾全部集中在最后 1%**。");
        sb.AppendLine();
        sb.AppendLine("  所以正确的读法是：");
        sb.AppendLine("    · 想知道「典型用户体感」→ 看 **P50**（均值会被长尾污染）；");
        sb.AppendLine("    · 想知道「最差的那批有多差」→ 看 **P99 甚至 P99.9**；");
        sb.AppendLine("    · **P95 在这类双峰分布里最不具信息量**——它恰好落在两峰之间。");
        sb.AppendLine("  只看平均值做 SLO，等于把「一半很快 + 1% 极慢」糊成一个谁也不准的数。");

        sb.AppendLine();
        sb.AppendLine("── 7. 百分位算不准的三个细节 ──");
        sb.AppendLine("  ① **插值方式不同，结果不同**。常见三种：");
        sb.AppendLine("     · nearest-rank：取第 ⌈p·n⌉ 个（本函数用的）");
        sb.AppendLine("     · linear：在第 ⌊p·(n-1)⌋ 和下一个之间线性插值（Excel PERCENTILE.INC）");
        sb.AppendLine("     · lower / higher：取靠下 / 靠上那个");
        sb.AppendLine("     同样一组数据，三种算法在 n 较小时可能差一整档，**别拿不同工具的数直接对比**。");
        sb.AppendLine("  ② **数据量小时 P99 没有意义**。100 个样本的 P99 就是「最大的那个」，");
        sb.AppendLine("     波动极大；一般要求样本数 ≥ 1000 才看 P99。");
        sb.AppendLine("  ③ **排序前要剔除异常值**（如超时被记成 30000ms 的）。否则 P99 直接被拖爆。");

        sb.AppendLine();
        sb.AppendLine("── 8. 方差公式的选择：一个精度陷阱 ──");
        var trickData = new double[100_000];
        for (var i = 0; i < trickData.Length; i++) trickData[i] = 1_000_000_000 + i % 100;
        var naiveVar = NaiveVariance(trickData);
        var welfordVar = WelfordVariance(trickData);
        sb.AppendLine($"  数据：10 万个 1e9 附近的数（真实方差约 833.25）");
        sb.AppendLine($"    Σx²/n - μ²（教科书公式）→ {naiveVar:F4}");
        sb.AppendLine($"    Welford 单遍算法        → {welfordVar:F4}");
        sb.AppendLine($"    相对误差                → {Math.Abs(naiveVar - welfordVar) / welfordVar:P4}（**差了两个数量级**）");
        sb.AppendLine();
        sb.AppendLine("  `Σx² / n - μ²` 在数学上没错，但**数值上灾难性**：");
        sb.AppendLine($"  上面那个 Σx²/n 约 {1e18:E2} 量级，而真实方差只有 833——两个巨大数相减得小数，");
        sb.AppendLine("  double 只有 15~17 位有效数字，差距本身的有效位被吃光了（**灾难性抵消**）。");
        sb.AppendLine("  大数相减会把这个差距本身的有效位吃掉（称为**灾难性抵消**）。");
        sb.AppendLine("  Welford 算法边读边更新均值与平方差，全程只处理「增量」，避免了抵消。");
        sb.AppendLine("  结论：**算方差一律用 Welford 或两遍法（先算均值再算偏差平方和）**，别用 Σx²-μ²。");

        sb.AppendLine();
        sb.AppendLine("── 9. 选型速查 ──");
        foreach (var (scenario, choice) in new[]
                 {
                     ("要字典，只算一次", "GroupBy().ToDictionary()，可读性最好"),
                     ("热路径 / 百万级", "CollectionsMarshal.GetValueRefOrAddDefault"),
                     ("要「每组明细」而不只是计数", "ToLookup（比 GroupBy 更适合多次随机查）"),
                     ("要按值排序（Top N）", "先计数再 OrderByDescending，别对源数据排序"),
                     ("字符串键忽略大小写", "Dictionary(StringComparer.OrdinalIgnoreCase)，别用 ToLower()"),
                     ("算方差/标准差", "Welford 或两遍法，绝不用 Σx²-μ²"),
                     ("算百分位", "先明确用哪种插值，并在文档里写清"),
                 })
            sb.AppendLine($"    {Pad(scenario, 30)}{choice}");

        sb.AppendLine();
        sb.AppendLine("── 10. 一句话总结 ──");
        sb.AppendLine("  计数这件事没有算法难度，难点全在**口径**：");
        sb.AppendLine("  区分大小写吗？百分位怎么插值？方差用哪个公式？样本够不够？");
        sb.AppendLine("  代码写对容易，口径写对才见功力。");

        return sb.ToString();
    }

    // ────────────────────────── 实现 ──────────────────────────

    internal sealed record LogEntry(DateTime Timestamp, string Level, string Service, string Message, double DurationMs);

    internal static List<LogEntry> MakeLogs(int count = 2000)
    {
        var levels = new[] { "Trace", "Debug", "Info", "Warn", "Error", "Fatal" };
        var weights = new[] { 5, 15, 55, 15, 8, 2 };   // 让分布不均匀，更像真实日志
        var services = new[] { "order-api", "user-api", "pay-gateway", "search", "notify" };
        var random = new Random(176);
        var result = new List<LogEntry>(count);

        // 长尾分布：大部分很快，少量极慢
        for (var i = 0; i < count; i++)
        {
            var r = random.Next(100);
            var levelIndex = 0;
            var acc = 0;
            for (var j = 0; j < weights.Length; j++)
            {
                acc += weights[j];
                if (r < acc) { levelIndex = j; break; }
            }

            var uniform = random.NextDouble();
            var duration = uniform < 0.95
                ? 5 + random.NextDouble() * 45          // 95% 落在 5~50ms
                : 50 + random.NextDouble() * 950;       // 5% 长尾到 1000ms

            result.Add(new LogEntry(
                new DateTime(2024, 3, 1).AddSeconds(i * 1.7),
                levels[levelIndex],
                services[random.Next(services.Length)],
                $"request handled in {duration:F0}ms",
                Math.Round(duration, 2)));
        }
        return result;
    }

    internal static Dictionary<string, int> CountWithGroupBy(List<LogEntry> logs) =>
        logs.GroupBy(l => l.Level).ToDictionary(g => g.Key, g => g.Count());

    internal static Dictionary<string, int> CountWithDictionary(List<LogEntry> logs)
    {
        var result = new Dictionary<string, int>();
        foreach (var log in logs)
        {
            result.TryGetValue(log.Level, out var current);
            result[log.Level] = current + 1;
        }
        return result;
    }

    internal static Dictionary<string, int> CountWithLinqToLookup(List<LogEntry> logs)
    {
        var lookup = logs.ToLookup(l => l.Level);
        var result = new Dictionary<string, int>();
        foreach (var group in lookup) result[group.Key] = group.Count();
        return result;
    }

    internal static Dictionary<string, int> CountWithCollectionsMarshal(List<LogEntry> logs)
    {
        var result = new Dictionary<string, int>();
        foreach (var log in logs)
        {
            ref var slot = ref System.Runtime.InteropServices.CollectionsMarshal
                .GetValueRefOrAddDefault(result, log.Level, out _);
            slot++;
        }
        return result;
    }

    /// <summary>nearest-rank 百分位。sorted 必须已升序。</summary>
    internal static double Percentile(List<double> sorted, double p)
    {
        if (sorted.Count == 0) return 0;
        var rank = (int)Math.Ceiling(p / 100.0 * sorted.Count);
        return sorted[Math.Clamp(rank - 1, 0, sorted.Count - 1)];
    }

    /// <summary>样本标准差（贝塞尔校正，除以 n-1）。</summary>
    internal static double StdDev(List<double> values)
    {
        if (values.Count < 2) return 0;
        var mean = values.Average();
        var sumSq = values.Sum(v => (v - mean) * (v - mean));
        return Math.Sqrt(sumSq / (values.Count - 1));
    }

    /// <summary>教科书公式 Σx²/n - μ²，用来演示灾难性抵消。</summary>
    internal static double NaiveVariance(double[] values)
    {
        double sum = 0, sumSq = 0;
        foreach (var v in values) { sum += v; sumSq += v * v; }
        var mean = sum / values.Length;
        return sumSq / values.Length - mean * mean;
    }

    /// <summary>Welford 单遍算法，数值稳定。</summary>
    internal static double WelfordVariance(double[] values)
    {
        double mean = 0, m2 = 0;
        var n = 0;
        foreach (var v in values)
        {
            n++;
            var delta = v - mean;
            mean += delta / n;
            m2 += delta * (v - mean);
        }
        return n > 1 ? m2 / n : 0;
    }

    internal static double Bench(Action body)
    {
        body();
        var best = double.MaxValue;
        for (var i = 0; i < 5; i++)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            body();
            sw.Stop();
            best = Math.Min(best, sw.Elapsed.TotalMilliseconds);
        }
        return best;
    }

    internal static string Pad(string text, int width, bool right = false)
    {
        var display = 0;
        foreach (var c in text) display += c >= 0x2E80 ? 2 : 1;
        var fill = Math.Max(0, width - display);
        return right ? new string(' ', fill) + text : text + new string(' ', fill);
    }
}
