namespace CSharpCases.Cases;

/// <summary>
/// 118 IDisposable 与 using：<c>IDisposable</c> + <c>using</c> 声明（对应 Python 的 with 上下文管理器）。
/// 教学点：C# 没有 <c>__exit__</c> 那种「异常也能感知」的钩子，<see cref="IDisposable.Dispose"/>
/// 只知道「该清理了」，不知道「为什么清理」。所以要想在异常时做额外处理，
/// 必须自己写 <c>try/catch</c>，或者把逻辑拆成「清理」和「异常处理」两件事。
/// 另一条主线是**释放顺序**与**幂等性**：Dispose 可能被调多次，必须在内部做守卫。
/// </summary>
public static class Case118
{
    public static string Number => "118";
    public static string Title => "IDisposable 与 using";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        sb.AppendLine("── 1. using 语句：编译成 try/finally ──");
        var log = new List<string>();
        using (var r = new TrackedResource("A", log))
        {
            log.Add("使用 A");
        }
        sb.AppendLine($"执行轨迹：{string.Join(" → ", log)}");
        sb.AppendLine("using 块结束时（包括抛异常时）一定执行 Dispose，等价于 try { … } finally { r.Dispose(); }");

        sb.AppendLine();
        sb.AppendLine("── 2. using 声明（C# 8）：不用花括号 ──");
        log.Clear();
        using (var b = new TrackedResource("B", log))
        {
            log.Add("使用 B");
            log.Add("仍在作用域内");
        }
        sb.AppendLine($"块结束：{string.Join(" → ", log)}");
        sb.AppendLine("using 声明（没有括号）会在**所在作用域结束时**释放，适合方法开头的几个资源。");

        sb.AppendLine();
        sb.AppendLine("── 3. 多个资源的释放顺序：后进先出 ──");
        log.Clear();
        using (var first = new TrackedResource("第一", log))
        using (var second = new TrackedResource("第二", log))
        {
            log.Add("同时持有两个");
        }
        sb.AppendLine($"释放顺序：{string.Join(" → ", log)}");
        sb.AppendLine("嵌套的多个 using 是「后申请的先释放」——和栈一致，这是正确顺序（依赖者先死）。");

        sb.AppendLine();
        sb.AppendLine("── 4. 异常发生时也会释放 ──");
        log.Clear();
        try
        {
            using (var c = new TrackedResource("C", log))
            {
                log.Add("准备抛异常");
                throw new InvalidOperationException("业务异常");
            }
        }
        catch (InvalidOperationException)
        {
            log.Add("捕获异常");
        }
        sb.AppendLine($"轨迹：{string.Join(" → ", log)}");
        sb.AppendLine("注意顺序：Dispose 先于 catch 执行——因为 finally 在栈展开时先跑。");

        sb.AppendLine();
        sb.AppendLine("── 5. Dispose 必须幂等 ──");
        log.Clear();
        var res = new TrackedResource("D", log);
        res.Dispose();
        res.Dispose();
        res.Dispose();
        sb.AppendLine($"连续 Dispose 三次，轨迹：{string.Join(" → ", log)}（只真正清理了一次）");
        sb.AppendLine("实现要点：内部 bool _disposed 守卫。不加守卫的话，重复释放句柄会抛异常或造成未定义行为。");

        sb.AppendLine();
        sb.AppendLine("── 6. 完整的一次性模式（含终结器）──");
        sb.AppendLine("经典实现模板：");
        sb.AppendLine("  ~MyClass() => Dispose(false);                          // 终结器：只清理非托管资源");
        sb.AppendLine("  public void Dispose() { Dispose(true); GC.SuppressFinalize(this); }");
        sb.AppendLine("  protected virtual void Dispose(bool disposing) {");
        sb.AppendLine("      if (_disposed) return;");
        sb.AppendLine("      if (disposing) { /* 托管资源，如 component.Dispose() */ }");
        sb.AppendLine("      /* 非托管资源，如 SafeHandle / Marshal.FreeHGlobal */");
        sb.AppendLine("      _disposed = true;");
        sb.AppendLine("  }");
        sb.AppendLine("两条规则：① 终结器里不要碰托管对象（它们可能已经被回收）；② Dispose 后调 GC.SuppressFinalize 避免重复。");

        sb.AppendLine();
        sb.AppendLine("── 7. IAsyncDisposable：异步清理 ──");
        sb.AppendLine("await using (var conn = new AsyncConnection()) { await conn.QueryAsync(); }");
        sb.AppendLine("适合「关闭时要把缓冲刷到网络」的场景；DisposeAsync 返回 ValueTask，未完成时同步 Dispose 会阻塞。");

        sb.AppendLine();
        sb.AppendLine("── 8. 与 Python with 的对照 ──");
        var cmp = new (string Dim, string Cs, string Py)[]
        {
            ("入口", "IDisposable 接口 / using", "__enter__"),
            ("出口", "Dispose()", "__exit__(exc_type, exc, tb)"),
            ("能否感知异常", "不能（只知道要清理）", "能（收到异常信息）"),
            ("能否吞掉异常", "不能", "返回 True 可以"),
            ("异步版本", "IAsyncDisposable + await using", "async with / __aenter__"),
            ("释放顺序", "后进先出（栈）", "后进先出（ExitStack）"),
        };
        sb.AppendLine(string.Format("{0,-14}{1,-34}{2}", "维度", "C# using", "Python with"));
        foreach (var (dim, c, p) in cmp)
            sb.AppendLine(string.Format("{0,-14}{1,-34}{2}", dim, c, p));

        sb.AppendLine();
        sb.AppendLine("── 9. 常见误用 ──");
        var mistakes = new[]
        {
            "把 IDisposable 对象存进字段却从不释放（应实现 IDisposable 并转发）",
            "在 using 块内 return 该对象（对象出块就废了，返回了一个已释放的引用）",
            "忘了 using 一个返回 IDisposable 的工厂方法（编译器不报错，但句柄泄漏）",
            "自己 new 了 StreamReader 又用 using 包 Stream（双重释放，通常无害但要清楚顺序）",
        };
        foreach (var m in mistakes) sb.AppendLine($"  · {m}");

        return sb.ToString().TrimEnd();
    }

    internal sealed class TrackedResource(string name, List<string> log) : IDisposable
    {
        private bool _disposed;

        public void Dispose()
        {
            if (_disposed)
            {
                log.Add($"{name}:重复 Dispose（已忽略）");
                return;
            }
            _disposed = true;
            log.Add($"{name}:Dispose");
        }
    }
}
