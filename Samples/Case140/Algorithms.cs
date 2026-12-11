using System.Text;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 140 题 · 二叉树四种遍历
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case140;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case140
{
    public static void Run()
    {
        var sb = new StringBuilder();

        //         1
        //        / \
        //       2   3
        //      / \   \
        //     4   5   6
        //        /
        //       7
        var root = new TreeNode(1)
        {
            Left = new TreeNode(2)
            {
                Left = new TreeNode(4),
                Right = new TreeNode(5) { Left = new TreeNode(7) },
            },
            Right = new TreeNode(3) { Right = new TreeNode(6) },
        };

        ShowCaptured(sb, "── 0. 先看清这棵树长什么样 ──");
        foreach (var line in DrawTree(root))
        ShowCaptured(sb, "  " + line);
        ShowCaptured(sb, "节点值：1 为根，2/3 为第二层，4/5/6 为第三层，7 挂在 5 的左边（第四层）。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 1. 四种遍历的递归写法：只差一行顺序 ──");
        ShowCaptured(sb, $"前序 Preorder  根→左→右：{string.Join(" ", Preorder(root))}");
        ShowCaptured(sb, $"中序 Inorder   左→根→右：{string.Join(" ", Inorder(root))}");
        ShowCaptured(sb, $"后序 Postorder 左→右→根：{string.Join(" ", Postorder(root))}");
        ShowCaptured(sb, $"层序 Level     逐层从左到右：{string.Join(" ", LevelOrder(root))}");
        ShowCaptured(sb, "前三种递归代码**完全一样**，唯一区别是 `visit(node)` 放在两次递归的哪个位置。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 前序：显式栈迭代 ──");
        ShowCaptured(sb, $"结果：{string.Join(" ", PreorderIterative(root))}");
        ShowCaptured(sb, "技巧：先压**右**孩子再压左孩子——栈是后进先出，这样左孩子才会先被处理。");
        ShowCaptured(sb, "这个「反着压」是迭代前序遍历最容易记反的地方。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 中序：一路向左压栈 ──");
        ShowCaptured(sb, $"结果：{string.Join(" ", InorderIterative(root))}");
        ShowCaptured(sb, "流程：能往左就往左（一路压栈）→ 弹出访问 → 转向右子树 → 重复。");
        ShowCaptured(sb, "中序迭代是三种里最不直观的，但它是理解「递归如何变成栈」的最佳教材。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 后序：双栈法 / 反转法 ──");
        ShowCaptured(sb, $"结果（反转法）：{string.Join(" ", PostorderIterative(root))}");
        ShowCaptured(sb, "巧妙做法：按「根→右→左」遍历（前序的镜像），再把结果整体反转，就是「左→右→根」。");
        ShowCaptured(sb, "比老老实实维护「上一个访问节点」的双栈法好写得多，推荐记住这个技巧。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 层序：Queue 逐层处理 ──");
        var levels = LevelOrderByLevel(root);
        for (var i = 0; i < levels.Count; i++)
            ShowCaptured(sb, $"  第 {i} 层：[{string.Join(", ", levels[i])}]");
        ShowCaptured(sb, "关键：每轮先记录 `queue.Count`，这个快照就是「当前层的节点数」，");
        ShowCaptured(sb, "循环这么多次就正好把一层处理完，下一层的节点自然被推到队尾。");
        ShowCaptured(sb, "这个 trick 是所有「按层处理」题目的模板。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 中序遍历 + BST = 有序序列 ──");
        var bst = new TreeNode(5)
        {
            Left = new TreeNode(3) { Left = new TreeNode(1), Right = new TreeNode(4) },
            Right = new TreeNode(8) { Left = new TreeNode(7) },
        };
        ShowCaptured(sb, $"BST 中序遍历：{string.Join(" ", Inorder(bst))}");
        ShowCaptured(sb, "这是二叉搜索树的定义性质，反过来也成立：中序有序 ⇒ 是 BST。");
        ShowCaptured(sb, "第 142 题会专门用它来验证 BST。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 三种遍历各能干什么 ──");
        var rows = new (string Order, string Pattern, string TypicalUse)[]
        {
            ("前序", "根→左→右", "复制/序列化树、打印目录结构、前缀表达式"),
            ("中序", "左→根→右", "BST 取有序序列、验证 BST、第 k 小元素"),
            ("后序", "左→右→根", "释放内存、算子树高度/节点数、后缀表达式"),
            ("层序", "逐层左右", "右视图、每层最大值、树的宽度、最短路径"),
        };
        ShowCaptured(sb, string.Format("{0,-8}{1,-14}{2}", "遍历", "顺序", "典型用途"));
        foreach (var (o, p, u) in rows)
        ShowCaptured(sb, string.Format("{0,-8}{1,-14}{2}", o, p, u));

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 递归 vs 迭代：什么时候必须用迭代 ──");
        ShowCaptured(sb, "递归深度 = 树高。平衡树高 log n，10 万个节点也只有 17 层，随便递归；");
        ShowCaptured(sb, "但**退化成链表的树**（每层只有一个孩子）高度 = n，1 万层就能把 .NET 默认栈打爆。");
        ShowCaptured(sb, "而且 StackOverflow 在 .NET 里 catch 不到，进程直接退出——所以生产代码里");
        ShowCaptured(sb, "遍历**不可信输入**的树（比如用户上传的 JSON）时，一律用显式栈或 Morris 遍历。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 一句话总结 ──");
        ShowCaptured(sb, "递归就是栈：你写的 `visit(root)` 和两次递归调用，编译器已经帮你压栈了。");
        ShowCaptured(sb, "能自己写出迭代版，说明你真的理解了执行顺序，而不是在背模板。");
    }

    internal sealed class TreeNode(int value)
        {
            public int Value { get; set; } = value;
            public TreeNode? Left { get; set; }
            public TreeNode? Right { get; set; }
        }

    internal static List<int> Preorder(TreeNode? root)
        {
            var result = new List<int>();
            Walk(root);
            return result;
            void Walk(TreeNode? node)
            {
                if (node is null) return;
                result.Add(node.Value);
                Walk(node.Left);
                Walk(node.Right);
            }
        }

    internal static List<int> Inorder(TreeNode? root)
        {
            var result = new List<int>();
            Walk(root);
            return result;
            void Walk(TreeNode? node)
            {
                if (node is null) return;
                Walk(node.Left);
                result.Add(node.Value);
                Walk(node.Right);
            }
        }

    internal static List<int> Postorder(TreeNode? root)
        {
            var result = new List<int>();
            Walk(root);
            return result;
            void Walk(TreeNode? node)
            {
                if (node is null) return;
                Walk(node.Left);
                Walk(node.Right);
                result.Add(node.Value);
            }
        }

    internal static List<int> LevelOrder(TreeNode? root)
        {
            var result = new List<int>();
            if (root is null) return result;
            var queue = new Queue<TreeNode>();
            queue.Enqueue(root);
            while (queue.Count > 0)
            {
                var node = queue.Dequeue();
                result.Add(node.Value);
                if (node.Left is not null) queue.Enqueue(node.Left);
                if (node.Right is not null) queue.Enqueue(node.Right);
            }
            return result;
        }

    /// <summary>层序并按层分组。</summary>
        internal static List<List<int>> LevelOrderByLevel(TreeNode? root)
        {
            var levels = new List<List<int>>();
            if (root is null) return levels;
            var queue = new Queue<TreeNode>();
            queue.Enqueue(root);
            while (queue.Count > 0)
            {
                var count = queue.Count;                     // ← 当前层节点数快照
                var level = new List<int>(count);
                for (var i = 0; i < count; i++)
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

    /// <summary>前序迭代：先压右再压左。</summary>
        internal static List<int> PreorderIterative(TreeNode? root)
        {
            var result = new List<int>();
            if (root is null) return result;
            var stack = new Stack<TreeNode>();
            stack.Push(root);
            while (stack.Count > 0)
            {
                var node = stack.Pop();
                result.Add(node.Value);
                if (node.Right is not null) stack.Push(node.Right);   // 先压右
                if (node.Left is not null) stack.Push(node.Left);     // 再压左 → 左先出
            }
            return result;
        }

    /// <summary>中序迭代：一路向左压栈，弹出后转右。</summary>
        internal static List<int> InorderIterative(TreeNode? root)
        {
            var result = new List<int>();
            var stack = new Stack<TreeNode>();
            var cur = root;
            while (cur is not null || stack.Count > 0)
            {
                while (cur is not null)
                {
                    stack.Push(cur);
                    cur = cur.Left;
                }
                cur = stack.Pop();
                result.Add(cur.Value);
                cur = cur.Right;
            }
            return result;
        }

    /// <summary>后序迭代：按「根→右→左」遍历后整体反转。</summary>
        internal static List<int> PostorderIterative(TreeNode? root)
        {
            var result = new List<int>();
            if (root is null) return result;
            var stack = new Stack<TreeNode>();
            stack.Push(root);
            while (stack.Count > 0)
            {
                var node = stack.Pop();
                result.Add(node.Value);
                if (node.Left is not null) stack.Push(node.Left);     // 先压左
                if (node.Right is not null) stack.Push(node.Right);   // 再压右 → 右先出
            }
            result.Reverse();
            return result;
        }

    /// <summary>把树画成 ASCII 图，便于对照遍历结果。</summary>
        internal static List<string> DrawTree(TreeNode? root)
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
