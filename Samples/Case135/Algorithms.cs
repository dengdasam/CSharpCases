using System.Diagnostics;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 135 题 · 栈的两种实现
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case135;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case135
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        ShowCaptured(sb, "── 1. 内置 Stack<T>：三件套 Push / Pop / Peek ──");
        var stack = new Stack<int>();
        foreach (var x in new[] { 1, 2, 3 }) stack.Push(x);
        ShowCaptured(sb, $"Push 1,2,3 后 Count = {stack.Count}");
        ShowCaptured(sb, $"Peek() = {stack.Peek()}（只看不拿）");
        ShowCaptured(sb, $"Pop()  = {stack.Pop()}（拿走）");
        ShowCaptured(sb, $"再 Peek() = {stack.Peek()}，Count = {stack.Count}");
        ShowCaptured(sb, "Pop 拿走的永远是最后压入的——Last In, First Out。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 手写数组栈：看清内部结构 ──");
        var custom = new ArrayStack<int>(2);
        ShowCaptured(sb, $"初始容量 {custom.Capacity}，Count {custom.Count}");
        foreach (var x in new[] { 10, 20, 30 })
        {
            custom.Push(x);
            ShowCaptured(sb, $"  Push({x}) → Count {custom.Count}，容量 {custom.Capacity}，底层数组 [{string.Join(", ", custom.DebugItems())}]");
        }
        ShowCaptured(sb, $"Pop() = {custom.Pop()}，Pop() = {custom.Pop()}");
        ShowCaptured(sb, $"底层数组有效区间现在 [{string.Join(", ", custom.DebugItems())}]，Count 已回落到 {custom.Count}");
        ShowCaptured(sb, "注意容量没有缩小——Stack<T> 只增不减，弹出的元素被置为 default 以释放引用，但数组本身还占着内存。");
        ShowCaptured(sb, "这就是 Stack<T> 的真相：一个数组 + 一个指针。扩容时容量翻倍（.NET 默认 4 起步）。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 空栈操作：Pop 抛异常，TryPop 不抛 ──");
        var empty = new Stack<int>();
        ShowCaptured(sb, $"空栈 Count = {empty.Count}");
        ShowCaptured(sb, $"TryPeek → {empty.TryPeek(out var peeked)}，输出值 {peeked}");
        ShowCaptured(sb, $"TryPop  → {empty.TryPop(out var popped)}，输出值 {popped}");
        try
        {
            _ = empty.Pop();
            ShowCaptured(sb, "Pop 竟然没抛？");
        }
        catch (InvalidOperationException ex)
        {
            ShowCaptured(sb, $"Pop() 抛 {nameof(InvalidOperationException)}：{ex.Message}");
            ShowCaptured(sb, "Stack<T>.Pop 内部就是先检查再取，空栈直接抛——不是返回默认值。");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 括号匹配：栈的经典应用 ──");
        foreach (var input in new[] { "{[()]}", "([)]", "(((", "a(b[c]{d})e", "]" })
        {
            var (ok, reason) = CheckBrackets(input);
            ShowCaptured(sb, $"  {(ok ? "✔" : "✘")} \"{input}\" → {reason}");
        }
        ShowCaptured(sb, "核心：遇左括号压栈，遇右括号对比栈顶——不匹配或栈空即为非法，扫完栈非空也是非法。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 逆波兰表达式求值 ──");
        foreach (var expr in new[] { "3 4 + 2 *", "5 1 2 + 4 * + 3 -", "2 3 1 * + 9 -" })
        {
            var value = EvalRpn(expr);
            ShowCaptured(sb, $"  \"{expr}\" = {(value.HasValue ? value.Value.ToString() : "(非法)")}");
        }
        ShowCaptured(sb, "遇数字压栈，遇运算符弹两个算完压回。计算机天生喜欢后缀表达式，因为不需要任何优先级规则。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 用两个栈实现队列 ──");
        var q = new TwoStackQueue<int>();
        q.Enqueue(1); q.Enqueue(2); q.Enqueue(3);
        ShowCaptured(sb, $"入队 1,2,3 后 Dequeue() = {q.Dequeue()}");
        q.Enqueue(4);
        ShowCaptured(sb, $"再入队 4 后，连续 Dequeue：{q.Dequeue()}, {q.Dequeue()}, {q.Dequeue()}");
        ShowCaptured(sb, "关键：入栈 A、出栈 B，B 空时才把 A 全部倒过来——这样每个元素最多搬一次，摊销 O(1)。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 性能对照：Stack<T> vs 数组手写 vs List 尾部 ──");
        const int N = 2_000_000;
        var results = new (string Name, double Ms, long Checksum)[3];

        var sw = Stopwatch.StartNew();
        var s1 = new Stack<int>(N);
        for (var i = 0; i < N; i++) s1.Push(i);
        long sum1 = 0;
        while (s1.Count > 0) sum1 += s1.Pop();
        results[0] = ("Stack<T>（预分配）", sw.Elapsed.TotalMilliseconds, sum1);

        sw.Restart();
        var s2 = new ArrayStack<int>(N);
        for (var i = 0; i < N; i++) s2.Push(i);
        long sum2 = 0;
        while (s2.Count > 0) sum2 += s2.Pop();
        results[1] = ("手写数组栈", sw.Elapsed.TotalMilliseconds, sum2);

        sw.Restart();
        var list = new List<int>(N);
        for (var i = 0; i < N; i++) list.Add(i);
        long sum3 = 0;
        for (var i = list.Count - 1; i >= 0; i--) sum3 += list[i];
        results[2] = ("List<T> 尾部（推荐）", sw.Elapsed.TotalMilliseconds, sum3);

        ShowCaptured(sb, $"  {N:N0} 次 Push + Pop：");
        foreach (var (name, ms, checksum) in results)
            ShowCaptured(sb, $"    {name,-22}{ms,8:F1} ms  checksum {checksum}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 什么时候该手写栈 ──");
        var rows = new (string Scenario, string Choice, string Why)[]
        {
            ("普通 LIFO 存取", "Stack<T>", "官方实现已最优，无需重复造轮子"),
            ("容量固定、拒绝扩容", "数组手写", "避免 resize 时的 Array.Copy 抖动"),
            ("需要读栈内第 k 个元素", "数组 / List", "Stack<T> 不支持索引，只能 Peek 栈顶"),
            ("单调栈（存下标）", "int[] + 栈顶指针", "比 Stack<int> 少一层对象头、更快"),
            ("需要序列化/零拷贝导出", "数组手写", "Stack<T>.ToArray 会反转顺序，容易踩坑"),
        };
        ShowCaptured(sb, string.Format("{0,-24}{1,-18}{2}", "场景", "选择", "原因"));
        foreach (var (sc, ch, why) in rows)
        ShowCaptured(sb, string.Format("{0,-24}{1,-18}{2}", sc, ch, why));

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 一句话总结 ──");
        ShowCaptured(sb, "栈没有魔法：一个数组 + 一个指针，Push 是 a[size++] = x，Pop 是 return a[--size]。");
        ShowCaptured(sb, "Stack<T>.ToArray() 返回的是**从栈顶到栈底**的顺序（即 Pop 顺序），");
        ShowCaptured(sb, "想要压入顺序必须再 Reverse——这是 .NET 里最常见的栈陷阱。");
    }

    /// <summary>校验括号是否配对，返回是否合法与原因。</summary>
        internal static (bool Ok, string Reason) CheckBrackets(string input)
        {
            var stack = new Stack<char>();
            var pairs = new Dictionary<char, char> { [')'] = '(', [']'] = '[', ['}'] = '{' };
            var index = 0;
            foreach (var ch in input)
            {
                index++;
                if (ch is '(' or '[' or '{')
                {
                    stack.Push(ch);
                }
                else if (pairs.TryGetValue(ch, out var open))
                {
                    if (stack.Count == 0) return (false, $"第 {index} 个字符 '{ch}' 没有对应的左括号");
                    if (stack.Pop() != open) return (false, $"第 {index} 个字符 '{ch}' 与栈顶左括号不匹配");
                }
            }
            return stack.Count == 0 ? (true, "全部配对") : (false, $"还剩 {stack.Count} 个左括号未闭合");
        }

    /// <summary>逆波兰表达式（后缀表达式）求值，非法输入返回 null。</summary>
        internal static int? EvalRpn(string expression)
        {
            var stack = new Stack<int>();
            foreach (var token in expression.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                if (token is "+" or "-" or "*" or "/")
                {
                    if (stack.Count < 2) return null;
                    var b = stack.Pop();
                    var a = stack.Pop();
                    if (token == "/" && b == 0) return null;
                    stack.Push(token switch
                    {
                        "+" => a + b,
                        "-" => a - b,
                        "*" => a * b,
                        _ => a / b,
                    });
                }
                else if (int.TryParse(token, out var value))
                {
                    stack.Push(value);
                }
                else
                {
                    return null;
                }
            }
            return stack.Count == 1 ? stack.Pop() : null;
        }

    /// <summary>用两个栈实现的队列：入栈 _in，出栈 _out。</summary>
        internal sealed class TwoStackQueue<T>
        {
            private readonly Stack<T> _in = new();
            private readonly Stack<T> _out = new();

            public int Count => _in.Count + _out.Count;

            public void Enqueue(T item) => _in.Push(item);

            public T Dequeue()
            {
                if (_out.Count == 0)
                    while (_in.Count > 0) _out.Push(_in.Pop());
                if (_out.Count == 0) throw new InvalidOperationException("队列为空");
                return _out.Pop();
            }
        }

    /// <summary>手写数组栈：内部就是 T[] + size，与 Stack&lt;T&gt; 结构一致。</summary>
        internal sealed class ArrayStack<T>(int capacity = 4)
        {
            private T[] _items = new T[Math.Max(1, capacity)];
            private int _size;

            public int Count => _size;
            public int Capacity => _items.Length;

            public void Push(T item)
            {
                if (_size == _items.Length) Array.Resize(ref _items, _items.Length * 2);
                _items[_size++] = item;
            }

            public T Pop()
            {
                if (_size == 0) throw new InvalidOperationException("栈为空");
                var value = _items[--_size];
                _items[_size] = default!;                     // 清理引用，避免内存泄漏
                return value;
            }

            public T Peek()
            {
                if (_size == 0) throw new InvalidOperationException("栈为空");
                return _items[_size - 1];
            }

            public bool TryPop(out T value)
            {
                if (_size == 0) { value = default!; return false; }
                value = Pop();
                return true;
            }

            /// <summary>仅供教学演示：查看底层数组当前有效区间的实际内容（含已弹出的脏数据）。</summary>
            internal T[] DebugItems() => _items.Take(Math.Max(_size, 0)).ToArray();
        }
}
