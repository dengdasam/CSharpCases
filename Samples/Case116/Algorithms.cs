using System.Collections.Concurrent;
using System.Diagnostics;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 116 题 · 缓存与记忆化
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case116;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case116
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        ShowCaptured(sb, "── 1. 最朴素的记忆化：ConcurrentDictionary ──");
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
        ShowCaptured(sb, $"Fib(40) = {f40}，耗时 {sw.Elapsed.TotalMilliseconds:F2} ms，实际计算次数 {calls}");
        ShowCaptured(sb, "对比不用缓存：Fib(40) 需要约 3.3 亿次调用，要跑数十秒。缓存把指数级压成线性。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. GetOrAdd 的隐藏陷阱：工厂可能被调用两次 ──");
        ShowCaptured(sb, "ConcurrentDictionary.GetOrAdd 的工厂委托**不保证只执行一次**——");
        ShowCaptured(sb, "并发时要两个线程都判定为「不存在」才会写入，两个工厂都会跑，最后只有一个结果被采纳。");
        ShowCaptured(sb, $"实测（8 线程同时抢同一个键）：工厂执行次数 = {CountFactoryInvocations()}");
        ShowCaptured(sb, "要保证只算一次，得用 Lazy<T> 包一层：GetOrAdd(key, k => new Lazy<T>(() => Expensive(k))).Value");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 手写 LRU：容量有上限的缓存 ──");
        var lru = new LruCache<string, int>(capacity: 3);
        lru.Set("a", 1);
        lru.Set("b", 2);
        lru.Set("c", 3);
        ShowCaptured(sb, $"塞入 a,b,c → 键序 {lru.KeysOrdered()}");
        _ = lru.TryGet("a", out _);          // 访问 a，让它变成最近使用
        ShowCaptured(sb, $"访问 a 之后 → 键序 {lru.KeysOrdered()}（a 被移到最新端）");
        lru.Set("d", 4);                    // 容量满，淘汰最久未用的 b
        ShowCaptured(sb, $"塞入 d（超容量）→ 键序 {lru.KeysOrdered()}，b 被淘汰：ContainsKey(b)={lru.ContainsKey("b")}");
        var hits = 0;
        for (var i = 0; i < 5; i++) if (lru.TryGet("a", out _)) hits++;
        ShowCaptured(sb, $"连续命中 a 5 次 → 命中 {hits} 次，命中率 {lru.HitRate:P0}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. LRU 的数据结构：字典 + 双向链表 ──");
        ShowCaptured(sb, "  Dictionary<TKey, LinkedListNode<Entry>>   O(1) 查找节点");
        ShowCaptured(sb, "  LinkedList<Entry>                           O(1) 移到表头 / 删表尾");
        ShowCaptured(sb, "  两者配合才能同时做到「O(1) 查找 + O(1) 淘汰」，这是 LRU 的标准解法。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 过期策略：TTL vs LRU 的区别 ──");
        ShowCaptured(sb, "  LRU  ：容量驱动，满了淘汰最久未用的");
        ShowCaptured(sb, "  TTL  ：时间驱动，到点就失效（哪怕没人抢容量）");
        ShowCaptured(sb, "  Redis：两者可组合，maxmemory-policy + expire");
        var ttl = new ConcurrentDictionary<string, (long ExpireAt, int Value)>();
        ttl["x"] = (Environment.TickCount64 + 100, 42);   // 100ms 后过期
        ShowCaptured(sb, $"写入 x（TTL 100ms）→ 立刻读：{(ttl.TryGetValue("x", out var e1) && e1.ExpireAt > Environment.TickCount64 ? e1.Value.ToString() : "已过期")}");
        Thread.Sleep(120);
        ShowCaptured(sb, $"120ms 后读：{(ttl.TryGetValue("x", out var e2) && e2.ExpireAt > Environment.TickCount64 ? e2.Value.ToString() : "已过期（惰性删除）")}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 缓存失效的三大难题 ──");
        var problems = new (string Problem, string Symptom, string Handle)[]
        {
            ("缓存穿透", "查一个不存在的键，每次都打到数据库", "缓存空值 + 布隆过滤器"),
            ("缓存击穿", "热点键过期的瞬间，大量请求同时回源", "互斥锁重建 + 逻辑过期"),
            ("缓存雪崩", "大批键同时过期，数据库被打爆", "TTL 加随机抖动 + 多级缓存"),
            ("数据不一致", "更新了数据库，缓存还是旧值", "先更新库再删缓存 + 延迟双删"),
        };
        ShowCaptured(sb, string.Format("{0,-14}{1,-40}{2}", "问题", "现象", "对策"));
        foreach (var (p, s, h) in problems)
            ShowCaptured(sb, string.Format("{0,-14}{1,-40}{2}", p, s, h));

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 缓存键的设计 ──");
        ShowCaptured(sb, "· 必须包含所有影响结果的参数（含分页、排序、区域、用户权限）");
        ShowCaptured(sb, "· 用 record / ValueTuple 当键最省事（自动值相等 + 哈希）");
        ShowCaptured(sb, "· 别把大对象序列化成字符串当键，哈希开销比缓存收益还大");
        var key = (Query: "手机", Page: 2, Size: 20);
        ShowCaptured(sb, $"元组键示例：{key} → 可直接用于 Dictionary<(string,int,int), T>");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 什么时候别缓存 ──");
        ShowCaptured(sb, "· 计算本身比查缓存还快（如普通字段拼接）");
        ShowCaptured(sb, "· 数据变化极频繁，命中率长期低于 50%——缓存成了纯开销");
        ShowCaptured(sb, "· 一致性要求极高（如账户余额），宁可每次读库 + 行锁");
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
