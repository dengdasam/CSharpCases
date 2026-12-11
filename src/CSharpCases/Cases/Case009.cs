using System.Diagnostics;

namespace CSharpCases.Cases;

/// <summary>
/// 009 暂停一秒输出：每隔一秒打印一次时间，共 5 次。
/// 教学点：Thread.Sleep 阻塞线程 vs await Task.Delay 释放线程，后者是可扩展性的关键。
/// </summary>
public static class Case009
{
    public static string Number => "009";
    public static string Title => "暂停一秒输出";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("同步版（Thread.Sleep 阻塞当前线程）：");

        var sw = Stopwatch.StartNew();
        for (var i = 1; i <= 3; i++)
        {
            sb.AppendLine($"  {i}  {DateTime.Now:HH:mm:ss.fff}");
            Thread.Sleep(300);
        }

        sb.AppendLine($"  3 次共耗时 {sw.ElapsedMilliseconds} ms（串行，累加）");

        sb.AppendLine();
        sb.AppendLine("异步版（Task.Delay 期间线程可复用，三件事并发）：");
        sw.Restart();

        static async Task<string> Tick(int i, int delayMs)
        {
            await Task.Delay(delayMs);
            return $"  {i}  {DateTime.Now:HH:mm:ss.fff}";
        }

        var results = Task.WhenAll(Tick(1, 300), Tick(2, 300), Tick(3, 300)).GetAwaiter().GetResult();
        foreach (var line in results) sb.AppendLine(line);
        sb.AppendLine($"  3 次共耗时 {sw.ElapsedMilliseconds} ms（并发，约等于单次）");

        sb.AppendLine();
        sb.AppendLine("实测差异说明：Sleep 是阻塞式等待，Delay 是把线程还给线程池。");
        return sb.ToString().TrimEnd();
    }
}
