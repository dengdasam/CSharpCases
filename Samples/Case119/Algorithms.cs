using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 119 题 · using 进阶
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case119;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case119
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();
        var log = new List<string>();

        ShowCaptured(sb, "── 1. 三种形式的语法对照 ──");
        ShowCaptured(sb, "  using (var x = Make()) { ... }        // 语句：块结束释放");
        ShowCaptured(sb, "  using var x = Make();                 // 声明：作用域结束释放（C# 8）");
        ShowCaptured(sb, "  await using (var x = MakeAsync())     // 异步语句（C# 8）");
        ShowCaptured(sb, "  await using var x = MakeAsync();      // 异步声明（C# 8）");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. using 声明的作用域 = 所在块，而不是方法 ──");
        log.Clear();
        {
            using var scoped = new Probe("块内声明", log);
            log.Add("块内使用");
        }   // 这里释放
        log.Add("块外（已经释放了）");
        ShowCaptured(sb, $"轨迹：{string.Join(" → ", log)}");
        ShowCaptured(sb, "如果写成 using 声明在方法顶部，它会活到方法结束——可能持有资源比预期久得多。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 同一个 using 语句里声明多个资源 ──");
        log.Clear();
        using (var a = new Probe("A", log))
        using (var b = new Probe("B", log))
        using (var c = new Probe("C", log))
        {
            log.Add("三个都在");
        }
        ShowCaptured(sb, $"释放顺序：{string.Join(" → ", log)}（C→B→A，栈序）");
        ShowCaptured(sb, "注意：C# **不支持** using (var a = X(), b = Y()) 这种逗号写法（那是 C++ 的习惯）。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 换掉资源变量名：using (var x = A) { x = B; } 不会释放 B ──");
        log.Clear();
        using (var x = new Probe("原始", log))
        {
            // x = new Probe("新的", log);   // 编译报错：using 变量是只读的（readonly）
            log.Add("using 变量是 readonly，编译器直接拦住重新赋值");
        }
        ShowCaptured(sb, $"轨迹：{string.Join(" → ", log)}");
        ShowCaptured(sb, "这是设计上的善意：C# 不允许在 using 块里给资源重新赋值，避免「新资源不被释放」的静默泄漏。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 异常路径里的 finally 顺序 ──");
        log.Clear();
        try
        {
            using var outer = new Probe("外层", log);
            try
            {
                using var inner = new Probe("内层", log);
                log.Add("抛异常");
                throw new InvalidOperationException("内层故障");
            }
            finally
            {
                log.Add("内层 finally");
            }
        }
        catch (InvalidOperationException ex)
        {
            log.Add($"最外层捕获：{ex.Message}");
        }
        ShowCaptured(sb, $"轨迹：{string.Join(" → ", log)}");
        ShowCaptured(sb, "顺序是「内层 Dispose → 内层 finally → 外层 Dispose → catch」，用的是标准栈展开。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. IAsyncDisposable：真跑一遍 ──");
        log.Clear();
        AsyncRun(sb, log);
        ShowCaptured(sb, $"轨迹：{string.Join(" → ", log)}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 同时实现两套接口时的释放策略 ──");
        ShowCaptured(sb, "类可以同时实现 IDisposable 和 IAsyncDisposable。推荐做法：");
        ShowCaptured(sb, "  public void Dispose() => DisposeAsync().AsTask().GetAwaiter().GetResult();  // 同步路径兜底");
        ShowCaptured(sb, "  public async ValueTask DisposeAsync() { await FlushAsync(); await CloseAsync(); }");
        ShowCaptured(sb, "这样无论调用方用 using 还是 await using，都能正确释放。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 三个容易静默出错的场景 ──");
        var pitfalls = new[]
        {
            "DI 容器注册了 IDisposable 但用了 Transient 生命周期 → 容器只跟踪自己创建的，手工 new 的不会释放",
            "Task.Run(async () => { using var x = ...; }) 里忘了 await 这个 Task → 异常被吞，资源可能提前释放",
            "返回 Task<Stream> 的方法，调用方 await 后忘了 using → 流的 Dispose 责任被静默转移",
        };
        foreach (var p in pitfalls)
        ShowCaptured(sb, $"  · {p}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 速查：该用哪种 using ──");
        var guide = new (string Scene, string Form)[]
        {
            ("方法内几个地方都用同一个资源", "using 声明（作用域=方法或块）"),
            ("只在很短的代码块里用", "using 语句（显式限制范围）"),
            ("资源有 async 清理", "await using"),
            ("资源实现了 IAsyncDisposable 但没有 async 上下文", "using（同步 Dispose 通常会阻塞等待）"),
        };
        foreach (var (scene, form) in guide)
        ShowCaptured(sb, $"  {scene,-42}{form}");
    }

    private static void AsyncRun(System.Text.StringBuilder sb, List<string> log)
        {
            // 顶层同步方法里跑 async，用 GetAwaiter().GetResult() 干净地等待
            AsyncImpl().GetAwaiter().GetResult();
            return;

            async Task AsyncImpl()
            {
                await using (var res = new AsyncProbe("异步资源", log))
                {
                    log.Add("使用异步资源");
                    await Task.Delay(10);
                    log.Add("做完异步操作");
                }
                log.Add("已释放");
            }
        }

    internal sealed class Probe(string name, List<string> log) : IDisposable
        {
            private bool _disposed;
            public void Dispose()
            {
                if (_disposed) return;
                _disposed = true;
                log.Add($"{name}:Dispose");
            }
        }

    internal sealed class AsyncProbe(string name, List<string> log) : IAsyncDisposable
        {
            private bool _disposed;

            public async ValueTask DisposeAsync()
            {
                if (_disposed) return;
                _disposed = true;
                await Task.Delay(5);              // 模拟「把缓冲刷到网络」
                log.Add($"{name}:DisposeAsync");
            }
        }
}
