using System.Text;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 141 题 · 层序遍历进阶
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case141;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case141
{
    public static void Run()
    {
        var sb = new StringBuilder();

        //          1
        //       /     \
        //      2       3
        //     / \     / \
        //    4   5   6   7
        //       /       /
        //      8       9
        var root = new TreeNode(1)
        {
            Left = new TreeNode(2)
            {
                Left = new TreeNode(4),
                Right = new TreeNode(5) { Left = new TreeNode(8) },
            },
            Right = new TreeNode(3)
            {
                Left = new TreeNode(6),
                Right = new TreeNode(7) { Left = new TreeNode(9) },
            },
        };

        ShowCaptured(sb, "── 0. 这棵树的结构 ──");
        foreach (var line in Draw(root))
        ShowCaptured(sb, "  " + line);

        ShowCaptured(sb);
        ShowCaptured(sb, "── 1. 基础模板：按层分组 ──");
        var levels = LevelOrderByLevel(root);
        for (var i = 0; i < levels.Count; i++)
            ShowCaptured(sb, $"  第 {i} 层：[{string.Join(", ", levels[i])}]");
        ShowCaptured(sb, "模板骨架永远是这三行：");
        ShowCaptured(sb, "    var n = queue.Count;              // ← 当前层快照");
        ShowCaptured(sb, "    for (int i = 0; i < n; i++) { ... }  // ← 只处理这一层的 n 个");
        ShowCaptured(sb, "漏掉这行快照，就成了普通 BFS，层的信息全丢了。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 右视图：每层最后一个 ──");
        ShowCaptured(sb, $"右视图：[{string.Join(", ", RightSideView(root))}]");
        ShowCaptured(sb, "从右边看，每层只能看到最右的节点。有层分组后，取每层最后一个即可。");
        ShowCaptured(sb, "另一个思路：BFS 时每层最后出队的那个节点就是答案——不用存整层，省内存。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 左视图对比 ──");
        ShowCaptured(sb, $"左视图：[{string.Join(", ", LeftSideView(root))}]");
        ShowCaptured(sb, "只有四个节点的树，左右视图就已经明显不同——这说明「视图」不是树的骨架，而是投影。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 每层最大值 / 平均值 ──");
        var maxes = LevelMax(root);
        var avgs = LevelAverage(root);
        for (var i = 0; i < levels.Count; i++)
            ShowCaptured(sb, $"  第 {i} 层：最大 {maxes[i],2}，平均 {avgs[i]:F2}（{levels[i].Count} 个节点）");
        ShowCaptured(sb, "这是 LeetCode 515 / 637，同一模板的两个变体，只换聚合函数。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 锯齿形遍历（Zigzag）──");
        var zigzag = ZigzagLevelOrder(root);
        for (var i = 0; i < zigzag.Count; i++)
            ShowCaptured(sb, $"  第 {i} 层{(i % 2 == 0 ? "（左→右）" : "（右→左）")}：[{string.Join(", ", zigzag[i])}]");
        ShowCaptured(sb, "实现只需一行：偶数层 `Add`，奇数层 `Insert(0, x)`。");
        ShowCaptured(sb, "（用 Insert(0) 是 O(n²) 但 n 是层宽；要严谨就用 LinkedList 或最后 Reverse。）");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 树的最大宽度（含空节点）──");
        var (maxWidth, widthLevel) = MaxWidthWithNulls(root);
        ShowCaptured(sb, $"最大宽度 = {maxWidth}（出现在第 {widthLevel} 层）");
        ShowCaptured(sb, "这题有个坑：宽度算的是「最左和最右非空节点之间的位置数」，要把空位也算进去。");
        ShowCaptured(sb, "做法：队列里存 `(节点, 位置下标)`，位置按完全二叉树编号（左 2i，右 2i+1），");
        ShowCaptured(sb, "每层宽度 = 末位置 - 首位置 + 1。这是 LeetCode 662，用层序做最自然。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 最小深度（第一次遇到叶子就返回）──");
        ShowCaptured(sb, $"最小深度 = {MinDepth(root)}");
        ShowCaptured(sb, $"（最大深度 = {MaxDepth(root)}，两者差 {MaxDepth(root) - MinDepth(root)}）");
        ShowCaptured(sb, "BFS 求最小深度可以提前终止：一遇到叶子节点，当前层数就是答案。");
        ShowCaptured(sb, "DFS 必须遍历完整棵树才能确定最小值——这是 BFS 相对 DFS 的唯一明显优势。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 连接同层相邻节点（填充 next 指针）──");
        ShowCaptured(sb, $"每层链：[{string.Join(" | ", ConnectNextLevel(root).Select(ShowChain))}]");
        ShowCaptured(sb, "这就是 LeetCode 116「填充每个节点的下一个右侧节点指针」。");
        ShowCaptured(sb, "层序写法最直白：每层除了最后一个，全都指向下一个。");
        ShowCaptured(sb, "（进阶版要求 O(1) 空间，得用「已建立的 next 链」来当队列，是真正的高级技巧。）");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 层序 vs 深度优先：怎么选 ──");
        var rows = new (string Need, string Choice, string Why)[]
        {
            ("按层统计/分组", "BFS 层序", "天然按层推进，一个 count 快照搞定"),
            ("最短路径/最小深度", "BFS", "首次到达即最优，可提前终止"),
            ("路径枚举/回溯", "DFS", "需要维护完整路径栈"),
            ("子树聚合值", "DFS 后序", "先算孩子再算自己"),
            ("空间复杂度", "DFS 通常更省", "BFS 队列宽度可达 n/2，DFS 栈深只有树高"),
        };
        ShowCaptured(sb, string.Format("{0,-24}{1,-14}{2}", "需求", "选择", "原因"));
        foreach (var (n, c, w) in rows)
        ShowCaptured(sb, string.Format("{0,-24}{1,-14}{2}", n, c, w));

        ShowCaptured(sb);
        ShowCaptured(sb, "── 10. 一句话总结 ──");
        ShowCaptured(sb, "层序 = `Queue + 层快照`。记住 `int n = queue.Count` 这一行，");
        ShowCaptured(sb, "LeetCode 上至少 30 道二叉树题都能直接套出来。");
    }

    internal sealed class TreeNode(int value)
        {
            public int Value { get; set; } = value;
            public TreeNode? Left { get; set; }
            public TreeNode? Right { get; set; }
            public TreeNode? Next { get; set; }          // 专供第 8 节用
        }

    internal static List<List<int>> LevelOrderByLevel(TreeNode? root)
        {
            var levels = new List<List<int>>();
            if (root is null) return levels;
            var queue = new Queue<TreeNode>();
            queue.Enqueue(root);
            while (queue.Count > 0)
            {
                var n = queue.Count;
                var level = new List<int>(n);
                for (var i = 0; i < n; i++)
                {
                    var node = queue.Dequeue();
                    level.Add(node.Value);
                    if (node.Left is not null) queue.Enqueue(node.Left);
                    if (node.Right is not null) queue.Enqueue(node.Right);
                }
                levels.Add(level);
            }
            return levels;
        }

    internal static List<int> RightSideView(TreeNode? root)
        {
            var result = new List<int>();
            if (root is null) return result;
            var queue = new Queue<TreeNode>();
            queue.Enqueue(root);
            while (queue.Count > 0)
            {
                var n = queue.Count;
                for (var i = 0; i < n; i++)
                {
                    var node = queue.Dequeue();
                    if (i == n - 1) result.Add(node.Value);       // 只取最后一个
                    if (node.Left is not null) queue.Enqueue(node.Left);
                    if (node.Right is not null) queue.Enqueue(node.Right);
                }
            }
            return result;
        }

    internal static List<int> LeftSideView(TreeNode? root)
        {
            var result = new List<int>();
            if (root is null) return result;
            var queue = new Queue<TreeNode>();
            queue.Enqueue(root);
            while (queue.Count > 0)
            {
                var n = queue.Count;
                for (var i = 0; i < n; i++)
                {
                    var node = queue.Dequeue();
                    if (i == 0) result.Add(node.Value);            // 只取第一个
                    if (node.Left is not null) queue.Enqueue(node.Left);
                    if (node.Right is not null) queue.Enqueue(node.Right);
                }
            }
            return result;
        }

    internal static List<int> LevelMax(TreeNode? root) => LevelOrderByLevel(root).Select(l => l.Max()).ToList();

    internal static List<double> LevelAverage(TreeNode? root) => LevelOrderByLevel(root).Select(l => l.Average()).ToList();

    internal static List<List<int>> ZigzagLevelOrder(TreeNode? root)
    {
        var result = new List<List<int>>();
        if (root is null) return result;
        var queue = new Queue<TreeNode>();
        queue.Enqueue(root);
        var leftToRight = true;
        while (queue.Count > 0)
        {
            var n = queue.Count;
            var level = new List<int>(n);
            for (var i = 0; i < n; i++)
            {
                var node = queue.Dequeue();
                if (leftToRight) level.Add(node.Value);
                else level.Insert(0, node.Value);
                if (node.Left is not null) queue.Enqueue(node.Left);
                if (node.Right is not null) queue.Enqueue(node.Right);
            }
            result.Add(level);
            leftToRight = !leftToRight;
        }
        return result;
    }

    /// <summary>含空位的最大宽度，返回 (宽度, 层号)。</summary>
        internal static (int Width, int Level) MaxWidthWithNulls(TreeNode? root)
        {
            if (root is null) return (0, 0);
            var best = (Width: 0, Level: 0);
            var queue = new Queue<(TreeNode Node, long Pos)>();
            queue.Enqueue((root, 0L));
            var level = 0;
            while (queue.Count > 0)
            {
                var n = queue.Count;
                var first = queue.Peek().Pos;
                long last = first;
                for (var i = 0; i < n; i++)
                {
                    var (node, pos) = queue.Dequeue();
                    last = pos;
                    if (node.Left is not null) queue.Enqueue((node.Left, pos * 2));
                    if (node.Right is not null) queue.Enqueue((node.Right, pos * 2 + 1));
                }
                var width = (int)(last - first + 1);
                if (width > best.Width) best = (width, level);
                level++;
            }
            return best;
        }

    internal static int MinDepth(TreeNode? root)
        {
            if (root is null) return 0;
            var queue = new Queue<(TreeNode Node, int Depth)>();
            queue.Enqueue((root, 1));
            while (queue.Count > 0)
            {
                var (node, depth) = queue.Dequeue();
                if (node.Left is null && node.Right is null) return depth;   // 首次遇叶子即最优
                if (node.Left is not null) queue.Enqueue((node.Left, depth + 1));
                if (node.Right is not null) queue.Enqueue((node.Right, depth + 1));
            }
            return 0;
        }

    internal static int MaxDepth(TreeNode? root) =>
            root is null ? 0 : 1 + Math.Max(MaxDepth(root.Left), MaxDepth(root.Right));

    /// <summary>把每层的节点用 Next 串起来，返回每层的链表头。</summary>
    internal static List<TreeNode> ConnectNextLevel(TreeNode? root)
    {
        var heads = new List<TreeNode>();
        if (root is null) return heads;
        var queue = new Queue<TreeNode>();
        queue.Enqueue(root);
        while (queue.Count > 0)
        {
            var n = queue.Count;
            TreeNode? prev = null;
            TreeNode? head = null;
            for (var i = 0; i < n; i++)
            {
                var node = queue.Dequeue();
                head ??= node;
                if (prev is not null) prev.Next = node;
                prev = node;
                if (node.Left is not null) queue.Enqueue(node.Left);
                if (node.Right is not null) queue.Enqueue(node.Right);
            }
            heads.Add(head!);
        }
        return heads;
    }

    internal static string ShowChain(TreeNode? head)
        {
            var parts = new List<string>();
            var cur = head;
            var guard = 0;
            while (cur is not null && guard++ < 50)
            {
                parts.Add(cur.Value.ToString());
                cur = cur.Next;
            }
            return string.Join("→", parts);
        }

    internal static List<string> Draw(TreeNode? root)
        {
            var lines = new List<string>();
            Build(root, "", "");
            return lines;

            void Build(TreeNode? node, string prefix, string childPrefix)
            {
                if (node is null) return;
                lines.Add($"{prefix}{node.Value}");
                if (node.Left is not null && node.Right is not null)
                {
                    Build(node.Left, childPrefix + "├─ L: ", childPrefix + "│      ");
                    Build(node.Right, childPrefix + "└─ R: ", childPrefix + "       ");
                }
                else
                {
                    Build(node.Left, childPrefix + "└─ L: ", childPrefix + "       ");
                    Build(node.Right, childPrefix + "└─ R: ", childPrefix + "       ");
                }
            }
        }
}
