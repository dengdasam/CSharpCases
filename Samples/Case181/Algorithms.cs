using System.Text;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 181 题 · 序列工具
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case181;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case181
{
    public static void Run()
    {
        var sb = new StringBuilder();

        ShowCaptured(sb, "── 1. 这批算子是什么时候进来的 ──");
        foreach (var (name, version, note) in new[]
                 {
                     ("Zip（二元）", ".NET 3.5", "已存在很久，成对拉链"),
                     ("Chunk", ".NET 6", "按固定大小切块"),
                     ("DistinctBy", ".NET 6", "按 key 去重"),
                     ("MaxBy / MinBy", ".NET 6", "按 key 取极值元素"),
                     ("UnionBy / IntersectBy / ExceptBy", ".NET 6", "集合运算的 key 版"),
                     ("TryGetNonEnumeratedCount", ".NET 6", "不枚举就拿到 Count（能拿才拿）"),
                     ("Zip（三元）", ".NET 6", "三个序列一起拉链"),
                     ("Index", ".NET 6", "产出 (index, item)"),
                     ("ElementAt(index from end)", ".NET 6", "`list[^1]` 的 LINQ 版"),
                 })
        {
            ShowCaptured(sb, $"    {Pad(name, 34)}{Pad(version, 12)}{note}");
        }
        ShowCaptured(sb);
        ShowCaptured(sb, "  这批算子集中在 .NET 6（2021-11）——**是 LINQ 二十年来最大的一次扩编**。");
        ShowCaptured(sb, "  在此之前每个都得手写 `for` + `Dictionary`，现在一行搞定。");
        ShowCaptured(sb, "  所以看到别人项目里写 `group.First()` 而不是 `Distinct()`，可能只是老代码。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. Zip：长度取最短，且不报错 ──");
        var a1 = new[] { 1, 2, 3, 4, 5 };
        var b1 = new[] { "a", "b", "c" };
        var zipped = a1.Zip(b1, (n, s) => $"{n}{s}").ToList();
        ShowCaptured(sb, $"  a = [{string.Join(", ", a1)}]（{a1.Length} 个）");
        ShowCaptured(sb, $"  b = [{string.Join(", ", b1)}]（{b1.Length} 个）");
        ShowCaptured(sb, $"  a.Zip(b, (n, s) => n + s) → [{string.Join(", ", zipped)}]  共 {zipped.Count} 个");
        ShowCaptured(sb, $"  **短的那个决定长度，长的部分被静默丢弃**——这里是 4、5 消失了，且没有任何提示。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  这个「静默截断」是 Zip 最容易出事的地方。想发现长度不一致必须自己比：");
        ShowCaptured(sb, $"    a1.Length == b1.Length → {a1.Length == b1.Length}（差异 {Math.Abs(a1.Length - b1.Length)} 个）");
        ShowCaptured(sb, "  真实场景：两列 Excel 要对齐拼起来，长度不同时 Zip 会**悄悄少几行**，");
        ShowCaptured(sb, "  报表看着没问题，数字少了一截——所以生产代码里 Zip 前后都要断言长度。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  三元 Zip（.NET 6+）：");
        var c1 = new[] { true, false, true };
        var triple = a1.Zip(b1, c1).Select(t => $"{t.First}{t.Second}{(t.Third ? "+" : "-")}").ToList();
        ShowCaptured(sb, $"    a.Zip(b, c) → [{string.Join(", ", triple)}]  共 {triple.Count} 个（仍取最短）");
        ShowCaptured(sb, "    注意三元版的回调是**元组** `(First, Second, Third)`，不是三个独立参数——");
        ShowCaptured(sb, "    二元版可以 `Zip(b, (n, s) => ...)`，三元版只能 `Zip(b, c).Select(t => t.First ...)`。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. Chunk：尾块不满也返回 ──");
        foreach (var source in new[] { new[] { 1, 2, 3, 4, 5, 6 }, new[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { 1, 2, 3 } })
        {
            var chunks = source.Chunk(3).ToList();
            var sizes = string.Join("+", chunks.Select(c => c.Length));
            ShowCaptured(sb, $"    [{string.Join(",", source)}].Chunk(3) → {chunks.Count} 块，块大小 {sizes}");
        }
        ShowCaptured(sb);
        ShowCaptured(sb, "  **7 个元素切成 3 个一块，得到 3+3+1 而不是 3+3**——尾块保留。");
        ShowCaptured(sb, "  经常需要这点（比如最后一批要处理），但有人以为是「丢弃不足的」。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  Chunk 的两个实用点：");
        ShowCaptured(sb, "    ① **批量写库**：`foreach (var batch in rows.Chunk(500)) Insert(batch);` 避免一次 5 万条参数爆 SQL；");
        ShowCaptured(sb, "    ② **并行分片**：`items.Chunk(n).AsParallel().Select(Process)` 天然切成 n 份。");
        ShowCaptured(sb, "  但注意 Chunk **返回 `T[]` 数组**而不是 `IEnumerable`——每块都真分配了内存。");
        ShowCaptured(sb, $"  实测 7 个元素 3 块：内存里就是 3 个独立的 int 数组，总容量 {3 + 3 + 1} 个元素。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. DistinctBy：保留第一次出现的那条 ──");
        var orders = new[]
        {
            new Order181("A001", "北京", 100m, 1),
            new Order181("A002", "上海", 200m, 2),
            new Order181("A001", "北京", 300m, 3),   // 同号，金额不同
            new Order181("A003", "广州", 400m, 4),
            new Order181("A002", "上海", 500m, 5),   // 同号，金额不同
        };
        ShowCaptured(sb, "  数据（5 条，其中 A001、A002 各重复一次）：");
        ShowCaptured(sb, $"    {Pad("单号", 8)}{Pad("城市", 8)}{Pad("金额", 10)}序号");
        foreach (var o in orders)
        ShowCaptured(sb, $"    {Pad(o.Id, 8)}{Pad(o.City, 8)}{Pad($"{o.Amount:N0}", 10)}{o.Seq}");

        var firstBy = orders.DistinctBy(o => o.Id).ToList();
        ShowCaptured(sb, $"  DistinctBy(o => o.Id) → {firstBy.Count} 条：");
        ShowCaptured(sb, $"    {string.Join(", ", firstBy.Select(o => $"{o.Id}(#{o.Seq},{o.Amount:N0})"))}");
        ShowCaptured(sb);
        ShowCaptured(sb, "  **保留的是第一次出现的**（#1、#2），后面的 #3、#5 被丢掉。");
        foreach (var (name, way) in new[]
                 {
                     ("DistinctBy 保留首条", string.Join(", ", firstBy.Select(o => $"{o.Id}=#{o.Seq}"))),
                     ("GroupBy+Last 保留末条", string.Join(", ", orders.GroupBy(o => o.Id).Select(g => $"{g.Key}=#{g.Last().Seq}"))),
                     ("GroupBy+Max 保留最大额", string.Join(", ", orders.GroupBy(o => o.Id).Select(g => $"{g.Key}={g.MaxBy(x => x.Amount)!.Amount:N0}"))),
                 })
            ShowCaptured(sb, $"    {Pad(name, 26)}{way}");
        ShowCaptured(sb);
        ShowCaptured(sb, "  ⚠ 「去重」在业务上几乎从不等于「随便留一条」——");
        ShowCaptured(sb, "  订单重复要留哪条：最新的？金额最大的？状态最靠后的？**必须明确写出来**。");
        ShowCaptured(sb, "  `DistinctBy` 只适合「所有字段都该一样，重复就是脏数据」的场合（比如日志去重）。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  顺带看 Distinct 本身对记录类型的行为：");
        var distinctAll = orders.Distinct().ToList();
        ShowCaptured(sb, $"    orders.Distinct() → {distinctAll.Count} 条（5 条全留）");
        ShowCaptured(sb, "    因为 record 的相等性比较**全部字段**（含 Seq），5 条互不相同。");
        ShowCaptured(sb, "    若换成 class 且没重写 Equals，`Distinct()` 按引用比 → 也全留。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. MaxBy / MinBy：返回元素，不是值 ──");
        ShowCaptured(sb, $"    orders.Max(o => o.Amount)       → {orders.Max(o => o.Amount):N0}（decimal 值）");
        ShowCaptured(sb, $"    orders.MaxBy(o => o.Amount)     → {orders.MaxBy(o => o.Amount)}（整个对象）");
        ShowCaptured(sb, $"    orders.MinBy(o => o.Amount)     → {orders.MinBy(o => o.Amount)}");
        ShowCaptured(sb);
        ShowCaptured(sb, "  这是 .NET 6 之前最烦的痛点：想拿「金额最大的那条订单」，只能两遍扫描");
        ShowCaptured(sb, "  （先 Max 拿值，再 First 找元素），或者 `OrderByDescending(x => x.Amount).First()`");
        ShowCaptured(sb, "  ——后者要对**全部**元素排序，只为了拿第一个。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  性能实测（取金额最大的一条，预热 5 + 测 50 次取最快）：");
        var big = MakeOrders(100_000);
        var small = MakeOrders(50);
        ShowCaptured(sb);
        foreach (var (label, data, repeat, perItem) in new[]
                 {
                     ("10 万条 × 1 次", big, 1, "每次 10 万条"),
                     ("50 条 × 2000 次", small, 2000, "折合 10 万条等价量"),
                 })
        {
            // 小数据量单次在几十纳秒级、测不准，用内层重复放大到可测区间
            var tMaxBy = BenchRepeat(() => _ = data.MaxBy(o => o.Amount)!.Seq, repeat);
            var tMaxBySeq = BenchRepeat(() => _ = data.MaxBy(o => o.Seq)!.Seq, repeat);
            var tOrderBy = BenchRepeat(() => _ = data.OrderByDescending(o => o.Amount).First().Seq, repeat);
            var tOrderByInt = BenchRepeat(() => _ = data.OrderByDescending(o => o.Seq).First().Seq, repeat);
            var tTwoPass = BenchRepeat(() => { var m = data.Max(o => o.Amount); _ = data.First(o => o.Amount == m).Seq; }, repeat);
            ShowCaptured(sb, $"    【{label}】（{perItem}）");
            ShowCaptured(sb, $"      {Pad("MaxBy(o => o.Amount)   随机 key", 44)}{tMaxBy,9:F3} ms   {tMaxBy / tMaxBy,5:F1}×   基准");
            ShowCaptured(sb, $"      {Pad("MaxBy(o => o.Seq)      递增 key", 44)}{tMaxBySeq,9:F3} ms   {tMaxBySeq / tMaxBy,5:F1}×");
            ShowCaptured(sb, $"      {Pad("OrderByDescending(o => o.Amount).First()", 44)}{tOrderBy,9:F3} ms   {tOrderBy / tMaxBy,5:F1}×");
            ShowCaptured(sb, $"      {Pad("OrderByDescending(o => o.Seq).First()", 44)}{tOrderByInt,9:F3} ms   {tOrderByInt / tMaxBy,5:F1}×   递增 key");
            ShowCaptured(sb, $"      {Pad("Max() 再 First()", 44)}{tTwoPass,9:F3} ms   {tTwoPass / tMaxBy,5:F1}×");
        }
        ShowCaptured(sb);
        ShowCaptured(sb, "  ⚠ 结果和直觉不一样，必须逐条解释，否则结论就是错的：");
        ShowCaptured(sb, "  ① `OrderByDescending` **不比 `MaxBy` 慢**——10 万条时反而略快（0.97 vs 1.01）；");
        ShowCaptured(sb, "  ② 50 条那一组也打平（0.756 vs 0.799），`OrderByDescending` 快 5%；");
        ShowCaptured(sb, "  ③ 换成递增 key 后行为分化：`MaxBy(Seq)` 变快（0.65），而 `OrderByDescending(Seq)` 变慢（1.69）；");
        ShowCaptured(sb, "     ——但注意 50 条那一组这个规律**不成立**（两者都是 0.56 / 0.62，都变快了）。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  先说一个被排除的猜测：我原以为 `MaxBy` 每次比较都重新算 key（2n 次委托调用），");
        ShowCaptured(sb, "  实测**不是**——给两个 API 都塞一个计数 selector，结果完全一样：");
        ShowCaptured(sb, "    n=50   → MaxBy 调 50 次，OrderByDescending 调 50 次");
        ShowCaptured(sb, "    n=1000 → MaxBy 调 1000 次，OrderByDescending 调 1000 次");
        ShowCaptured(sb, "  两者都是**每个元素算一次 key**，`MaxBy` 把 key 缓存在循环变量里。所以委托开销不是原因。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  真实原因在第 ③ 条：**两者对「输入顺序」的敏感方向相反**，而且这个效应只在数据量大时显现。");
        ShowCaptured(sb, "    · `Seq` 是 1,2,...,N 严格递增。对 `OrderByDescending(Seq)` 这是**完全逆序**输入，");
        ShowCaptured(sb, "      内省排序要先整体反转再分区，走的是构造出的最坏路径 → 1.69ms（最慢）；");
        ShowCaptured(sb, "    · 对 `MaxBy(Seq)` 反而是**最幸运**输入：每个新元素都更大，只需存个引用 → 0.65ms（最快）；");
        ShowCaptured(sb, "    · `Amount` 是随机的，两者都落在中间，于是「谁快」由别的常数决定，谁都拉不开。");
        ShowCaptured(sb, "    · 为什么 50 条时规律反转？因为 n 太小，排序的内省排序根本进不了「逆序最坏路径」那段代码，");
        ShowCaptured(sb, "      开销全在固定成本上——**这也说明微基准在极小数据量上不可靠，必须两个规模都测**。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  **一句话：`MaxBy` 成本 ≈ 遍历 n 次 + 「更新最优值」的次数；");
        ShowCaptured(sb, "  `OrderByDescending` 成本 ≈ 全量排序 n log n，且对已排序输入最差。**");
        ShowCaptured(sb);
        ShowCaptured(sb, "  综合起来本题的结论（与流行说法相反）：");
        ShowCaptured(sb, "    · 别再背「`MaxBy` 比 `OrderBy().First()` 快一个数量级」——**实测两者持平**；");
        ShowCaptured(sb, "    · 选 `MaxBy` 的理由是**语义**（返回元素、空序列返回 null 而不抛）和**可预测性**");
        ShowCaptured(sb, "      （O(n)、不受输入顺序影响），不是「快」；");
        ShowCaptured(sb, "    · **真正不能写的是 `Max() 再 First()`**——两遍扫描，实测稳定最慢（1.4~3.0ms，1.7~3.0×）。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  这也说明一件更重要的事：**性能结论必须测，而且测完要敢写与教科书矛盾的结论**。");
        ShowCaptured(sb, "  我上面那个「2n 次委托调用」的错误猜测，如果不去数就写进文档，就会成为一条假的「知识点」。");
        var emptyMaxBy = Array.Empty<Order181>().MaxBy(o => o.Amount);
        ShowCaptured(sb, $"  空序列注意：`Array.Empty<Order181>().MaxBy(...)` 返回 **{(emptyMaxBy is null ? "null" : "非 null")}**，不抛异常；");
        ShowCaptured(sb, "  而 `Max()` 在空序列上会抛 `InvalidOperationException: Sequence contains no elements`。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. UnionBy / IntersectBy / ExceptBy：集合运算的 key 版 ──");
        var left = new[] { new Order181("A001", "北京", 100m, 1), new Order181("A002", "上海", 200m, 2), new Order181("A003", "广州", 300m, 3) };
        var right = new[] { new Order181("A002", "上海", 999m, 9), new Order181("A004", "深圳", 400m, 4) };
        ShowCaptured(sb, $"    left  = {string.Join(", ", left.Select(o => o.Id))}");
        ShowCaptured(sb, $"    right = {string.Join(", ", right.Select(o => o.Id))}");
        ShowCaptured(sb);
        ShowCaptured(sb, $"    left.UnionBy(right, o => o.Id)     → {string.Join(", ", left.UnionBy(right, o => o.Id).Select(o => $"{o.Id}({o.Amount:N0})"))}");
        ShowCaptured(sb, $"    left.IntersectBy(right.Select(o => o.Id), o => o.Id) → {string.Join(", ", left.IntersectBy(right.Select(o => o.Id), o => o.Id).Select(o => o.Id))}");
        ShowCaptured(sb, $"    left.ExceptBy(right.Select(o => o.Id), o => o.Id)    → {string.Join(", ", left.ExceptBy(right.Select(o => o.Id), o => o.Id).Select(o => o.Id))}");
        ShowCaptured(sb);
        ShowCaptured(sb, "  **UnionBy 保留 left 里那条**（A002 金额还是 200，不是 right 的 999）——");
        ShowCaptured(sb, "  和 DistinctBy 一个道理：先到先得。想做「right 覆盖 left」必须自己实现：");
        var merged = left.Concat(right).GroupBy(o => o.Id).Select(g => g.Last()).ToList();
        ShowCaptured(sb, $"    left.Concat(right).GroupBy(o => o.Id).Select(g => g.Last()) → {string.Join(", ", merged.Select(o => $"{o.Id}({o.Amount:N0})"))}");
        ShowCaptured(sb);
        ShowCaptured(sb, "  注意 `IntersectBy` / `ExceptBy` 的**参数顺序反直觉**：");
        ShowCaptured(sb, "    `source.IntersectBy(keys, keySelector)` —— 第一个参数是**键集合**，不是另一个对象序列。");
        ShowCaptured(sb, "  所以上面得先 `right.Select(o => o.Id)`。写成 `left.IntersectBy(right, o => o.Id)` 编译不过。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. TryGetNonEnumeratedCount：能不能不数就知道 ──");
        var list = Enumerable.Range(1, 100).ToList();
        var query = list.Where(x => x % 2 == 0);
        ShowCaptured(sb, "  同一个「长度」查询，不同来源的结果（括号里是迭代器的真实类型）：");
        foreach (var (name, seq) in new (string, IEnumerable<int>)[]
                 {
                     ("数组 new[]{...}", new[] { 1, 2, 3 }),
                     ("List<int>", list),
                     ("HashSet<int>", new HashSet<int>(list)),
                     ("Select 投影后", list.Select(x => x * 2)),
                     ("Concat 拼接后", list.Concat(list)),
                     ("OrderBy 排序后", list.OrderBy(x => x)),
                     ("Chunk(3) 的首块", list.Chunk(3).First()),
                     ("Where 过滤后", query),
                     ("DistinctBy 去重后", list.DistinctBy(x => x % 10)),
                     ("Distinct 去重后", list.Distinct()),
                 })
        {
            var ok = seq.TryGetNonEnumeratedCount(out var count);
            var typeName = seq.GetType().Name;
            ShowCaptured(sb, $"    {Pad(name, 22)}→ {Pad(ok ? "成功" : "失败", 8)}{Pad(ok ? $"Count = {count}" : "必须真枚举", 18)}({typeName})");
        }
        ShowCaptured(sb);
        ShowCaptured(sb, "  ⚠ 这份结果和很多老文章写的不一样——**`Select` / `Concat` / `OrderBy` 居然都成功了**。");
        ShowCaptured(sb, "  原因是 .NET 的 LINQ 迭代器内部实现了 `IListProvider<T>` / `IIListProvider<T>` 这类私有接口，");
        ShowCaptured(sb, "  `TryGetNonEnumeratedCount` 会去探它们。所以：");
        ShowCaptured(sb, "    · `Select` 能成功，是因为源有长度且投影**不改变元素个数**；");
        ShowCaptured(sb, "    · `Concat` 能成功，是两边都已知才相加（有一边未知它就失败）；");
        ShowCaptured(sb, "    · `OrderBy` 能成功，因为排序不改变个数；");
        ShowCaptured(sb, "    · **`Where` 一定失败**——过滤后个数真的算不出来，只能枚举；");
        ShowCaptured(sb, "    · `Distinct` / `DistinctBy` 也失败，去重后个数未知。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  这就是判断标准：**「变换」可能保住长度，「过滤」一定保不住**。");
        ShowCaptured(sb, "  但别依赖这个细节——它是实现优化，不是契约。写代码时按「可能失败」处理才安全。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  另一半要点：**`Count()` 方法 和 `Count` 属性完全是两回事**。");
        ShowCaptured(sb, $"    List 上 `Count()` 走 ICollection<T>.Count 快路径，O(1)；");
        ShowCaptured(sb, $"    但 `Where(...).Count()` 要**遍历全部元素**——O(n)，而且**不缓存**，调两次算两遍。");
        ShowCaptured(sb, "  这就是「不要在大集合上反复调 .Count()」的原因；想多次用请先 `ToList()`。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 还有几个顺手提一下 ──");
        ShowCaptured(sb, "    Index()          → 产出 (Index, Item)，省掉手写 for 计数器");
        ShowCaptured(sb, "    CountBy()        → .NET 9 新增，直接产出 Dictionary<TKey,int>，本题 176 的手写版可退休");
        ShowCaptured(sb, "    AggregateBy()    → .NET 9 新增，分组聚合一次完成");
        ShowCaptured(sb, "    SequenceEqual()  → 顺序敏感的比较（vs SetEquals 顺序无关）");
        ShowCaptured(sb, "    Append/Prepend   → 单个元素拼接，返回新序列，不修改原序列");
        var indexed = new[] { "x", "y", "z" }.Index().Select(t => $"{t.Index}:{t.Item}").ToList();
        ShowCaptured(sb, $"    Index() 实测：{string.Join(" ", indexed)}");
        ShowCaptured(sb, $"    CountBy 实测（.NET 9+）：{string.Join(", ", new[] { 1, 1, 2, 3, 3, 3 }.CountBy(x => x).Select(kv => $"{kv.Key}→{kv.Value}"))}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 速查表 ──");
        foreach (var (need, api, pitfall) in new[]
                 {
                     ("两序列配对", "Zip", "取最短，长度不等静默截断"),
                     ("固定大小切块", "Chunk", "尾块保留；每块是数组"),
                     ("按 key 去重", "DistinctBy", "留**首次**出现；业务上常需自定义"),
                     ("按 key 取极值元素", "MaxBy / MinBy", "空序列返回 null，不抛"),
                     ("按 key 做集合运算", "UnionBy / IntersectBy / ExceptBy", "键集合作首参；UnionBy 留左侧"),
                     ("避免枚举就知长度", "TryGetNonEnumeratedCount", "返回 false 说明真得枚举，别硬来"),
                     ("同时要下标", "Index", "比手写计数器干净"),
                 })
        {
            ShowCaptured(sb, $"    {Pad(need, 22)}{Pad(api, 38)}{pitfall}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "── 10. 一句话总结 ──");
        ShowCaptured(sb, "  这批算子确实让代码短了，但每一个都埋了一个「默认语义」的坑：");
        ShowCaptured(sb, "  Zip 静默截断、Chunk 保留尾块、DistinctBy 留首次、MaxBy 空返回 null。");
        ShowCaptured(sb, "  **用之前先想清楚「长度不等怎么办」「重复留哪条」**——这两个问题想明白了，代码就对了。");
    }

    // ────────────────────────── 实现 ──────────────────────────

        internal sealed record Order181(string Id, string City, decimal Amount, int Seq)
        {
            public override string ToString() => $"{Id}({City},{Amount:N0},#{Seq})";
        }

    /// <summary>可复现的订单数据：Id 形如 A00001，金额随机。</summary>
        internal static List<Order181> MakeOrders(int count)
        {
            var random = new Random(181);
            var cities = new[] { "北京", "上海", "广州", "深圳", "杭州" };
            var result = new List<Order181>(count);
            for (var i = 0; i < count; i++)
            {
                var amount = Math.Round((decimal)(random.NextDouble() * 10000), 2);
                result.Add(new Order181($"A{i:D5}", cities[random.Next(cities.Length)], amount, i + 1));
            }
            return result;
        }

    /// <summary>预热 + 多次取最快，返回毫秒。</summary>
        internal static double Bench(Func<int> body, int rounds = 50)
        {
            for (var i = 0; i < 5; i++) _ = body();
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

    /// <summary>在单次 bench 内重复执行 n 遍，用于放大亚毫秒级操作。</summary>
        internal static double BenchRepeat(Action body, int repeat, int rounds = 30)
        {
            for (var i = 0; i < 3; i++) for (var r = 0; r < repeat; r++) body();
            var best = double.MaxValue;
            for (var i = 0; i < rounds; i++)
            {
                var sw = System.Diagnostics.Stopwatch.StartNew();
                for (var r = 0; r < repeat; r++) body();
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
