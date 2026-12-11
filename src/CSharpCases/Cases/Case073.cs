namespace CSharpCases.Cases;

/// <summary>
/// 073 反向输出链表：把链表倒过来输出。
/// 教学点：① 只倒序读取（用栈）② 真正反转指针（三指针）③ 递归反转；
/// 反转指针是最容易写错的经典题，务必画出 prev/cur/next 三个变量。
/// </summary>
public static class Case073
{
    public static string Number => "073";
    public static string Title => "反向输出链表";

    private sealed class Node(int value)
    {
        public int Value { get; } = value;
        public Node? Next { get; set; }
    }

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        Node? head = null;
        foreach (var v in new[] { 1, 2, 3, 4, 5 })
            head = new Node(v) { Next = head };   // 头插，得到 5,4,3,2,1
        // 上面的写法太绕，这里重建一个 1→2→3→4→5
        head = null;
        for (var v = 5; v >= 1; v--) head = new Node(v) { Next = head };

        sb.AppendLine($"原链表：{Walk(head)}");

        // 方式 1：只说倒序输出，不改结构
        sb.AppendLine($"方式 1 · 栈倒序输出：{WalkByStack(head)}");

        // 方式 2：递归
        sb.AppendLine($"方式 2 · 递归倒序：  {WalkRecursive(head)}");

        // 方式 3：真反转
        var reversed = Reverse(head);
        sb.AppendLine($"方式 3 · 反转指针：  {Walk(reversed)}");

        // 反转两次应该回到原样
        var back = Reverse(reversed);
        sb.AppendLine($"再反转一次回到：    {Walk(back)}（验证可逆）");

        sb.AppendLine();
        sb.AppendLine("三指针反转的核心（必须存住 next，否则丢链）：");
        sb.AppendLine("  Node? prev = null, cur = head;");
        sb.AppendLine("  while (cur is not null)");
        sb.AppendLine("  {");
        sb.AppendLine("      var next = cur.Next;   // 1. 先存下一节点");
        sb.AppendLine("      cur.Next = prev;       // 2. 当前节点掉头");
        sb.AppendLine("      prev = cur;            // 3. prev 前进");
        sb.AppendLine("      cur = next;            // 4. cur 前进");
        sb.AppendLine("  }");
        sb.AppendLine("  return prev;               // 新头");

        sb.AppendLine();
        sb.AppendLine("递归版只有两行但会占 O(n) 调用栈；万级节点请用迭代版。");
        return sb.ToString().TrimEnd();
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
