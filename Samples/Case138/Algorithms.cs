using System.Text;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 138 题 · 链表反转与合并
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case138;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case138
{
    public static void Run()
    {
        var sb = new StringBuilder();

        ShowCaptured(sb, "── 1. 单链表反转：三指针 ──");
        var list = BuildList(1, 2, 3, 4, 5);
        ShowCaptured(sb, $"原始：{Format_Show(list)}");
        var reversed = Reverse(list);
        ShowCaptured(sb, $"反转：{Format_Show(reversed)}");
        ShowCaptured(sb, "注意：反转是**原地**改指针，没有新建任何节点，空间 O(1)。");
        ShowCaptured(sb, "这是链表题最典型的优势——数组反转要 O(n) 额外空间（或 O(n) 中间交换）。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 三指针逐步追踪 ──");
        foreach (var line in ReverseTrace(BuildList(1, 2, 3, 4)))
        ShowCaptured(sb, "  " + line);
        ShowCaptured(sb, "四行代码的顺序**不能换**：必须先把 cur.Next 存起来，再改 cur.Next。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 递归反转：优雅但有栈深限制 ──");
        var rec = ReverseRecursive(BuildList(1, 2, 3, 4, 5));
        ShowCaptured(sb, $"递归反转 1→2→3→4→5 得到：{Format_Show(rec)}");
        ShowCaptured(sb, "递归版思路：先反转后面的，再把当前节点接到尾部。代码短，但");
        ShowCaptured(sb, $"递归深度 = 链表长度，.NET 默认栈约 1MB，实测约 1 万层就会 StackOverflow；");
        ShowCaptured(sb, "而且 StackOverflow 在 .NET 里**无法 catch**，进程直接死。所以生产代码用迭代版。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 合并两个有序链表 ──");
        var a = BuildList(1, 3, 5, 7);
        var b = BuildList(2, 4, 6, 8);
        ShowCaptured(sb, $"链表 A：{Format_Show(a)}");
        ShowCaptured(sb, $"链表 B：{Format_Show(b)}");
        ShowCaptured(sb, $"合并后：{Format_Show(MergeSorted(a, b))}");
        ShowCaptured(sb, "用「哑节点（dummy head）」省掉首节点的特殊判断——这是链表题的标准套路。");
        ShowCaptured(sb, "时间复杂度 O(m+n)，空间 O(1)（只改指针，不建新节点）。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 合并 K 个有序链表 ──");
        var lists = new List<Node?>
        {
            BuildList(1, 4, 7),
            BuildList(2, 5, 8),
            BuildList(3, 6, 9),
        };
        ShowCaptured(sb, $"3 条链表：{string.Join(" | ", lists.Select(Format_Show))}");
        ShowCaptured(sb, $"两两归并后：{Format_Show(MergeKLists(lists))}");
        ShowCaptured(sb, "策略：两两配对归并，每轮链表数减半，共 log k 轮，每轮总工作量 O(n)。");
        ShowCaptured(sb, "总复杂度 O(n log k)——如果把每条都逐个插到结果里，就是 O(nk)，k 大时差很多。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 副产品：快慢指针找中点 ──");
        var mid = BuildList(1, 2, 3, 4, 5, 6);
        ShowCaptured(sb, $"链表 {Format_Show(mid)}");
        ShowCaptured(sb, $"中点 = {FindMiddle(mid)?.Value}（偶数长度返回靠后的那个）");
        var mid2 = BuildList(1, 2, 3, 4, 5);
        ShowCaptured(sb, $"链表 {Format_Show(mid2)}，中点 = {FindMiddle(mid2)?.Value}");
        ShowCaptured(sb, "快指针每次走两步、慢指针一步。快指针到终点时慢指针正好在中点。");
        ShowCaptured(sb, "这套「快慢指针」还是判断链表有环（Floyd 判圈）、找环入口的基础。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 反转链表的真实用途：判断回文 ──");
        foreach (var input in new[] { new[] { 1, 2, 3, 2, 1 }, new[] { 1, 2, 2, 1 }, new[] { 1, 2, 3 } })
        {
            var head = BuildList(input);
            ShowCaptured(sb, $"  {Format_Show(head),-22} 回文？{IsPalindrome(head)}");
        }
        ShowCaptured(sb, "做法：快慢指针找中点 → 反转后半段 → 双指针比对 → （可选）再反转回去。");
        ShowCaptured(sb, "O(n) 时间、O(1) 空间的回文判断，这题把所有链表技巧串在了一起。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. .NET 双向链表的坑 ──");
        var ll = new LinkedList<int>();
        foreach (var x in new[] { 1, 2, 3 }) ll.AddLast(x);
        ShowCaptured(sb, $"LinkedList<int>：{string.Join(" ↔ ", ll)}");
        ShowCaptured(sb, "它是双向链表，每个 LinkedListNode 有 Next 和 Previous 两个引用。");
        ShowCaptured(sb, "手动反转时必须同时改这两个，只改 Next 会得到一个「能往右走、往左走乱套」的结构。");
        ShowCaptured(sb, "经验：除非要在中间频繁插入删除，否则用 List<T>——数组的缓存局部性优势远大于链表。");
        ShowCaptured(sb, "这也是为什么 .NET 里 LinkedList<T> 出场率极低，而 C++ 里 std::list 常被讨论。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 一句话总结 ──");
        ShowCaptured(sb, "链表题 90% 靠三个套路：哑节点（省边界判断）、双指针（快慢/左右）、原地改引用（省空间）。");
        ShowCaptured(sb, "反转那四行赋值顺序背下来即可——记不住就在纸上画三个格子，箭头一笔一笔改。");
    }

    /// <summary>单链表节点。用 record class 是为了让相等性比较更直观（教学用）。</summary>
        internal sealed class Node(int value)
        {
            public int Value { get; set; } = value;
            public Node? Next { get; set; }
        }

    internal static Node? BuildList(params int[] values)
        {
            Node? head = null;
            Node? tail = null;
            foreach (var v in values)
            {
                var node = new Node(v);
                if (head is null) head = node;
                else tail!.Next = node;
                tail = node;
            }
            return head;
        }

    internal static string Format_Show(Node? head)
        {
            if (head is null) return "(空)";
            var parts = new List<string>();
            var cur = head;
            var guard = 0;
            while (cur is not null && guard++ < 100)
            {
                parts.Add(cur.Value.ToString());
                cur = cur.Next;
            }
            return string.Join("→", parts);
        }

    /// <summary>迭代反转单链表，返回新的头节点。</summary>
        internal static Node? Reverse(Node? head)
        {
            Node? prev = null;
            var cur = head;
            while (cur is not null)
            {
                var next = cur.Next;      // ① 先存下一个
                cur.Next = prev;          // ② 掉头
                prev = cur;               // ③ prev 前进
                cur = next;               // ④ cur 前进
            }
            return prev;
        }

    /// <summary>递归反转单链表。</summary>
        internal static Node? ReverseRecursive(Node? head)
        {
            if (head?.Next is null) return head;
            var newHead = ReverseRecursive(head.Next);
            head.Next.Next = head;
            head.Next = null;
            return newHead;
        }

    /// <summary>合并两个升序链表，返回升序结果（原地改指针，不建新节点）。</summary>
        internal static Node? MergeSorted(Node? a, Node? b)
        {
            var dummy = new Node(0);
            var tail = dummy;
            while (a is not null && b is not null)
            {
                if (a.Value <= b.Value) { tail.Next = a; a = a.Next; }
                else { tail.Next = b; b = b.Next; }
                tail = tail.Next;
            }
            tail.Next = a ?? b;
            return dummy.Next;
        }

    /// <summary>两两归并 K 条有序链表。</summary>
        internal static Node? MergeKLists(List<Node?> lists)
        {
            if (lists.Count == 0) return null;
            var current = lists;
            while (current.Count > 1)
            {
                var next = new List<Node?>();
                for (var i = 0; i < current.Count; i += 2)
                {
                    var left = current[i];
                    var right = i + 1 < current.Count ? current[i + 1] : null;
                    next.Add(MergeSorted(left, right));
                }
                current = next;
            }
            return current[0];
        }

    /// <summary>快慢指针找中点，偶数长度返回靠后那个。</summary>
        internal static Node? FindMiddle(Node? head)
        {
            var slow = head;
            var fast = head;
            while (fast?.Next is not null)
            {
                slow = slow!.Next;
                fast = fast.Next.Next;
            }
            return slow;
        }

    /// <summary>回文链表判断：找中点 → 反转后半 → 比对。</summary>
        internal static bool IsPalindrome(Node? head)
        {
            if (head?.Next is null) return true;
            var middle = FindMiddle(head);
            var secondHalf = Reverse(middle);
            var p1 = head;
            var p2 = secondHalf;
            while (p2 is not null)
            {
                if (p1!.Value != p2.Value) return false;
                p1 = p1.Next;
                p2 = p2.Next;
            }
            return true;
        }

    /// <summary>返回迭代反转的逐步追踪日志。</summary>
        internal static List<string> ReverseTrace(Node? head)
        {
            var lines = new List<string>();
            Node? prev = null;
            var cur = head;
            var step = 0;
            while (cur is not null)
            {
                var next = cur.Next;
                cur.Next = prev;
                prev = cur;
                cur = next;
                lines.Add($"step {++step}: prev={Format_Show(prev)}  cur={Format_Show(cur)}");
            }
            return lines;
        }
}
