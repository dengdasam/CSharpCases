using System.Collections.Concurrent;
using System.Diagnostics;

namespace CSharpCases.Cases;

/// <summary>
/// 116 缓存与记忆化：<see cref="MemoryCache"/> / 手写 <see cref="ConcurrentDictionary{TKey,TValue}"/> 缓存
/// （对应 Python 的 <c>@lru_cache</c>）。
/// 教学点：Python 一行 <c>@lru_cache</c> 就有 LRU + 命中率统计；C# 没有内建的 LRU，
/// 要么用 <c>Microsoft.Extensions.Caching.Memory</c>（带过期、淘汰），要么自己用
/// <see cref="ConcurrentDictionary{TKey,TValue}"/> + <see cref="LinkedList{T}"/> 拼一个。
/// 本例题手写一个线程安全 LRU，把「命中率 / 淘汰 / 并发」三个问题讲透。
/// </summary>
public static class Case116
{
    public static string Number => "116";
    public static string Title => "缓存与记忆化";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        sb.AppendLine("── 1. 最朴素的记忆化：ConcurrentDictionary ──");
        var calls = 0;
        long Fib(int n)
        {
            calls++;
            return n < 2 ? n : FibMemo(n - 1) + FibMemo(n - 2);
        }
        var memo = new ConcurrentDictionary<int, long>();
        long FibMemo(int n) => memo.GetOrAdd(n, Fib);

        var sw = Stopwatch.StartNew();
        var f40 = FibMemo(40);
        sw.Stop();
        sb.AppendLine($"Fib(40) = {f40}，耗时 {sw.Elapsed.TotalMilliseconds:F2} ms，实际计算次数 {calls}");
        sb.AppendLine("对比不用缓存：Fib(40) 需要约 3.3 亿次调用，要跑数十秒。缓存把指数级压成线性。");

        sb.AppendLine();
        sb.AppendLine("── 2. GetOrAdd 的隐藏陷阱：工厂可能被调用两次 ──");
        sb.AppendLine("ConcurrentDictionary.GetOrAdd 的工厂委托**不保证只执行一次**——");
        sb.AppendLine("并发时要两个线程都判定为「不存在」才会写入，两个工厂都会跑，最后只有一个结果被采纳。");
        sb.AppendLine($"实测（8 线程同时抢同一个键）：工厂执行次数 = {CountFactoryInvocations()}");
        sb.AppendLine("要保证只算一次，得用 Lazy<T> 包一层：GetOrAdd(key, k => new Lazy<T>(() => Expensive(k))).Value");

        sb.AppendLine();
        sb.AppendLine("── 3. 手写 LRU：容量有上限的缓存 ──");
        var lru = new LruCache<string, int>(capacity: 3);
        lru.Set("a", 1);
        lru.Set("b", 2);
        lru.Set("c", 3);
        sb.AppendLine($"塞入 a,b,c → 键序 {lru.KeysOrdered()}");
        _ = lru.TryGet("a", out _);          // 访问 a，让它变成最近使用
        sb.AppendLine($"访问 a 之后 → 键序 {lru.KeysOrdered()}（a 被移到最新端）");
        lru.Set("d", 4);                    // 容量满，淘汰最久未用的 b
        sb.AppendLine($"塞入 d（超容量）→ 键序 {lru.KeysOrdered()}，b 被淘汰：ContainsKey(b)={lru.ContainsKey("b")}");
        var hits = 0;
        for (var i = 0; i < 5; i++) if (lru.TryGet("a", out _)) hits++;
        sb.AppendLine($"连续命中 a 5 次 → 命中 {hits} 次，命中率 {lru.HitRate:P0}");

        sb.AppendLine();
        sb.AppendLine("── 4. LRU 的数据结构：字典 + 双向链表 ──");
        sb.AppendLine("  Dictionary<TKey, LinkedListNode<Entry>>   O(1) 查找节点");
        sb.AppendLine("  LinkedList<Entry>                           O(1) 移到表头 / 删表尾");
        sb.AppendLine("  两者配合才能同时做到「O(1) 查找 + O(1) 淘汰」，这是 LRU 的标准解法。");

        sb.AppendLine();
        sb.AppendLine("── 5. 过期策略：TTL vs LRU 的区别 ──");
        sb.AppendLine("  LRU  ：容量驱动，满了淘汰最久未用的");
        sb.AppendLine("  TTL  ：时间驱动，到点就失效（哪怕没人抢容量）");
        sb.AppendLine("  Redis：两者可组合，maxmemory-policy + expire");
        var ttl = new ConcurrentDictionary<string, (long ExpireAt, int Value)>();
        ttl["x"] = (Environment.TickCount64 + 100, 42);   // 100ms 后过期
        sb.AppendLine($"写入 x（TTL 100ms）→ 立刻读：{(ttl.TryGetValue("x", out var e1) && e1.ExpireAt > Environment.TickCount64 ? e1.Value.ToString() : "已过期")}");
        Thread.Sleep(120);
        sb.AppendLine($"120ms 后读：{(ttl.TryGetValue("x", out var e2) && e2.ExpireAt > Environment.TickCount64 ? e2.Value.ToString() : "已过期（惰性删除）")}");

        sb.AppendLine();
        sb.AppendLine("── 6. 缓存失效的三大难题 ──");
        var problems = new (string Problem, string Symptom, string Handle)[]
        {
            ("缓存穿透", "查一个不存在的键，每次都打到数据库", "缓存空值 + 布隆过滤器"),
            ("缓存击穿", "热点键过期的瞬间，大量请求同时回源", "互斥锁重建 + 逻辑过期"),
            ("缓存雪崩", "大批键同时过期，数据库被打爆", "TTL 加随机抖动 + 多级缓存"),
            ("数据不一致", "更新了数据库，缓存还是旧值", "先更新库再删缓存 + 延迟双删"),
        };
        sb.AppendLine(string.Format("{0,-14}{1,-40}{2}", "问题", "现象", "对策"));
        foreach (var (p, s, h) in problems)
            sb.AppendLine(string.Format("{0,-14}{1,-40}{2}", p, s, h));

        sb.AppendLine();
        sb.AppendLine("── 7. 缓存键的设计 ──");
        sb.AppendLine("· 必须包含所有影响结果的参数（含分页、排序、区域、用户权限）");
        sb.AppendLine("· 用 record / ValueTuple 当键最省事（自动值相等 + 哈希）");
        sb.AppendLine("· 别把大对象序列化成字符串当键，哈希开销比缓存收益还大");
        var key = (Query: "手机", Page: 2, Size: 20);
        sb.AppendLine($"元组键示例：{key} → 可直接用于 Dictionary<(string,int,int), T>");

        sb.AppendLine();
        sb.AppendLine("── 8. 什么时候别缓存 ──");
        sb.AppendLine("· 计算本身比查缓存还快（如普通字段拼接）");
        sb.AppendLine("· 数据变化极频繁，命中率长期低于 50%——缓存成了纯开销");
        sb.AppendLine("· 一致性要求极高（如账户余额），宁可每次读库 + 行锁");

        return sb.ToString().TrimEnd();
    }

    private static int CountFactoryInvocations()
    {
        var dict = new ConcurrentDictionary<int, int>();
        var factoryRuns = 0;
        var threads = Enumerable.Range(0, 8).Select(_ => new Thread(() =>
        {
            dict.GetOrAdd(1, _ =>
            {
                Interlocked.Increment(ref factoryRuns);
                Thread.SpinWait(20_000);      // 拉长窗口，提高两个线程同时进入工厂的概率
                return 42;
            });
        })).ToList();

        threads.ForEach(t => t.Start());
        threads.ForEach(t => t.Join());
        return factoryRuns;
    }

    /// <summary>
    /// 线程安全的 LRU：Dictionary 存节点引用，LinkedList 维护访问顺序。
    /// 读取也算「使用」，所以要加锁移动节点——这一点常被漏掉。
    /// </summary>
    internal sealed class LruCache<TKey, TValue>(int capacity) where TKey : notnull
    {
        private readonly Dictionary<TKey, LinkedListNode<(TKey Key, TValue Value)>> _map = new();
        private readonly LinkedList<(TKey Key, TValue Value)> _order = new();
        private readonly object _gate = new();
        private long _hits, _misses;

        public int Count { get { lock (_gate) return _map.Count; } }

        public double HitRate
        {
            get { lock (_gate) return _hits + _misses == 0 ? 0 : (double)_hits / (_hits + _misses); }
        }

        public void Set(TKey key, TValue value)
        {
            lock (_gate)
            {
                if (_map.TryGetValue(key, out var existing))
                {
                    _order.Remove(existing);
                    _map.Remove(key);
                }

                var node = _order.AddFirst((key, value));
                _map[key] = node;

                while (_map.Count > capacity)
                {
                    var last = _order.Last!;
                    _order.RemoveLast();
                    _map.Remove(last.Value.Key);
                }
            }
        }

        public bool TryGet(TKey key, out TValue value)
        {
            lock (_gate)
            {
                if (_map.TryGetValue(key, out var node))
                {
                    _order.Remove(node);
                    _order.AddFirst(node);          // 提升为最近使用
                    _hits++;
                    value = node.Value.Value;
                    return true;
                }

                _misses++;
                value = default!;
                return false;
            }
        }

        public bool ContainsKey(TKey key) { lock (_gate) return _map.ContainsKey(key); }

        public string KeysOrdered()
        {
            lock (_gate) return string.Join(",", _order.Select(x => x.Key));
        }
    }
}
