using System.Diagnostics;

namespace CSharpCases.Cases;

/// <summary>
/// 136 队列与双端队列：Queue&lt;T&gt; / LinkedList&lt;T&gt; / 手写循环队列。
/// 教学点：队列是 FIFO，「出口和入口相反」。
/// C# 的 Queue&lt;T&gt; 内部同样是数组，但用**环形缓冲**（head、tail 两个指针绕圈走），
/// 所以 Enqueue/Dequeue 都是 O(1)，且不用像 List 那样每次 RemoveAt(0) 搬整个数组。
/// 很多人误以为 Queue&lt;T&gt; 是链表——不是，是环形数组。
/// </summary>
public static class Case136
{
    public static string Number => "136";
    public static string Title => "队列与双端队列";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        sb.AppendLine("── 1. 内置 Queue<T>：Enqueue / Dequeue / Peek ──");
        var queue = new Queue<string>();
        foreach (var name in new[] { "张三", "李四", "王五" }) queue.Enqueue(name);
        sb.AppendLine($"入队 张三,李四,王五 后 Count = {queue.Count}");
        sb.AppendLine($"Peek()    = {queue.Peek()}（队首，不动）");
        sb.AppendLine($"Dequeue() = {queue.Dequeue()}（出队）");
        sb.AppendLine($"再 Peek() = {queue.Peek()}");
        sb.AppendLine("先进先出：最早进来的最先出去。排队买票就是这个结构。");

        sb.AppendLine();
        sb.AppendLine("── 2. 循环缓冲区：Queue<T> 的真实内部 ──");
        var ring = new RingQueue<int>(4);
        foreach (var x in new[] { 1, 2, 3, 4 })
        {
            ring.Enqueue(x);
            sb.AppendLine($"  Enqueue({x}) → {ring.Describe()}");
        }
        sb.AppendLine($"  Dequeue() = {ring.Dequeue()} → {ring.Describe()}");
        sb.AppendLine($"  Dequeue() = {ring.Dequeue()} → {ring.Describe()}");
        ring.Enqueue(5);
        sb.AppendLine($"  Enqueue(5) → {ring.Describe()}  ← 队尾绕回了数组开头");
        sb.AppendLine("这就是环形缓冲：head 和 tail 都在数组里绕圈，永远不会「搬数据」，所以是 O(1)。");

        sb.AppendLine();
        sb.AppendLine("── 3. 反例：List<T>.RemoveAt(0) 为什么不能当队列 ──");
        const int smallN = 20_000;
        var sw = Stopwatch.StartNew();
        var list = new List<int>();
        for (var i = 0; i < smallN; i++) list.Add(i);
        long sumL = 0;
        while (list.Count > 0)
        {
            sumL += list[0];
            list.RemoveAt(0);                    // ← 每次都要把后面所有元素往前搬一格
        }
        var tList = sw.Elapsed.TotalMilliseconds;

        sw.Restart();
        var realQ = new Queue<int>(smallN);
        for (var i = 0; i < smallN; i++) realQ.Enqueue(i);
        long sumQ = 0;
        while (realQ.Count > 0) sumQ += realQ.Dequeue();
        var tQueue = sw.Elapsed.TotalMilliseconds;

        sb.AppendLine($"  {smallN:N0} 次入队+出队：");
        sb.AppendLine($"    List<T>.RemoveAt(0) {tList,9:F1} ms  ← O(n) 每次，总 O(n²)");
        sb.AppendLine($"    Queue<T>.Dequeue()  {tQueue,9:F1} ms  ← O(1) 每次，总 O(n)");
        sb.AppendLine($"    慢了 {tList / Math.Max(tQueue, 0.001):F0} 倍，checksum 一致：{sumL == sumQ}");
        sb.AppendLine("只 2 万次就差了这么多——数据量一大直接不可用。这是新手最常犯的队列实现错误。");

        sb.AppendLine();
        sb.AppendLine("── 4. 双端队列（Deque）：两头都能进出 ──");
        var deque = new LinkedList<int>();
        deque.AddLast(1);
        deque.AddLast(2);
        deque.AddFirst(0);
        deque.AddLast(3);
        sb.AppendLine($"AddFirst(0) + AddLast 1,2,3 → [{string.Join(", ", deque)}]");
        sb.AppendLine($"First = {deque.First!.Value}，Last = {deque.Last!.Value}");
        deque.RemoveFirst();
        deque.RemoveLast();
        sb.AppendLine($"两侧各弹一次后 → [{string.Join(", ", deque)}]");
        sb.AppendLine("LinkedList<T> 是双向链表，头尾增删都是 O(1)——它就是 .NET 里现成的 Deque。");
        sb.AppendLine("但注意：它有 O(n) 的随机访问惩罚，且每个节点是独立对象，内存开销大、遍历对缓存不友好。");

        sb.AppendLine();
        sb.AppendLine("── 5. 三种「队列」对照 ──");
        var rows = new (string Type, string Enqueue, string Dequeue, string Index, string Note)[]
        {
            ("Queue<T>", "O(1) 摊销", "O(1)", "不支持", "环形数组，通用队列首选"),
            ("LinkedList<T>", "O(1)", "O(1)", "O(n)", "双向链表，可当 Deque，内存开销大"),
            ("List<T>", "O(1) 尾插", "O(n) 头删", "O(1)", "只在尾部进出时可用，别当队列"),
        };
        sb.AppendLine(string.Format("{0,-16}{1,-12}{2,-12}{3,-10}{4}", "类型", "入队", "出队", "随机访问", "备注"));
        foreach (var (t, en, de, idx, note) in rows)
            sb.AppendLine(string.Format("{0,-16}{1,-12}{2,-12}{3,-10}{4}", t, en, de, idx, note));

        sb.AppendLine();
        sb.AppendLine("── 6. 滑动窗口最大值：Deque 的经典应用 ──");
        var data = new[] { 1, 3, -1, -3, 5, 3, 6, 7 };
        const int k = 3;
        var windows = SlidingWindowMax(data, k);
        sb.AppendLine($"数组 [{string.Join(", ", data)}]，窗口大小 {k}");
        sb.AppendLine($"每窗口最大值：[{string.Join(", ", windows)}]");
        sb.AppendLine("单调双端队列：队首永远是当前窗口最大值，进队前把队尾比它小的全弹掉。");
        sb.AppendLine("朴素解法是 O(nk)，用单调 Deque 降到 O(n)——这是 Deque 最有价值的实战场景。");

        sb.AppendLine();
        sb.AppendLine("── 7. 性能对照：Queue<T> vs LinkedList<T> ──");
        const int N = 1_000_000;
        var perf = new (string Name, double Ms, long Checksum)[2];

        sw.Restart();
        var q1 = new Queue<int>(N);
        for (var i = 0; i < N; i++) q1.Enqueue(i);
        long c1 = 0;
        while (q1.Count > 0) c1 += q1.Dequeue();
        perf[0] = ("Queue<T>（环形数组）", sw.Elapsed.TotalMilliseconds, c1);

        sw.Restart();
        var q2 = new LinkedList<int>();
        for (var i = 0; i < N; i++) q2.AddLast(i);
        long c2 = 0;
        while (q2.Count > 0)
        {
            c2 += q2.First!.Value;
            q2.RemoveFirst();
        }
        perf[1] = ("LinkedList<T>（双向链表）", sw.Elapsed.TotalMilliseconds, c2);

        sb.AppendLine($"  {N:N0} 次入队 + 出队：");
        foreach (var (name, ms, checksum) in perf)
            sb.AppendLine($"    {name,-26}{ms,8:F1} ms  checksum {checksum}");
        sb.AppendLine("数组赢在缓存局部性：连续内存的预取效率远高于一个个散落的链表节点。");
        sb.AppendLine("链表只在「中间频繁插入删除且已持有节点引用」时才可能更快。");

        sb.AppendLine();
        sb.AppendLine("── 8. 一句话总结 ──");
        sb.AppendLine("队列 = 环形数组。只要你不去 RemoveAt(0)，队列的一切操作都是 O(1)。");
        sb.AppendLine("需要两头都能动 → LinkedList<T>（或自己写 CircularBuffer 更快）；");
        sb.AppendLine("需要固定容量、无 GC 压力 → 自己写环形数组，生产环境里的高频队列常这么干。");

        return sb.ToString().TrimEnd();
    }

    /// <summary>滑动窗口最大值（单调双端队列），返回每个窗口的最大值。</summary>
    internal static int[] SlidingWindowMax(int[] data, int k)
    {
        if (data.Length == 0 || k <= 0) return [];
        var result = new List<int>();
        var deque = new LinkedList<int>();            // 存下标，对应值单调递减
        for (var i = 0; i < data.Length; i++)
        {
            while (deque.Count > 0 && deque.Last!.Value <= i - k) deque.RemoveLast();   // 过期出窗
            while (deque.Count > 0 && data[deque.Last!.Value] <= data[i]) deque.RemoveLast();
            deque.AddLast(i);
            if (i >= k - 1) result.Add(data[deque.First!.Value]);
        }
        return [.. result];
    }

    /// <summary>手写环形队列，用于展示 Queue&lt;T&gt; 的内部机制。</summary>
    internal sealed class RingQueue<T>
    {
        private readonly T[] _buffer;
        private readonly bool[] _used;
        private int _head;
        private int _count;

        public RingQueue(int capacity)
        {
            _buffer = new T[capacity];
            _used = new bool[capacity];
        }

        public int Count => _count;
        public int Head => _head;
        public int Tail => (_head + _count) % _buffer.Length;

        public void Enqueue(T item)
        {
            if (_count == _buffer.Length) throw new InvalidOperationException("队列已满");
            var tail = (_head + _count) % _buffer.Length;
            _buffer[tail] = item;
            _used[tail] = true;
            _count++;
        }

        public T Dequeue()
        {
            if (_count == 0) throw new InvalidOperationException("队列为空");
            var value = _buffer[_head];
            _buffer[_head] = default!;
            _used[_head] = false;
            _head = (_head + 1) % _buffer.Length;
            _count--;
            return value;
        }

        public string Describe() =>
            $"head={_head} tail={Tail} count={_count} 缓冲区 [{string.Join(", ", _buffer.Select((x, i) => _used[i] ? x?.ToString() ?? "null" : "·"))}]";
    }
}
