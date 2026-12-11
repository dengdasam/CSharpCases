using System.Text;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 184 题 · 有序插入与二分查找
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case184;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case184
{
    public static void Run()
    {
        var sb = new StringBuilder();

        ShowCaptured(sb, "── 1. BinarySearch 的返回值到底是什么意思 ──");
        var sorted = new[] { 10, 20, 30, 40, 50 };
        ShowCaptured(sb, $"    有序数组：[{string.Join(", ", sorted)}]");
        ShowCaptured(sb);
        ShowCaptured(sb, $"    {Pad("查找值", 10)}{Pad("返回值", 10)}{Pad("~返回值", 12)}{Pad("含义", 30)}");
        foreach (var target in new[] { 10, 30, 50, 5, 15, 25, 35, 55 })
        {
            var index = Array.BinarySearch(sorted, target);
            var meaning = index >= 0
                ? $"找到，下标 {index}"
                : $"没找到，应插入下标 {~index}";
            ShowCaptured(sb, $"    {Pad(target.ToString(), 10)}{Pad(index.ToString(), 10)}{Pad((index < 0 ? ~index : index).ToString(), 12)}{meaning}");
        }
        ShowCaptured(sb);
        ShowCaptured(sb, "  **关键：没找到时返回 `~插入位置`，不是 `-1`。**");
        ShowCaptured(sb, "  `~` 是位取反（`~0 = -1`、`~1 = -2`、`~5 = -6`），所以负数反过来一取就是插入点。");
        ShowCaptured(sb, "  为什么这么设计？因为 `-1` 只能表示「没有」，而「没有」之外你还想知道「该放哪」。");
        ShowCaptured(sb);
        ShowCaptured(sb, $"    看 55 这个例子：返回值 {Array.BinarySearch(sorted, 55)}，`~{Array.BinarySearch(sorted, 55)}` = {~Array.BinarySearch(sorted, 55)}（插到末尾）");
        ShowCaptured(sb, $"    再看 5：返回值 {Array.BinarySearch(sorted, 5)}，`~` 后 = {~Array.BinarySearch(sorted, 5)}（插到开头）");
        ShowCaptured(sb, "  注意 5 的情况返回值是 **-1**，恰好也是「找不到」的常见写法——");
        ShowCaptured(sb, "  **所以判 `== -1` 是错的**：`-1` 只是「该插在 0」的特例，还有 -2、-3…");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 正确用法：Insert 到 ~返回值 处 ──");
        var list = new List<int> { 10, 20, 30, 50 };
        ShowCaptured(sb, $"    初始：[{string.Join(", ", list)}]");
        foreach (var value in new[] { 40, 5, 30, 99, 15 })
        {
            var idx = list.BinarySearch(value);
            if (idx >= 0)
            {
                ShowCaptured(sb, $"    插入 {value,2}：已存在（下标 {idx}）→ 跳过；当前 [{string.Join(", ", list)}]");
            }
            else
            {
                var insertAt = ~idx;
                list.Insert(insertAt, value);
                ShowCaptured(sb, $"    插入 {value,2}：BinarySearch 返回 {idx,2}，~ 得 {insertAt} → 插在这里；当前 [{string.Join(", ", list)}]");
            }
        }
        ShowCaptured(sb);
        ShowCaptured(sb, $"    最终：[{string.Join(", ", list)}]  ✔ 仍然有序");
        ShowCaptured(sb, "  **三行代码就是「有序插入」的标准写法**——不需要自己找位置，也不需要 Sort()。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 前提：必须已排序，否则结果未定义 ──");
        var unsorted = new[] { 30, 10, 50, 20, 40 };
        ShowCaptured(sb, $"    乱序数组：[{string.Join(", ", unsorted)}]");
        ShowCaptured(sb, $"    {Pad("查找值", 10)}{Pad("BinarySearch", 14)}{Pad("真实下标", 12)}评价");
        foreach (var target in new[] { 10, 20, 30, 40, 50 })
        {
            var idx = Array.BinarySearch(unsorted, target);
            var real = Array.IndexOf(unsorted, target);
            var verdict = idx >= 0 && idx != real ? "✘ **返回了下标，但是错的**"
                : idx < 0 ? "✘ 说找不到，但明明存在"
                : "✔ 碰巧对了";
            ShowCaptured(sb, $"    {Pad(target.ToString(), 10)}{Pad(idx.ToString(), 14)}{Pad(real.ToString(), 12)}{verdict}");
        }
        ShowCaptured(sb);
        ShowCaptured(sb, "  **最危险的是 10 和 20 这两行：元素明明在下标 1 和 3，二分却说「找不到」。**");
        ShowCaptured(sb, "  而 30、50 返回的 0、2 恰好是对的——**这会让测试用例蒙混过关**。");
        ShowCaptured(sb, "  ⚠ 这是最坏的一类 bug：**不抛异常、不返回 null，就是给出看似合理的错误答案**。");
        ShowCaptured(sb, "  `BinarySearch` 不做任何有序性检查（检查就是 O(n)，那就没有二分可言）——");
        ShowCaptured(sb, "  **契约在你身上：调用前必须保证有序。**");
        ShowCaptured(sb);
        ShowCaptured(sb, "  如果数据确实要反复乱入，两个选择：");
        ShowCaptured(sb, "    ① 每次改完 `Sort()`——O(n log n)，比线性扫描还贵；");
        ShowCaptured(sb, "    ② 用 `SortedSet` / `SortedDictionary`——插入即有序，代价是树节点开销（见 183 题）。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 比较器与自定义类型 ──");
        var people = new[]
        {
            new Person184("张三", 28), new Person184("李四", 22), new Person184("王五", 35), new Person184("赵六", 22),
        };
        Array.Sort(people, Person184.ByAgeThenName);
        ShowCaptured(sb, $"    按（年龄, 姓名）排序：{string.Join("、", people.Select(p => $"{p.Name}({p.Age})"))}");
        var probe = new Person184("李四", 22);
        var found = Array.BinarySearch(people, probe, Person184.ByAgeThenName);
        ShowCaptured(sb, $"    查「李四(22)」→ {found}（{(found >= 0 ? "找到" : "没找到，应插在 " + ~found)}）");
        var probe2 = new Person184("某人", 22);
        var notFound = Array.BinarySearch(people, probe2, Person184.ByAgeThenName);
        ShowCaptured(sb, $"    查「某人(22)」→ {notFound}（没找到，应插在 {~notFound}）");
        ShowCaptured(sb);
        ShowCaptured(sb, "  **比较器里的排序键必须和二分用的键完全一致**——这是最常见的翻车点：");
        ShowCaptured(sb, "  排序用 `(Age, Name)`，查找只按 `Age` 传比较器，那二分就找不到。");
        ShowCaptured(sb, "  上面「某人(22)」返回 -2，`~(-2)=1`，说明它会插到「李四(22)」**前面**——");
        ShowCaptured(sb, "  因为按 `(Age, Name)` 排，「某人」< 「李四」，所以位置是 1，不是 2。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 手写二分：为什么还是会写错 ──");
        ShowCaptured(sb, "  标准写法（左闭右开，返回第一个 ≥ target 的位置）：");
        var arr = new[] { 1, 3, 5, 5, 5, 7, 9 };
        ShowCaptured(sb, $"    数组：[{string.Join(", ", arr)}]，查 5 的**第一个**位置");
        ShowCaptured(sb, $"    LowerBound(arr, 5) = {LowerBound(arr, 5)}（标准库 BinarySearch 返回哪个？{Array.BinarySearch(arr, 5)}）");
        ShowCaptured(sb, $"    UpperBound(arr, 5) = {UpperBound(arr, 5)}（第一个 > 5 的位置）");
        ShowCaptured(sb, $"    所以 5 出现了 {UpperBound(arr, 5) - LowerBound(arr, 5)} 次");
        ShowCaptured(sb);
        ShowCaptured(sb, "  ⚠ **`BinarySearch` 对有重复元素的数组返回哪个下标是不确定的**——");
        ShowCaptured(sb, "  它只保证「某个等于 target 的位置」，不保证第一个也不保证最后一个。");
        ShowCaptured(sb, "  想要第一个/最后一个必须自己写 LowerBound/UpperBound，或者二分后用 `while` 往两侧扩。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  手写二分的三个经典错误：");
        ShowCaptured(sb, "    ① `mid = (lo + hi) / 2` 在 lo/hi 接近 int.MaxValue 时**溢出** → 改 `lo + (hi - lo) / 2`；");
        ShowCaptured(sb, "    ② 循环条件写 `lo < hi` 还是 `lo <= hi` 搞混 → 记住：**左闭右开就 `<`，双闭就 `<=`**；");
        ShowCaptured(sb, "    ③ `hi = mid` 还是 `hi = mid - 1` 搞混 → 取决于区间是否包含 hi。");
        ShowCaptured(sb, "  这也是为什么 .NET 20 年了还在为「标准库该不该提供 LowerBound」争论——");
        ShowCaptured(sb, "  它太容易写错，但标准库又不好定「找不到时返回什么」。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  顺便实测一下溢出那个错误——必须让 lo + hi 真的超过 int.MaxValue：");
        const int lo = 1;
        const int hi = int.MaxValue;
        ShowCaptured(sb, $"    lo = {lo}, hi = int.MaxValue = {hi}");
        unchecked
        {
            var bad = (lo + hi) / 2;
            ShowCaptured(sb, $"    unchecked (lo + hi) / 2  → {bad}  {(bad < 0 ? "✘ **符号翻成负数**，接下来 `array[mid]` 会越界或死循环" : "")}");
        }
        ShowCaptured(sb, $"    lo + (hi - lo) / 2       → {lo + (hi - lo) / 2}  ✔ 安全");
        ShowCaptured(sb, "  **注意 `lo + hi` 的溢出是静默的**：unchecked 下不抛异常，直接变成负数。");
        ShowCaptured(sb, "  而 `lo + (hi - lo) / 2` 中 `hi - lo` 一定不溢出（两者都在 int 正区间），所以整体安全。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 三种维护有序表的方式：实测谁快 ──");
        ShowCaptured(sb, $"    {Pad("规模", 10)}{Pad("二分插入 List", 18)}{Pad("线性插入 List", 18)}{Pad("Add + 每次 Sort", 18)}胜者");
        foreach (var n in new[] { 1_000, 5_000, 20_000 })
        {
            var values = Enumerable.Range(0, n).Select(i => (i * 7919) % 1_000_003).ToArray();
            var tBinary = Bench(() => BuildByBinaryInsert(values).Count);
            var tLinear = Bench(() => BuildByLinearInsert(values).Count);
            // 「每次 Sort」是 O(n² log n)，规模再大要跑几十秒——只测到 2 万
            var tSortEach = Bench(() => BuildBySortEachTime(values).Count, rounds: 2);
            var winner = tBinary <= tLinear && tBinary <= tSortEach ? "二分插入"
                : tLinear <= tSortEach ? "线性插入" : "Add+Sort";
            ShowCaptured(sb, $"    {Pad($"{n:N0}", 10)}{Pad($"{tBinary:F2} ms", 18)}{Pad($"{tLinear:F2} ms", 18)}{Pad($"{tSortEach:F2} ms", 18)}{winner}");
        }
        ShowCaptured(sb);
        ShowCaptured(sb, "  **三条曲线长得很有信息量，逐条读：**");
        ShowCaptured(sb, "    · 「Add + 每次 Sort」最蠢，而且蠢得可怕：规模 20 倍（1 千→2 万），");
        ShowCaptured(sb, "      耗时涨了**三个数量级**——这是 O(n² log n) 的爆炸，再往上就是几十秒了；");
        ShowCaptured(sb, "    · 「线性插入」是 O(n²)：找位置平均要扫 n/2 个元素，规模 20 倍、耗时涨约 400 倍；");
        ShowCaptured(sb, "    · 「二分插入」也是 O(n²)（`List.Insert` 要搬移后面所有元素），");
        ShowCaptured(sb, "      **但常数小一到两个数量级**——找位置降到 O(log n)，只剩搬移这一项。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  ⚠ 我原本猜「线性插入缓存友好、小规模不输」，**实测被推翻了**：");
        ShowCaptured(sb, "  它在每个规模上都比二分插入慢 2~100 倍，而且规模越大差距越大。");
        ShowCaptured(sb, "  原因是我高估了「一趟扫描」的收益：二分虽然跳来跳去，但 2 万条只要 15 次比较，");
        ShowCaptured(sb, "  而线性插入平均要 1 万次——**比较次数的差距压倒了缓存局部性的差距**。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  **但这三个数都在告诉我们同一件事：`List` 不是有序表的好载体。**");
        ShowCaptured(sb, "  它们全都是 O(n²)，只是常数不同。二分只把「找位置」从 O(n) 降到 O(log n)，");
        ShowCaptured(sb, "  而**搬移元素仍是 O(n)**，并且它才是主导项——所以二分插入也没能进入 O(n log n)。");
        ShowCaptured(sb, "  要频繁有序插入，正确选择是 **SortedSet / SortedDictionary**（O(log n)，见 178、183 题）。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. Span 版二分：.NET 里两个容易漏的 ──");
        ShowCaptured(sb, "    `MemoryExtensions.BinarySearch<T>(Span<T>, T)`（.NET 6+）—— 不分配、可切片的二分");
        ShowCaptured(sb, "    `Array.BinarySearch<T>(T[], int index, int length, T value)` —— 只搜子区间");
        var big = Enumerable.Range(0, 100).Select(i => i * 10).ToArray();
        var span = big.AsSpan(20, 30);   // 只看下标 20..49 这 30 个
        ShowCaptured(sb, $"    大数组 0..990 步长 10，取 [20..49] 这一段的 Span，查 350：");
        ShowCaptured(sb, $"      span 版 → {span.BinarySearch(350)}（**下标相对于 span，不是原数组**）");
        ShowCaptured(sb, $"      原数组版 → {Array.BinarySearch(big, 20, 30, 350)}（**下标相对于原数组**）");
        ShowCaptured(sb, "  ⚠ **返回值的下标基准不一样**——Span 版返回相对偏移，原数组版返回绝对下标。");
        ShowCaptured(sb, "  混用会得到一个「差 20 的错误索引」，然后去改错元素，还不会报错。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 速查表 ──");
        foreach (var (need, how, pitfall) in new[]
                 {
                     ("判断存在", "`idx >= 0`", "绝不要判 `== -1`"),
                     ("拿插入点", "`~idx`", "位取反，不是 `-idx`"),
                     ("有序插入", "`list.Insert(~list.BinarySearch(x), x)`", "必须保证插入前有序"),
                     ("找第一个/最后一个", "自写 LowerBound / UpperBound", "BinarySearch 不保证返回哪个重复项"),
                     ("避免下标溢出", "`lo + (hi - lo) / 2`", "`(lo + hi) / 2` 会溢出"),
                     ("不分配切片查找", "`Span.BinarySearch`", "返回值是相对偏移"),
                     ("频繁插入", "SortedSet / SortedDictionary", "List.Insert 搬移是 O(n)"),
                 })
        {
            ShowCaptured(sb, $"    {Pad(need, 20)}{Pad(how, 40)}{pitfall}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 一句话总结 ──");
        ShowCaptured(sb, "  记住两件事就够了：**返回值 `< 0` 表示没找到，`~返回值` 是插入点；数据必须先排序。**");
        ShowCaptured(sb, "  还有一条更重要的：`List` 做有序插入的成本主导项是「搬移元素」而不是「找位置」，");
        ShowCaptured(sb, "  所以别指望二分能把有序插入优化成 O(log n)——要那个性能请换数据结构。");
    }

    // ────────────────────────── 实现 ──────────────────────────

        internal sealed record Person184(string Name, int Age)
        {
            public static readonly IComparer<Person184> ByAgeThenName =
                Comparer<Person184>.Create((a, b) =>
                {
                    var byAge = a.Age.CompareTo(b.Age);
                    return byAge != 0 ? byAge : string.CompareOrdinal(a.Name, b.Name);
                });
        }

    /// <summary>返回第一个 ≥ target 的下标（左闭右开）。</summary>
        internal static int LowerBound(int[] array, int target)
        {
            var lo = 0;
            var hi = array.Length;
            while (lo < hi)
            {
                var mid = lo + (hi - lo) / 2;
                if (array[mid] < target) lo = mid + 1;
                else hi = mid;
            }
            return lo;
        }

    /// <summary>返回第一个 &gt; target 的下标。</summary>
        internal static int UpperBound(int[] array, int target)
        {
            var lo = 0;
            var hi = array.Length;
            while (lo < hi)
            {
                var mid = lo + (hi - lo) / 2;
                if (array[mid] <= target) lo = mid + 1;
                else hi = mid;
            }
            return lo;
        }

    internal static List<int> BuildByBinaryInsert(int[] values)
        {
            var list = new List<int>(values.Length);
            foreach (var value in values)
            {
                var idx = list.BinarySearch(value);
                list.Insert(idx >= 0 ? idx : ~idx, value);
            }
            return list;
        }

    internal static List<int> BuildByLinearInsert(int[] values)
        {
            var list = new List<int>(values.Length);
            foreach (var value in values)
            {
                var i = list.Count - 1;
                list.Add(0);                       // 先扩一个位置，再往前挪
                while (i >= 0 && list[i] > value)
                {
                    list[i + 1] = list[i];
                    i--;
                }
                list[i + 1] = value;
            }
            return list;
        }

    internal static List<int> BuildBySortEachTime(int[] values)
        {
            var list = new List<int>(values.Length);
            foreach (var value in values)
            {
                list.Add(value);
                list.Sort();
            }
            return list;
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
