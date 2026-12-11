using System.Diagnostics;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 091 题 · time 模块
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case091;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case091
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        var now = DateTime.Now;
        var utc = DateTime.UtcNow;
        var withOffset = DateTimeOffset.Now;

        ShowCaptured(sb, "三种「现在」：");
        ShowCaptured(sb, $"  DateTime.Now          {now:yyyy-MM-dd HH:mm:ss.fff}  Kind={now.Kind}");
        ShowCaptured(sb, $"  DateTime.UtcNow       {utc:yyyy-MM-dd HH:mm:ss.fff}  Kind={utc.Kind}");
        ShowCaptured(sb, $"  DateTimeOffset.Now    {withOffset:yyyy-MM-dd HH:mm:ss.fff zzz}  Offset={withOffset.Offset}");
        ShowCaptured(sb);

        ShowCaptured(sb, $"本地与 UTC 相差 {withOffset.Offset}（时区：{TimeZoneInfo.Local.DisplayName}）");

        ShowCaptured(sb);
        ShowCaptured(sb, "专门用于「计时」的类型是 Stopwatch，不是 DateTime：");
        var sw = Stopwatch.StartNew();
        Thread.Sleep(30);
        sw.Stop();
        ShowCaptured(sb, $"  Stopwatch 测得 Sleep(30) 实际 {sw.Elapsed.TotalMilliseconds:F2} ms");
        ShowCaptured(sb, $"  Stopwatch.IsHighResolution = {Stopwatch.IsHighResolution}，频率 {Stopwatch.Frequency} Hz");

        ShowCaptured(sb);
        ShowCaptured(sb, "DateOnly / TimeOnly（.NET 6+）：只关心日期或时间时用这两个：");
        var onlyDate = DateOnly.FromDateTime(now);
        var onlyTime = TimeOnly.FromDateTime(now);
        ShowCaptured(sb, $"  DateOnly.FromDateTime → {onlyDate:yyyy-MM-dd}（无时间部分，不受时区影响）");
        ShowCaptured(sb, $"  TimeOnly.FromDateTime → {onlyTime:HH:mm:ss.fff}");

        ShowCaptured(sb);
        ShowCaptured(sb, "选择建议：");
        ShowCaptured(sb, "  · 记录事件发生时刻 → DateTimeOffset（带时区偏移，跨时区不变形）");
        ShowCaptured(sb, "  · 只要本地展示时间 → DateTime.Now");
        ShowCaptured(sb, "  · 存储/传输 → 一律 UTC（DateTimeKind.Utc），展示时再转本地");
        ShowCaptured(sb, "  · 性能计时 → Stopwatch（不受系统时钟调整影响）");
        ShowCaptured(sb, "  · 业务日期（生日/账单日）→ DateOnly（避免 00:00 时区歧义）");
    }
}
