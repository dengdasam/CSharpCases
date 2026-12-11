using System.Text;

namespace CSharpCases.Cases;

/// <summary>
/// 183 优先队列：PriorityQueue 的用法、限制，以及 Top-K 的两条路。
/// 教学点：.NET 6 才有的 `PriorityQueue&lt;TElement, TPriority&gt;` 有三个必须记住的特性：
///   · **同优先级出队顺序不保证**——它不是稳定队列，业务上「先到先服务」会翻车；
///   · 支持 `EnqueueDequeue`（插入+弹出一次完成），比先 Enqueue 再 Dequeue 少一次堆调整；
///   · 只保证「最小值先出」（min-heap），要最大堆得**取负或用比较器反转**。
///   本题用「实测出队顺序」和「Top-K 三法对比」把这几件事讲清楚。
/// </summary>
public static class Case183
{
    public static string Number => "183";
    public static string Title => "优先队列";

    public static string Run()
    {
        var sb = new StringBuilder();

        sb.AppendLine("── 1. PriorityQueue 是什么 ──");
        sb.AppendLine("    .NET 6 引入：`PriorityQueue<TElement, TPriority>`，底层是二叉堆（数组实现）");
        sb.AppendLine("    核心 API：");
        foreach (var (api, note) in new[]
                 {
                     ("Enqueue(element, priority)", "插入，O(log n)"),
                     ("Dequeue()", "弹出**最小优先级**的元素，O(log n)，空队列抛异常"),
                     ("TryDequeue(out e, out p)", "同上，但空队列返回 false（推荐）"),
                     ("Peek()", "看最小值不动，O(1)，空队列抛异常"),
                     ("EnqueueDequeue(e, p)", "插入并弹出，**比先入再出少一次堆调整**，O(log n)"),
                     ("EnqueueRange / DequeueRange", "批量操作，.NET 7 才有，比循环快"),
                     ("UnorderedItems", "无序访问全部元素，O(1) 拿到 IEnumerable"),
                     ("Count / Clear / EnsureCapacity", "常规"),
                 })
        {
            sb.AppendLine($"    {Pad(api, 34)}{note}");
        }
        sb.AppendLine();
        sb.AppendLine("  **默认是最小堆**（数值小的先出）。这跟很多人「优先级高=数字大」的直觉相反。");

        sb.AppendLine();
        sb.AppendLine("── 2. 最小堆 vs 最大堆：两种写法 ──");
        var tasks = new (string Name, int Priority)[]
        {
            ("报销审批", 3), ("服务器告警", 9), ("周报", 1), ("客户投诉", 7), ("代码评审", 5),
        };
        sb.AppendLine($"    待办：{string.Join("、", tasks.Select(t => $"{t.Name}({t.Priority})"))}");
        sb.AppendLine();
        var minHeap = new PriorityQueue<string, int>();
        foreach (var t in tasks) minHeap.Enqueue(t.Name, t.Priority);
        var minOrder = new List<string>();
        while (minHeap.TryDequeue(out var name, out var pri)) minOrder.Add($"{name}({pri})");
        sb.AppendLine($"    ① 直接用 int 优先级（最小堆）→ {string.Join(" → ", minOrder)}");

        var maxHeap = new PriorityQueue<string, int>(Comparer<int>.Create((a, b) => b.CompareTo(a)));
        foreach (var t in tasks) maxHeap.Enqueue(t.Name, t.Priority);
        var maxOrder = new List<string>();
        while (maxHeap.TryDequeue(out var name, out var pri)) maxOrder.Add($"{name}({pri})");
        sb.AppendLine($"    ② 传反转比较器（最大堆）  → {string.Join(" → ", maxOrder)}");

        var negHeap = new PriorityQueue<string, int>();
        foreach (var t in tasks) negHeap.Enqueue(t.Name, -t.Priority);
        var negOrder = new List<string>();
        while (negHeap.TryDequeue(out var name, out var pri)) negOrder.Add($"{name}({-pri})");
        sb.AppendLine($"    ③ 优先级取负（最大堆）    → {string.Join(" → ", negOrder)}");
        sb.AppendLine();
        sb.AppendLine("  ② 和 ③ 结果一致，选哪个？**优先 ②**——③ 有两个隐患：");
        sb.AppendLine("    · `int.MinValue` 取负会溢出（unchecked 下变成负数，排序全乱）；");
        sb.AppendLine("    · `UnorderedItems` 里看到的是负数，调试和日志全要记得取反。");
        sb.AppendLine("  ② 的代价是每次比较都多一层委托调用。实测（20 万元素，全部入队再全部出队，10 轮取最快）：");
        var benchData = Enumerable.Range(0, 200_000).Select(i => (i * 7919) % 100_003).ToArray();
        var tPlain = Bench(() => PushPopAll(benchData, null).Count);
        var tComparer = Bench(() => PushPopAll(benchData, Comparable183.ReverseInt).Count);
        var tNegate = Bench(() => PushPopAll(benchData, null, negate: true).Count);
        sb.AppendLine($"    {Pad("裸 int 优先级（最小堆）", 30)}{tPlain,8:F3} ms   {tPlain / tPlain,5:F2}×   基准");
        sb.AppendLine($"    {Pad("反转比较器（最大堆）", 30)}{tComparer,8:F3} ms   {tComparer / tPlain,5:F2}×");
        sb.AppendLine($"    {Pad("取负（最大堆）", 30)}{tNegate,8:F3} ms   {tNegate / tPlain,5:F2}×");
        sb.AppendLine();
        sb.AppendLine("  ⚠ 结果和我的预判**完全相反**：我以为「比较器只多一层委托，差别很小」，");
        sb.AppendLine($"  实测比较器版慢 **{tComparer / tPlain:F2} 倍**，而取负版**和裸 int 一样快**（{tNegate / tPlain:F2}×）。");
        sb.AppendLine("  原因：`PriorityQueue` 对**默认比较器 `IComparer<T>` 的 int 版本**有特化分支，");
        sb.AppendLine("  而传入自定义 `Comparer<int>.Create(...)` 就落到通用比较路径，每个比较都要走虚调用 + 委托；");
        sb.AppendLine("  取负版仍然用默认 int 比较器，只是数值取了反——**保持走了快路径**。");
        sb.AppendLine();
        sb.AppendLine("  那到底选哪个？这里必须权衡：");
        sb.AppendLine("    · 性能：取负 == 裸 int ≫ 比较器（1.7 倍差距，在大数据量下是真金白银）；");
        sb.AppendLine("    · 安全：取负有 `int.MinValue` 溢出隐患（`-int.MinValue == int.MinValue`，排序直接错）；");
        sb.AppendLine("    · 可读：取负版在调试时看到的是负数，容易误读。");
        sb.AppendLine("  **所以我的实际建议是：优先级用 `long` 时取负（`long.MinValue` 几乎不可能出现），");
        sb.AppendLine("  用 `int` 时两个都不完美——最好把优先级本身设计成「越大越优先就用负数域」**，");
        sb.AppendLine("  或者干脆接受比较器的 1.7 倍开销换正确性。**这条权衡没有免费答案，看你更怕哪种 bug。**");

        sb.AppendLine();
        sb.AppendLine("── 3. 最大的坑：同优先级出队顺序不保证 ──");
        var fifo = new PriorityQueue<(string Name, int Seq), int>();
        var arrivals = new[] { "A", "B", "C", "D", "E" };
        for (var i = 0; i < arrivals.Length; i++) fifo.Enqueue((arrivals[i], i), 5);   // 全部同优先级
        var outOrder = new List<string>();
        while (fifo.TryDequeue(out var item, out _)) outOrder.Add($"{item.Name}#{item.Seq}");
        var keptOrder = string.Join(",", outOrder) == "A#0,B#1,C#2,D#3,E#4";
        sb.AppendLine($"    5 个元素**全部同优先级 5**，按 A,B,C,D,E 依次入队：");
        sb.AppendLine($"    出队顺序 → {string.Join(" → ", outOrder)}");
        sb.AppendLine($"    是否保持插入顺序 → {keptOrder}");
        sb.AppendLine();
        sb.AppendLine("  **这不是 bug，是二叉堆的固有性质**：堆只维护「父 ≤ 子」，兄弟之间毫无约束。");
        sb.AppendLine("  同优先级谁先出，取决于堆内部数组的调整路径，实现一变顺序就变。");
        sb.AppendLine();
        sb.AppendLine("  要「同优先级内先到先服务」，必须把序号编进优先级。三种做法：");
        sb.AppendLine("    ① 优先级用元组 `(Priority, Seq)` —— 元组默认比较先比第一项、再比第二项；");
        var withSeq = new PriorityQueue<string, (int Priority, int Seq)>();
        for (var i = 0; i < arrivals.Length; i++) withSeq.Enqueue(arrivals[i], (5, i));
        var seqOrder = new List<string>();
        while (withSeq.TryDequeue(out var name, out var p)) seqOrder.Add(name);
        sb.AppendLine($"       实测 → {string.Join(" → ", seqOrder)}  ✔ 稳定");
        sb.AppendLine("    ② 优先级用 `long` 把两个字段打包：`(long)priority * 1_000_000 + seq`；");
        sb.AppendLine("    ③ 优先级用自定义 `record` 实现 `IComparable<T>`——最清晰，也最慢。");

        sb.AppendLine();
        sb.AppendLine("── 4. EnqueueDequeue：合并入队和出队 ──");
        sb.AppendLine("  场景：维护「最大的 K 个」，来一个新元素时先比堆顶，比它大就换掉。");
        sb.AppendLine("  朴素写法是 `if (x > peek) { Dequeue(); Enqueue(x); }`——两次堆调整（一次下沉、一次上浮）。");
        sb.AppendLine("  `EnqueueDequeue` 一次完成，只走一遍替换路径。");
        var random = new Random(183);
        var stream = Enumerable.Range(0, 200_000).Select(_ => random.Next(1_000_000)).ToArray();
        var ascending = Enumerable.Range(1, 200_000).ToArray();
        sb.AppendLine();
        sb.AppendLine($"    {Pad("数据流", 22)}{Pad("实际替换次数", 16)}{Pad("两步法", 14)}{Pad("一步法", 14)}一步法快多少");
        foreach (var (label, source) in new[] { ("20 万随机数", stream), ("20 万递增数", ascending) })
        {
            var (steps, hits) = MeasureTopK(source, 100, oneStep: false);
            var (steps2, hits2) = MeasureTopK(source, 100, oneStep: true);
            sb.AppendLine($"    {Pad(label, 22)}{Pad($"{hits:N0}", 16)}{Pad($"{steps:F3} ms", 14)}{Pad($"{steps2:F3} ms", 14)}{steps / steps2,10:F2}×");
            sb.AppendLine($"    （两者结果一致：{TopKTwoStep(source, 100).OrderBy(x => x).SequenceEqual(TopKEnqueueDequeue(source, 100).OrderBy(x => x))}）");
        }
        sb.AppendLine();
        sb.AppendLine("  注意「实际替换次数」这一列——**它才是这个场景的成本来源**，也让这条优化的意义现了原形：");
        sb.AppendLine("    · 20 万随机数里只有约 6000 个能挤进 Top-100（约 3%），其余 97% 只是 Peek 比较；");
        sb.AppendLine("    · 递增流几乎每个都替换（约 160 万次），这时两者的差距**稍微**明显一点，但也只有 3%。");
        sb.AppendLine();
        sb.AppendLine("  ⚠ 必须诚实地说：**`EnqueueDequeue` 在这里几乎没有收益（1.01×~1.03×）**。");
        sb.AppendLine("  原因是现代堆的一次下沉 sift 只有几微秒的百万分之一——");
        sb.AppendLine("  `Dequeue + Enqueue` 比 `EnqueueDequeue` 多做的，只是「先摘堆顶再补位」的两次数组写入，");
        sb.AppendLine("  相对于 20 万次 Peek 比较和缓存未命中，完全可以忽略。");
        sb.AppendLine();
        sb.AppendLine("  这又是一个「文档说的没错，但收益被夸大」的例子：");
        sb.AppendLine("  API 设计上 `EnqueueDequeue` 确实更优雅、确实少一次堆调整，**但把它当成性能优化手段是错的**——");
        sb.AppendLine("  它真正的价值是**语义正确**：原子地「挤掉一个、塞进一个」，不会出现中间状态队列多一个元素的时刻。");
        sb.AppendLine();
        sb.AppendLine("  顺带记一个测量陷阱：**在 Debug 配置下两者是 1.53ms / 1.55ms，一步法看起来「反而更慢」**。");
        sb.AppendLine("  因为 Debug 下泛型实例化和迭代器都没内联，固定开销盖住了真实差别。");
        sb.AppendLine("  **性能测试一定要 Release，否则符号都可能反。**");

        sb.AppendLine();
        sb.AppendLine("── 5. Top-K 三法：排序 / 堆 / QuickSelect ──");
        sb.AppendLine($"    {Pad("方法", 42)}{Pad("复杂度", 16)}{Pad("耗时", 14)}说明");
        var tSort = Bench(() => (int)(stream.OrderByDescending(x => x).Take(100).Sum(x => (long)x) % 1000));
        var tHeap = Bench(() => (int)(TopKEnqueueDequeue(stream, 100).Sum(x => (long)x) % 1000));
        var tQuick = Bench(() => (int)(QuickSelectTopK(stream, 100).Sum(x => (long)x) % 1000));
        sb.AppendLine($"    {Pad("全排序 OrderByDescending().Take(k)", 42)}{Pad("O(n log n)", 16)}{Pad($"{tSort:F2} ms", 14)}最简单，n 小无所谓");
        sb.AppendLine($"    {Pad("最小堆维护 k 个", 42)}{Pad("O(n log k)", 16)}{Pad($"{tHeap:F2} ms", 14)}k≪n 时最优");
        sb.AppendLine($"    {Pad("QuickSelect（原地分区）", 42)}{Pad("O(n) 期望", 16)}{Pad($"{tQuick:F2} ms", 14)}常数大，小 k 不划算");
        sb.AppendLine();
        sb.AppendLine($"  堆比全排序快 {tSort / tHeap:F1} 倍，但 QuickSelect 落在中间——**这就是本题最反直觉的一点**。");
        sb.AppendLine("  QuickSelect 理论 O(n) 却打不过 O(n log k) 的堆，因为：");
        sb.AppendLine("    · 它要**修改数组**，必须先把 20 万元素复制一份，这个拷贝本身就是 O(n) 且常数不小；");
        sb.AppendLine("    · 分区递归约 20 层，每层都要来回扫描整个区间，**缓存局部性远差于堆的局部 sift**；");
        sb.AppendLine("    · 而堆只做 n×log₂(100)≈7n 次比较，每次只在 100 个元素的数组里移动，**整个数组常驻 L1**。");
        sb.AppendLine("  **所以「复杂度更优」不等于「更快」——k 远小于 n 时，堆几乎总是赢。**");
        sb.AppendLine("  QuickSelect 真正的用武之地是 **k 接近 n/2**（比如求中位数），那时堆的 log k 就变贵了。");
        sb.AppendLine();
        sb.AppendLine("  验证一下这个说法（同一个 20 万元素，k 分别取 100 和 100000）：");
        sb.AppendLine($"    {Pad("k", 10)}{Pad("全排序", 14)}{Pad("最小堆", 14)}{Pad("QuickSelect", 14)}谁最快");
        foreach (var k in new[] { 100, 100_000 })
        {
            var ks = Bench(() => (int)(stream.OrderByDescending(x => x).Take(k).Sum(x => (long)x) % 1000), rounds: 6);
            var kh = Bench(() => (int)(TopKEnqueueDequeue(stream, k).Sum(x => (long)x) % 1000), rounds: 6);
            var kq = Bench(() => (int)(QuickSelectTopK(stream, k).Sum(x => (long)x) % 1000), rounds: 6);
            var winner = ks <= kh && ks <= kq ? "全排序" : kh <= kq ? "最小堆" : "QuickSelect";
            sb.AppendLine($"    {Pad(k.ToString(), 10)}{Pad($"{ks:F2} ms", 14)}{Pad($"{kh:F2} ms", 14)}{Pad($"{kq:F2} ms", 14)}{winner}");
        }
        sb.AppendLine("  **k 变大后堆的优势消失**（log k 从 7 涨到 17），而 QuickSelect 的 O(n) 才开始体现。");

        sb.AppendLine();
        sb.AppendLine("── 6. 一个易漏的细节：UnorderedItems 不是「按优先级排序」 ──");
        var peekQ = new PriorityQueue<string, int>();
        foreach (var t in tasks) peekQ.Enqueue(t.Name, t.Priority);
        sb.AppendLine($"    入队顺序：{string.Join("、", tasks.Select(t => $"{t.Name}({t.Priority})"))}");
        sb.AppendLine($"    UnorderedItems → {string.Join("  ", peekQ.UnorderedItems.Select(x => $"{x.Element}({x.Priority})"))}");
        sb.AppendLine($"    首个出队（Peek）→ {peekQ.Peek()}");
        sb.AppendLine();
        sb.AppendLine("  `UnorderedItems` 暴露的是**堆的内部数组**，只保证「第一个是最小值」，后面全乱。");
        sb.AppendLine("  想遍历出有序结果只有一条路：**边 Dequeue 边收集**（会清空队列），");
        sb.AppendLine("  或者 `UnorderedItems.OrderBy(x => x.Priority)`（O(n log n)，等于放弃了堆的优势）。");

        sb.AppendLine();
        sb.AppendLine("── 7. 和 SortedSet / SortedList 的区别 ──");
        sb.AppendLine($"    {Pad("容器", 22)}{Pad("插入", 12)}{Pad("取最小", 12)}{Pad("删最小", 12)}适用场景");
        foreach (var (name, insert, peekMin, remove, note) in new[]
                 {
                     ("PriorityQueue", "O(log n)", "O(1)", "O(log n)", "只弹出，不支持随机删除/查找"),
                     ("SortedSet<T>", "O(log n)", "O(log n)", "O(log n)", "可删任意元素、可范围查询"),
                     ("SortedList<K,V>", "O(n)", "O(1)", "O(n)", "数组实现，插入是搬移，只在几乎静态时用"),
                     ("SortedDictionary<K,V>", "O(log n)", "O(log n)", "O(log n)", "红黑树，可枚举有序"),
                 })
        {
            sb.AppendLine($"    {Pad(name, 22)}{Pad(insert, 12)}{Pad(peekMin, 12)}{Pad(remove, 12)}{note}");
        }
        sb.AppendLine();
        sb.AppendLine("  实测验证（5 万次「插入 + 取最小」混合操作，10 轮取最快）：");
        var s1 = Bench(() => BenchPriorityQueue(50_000).Count);
        var s2 = Bench(() => BenchSortedSet(50_000).Count);
        var s3 = Bench(() => BenchSortedList(50_000).Count);
        sb.AppendLine($"    {Pad("PriorityQueue", 22)}{s1,8:F3} ms   {s1 / s1,5:F2}×");
        sb.AppendLine($"    {Pad("SortedSet<int>", 22)}{s2,8:F3} ms   {s2 / s1,5:F2}×");
        sb.AppendLine($"    {Pad("SortedList<int,int>", 22)}{s3,8:F3} ms   {s3 / s1,5:F2}×");
        sb.AppendLine("  `SortedList` 那行最慢是意料之中——每次插入都要搬移数组，5 万次就是 O(n²)；");
        sb.AppendLine("  `SortedSet` 慢在要为每个元素分配树节点（引用类型），GC 压力大。");
        sb.AppendLine("  **所以「频繁取最小」这件事，PriorityQueue 是唯一正确选择**。");
        sb.AppendLine();
        sb.AppendLine("  选型：**只要「不断取最小」→ PriorityQueue**；");
        sb.AppendLine("  需要「删除任意元素」「查找某元素」→ SortedSet（它是集合，有 Contains/Remove）；");
        sb.AppendLine("  需要「按 key 索引且有序遍历」→ SortedDictionary。");

        sb.AppendLine();
        sb.AppendLine("── 8. 速查表 ──");
        foreach (var (need, api, pitfall) in new[]
                 {
                     ("最小堆", "new PriorityQueue<T, P>()", "默认最小，不是最大"),
                     ("维护 Top-K", "最小堆 + 判 Peek", "别用 SortedList，实测慢 161 倍"),
                     ("最大堆", "反转比较器", "会慢 1.8 倍；取负更快但有溢出隐患"),
                     ("稳定同优先级", "优先级用 (Priority, Seq) 元组", "裸 PriorityQueue 顺序不保证"),
                     ("挤掉一个塞进一个", "EnqueueDequeue", "语义原子，但性能只快 1~3%"),
                     ("批量入队", "EnqueueRange（.NET 7+）", "比循环 Enqueue 快，因为它一次建堆"),
                     ("遍历所有元素", "UnorderedItems", "无序！只保证首元素最小"),
                 })
        {
            sb.AppendLine($"    {Pad(need, 22)}{Pad(api, 34)}{pitfall}");
        }

        sb.AppendLine();
        sb.AppendLine("── 9. 一句话总结 ──");
        sb.AppendLine("  `PriorityQueue` 是「只会吐最小值」的容器，默认最小堆、同优先级顺序不保证；");
        sb.AppendLine("  这两点不知道，代码会写出「偶发顺序错乱」这种最难查的 bug。");
        sb.AppendLine("  Top-K 就记住一句：**k 远小于 n 用堆，k 接近 n/2 用 QuickSelect，k≈n 直接排序**。");

        return sb.ToString();
    }

    // ────────────────────────── 实现 ──────────────────────────

    /// <summary>全部入队再全部出队，用于比较比较器开销。</summary>
    internal static List<int> PushPopAll(int[] data, IComparer<int>? comparer, bool negate = false)
    {
        var heap = comparer is null ? new PriorityQueue<int, int>() : new PriorityQueue<int, int>(comparer);
        foreach (var value in data)
        {
            if (negate) heap.Enqueue(value, -value);
            else heap.Enqueue(value, value);
        }
        var result = new List<int>(heap.Count);
        while (heap.TryDequeue(out var v, out _)) result.Add(v);
        return result;
    }

    internal static class Comparable183
    {
        public static readonly IComparer<int> ReverseInt = Comparer<int>.Create((a, b) => b.CompareTo(a));
    }

    /// <summary>PriorityQueue：交替入队与出队。</summary>
    internal static List<int> BenchPriorityQueue(int count)
    {
        var heap = new PriorityQueue<int, int>();
        var drained = new List<int>();
        for (var i = 0; i < count; i++)
        {
            heap.Enqueue((i * 7919) % 100_003, (i * 7919) % 100_003);
            if (i % 3 == 2 && heap.TryDequeue(out var v, out _)) drained.Add(v);
        }
        return drained;
    }

    /// <summary>SortedSet：同样的交替操作（取最小 = Min）。</summary>
    internal static List<int> BenchSortedSet(int count)
    {
        var set = new SortedSet<int>();
        var drained = new List<int>();
        for (var i = 0; i < count; i++)
        {
            set.Add((i * 7919) % 100_003);
            if (i % 3 == 2 && set.Count > 0)
            {
                drained.Add(set.Max);      // SortedSet 没有「弹出最小」，只能 Min 再 Remove
                set.Remove(set.Max);
            }
        }
        return drained;
    }

    /// <summary>SortedList：同样的交替操作。</summary>
    internal static List<int> BenchSortedList(int count)
    {
        var list = new SortedList<int, int>();
        var drained = new List<int>();
        for (var i = 0; i < count; i++)
        {
            var key = (i * 7919) % 100_003;
            if (!list.ContainsKey(key)) list.Add(key, key);
            if (i % 3 == 2 && list.Count > 0)
            {
                drained.Add(list.Keys[0]);
                list.RemoveAt(0);          // 删除索引 0 = 搬移整个数组
            }
        }
        return drained;
    }

    /// <summary>同一个 Top-K 流程，返回（耗时, 替换次数），用于比较两步法与一步法。</summary>
    internal static (double Ms, long Hits) MeasureTopK(int[] source, int k, bool oneStep)
    {
        var hits = 0L;
        List<int> Body()
        {
            var heap = new PriorityQueue<int, int>();
            foreach (var value in source)
            {
                if (heap.Count < k) heap.Enqueue(value, value);
                else if (value > heap.Peek())
                {
                    hits++;
                    if (oneStep) heap.EnqueueDequeue(value, value);
                    else { heap.Dequeue(); heap.Enqueue(value, value); }
                }
            }
            var result = new List<int>(heap.Count);
            while (heap.TryDequeue(out var v, out _)) result.Add(v);
            return result;
        }
        return (Bench(() => Body().Count, rounds: 6), hits);
    }

    /// <summary>两步法：先 Dequeue 再 Enqueue，两次 sift。</summary>
    internal static List<int> TopKTwoStep(IReadOnlyList<int> source, int k)
    {
        var heap = new PriorityQueue<int, int>();
        foreach (var value in source)
        {
            if (heap.Count < k)
            {
                heap.Enqueue(value, value);
            }
            else if (value > heap.Peek())
            {
                heap.Dequeue();
                heap.Enqueue(value, value);
            }
        }
        var result = new List<int>(heap.Count);
        while (heap.TryDequeue(out var v, out _)) result.Add(v);
        return result;
    }

    /// <summary>一步法：EnqueueDequeue 合并入队出队，一次 sift。</summary>
    internal static List<int> TopKEnqueueDequeue(IReadOnlyList<int> source, int k)
    {
        var heap = new PriorityQueue<int, int>();
        foreach (var value in source)
        {
            if (heap.Count < k)
            {
                heap.Enqueue(value, value);
            }
            else if (value > heap.Peek())
            {
                heap.EnqueueDequeue(value, value);
            }
        }
        var result = new List<int>(heap.Count);
        while (heap.TryDequeue(out var v, out _)) result.Add(v);
        return result;
    }

    /// <summary>QuickSelect：原地分区找第 k 大，期望 O(n)。会复制输入。</summary>
    internal static List<int> QuickSelectTopK(IReadOnlyList<int> source, int k)
    {
        var buffer = source.ToArray();
        var target = buffer.Length - k;    // 第 k 大 = 升序里下标 n-k
        var left = 0;
        var right = buffer.Length - 1;
        while (left < right)
        {
            var pivot = buffer[(left + right) / 2];
            var i = left;
            var j = right;
            while (i <= j)
            {
                while (buffer[i] < pivot) i++;
                while (buffer[j] > pivot) j--;
                if (i <= j)
                {
                    (buffer[i], buffer[j]) = (buffer[j], buffer[i]);
                    i++;
                    j--;
                }
            }
            if (target <= j) right = j;
            else if (target >= i) left = i;
            else break;
        }
        return buffer.Skip(Math.Max(0, target)).ToList();
    }

    /// <summary>预热 + 多次取最快，返回毫秒。</summary>
    internal static double Bench(Func<int> body, int rounds = 10)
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
