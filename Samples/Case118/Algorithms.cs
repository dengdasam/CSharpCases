using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 118 题 · IDisposable 与 using
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case118;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case118
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        ShowCaptured(sb, "── 1. using 语句：编译成 try/finally ──");
        var log = new List<string>();
        using (var r = new TrackedResource("A", log))
        {
            log.Add("使用 A");
        }
        ShowCaptured(sb, $"执行轨迹：{string.Join(" → ", log)}");
        ShowCaptured(sb, "using 块结束时（包括抛异常时）一定执行 Dispose，等价于 try { … } finally { r.Dispose(); }");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. using 声明（C# 8）：不用花括号 ──");
        log.Clear();
        using (var b = new TrackedResource("B", log))
        {
            log.Add("使用 B");
            log.Add("仍在作用域内");
        }
        ShowCaptured(sb, $"块结束：{string.Join(" → ", log)}");
        ShowCaptured(sb, "using 声明（没有括号）会在**所在作用域结束时**释放，适合方法开头的几个资源。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 多个资源的释放顺序：后进先出 ──");
        log.Clear();
        using (var first = new TrackedResource("第一", log))
        using (var second = new TrackedResource("第二", log))
        {
            log.Add("同时持有两个");
        }
        ShowCaptured(sb, $"释放顺序：{string.Join(" → ", log)}");
        ShowCaptured(sb, "嵌套的多个 using 是「后申请的先释放」——和栈一致，这是正确顺序（依赖者先死）。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 异常发生时也会释放 ──");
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
        ShowCaptured(sb, $"轨迹：{string.Join(" → ", log)}");
        ShowCaptured(sb, "注意顺序：Dispose 先于 catch 执行——因为 finally 在栈展开时先跑。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. Dispose 必须幂等 ──");
        log.Clear();
        var res = new TrackedResource("D", log);
        res.Dispose();
        res.Dispose();
        res.Dispose();
        ShowCaptured(sb, $"连续 Dispose 三次，轨迹：{string.Join(" → ", log)}（只真正清理了一次）");
        ShowCaptured(sb, "实现要点：内部 bool _disposed 守卫。不加守卫的话，重复释放句柄会抛异常或造成未定义行为。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 完整的一次性模式（含终结器）──");
        ShowCaptured(sb, "经典实现模板：");
        ShowCaptured(sb, "  ~MyClass() => Dispose(false);                          // 终结器：只清理非托管资源");
        ShowCaptured(sb, "  public void Dispose() { Dispose(true); GC.SuppressFinalize(this); }");
        ShowCaptured(sb, "  protected virtual void Dispose(bool disposing) {");
        ShowCaptured(sb, "      if (_disposed) return;");
        ShowCaptured(sb, "      if (disposing) { /* 托管资源，如 component.Dispose() */ }");
        ShowCaptured(sb, "      /* 非托管资源，如 SafeHandle / Marshal.FreeHGlobal */");
        ShowCaptured(sb, "      _disposed = true;");
        ShowCaptured(sb, "  }");
        ShowCaptured(sb, "两条规则：① 终结器里不要碰托管对象（它们可能已经被回收）；② Dispose 后调 GC.SuppressFinalize 避免重复。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. IAsyncDisposable：异步清理 ──");
        ShowCaptured(sb, "await using (var conn = new AsyncConnection()) { await conn.QueryAsync(); }");
        ShowCaptured(sb, "适合「关闭时要把缓冲刷到网络」的场景；DisposeAsync 返回 ValueTask，未完成时同步 Dispose 会阻塞。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 与 Python with 的对照 ──");
        var cmp = new (string Dim, string Cs, string Py)[]
        {
            ("入口", "IDisposable 接口 / using", "__enter__"),
            ("出口", "Dispose()", "__exit__(exc_type, exc, tb)"),
            ("能否感知异常", "不能（只知道要清理）", "能（收到异常信息）"),
            ("能否吞掉异常", "不能", "返回 True 可以"),
            ("异步版本", "IAsyncDisposable + await using", "async with / __aenter__"),
            ("释放顺序", "后进先出（栈）", "后进先出（ExitStack）"),
        };
        ShowCaptured(sb, string.Format("{0,-14}{1,-34}{2}", "维度", "C# using", "Python with"));
        foreach (var (dim, c, p) in cmp)
            ShowCaptured(sb, string.Format("{0,-14}{1,-34}{2}", dim, c, p));

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 常见误用 ──");
        var mistakes = new[]
        {
            "把 IDisposable 对象存进字段却从不释放（应实现 IDisposable 并转发）",
            "在 using 块内 return 该对象（对象出块就废了，返回了一个已释放的引用）",
            "忘了 using 一个返回 IDisposable 的工厂方法（编译器不报错，但句柄泄漏）",
            "自己 new 了 StreamReader 又用 using 包 Stream（双重释放，通常无害但要清楚顺序）",
        };
        foreach (var m in mistakes)
        ShowCaptured(sb, $"  · {m}");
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
