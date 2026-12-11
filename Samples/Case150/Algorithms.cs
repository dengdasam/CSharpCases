using System.Text;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 150 题 · 最短路径
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case150;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case150
{
    public static void Run()
    {
        var sb = new StringBuilder();

        ShowCaptured(sb, "── 1. 建一张带权有向图 ──");
        var g = new WeightedGraph(6);
        var edges = new (int U, int V, int W)[]
        {
            (0, 1, 7), (0, 2, 9), (0, 5, 14),
            (1, 2, 10), (1, 3, 15),
            (2, 3, 11), (2, 5, 2),
            (3, 4, 6),
            (5, 4, 9),
        };
        foreach (var (u, v, w) in edges) g.AddEdge(u, v, w);
        ShowCaptured(sb, $"  边（起点→终点 权重）：");
        foreach (var (u, v, w) in edges)
        ShowCaptured(sb, $"    {u} → {v}  权重 {w}");
        ShowCaptured(sb, "  这是经典的 Dijkstra 教学图（维基百科同款），0 到 4 的最短路是 0→2→5→4 = 20。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. Dijkstra：从起点一层层扩散 ──");
        var (dist, prev) = g.Dijkstra(0);
        for (var target = 0; target < g.NodeCount; target++)
        {
            var path = WeightedGraph.ReconstructPath(prev, 0, target);
            ShowCaptured(sb, $"  0 → {target}：距离 {dist[target],3}，路径 {(path.Count == 0 ? "(不可达)" : string.Join("→", path))}");
        }
        ShowCaptured(sb, "核心思想：每次从「未确定」集合里取出距离最小的节点，确定它的最短路，然后松弛它的邻居。");
        ShowCaptured(sb, "为什么不能有负权：一旦一个节点出队就认为「它的最短路已确定」，");
        ShowCaptured(sb, "负权边可能在之后给出更短的路径，把已确定的结论推翻——整个算法前提就崩了。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. Dijkstra 的松弛过程（前 6 步）──");
        foreach (var line in g.DijkstraTrace(0, 12))
        ShowCaptured(sb, "  " + line);
        ShowCaptured(sb, "「松弛」这个词来自运筹学：如果 dist[u] + w < dist[v]，就把 dist[v] 改小——像把一根绷紧的绳放松。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 负权边让 Dijkstra 失效（构造反例）──");
        // 经典反例：0→1(1)，0→2(2)，2→1(-2)。
        // 正确最短路 0→2→1 = 0；但 Dijkstra 先把 1 以 dist=1 出队并**标记 settled**，
        // 之后从 2 松弛出 0 也救不回来（如果实现里加了 settled 剪枝）。
        var neg = new WeightedGraph(3);
        neg.AddEdge(0, 1, 1);
        neg.AddEdge(0, 2, 2);
        neg.AddEdge(2, 1, -2);
        var (dNeg, _) = neg.Dijkstra(0);
        var (dNegLazy, _) = neg.DijkstraLazy(0);
        var (bNeg, bPrev) = neg.BellmanFord(0);
        ShowCaptured(sb, "  图：0→1 (权 1)，0→2 (权 2)，2→1 (权 -2)");
        ShowCaptured(sb, "  正确的最短路：0→2→1 = 2 + (-2) = 0");
        ShowCaptured(sb, $"    懒删除版 Dijkstra（重复入队）  = {dNegLazy[1],3}   ← 侥幸正确");
        ShowCaptured(sb, $"    主流程用的 Dijkstra             = {dNeg[1],3}   ← 也正确");
        ShowCaptured(sb, $"    Bellman-Ford                   = {bNeg[1],3}   ← 正确，路径 {string.Join("→", WeightedGraph.ReconstructPath(bPrev, 0, 1))}");
        ShowCaptured(sb, "  这一版 Dijkstra 侥幸算对了，因为它「重复入队」——1 又带着新值 0 出队了一次。");
        ShowCaptured(sb, "  但这只是运气：把「出队即锁定」（加 settled 数组）的写法拿来跑同样的图，就会错。");

        // 真正会出错的图：0→1(1)、0→3(1)、3→2(1)、2→1(-5)
        // 正确最短路 0→3→2→1 = 1+1-5 = -3；但 1 会以 1 先出队并锁定
        var negBad = new WeightedGraph(4);
        negBad.AddEdge(0, 1, 1);
        negBad.AddEdge(0, 3, 1);
        negBad.AddEdge(3, 2, 1);
        negBad.AddEdge(2, 1, -5);
        var (dBad, _) = negBad.DijkstraStrict(0);
        var (bBad, _) = negBad.BellmanFord(0);
        ShowCaptured(sb);
        ShowCaptured(sb, "  换成更狠的图：0→1(1)、0→3(1)、3→2(1)、2→1(-5)");
        ShowCaptured(sb, $"    正确最短路 0→3→2→1 = {1 + 1 - 5}");
        ShowCaptured(sb, $"    严格 settled 版 Dijkstra = {dBad[1],3}  ← 错！1 以 1 出队后锁定，错过 -3");
        ShowCaptured(sb, $"    Bellman-Ford             = {bBad[1],3}  ← 正确");
        ShowCaptured(sb, "结论：负权图上 Dijkstra **不可靠**——有时碰巧对，有时错，取决于出队顺序。");
        ShowCaptured(sb, "这种「有时对有时错」比「一直错」更危险，因为测试用例很容易骗过你。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. Bellman-Ford：n-1 轮全局松弛 ──");
        var (bd, bp) = g.BellmanFord(0);
        ShowCaptured(sb, "  同一张教学图，Bellman-Ford 结果：");
        for (var t = 0; t < g.NodeCount; t++)
            ShowCaptured(sb, $"    0 → {t}：距离 {bd[t],3}，路径 {string.Join("→", WeightedGraph.ReconstructPath(bp, 0, t))}");
        ShowCaptured(sb, $"  与 Dijkstra 结果一致：{Enumerable.Range(0, g.NodeCount).All(i => bd[i] == dist[i])}");
        ShowCaptured(sb, "原理：最短路最多包含 n-1 条边，所以「所有边都松弛一遍」重复 n-1 轮就够了。");
        ShowCaptured(sb, "第 n 轮如果还能松弛成功 → 存在负环（可以无限缩短）。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 负环检测 ──");
        var negCycle = new WeightedGraph(4);
        negCycle.AddEdge(0, 1, 1);
        negCycle.AddEdge(1, 2, -1);
        negCycle.AddEdge(2, 3, -1);
        negCycle.AddEdge(3, 1, -1);            // 1→2→3→1 总权重 -3
        ShowCaptured(sb, "  图：0→1(1)，1→2(-1)，2→3(-1)，3→1(-1)，构成负环 1→2→3→1 总权 -3");
        var (_, _, hasNegCycle) = negCycle.BellmanFordWithCycleCheck(0);
        ShowCaptured(sb, $"  存在负环？{hasNegCycle}");
        ShowCaptured(sb, "有负环时最短路是 -∞（可以绕圈无限缩短）——这时算法必须报错，而不是返回某个数。");
        ShowCaptured(sb, "现实意义：套利检测（汇率三角套利）、最长路问题的符号翻转。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 性能：Dijkstra vs Bellman-Ford ──");
        const int n = 3_000;
        const int m = 12_000;
        var rnd = new Random(50);
        var big = new WeightedGraph(n);
        // 保证从 0 出发能到达绝大多数节点：先连一条主干链
        for (var i = 1; i < n; i++) big.AddEdge(rnd.Next(0, i), i, rnd.Next(1, 100));
        for (var i = 0; i < m; i++)
        {
            var u = rnd.Next(n);
            var v = rnd.Next(n);
            if (u == v) continue;
            big.AddEdge(u, v, rnd.Next(1, 100));
        }

        var sw = System.Diagnostics.Stopwatch.StartNew();
        var (d1, _) = big.Dijkstra(0);
        var tD = sw.Elapsed.TotalMilliseconds;

        sw.Restart();
        var (d2, _) = big.BellmanFord(0);
        var tB = sw.Elapsed.TotalMilliseconds;

        ShowCaptured(sb, $"  {n:N0} 节点，约 {m + n:N0} 条边（非负权）：");
        ShowCaptured(sb, $"    Dijkstra      {tD,9:F1} ms   O((n+m) log n)");
        ShowCaptured(sb, $"    Bellman-Ford  {tB,9:F1} ms   O(nm)");
        ShowCaptured(sb, $"  结果一致：{Enumerable.Range(0, n).All(i => d1[i] == d2[i])}");
        ShowCaptured(sb, "注意：Bellman-Ford 有「一轮无更新就提前退出」的优化，非负权随机图上常几轮就收敛，");
        ShowCaptured(sb, "所以差距不像理论复杂度那么夸张。真正拉开差距的是**最坏情况**——");
        ShowCaptured(sb, "边的存储顺序恰好让信息「反向传播」，Bellman-Ford 必须跑满 n-1 轮。");

        // 最坏情况：构造「信息只能一轮传一格」的图
        // 节点 0 → n-1 → n-2 → ... → 1（边按 0→n-1 先存），传播方向与存储方向相反
        const int cn = 1_500;
        var chain = new WeightedGraph(cn);
        chain.AddEdge(0, cn - 1, 1);
        for (var i = cn - 1; i > 1; i--) chain.AddEdge(i, i - 1, 1);
        sw.Restart();
        var (cd1, _) = chain.Dijkstra(0);
        var tC1 = sw.Elapsed.TotalMilliseconds;
        sw.Restart();
        var (cd2, _) = chain.BellmanFord(0);
        var tC2 = sw.Elapsed.TotalMilliseconds;
        var cSame = Enumerable.Range(0, cn).All(i => cd1[i] == cd2[i]);
        ShowCaptured(sb, $"  对照组：{cn:N0} 节点反向链（Bellman-Ford 最坏情况：每轮只能往前传一格）");
        ShowCaptured(sb, $"    Dijkstra      {tC1,9:F1} ms");
        ShowCaptured(sb, $"    Bellman-Ford  {tC2,9:F1} ms   慢 {tC2 / Math.Max(tC1, 0.001):F1}×");
        ShowCaptured(sb, $"    结果一致：{cSame}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 四种最短路算法怎么选 ──");
        var rows = new (string Algorithm, string Weight, string Complexity, string Note)[]
        {
            ("BFS", "无权", "O(n+m)", "最快，只适用于边权相同"),
            ("Dijkstra", "非负权", "O((n+m)log n)", "单源最短路首选"),
            ("Bellman-Ford", "可负权", "O(nm)", "能检测负环，适合小图或带负权"),
            ("Floyd-Warshall", "可负权", "O(n³)", "全源最短路，n ≤ 500 才实用"),
        };
        ShowCaptured(sb, string.Format("{0,-18}{1,-10}{2,-18}{3}", "算法", "权重限制", "复杂度", "适用场景"));
        foreach (var (a, w, c, note) in rows)
        ShowCaptured(sb, string.Format("{0,-18}{1,-10}{2,-18}{3}", a, w, c, note));

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. C# 的实现细节：PriorityQueue 的坑 ──");
        ShowCaptured(sb, "① 没有 DecreaseKey：只能「重复入队」，出队时判断 `if (d > dist[u]) continue;` 跳过旧值；");
        ShowCaptured(sb, "② 没有 Contains：同样靠上面的陈旧值过滤，不需要额外集合；");
        ShowCaptured(sb, "③ 默认是最小堆：`PriorityQueue<TElement, TPriority>` 按 priority 升序出队，正好符合 Dijkstra 需求。");
        ShowCaptured(sb, "这三条合起来让 Dijkstra 在 C# 里的实现非常短——比手写二叉堆时代简洁太多。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 10. 一句话总结 ──");
        ShowCaptured(sb, "Dijkstra 是「贪心 + 优先队列」，前提是非负权；Bellman-Ford 是「暴力全局松弛」，代价是慢。");
        ShowCaptured(sb, "面试被问「为什么 Dijkstra 不能有负权」，答案就是：它的正确性建立在「出队即最优」上。");
    }

    /// <summary>带权图（邻接表）。</summary>
        internal sealed class WeightedGraph(int nodeCount)
        {
            private readonly List<(int To, int Weight)>[] _adj =
                [.. Enumerable.Range(0, nodeCount).Select(_ => new List<(int, int)>())];

            public int NodeCount => nodeCount;

            public void AddEdge(int u, int v, int w) => _adj[u].Add((v, w));

            public List<(int To, int Weight)> Neighbors(int u) => _adj[u];

            /// <summary>Dijkstra 单源最短路，返回 (距离数组, 前驱数组)。不可达为 int.MaxValue / -1。</summary>
            public (int[] Dist, int[] Prev) Dijkstra(int start)
            {
                var dist = new int[nodeCount];
                var prev = new int[nodeCount];
                Array.Fill(dist, int.MaxValue);
                Array.Fill(prev, -1);
                dist[start] = 0;

                var pq = new PriorityQueue<int, int>();
                pq.Enqueue(start, 0);
                while (pq.TryDequeue(out var u, out var d))
                {
                    if (d > dist[u]) continue;                     // 陈旧条目，跳过
                    foreach (var (v, w) in _adj[u])
                    {
                        var nd = dist[u] + w;
                        if (nd >= dist[v]) continue;
                        dist[v] = nd;
                        prev[v] = u;
                        pq.Enqueue(v, nd);                        // 重复入队，不做 DecreaseKey
                    }
                }
                return (dist, prev);
            }

            /// <summary>「懒删除」版 Dijkstra：重复入队 + 比较 dist，不做 settled 标记。负权图上可能侥幸正确。</summary>
            public (int[] Dist, int[] Prev) DijkstraLazy(int start)
            {
                var dist = new int[nodeCount];
                var prev = new int[nodeCount];
                Array.Fill(dist, int.MaxValue);
                Array.Fill(prev, -1);
                dist[start] = 0;
                var pq = new PriorityQueue<int, int>();
                pq.Enqueue(start, 0);
                while (pq.TryDequeue(out var u, out var d))
                {
                    if (d > dist[u]) continue;
                    foreach (var (v, w) in _adj[u])
                    {
                        var nd = dist[u] + w;
                        if (nd >= dist[v]) continue;
                        dist[v] = nd;
                        prev[v] = u;
                        pq.Enqueue(v, nd);
                    }
                }
                return (dist, prev);
            }

            /// <summary>「严格 settled」版 Dijkstra：节点一旦出队就锁定，负权图上会给出错误答案。</summary>
            public (int[] Dist, int[] Prev) DijkstraStrict(int start)
            {
                var dist = new int[nodeCount];
                var prev = new int[nodeCount];
                var settled = new bool[nodeCount];
                Array.Fill(dist, int.MaxValue);
                Array.Fill(prev, -1);
                dist[start] = 0;
                var pq = new PriorityQueue<int, int>();
                pq.Enqueue(start, 0);
                while (pq.TryDequeue(out var u, out var d))
                {
                    if (settled[u]) continue;
                    settled[u] = true;                             // 出队即锁定，不再更新
                    foreach (var (v, w) in _adj[u])
                    {
                        if (settled[v]) continue;                  // 已锁定的邻居直接跳过
                        var nd = dist[u] + w;
                        if (nd >= dist[v]) continue;
                        dist[v] = nd;
                        prev[v] = u;
                        pq.Enqueue(v, nd);
                    }
                }
                return (dist, prev);
            }

            /// <summary>Dijkstra 的松弛过程追踪，最多输出 maxSteps 步。</summary>
            public List<string> DijkstraTrace(int start, int maxSteps)
            {
                var lines = new List<string>();
                var dist = new int[nodeCount];
                Array.Fill(dist, int.MaxValue);
                dist[start] = 0;
                var settled = new bool[nodeCount];
                var pq = new PriorityQueue<int, int>();
                pq.Enqueue(start, 0);
                var step = 0;

                while (pq.TryDequeue(out var u, out var d) && step < maxSteps)
                {
                    if (d > dist[u]) continue;
                    if (settled[u]) continue;                          // ← 关键：已锁定的节点不再松弛
                    settled[u] = true;
                    var relaxations = new List<string>();
                    foreach (var (v, w) in _adj[u])
                    {
                        if (settled[v]) continue;
                        var nd = dist[u] + w;
                        if (nd >= dist[v]) continue;
                        relaxations.Add($"dist[{v}]: {Fmt(dist[v])} → {nd}");
                        dist[v] = nd;
                        pq.Enqueue(v, nd);
                    }
                    step++;
                    var relaxText = relaxations.Count == 0 ? "无更新" : string.Join("，", relaxations);
                    lines.Add($"第 {step} 步：确定节点 {u}（dist={d}），松弛邻居 → {relaxText}");
                }
                return lines;
            }

            /// <summary>Bellman-Ford：返回 (距离数组, 前驱数组)。</summary>
            public (int[] Dist, int[] Prev) BellmanFord(int start)
            {
                var (d, p, _) = BellmanFordWithCycleCheck(start);
                return (d, p);
            }

            /// <summary>Bellman-Ford + 负环检测。</summary>
            public (int[] Dist, int[] Prev, bool HasNegativeCycle) BellmanFordWithCycleCheck(int start)
            {
                var dist = new int[nodeCount];
                var prev = new int[nodeCount];
                Array.Fill(dist, int.MaxValue);
                Array.Fill(prev, -1);
                dist[start] = 0;

                for (var round = 0; round < nodeCount - 1; round++)
                {
                    var updated = false;
                    for (var u = 0; u < nodeCount; u++)
                    {
                        if (dist[u] == int.MaxValue) continue;
                        foreach (var (v, w) in _adj[u])
                        {
                            if (dist[u] + w >= dist[v]) continue;
                            dist[v] = dist[u] + w;
                            prev[v] = u;
                            updated = true;
                        }
                    }
                    if (!updated) break;                          // 提前收敛
                }

                // 第 n 轮仍能松弛 → 存在负环
                var hasNeg = false;
                for (var u = 0; u < nodeCount && !hasNeg; u++)
                {
                    if (dist[u] == int.MaxValue) continue;
                    foreach (var (v, w) in _adj[u])
                        if (dist[u] + w < dist[v]) { hasNeg = true; break; }
                }
                return (dist, prev, hasNeg);
            }

            internal static List<int> ReconstructPath(int[] prev, int start, int target)
            {
                var path = new List<int>();
                var cur = target;
                var guard = 0;
                while (cur != -1 && guard++ <= prev.Length)
                {
                    path.Add(cur);
                    if (cur == start) break;
                    cur = prev[cur];
                }
                path.Reverse();
                return path.Count > 0 && path[0] == start ? path : [];
            }

            private static string Fmt(int value) => value == int.MaxValue ? "∞" : value.ToString();
        }
}
