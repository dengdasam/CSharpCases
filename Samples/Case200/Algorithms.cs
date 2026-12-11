using System.Collections.Concurrent;
using System.Diagnostics;
using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 200 题 · 线程与异步
///
/// 这一题把「并发」的四个层次讲清楚，并且**真的跑出竞态**：
///
///   1. Thread           —— 最底层，手动管理，几乎不用了
///   2. Task / Task.Run  —— 线程池上的工作单元，现代主流
///   3. async / await    —— 不占线程的「异步」，适合 IO
///   4. Parallel / PLINQ —— 数据并行，把一个循环拆到多核
///
/// 核心概念：竞态（race condition）、原子性、lock、Interlocked、
/// 线程安全集合、死锁、async 的「异步陷阱」（async void）。
/// </summary>
public static class Case200
{
    private static int _counter;
    private static readonly object Gate = new();
    private static int _lockedCounter;

    /// <summary>错误的累加：读-改-写三步不是原子的，多线程会丢更新。</summary>
    public static void IncrementUnsafe() => _counter++;

    /// <summary>用 lock 保护：同一时刻只有一个线程能进来。</summary>
    public static void IncrementWithLock()
    {
        lock (Gate) _lockedCounter++;
    }

    /// <summary>用 Interlocked：无锁原子操作，比 lock 快。</summary>
    public static int _interlocked;

    /// <summary>异步方法：await 期间不占线程。</summary>
    public static async Task<string> FetchAsync(int id, int delayMs)
    {
        await Task.Delay(delayMs);
        return $"任务{id} 完成（{delayMs}ms）";
    }

    /// <summary>演示死锁的错误写法（只在注释里说明，不真跑，否则会挂住）。</summary>
    public static readonly object LockA = new();
    public static readonly object LockB = new();

    public static async Task RunAsync()
    {
        Show("── 1. 竞态复现：不加保护的累加会丢数据 ──");
        const int threads = 8;
        const int perThread = 100_000;

        _counter = 0;
        var workers = new Thread[threads];
        for (var t = 0; t < threads; t++)
        {
            workers[t] = new Thread(() =>
            {
                for (var i = 0; i < perThread; i++) IncrementUnsafe();
            });
        }
        foreach (var w in workers) w.Start();
        foreach (var w in workers) w.Join();

        Show($"  {threads} 个线程各加 {perThread:N0} 次，期望 {threads * perThread:N0}");
        Show($"  实际结果：{_counter:N0}（丢了 {threads * perThread - _counter:N0} 次更新）");
        Show($"  ↑ 这就是竞态：`_counter++` 编译成「读 → 加 1 → 写回」三步，线程在这三步之间被切换就会互相覆盖。");
        Show();

        Show("── 2. 用 lock 修复 ──");
        _lockedCounter = 0;
        var sw = Stopwatch.StartNew();
        var safeWorkers = new Thread[threads];
        for (var t = 0; t < threads; t++)
        {
            safeWorkers[t] = new Thread(() =>
            {
                for (var i = 0; i < perThread; i++) IncrementWithLock();
            });
        }
        foreach (var w in safeWorkers) w.Start();
        foreach (var w in safeWorkers) w.Join();
        sw.Stop();
        Show($"  lock 版本结果：{_lockedCounter:N0}  ← 一次不丢 ✓");
        Show($"  耗时 {sw.Elapsed.TotalMilliseconds:F1} ms（比无锁慢，但正确）");
        Show();

        Show("── 3. 用 Interlocked 修复（无锁，更快） ──");
        _interlocked = 0;
        sw.Restart();
        var fastWorkers = new Thread[threads];
        for (var t = 0; t < threads; t++)
        {
            fastWorkers[t] = new Thread(() =>
            {
                for (var i = 0; i < perThread; i++) Interlocked.Increment(ref _interlocked);
            });
        }
        foreach (var w in fastWorkers) w.Start();
        foreach (var w in fastWorkers) w.Join();
        sw.Stop();
        Show($"  Interlocked 版本结果：{_interlocked:N0}  ← 正确 ✓");
        Show($"  耗时 {sw.Elapsed.TotalMilliseconds:F1} ms");
        Show("  Interlocked 用 CPU 的原子指令（x86 的 lock xadd），没有锁竞争、不会阻塞线程。");
        Show("  能用 Interlocked 就别用 lock：计数、标志位、累加都用它。");
        Show();

        Show("── 4. Task：线程池上的工作单元 ──");
        sw.Restart();
        var tasks = new Task[threads];
        var taskCounter = 0;
        for (var t = 0; t < threads; t++)
        {
            tasks[t] = Task.Run(() =>
            {
                for (var i = 0; i < perThread; i++) Interlocked.Increment(ref taskCounter);
            });
        }
        Task.WaitAll(tasks);
        sw.Stop();
        Show($"  8 个 Task 各加 {perThread:N0} 次 → {taskCounter:N0} ✓，耗时 {sw.Elapsed.TotalMilliseconds:F1} ms");
        Show("  Task 不新建线程，而是从线程池借——启动开销比 new Thread 小得多。");
        Show("  8 个 Task 也不一定用 8 个线程，线程池会按 CPU 核数调度。");
        Show($"  本机逻辑核数：{Environment.ProcessorCount}");
        Show();

        Show("── 5. Task.WhenAll：并发发起，一起等 ──");
        sw.Restart();
        var parallel = await Task.WhenAll(
            FetchAsync(1, 300), FetchAsync(2, 300), FetchAsync(3, 300), FetchAsync(4, 300));
        sw.Stop();
        Show($"  4 个各 300ms 的任务并发跑，总耗时 {sw.Elapsed.TotalMilliseconds:F0} ms");
        Show($"  （如果串行会是 1200ms，并发只要 300ms 左右）");
        foreach (var r in parallel) Show($"    {r}");
        Show();

        Show("── 6. Sequential vs Parallel：为什么并发快 ──");
        sw.Restart();
        for (var i = 1; i <= 4; i++) await FetchAsync(i, 100);
        sw.Stop();
        var tSeq = sw.Elapsed.TotalMilliseconds;

        sw.Restart();
        await Task.WhenAll(Enumerable.Range(1, 4).Select(i => FetchAsync(i, 100)));
        sw.Stop();
        var tPar = sw.Elapsed.TotalMilliseconds;
        Show($"  串行 4 × 100ms：{tSeq:F0} ms");
        Show($"  并发 4 × 100ms：{tPar:F0} ms");
        Show($"  快了 {tSeq / Math.Max(tPar, 1):F1} 倍");
        Show("  Task.Delay 期间不占线程——这就是 async 的价值：等 IO 时不烧 CPU、不占线程。");
        Show();

        Show("── 7. async 的好处：同样耗时，占用线程数差很多 ──");
        sw.Restart();
        var threadIds = new ConcurrentBag<int>();
        await Task.WhenAll(Enumerable.Range(1, 20).Select(async i =>
        {
            await Task.Delay(50);
            threadIds.Add(Environment.CurrentManagedThreadId);
        }));
        sw.Stop();
        Show($"  20 个 async 任务，耗时 {sw.Elapsed.TotalMilliseconds:F0} ms");
        Show($"  用到的不同线程数：{threadIds.Distinct().Count()}  ← await 前后可能换线程");
        Show("  await 恢复执行时不保证回到原线程（除非有 SynchronizationContext，比如 UI 线程）。");
        Show();

        Show("── 8. Parallel.For：数据并行 ──");
        var total = 0L;
        sw.Restart();
        Parallel.For(0, 1_000_000, i =>
        {
            if (i % 1000 == 0) Interlocked.Add(ref total, i);
        });
        sw.Stop();
        Show($"  Parallel.For 遍历 100 万，耗时 {sw.Elapsed.TotalMilliseconds:F1} ms");
        Show($"  累加部分结果：{total:N0}");
        Show("  适合「每个元素独立计算」的场景（图像处理、批量转换）。");
        Show("  ⚠ 循环体里有共享可变状态就必须同步，否则退化成竞态，比串行还慢。");
        Show();

        Show("── 9. 线程安全集合 ──");
        var bag = new ConcurrentBag<int>();
        var dict = new ConcurrentDictionary<string, int>();
        sw.Restart();
        Parallel.For(0, 10_000, i =>
        {
            bag.Add(i);
            dict.AddOrUpdate("count", 1, (_, v) => v + 1);
        });
        sw.Stop();
        Show($"  ConcurrentBag 装进 {bag.Count:N0} 个（应 10,000）");
        Show($"  ConcurrentDictionary 计数 = {dict["count"]:N0}（应 10,000）");
        Show($"  耗时 {sw.Elapsed.TotalMilliseconds:F1} ms");
        Show("  System.Collections.Concurrent 提供了：");
        Show("    ConcurrentBag / ConcurrentQueue / ConcurrentStack   并发集合");
        Show("    ConcurrentDictionary                                 并发字典");
        Show("    BlockingCollection                                   生产者-消费者队列");
        Show("  注意：普通 List/Dictionary 在多线程下**会静默损坏**（内部数组被并发扩容），不只是丢数据。");
        Show();

        Show("── 10. async / await 的三个禁忌 ──");
        Show("  禁忌 1：async void");
        Show("    异常无法被调用方捕获，会直接崩进程。只允许用在事件处理器。");
        Show("    正确写法是 async Task，让调用方 await 或接 TaskScheduler.UnobservedTaskException。");
        Show();
        Show("  禁忌 2：.Result / .Wait() 阻塞 async 代码");
        Show("    在 UI 或 ASP.NET 上的同步上下文里，会导致死锁（线程池线程等 UI 线程，UI 线程等你返回）。");
        Show("    正确做法：一路 async 到底，别中途同步等待。");
        Show();
        Show("  禁忌 3：忘了 await");
        Show("    var t = DoAsync();  // 没 await → 异常被吞、时序错乱");
        Show("    编译器给 CS4014 警告就是在提醒你。");
        Show();

        Show("── 11. 死锁：两个锁互相等待 ──");
        Show("  经典写法（本题不真跑，会挂住进程）：");
        Show("    线程1: lock(LockA) { Thread.Sleep(10); lock(LockB) { ... } }");
        Show("    线程2: lock(LockB) { Thread.Sleep(10); lock(LockA) { ... } }");
        Show("  线程1 持 A 等 B，线程2 持 B 等 A → 永久等待。");
        Show("  避免方法：");
        Show("    · 全局约定加锁顺序（如按对象 hash 排序后依次加）");
        Show("    · 用 Monitor.TryEnter(timeout) 代替 lock，超时放弃");
        Show("    · 尽量只持一个锁，缩短临界区");
        Show();
        Show("  实测「按固定顺序加锁」不会死锁：");
        var lockSw = Stopwatch.StartNew();
        var t1 = Task.Run(() => { lock (LockA) { lock (LockB) { } } });
        var t2 = Task.Run(() => { lock (LockA) { lock (LockB) { } } });
        var finished = Task.WaitAll([t1, t2], TimeSpan.FromSeconds(3));
        lockSw.Stop();
        Show($"    两个任务按 A→B 顺序加锁，耗时 {lockSw.Elapsed.TotalMilliseconds:F1} ms，"
             + $"{(finished ? "正常结束 ✓" : "超时（死锁）✗")}");
        Show();

        Show("── 12. 什么时候用哪个：决策表 ──");
        (string 场景, string 选型)[] decision =
        [
            ("等 IO（网络、磁盘、数据库）", "async / await，不占线程"),
            ("CPU 密集且可切分", "Parallel.For / PLINQ / Task.Run"),
            ("CPU 密集但要求低延迟响应", "Task.Run + await（别占 UI 线程）"),
            ("简单计数/标志", "Interlocked，不要 lock"),
            ("复杂临界区（多字段一致性）", "lock 或 SemaphoreSlim"),
            ("生产者-消费者", "Channel<T>（现代）或 BlockingCollection"),
            ("定时任务", "PeriodicTimer / Timer"),
            ("需要真正的独占线程", "new Thread（极少见）"),
        ];
        foreach (var (scene, choice) in decision)
            Show($"  {scene,-30} → {choice}");
        Show();

        Show("── 13. CancellationToken：可取消的并发 ──");
        using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(50));
        var cancelled = 0;
        var completed = 0;
        var cancelTasks = Enumerable.Range(1, 10).Select(async i =>
        {
            try
            {
                await Task.Delay(200, cts.Token);
                Interlocked.Increment(ref completed);
            }
            catch (OperationCanceledException)
            {
                Interlocked.Increment(ref cancelled);
            }
        }).ToArray();
        await Task.WhenAll(cancelTasks);
        Show($"  10 个任务（各需 200ms），第 50ms 时取消：完成 {completed} 个，取消 {cancelled} 个");
        Show("  所有公开的异步 API 都应该接受 CancellationToken——这是可运维性的基础。");
        Show();

        Show("── 14. 异常在并发中的传播 ──");
        try
        {
            await Task.WhenAll(
                Task.Run(() => throw new InvalidOperationException("任务1炸了")),
                Task.Run(() => throw new ArgumentException("任务2也炸了")));
        }
        catch (Exception e)
        {
            // await 会把 AggregateException 拆开，只抛其中第一个（哪个先抛不确定）
            Show($"  await Task.WhenAll 抛出的异常类型：{e.GetType().Name}（不是 AggregateException）");
            Show($"  消息：{e.Message}");
            Show("  → await 帮你「解包」了：AggregateException 里的第一个异常被直接抛出，");
            Show("    另外那个异常你根本看不到——这就是「并发异常容易漏」的原因。");
        }
        // 想拿到全部异常，得用 Task.WaitAll 或访问 Task.Exception
        var f1 = Task.Run(() => throw new InvalidOperationException("A 炸了"));
        var f2 = Task.Run(() => throw new ArgumentException("B 炸了"));
        try { Task.WaitAll(f1, f2); }
        catch (AggregateException agg)
        {
            var flat = agg.Flatten().InnerExceptions;
            Show();
            Show($"  改用 Task.WaitAll → 拿到 AggregateException，内含 {flat.Count} 个：");
            foreach (var inner in flat) Show($"    {inner.GetType().Name}: {inner.Message}");
        }
        Show("  await 单个 Task 时，异常会被「解包」成原始类型抛给你；");
        Show("  用 Task.Wait / .Result 时，拿到的是 AggregateException。这是两套不同的错误处理。");
        Show();

        Show("本题要点：");
        Show("  1. `x++` 不是原子的；多线程累加用 Interlocked，复杂逻辑用 lock。");
        Show("  2. Task 从线程池借线程，成本远低于 new Thread；Task.WhenAll 让 IO 并发而不是串行等待。");
        Show("  3. async 的价值是「等待时不占线程」，不是「让单次操作更快」。");
        Show("  4. 禁用 async void、禁用 .Result、禁止忘 await —— 这三条踩了就很难查。");
        Show("  5. 普通 List/Dictionary 多线程下会静默损坏，必须换 Concurrent 系列。");
        Show("  6. 死锁靠「固定加锁顺序」预防，不是靠运气。");
    }
}
