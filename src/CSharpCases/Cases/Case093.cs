using System.Diagnostics;

namespace CSharpCases.Cases;

/// <summary>
/// 093 time 模块III：几种「粗略计时」API 的差异与精度。
/// 教学点：Environment.TickCount（int，约 49.7 天溢出）、TickCount64（不回绕）、
/// Stopwatch（高精度）、DateTime.Now（最粗）；
/// 生产代码里「长时间运行的服务」必须用 TickCount64 或 Stopwatch。
/// </summary>
public static class Case093
{
    public static string Number => "093";
    public static string Title => "time 模块III";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        sb.AppendLine("四种「拿一个时间刻度」的方式：");
        sb.AppendLine();
        sb.AppendLine($"  Environment.TickCount    = {Environment.TickCount,12}（自开机起毫秒数，int）");
        sb.AppendLine($"  Environment.TickCount64  = {Environment.TickCount64,12}（long，不回绕）");
        sb.AppendLine($"  Stopwatch.GetTimestamp() = {Stopwatch.GetTimestamp(),12}（高精度 tick 计数）");
        sb.AppendLine($"  DateTime.Now.Ticks       = {DateTime.Now.Ticks,12}（100ns 为单位，但精度受系统时钟限制）");

        sb.AppendLine();
        sb.AppendLine("溢出风险：");
        sb.AppendLine($"  TickCount 是 int，约 2^31 ms = {int.MaxValue / 1000.0 / 86400:F1} 天后回绕为负数");
        sb.AppendLine("  → 运行超过 49.7 天的服务若用 TickCount 算间隔，会算出巨大负数，");
        sb.AppendLine("    典型症状：「运行了一个多月后定时任务突然疯狂触发」。");

        sb.AppendLine();
        sb.AppendLine("实测一次小循环的精度（同一段代码四面镜子照）：");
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

        sb.AppendLine($"  Stopwatch          {sw.Elapsed.TotalMilliseconds,8:F3} ms");
        sb.AppendLine($"  TickCount64 差值   {tickElapsed,8} ms   （整数毫秒，粗）");
        sb.AppendLine($"  DateTime 相减      {dtElapsed,8:F3} ms   （受系统时钟调整影响，可能为 0）");
        sb.AppendLine($"  GetTimestamp 换算  {tsElapsed,8:F3} ms   （最精确）");
        sb.AppendLine($"  （结果累加和 {acc}，避免优化器删掉循环）");

        sb.AppendLine();
        sb.AppendLine("结论：");
        sb.AppendLine("  · 测耗时 → Stopwatch（Stopwatch 内部就是 GetTimestamp 差值）");
        sb.AppendLine("  · 判断「过了多久」（长周期/看门狗）→ TickCount64");
        sb.AppendLine("  · 记录「什么时候发生」→ DateTimeOffset.UtcNow");
        sb.AppendLine("  · 永远别用 DateTime 相减测性能");

        return sb.ToString().TrimEnd();
    }
}
