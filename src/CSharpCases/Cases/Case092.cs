using System.Diagnostics;

namespace CSharpCases.Cases;

/// <summary>
/// 092 time 模块II：精确测量代码段耗时。
/// 教学点：Stopwatch 的高精度读法（ElapsedTicks / Elapsed.TotalMilliseconds / ElapsedTicks / Frequency）；
/// 以及计时陷阱：JIT 预热、多线程下 Frequency 不稳、测太快反而测不准。
/// </summary>
public static class Case092
{
    public static string Number => "092";
    public static string Title => "time 模块II";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        sb.AppendLine($"Stopwatch.Frequency = {Stopwatch.Frequency}（每秒 tick 数）");
        sb.AppendLine($"Stopwatch.IsHighResolution = {Stopwatch.IsHighResolution}");
        sb.AppendLine();

        sb.AppendLine("测三次累加 1000 万次的耗时（第一次含 JIT 会明显偏慢）：");
        for (var round = 1; round <= 3; round++)
        {
            var sw = Stopwatch.StartNew();
            long sum = 0;
            for (var i = 0; i < 10_000_000; i++) sum += i;
            sw.Stop();

            sb.AppendLine($"  第 {round} 轮：{sw.Elapsed.TotalMilliseconds,8:F2} ms   ticks={sw.ElapsedTicks,10}   结果={sum}");
        }

        sb.AppendLine();
        sb.AppendLine("精确换算（比 Elapsed.TotalMilliseconds 更细）：");
        var sw2 = Stopwatch.StartNew();
        _ = string.Join(",", Enumerable.Range(1, 1000));
        sw2.Stop();
        var ms = sw2.ElapsedTicks * 1000.0 / Stopwatch.Frequency;
        sb.AppendLine($"  Elapsed.TotalMilliseconds = {sw2.Elapsed.TotalMilliseconds:F4}");
        sb.AppendLine($"  手工换算 elapsedTicks*1000/freq = {ms:F4}");
        sb.AppendLine($"  两者差异 {Math.Abs(ms - sw2.Elapsed.TotalMilliseconds):E2} ms（精度损失可忽略）");

        sb.AppendLine();
        sb.AppendLine("Stopwatch.StartNew() vs 手动 Start/Stop 复用同一实例：");
        var reusable = new Stopwatch();
        var timings = new List<double>();
        for (var i = 0; i < 3; i++)
        {
            reusable.Restart();     // 清零并开始，等价于 Reset + Start
            _ = Enumerable.Range(1, 10_000).Sum();
            reusable.Stop();
            timings.Add(reusable.Elapsed.TotalMilliseconds);
        }
        sb.AppendLine($"  三次读数：[{string.Join(", ", timings.Select(t => $"{t:F4}"))}] ms");

        sb.AppendLine();
        sb.AppendLine("计时陷阱：");
        sb.AppendLine("  1. 忘了预热：第一次调用含 JIT 编译，可能慢 10~100 倍");
        sb.AppendLine("  2. 被测代码太快（< 100ns）：单次测量的误差比被测代码还大，要循环 N 次再除");
        sb.AppendLine("  3. 优化器可能把无副作用的代码整个删掉 —— 所以上面的 sum 要真的输出");
        sb.AppendLine("  4. DateTime.Now 精度只有约 15ms（依赖系统时钟），绝不能用来计时");

        sb.AppendLine();
        sb.AppendLine("Debug 与 Release 的差距（这常被忽略）：");
        sb.AppendLine("  Debug 模式不内联、不优化，同一个循环可能慢 3~10 倍。");
        sb.AppendLine("  做性能对比务必 `dotnet run -c Release`。");

        return sb.ToString().TrimEnd();
    }
}
