using System.Text;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 142 题 · 二叉搜索树
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case142;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case142
{
    public static void Run()
    {
        var sb = new StringBuilder();

        ShowCaptured(sb, "── 1. 插入：靠比较一路往下走 ──");
        var bst = new Bst();
        foreach (var v in new[] { 50, 30, 70, 20, 40, 60, 80 }) bst.Insert(v);
        ShowCaptured(sb, $"依次插入 50,30,70,20,40,60,80");
        ShowCaptured(sb, $"中序遍历：{string.Join(" ", bst.Inorder())}");
        ShowCaptured(sb, "中序有序 = BST 的定义性质。插入本质就是「按大小找到空位」。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 查找：每步排除一半 ──");
        foreach (var v in new[] { 40, 45, 80, 10 })
        {
            var found = bst.Contains(v);
            ShowCaptured(sb, $"  查找 {v,2} → {(found ? "找到" : "没有")}（比较 {bst.LastSearchSteps} 次）");
        }
        ShowCaptured(sb, "平衡时树高 log n，所以查找是 O(log n)——这是 BST 存在的全部意义。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 删除：三种情况 ──");
        ShowCaptured(sb, $"删除前中序：{string.Join(" ", bst.Inorder())}");
        ShowCaptured(sb, $"删除 20（叶子节点）→ 直接摘掉：{string.Join(" ", DeleteAndShow(bst, 20))}");
        ShowCaptured(sb, $"删除 30（只有一个孩子）→ 孩子顶上：{string.Join(" ", DeleteAndShow(bst, 30))}");
        var bst2 = new Bst();
        foreach (var v in new[] { 50, 30, 70, 20, 40, 60, 80 }) bst2.Insert(v);
        ShowCaptured(sb, $"删除 50（有两个孩子）→ 用后继（右子树最小值 60）替换：{string.Join(" ", DeleteAndShow(bst2, 50))}");
        ShowCaptured(sb, "三种情况：叶子直接删、单孩子顶上、双孩子找**右子树最小值**（或左子树最大值）替换。");
        ShowCaptured(sb, "这个「找后继替换」保证删除后仍然满足 BST 性质。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 验证 BST：99% 的人第一次都写错 ──");
        var good = new Bst();
        foreach (var v in new[] { 5, 3, 8, 1, 4, 7 }) good.Insert(v);
        ShowCaptured(sb, $"合法 BST：{string.Join(" ", good.Inorder())}");

        // 手工造一棵「父子关系都对，但整体不是 BST」的树
        //        10
        //       /  \
        //      5    15
        //       \
        //        12   ← 12 比 10 大，却挂在左子树
        var fake = new TreeNode(10)
        {
            Left = new TreeNode(5) { Right = new TreeNode(12) },
            Right = new TreeNode(15),
        };
        ShowCaptured(sb, "非法 BST（12 比根 10 大，却挂在左子树里）：");
        foreach (var line in Draw(fake))
        ShowCaptured(sb, "  " + line);
        ShowCaptured(sb, $"  只看父子关系：{(CheckLocalOnly(fake) ? "判为合法 ✘ 错了" : "判为非法")}");
        ShowCaptured(sb, $"  用上下界约束：{(IsValidBst(fake, null, null) ? "判为合法 ✘" : "判为非法 ✔ 正确")}");
        ShowCaptured(sb, "错误写法只比较 `node.Left.Value < node.Value`，但 12 < 15 且 12 > 10 才是关键——");
        ShowCaptured(sb, "正确做法是给每个节点带**上下界**，递归时把祖先的约束一起传下去。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 另一个验证思路：中序必须严格递增 ──");
        ShowCaptured(sb, $"  合法树中序：[{string.Join(", ", good.Inorder())}] → 严格递增？{IsStrictlyIncreasing(good.Inorder())}");
        var fakeList = new List<int>();
        CollectInorder(fake, fakeList);
        ShowCaptured(sb, $"  非法树中序：[{string.Join(", ", fakeList)}] → 严格递增？{IsStrictlyIncreasing(fakeList)}");
        ShowCaptured(sb, "中序法更简单，只要「上一个访问值 < 当前值」就继续，否则立刻返回 false。");
        ShowCaptured(sb, "生产代码里推荐中序法——好写、好懂、不易错。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 找第 k 小 / 前驱后继 ──");
        var bst3 = new Bst();
        foreach (var v in new[] { 50, 30, 70, 20, 40, 60, 80 }) bst3.Insert(v);
        var sorted = bst3.Inorder();
        ShowCaptured(sb, $"树中序：{string.Join(" ", sorted)}");
        foreach (var k in new[] { 1, 3, 7 })
            ShowCaptured(sb, $"  第 {k} 小 = {KthSmallest(bst3.Root, k)}");
        ShowCaptured(sb, "第 k 小：中序遍历，数到第 k 个就停——不用真的排序，O(h + k)。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 最坏情况：有序数据插入会退化成链表 ──");
        var degenerated = new Bst();
        foreach (var v in new[] { 10, 20, 30, 40, 50, 60 }) degenerated.Insert(v);
        ShowCaptured(sb, $"依次插入 10,20,30,40,50,60（升序）");
        foreach (var line in Draw(degenerated.Root))
        ShowCaptured(sb, "  " + line);
        ShowCaptured(sb, $"  树高 = {Height(degenerated.Root)}（节点数 6，理想情况应该是 3）");
        ShowCaptured(sb, $"  查找 60 需要比较 {CountSteps(degenerated.Root, 60)} 次 —— 退化成 O(n)");
        ShowCaptured(sb, "这就是为什么真实实现都用**自平衡** BST（AVL / 红黑树），");
        ShowCaptured(sb, "它们在插入后旋转，保证树高恒为 O(log n)。.NET 的 SortedSet&lt;T&gt; 就是红黑树。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 用 .NET 现成的有序容器 ──");
        var set = new SortedSet<int> { 50, 30, 70, 20, 40 };
        ShowCaptured(sb, $"SortedSet<int>：{string.Join(" ", set)}");
        ShowCaptured(sb, $"  Min = {set.Min}，Max = {set.Max}");
        ShowCaptured(sb, $"  GetViewBetween(25, 60) = [{string.Join(" ", set.GetViewBetween(25, 60))}]");
        var dict = new SortedDictionary<string, int> { ["banana"] = 2, ["apple"] = 1, ["cherry"] = 3 };
        ShowCaptured(sb, $"SortedDictionary 键有序遍历：{string.Join(", ", dict.Select(kv => $"{kv.Key}={kv.Value}"))}");
        ShowCaptured(sb, "不用手写 BST 也能拿到有序容器：SortedSet / SortedDictionary 都是红黑树实现，");
        ShowCaptured(sb, "`GetViewBetween` 还能直接做范围查询——这是手写 BST 很难一次写对的功能。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 一句话总结 ──");
        ShowCaptured(sb, "BST = 有序数组 + 二分查找的链式实现：查找 O(log n)，但插入要保持平衡才有意义。");
        ShowCaptured(sb, "手写 BST 的唯一理由是**理解原理**，真实项目用 SortedSet / SortedDictionary。");
        ShowCaptured(sb, "验证 BST 请用中序法，别用父子比较法。");
    }

    internal sealed class TreeNode(int value)
        {
            public int Value { get; set; } = value;
            public TreeNode? Left { get; set; }
            public TreeNode? Right { get; set; }
        }

    /// <summary>手写二叉搜索树（非平衡）。</summary>
        internal sealed class Bst
        {
            public TreeNode? Root { get; private set; }
            public int LastSearchSteps { get; private set; }

            public void Insert(int value)
            {
                if (Root is null) { Root = new TreeNode(value); return; }
                var cur = Root;
                while (true)
                {
                    if (value == cur.Value) return;                // 已存在则不重复插入
                    if (value < cur.Value)
                    {
                        if (cur.Left is null) { cur.Left = new TreeNode(value); return; }
                        cur = cur.Left;
                    }
                    else
                    {
                        if (cur.Right is null) { cur.Right = new TreeNode(value); return; }
                        cur = cur.Right;
                    }
                }
            }

            public bool Contains(int value)
            {
                var steps = 0;
                var cur = Root;
                while (cur is not null)
                {
                    steps++;
                    if (value == cur.Value) { LastSearchSteps = steps; return true; }
                    cur = value < cur.Value ? cur.Left : cur.Right;
                }
                LastSearchSteps = steps;
                return false;
            }

            public bool Delete(int value)
            {
                var deleted = false;
                Root = DeleteNode(Root, value, ref deleted);
                return deleted;
            }

            private static TreeNode? DeleteNode(TreeNode? node, int value, ref bool deleted)
            {
                if (node is null) return null;
                if (value < node.Value) { node.Left = DeleteNode(node.Left, value, ref deleted); return node; }
                if (value > node.Value) { node.Right = DeleteNode(node.Right, value, ref deleted); return node; }

                deleted = true;
                if (node.Left is null) return node.Right;          // 叶子或只有右孩子
                if (node.Right is null) return node.Left;          // 只有左孩子
                var successor = node.Right;                        // 双孩子：找右子树最小值
                while (successor.Left is not null) successor = successor.Left;
                node.Value = successor.Value;
                var ignored = true;
                node.Right = DeleteNode(node.Right, successor.Value, ref ignored);
                return node;
            }

            public List<int> Inorder()
            {
                var list = new List<int>();
                CollectInorder(Root, list);
                return list;
            }
        }

    internal static void CollectInorder(TreeNode? node, List<int> list)
        {
            if (node is null) return;
            CollectInorder(node.Left, list);
            list.Add(node.Value);
            CollectInorder(node.Right, list);
        }

    internal static List<int> DeleteAndShow(Bst tree, int value)
        {
            tree.Delete(value);
            return tree.Inorder();
        }

    /// <summary>正确的 BST 验证：带上下界递归。</summary>
        internal static bool IsValidBst(TreeNode? node, int? min, int? max)
        {
            if (node is null) return true;
            if (min is not null && node.Value <= min) return false;
            if (max is not null && node.Value >= max) return false;
            return IsValidBst(node.Left, min, node.Value) && IsValidBst(node.Right, node.Value, max);
        }

    /// <summary>错误示范：只比较父子关系。</summary>
        internal static bool CheckLocalOnly(TreeNode? node)
        {
            if (node is null) return true;
            if (node.Left is not null && node.Left.Value >= node.Value) return false;
            if (node.Right is not null && node.Right.Value <= node.Value) return false;
            return CheckLocalOnly(node.Left) && CheckLocalOnly(node.Right);
        }

    internal static bool IsStrictlyIncreasing(List<int> values)
        {
            for (var i = 1; i < values.Count; i++)
                if (values[i] <= values[i - 1]) return false;
            return true;
        }

    internal static int KthSmallest(TreeNode? root, int k)
        {
            var stack = new Stack<TreeNode>();
            var cur = root;
            while (cur is not null || stack.Count > 0)
            {
                while (cur is not null) { stack.Push(cur); cur = cur.Left; }
                cur = stack.Pop();
                if (--k == 0) return cur.Value;
                cur = cur.Right;
            }
            return -1;
        }

    internal static int Height(TreeNode? node) =>
            node is null ? 0 : 1 + Math.Max(Height(node.Left), Height(node.Right));

    internal static int CountSteps(TreeNode? root, int target)
    {
        var steps = 0;
        var cur = root;
        while (cur is not null)
        {
            steps++;
            if (cur.Value == target) return steps;
            cur = target < cur.Value ? cur.Left : cur.Right;
        }
        return steps;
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
