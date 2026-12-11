using System.Text;

namespace CSharpCases.Cases;

/// <summary>
/// 149 图的表示与遍历：邻接表 + DFS/BFS + 三色判环 + 拓扑排序。
/// 教学点：C# 里没有内置图结构，标准做法是 `List&lt;int&gt;[]` 或 `Dictionary&lt;T, List&lt;T&gt;&gt;`。
/// 邻接矩阵 O(n²) 空间、查询 O(1)；邻接表 O(n+m) 空间、遍历邻居 O(degree)。
/// 稀疏图（绝大多数业务场景）一律用邻接表——100 万节点的邻接矩阵要 4TB 内存。
/// 三色标记（白/灰/黑）是有向图判环的标准解法：灰色表示「在当前递归栈上」。
/// </summary>
public static class Case149
{
    public static string Number => "149";
    public static string Title => "图的表示与遍历";

    public static string Run()
    {
        var sb = new StringBuilder();

        sb.AppendLine("── 1. 两种表示法 ──");
        sb.AppendLine("  邻接矩阵 int[n,n]：matrix[u][v] = 1 表示有边。查边 O(1)，空间 O(n²)");
        sb.AppendLine("  邻接表 List<int>[]：adj[u] 存 u 的所有邻居。遍历邻居快，空间 O(n+m)");
        sb.AppendLine("稀疏图（边数 ≈ 节点数）用邻接表；稠密图或需要快速判边用矩阵。");

        sb.AppendLine();
        sb.AppendLine("── 2. 建一张有向图 ──");
        var graph = new Graph(7);
        var edges = new (int U, int V)[] { (0, 1), (0, 2), (1, 3), (2, 3), (3, 4), (4, 5), (5, 6) };
        foreach (var (u, v) in edges) graph.AddEdge(u, v);
        sb.AppendLine($"  边集：{string.Join(" ", edges.Select(e => $"{e.U}→{e.V}"))}");
        sb.AppendLine("  邻接表：");
        for (var i = 0; i < graph.NodeCount; i++)
            sb.AppendLine($"    {i}: [{string.Join(", ", graph.Neighbors(i))}]");

        sb.AppendLine();
        sb.AppendLine("── 3. DFS 与 BFS 的顺序差异 ──");
        sb.AppendLine($"  DFS（递归）：{string.Join(" → ", graph.Dfs(0))}");
        sb.AppendLine($"  DFS（迭代栈）：{string.Join(" → ", graph.DfsIterative(0))}");
        sb.AppendLine($"  BFS（队列）：{string.Join(" → ", graph.Bfs(0))}");
        sb.AppendLine("DFS 一条路走到黑（0→1→3→4→5→6，再回头走 2），BFS 一层层铺开（0→1,2→3→4...）。");
        sb.AppendLine("注意 DFS 的递归版和迭代版顺序可能**不完全一致**——这是用栈模拟递归时的天然差异，不算 bug。");

        sb.AppendLine();
        sb.AppendLine("── 4. BFS 求最短路径（无权图）──");
        var (dist, parent) = graph.BfsShortestPath(0);
        for (var target = 0; target < graph.NodeCount; target++)
        {
            var path = ReconstructPath(parent, 0, target);
            sb.AppendLine($"  0 → {target}：距离 {dist[target],2}，路径 {string.Join("→", path)}");
        }
        sb.AppendLine("无权图的最短路一定用 BFS——第一次访问到某个节点时的层数就是最短距离。");
        sb.AppendLine("（带权图就得用 Dijkstra，见第 150 题。）");

        sb.AppendLine();
        sb.AppendLine("── 5. 三色标记判环（有向图）──");
        var dag = new Graph(4);
        foreach (var (u, v) in new[] { (0, 1), (1, 2), (2, 3) }) dag.AddEdge(u, v);
        sb.AppendLine($"  DAG 0→1→2→3 有环？{dag.HasCycle()}");

        var cyclic = new Graph(4);
        foreach (var (u, v) in new[] { (0, 1), (1, 2), (2, 3), (3, 1) }) cyclic.AddEdge(u, v);
        sb.AppendLine($"  带环 0→1→2→3→1 有环？{cyclic.HasCycle()}");

        sb.AppendLine($"  无向图判环要用并查集（第 148 题）或记录父节点，别直接套三色法");
        sb.AppendLine("三色含义：白 = 未访问，灰 = 在递归栈上，黑 = 已完成。");
        sb.AppendLine("遇到**灰色**邻居 → 说明回到了当前路径上 → 有环；遇到黑色 → 只是交叉边，不是环。");
        sb.AppendLine("这个区别是无向图判环和有向图判环最本质的差异。");

        sb.AppendLine();
        sb.AppendLine("── 6. 拓扑排序：两种典型实现 ──");
        var topoGraph = new Graph(6);
        foreach (var (u, v) in new[] { (5, 2), (5, 0), (4, 0), (4, 1), (2, 3), (3, 1) }) topoGraph.AddEdge(u, v);
        sb.AppendLine("  课程依赖：5→2→3→1，5→0，4→0，4→1");
        var topoKahn = topoGraph.TopologicalSortKahn();
        sb.AppendLine($"  Kahn（BFS + 入度）：{string.Join(" → ", topoKahn)}");
        var topoDfs = topoGraph.TopologicalSortDfs();
        sb.AppendLine($"  DFS 后序反转：     {string.Join(" → ", topoDfs)}");
        sb.AppendLine("Kahn 更直观：反复取入度为 0 的节点；DFS 版更短：后序遍历后整体反转。");
        sb.AppendLine("两者结果都可以不同——拓扑序不唯一，只要满足「所有边都从前指向后」就正确。");
        sb.AppendLine($"  验证合法性：{IsValidTopo(topoGraph, topoKahn)}");

        sb.AppendLine();
        sb.AppendLine("── 7. 拓扑排序顺带检测依赖环 ──");
        var badDeps = new Graph(3);
        foreach (var (u, v) in new[] { (0, 1), (1, 2), (2, 0) }) badDeps.AddEdge(u, v);
        var badTopo = badDeps.TopologicalSortKahn();
        sb.AppendLine($"  循环依赖 0→1→2→0：拓扑结果 {badTopo.Count} 个节点（应为 3）");
        sb.AppendLine($"  结论：{(badTopo.Count == badDeps.NodeCount ? "无环" : "存在循环依赖，无法排序")}");
        sb.AppendLine("这是构建系统（MSBuild/CMake）、包管理器、任务调度器检测死锁的标准手段。");

        sb.AppendLine();
        sb.AppendLine("── 8. 连通块计数（无向图）──");
        var undirected = new Graph(8, directed: false);
        foreach (var (u, v) in new[] { (0, 1), (1, 2), (3, 4), (5, 6), (6, 7) }) undirected.AddEdge(u, v);
        var components = undirected.Components();
        sb.AppendLine($"  图：0-1-2，3-4，5-6-7，7 孤立节点");
        for (var i = 0; i < components.Count; i++)
            sb.AppendLine($"    连通块 {i + 1}：[{string.Join(", ", components[i])}]");
        sb.AppendLine($"  共 {components.Count} 个连通块");
        sb.AppendLine("做法：对每个未访问节点跑一次 DFS——每跑一次就是一个新连通块。");

        sb.AppendLine();
        sb.AppendLine("── 9. 复杂度对照 ──");
        var rows = new (string Operation, string AdjList, string AdjMatrix)[]
        {
            ("判断 u,v 是否有边", "O(degree)", "O(1)"),
            ("遍历 u 的所有邻居", "O(degree)", "O(n)"),
            ("遍历整张图", "O(n + m)", "O(n²)"),
            ("空间", "O(n + m)", "O(n²)"),
            ("加边", "O(1)", "O(1)"),
            ("删边", "O(degree)", "O(1)"),
        };
        sb.AppendLine(string.Format("{0,-24}{1,-16}{2}", "操作", "邻接表", "邻接矩阵"));
        foreach (var (op, al, am) in rows) sb.AppendLine(string.Format("{0,-24}{1,-16}{2}", op, al, am));

        sb.AppendLine();
        sb.AppendLine("── 10. 一句话总结 ──");
        sb.AppendLine("图的难题几乎全在「怎么建模」，建模完成后 DFS/BFS 都是模板。");
        sb.AppendLine("判断用哪种：要最短路径 → BFS（无权）/ Dijkstra（带权）；");
        sb.AppendLine("要依赖顺序 → 拓扑排序；要连通性/动态加边 → 并查集；要判环 → 三色 DFS。");

        return sb.ToString().TrimEnd();
    }

    /// <summary>邻接表实现的图，支持有向/无向。</summary>
    internal sealed class Graph(int nodeCount, bool directed = true)
    {
        private readonly List<int>[] _adj = [.. Enumerable.Range(0, nodeCount).Select(_ => new List<int>())];

        public int NodeCount => nodeCount;
        public bool Directed => directed;

        public void AddEdge(int u, int v)
        {
            _adj[u].Add(v);
            if (!directed) _adj[v].Add(u);
        }

        public List<int> Neighbors(int u) => _adj[u];

        public List<int> Dfs(int start)
        {
            var order = new List<int>();
            var visited = new bool[nodeCount];
            Walk(start);
            return order;

            void Walk(int u)
            {
                visited[u] = true;
                order.Add(u);
                foreach (var v in _adj[u]) if (!visited[v]) Walk(v);
            }
        }

        public List<int> DfsIterative(int start)
        {
            var order = new List<int>();
            var visited = new bool[nodeCount];
            var stack = new Stack<int>();
            stack.Push(start);
            while (stack.Count > 0)
            {
                var u = stack.Pop();
                if (visited[u]) continue;
                visited[u] = true;
                order.Add(u);
                for (var i = _adj[u].Count - 1; i >= 0; i--)   // 逆序压栈，保证顺序与递归一致
                    if (!visited[_adj[u][i]]) stack.Push(_adj[u][i]);
            }
            return order;
        }

        public List<int> Bfs(int start)
        {
            var order = new List<int>();
            var visited = new bool[nodeCount];
            var queue = new Queue<int>();
            queue.Enqueue(start);
            visited[start] = true;
            while (queue.Count > 0)
            {
                var u = queue.Dequeue();
                order.Add(u);
                foreach (var v in _adj[u])
                {
                    if (visited[v]) continue;
                    visited[v] = true;
                    queue.Enqueue(v);
                }
            }
            return order;
        }

        public (int[] Dist, int[] Parent) BfsShortestPath(int start)
        {
            var dist = new int[nodeCount];
            var parent = new int[nodeCount];
            Array.Fill(dist, -1);
            Array.Fill(parent, -1);
            dist[start] = 0;
            var queue = new Queue<int>();
            queue.Enqueue(start);
            while (queue.Count > 0)
            {
                var u = queue.Dequeue();
                foreach (var v in _adj[u])
                {
                    if (dist[v] != -1) continue;
                    dist[v] = dist[u] + 1;
                    parent[v] = u;
                    queue.Enqueue(v);
                }
            }
            return (dist, parent);
        }

        /// <summary>三色 DFS 判环（有向图）。</summary>
        public bool HasCycle()
        {
            var color = new int[nodeCount];          // 0 白，1 灰，2 黑
            for (var i = 0; i < nodeCount; i++)
                if (color[i] == 0 && Visit(i)) return true;
            return false;

            bool Visit(int u)
            {
                color[u] = 1;
                foreach (var v in _adj[u])
                {
                    if (color[v] == 1) return true;            // 回到当前路径 → 有环
                    if (color[v] == 0 && Visit(v)) return true;
                }
                color[u] = 2;
                return false;
            }
        }

        /// <summary>Kahn 算法：BFS + 入度表。</summary>
        public List<int> TopologicalSortKahn()
        {
            var indegree = new int[nodeCount];
            for (var u = 0; u < nodeCount; u++)
                foreach (var v in _adj[u]) indegree[v]++;

            var queue = new Queue<int>();
            for (var i = 0; i < nodeCount; i++) if (indegree[i] == 0) queue.Enqueue(i);

            var order = new List<int>();
            while (queue.Count > 0)
            {
                var u = queue.Dequeue();
                order.Add(u);
                foreach (var v in _adj[u])
                    if (--indegree[v] == 0) queue.Enqueue(v);
            }
            return order;
        }

        /// <summary>DFS 后序反转。</summary>
        public List<int> TopologicalSortDfs()
        {
            var visited = new bool[nodeCount];
            var order = new List<int>();
            for (var i = 0; i < nodeCount; i++) if (!visited[i]) Visit(i);
            order.Reverse();
            return order;

            void Visit(int u)
            {
                visited[u] = true;
                foreach (var v in _adj[u]) if (!visited[v]) Visit(v);
                order.Add(u);                                   // 后序：孩子处理完才加自己
            }
        }

        /// <summary>无向图连通块。</summary>
        public List<List<int>> Components()
        {
            var visited = new bool[nodeCount];
            var result = new List<List<int>>();
            for (var i = 0; i < nodeCount; i++)
            {
                if (visited[i]) continue;
                var comp = new List<int>();
                var stack = new Stack<int>();
                stack.Push(i);
                visited[i] = true;
                while (stack.Count > 0)
                {
                    var u = stack.Pop();
                    comp.Add(u);
                    foreach (var v in _adj[u])
                    {
                        if (visited[v]) continue;
                        visited[v] = true;
                        stack.Push(v);
                    }
                }
                comp.Sort();
                result.Add(comp);
            }
            return result;
        }
    }

    internal static List<int> ReconstructPath(int[] parent, int start, int target)
    {
        if (start == target) return [start];
        var path = new List<int>();
        var cur = target;
        while (cur != -1)
        {
            path.Add(cur);
            if (cur == start) break;
            cur = parent[cur];
        }
        path.Reverse();
        return path.Count > 0 && path[0] == start ? path : [];
    }

    /// <summary>验证拓扑序合法性：所有边 u→v 都必须 u 排在 v 前面。</summary>
    internal static bool IsValidTopo(Graph g, List<int> order)
    {
        if (order.Count != g.NodeCount) return false;
        var pos = new int[g.NodeCount];
        for (var i = 0; i < order.Count; i++) pos[order[i]] = i;
        for (var u = 0; u < g.NodeCount; u++)
            foreach (var v in g.Neighbors(u))
                if (pos[u] >= pos[v]) return false;
        return true;
    }
}
