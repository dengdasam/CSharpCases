using System.Diagnostics;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 093 题 · time 模块III
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case093;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case093
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        ShowCaptured(sb, "四种「拿一个时间刻度」的方式：");
        ShowCaptured(sb);
        ShowCaptured(sb, $"  Environment.TickCount    = {Environment.TickCount,12}（自开机起毫秒数，int）");
        ShowCaptured(sb, $"  Environment.TickCount64  = {Environment.TickCount64,12}（long，不回绕）");
        ShowCaptured(sb, $"  Stopwatch.GetTimestamp() = {Stopwatch.GetTimestamp(),12}（高精度 tick 计数）");
        ShowCaptured(sb, $"  DateTime.Now.Ticks       = {DateTime.Now.Ticks,12}（100ns 为单位，但精度受系统时钟限制）");

        ShowCaptured(sb);
        ShowCaptured(sb, "溢出风险：");
        ShowCaptured(sb, $"  TickCount 是 int，约 2^31 ms = {int.MaxValue / 1000.0 / 86400:F1} 天后回绕为负数");
        ShowCaptured(sb, "  → 运行超过 49.7 天的服务若用 TickCount 算间隔，会算出巨大负数，");
        ShowCaptured(sb, "    典型症状：「运行了一个多月后定时任务突然疯狂触发」。");

        ShowCaptured(sb);
        ShowCaptured(sb, "实测一次小循环的精度（同一段代码四面镜子照）：");
        var sw = Stopwatch.StartNew();
        var tickStart = Environment.TickCount64;
        var dtStart = DateTime.UtcNow;
        var tsStart = Stopwatch.GetTimestamp();

        long acc = 0;
        for (var i = 0; i < 3_000_000; i++) acc += i;

        sw.Stop();
        var tickElapsed = Environment.TickCount64 - tickStart;
        var dtElapsed = (DateTime.UtcNow - dtStart).TotalMilliseconds;
        var tsElapsed = (Stopwatch.GetTimestamp() - tsStart) * 1000.0 / Stopwatch.Frequency;

        ShowCaptured(sb, $"  Stopwatch          {sw.Elapsed.TotalMilliseconds,8:F3} ms");
        ShowCaptured(sb, $"  TickCount64 差值   {tickElapsed,8} ms   （整数毫秒，粗）");
        ShowCaptured(sb, $"  DateTime 相减      {dtElapsed,8:F3} ms   （受系统时钟调整影响，可能为 0）");
        ShowCaptured(sb, $"  GetTimestamp 换算  {tsElapsed,8:F3} ms   （最精确）");
        ShowCaptured(sb, $"  （结果累加和 {acc}，避免优化器删掉循环）");

        ShowCaptured(sb);
        ShowCaptured(sb, "结论：");
        ShowCaptured(sb, "  · 测耗时 → Stopwatch（Stopwatch 内部就是 GetTimestamp 差值）");
        ShowCaptured(sb, "  · 判断「过了多久」（长周期/看门狗）→ TickCount64");
        ShowCaptured(sb, "  · 记录「什么时候发生」→ DateTimeOffset.UtcNow");
        ShowCaptured(sb, "  · 永远别用 DateTime 相减测性能");
    }
}
