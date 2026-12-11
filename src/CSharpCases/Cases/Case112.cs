namespace CSharpCases.Cases;

/// <summary>
/// 112 迭代器与 yield：<c>yield return</c> 惰性求值 + <see cref="IEnumerable{T}"/>。
/// 对比 Python 的 <c>yield</c>：语义几乎一样（都是把方法编译成一个状态机），
/// 但 C# 的迭代器方法要求返回 <c>IEnumerable&lt;T&gt;</c> 或 <c>IEnumerator&lt;T&gt;</c>，
/// 而且**不能**带 <c>ref</c>/<c>out</c> 参数——因为状态机的字段布局不允许。
/// </summary>
public static class Case112
{
    public static string Number => "112";
    public static string Title => "迭代器与 yield";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        sb.AppendLine("── 1. 最简单的迭代器：斐波那契 ──");
        sb.AppendLine(string.Join(", ", Fibonacci(10)));
        sb.AppendLine("写法和普通方法一模一样，只是 return 换成了 yield return：执行到 yield 就暂停，下次 MoveNext 再继续。");

        sb.AppendLine();
        sb.AppendLine("── 2. 惰性：不调用就不执行 ──");
        var invoked = 0;
        IEnumerable<int> Lazy()
        {
            invoked++;
            yield return 1;
        }
        var seq = Lazy();
        sb.AppendLine($"拿到 IEnumerable 后 invoked = {invoked}（方法体一行没跑）");
        _ = seq.GetEnumerator().MoveNext();
        sb.AppendLine($"MoveNext() 一次后 invoked = {invoked}（这次真进去了）");

        sb.AppendLine();
        sb.AppendLine("── 3. 无限序列：想跑多久跑多久 ──");
        sb.AppendLine($"自然数前 8 个：{string.Join(", ", Naturals().Take(8))}");
        sb.AppendLine($"前 5 个偶数：{string.Join(", ", Naturals().Where(n => n % 2 == 0).Take(5))}");
        sb.AppendLine("Naturals() 是 while(true) 的无限循环，但因为惰性，Take(8) 之后就不再生产了。");

        sb.AppendLine();
        sb.AppendLine("── 4. 提前终止：Take / TakeWhile 会 Dispose 迭代器 ──");
        var cleaned = false;
        IEnumerable<int> WithFinally()
        {
            try
            {
                for (var i = 0; i < 10; i++) yield return i;
            }
            finally
            {
                cleaned = true;   // yield 方法里允许 try/finally
            }
        }
        sb.AppendLine($"WithFinally().Take(3) = [{string.Join(",", WithFinally().Take(3))}]");
        sb.AppendLine($"提前 break 之后 finally 是否执行过 → {cleaned}（Take 内部会 Dispose 枚举器，触发 finally）");

        sb.AppendLine();
        sb.AppendLine("── 5. yield break：提前结束 ──");
        sb.AppendLine($"TakeUntilNegative([3,1,-1,5]) = [{string.Join(",", TakeUntilNegative([3, 1, -1, 5]))}]");
        sb.AppendLine("yield break 相当于 return，但保留「已经产出的元素都有效」这个语义。");

        sb.AppendLine();
        sb.AppendLine("── 6. 迭代器的状态机本质 ──");
        var type = Fibonacci(1).GetType();
        sb.AppendLine($"Fibonacci(1) 的运行时类型：{type.Name}（编译器生成的嵌套类，不是普通方法）");
        sb.AppendLine($"它实现了：{string.Join(", ", type.GetInterfaces().Select(i => i.Name).Distinct().Take(6))}");
        sb.AppendLine("每个 yield 方法的局部变量都会被提升成状态机的字段，所以：");
        sb.AppendLine("  · 迭代器方法里不能有 ref / out 参数（字段不支持引用别名）");
        sb.AppendLine("  · 每次调用都 new 一个状态机对象——热路径上别把迭代器塞进紧循环");

        sb.AppendLine();
        sb.AppendLine("── 7. 常见误用：忘记物化导致重复计算 ──");
        var calls = 0;
        IEnumerable<int> Costly()
        {
            foreach (var v in Enumerable.Range(1, 5))
            {
                calls++;
                yield return v * v;
            }
        }
        var squares = Costly();
        sb.AppendLine($"squares 构建后 calls = {calls}");
        sb.AppendLine($"Sum = {squares.Sum()}，此时 calls = {calls}");
        sb.AppendLine($"Count = {squares.Count()}，此时 calls = {calls}（又跑了一遍）");
        sb.AppendLine("如果 Costly 是查数据库，这两次就是两个 IO 往返。");

        sb.AppendLine();
        sb.AppendLine("── 8. yield 与 async 的关系 ──");
        sb.AppendLine("IAsyncEnumerable<T> + await foreach（C# 8）：异步版的惰性流，配合 yield return 用。");
        sb.AppendLine("异步迭代器能写 await foreach (var item in FetchAsync()) 逐条处理，不必等全部加载完。");

        sb.AppendLine();
        sb.AppendLine("── 9. 什么时候该用 yield ──");
        var guide = new (string Scene, string Verdict, string Why)[]
        {
            ("分页读数据库/大文件逐行读", "用", "内存占用与数据量解耦"),
            ("无限序列 / 生成器", "用", "Naturals、随机流、ID 生成"),
            ("作为内部实现细节拼接序列", "用", "手写 for + yield 比构造临时 List 更省"),
            ("需要多次遍历的返回值", "别用", "调用方会重复计算，应返回 List/数组"),
            ("需要索引访问", "别用", "IEnumerable 没有索引器，用 IReadOnlyList"),
        };
        sb.AppendLine(string.Format("{0,-30}{1,-8}{2}", "场景", "结论", "理由"));
        foreach (var (scene, verdict, why) in guide)
            sb.AppendLine(string.Format("{0,-30}{1,-8}{2}", scene, verdict, why));

        return sb.ToString().TrimEnd();
    }

    internal static IEnumerable<int> Fibonacci(int count)
    {
        int a = 0, b = 1;
        for (var i = 0; i < count; i++)
        {
            yield return a;
            (a, b) = (b, a + b);
        }
    }

    internal static IEnumerable<int> Naturals()
    {
        var n = 1;
        while (true) yield return n++;
    }

    internal static IEnumerable<int> TakeUntilNegative(IEnumerable<int> source)
    {
        foreach (var x in source)
        {
            if (x < 0) yield break;
            yield return x;
        }
    }
}
