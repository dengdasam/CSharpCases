using System.Diagnostics;

namespace CSharpCases.Cases;

/// <summary>
/// 113 迭代器流水线：链式 <c>Where/Select</c> 惰性管道。
/// 教学点：LINQ 管道看起来像「先过滤完、再映射完」，实际是**逐元素流式推进**的——
/// 每个元素依次穿过所有阶段，一个走完才拉下一个。这叫「拉模型（pull-based）」，
/// 是理解 LINQ 性能与副作用顺序的关键。
/// </summary>
public static class Case113
{
    public static string Number => "113";
    public static string Title => "迭代器流水线";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        sb.AppendLine("── 1. 执行顺序：逐元素穿过整条管道 ──");
        var log = new List<string>();
        IEnumerable<int> Source()
        {
            foreach (var n in Enumerable.Range(1, 4))
            {
                log.Add($"src{n}");
                yield return n;
            }
        }

        var pipeline = Source()
            .Where(n => { log.Add($"W{n}"); return n % 2 == 0; })
            .Select(n => { log.Add($"S{n}"); return n * 10; });

        var result = pipeline.ToList();
        sb.AppendLine($"结果：[{string.Join(",", result)}]");
        sb.AppendLine($"执行轨迹：{string.Join(" → ", log)}");
        sb.AppendLine();
        sb.AppendLine("如果按「阶段」执行（先全部 Where 再全部 Select），轨迹会是 src1,W1,src2,W2,… 之后才出现 S2,S4。");
        sb.AppendLine("实际轨迹是 src1 → W1 → src2 → W2 → S2 → src3 → W3 → src4 → W4 → S4，");
        sb.AppendLine("即每个元素独立走完全程，这就是「流水线」而不是「批量」的含义。");

        sb.AppendLine();
        sb.AppendLine("── 2. 这意味着副作用不需要额外状态 ──");
        var seen = new List<int>();
        var doubled = new[] { 1, 2, 3, 4, 5, 6 }
            .Where(n => n % 3 != 0)
            .Select(n => { seen.Add(n); return n * 2; })
            .ToList();
        sb.AppendLine($"输入 1..6，剔除 3 的倍数，×2 → [{string.Join(",", doubled)}]");
        sb.AppendLine($"Select 里观察到的元素：[{string.Join(",", seen)}]（说明 Where 已经先筛过了）");

        sb.AppendLine();
        sb.AppendLine("── 3. 短路算子如何与管道配合 ──");
        var pullCount = 0;
        IEnumerable<int> Counted()
        {
            foreach (var n in Enumerable.Range(1, 100))
            {
                pullCount++;
                yield return n;
            }
        }

        var firstBig = Counted().Where(n => n > 3).Select(n => n * n).First();
        sb.AppendLine($"Counted().Where(n>3).Select(n²).First() → {firstBig}，只拉了 {pullCount} 个元素");
        sb.AppendLine("First() 拿到第一个满足条件的就停，后面 96 个元素**从未被生产**。");
        sb.AppendLine("同理 Any()、Take(n)、TakeWhile() 都是短路算子，能显著减少无效计算。");

        sb.AppendLine();
        sb.AppendLine("── 4. 常见误区：OrderBy 会打破流式 ──");
        var orderLog = new List<string>();
        var ordered = new[] { 3, 1, 2 }
            .Select(n => { orderLog.Add($"S{n}"); return n; })
            .OrderBy(n => n)
            .Select(n => { orderLog.Add($"A{n}"); return n; })
            .ToList();
        sb.AppendLine($"排序结果：[{string.Join(",", ordered)}]  轨迹：{string.Join(" → ", orderLog)}");
        sb.AppendLine("注意 OrderBy 是「阻塞算子」：它必须把上游全部元素收完才能排序，");
        sb.AppendLine("所以上游会先被完整执行，之后才是下游。管道里只要出现排序/GroupBy/Reverse，惰性就断在这里。");
        sb.AppendLine("阻塞算子：OrderBy、GroupBy、Reverse、Distinct（Distinct 需要 HashSet 但仍是流式输出）");

        sb.AppendLine();
        sb.AppendLine("── 5. 用迭代器自己拼一条管道 ──");
        var custom = Evens(1, 20)
            .Take(5)
            .Select(n => n * n)
            .Where(n => n < 100);
        sb.AppendLine($"Evens(1,20).Take(5).Select(n²).Where(<100) → [{string.Join(",", custom)}]");
        sb.AppendLine("手写 yield 和 LINQ 算子可以自由混用，因为两者的契约都是 IEnumerable<T>。");

        sb.AppendLine();
        sb.AppendLine("── 6. 性能对比：单条多阶段 vs 多次物化 ──");
        const int N = 500_000;
        var data = Enumerable.Range(1, N).ToArray();

        // 注意用 long：500000 个 int 求和会溢出 int（checked 上下文中直接抛 OverflowException）
        var (t1, r1) = Measure(() => data.Where(n => n % 2 == 0).Select(n => (long)n * 2).Sum());
        var (t2, r2) = Measure(() =>
        {
            var step1 = data.Where(n => n % 2 == 0).ToArray();        // 中间物化
            var step2 = step1.Select(n => (long)n * 2).ToArray();     // 再物化
            return step2.Sum();
        });
        sb.AppendLine($"一次管道（无中间分配）  {t1,7:F2} ms  结果 {r1}");
        sb.AppendLine($"中间手动 ToArray ×2     {t2,7:F2} ms  结果 {r2}");
        sb.AppendLine($"谁更快：{(t1 < t2 ? "一次管道" : "中间物化")}（差距 {Math.Abs(t1 - t2):F2} ms）");
        sb.AppendLine("结论要看数据量：小数据时物化反而快（ToArray 走了 ArrayPool 与批量拷贝，");
        sb.AppendLine("比层层迭代器 + 虚调用划算）；数据量大、或管道后面还要短路（First/Take）时，");
        sb.AppendLine("单条管道更优，因为它能提前停，而物化版本必须把全量算完。");
        sb.AppendLine("");
        sb.AppendLine("顺带一个真坑：这里若写成 Select(n => n * 2) 走 int 求和，Sum 会在 checked 上下文中抛 OverflowException。");
        sb.AppendLine("LINQ 的 Sum() 对 int 是 checked 的，50 万个平均值 25 万的数一加就过去——大数求和务必先转 long。");

        sb.AppendLine();
        sb.AppendLine("── 7. 别在管道的谓词里做大开销的事 ──");
        sb.AppendLine("Where(n => Expensive(n)) 会被每个元素调用一次，且如果有多次枚举就重复调用。");
        sb.AppendLine("建议：先 Select 出需要的字段/结果，再 Where 过滤，能让开销与过滤条件解耦。");

        return sb.ToString().TrimEnd();
    }

    private static IEnumerable<int> Evens(int from, int to)
    {
        for (var i = from; i <= to; i++)
            if (i % 2 == 0) yield return i;
    }

    private static (double Ms, long Result) Measure(Func<long> body)
    {
        body();   // 预热 JIT
        var sw = Stopwatch.StartNew();
        var r = body();
        sw.Stop();
        return (sw.Elapsed.TotalMilliseconds, r);
    }
}
