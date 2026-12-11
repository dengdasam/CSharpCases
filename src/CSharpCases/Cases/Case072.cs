namespace CSharpCases.Cases;

/// <summary>
/// 072 创建链表：手写单向链表 vs 用 LinkedList&lt;T&gt;。
/// 教学点：Node 类的自引用结构、头插/尾插、遍历；并说明 .NET 的 LinkedList 是双向链表，
/// 生产里 90% 场景 List&lt;T&gt; 更好（缓存友好），链表只在频繁中部插删时占优。
/// </summary>
public static class Case072
{
    public static string Number => "072";
    public static string Title => "创建链表";

    private sealed class Node(int value)
    {
        public int Value { get; } = value;
        public Node? Next { get; set; }
    }

    private sealed class SinglyList
    {
        public Node? Head { get; private set; }
        public int Count { get; private set; }

        public void AddLast(int value)
        {
            var node = new Node(value);
            Count++;
            if (Head is null) { Head = node; return; }
            var cur = Head;
            while (cur.Next is not null) cur = cur.Next;
            cur.Next = node;
        }

        public void AddFirst(int value)
        {
            Head = new Node(value) { Next = Head };
            Count++;
        }

        public IEnumerable<int> Walk()
        {
            for (var cur = Head; cur is not null; cur = cur.Next) yield return cur.Value;
        }
    }

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        var custom = new SinglyList();
        foreach (var v in new[] { 1, 2, 3 }) custom.AddLast(v);
        custom.AddFirst(0);
        custom.AddLast(4);

        sb.AppendLine($"手写单链表：头插 0、尾插 1,2,3,4 → [{string.Join(", ", custom.Walk())}]，Count={custom.Count}");

        var linked = new LinkedList<int>();
        foreach (var v in new[] { 1, 2, 3 }) linked.AddLast(v);
        linked.AddFirst(0);
        linked.AddLast(4);
        sb.AppendLine($".NET LinkedList<int>     → [{string.Join(", ", linked)}]，Count={linked.Count}");

        sb.AppendLine();
        sb.AppendLine("双向链表的额外能力（单链表做不到）：");
        var mid = linked.Find(3)!;
        linked.AddAfter(mid, 99);
        sb.AppendLine($"  找到 3 之后插入 99 → [{string.Join(", ", linked)}]");
        sb.AppendLine($"  3 的前驱 = {mid.Previous?.Value}（单链表要再走一遍才能找到前驱）");

        sb.AppendLine();
        sb.AppendLine(".NET 没有内建单向链表，需要单向就用自写 Node 结构；");
        sb.AppendLine("LinkedList<T> 是双向的，每个节点多一个 Prev 引用（内存更大）。");

        sb.AppendLine();
        sb.AppendLine("选型建议：");
        sb.AppendLine("  · 随机访问 / 顺序遍历为主 → List<T>（连续内存，CPU 缓存命中率高）");
        sb.AppendLine("  · 频繁在已知节点位置前后插删 → LinkedList<T>");
        sb.AppendLine("  · 需要先进先出/后进先出 → Queue<T> / Stack<T>");

        return sb.ToString().TrimEnd();
    }
}
