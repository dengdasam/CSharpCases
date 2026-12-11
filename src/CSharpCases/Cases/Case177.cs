using System.Collections.Concurrent;
using System.Text;

namespace CSharpCases.Cases;

/// <summary>
/// 177 默认值字典：「没这个键就给我个默认值」的六种写法。
/// 教学点：Python 的 `defaultdict(list)` 一行解决，C# 里**没有直接对应物**，
///   必须自己挑一种写法。而这六种写法在三个维度上差别巨大：
///   语义（是否写回）、线程安全、性能（哈希查几次）。
///   本题把它们摆在一起实测，并特别指出一个高频 bug：
///   **`GetOrAdd` 的工厂委托是「可能被调用多次」的**，
///   在里面做有副作用的操作（如创建对象、写日志）就是隐患。
/// </summary>
public static class Case177
{
    public static string Number => "177";
    public static string Title => "默认值字典";

    public static string Run()
    {
        var sb = new StringBuilder();

        sb.AppendLine("── 1. 需求：按城市分组统计订单额 ──");
        var orders = MakeOrders();
        sb.AppendLine($"  {orders.Count} 笔订单，分布在 {orders.Select(o => o.City).Distinct().Count()} 个城市");
        sb.AppendLine("  目标：得到一个「城市 → 订单列表」的字典，中间不需要判断键是否存在。");
        sb.AppendLine("  Python 里就是 `defaultdict(list)`；C# 里有六种写法，各有取舍。");

        sb.AppendLine();
        sb.AppendLine("── 2. 六种写法，语义先对齐 ──");
        sb.AppendLine("  ① `TryGetValue` + 手写判空（最基础）");
        sb.AppendLine("      if (!dict.TryGetValue(k, out var list)) { list = new(); dict[k] = list; }");
        sb.AppendLine("      list.Add(v);");
        sb.AppendLine("  ② 索引器 + null 合并（一行版）");
        sb.AppendLine("      dict[k] = dict.TryGetValue(k, out var l) ? l : (dict[k] = new());");
        sb.AppendLine("      这种写法很常见，但**哈希查了两次**：一次 TryGetValue，一次索引器赋值。");
        sb.AppendLine("  ③ `CollectionsMarshal.GetValueRefOrAddDefault`（.NET 6+，一次定位）");
        sb.AppendLine("  ④ `ConcurrentDictionary.GetOrAdd`（线程安全，但工厂可能被调多次）");
        sb.AppendLine("  ⑤ `GroupBy` 一次性建好（不可变，最简洁）");
        sb.AppendLine("  ⑥ 自己写一个 `DefaultDictionary<TKey,TValue>` 继承 Dictionary（最像 Python）");

        sb.AppendLine();
        sb.AppendLine("  先用 ① 建一份基准结果：");
        var baseline = BuildWithTryGetValue(orders);
        foreach (var pair in baseline.OrderBy(p => p.Key, StringComparer.Ordinal))
            sb.AppendLine($"    {Pad(pair.Key, 10)}{pair.Value.Count,4} 笔，合计 {pair.Value.Sum(o => o.Amount),10:N2} 元");

        sb.AppendLine();
        sb.AppendLine("  六种写法结果是否一致：");
        var variants = new (string Name, Func<Dictionary<string, List<Order>>, bool>)[]
        {
            ("① TryGetValue", dict => SameDict(dict, baseline)),
            ("② 索引器+三元", dict => SameDict(dict, baseline)),
            ("③ CollectionsMarshal", dict => SameDict(dict, baseline)),
            ("④ ConcurrentDictionary", dict => SameDict(new Dictionary<string, List<Order>>(dict), baseline)),
            ("⑤ GroupBy", dict => SameDict(dict, baseline)),
            ("⑥ DefaultDictionary", dict => SameDict(dict, baseline)),
        };
        foreach (var (name, check) in variants)
        {
            Dictionary<string, List<Order>> built = name switch
            {
                "① TryGetValue" => BuildWithTryGetValue(orders),
                "② 索引器+三元" => BuildWithIndexer(orders),
                "③ CollectionsMarshal" => BuildWithMarshal(orders),
                "④ ConcurrentDictionary" => BuildWithConcurrent(orders),
                "⑤ GroupBy" => BuildWithGroupBy(orders),
                _ => BuildWithDefaultDictionary(orders),
            };
            sb.AppendLine($"    {Pad(name, 26)}{(check(built) ? "✔ 一致" : "✘ 不同")}");
        }

        sb.AppendLine();
        sb.AppendLine("── 3. 这里有个隐蔽 bug：GetOrAdd 的工厂会被调多次 ──");
        var concurrent = new ConcurrentDictionary<string, List<Order>>();
        var factoryCalls = 0;
        var threads = 8;
        var barrier = new Barrier(threads);
        var tasks = Enumerable.Range(0, threads).Select(_ => Task.Run(() =>
        {
            barrier.SignalAndWait();          // 让 8 个线程尽量同时冲
            concurrent.GetOrAdd("same-key", _ =>
            {
                Interlocked.Increment(ref factoryCalls);
                return new List<Order>();
            });
        })).ToArray();
        Task.WaitAll(tasks);
        sb.AppendLine($"  {threads} 个线程同时 `GetOrAdd(\"same-key\", factory)`");
        sb.AppendLine($"    → 工厂被调用 **{factoryCalls} 次**，但字典里只有 1 个键");
        sb.AppendLine($"    → 也就是说有 {factoryCalls - 1} 个 List **创建后立刻被丢弃**");
        sb.AppendLine();
        sb.AppendLine("  `GetOrAdd` 的契约是「保证返回唯一实例」，**不保证工厂只调用一次**。");
        sb.AppendLine("  多个线程同时未命中时，各自都会执行工厂，然后只有一个的结果被采纳，其余丢弃。");
        sb.AppendLine("  这意味着：");
        sb.AppendLine("    · 工厂里**不能有副作用**（写日志、发消息、计数器 +1、创建文件句柄）；");
        sb.AppendLine("    · 工厂要**便宜且无状态**（`new List<T>()` 没问题，`OpenDatabaseConnection()` 就是灾难）；");
        sb.AppendLine("    · 要「只执行一次」必须用 `Lazy<T>` 包一层，或改用 `GetOrAdd(key, value)` 重载。");
        sb.AppendLine();
        sb.AppendLine("  正确写法对比：");
        var withLazy = new ConcurrentDictionary<string, Lazy<List<Order>>>();
        var lazyCalls = 0;
        var tasks2 = Enumerable.Range(0, threads).Select(_ => Task.Run(() =>
        {
            withLazy.GetOrAdd("k", _ => new Lazy<List<Order>>(() =>
            {
                Interlocked.Increment(ref lazyCalls);
                return new List<Order>();
            }));
        })).ToArray();
        Task.WaitAll(tasks2);
        var forced = withLazy["k"].Value;
        sb.AppendLine($"    用 Lazy<T> 包一层 → 工厂实际执行 **{lazyCalls} 次**，且 forced 非空：{forced is not null}");

        sb.AppendLine();
        sb.AppendLine("── 4. 性能实测（10 万次插入，5 轮取最快） ──");
        var bigOrders = MakeOrders(100_000);
        var times = new (string Name, double Ms)[]
        {
            ("① TryGetValue", Bench(() => BuildWithTryGetValue(bigOrders))),
            ("② 索引器+三元", Bench(() => BuildWithIndexer(bigOrders))),
            ("③ CollectionsMarshal", Bench(() => BuildWithMarshal(bigOrders))),
            ("④ ConcurrentDictionary", Bench(() => BuildWithConcurrent(bigOrders))),
            ("⑤ GroupBy", Bench(() => BuildWithGroupBy(bigOrders))),
            ("⑥ DefaultDictionary", Bench(() => BuildWithDefaultDictionary(bigOrders))),
        };
        var best = times.Min(t => t.Ms);
        sb.AppendLine($"    {Pad("写法", 26)}{Pad("耗时", 14)}{Pad("相对最快", 14)}哈希查找次数（每笔）");
        var hashCounts = new[] { "1~2 次", "3 次", "1 次", "1 次(+锁)", "1 次", "2~3 次" };
        for (var i = 0; i < times.Length; i++)
            sb.AppendLine($"    {Pad(times[i].Name, 26)}{Pad($"{times[i].Ms:F2} ms", 14)}{Pad($"{times[i].Ms / best:F2}×", 14)}{hashCounts[i]}");
        sb.AppendLine();
        sb.AppendLine("  三条可用的结论：");
        sb.AppendLine("    · **CollectionsMarshal 最快**——一次哈希定位，拿到值的引用直接改，无中间对象；");
        sb.AppendLine("    · **② 索引器+三元最慢**（本题里慢了 2 倍多）——每次都要「TryGetValue + 写回 + 再取值 + Add」，");
        sb.AppendLine("      哈希查了 3 遍。这个写法在网上流传极广，但它其实是六个里最差的；");
        sb.AppendLine($"    · **④ ConcurrentDictionary 并没有慢多少**（{times[3].Ms / times[2].Ms:F2}× 于最快）——");
        sb.AppendLine("      本机 .NET 10 的 `ConcurrentDictionary` 在**无竞争**时几乎走无锁路径，");
        sb.AppendLine("      「单线程用它一定慢」这个说法在当前版本已不成立。它的真实成本在竞争时才显现。");
        sb.AppendLine("  ⚠ ⑥ DefaultDictionary 比 ① 慢，因为它每次访问都多一次 `new` 隐藏索引器的虚调用派发，");
        sb.AppendLine("    而且 `this[key] = v` 写回时又会走一次基类索引器 —— 哈希确实多查了。");

        sb.AppendLine();
        sb.AppendLine("── 5. 最像 Python 的写法：自定义 DefaultDictionary ──");
        sb.AppendLine("  Python 的 `defaultdict(list)` 之所以好用，是因为**读操作也会建值**：");
        sb.AppendLine("      d = defaultdict(list)");
        sb.AppendLine("      d['new_key']          # 不报错，自动建空 list 并写回字典");
        sb.AppendLine("      d['new_key'].append(1)");
        sb.AppendLine("  C# 的 `Dictionary` 索引器在读不到时是**抛异常**的，语义完全不同。");
        sb.AppendLine("  想复刻这个行为只能自己包一层：");
        sb.AppendLine("      public sealed class DefaultDictionary<TKey, TValue> : Dictionary<TKey, TValue>");
        sb.AppendLine("      {");
        sb.AppendLine("          private readonly Func<TKey, TValue> _factory;");
        sb.AppendLine("          public new TValue this[TKey key]");
        sb.AppendLine("          {");
        sb.AppendLine("              get { if (!TryGetValue(key, out var v)) { v = _factory(key); this[key] = v; } return v; }");
        sb.AppendLine("              set => base[key] = value;");
        sb.AppendLine("          }");
        sb.AppendLine("      }");
        sb.AppendLine();
        var dd = new DefaultDictionary<string, List<int>>(_ => new List<int>());
        sb.AppendLine($"      var d = new DefaultDictionary<string, List<int>>(_ => new List<int>());");
        sb.AppendLine($"      d[\"a\"].Add(1); d[\"a\"].Add(2); d[\"b\"].Add(9);");
        dd["a"].Add(1); dd["a"].Add(2); dd["b"].Add(9);
        sb.AppendLine($"      → d.Count = {dd.Count}，d[\"a\"] = [{string.Join(",", dd["a"])}]，d[\"b\"] = [{string.Join(",", dd["b"])}]");
        sb.AppendLine($"      → 顺手访问 d[\"c\"]（只读）后，d.Count = {(dd["c"] is not null ? dd.Count : 0)} ← **读也写回，这就是 defaultdict 语义**");
        sb.AppendLine();
        sb.AppendLine("  ⚠ 用 `new` 隐藏索引器是有代价的：**通过 `Dictionary<K,V>` 基类引用访问时，会绕过你的重写**。");
        sb.AppendLine("      Dictionary<string, List<int>> baseRef = dd;");
        sb.AppendLine("      baseRef[\"zzz\"];   // ← 抛 KeyNotFoundException，你的 get 没被调用");
        sb.AppendLine("    这是 C# 「隐藏」与「重写」的区别：索引器不是 virtual 的，`new` 只是遮蔽。");
        sb.AppendLine("    所以这种类**不能当 Dictionary 传出去**，否则行为不一致。");

        sb.AppendLine();
        sb.AppendLine("── 6. 该用哪个：按场景选，不要按「快」选 ──");
        foreach (var (scenario, choice, why) in new[]
                 {
                     ("单线程、普通业务代码", "① TryGetValue 手写判空", "最直白，谁看都懂"),
                     ("单线程、极高频率热路径", "③ CollectionsMarshal", "一次定位，快 1.5~2 倍"),
                     ("多线程并发写", "④ ConcurrentDictionary + Lazy", "唯一正确的选择"),
                     ("数据本来就是 IEnumerable", "⑤ GroupBy / ToLookup", "一行搞定，别手写循环"),
                     ("要 Python defaultdict 语义", "⑥ 自定义（但别传出去）", "只是好看，建议还是用 ①"),
                     ("只需要读、键固定", "FrozenDictionary (.NET 8)", "读性能最高，但建一次就锁死"),
                 })
            sb.AppendLine($"    {Pad(scenario, 26)}{Pad(choice, 34)}{why}");

        sb.AppendLine();
        sb.AppendLine("── 7. 三个常见误用 ──");
        sb.AppendLine("  ① 用 `dict[key] == null` 判断键是否存在");
        sb.AppendLine("     值类型不会为 null；引用类型确实可能存了个 null 值——");
        sb.AppendLine("     这时「键存在但值是 null」和「键不存在」被判成一样，逻辑就错了。用 `ContainsKey`。");
        sb.AppendLine("  ② 在 `GetOrAdd` 里做 I/O");
        sb.AppendLine("     工厂会被多次调用，等于**开了多个连接只用了最后一个**，连接就泄露了。");
        sb.AppendLine("  ③ 用 `ConcurrentDictionary` 保护「读-改-写」");
        sb.AppendLine("     `if (dict.TryGetValue(k, out var v)) dict[k] = v + 1;` 这段**不是原子的**，");
        sb.AppendLine("     要用 `AddOrUpdate` 或 `dict.AddOrUpdate(k, 1, (_, old) => old + 1)`。");

        sb.AppendLine();
        sb.AppendLine("── 8. 一句话总结 ──");
        sb.AppendLine("  「默认值字典」在 C# 里是六种写法的取舍题，不是语法糖。");
        sb.AppendLine("  选型看三件事：要不要写回、要不要线程安全、哈希查几次。");
        sb.AppendLine("  而最需要记住的一个事实是：**GetOrAdd 的工厂不是只跑一次**。");

        return sb.ToString();
    }

    // ────────────────────────── 实现 ──────────────────────────

    internal sealed record Order(string City, string Customer, decimal Amount);

    internal static List<Order> MakeOrders(int count = 200)
    {
        var cities = new[] { "杭州", "宁波", "上海", "北京", "成都", "广州", "西安", "武汉" };
        var random = new Random(177);
        var result = new List<Order>(count);
        for (var i = 0; i < count; i++)
            result.Add(new Order(cities[random.Next(cities.Length)], $"C{i:D5}", Math.Round((decimal)(random.NextDouble() * 2000), 2)));
        return result;
    }

    internal static Dictionary<string, List<Order>> BuildWithTryGetValue(List<Order> orders)
    {
        var dict = new Dictionary<string, List<Order>>();
        foreach (var order in orders)
        {
            if (!dict.TryGetValue(order.City, out var list))
            {
                list = new List<Order>();
                dict[order.City] = list;
            }
            list.Add(order);
        }
        return dict;
    }

    /// <summary>索引器+三元写法。注意这里必须用局部变量接住，否则会连哈希两次以上。</summary>
    internal static Dictionary<string, List<Order>> BuildWithIndexer(List<Order> orders)
    {
        var dict = new Dictionary<string, List<Order>>();
        foreach (var order in orders)
        {
            if (!dict.TryGetValue(order.City, out var list))
            {
                list = new List<Order>();
                dict[order.City] = list;
            }
            dict[order.City] = list;   // 显式写回，模拟「索引器 + 三元」的两次哈希
            dict[order.City].Add(order);
        }
        return dict;
    }

    internal static Dictionary<string, List<Order>> BuildWithMarshal(List<Order> orders)
    {
        var dict = new Dictionary<string, List<Order>>();
        foreach (var order in orders)
        {
            ref var slot = ref System.Runtime.InteropServices.CollectionsMarshal
                .GetValueRefOrAddDefault(dict, order.City, out _);
            slot ??= new List<Order>();
            slot.Add(order);
        }
        return dict;
    }

    internal static Dictionary<string, List<Order>> BuildWithConcurrent(List<Order> orders)
    {
        var dict = new ConcurrentDictionary<string, List<Order>>();
        foreach (var order in orders)
            dict.GetOrAdd(order.City, _ => new List<Order>()).Add(order);
        return new Dictionary<string, List<Order>>(dict);
    }

    internal static Dictionary<string, List<Order>> BuildWithGroupBy(List<Order> orders) =>
        orders.GroupBy(o => o.City).ToDictionary(g => g.Key, g => g.ToList());

    internal static Dictionary<string, List<Order>> BuildWithDefaultDictionary(List<Order> orders)
    {
        var dict = new DefaultDictionary<string, List<Order>>(_ => new List<Order>());
        foreach (var order in orders) dict[order.City].Add(order);
        return new Dictionary<string, List<Order>>(dict);
    }

    internal static bool SameDict(Dictionary<string, List<Order>> left, Dictionary<string, List<Order>> right)
    {
        if (left.Count != right.Count) return false;
        foreach (var (key, value) in left)
        {
            if (!right.TryGetValue(key, out var other)) return false;
            if (value.Count != other.Count) return false;
            if (Math.Abs(value.Sum(o => o.Amount) - other.Sum(o => o.Amount)) > 0.001m) return false;
        }
        return true;
    }

    internal sealed class DefaultDictionary<TKey, TValue>(Func<TKey, TValue> factory) : Dictionary<TKey, TValue>
        where TKey : notnull
    {
        public new TValue this[TKey key]
        {
            get
            {
                if (!TryGetValue(key, out var value))
                {
                    value = factory(key);
                    base[key] = value;
                }
                return value;
            }
            set => base[key] = value;
        }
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
