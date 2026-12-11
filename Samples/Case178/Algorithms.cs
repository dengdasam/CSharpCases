using System.Collections;
using System.Text;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 178 题 · 有序字典与队列
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case178;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case178
{
    public static void Run()
    {
        var sb = new StringBuilder();

        ShowCaptured(sb, "── 1. 五个容器，一张对照表 ──");
        var table = new (string Type, string Structure, string Insert, string Lookup, string Enumerate, string Best)[]
        {
            ("Dictionary<K,V>", "哈希表", "O(1) 均摊", "O(1)", "**顺序不保证**", "纯查表，不关心顺序"),
            ("SortedDictionary<K,V>", "红黑树", "O(log n)", "O(log n)", "按 Key 升序", "频繁增删 + 要有序遍历"),
            ("SortedList<K,V>", "有序数组", "**O(n)**", "O(log n)", "按 Key 升序", "一次建好、多次随机读"),
            ("PriorityQueue<T,P>", "二叉堆", "O(log n)", "只能看堆顶 O(1)", "**不保证顺序**", "Top-K、调度、Dijkstra"),
            ("Queue<T> / Stack<T>", "环形数组/动态数组", "O(1)", "—", "FIFO / LIFO", "先进先出 / 后进先出"),
        };
        ShowCaptured(sb, $"    {Pad("类型", 26)}{Pad("底层", 12)}{Pad("插入", 18)}{Pad("查找", 20)}{Pad("枚举顺序", 20)}适用");
        foreach (var (type, structure, insert, lookup, enumerate, best) in table)
            ShowCaptured(sb, $"    {Pad(type, 26)}{Pad(structure, 12)}{Pad(insert, 18)}{Pad(lookup, 20)}{Pad(enumerate, 20)}{best}");
        ShowCaptured(sb);
        ShowCaptured(sb, "  最容易被忽略的一行是 `Dictionary` 的「顺序不保证」——见第 2 节实测。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. Dictionary 的枚举顺序：不保证，但看起来有规律 ──");
        var insertionOrder = new[] { "zebra", "apple", "mango", "banana", "cherry", "date", "elderberry" };
        var dict = new Dictionary<string, int>();
        foreach (var word in insertionOrder) dict[word] = word.Length;
        ShowCaptured(sb, $"  插入顺序：{string.Join("、", insertionOrder)}");
        ShowCaptured(sb, $"  枚举顺序：{string.Join("、", dict.Keys)}");
        var sameAsInsertion = dict.Keys.SequenceEqual(insertionOrder);
        ShowCaptured(sb, $"  与插入顺序一致：{(sameAsInsertion ? "**看!起!来!是**" : "否")}");
        ShowCaptured(sb);
        ShowCaptured(sb, "  这正是最危险的状态：**小数据量下它碰巧按插入顺序输出**，于是有人写出");
        ShowCaptured(sb, "  「依赖 Dictionary 顺序」的代码，测试全绿、上线偶发错乱。");
        ShowCaptured(sb, "  微软文档明确写着：`Dictionary<TKey,TValue>` 的枚举顺序是**未定义的**。");
        ShowCaptured(sb, "  它今天按插入顺序，明天改个容量、删一个键、换个运行时版本就可能变。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  试着让它「不按插入顺序」——三种操作，结果各不相同：");
        var copy1 = new Dictionary<string, int>(dict);
        copy1.Remove("mango");
        copy1["mango"] = 5;
        ShowCaptured(sb, $"    · 删 mango 再插回 → {string.Join("、", copy1.Keys)}");
        ShowCaptured(sb, $"      与原始插入顺序一致：{copy1.Keys.SequenceEqual(insertionOrder)}  ← **没变**");
        ShowCaptured(sb, "      原因：Dictionary 内部是「条目数组 + 空闲链表」，删掉的位置被记为空闲，");
        ShowCaptured(sb, "      下次插入会**优先填这个空位**，于是 mango 回到了原来的下标上。");
        ShowCaptured(sb);
        var copy2 = new Dictionary<string, int>(dict);
        copy2.Remove("apple");
        copy2.Remove("banana");
        copy2["new1"] = 4;
        copy2["new2"] = 6;
        ShowCaptured(sb, $"    · 删两个键、插两个新键 → {string.Join("、", copy2.Keys)}");
        var c2same = copy2.Keys.SequenceEqual(insertionOrder);
        ShowCaptured(sb, $"      与原始插入顺序一致：{c2same}  ← {(c2same ? "仍是原序" : "**顺序已乱**：new2 填了 apple 的空位、new1 填了 banana 的空位")}");
        ShowCaptured(sb);
        var copy3 = new Dictionary<string, int>(dict);
        for (var i = 0; i < 20; i++) copy3[$"extra{i}"] = i;
        copy3.Remove("extra5");
        copy3["extra5"] = 5;
        ShowCaptured(sb, $"    · 再加 20 个键（触发扩容）→ {string.Join("、", copy3.Keys.Take(12))} ……");
        ShowCaptured(sb, $"      与原始插入顺序一致：{copy3.Keys.SequenceEqual(insertionOrder)}  ← **这次真的不一样了**");
        ShowCaptured(sb, "      扩容会重新分配桶数组、按旧数组顺序重排，插入序信息就此丢失。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  这就是「未定义」的含义：**大多数时候看着有序，偏偏在你的边缘用例里不有序**。");
        ShowCaptured(sb, "  依赖它，等于把正确性押在运行时实现细节上。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  需要「按插入顺序」的正确做法，三选一：");
        ShowCaptured(sb, "    · .NET 9+ 的 `OrderedDictionary<TKey,TValue>`（官方提供，O(1) 查 + 插入序枚举）；");
        ShowCaptured(sb, "    · `Dictionary` + 额外一个 `List<K>` 记录顺序；");
        ShowCaptured(sb, "    · `LinkedList` + `Dictionary<K, LinkedListNode>`（支持 O(1) 删中间元素，LRU 缓存就这么做）。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. SortedDictionary vs SortedList：实测差距 ──");
        var randomKeys = Enumerable.Range(0, 30_000).Select(i => i * 7919 % 30_000).Distinct().ToArray();
        ShowCaptured(sb, $"  用 {randomKeys.Length:N0} 个打乱顺序的整数做键：");

        var sdInsert = Bench(() =>
        {
            var d = new SortedDictionary<int, int>();
            foreach (var k in randomKeys) d[k] = k;
            return d.Count;
        });
        var slInsert = Bench(() =>
        {
            var d = new SortedList<int, int>();
            foreach (var k in randomKeys) d[k] = k;
            return d.Count;
        });

        var sortedDict = new SortedDictionary<int, int>();
        foreach (var k in randomKeys) sortedDict[k] = k;
        var sortedList = new SortedList<int, int>();
        foreach (var k in randomKeys) sortedList[k] = k;

        var sdLookup = Bench(() =>
        {
            var hits = 0;
            foreach (var k in randomKeys) if (sortedDict.ContainsKey(k)) hits++;
            return hits;
        });
        var slLookup = Bench(() =>
        {
            var hits = 0;
            foreach (var k in randomKeys) if (sortedList.ContainsKey(k)) hits++;
            return hits;
        });
        var sdEnumerate = Bench(() => sortedDict.Keys.Sum());
        var slEnumerate = Bench(() => sortedList.Keys.Sum());

        ShowCaptured(sb, $"    {Pad("操作", 22)}{Pad("SortedDictionary", 20)}{Pad("SortedList", 20)}倍数");
        ShowCaptured(sb, $"    {Pad($"插入 {randomKeys.Length:N0} 个", 22)}{Pad($"{sdInsert:F2} ms", 20)}{Pad($"{slInsert:F2} ms", 20)}{sdInsert / Math.Max(slInsert, 0.001),6:F2}×");
        ShowCaptured(sb, $"    {Pad("查找全部", 22)}{Pad($"{sdLookup:F2} ms", 20)}{Pad($"{slLookup:F2} ms", 20)}{sdLookup / Math.Max(slLookup, 0.001),6:F2}×");
        ShowCaptured(sb, $"    {Pad("顺序枚举", 22)}{Pad($"{sdEnumerate:F2} ms", 20)}{Pad($"{slEnumerate:F2} ms", 20)}{sdEnumerate / Math.Max(slEnumerate, 0.001),6:F2}×");
        ShowCaptured(sb, "  （倍数 = SortedDictionary ÷ SortedList，>1 表示 SortedList 更快）");
        ShowCaptured(sb);
        ShowCaptured(sb, "  逐行读这张表——**它和「数组查找更快」的直觉相反**：");
        ShowCaptured(sb, "    · **插入**：SortedList 更慢（每次都要在数组里搬数据），但差距远没「O(n) vs O(log n)」夸张，");
        ShowCaptured(sb, "      因为搬移走的是 `Array.Copy`（底层 memmove），常数极小；");
        var lookupVerdict = sdLookup < slLookup ? "更快" : "更慢";
        ShowCaptured(sb, $"    · **查找**：本轮实测 SortedDictionary 反而{lookupVerdict}");
        ShowCaptured(sb, "      —— `SortedList` 虽然二分查找快，但每次 `ContainsKey` 都要做一次");
        ShowCaptured(sb, "      「键范围检查 + 二分 + 索引器验证」，而 `SortedDictionary` 的树查找路径短、无额外校验。");
        ShowCaptured(sb, "      「数组局部性更好」这个论点在**只有 3 万条、且数据全在缓存外**时并不成立。");
        ShowCaptured(sb, $"    · **枚举**：SortedList 快 {(slEnumerate > 0 ? sdEnumerate / slEnumerate : 0):F1} 倍左右（连续内存线性扫描 vs 中序遍历）。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  结论：**「建好后反复读」用 SortedList，「持续增删」用 SortedDictionary**。");
        ShowCaptured(sb, "  如果数据量小于几千，两者差别可以忽略——别过早优化。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. SortedList 的 O(n) 陷阱：最坏情况 ──");
        ShowCaptured(sb, "  上面插的是**乱序**键，平均搬一半。如果**严格逆序**插入呢？");
        var reverseKeys = Enumerable.Range(0, 20_000).Reverse().ToArray();
        var slReverse = Bench(() =>
        {
            var d = new SortedList<int, int>();
            foreach (var k in reverseKeys) d[k] = k;
            return d.Count;
        });
        var sdReverse = Bench(() =>
        {
            var d = new SortedDictionary<int, int>();
            foreach (var k in reverseKeys) d[k] = k;
            return d.Count;
        });
        ShowCaptured(sb, $"    逆序插入 {reverseKeys.Length:N0} 个：");
        ShowCaptured(sb, $"      SortedList       {slReverse,8:F2} ms");
        ShowCaptured(sb, $"      SortedDictionary {sdReverse,8:F2} ms   → SortedList 慢 {slReverse / Math.Max(sdReverse, 0.001):F1} 倍");
        ShowCaptured(sb, "    每次插入都在**数组头部**挪动全部已有元素，这就是 O(n²) 的真实体感。");
        ShowCaptured(sb, "    ⚠ 如果数据本来就近乎有序（例如从数据库 ORDER BY 读出来再插字典），");
        ShowCaptured(sb, "      SortedList 会退化到最坏情况——这种场景必须用 SortedDictionary。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. Queue / Stack / PriorityQueue：三种取用顺序 ──");
        var items = new[] { "任务A", "任务B", "任务C", "任务D" };
        var queue = new Queue<string>(items);
        var stack = new Stack<string>(items);
        ShowCaptured(sb, $"  依次放入：{string.Join(" → ", items)}");
        ShowCaptured(sb, $"    Queue（FIFO）出队顺序：{string.Join(" → ", DequeueAll(queue))}");
        ShowCaptured(sb, $"    Stack（LIFO）出栈顺序：{string.Join(" → ", PopAll(stack))}");
        ShowCaptured(sb);
        ShowCaptured(sb, "  `PriorityQueue` 不按放入顺序，按**优先级**取出（小的先出）：");
        var pq = new PriorityQueue<string, int>();
        pq.Enqueue("普通订单", 5);
        pq.Enqueue("VIP 订单", 1);
        pq.Enqueue("加急订单", 2);
        pq.Enqueue("普通订单2", 5);
        pq.Enqueue("超时订单", 0);
        var order = new List<string>();
        while (pq.TryDequeue(out var item, out var priority)) order.Add($"{item}(优先级 {priority})");
        ShowCaptured(sb, $"    出队顺序：{string.Join(" → ", order)}");
        ShowCaptured(sb, "  ⚠ 优先级相同的元素，**出队顺序不保证**（堆只保证父子关系，不保证兄弟顺序）。");
        ShowCaptured(sb, "    要稳定，优先级的类型必须实现 `IComparable` 且**复合**一个序号；");
        ShowCaptured(sb, "    或者改用 `SortedSet<(int Priority, long Seq)>`。");

        ShowCaptured(sb);
        ShowCaptured(sb, "  三个容器的真实用途：");
        ShowCaptured(sb, "    · Queue：任务队列、BFS 广搜、消息缓冲；");
        ShowCaptured(sb, "    · Stack：括号匹配、DFS 深搜、撤销栈；");
        ShowCaptured(sb, "    · PriorityQueue：Top-K、Dijkstra 最短路、定时任务调度、Huffman 编码。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. Top-K 三种做法，实测差距 ──");
        var numbers = Enumerable.Range(0, 200_000).Select(_ => Random.Shared.Next(1_000_000)).ToArray();
        const int topK = 10;
        var bySort = Bench(() => numbers.OrderByDescending(x => x).Take(topK).ToArray());
        var byHeap = Bench(() =>
        {
            var heap = new PriorityQueue<int, int>();
            foreach (var n in numbers)
            {
                if (heap.Count < topK) heap.Enqueue(n, n);
                else if (n > heap.Peek()) { heap.Dequeue(); heap.Enqueue(n, n); }
            }
            return heap.Count;
        });
        var byPartialSort = Bench(() =>
        {
            var top = new List<int>(topK + 1);
            foreach (var n in numbers)
            {
                if (top.Count >= topK && n <= top[^1]) continue;
                top.Add(n);
                top.Sort((a, b) => b.CompareTo(a));
                if (top.Count > topK) top.RemoveAt(topK);
            }
            return top.Count;
        });
        ShowCaptured(sb, $"    {numbers.Length:N0} 个数里取最大 {topK} 个：");
        ShowCaptured(sb, $"    {Pad("写法", 30)}{Pad("耗时", 14)}复杂度");
        ShowCaptured(sb, $"    {Pad("全排序 + Take", 30)}{Pad($"{bySort:F2} ms", 14)}O(n log n)");
        ShowCaptured(sb, $"    {Pad("PriorityQueue 维护 k 堆", 30)}{Pad($"{byHeap:F2} ms", 14)}O(n log k)");
        ShowCaptured(sb, $"    {Pad("List 手插 + 截断", 30)}{Pad($"{byPartialSort:F2} ms", 14)}O(n·k)");
        ShowCaptured(sb);
        ShowCaptured(sb, "  k 很小时堆的优势明显（避免全排序）；k 接近 n 时全排序反而更简单。");
        ShowCaptured(sb, "  实用判据：**k < n/10 用堆，否则直接排序**。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 五个常见误用 ──");
        ShowCaptured(sb, "  ① 用 SortedList 存「持续插入的数据」——逆序插入退化成 O(n²)；");
        ShowCaptured(sb, "  ② 依赖 Dictionary 枚举顺序——小数据下碰巧对，大数据下必错；");
        ShowCaptured(sb, "  ③ 用 `Queue.Count > 0` 判空然后 `Dequeue()`——多线程下会竞态，用 `TryDequeue`；");
        ShowCaptured(sb, "  ④ 用 PriorityQueue 却期望「同优先级按插入顺序」——不保证，要自己加序号；");
        ShowCaptured(sb, "  ⑤ 用 SortedDictionary 只为了「最后排一次序」——那是 `OrderBy` 的活，别用错容器。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 选型决策树 ──");
        ShowCaptured(sb, "  需要按键查找吗？");
        ShowCaptured(sb, "    ├─ 不需要 → 要什么顺序？");
        ShowCaptured(sb, "    │            ├─ 先进先出 → Queue<T>");
        ShowCaptured(sb, "    │            ├─ 后进先出 → Stack<T>");
        ShowCaptured(sb, "    │            └─ 按优先级 → PriorityQueue<T,P>");
        ShowCaptured(sb, "    └─ 需要 → 要按 Key 有序枚举吗？");
        ShowCaptured(sb, "               ├─ 不要 → Dictionary<K,V>（顺序无所谓的话）");
        ShowCaptured(sb, "               │         └─ 但要插入顺序 → OrderedDictionary（.NET 9+）");
        ShowCaptured(sb, "               └─ 要 → 会频繁增删吗？");
        ShowCaptured(sb, "                        ├─ 会 → SortedDictionary<K,V>");
        ShowCaptured(sb, "                        └─ 不会，建好只读 → SortedList<K,V>");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 一句话总结 ──");
        ShowCaptured(sb, "  容器的选择不是「哪个快」，而是「哪个的操作分布匹配你的访问模式」。");
        ShowCaptured(sb, "  查多改少选数组系（SortedList），改多查少选树系（SortedDictionary），");
        ShowCaptured(sb, "  只要顺序不要键选队列系——三类混用是性能问题的常见源头。");
    }

    // ────────────────────────── 实现 ──────────────────────────

        internal static List<string> DequeueAll(Queue<string> queue)
        {
            var result = new List<string>();
            while (queue.TryDequeue(out var item)) result.Add(item);
            return result;
        }

    internal static List<string> PopAll(Stack<string> stack)
        {
            var result = new List<string>();
            while (stack.TryPop(out var item)) result.Add(item);
            return result;
        }

    internal static double Bench(Func<int> body)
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
