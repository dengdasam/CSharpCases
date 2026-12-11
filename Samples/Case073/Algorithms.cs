using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 073 题 · 反向输出链表
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case073;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case073
{
    private sealed class Node(int value)
    {
        public int Value { get; } = value;
        public Node? Next { get; set; }
    }

    public static void Run()
        {
            var sb = new System.Text.StringBuilder();

            Node? head = null;
            foreach (var v in new[] { 1, 2, 3, 4, 5 })
                head = new Node(v) { Next = head };   // 头插，得到 5,4,3,2,1
            // 上面的写法太绕，这里重建一个 1→2→3→4→5
            head = null;
            for (var v = 5; v >= 1; v--) head = new Node(v) { Next = head };

            ShowCaptured(sb, $"原链表：{Walk(head)}");

            // 方式 1：只说倒序输出，不改结构
            ShowCaptured(sb, $"方式 1 · 栈倒序输出：{WalkByStack(head)}");

            // 方式 2：递归
            ShowCaptured(sb, $"方式 2 · 递归倒序：  {WalkRecursive(head)}");

            // 方式 3：真反转
            var reversed = Reverse(head);
            ShowCaptured(sb, $"方式 3 · 反转指针：  {Walk(reversed)}");

            // 反转两次应该回到原样
            var back = Reverse(reversed);
            ShowCaptured(sb, $"再反转一次回到：    {Walk(back)}（验证可逆）");

            ShowCaptured(sb);
            ShowCaptured(sb, "三指针反转的核心（必须存住 next，否则丢链）：");
            ShowCaptured(sb, "  Node? prev = null, cur = head;");
            ShowCaptured(sb, "  while (cur is not null)");
            ShowCaptured(sb, "  {");
            ShowCaptured(sb, "      var next = cur.Next;   // 1. 先存下一节点");
            ShowCaptured(sb, "      cur.Next = prev;       // 2. 当前节点掉头");
            ShowCaptured(sb, "      prev = cur;            // 3. prev 前进");
            ShowCaptured(sb, "      cur = next;            // 4. cur 前进");
            ShowCaptured(sb, "  }");
            ShowCaptured(sb, "  return prev;               // 新头");

            ShowCaptured(sb);
            ShowCaptured(sb, "递归版只有两行但会占 O(n) 调用栈；万级节点请用迭代版。");
        }

    private static string Walk(Node? head)
        {
            var parts = new List<int>();
            for (var cur = head; cur is not null; cur = cur.Next) parts.Add(cur.Value);
            return "[" + string.Join(" → ", parts) + "]";
        }

    private static string WalkByStack(Node? head)
        {
            var stack = new Stack<int>();
            for (var cur = head; cur is not null; cur = cur.Next) stack.Push(cur.Value);
            return "[" + string.Join(" → ", stack) + "]";
        }

    private static string WalkRecursive(Node? head)
        {
            var parts = new List<int>();
            Collect(head);
            return "[" + string.Join(" → ", parts) + "]";

            void Collect(Node? node)
            {
                if (node is null) return;
                Collect(node.Next);
                parts.Add(node.Value);
            }
        }

    /// <summary>三指针迭代反转，返回新的头节点。</summary>
        private static Node? Reverse(Node? head)
        {
            Node? prev = null;
            var cur = head;
            while (cur is not null)
            {
                var next = cur.Next;
                cur.Next = prev;
                prev = cur;
                cur = next;
            }
            return prev;
        }
}
