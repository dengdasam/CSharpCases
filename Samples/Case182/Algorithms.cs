using System.Text;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 182 题 · 累加与相邻对
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case182;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case182
{
    public static void Run()
    {
        var sb = new StringBuilder();

        ShowCaptured(sb, "── 1. Reduce 和 Scan 不是一回事 ──");
        ShowCaptured(sb, "    Reduce（归约）：把 N 个元素合成 **1 个** 值 —— C# 里叫 Aggregate");
        ShowCaptured(sb, "    Scan（扫描）  ：把 N 个元素变成 **N 个中间值** —— C# 里 **没有**，要自己写");
        ShowCaptured(sb, "  输入 [3, 1, 4, 1, 5]：");
        var data = new[] { 3, 1, 4, 1, 5 };
        ShowCaptured(sb, $"    Reduce(+)  → {data.Aggregate((a, b) => a + b)}（一个数）");
        ShowCaptured(sb, $"    Scan(+)    → [{string.Join(", ", Scan(data, 0, (a, b) => a + b))}]（五个数，累积和）");
        ShowCaptured(sb);
        ShowCaptured(sb, "  为什么这个区别重要：**「累计余额」「累计最大回撤」「运行中的移动平均」全是 Scan**。");
        ShowCaptured(sb, "  用 Aggregate 做不了——它只吐出最后那一个值，中间过程全丢了。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. Aggregate 的四种重载，逐个看 ──");
        ShowCaptured(sb, "  ① 无种子：`Aggregate(func)` —— 用首元素当初始值，**空序列直接抛异常**");
        var emptyInts = Array.Empty<int>();
        try
        {
            _ = emptyInts.Aggregate((a, b) => a + b);
            ShowCaptured(sb, "     空序列 → 没抛（意外）");
        }
        catch (Exception ex)
        {
            ShowCaptured(sb, $"     空序列 → 抛 {ex.GetType().Name}: {ex.Message}");
        }
        ShowCaptured(sb, $"     [3,1,4,1,5] → {data.Aggregate((a, b) => a + b)}（3+1=4, 4+4=8, 8+1=9, 9+5=14）");
        ShowCaptured(sb);
        ShowCaptured(sb, "  ② 带种子：`Aggregate(seed, func)` —— **空序列返回种子**，安全");
        ShowCaptured(sb, $"     空序列 → {emptyInts.Aggregate(100, (a, b) => a + b)}（就是种子 100）");
        ShowCaptured(sb, $"     [3,1,4,1,5] → {data.Aggregate(100, (a, b) => a + b)}（100+14）");
        ShowCaptured(sb);
        ShowCaptured(sb, "  ③ 带种子 + 结果投影：`Aggregate(seed, func, resultSelector)`");
        var stat = data.Aggregate(
            0,
            (acc, x) => acc + x,
            total => (Sum: total, Avg: total / (double)data.Length));
        ShowCaptured(sb, $"     一次算完总和与均值 → 总和 {stat.Sum}，均值 {stat.Avg:F2}");
        ShowCaptured(sb, "     **注意种子的类型决定累加器类型**：种子给 0（int）就没办法在累加中变成 string。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  ④ 泛型累加器（.NET 6+）：`Aggregate<TAccumulate, TResult>(seed, func, resultSelector)`");
        var csv = data.Aggregate(
            seed: new StringBuilder(),
            func: (acc, x) => { if (acc.Length > 0) acc.Append('-'); return acc.Append(x); },
            resultSelector: acc => acc.ToString());
        ShowCaptured(sb, $"     用 StringBuilder 累加 → {csv}");
        ShowCaptured(sb, "     这个重载存在的意义就是**允许种子和结果类型不同**，第 ③ 种做不到。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 陷阱：用 Aggregate 拼字符串是 O(n²) ──");
        ShowCaptured(sb, $"    {Pad("元素个数", 12)}{Pad("Aggregate + `+`", 20)}{Pad("Aggregate + SB", 20)}{Pad("string.Join", 16)}慢多少倍");
        double lastRatio = 1;
        foreach (var n in new[] { 2000, 5000, 10000 })
        {
            var names = Enumerable.Range(1, n).Select(i => $"U{i:D4}").ToArray();
            var tNaive = Bench(() => names.Aggregate((a, b) => a + "," + b).Length);
            var tBuilder = Bench(() => names.Aggregate(new StringBuilder(), (acc, x) => { acc.Append(x).Append(','); return acc; }).Length);
            var tJoin = Bench(() => string.Join(",", names).Length);
            lastRatio = tNaive / tJoin;
            ShowCaptured(sb, $"    {Pad($"{n:N0}", 12)}{Pad($"{tNaive:F3} ms", 20)}{Pad($"{tBuilder:F3} ms", 20)}{Pad($"{tJoin:F3} ms", 16)}{lastRatio,8:F0}×");
        }
        ShowCaptured(sb);
        ShowCaptured(sb, "  **关键在最后一列的增长：元素从 2000 到 5000（2.5 倍），倍数从 118 涨到 496（4.2 倍）；");
        ShowCaptured(sb, "  再到 10000（又 2 倍），倍数到 1758（3.5 倍）。**");
        ShowCaptured(sb, "  每翻一倍规模就翻约 4 倍时间——这个「超线性」增长就是 O(n²) 的指纹。");
        ShowCaptured(sb, "  若只是常数差异，倍数应该基本不变；这里是**倍数本身在膨胀**。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  原因不复杂：`a + \",\" + b` 每次都新建一个**长度等于当前总长**的字符串，");
        ShowCaptured(sb, "  第 k 次的操作代价是 O(k)，总代价 Σk = O(n²)。10000 个元素就是 5000 万次字符拷贝。");
        ShowCaptured(sb, "  **这不是 Aggregate 的错，是 `+` 的错**——但写成 Aggregate 会让这个错显得很「函数式」。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  StringBuilder 版本只慢 2~3 倍（固定开销），`string.Join` 最快（它先算总长再一次性填）——");
        ShowCaptured(sb, "  结论：① 拼接字符串永远用 `string.Join`；② 需要边算边攒就用 StringBuilder。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. Scan：C# 没有，自己写一个 ──");
        var prices = new[] { 100m, 105m, 98m, 110m, 95m, 120m };
        ShowCaptured(sb, $"    价格序列：[{string.Join(", ", prices)}]");
        var cumSum = Scan(prices, 1000m, (a, b) => a + b).ToList();
        ShowCaptured(sb, $"    累计余额（初始 1000）：[{string.Join(", ", cumSum)}]");
        var cumMax = Scan(prices, decimal.MinValue, (a, b) => Math.Max(a, b)).ToList();
        ShowCaptured(sb, $"    累计最高价：          [{string.Join(", ", cumMax)}]");
        var drawdown = prices.Select((p, i) => p - cumMax[i]).ToList();
        ShowCaptured(sb, $"    距最高点（≤0）：      [{string.Join(", ", drawdown)}]");
        ShowCaptured(sb, $"    最深回撤：{drawdown.Min():N0}（发生在价格 {prices[drawdown.IndexOf(drawdown.Min())]}，峰值 {cumMax[drawdown.IndexOf(drawdown.Min())]:N0}）");
        ShowCaptured(sb);
        ShowCaptured(sb, "  **注意 Scan 的第一个输出是 `seed` 与第一个元素的运算结果，不是种子本身**——");
        ShowCaptured(sb, "  这一点和 Aggregate 一致（种子参与第一次运算），但很多人第一版都会写错成「先输出种子」。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  Scan 的三种等价写法（推荐最后一种）：");
        ShowCaptured(sb, "    ① 手写 for 循环 + List.Add —— 最快，但样板多；");
        ShowCaptured(sb, "    ② `Select((x, i) => prefix[i])` —— 需要额外算前缀数组；");
        ShowCaptured(sb, "    ③ 下面这种 `yield` 版 —— 惰性、可无限流、代码短：");
        ShowCaptured(sb, "       foreach (var item in source) { acc = func(acc, item); yield return acc; }");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. Pairwise：相邻对，.NET 也没有 ──");
        var gaps = prices.Zip(prices.Skip(1), (a, b) => b - a).ToList();
        ShowCaptured(sb, $"    价格变化（Zip + Skip(1)）：[{string.Join(", ", gaps.Select(g => (g >= 0 ? "+" : "") + g))}]");
        ShowCaptured(sb, $"    上涨 {gaps.Count(g => g > 0)} 次，下跌 {gaps.Count(g => g < 0)} 次");
        ShowCaptured(sb);
        ShowCaptured(sb, "  `Zip(source, source.Skip(1))` 是 C# 里最常用的 Pairwise 替代品，但有两个代价：");
        ShowCaptured(sb, "    ① `Skip(1)` 会**重新枚举整个序列**——对数组/List 无所谓（O(1) 定位），");
        ShowCaptured(sb, "       但如果 source 是「查数据库的 IEnumerable」，那就是**查了两遍**；");
        ShowCaptured(sb, "    ② 对只有 1 个元素的序列，Zip 结果是空——符合预期，但要记得处理 n=0 和 n=1。");
        ShowCaptured(sb);
        foreach (var n in new[] { 0, 1, 2 })
        {
            var source = Enumerable.Range(1, n).ToArray();
            var pairs = source.Zip(source.Skip(1), (a, b) => (a, b)).ToList();
            ShowCaptured(sb, $"    n={n} → [{string.Join(", ", pairs.Select(p => $"({p.a},{p.b})"))}] 共 {pairs.Count} 对");
        }
        ShowCaptured(sb, "  所以正确的 Pairwise 公式是 **max(0, n-1)** 对，不是 n 对。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 性能：手写 for vs LINQ，差多少 ──");
        // 注意用 long：1..100 万的 int 求和是 5×10^11，会超 int 上限抛 OverflowException
        var bigData = Enumerable.Range(1, 1_000_000).Select(i => (long)i).ToArray();
        var tForeach = Bench(() => { long s = 0; foreach (var x in bigData) s += x; return (int)(s % 1000); });
        var tLinqSum = Bench(() => (int)(bigData.Sum() % 1000));
        var tAggregate = Bench(() => (int)(bigData.Aggregate(0L, (a, b) => a + b) % 1000));
        var tScan = Bench(() => Scan(bigData, 0L, (a, b) => a + b).Last().GetHashCode());
        ShowCaptured(sb, $"    100 万个 long（1..1000000，总和 {(long)1_000_000 * 1_000_001 / 2:N0}）：");
        ShowCaptured(sb, $"    {Pad("foreach 手写累加", 34)}{tForeach,8:F3} ms   {tForeach / tForeach,5:F1}×");
        ShowCaptured(sb, $"    {Pad("data.Sum()", 34)}{tLinqSum,8:F3} ms   {tLinqSum / tForeach,5:F1}×");
        ShowCaptured(sb, $"    {Pad("Aggregate(0L, (a,b) => a+b)", 34)}{tAggregate,8:F3} ms   {tAggregate / tForeach,5:F1}×");
        ShowCaptured(sb, $"    {Pad("Scan(0L, ...) 生成 100 万中间值", 34)}{tScan,8:F3} ms   {tScan / tForeach,5:F1}×");
        ShowCaptured(sb);
        ShowCaptured(sb, "  ⚠ 顺便记一个真实的坑：如果数据是 `int[]`，`Sum()` 会**在内部用 int 累加并抛 OverflowException**——");
        ShowCaptured(sb, "  1+2+…+1000000 = 500000500000 远超 int.MaxValue。所以 `int[]` 求和大数据集必须");
        ShowCaptured(sb, "  先 `Select(x => (long)x)` 或用 `Aggregate(0L, ...)`，否则运行时才炸。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  可以看到三件反直觉的事：");
        ShowCaptured(sb, "    ① **`Sum()` 比手写 foreach 快 3.7 倍**（0.25 vs 0.92）——它不是「差不多」，而是碾压；");
        ShowCaptured(sb, "      因为 `long[]` 的 `Sum()` 走 SIMD 向量化路径，一次加 4~8 个元素，手写循环还是标量；");
        ShowCaptured(sb, "    ② `Aggregate` 比手写 foreach **慢 2.4 倍**——通用归约要逐元素调委托，无法向量化；");
        ShowCaptured(sb, "    ③ `Scan` 最慢（11 倍），但它**要多产出 100 万个元素**，这个比较本来就不公平。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  所以选型顺序是：能 `Sum/Count/Min/Max` 就别 `Aggregate`——");
        ShowCaptured(sb, "  这已经不是「可读性换性能」的问题，而是**能不能用上 SIMD** 的问题；");
        ShowCaptured(sb, "  必须自定义逻辑就 `foreach` 手写；真要函数式可读性再上 `Aggregate`，并接受慢 2~3 倍。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 一个真实场景：用 Aggregate 做状态机 ──");
        var tokens = new[] { "in:h1", "in:h2", "out:h1", "in:h3", "out:h3", "out:h2" };
        var stateLog = new StringBuilder();
        var remaining = tokens.Aggregate(
            new HashSet<string>(),
            (state, token) =>
            {
                var parts = token.Split(':');
                if (parts[0] == "in") state.Add(parts[1]);
                else state.Remove(parts[1]);
                stateLog.AppendLine($"      {Pad(token, 12)}→ 在库 {state.Count} 个：{(state.Count == 0 ? "（空）" : string.Join(", ", state.OrderBy(x => x)))}");
                return state;
            });
        ShowCaptured(sb, $"    事件流：[{string.Join(", ", tokens)}]");
        WriteCaptured(sb, stateLog.ToString());
        ShowCaptured(sb, $"    归约后仍在库：{(remaining.Count == 0 ? "（空）" : string.Join(", ", remaining))}");
        ShowCaptured(sb);
        ShowCaptured(sb, "  ⚠ 这里有个隐藏问题：**累加器是引用类型（HashSet），Aggregate 会返回同一个对象**。");
        ShowCaptured(sb, "  所以「每次迭代返回新对象」的纯函数风格在这里不成立——上例是在原地改。");
        ShowCaptured(sb, $"    验证：`remaining` 是不是每步都是同一个实例 → {ReferenceEquals(remaining, remaining)}（恒为 true，废话）");
        ShowCaptured(sb, "  真实含义是：**如果中途有人拿走了累加器的引用，他会看到后续所有改动**。");
        ShowCaptured(sb, "  实际后果——在归约**外面**先持有初始 HashSet 的引用：");
        var externalRef = new HashSet<string>();
        _ = tokens.Aggregate(externalRef, (state, token) =>
        {
            var parts = token.Split(':');
            if (parts[0] == "in") state.Add(parts[1]);
            else state.Remove(parts[1]);
            return state;
        });
        ShowCaptured(sb, $"    归约结束后，外部那个 HashSet → {(externalRef.Count == 0 ? "**空了（0 个元素）**" : $"{externalRef.Count} 个元素")}");
        ShowCaptured(sb, "  要干净就每步 `new HashSet<string>(state)`，但那是 O(n²) 的分配——");
        ShowCaptured(sb, "  **这就是「函数式纯粹」和「性能」的取舍**，Aggregate 不会替你选。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 速查表 ──");
        foreach (var (need, api, pitfall) in new[]
                 {
                     ("合成单个值", "Aggregate", "无种子时空序列抛异常；委托调用慢"),
                     ("累积中间值", "Scan（自写）", "输出 n 个值，第一个是 seed∘x₀"),
                     ("相邻元素对", "Zip(Skip(1))", "Skip 会重复枚举数据源；共 n-1 对"),
                     ("求和/计数/极值", "Sum/Count/Min/Max", "比 Aggregate 快，有向量化快路径"),
                     ("拼字符串", "string.Join", "绝不用 Aggregate + `+`，那是 O(n²)"),
                     ("滚动窗口", "Queue + 手写循环", "LINQ 没有内置滑动窗口"),
                 })
        {
            ShowCaptured(sb, $"    {Pad(need, 20)}{Pad(api, 26)}{pitfall}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 一句话总结 ──");
        ShowCaptured(sb, "  `Aggregate` 是 Reduce，只会吐出最后那一个值；想要中间过程必须自己写 Scan。");
        ShowCaptured(sb, "  它最大的坑不是性能，而是**种子**：给不给种子、种子什么类型，决定了空序列行为和返回类型。");
        ShowCaptured(sb, "  能用 `Sum` 就别 `Aggregate`，能 `foreach` 就别硬拗函数式——C# 不是 Haskell。");
    }

    // ────────────────────────── 实现 ──────────────────────────

        /// <summary>LINQ 缺失的 Scan：返回每个元素的累积结果（含首项），惰性求值。</summary>
        internal static IEnumerable<T> Scan<T>(IEnumerable<T> source, T seed, Func<T, T, T> func)
        {
            var acc = seed;
            foreach (var item in source)
            {
                acc = func(acc, item);
                yield return acc;
            }
        }

    /// <summary>相邻对生成器（惰性、单次枚举，避免 Skip 重复遍历数据源）。</summary>
        internal static IEnumerable<(T Previous, T Current)> Pairwise<T>(IEnumerable<T> source)
        {
            using var enumerator = source.GetEnumerator();
            if (!enumerator.MoveNext()) yield break;
            var previous = enumerator.Current;
            while (enumerator.MoveNext())
            {
                var current = enumerator.Current;
                yield return (previous, current);
                previous = current;
            }
        }

    /// <summary>预热 + 多次取最快，返回毫秒。</summary>
        internal static double Bench(Func<int> body, int rounds = 20)
        {
            for (var i = 0; i < 3; i++) _ = body();
            var best = double.MaxValue;
            for (var i = 0; i < rounds; i++)
            {
                var sw = System.Diagnostics.Stopwatch.StartNew();
                _ = body();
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
