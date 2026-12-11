using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 072 题 · 创建链表
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case072;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case072
{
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

    public static void Run()
        {
            var sb = new System.Text.StringBuilder();

            var custom = new SinglyList();
            foreach (var v in new[] { 1, 2, 3 }) custom.AddLast(v);
            custom.AddFirst(0);
            custom.AddLast(4);

            ShowCaptured(sb, $"手写单链表：头插 0、尾插 1,2,3,4 → [{string.Join(", ", custom.Walk())}]，Count={custom.Count}");

            var linked = new LinkedList<int>();
            foreach (var v in new[] { 1, 2, 3 }) linked.AddLast(v);
            linked.AddFirst(0);
            linked.AddLast(4);
            ShowCaptured(sb, $".NET LinkedList<int>     → [{string.Join(", ", linked)}]，Count={linked.Count}");

            ShowCaptured(sb);
            ShowCaptured(sb, "双向链表的额外能力（单链表做不到）：");
            var mid = linked.Find(3)!;
            linked.AddAfter(mid, 99);
            ShowCaptured(sb, $"  找到 3 之后插入 99 → [{string.Join(", ", linked)}]");
            ShowCaptured(sb, $"  3 的前驱 = {mid.Previous?.Value}（单链表要再走一遍才能找到前驱）");

            ShowCaptured(sb);
            ShowCaptured(sb, ".NET 没有内建单向链表，需要单向就用自写 Node 结构；");
            ShowCaptured(sb, "LinkedList<T> 是双向的，每个节点多一个 Prev 引用（内存更大）。");

            ShowCaptured(sb);
            ShowCaptured(sb, "选型建议：");
            ShowCaptured(sb, "  · 随机访问 / 顺序遍历为主 → List<T>（连续内存，CPU 缓存命中率高）");
            ShowCaptured(sb, "  · 频繁在已知节点位置前后插删 → LinkedList<T>");
            ShowCaptured(sb, "  · 需要先进先出/后进先出 → Queue<T> / Stack<T>");
        }
}
