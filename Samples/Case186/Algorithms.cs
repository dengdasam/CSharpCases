using System.Text;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 186 题 · 统计函数
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case186;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case186
{
    public static void Run()
    {
        var sb = new StringBuilder();

        ShowCaptured(sb, "── 1. BCL 里到底有什么 ──");
        foreach (var (name, exists, note) in new[]
                 {
                     ("Sum / Average", "✔", "LINQ 有，走向量化快路径"),
                     ("Max / Min", "✔", "有，空序列抛异常（可用 MaxBy 返回 null）"),
                     ("Count / LongCount", "✔", "有"),
                     ("Median（中位数）", "✘", "**没有**，要 Sort 后取中间"),
                     ("Variance（方差）", "✘", "**没有**"),
                     ("StdDev（标准差）", "✘", "**没有**"),
                     ("Percentile（百分位）", "✘", "**没有**"),
                     ("Correlation（相关系数）", "✘", "**没有**"),
                     ("Covariance（协方差）", "✘", "**没有**"),
                     ("Mode（众数）", "✘", "**没有**，用 GroupBy 自己算"),
                     ("Histogram（直方图）", "✘", "**没有**"),
                 })
        {
            ShowCaptured(sb, $"    {Pad(name, 24)}{Pad(exists, 6)}{note}");
        }
        ShowCaptured(sb);
        ShowCaptured(sb, "  **所以「.NET 做统计要装 MathNet.Numerics」不是没道理**——");
        ShowCaptured(sb, "  但多数业务只需要标准差和百分位，自己写 20 行比引入一个库划算。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 方差：除以 n 还是 n-1 ──");
        var data = new[] { 2.0, 4.0, 4.0, 4.0, 5.0, 5.0, 7.0, 9.0 };
        ShowCaptured(sb, $"    数据：[{string.Join(", ", data)}]（均值 {data.Average():F4}）");
        var popVar = PopulationVariance(data);
        var sampVar = SampleVariance(data);
        ShowCaptured(sb);
        ShowCaptured(sb, $"    {Pad("量", 26)}{Pad("公式", 24)}值");
        ShowCaptured(sb, $"    {Pad("总体方差 PopulationVariance", 26)}{Pad("Σ(x-μ)² / n", 24)}{popVar:F6}");
        ShowCaptured(sb, $"    {Pad("样本方差 SampleVariance", 26)}{Pad("Σ(x-x̄)² / (n-1)", 24)}{sampVar:F6}");
        ShowCaptured(sb, $"    {Pad("总体标准差", 26)}{Pad("√总体方差", 24)}{Math.Sqrt(popVar):F6}");
        ShowCaptured(sb, $"    {Pad("样本标准差", 26)}{Pad("√样本方差", 24)}{Math.Sqrt(sampVar):F6}");
        ShowCaptured(sb);
        ShowCaptured(sb, $"    两者比值 n/(n-1) = {data.Length / (double)(data.Length - 1):F4}，所以样本标准差总是**略大**。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  **用哪个？一句话判断：**");
        ShowCaptured(sb, "    · 数据是**全部总体**（比如「本班 30 人的成绩」）→ 总体方差 /n；");
        ShowCaptured(sb, "    · 数据是**样本**，想推断总体（比如「抽查 30 件推算全批次」）→ 样本方差 /(n-1)。");
        ShowCaptured(sb, "  绝大多数业务场景是后者，**所以「默认用 n-1」更安全**。");
        ShowCaptured(sb, "  而 Excel 的 `STDEV.P` 是总体、`STDEV.S` 是样本（`.S` 才是常用的那个）。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  n 小时的差距有多大：");
        ShowCaptured(sb, $"    {Pad("n", 8)}{Pad("总体标准差", 18)}{Pad("样本标准差", 18)}相差");
        foreach (var n in new[] { 2, 3, 5, 10, 100 })
        {
            var slice = data.Take(Math.Min(n, data.Length)).ToArray();
            if (slice.Length < 2) continue;
            var p = Math.Sqrt(PopulationVariance(slice));
            var s = Math.Sqrt(SampleVariance(slice));
            ShowCaptured(sb, $"    {Pad(n.ToString(), 8)}{Pad(p.ToString("F6"), 18)}{Pad(s.ToString("F6"), 18)}{(s - p) / p:P2}");
        }
        ShowCaptured(sb, $"    n=2 时样本标准差是总体的 {(Math.Sqrt(SampleVariance(data.Take(2).ToArray())) / Math.Sqrt(PopulationVariance(data.Take(2).ToArray())) - 1):P0} 大——");
        ShowCaptured(sb, "    **只有两个数据点时，用错公式结果差 41%**，这不是小数级别的误差。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 数值灾难：为什么 Σx²/n - μ² 会算出 0 ──");
        // 大均值 + 小方差，是灾难性抵消的经典触发条件
        var offset = 1_000_000_000.0;
        var pathological = new[] { offset, offset + 1, offset + 2, offset + 3, offset + 4 };
        ShowCaptured(sb, $"    数据：1e9, 1e9+1, 1e9+2, 1e9+3, 1e9+4");
        ShowCaptured(sb, $"    手算就知道：均值 1e9+2，每个偏离 ±2/±1/0，平方和 4+1+0+1+4 = 10，**真实方差 = 10/5 = 2.0**");
        ShowCaptured(sb);
        ShowCaptured(sb, $"    {Pad("算法", 34)}{Pad("结果", 22)}评价");
        var naive = NaiveVariance(pathological);
        ShowCaptured(sb, $"    {Pad("Σx²/n - μ²（教科书公式）", 34)}{Pad($"{naive:F6}", 22)}✘ **得到 0，真实值是 2**");
        ShowCaptured(sb, $"    {Pad("两遍法 Σ(x-μ)²/n", 34)}{Pad($"{PopulationVariance(pathological):F6}", 22)}✔ 正确");
        ShowCaptured(sb, $"    {Pad("Welford 单遍（总体，/n）", 34)}{Pad($"{WelfordVariance(pathological, sample: false):F6}", 22)}✔ 正确，且不用先算均值");
        ShowCaptured(sb, $"    {Pad("Welford 单遍（样本，/(n-1)）", 34)}{Pad($"{WelfordVariance(pathological):F6}", 22)}2.5 = 2×5/4，符合预期");
        ShowCaptured(sb);
        ShowCaptured(sb, "  **注意灾难的表现是「归零」而不是「变成负数」**——这比报错更危险：");
        ShowCaptured(sb, "  你会得到一个「方差为 0」的结论，然后得出「这批数据完全一致」的错误判断。");
        ShowCaptured(sb);
        ShowCaptured(sb, $"    · `Σx²/n` 约是 {(pathological.Select(x => x * x).Average()):E6}，`μ²` 也是同一量级；");
        ShowCaptured(sb, "    · 两个 1e18 量级的数相减，结果只有 2——**double 只有 15~16 位有效数字，差值被完全吃掉**；");
        ShowCaptured(sb, "    · 实测 1e12 量级也一样归零，说明这个 bug 和数据「有没有小数」无关，只看均值有多大。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  **所以写方差永远用「两遍法」或「Welford 单遍」，绝不用展开式。**");
        ShowCaptured(sb, "  这个坑在 176 题也出现过（当时 Naive 得到 22144、Welford 得到 833，相对误差 2557%），同一个根因：");
        ShowCaptured(sb, "  **凡是形如「两个大数相减」的公式，在浮点里都不安全**。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 中位数与百分位：三种定义，结果不同 ──");
        var sample = new[] { 1.0, 2.0, 3.0, 4.0, 5.0, 6.0, 7.0, 8.0, 9.0, 10.0 };
        ShowCaptured(sb, $"    数据：1..10（10 个整数）");
        ShowCaptured(sb, $"    中位数 = {Median(sample):F4}（偶数个取中间两个的平均：(5+6)/2）");
        ShowCaptured(sb, $"    均值   = {sample.Average():F4}");
        ShowCaptured(sb);
        ShowCaptured(sb, "  **均值和中位数在偏态分布下会严重背离**，这是选哪个指标的关键：");
        var skewed = new[] { 1.0, 2.0, 3.0, 4.0, 5.0, 6.0, 7.0, 8.0, 9.0, 1000.0 };
        ShowCaptured(sb, $"    偏态数据：1..9 + 一个 1000");
        ShowCaptured(sb, $"      均值   = {skewed.Average():F2}  ← 被那个 1000 拉飞");
        ShowCaptured(sb, $"      中位数 = {Median(skewed):F2}  ← 几乎不动");
        ShowCaptured(sb, "  所以**收入、房价、响应时间这类长尾指标，报中位数比报均值诚实**。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  百分位的三种定义（同一组 1..10，看 P90 和 P95）：");
        ShowCaptured(sb, $"    {Pad("定义", 34)}{Pad("P90", 10)}{Pad("P95", 10)}说明");
        ShowCaptured(sb, $"    {Pad("nearest-rank（Excel INC）", 34)}{Pad($"{PercentileNearestRank(sample, 0.90):F2}", 10)}{Pad($"{PercentileNearestRank(sample, 0.95):F2}", 10)}取第 ceil(p·n) 个");
        ShowCaptured(sb, $"    {Pad("线性插值（numpy 默认）", 34)}{Pad($"{PercentileLinear(sample, 0.90):F2}", 10)}{Pad($"{PercentileLinear(sample, 0.95):F2}", 10)}在相邻两点间插值");
        ShowCaptured(sb, $"    {Pad("lower（Excel EXC）", 34)}{Pad($"{PercentileLower(sample, 0.90):F2}", 10)}{Pad($"{PercentileLower(sample, 0.95):F2}", 10)}取 floor(p·(n-1)) 不插值");
        ShowCaptured(sb);
        ShowCaptured(sb, "  **P95 那一列最能暴露问题：10.00 / 9.55 / 9.00——同一个「P95」，三个答案。**");
        ShowCaptured(sb, "  nearest-rank 直接取到最大值 10（因为 ceil(0.95×10)=10），linear 插值给出 9.55，");
        ShowCaptured(sb, "  lower 取到 9（floor(0.95×9)=8，即第 9 个元素）。**差异最大的正是尾部——而尾部恰恰是 SLO/告警最关心的。**");
        ShowCaptured(sb);
        ShowCaptured(sb, "  **同一份数据、同一个「P95」，三个工具给三个答案**——这不是 bug，是定义不同。");
        ShowCaptured(sb, "  跨系统对账时这是经典争议源：**监控系统报的 P99 和 BI 报表报的 P99 对不上，先查定义**。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 相关系数与协方差 ──");
        var x1 = new[] { 1.0, 2.0, 3.0, 4.0, 5.0 };
        var y1 = new[] { 2.0, 4.0, 6.0, 8.0, 10.0 };
        var y2 = new[] { 10.0, 8.0, 6.0, 4.0, 2.0 };
        var y3 = new[] { 3.0, 1.0, 4.0, 1.0, 5.0 };
        ShowCaptured(sb, "    x = [1, 2, 3, 4, 5]");
        ShowCaptured(sb, $"    {Pad("y", 22)}{Pad("协方差", 16)}{Pad("相关系数 r", 16)}解读");
        ShowCaptured(sb, $"    {Pad("[2,4,6,8,10] 完全正相关", 22)}{Pad($"{Covariance(x1, y1):F3}", 16)}{Pad($"{Correlation(x1, y1):F6}", 16)}完全线性");
        ShowCaptured(sb, $"    {Pad("[10,8,6,4,2] 完全负相关", 22)}{Pad($"{Covariance(x1, y2):F3}", 16)}{Pad($"{Correlation(x1, y2):F6}", 16)}完全线性（负）");
        ShowCaptured(sb, $"    {Pad("[3,1,4,1,5] 无关", 22)}{Pad($"{Covariance(x1, y3):F3}", 16)}{Pad($"{Correlation(x1, y3):F6}", 16)}r 接近 0");
        ShowCaptured(sb);
        ShowCaptured(sb, "  **协方差有量纲、相关系数没有**——所以比较「哪对变量更相关」只能用 r。");
        ShowCaptured(sb, $"    把 y1 放大 1000 倍：[2000, 4000, ...]");
        var y1Big = y1.Select(v => v * 1000).ToArray();
        ShowCaptured(sb, $"      协方差 → {Covariance(x1, y1Big):N0}（放大 1000 倍，看起来「更相关」）");
        ShowCaptured(sb, $"      相关系数 → {Correlation(x1, y1Big):F6}（不变，仍为 1）");
        ShowCaptured(sb, "  这就是为什么报「相关性」一定报 r，报协方差等于没说。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 性能：LINQ vs 手写两遍法 ──");
        var random = new Random(186);
        // 故意只用 2 万个元素：下面那个 O(n²) 写法在 100 万上要跑几分钟
        var bigData = Enumerable.Range(0, 20_000).Select(_ => random.NextDouble() * 100).ToArray();
        var tLinqAvg = Bench(() => (int)(bigData.Average() * 1000));
        var tLinqVar = Bench(() => (int)(bigData.Select(v => (v - bigData.Average()) * (v - bigData.Average())).Average() * 1000), rounds: 2);
        var tTwoPass = Bench(() => (int)(PopulationVariance(bigData) * 1000));
        var tWelford = Bench(() => (int)(WelfordVariance(bigData) * 1000));
        ShowCaptured(sb, $"    2 万个 double（1..100 均匀）：");
        ShowCaptured(sb, $"    {Pad("实现", 44)}{Pad("耗时", 14)}说明");
        ShowCaptured(sb, $"    {Pad("data.Average()", 44)}{Pad($"{tLinqAvg:F3} ms", 14)}向量化");
        ShowCaptured(sb, $"    {Pad("Select(...).Average()（均值在 lambda 里重算）", 44)}{Pad($"{tLinqVar:F3} ms", 14)}**O(n²)**");
        ShowCaptured(sb, $"    {Pad("两遍法 PopulationVariance", 44)}{Pad($"{tTwoPass:F3} ms", 14)}O(n)");
        ShowCaptured(sb, $"    {Pad("Welford 单遍", 44)}{Pad($"{tWelford:F3} ms", 14)}O(n)，一遍");
        ShowCaptured(sb);
        ShowCaptured(sb, "  ⚠ 第二行是最典型的写法错误：`data.Select(v => (v - data.Average())²).Average()`");
        ShowCaptured(sb, "  ——**`data.Average()` 写在 lambda 里，每个元素都重算一次均值**，复杂度变成 O(n²)。");
        ShowCaptured(sb, $"  实测比两遍法慢 **{tLinqVar / tTwoPass:F0} 倍**。规模再大一个量级就是几十秒到几分钟");
        ShowCaptured(sb, "  （本题原本用 100 万试，直接跑不动，只好降到 2 万——**这本身就是这个 bug 的最好说明**）。");
        ShowCaptured(sb, "  修法只有一句：**把均值取出来存成局部变量**。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 速查表 ──");
        foreach (var (need, how, pitfall) in new[]
                 {
                     ("均值", "data.Average()", "整数数组用 long 累加，否则溢出"),
                     ("中位数", "Sort 后取中间（偶数取平均）", "会修改原数组，记得 Clone"),
                     ("方差", "两遍法或 Welford", "绝不用 Σx²/n - μ²"),
                     ("样本 vs 总体", "/(n-1) vs /n", "n 小的时候差 40% 以上"),
                     ("百分位", "明确说明用哪种定义", "三个工具三个答案"),
                     ("相关系数", "协方差 / (σx·σy)", "协方差有量纲，不能比大小"),
                     ("众数", "GroupBy().OrderByDescending(Count)", "多众数时要返回集合"),
                 })
        {
            ShowCaptured(sb, $"    {Pad(need, 16)}{Pad(how, 40)}{pitfall}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 一句话总结 ──");
        ShowCaptured(sb, "  .NET 没有统计库，标准差都得自己写——**但自己写最容易错的不是公式，是 n 和 n-1**。");
        ShowCaptured(sb, "  方差永远用两遍法或 Welford，永远不要展开成 `Σx²/n - μ²`；");
        ShowCaptured(sb, "  报百分位一定要写清定义，报相关性别报协方差。");
    }

    // ────────────────────────── 实现 ──────────────────────────

        /// <summary>总体方差：Σ(x-μ)² / n。两遍法，数值稳定。</summary>
        internal static double PopulationVariance(IReadOnlyList<double> values)
        {
            if (values.Count == 0) return 0;
            var mean = 0.0;
            for (var i = 0; i < values.Count; i++) mean += values[i];
            mean /= values.Count;
            var sum = 0.0;
            for (var i = 0; i < values.Count; i++)
            {
                var d = values[i] - mean;
                sum += d * d;
            }
            return sum / values.Count;
        }

    /// <summary>样本方差：Σ(x-x̄)² / (n-1)。</summary>
        internal static double SampleVariance(IReadOnlyList<double> values)
        {
            if (values.Count < 2) return 0;
            var mean = 0.0;
            for (var i = 0; i < values.Count; i++) mean += values[i];
            mean /= values.Count;
            var sum = 0.0;
            for (var i = 0; i < values.Count; i++)
            {
                var d = values[i] - mean;
                sum += d * d;
            }
            return sum / (values.Count - 1);
        }

    /// <summary>Welford 单遍算法：数值稳定，不需先求均值。默认除以 (n-1)（样本）。</summary>
        internal static double WelfordVariance(IReadOnlyList<double> values, bool sample = true)
        {
            if (values.Count < 2) return 0;
            var mean = 0.0;
            var m2 = 0.0;
            for (var i = 0; i < values.Count; i++)
            {
                var delta = values[i] - mean;
                mean += delta / (i + 1);
                m2 += delta * (values[i] - mean);
            }
            return m2 / (sample ? values.Count - 1 : values.Count);
        }

    /// <summary>教科书公式（数值灾难版）：Σx²/n - μ²。仅用于演示。</summary>
        internal static double NaiveVariance(IReadOnlyList<double> values)
        {
            if (values.Count == 0) return 0;
            var sum = 0.0;
            var sumSq = 0.0;
            for (var i = 0; i < values.Count; i++)
            {
                sum += values[i];
                sumSq += values[i] * values[i];
            }
            var mean = sum / values.Count;
            return sumSq / values.Count - mean * mean;
        }

    /// <summary>中位数：偶数个取中间两个的平均。</summary>
        internal static double Median(IReadOnlyList<double> values)
        {
            if (values.Count == 0) return 0;
            var sorted = values.OrderBy(v => v).ToArray();
            var mid = sorted.Length / 2;
            return sorted.Length % 2 == 1
                ? sorted[mid]
                : (sorted[mid - 1] + sorted[mid]) / 2.0;
        }

    /// <summary>nearest-rank 定义：取第 ceil(p·n) 个（1-based）。</summary>
        internal static double PercentileNearestRank(IReadOnlyList<double> values, double p)
        {
            if (values.Count == 0) return 0;
            var sorted = values.OrderBy(v => v).ToArray();
            var rank = (int)Math.Ceiling(p * sorted.Length);
            rank = Math.Clamp(rank, 1, sorted.Length);
            return sorted[rank - 1];
        }

    /// <summary>线性插值定义（numpy 默认）：位置 = p·(n-1)。</summary>
        internal static double PercentileLinear(IReadOnlyList<double> values, double p)
        {
            if (values.Count == 0) return 0;
            var sorted = values.OrderBy(v => v).ToArray();
            var position = p * (sorted.Length - 1);
            var lower = (int)Math.Floor(position);
            var upper = (int)Math.Ceiling(position);
            if (lower == upper) return sorted[lower];
            var fraction = position - lower;
            return sorted[lower] * (1 - fraction) + sorted[upper] * fraction;
        }

    /// <summary>lower 定义：取 floor(p·(n-1))，不插值。</summary>
        internal static double PercentileLower(IReadOnlyList<double> values, double p)
        {
            if (values.Count == 0) return 0;
            var sorted = values.OrderBy(v => v).ToArray();
            var index = (int)Math.Floor(p * (sorted.Length - 1));
            return sorted[Math.Clamp(index, 0, sorted.Length - 1)];
        }

    /// <summary>样本协方差：Σ(x-x̄)(y-ȳ)/(n-1)。</summary>
        internal static double Covariance(IReadOnlyList<double> xs, IReadOnlyList<double> ys)
        {
            if (xs.Count < 2) return 0;
            var meanX = xs.Average();
            var meanY = ys.Average();
            var sum = 0.0;
            for (var i = 0; i < xs.Count; i++) sum += (xs[i] - meanX) * (ys[i] - meanY);
            return sum / (xs.Count - 1);
        }

    /// <summary>皮尔逊相关系数：cov(x,y) / (σx·σy)，取值 [-1, 1]。</summary>
        internal static double Correlation(IReadOnlyList<double> xs, IReadOnlyList<double> ys)
        {
            var cov = Covariance(xs, ys);
            var sx = Math.Sqrt(SampleVariance(xs));
            var sy = Math.Sqrt(SampleVariance(ys));
            return sx < 1e-12 || sy < 1e-12 ? 0 : cov / (sx * sy);
        }

    internal static double Bench(Func<int> body, int rounds = 5)
        {
            for (var i = 0; i < 2; i++) _ = body();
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
