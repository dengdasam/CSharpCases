using System.Diagnostics;
using System.Text;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 148 题 · 并查集
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case148;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case148
{
    public static void Run()
    {
        var sb = new StringBuilder();

        ShowCaptured(sb, "── 1. 最小可用版：三个方法 ──");
        ShowCaptured(sb, "  int[] parent;                  // parent[i] = i 的父节点");
        ShowCaptured(sb, "  int Find(int x)                // 找根（带路径压缩）");
        ShowCaptured(sb, "  void Union(int a, int b)       // 合并两个集合");
        ShowCaptured(sb, "  bool Connected(int a, int b) => Find(a) == Find(b);");
        var dsu = new DisjointSet(10);
        ShowCaptured(sb, $"初始 10 个元素各自独立：{string.Join(" ", Enumerable.Range(0, 10))}");
        dsu.Union(0, 1); dsu.Union(2, 3); dsu.Union(1, 3); dsu.Union(5, 6);
        ShowCaptured(sb, "Union(0,1) Union(2,3) Union(1,3) Union(5,6) 之后：");
        ShowCaptured(sb, $"  {dsu.Describe()}");
        ShowCaptured(sb, "合并 {0,1,2,3} 成一个集合、{5,6} 一个集合，其余独立。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 连通性查询 ──");
        var queries = new (int A, int B)[] { (0, 3), (0, 5), (5, 6), (1, 2), (4, 9) };
        foreach (var (a, b) in queries)
            ShowCaptured(sb, $"  {a} 与 {b} 连通？{dsu.Connected(a, b),-6}（根分别是 {dsu.Find(a)} 和 {dsu.Find(b)}）");
        ShowCaptured(sb, "注意 Find 会顺带压缩路径——查一次之后树就变平了，后续查询更快。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 路径压缩做了什么 ──");
        var chain = new DisjointSet(8, usePathCompression: false);
        // 手工构造一条长链：0←1←2←3←4←5←6←7
        for (var i = 1; i < 8; i++) chain.ForceParent(i, i - 1);
        ShowCaptured(sb, $"不压缩时 parent = [{string.Join(", ", chain.ParentSnapshot())}]（8 号深度 7）");
        ShowCaptured(sb, $"  Find(7) 归一到根 {chain.Find(7)}");
        var compressed = new DisjointSet(8);
        for (var i = 1; i < 8; i++) compressed.ForceParent(i, i - 1);
        _ = compressed.Find(7);
        ShowCaptured(sb, $"压缩后   parent = [{string.Join(", ", compressed.ParentSnapshot())}]（7 号直接接根 0）");
        ShowCaptured(sb, "路径压缩的代价是「改父指针」，收益是「以后所有查询都 O(1)」——绝对划算。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 按秩合并：矮树挂高树下 ──");
        // 关键：Union(a,b) 总是把 b 的根挂到 a 的根下。
        // 若依次 Union(1,0) Union(2,1) Union(3,2)...，每个新节点都挂到「当前根」下，会长成一条链。
        var noRank = new DisjointSet(16, usePathCompression: false, useRank: false);
        var withRank = new DisjointSet(16, usePathCompression: false, useRank: true);
        for (var i = 1; i < 16; i++)
        {
            noRank.Union(i, i - 1);
            withRank.Union(i, i - 1);
        }
        ShowCaptured(sb, "  依次 Union(1,0) Union(2,1) Union(3,2) ... Union(15,14)");
        ShowCaptured(sb, $"  不用秩：最大树高 {noRank.MaxDepth()}  ← 每个新节点都挂在根下面，串成一条链");
        ShowCaptured(sb, $"  用秩：  最大树高 {withRank.MaxDepth()}  ← 矮树挂高树下，高度 ~ log₂16 = 4");
        ShowCaptured(sb, "不按秩合并，「单向合并」会长出一条链——退化成 O(n) 的链表，Find 变 O(n)。");
        ShowCaptured(sb, "（这里关掉了路径压缩，才看得见树高差异；两个优化同时开时树高会一直是 1~2。）");
        ShowCaptured(sb, "另一个坑：这里的 Find 必须用**迭代**写——链长 16 用递归没事，");
        ShowCaptured(sb, "但链长 2 万层就直接 StackOverflow，而「没路径压缩的长链」正是并查集真实会遇到的形态。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 实战：判断无向图里的环 ──");
        var edges = new (int U, int V)[] { (0, 1), (1, 2), (2, 3), (3, 0), (4, 5) };
        ShowCaptured(sb, $"边集：{string.Join(" ", edges.Select(e => $"({e.U},{e.V})"))}");
        var (hasCycle, cycleEdge) = FindCycle(6, edges);
        ShowCaptured(sb, $"  有环？{hasCycle}（在边 ({cycleEdge.U},{cycleEdge.V}) 处检测到）");
        ShowCaptured(sb, "原理：逐条加边，若两端**已经连通**，说明这条边必然成环。");
        ShowCaptured(sb, "这是 Kruskal 最小生成树的核心判据，比 DFS 判环简单得多。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 实战：岛屿数量 / 连通块计数 ──");
        int[][] grid =
        [
            [1, 1, 0, 0, 0],
            [1, 1, 0, 0, 0],
            [0, 0, 1, 0, 0],
            [0, 0, 0, 1, 1],
        ];
        foreach (var row in grid)
        ShowCaptured(sb, "  " + string.Join(" ", row));
        ShowCaptured(sb, $"  岛屿数量 = {CountIslands(grid)}（DFS 洪水填充）");
        ShowCaptured(sb, "这题用 DFS 更自然；但如果数据是**流式**来的（边一条条到达），并查集才是唯一选择。");
        ShowCaptured(sb, "这就是并查集的核心优势：**支持在线动态加边**，而 DFS 每次都要重跑。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 性能：路径压缩 + 按秩合并 vs 朴素版 ──");
        const int N = 30_000;
        const int M = 60_000;
        var rnd = new Random(48);
        var ops = new (int A, int B)[M];
        for (var i = 0; i < M; i++) ops[i] = (rnd.Next(N), rnd.Next(N));

        var sw = Stopwatch.StartNew();
        var fast = new DisjointSet(N, usePathCompression: true, useRank: true);
        foreach (var (a, b) in ops) fast.Union(a, b);
        var tFast = sw.Elapsed.TotalMilliseconds;
        var rootsFast = fast.CountRoots();

        sw.Restart();
        var naive = new DisjointSet(N, usePathCompression: false, useRank: false);
        foreach (var (a, b) in ops) naive.Union(a, b);
        var tNaive = sw.Elapsed.TotalMilliseconds;
        var rootsNaive = naive.CountRoots();

        ShowCaptured(sb, $"  {N:N0} 个元素，{M:N0} 次 Union（随机端点）：");
        ShowCaptured(sb, $"    路径压缩 + 按秩  {tFast,9:F1} ms   连通块 {rootsFast}");
        ShowCaptured(sb, $"    朴素（无优化）     {tNaive,9:F1} ms   连通块 {rootsNaive}");
        ShowCaptured(sb, $"    加速比 {tNaive / Math.Max(tFast, 0.001):F1}×，结果一致：{rootsFast == rootsNaive}");
        ShowCaptured(sb, "说明：数据量再放大 10 倍，朴素版会从「慢」变成「跑不完」——它退化成了 O(n) 的单链。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 并查集的变体 ──");
        var rows = new (string Variant, string Extra, string Use)[]
        {
            ("带权并查集", "parent 同时存「到父的距离」", "食物链、等式方程可满足性"),
            ("可撤销并查集", "用栈记录每次修改", "线段树分治、离线动态连通性"),
            ("带计数并查集", "size[] 记录集合大小", "最大连通块、朋友圈人数"),
            ("二维并查集", "坐标压成一维下标", "网格连通性问题"),
        };
        ShowCaptured(sb, string.Format("{0,-16}{1,-30}{2}", "变体", "额外维护", "典型题目"));
        foreach (var (v, e, u) in rows)
        ShowCaptured(sb, string.Format("{0,-16}{1,-30}{2}", v, e, u));

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 什么时候别用并查集 ──");
        ShowCaptured(sb, "① 需要**删除**边 → 并查集不支持，用动态连通性算法或 LCT；");
        ShowCaptured(sb, "② 需要**枚举**连通块内的所有元素 → 得额外维护成员列表，不如直接 BFS；");
        ShowCaptured(sb, "③ 需要**方向**信息（有向图可达性）→ 用拓扑排序或强连通分量；");
        ShowCaptured(sb, "④ 需要求**路径本身**（不只是连通性）→ 用 BFS/DFS 记录前驱。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 10. 一句话总结 ──");
        ShowCaptured(sb, "并查集是「用两个指针换来接近 O(1) 的连通性查询」——牺牲了结构信息，换来了极致速度。");
        ShowCaptured(sb, "写的时候两个优化都加上，代码只多五行，性能差几十倍。");
    }

    /// <summary>标准并查集，可开关两个优化以便对比教学。</summary>
        internal sealed class DisjointSet
        {
            private readonly int[] _parent;
            private readonly int[] _rank;
            private readonly int[] _size;
            private readonly bool _usePathCompression;
            private readonly bool _useRank;

            public DisjointSet(int n, bool usePathCompression = true, bool useRank = true)
            {
                _parent = new int[n];
                _rank = new int[n];
                _size = new int[n];
                for (var i = 0; i < n; i++) { _parent[i] = i; _size[i] = 1; }
                _usePathCompression = usePathCompression;
                _useRank = useRank;
            }

            public int Find(int x)
            {
                if (!_usePathCompression)
                {
                    while (_parent[x] != x) x = _parent[x];       // 迭代找根，避免长链爆栈
                    return x;
                }
                // 两趟迭代法：先找根，再把路径上所有节点直接挂到根上
                var root = x;
                while (_parent[root] != root) root = _parent[root];
                while (_parent[x] != root)
                {
                    var next = _parent[x];
                    _parent[x] = root;
                    x = next;
                }
                return root;
            }

            public bool Union(int a, int b)
            {
                var ra = Find(a);
                var rb = Find(b);
                if (ra == rb) return false;                 // 已连通，说明成环

                if (_useRank)
                {
                    if (_rank[ra] < _rank[rb]) (ra, rb) = (rb, ra);
                    _parent[rb] = ra;
                    if (_rank[ra] == _rank[rb]) _rank[ra]++;
                }
                else
                {
                    _parent[rb] = ra;
                }
                _size[ra] += _size[rb];
                return true;
            }

            public bool Connected(int a, int b) => Find(a) == Find(b);

            public int CountRoots()
            {
                var count = 0;
                for (var i = 0; i < _parent.Length; i++) if (Find(i) == i) count++;
                return count;
            }

            public int SetSize(int x) => _size[Find(x)];

            public int MaxDepth()
            {
                var max = 0;
                for (var i = 0; i < _parent.Length; i++)
                {
                    var depth = 0;
                    var cur = i;
                    var guard = 0;
                    while (_parent[cur] != cur && guard++ <= _parent.Length)   // 直接沿 parent 走，不经过 Find（避免压缩污染）
                    {
                        cur = _parent[cur];
                        depth++;
                    }
                    max = Math.Max(max, depth);
                }
                return max;
            }

            internal void ForceParent(int child, int parent) => _parent[child] = parent;

            internal int[] ParentSnapshot() => (int[])_parent.Clone();

            public string Describe()
            {
                var groups = Enumerable.Range(0, _parent.Length)
                    .GroupBy(i => Find(i))
                    .OrderBy(g => g.Key)
                    .Select(g => "{" + string.Join(",", g.OrderBy(x => x)) + "}");
                return string.Join(" ", groups);
            }
        }

    /// <summary>无向图判环，返回 (是否有环, 成环的那条边)。</summary>
        internal static (bool HasCycle, (int U, int V) Edge) FindCycle(int nodeCount, (int U, int V)[] edges)
        {
            var dsu = new DisjointSet(nodeCount);
            foreach (var (u, v) in edges)
                if (!dsu.Union(u, v)) return (true, (u, v));
            return (false, (-1, -1));
        }

    /// <summary>网格岛屿数量（DFS 洪水填充）。</summary>
        internal static int CountIslands(int[][] grid)
        {
            if (grid.Length == 0) return 0;
            var rows = grid.Length;
            var cols = grid[0].Length;
            var visited = new bool[rows, cols];
            var count = 0;
            for (var r = 0; r < rows; r++)
                for (var c = 0; c < cols; c++)
                {
                    if (grid[r][c] != 1 || visited[r, c]) continue;
                    count++;
                    Flood(r, c);
                }
            return count;

            void Flood(int r, int c)
            {
                if (r < 0 || r >= rows || c < 0 || c >= cols) return;
                if (grid[r][c] != 1 || visited[r, c]) return;
                visited[r, c] = true;
                Flood(r + 1, c);
                Flood(r - 1, c);
                Flood(r, c + 1);
                Flood(r, c - 1);
            }
        }
}
