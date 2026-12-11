using System.Globalization;
using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 190 题 · 日期时间
///
/// C# 的日期时间有四个类型，选错会出真事故：
///
///   DateTime         —— 有 Kind（Utc / Local / Unspecified），混用会算错
///   DateTimeOffset   —— 带明确的 UTC 偏移，跨时区场景的正解
///   DateOnly         —— .NET 6+，只有日期（生日、账单日）
///   TimeOnly         —— .NET 6+，只有时间（营业时间、闹钟）
///
/// 核心教训：DateTime 是一个「不自带时区」的类型，靠 Kind 字段打标记，
/// 而算术运算偏偏不看 Kind——所以 Utc 减 Local 会得到一个毫无意义的数。
/// </summary>
public static class Case190
{
    public static void Run()
    {
        Show("── 1. 四个类型，先分清用途 ──");
        var now = new DateTime(2026, 3, 15, 14, 30, 45, DateTimeKind.Utc);
        var dto = new DateTimeOffset(2026, 3, 15, 22, 30, 45, TimeSpan.FromHours(8));
        var date = new DateOnly(2026, 3, 15);
        var time = new TimeOnly(14, 30, 45);

        Show($"  DateTime       {now:yyyy-MM-dd HH:mm:ss}  Kind={now.Kind}");
        Show($"  DateTimeOffset {dto:yyyy-MM-dd HH:mm:ss zzz}  Offset={dto.Offset}");
        Show($"  DateOnly       {date:yyyy-MM-dd}  （没有时间部分，占 4 字节）");
        Show($"  TimeOnly       {time:HH:mm:ss}  （没有日期部分，占 8 字节）");
        Show();

        Show("── 2. DateTime.Now vs UtcNow：差的不是 8 小时那么简单 ──");
        var localNow = DateTime.Now;
        var utcNow = DateTime.UtcNow;
        Show($"  DateTime.Now   ：{localNow:yyyy-MM-dd HH:mm:ss}  Kind={localNow.Kind}");
        Show($"  DateTime.UtcNow：{utcNow:yyyy-MM-dd HH:mm:ss}  Kind={utcNow.Kind}");
        Show($"  本机时区       ：{TimeZoneInfo.Local.Id}（{TimeZoneInfo.Local.BaseUtcOffset}）");
        Show("  Kind 只是为了让你知道「这是个什么时间」，它不参与任何运算。");
        Show();

        Show("── 3. 陷阱：Kind 不参与运算 ──");
        var a = new DateTime(2026, 3, 15, 8, 0, 0, DateTimeKind.Utc);
        var b = new DateTime(2026, 3, 15, 16, 0, 0, DateTimeKind.Local);
        Show($"  a = {a:HH:mm} (UTC)   b = {b:HH:mm} (Local)");
        Show($"  b - a = {b - a}");
        Show("  这两个其实是「同一时刻」（东八区 16:00 = UTC 08:00），但相减得到 8 小时。");
        Show("  因为 DateTime 减法只比字面数字，完全不管 Kind。这就是它最容易出事故的地方。");
        Show();

        Show("── 4. DateTimeOffset 才是跨时区的正解 ──");
        var dtoA = new DateTimeOffset(2026, 3, 15, 8, 0, 0, TimeSpan.Zero);
        var dtoB = new DateTimeOffset(2026, 3, 15, 16, 0, 0, TimeSpan.FromHours(8));
        Show($"  A = {dtoA:HH:mm} +00:00");
        Show($"  B = {dtoB:HH:mm} +08:00");
        Show($"  A == B ？ {dtoA == dtoB}   ← 内部按 UTC 瞬时比较，正确！");
        Show($"  B - A = {dtoB - dtoA}");
        Show($"  但 ToString 不同：A 在 UTC 下是 {dtoA.UtcDateTime:HH:mm}，B 在 UTC 下是 {dtoB.UtcDateTime:HH:mm}");
        Show("  DateTimeOffset 存的是「UTC 瞬时 + 偏移量」，所以永远知道自己处在哪个时区。");
        Show();

        Show("── 5. 转换：DateTime ↔ DateTimeOffset ──");
        Show($"  DateTime(Utc).ToOffset(+08:00) → {a.ToUniversalTime():HH:mm} (UTC) → "
             + $"{new DateTimeOffset(a).ToOffset(TimeSpan.FromHours(8)):HH:mm zzz}");
        Show($"  dtoA.UtcDateTime   = {dtoA.UtcDateTime:HH:mm} (Kind={dtoA.UtcDateTime.Kind})");
        Show($"  dtoA.LocalDateTime = {dtoA.LocalDateTime:HH:mm} (Kind={dtoA.LocalDateTime.Kind})");
        Show($"  dtoA.DateTime      = {dtoA.DateTime:HH:mm} (Kind={dtoA.DateTime.Kind}) ← 偏移被丢掉，最危险");
        Show("  经验法则：.DateTime 几乎总是错的，要用就用 .UtcDateTime 或 .LocalDateTime。");
        Show();

        Show("── 6. TimeSpan：不是日期，是「一段长度」 ──");
        var ts = new TimeSpan(2, 14, 30, 45, 500);
        Show($"  new TimeSpan(2, 14, 30, 45, 500) = {ts}");
        Show($"  Days={ts.Days} Hours={ts.Hours} Minutes={ts.Minutes} Seconds={ts.Seconds} Ms={ts.Milliseconds}");
        Show($"  TotalDays={ts.TotalDays:F6}  TotalHours={ts.TotalHours:F4}  TotalMinutes={ts.TotalMinutes:F2}");
        Show($"  FromDays(1.5)     = {TimeSpan.FromDays(1.5)}");
        Show($"  FromMinutes(90)   = {TimeSpan.FromMinutes(90)}");
        Show($"  FromSeconds(3661) = {TimeSpan.FromSeconds(3661)}");
        Show();

        Show("── 7. 加减：用 AddXxx，不要用运算符碰 DateTime ──");
        var baseDate = new DateTime(2026, 1, 31);
        Show($"  基准：{baseDate:yyyy-MM-dd}");
        Show($"  AddDays(1)    → {baseDate.AddDays(1):yyyy-MM-dd}");
        Show($"  AddMonths(1)  → {baseDate.AddMonths(1):yyyy-MM-dd}   ← 1/31 + 1 月 = 2/28（自动收缩到月末）");
        Show($"  AddMonths(2)  → {baseDate.AddMonths(2):yyyy-MM-dd}");
        Show($"  AddYears(1)   → {baseDate.AddYears(1):yyyy-MM-dd}   ← 正常推一年");
        var leapDay = new DateTime(2024, 2, 29);
        Show($"  闰日 {leapDay:yyyy-MM-dd} + 1 年 → {leapDay.AddYears(1):yyyy-MM-dd}");
        Show("  AddMonths / AddYears 会「夹到月末」，所以 1/31+1月 不是 3/3 而是 2/28。");
        Show();

        Show("── 8. 两个日期差多少天：别用 TotalDays 四舍五入 ──");
        var start = new DateTime(2026, 1, 1, 23, 0, 0);
        var end = new DateTime(2026, 1, 2, 1, 0, 0);
        var span = end - start;
        Show($"  1/1 23:00 → 1/2 01:00");
        Show($"    跨了几「天」？TotalDays = {span.TotalDays}（2 小时 = 0.083 天）");
        Show($"    日历上差 {(end.Date - start.Date).TotalDays:F0} 天 ← 想要的答案（只比日期部分）");
        Show($"    (int)span.TotalDays = {(int)span.TotalDays} ← 错的，被截断成 0");
        Show();

        Show("── 9. 格式化：标准串和自定义串 ──");
        var f = new DateTime(2026, 3, 5, 9, 8, 7);
        Show($"  源：{f:yyyy-MM-dd HH:mm:ss}");
        foreach (var fmt in new[] { "d", "D", "t", "T", "f", "F", "g", "G", "s", "u", "o", "R" })
            Show($"    \"{fmt}\"  → {f.ToString(fmt, CultureInfo.InvariantCulture)}");
        Show("  注意：标准串受 CultureInfo 影响。要做机器可读的输出，用 \"o\"（ISO 8601 往返格式）");
        Show($"  \"o\" → {f.ToString("o")}");
        Show();

        Show("── 10. 解析：Parse 会悄悄用当前区域设置 ──");
        Show($"  当前区域：{CultureInfo.CurrentCulture.Name}");
        if (DateTime.TryParse("03/05/2026", out var p1))
            Show($"    \"03/05/2026\" → {p1:yyyy-MM-dd}（{p1:MMMM d}）← 美式是 3 月 5 日，英式会是 5 月 3 日");
        if (DateTime.TryParseExact("2026-03-05", "yyyy-MM-dd", CultureInfo.InvariantCulture,
                                   DateTimeStyles.None, out var p2))
            Show($"    TryParseExact(\"2026-03-05\", \"yyyy-MM-dd\") → {p2:yyyy-MM-dd} ✓ 明确无歧义");
        Show("  结论：解析外部数据一律用 TryParseExact + InvariantCulture，不要图省事用 Parse。");
        Show();

        Show("── 11. 闰年与每月天数 ──");
        Show($"  DateTime.IsLeapYear(2024) = {DateTime.IsLeapYear(2024)}");
        Show($"  DateTime.IsLeapYear(2026) = {DateTime.IsLeapYear(2026)}");
        Show($"  DateTime.IsLeapYear(1900) = {DateTime.IsLeapYear(1900)}  ← 百年不闰");
        Show($"  DateTime.IsLeapYear(2000) = {DateTime.IsLeapYear(2000)}  ← 四百年再闰");
        Show($"  DaysInMonth(2024, 2) = {DateTime.DaysInMonth(2024, 2)}");
        Show($"  DaysInMonth(2026, 2) = {DateTime.DaysInMonth(2026, 2)}");
        Show($"  2026 各月天数：{string.Join(" ", Enumerable.Range(1, 12).Select(m => DateTime.DaysInMonth(2026, m)))}");
        Show($"  合计 {(Enumerable.Range(1, 12).Sum(m => DateTime.DaysInMonth(2026, m)))} 天（平年）");
        Show();

        Show("── 12. 常用计算：本月第一天 / 最后一天 / 第几周 ──");
        var today = new DateOnly(2026, 3, 15);
        Show($"  今天：{today:yyyy-MM-dd}（{today.DayOfWeek}）");
        Show($"  本月第一天：{new DateOnly(today.Year, today.Month, 1):yyyy-MM-dd}");
        Show($"  本月最后一天：{new DateOnly(today.Year, today.Month, DateTime.DaysInMonth(today.Year, today.Month)):yyyy-MM-dd}");
        Show($"  本年第一天：{new DateOnly(today.Year, 1, 1):yyyy-MM-dd}");
        Show($"  本年最后一天：{new DateOnly(today.Year, 12, 31):yyyy-MM-dd}");
        Show($"  本周一：{today.AddDays(-(((int)today.DayOfWeek + 6) % 7)):yyyy-MM-dd}");
        Show($"  今年第 {ISOWeek.GetWeekOfYear(today.ToDateTime(TimeOnly.MinValue))} 周（ISO 8601）");
        Show();

        Show("── 13. 生日算年龄：闰年 2/29 出生怎么办 ──");
        static int AgeOn(DateOnly birth, DateOnly today)
        {
            var age = today.Year - birth.Year;
            // 今年生日还没到就减一岁。2/29 出生的人在平年按 2/28 算。
            var thisYearBirthday = birth.Month == 2 && birth.Day == 29
                ? new DateOnly(today.Year, 2, Math.Min(29, DateTime.DaysInMonth(today.Year, 2)))
                : new DateOnly(today.Year, birth.Month, birth.Day);
            if (today < thisYearBirthday) age--;
            return age;
        }
        var born = new DateOnly(2000, 2, 29);
        Show($"  出生：{born:yyyy-MM-dd}（闰日，2026 年没有 2/29）");
        foreach (var d in new[] { new DateOnly(2026, 2, 27), new DateOnly(2026, 2, 28),
                                  new DateOnly(2026, 3, 1), new DateOnly(2026, 12, 31) })
            Show($"  在 {d:yyyy-MM-dd} 时年龄：{AgeOn(born, d)}");
        Show("  2/27 还是 25 岁，2/28 当天满 26 岁——这就是「平年 2/29 生日按 2/28 过」的实现。");
        Show();

        Show("── 14. 精度与时间源：Stopwatch vs DateTime ──");
        Show("  DateTime.UtcNow 的精度约 1~16 ms（取决于系统时钟中断），");
        Show("  而且会受 NTP 校时影响，可能「倒流」。所以计时永远不要用 DateTime。");
        var sw = System.Diagnostics.Stopwatch.StartNew();
        Show($"  Stopwatch.StartNew() 用的是高精度计数器，分辨率 {1e9 / System.Diagnostics.Stopwatch.Frequency:F0} ns");
        sw.Stop();
        Show($"  这一小段耗时：{sw.Elapsed.TotalMicroseconds:F1} μs");
        Show();

        Show("── 15. 现代替代：TimeProvider（.NET 8+，可注入） ──");
        Show("  旧写法：代码里直接 DateTime.UtcNow → 单元测试没法控制时间。");
        Show("  新写法：构造函数注入 TimeProvider，生产用 TimeProvider.System，测试用 FakeTimeProvider（需 NuGet 包）。");
        var tp = TimeProvider.System;
        Show($"  TimeProvider.System.GetUtcNow() = {tp.GetUtcNow():yyyy-MM-dd HH:mm:ss zzz}");
        Show($"  tp.GetTimestamp() = {tp.GetTimestamp()}（跟 Stopwatch 同源）");
        Show($"  tp.LocalTimeZone.Id = {tp.LocalTimeZone.Id}");
        Show($"  tp.GetElapsedTime(0, tp.GetTimestamp()) = {tp.GetElapsedTime(0, tp.GetTimestamp())}");
        Show();

        Show("本题要点：");
        Show("  1. 一律优先 DateTimeOffset。除非字段只表示「墙上时间」（如营业时间），才用 DateTime。");
        Show("  2. DateTime 的 Kind 不参与运算，Utc 减 Local 会得到假结果——这是最常见的事故源。");
        Show("  3. 只有日期用 DateOnly，只有时间用 TimeOnly，语义自证，还省内存。");
        Show("  4. 解析外部输入用 TryParseExact + InvariantCulture；输出机器可读用 \"o\" 格式。");
        Show("  5. 计时用 Stopwatch（或 TimeProvider），绝不用 DateTime 相减。");
    }
}
