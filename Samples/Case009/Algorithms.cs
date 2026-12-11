using System.Diagnostics;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 009 题 · 暂停一秒输出
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case009;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case009
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();
        ShowCaptured(sb, "同步版（Thread.Sleep 阻塞当前线程）：");

        var sw = Stopwatch.StartNew();
        for (var i = 1; i <= 3; i++)
        {
            ShowCaptured(sb, $"  {i}  {DateTime.Now:HH:mm:ss.fff}");
            Thread.Sleep(300);
        }

        ShowCaptured(sb, $"  3 次共耗时 {sw.ElapsedMilliseconds} ms（串行，累加）");

        ShowCaptured(sb);
        ShowCaptured(sb, "异步版（Task.Delay 期间线程可复用，三件事并发）：");
        sw.Restart();

        static async Task<string> Tick(int i, int delayMs)
        {
            await Task.Delay(delayMs);
            return $"  {i}  {DateTime.Now:HH:mm:ss.fff}";
        }

        var results = Task.WhenAll(Tick(1, 300), Tick(2, 300), Tick(3, 300)).GetAwaiter().GetResult();
        foreach (var line in results)
        ShowCaptured(sb, line);
        ShowCaptured(sb, $"  3 次共耗时 {sw.ElapsedMilliseconds} ms（并发，约等于单次）");

        ShowCaptured(sb);
        ShowCaptured(sb, "实测差异说明：Sleep 是阻塞式等待，Delay 是把线程还给线程池。");
    }
}
