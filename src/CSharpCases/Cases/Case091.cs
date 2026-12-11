using System.Diagnostics;

namespace CSharpCases.Cases;

/// <summary>
/// 091 time 模块：获取当前时间。
/// 教学点：DateTime.Now（本地时区、受系统时钟调整影响）vs DateTimeOffset.Now（带偏移，更安全）
/// vs UtcNow（统一基准）；时间测量一律用 Stopwatch，不用 DateTime 相减。
/// </summary>
public static class Case091
{
    public static string Number => "091";
    public static string Title => "time 模块";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        var now = DateTime.Now;
        var utc = DateTime.UtcNow;
        var withOffset = DateTimeOffset.Now;

        sb.AppendLine("三种「现在」：");
        sb.AppendLine($"  DateTime.Now          {now:yyyy-MM-dd HH:mm:ss.fff}  Kind={now.Kind}");
        sb.AppendLine($"  DateTime.UtcNow       {utc:yyyy-MM-dd HH:mm:ss.fff}  Kind={utc.Kind}");
        sb.AppendLine($"  DateTimeOffset.Now    {withOffset:yyyy-MM-dd HH:mm:ss.fff zzz}  Offset={withOffset.Offset}");
        sb.AppendLine();

        sb.AppendLine($"本地与 UTC 相差 {withOffset.Offset}（时区：{TimeZoneInfo.Local.DisplayName}）");

        sb.AppendLine();
        sb.AppendLine("专门用于「计时」的类型是 Stopwatch，不是 DateTime：");
        var sw = Stopwatch.StartNew();
        Thread.Sleep(30);
        sw.Stop();
        sb.AppendLine($"  Stopwatch 测得 Sleep(30) 实际 {sw.Elapsed.TotalMilliseconds:F2} ms");
        sb.AppendLine($"  Stopwatch.IsHighResolution = {Stopwatch.IsHighResolution}，频率 {Stopwatch.Frequency} Hz");

        sb.AppendLine();
        sb.AppendLine("DateOnly / TimeOnly（.NET 6+）：只关心日期或时间时用这两个：");
        var onlyDate = DateOnly.FromDateTime(now);
        var onlyTime = TimeOnly.FromDateTime(now);
        sb.AppendLine($"  DateOnly.FromDateTime → {onlyDate:yyyy-MM-dd}（无时间部分，不受时区影响）");
        sb.AppendLine($"  TimeOnly.FromDateTime → {onlyTime:HH:mm:ss.fff}");

        sb.AppendLine();
        sb.AppendLine("选择建议：");
        sb.AppendLine("  · 记录事件发生时刻 → DateTimeOffset（带时区偏移，跨时区不变形）");
        sb.AppendLine("  · 只要本地展示时间 → DateTime.Now");
        sb.AppendLine("  · 存储/传输 → 一律 UTC（DateTimeKind.Utc），展示时再转本地");
        sb.AppendLine("  · 性能计时 → Stopwatch（不受系统时钟调整影响）");
        sb.AppendLine("  · 业务日期（生日/账单日）→ DateOnly（避免 00:00 时区歧义）");

        return sb.ToString().TrimEnd();
    }
}
