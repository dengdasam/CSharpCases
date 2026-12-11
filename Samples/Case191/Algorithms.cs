using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 191 题 · 时区
///
/// 时区最难的部分不是「+8 小时」，而是**夏令时（DST）**：
/// 一年里有两天，某些时刻不存在（跳过）或出现两次（重复）。
/// 中国 1991 年后取消夏令时，所以本地测不出问题——但你的用户在欧洲、北美就会撞上。
///
/// 另外两个必须知道的点：
///   · "Asia/Shanghai" 是 IANA 名字，"China Standard Time" 是 Windows 名字，
///     两个系统互不认识，跨平台必须做映射（.NET 6+ 的 TimeZoneInfo.FindSystemTimeZoneById 会自动转换）
///   · TimeZoneInfo 对象**不要缓存到静态字段就完事**——时区规则会随政府决定变化，
///     长期跑的服务需要定期 TimeZoneInfo.ClearCachedData()
/// </summary>
public static class Case191
{
    /// <summary>安全查找时区：无论如何不抛，找不到返回 null。</summary>
    private static TimeZoneInfo? TryFind(string id)
    {
        try { return TimeZoneInfo.FindSystemTimeZoneById(id); }
        catch (TimeZoneNotFoundException) { return null; }
        catch (InvalidTimeZoneException) { return null; }
    }

    public static void Run()
    {
        Show("── 1. 本机时区是哪来的 ──");
        var local = TimeZoneInfo.Local;
        Show($"  TimeZoneInfo.Local.Id          = {local.Id}");
        Show($"  DisplayName                    = {local.DisplayName}");
        Show($"  StandardName                   = {local.StandardName}");
        Show($"  BaseUtcOffset                  = {local.BaseUtcOffset}");
        Show($"  当前 UTC 偏移（含夏令时）      = {local.GetUtcOffset(DateTime.UtcNow)}");
        Show($"  支持夏令时                     = {local.SupportsDaylightSavingTime}");
        Show("  Id 是系统标识（Windows 上叫 \"China Standard Time\"，Linux/macOS 上叫 \"Asia/Shanghai\"）。");
        Show();

        Show("── 2. IANA 名 vs Windows 名，.NET 6+ 自动互认 ──");
        string[] ids =
        [
            "Asia/Shanghai", "China Standard Time",
            "America/New_York", "Eastern Standard Time",
            "Europe/London", "GMT Standard Time",
            "Asia/Tokyo", "Tokyo Standard Time",
            "UTC",
        ];
        foreach (var id in ids)
        {
            var tz = TryFind(id);
            Show(tz is null
                ? $"  {id,-24} → 找不到"
                : $"  {id,-24} → {tz.Id,-24} 基准偏移 {tz.BaseUtcOffset,-9} DST={tz.SupportsDaylightSavingTime}");
        }
        Show("  注意 Asia/Shanghai 和 China Standard Time 指向同一个时区——");
        Show("  .NET 内部维护了一张 IANA ↔ Windows 映射表，所以两种名字都能查到。");
        Show();

        Show("── 3. 时间转换：ConvertTimeFromUtc / ConvertTime ──");
        var shanghai = TryFind("Asia/Shanghai")!;
        var newYork = TryFind("America/New_York")!;
        var london = TryFind("Europe/London")!;
        var tokyo = TryFind("Asia/Tokyo")!;

        var instant = new DateTime(2026, 3, 15, 12, 0, 0, DateTimeKind.Utc);
        Show($"  UTC 时刻：{instant:yyyy-MM-dd HH:mm}");
        (string Name, TimeZoneInfo Tz)[] cities =
        [
            ("上海", shanghai), ("东京", tokyo), ("伦敦", london), ("纽约", newYork),
        ];
        foreach (var (name, tz) in cities)
        {
            var converted = TimeZoneInfo.ConvertTimeFromUtc(instant, tz);
            var offset = tz.GetUtcOffset(instant);
            Show($"  {name}：{converted:yyyy-MM-dd HH:mm}（偏移 {offset:hh\\:mm}）");
        }
        Show("  同一个瞬间，四个地方四个钟点——这才是「时区」的正确理解方式。");
        Show();

        Show("── 4. 夏令时陷阱 A：不存在的时刻（春季跳表） ──");
        // 美国 2026 年 3 月 8 日 02:00 直接跳到 03:00，所以 02:30 这个时刻不存在
        var gap = new DateTime(2026, 3, 8, 2, 30, 0, DateTimeKind.Unspecified);
        Show($"  纽约 2026-03-08 02:30 是一个**不存在**的时刻（02:00 → 03:00 跳表）");
        Show($"  IsInvalidTime = {newYork.IsInvalidTime(gap)}");
        try
        {
            _ = TimeZoneInfo.ConvertTime(gap, newYork, TimeZoneInfo.Utc);
            Show("  ConvertTime 没抛异常（不同 .NET 版本行为不同）");
        }
        catch (ArgumentException e)
        {
            Show($"  直接 ConvertTime → ArgumentException：{e.Message.Split('.')[0]}");
            Show("  .NET 选择「硬失败」而不是悄悄猜一个值，这正是我们要的行为。");
        }
        // 想强行处理就自己加偏移：跳表前的偏移是 -05:00
        var gapOffset = newYork.GetUtcOffset(gap.AddDays(-1));
        var forcedUtc = DateTime.SpecifyKind(gap - gapOffset, DateTimeKind.Utc);
        Show($"  若按跳表前的偏移 {gapOffset} 强行换算：UTC {forcedUtc:yyyy-MM-dd HH:mm}，"
             + $"回显为 {TimeZoneInfo.ConvertTimeFromUtc(forcedUtc, newYork):yyyy-MM-dd HH:mm}（已变成 03:30）");
        Show("  业务上怎么办：调度系统（定时任务、闹钟）必须显式处理 IsInvalidTime，");
        Show("  否则「每天 02:30 备份」这类任务在跳表那天会静默跑偏一小时。");
        Show();

        Show("── 5. 夏令时陷阱 B：重复的时刻（秋季回拨） ──");
        // 美国 2026 年 11 月 1 日 02:00 回拨到 01:00，所以 01:30 出现两次
        var ambiguous = new DateTime(2026, 11, 1, 1, 30, 0, DateTimeKind.Unspecified);
        Show($"  纽约 2026-11-01 01:30 出现了**两次**（02:00 回拨到 01:00）");
        Show($"  IsAmbiguousTime = {newYork.IsAmbiguousTime(ambiguous)}");
        var offsets = newYork.GetAmbiguousTimeOffsets(ambiguous);
        Show($"  该时刻有两个可能偏移：{string.Join(" 或 ", offsets.Select(o => (o < TimeSpan.Zero ? "-" : "+") + o.Duration().ToString("hh\\:mm")))}");
        // 用第三个参数显式指定要哪个
        var first = new DateTimeOffset(ambiguous, offsets.Max());
        var second = new DateTimeOffset(ambiguous, offsets.Min());
        Show($"  取夏令时偏移（较大者，-04:00）：UTC {first.UtcDateTime:yyyy-MM-dd HH:mm}");
        Show($"  取标准时偏移（较小者，-05:00）：UTC {second.UtcDateTime:yyyy-MM-dd HH:mm}");
        Show($"  两者差 {(first - second).Duration().TotalHours} 小时——这就是「同一个墙上时间，两个真实瞬间」。");
        Show("  正解：**存储时永远存 UTC 或 DateTimeOffset**，不要存裸的本地时间。");
        Show();

        Show("── 6. 中国为什么测不出这些问题 ──");
        Show($"  上海时区 SupportsDaylightSavingTime = {shanghai.SupportsDaylightSavingTime}");
        Show("  中国 1986~1991 实行过夏令时，1992 年起取消。所以本地测试永远不会撞上跳表/回拨。");
        Show("  这就是「本机能跑、上线到欧洲就出 bug」的典型来源。");
        Show();

        Show("── 7. 跨时区排会议：找共同工作时段 ──");
        (string City, TimeZoneInfo Tz)[] zones =
        [
            ("北京", shanghai), ("伦敦", london), ("纽约", newYork),
        ];
        var meetingUtc = new DateTime(2026, 6, 15, 6, 0, 0, DateTimeKind.Utc);
        Show($"  提议的 UTC 时间：{meetingUtc:yyyy-MM-dd HH:mm}");
        foreach (var (city, tz) in zones)
        {
            var t = TimeZoneInfo.ConvertTimeFromUtc(meetingUtc, tz);
            var ok = t.Hour is >= 8 and < 19 ? "✓ 工作时段" : "✗ 非工作时段";
            Show($"    {city,-4} {t:yyyy-MM-dd HH:mm}  {ok}");
        }
        Show();
        Show("  逐个试：北京时间 9 点开会，看其他城市几点");
        Show("    UTC    北京     伦敦     纽约");
        for (var h = 0; h < 24; h += 2)
        {
            var u = new DateTime(2026, 6, 15, h, 0, 0, DateTimeKind.Utc);
            // 夏季：伦敦 BST=+1，纽约 EDT=-4
            Show($"    {h:D2}:00   {TimeZoneInfo.ConvertTimeFromUtc(u, shanghai):HH:mm}    "
                 + $"{TimeZoneInfo.ConvertTimeFromUtc(u, london):HH:mm}     "
                 + $"{TimeZoneInfo.ConvertTimeFromUtc(u, newYork):HH:mm}");
        }
        Show("  结论：北京 + 伦敦 + 纽约三方没有舒适的交集，实际只能牺牲一方（通常让纽约早起）。");
        Show();

        Show("── 8. 时区偏移不是常数：历史规则会变 ──");
        // 中国 1986-1991 有夏令时，1992 取消
        foreach (var year in new[] { 1988, 1991, 1992, 2026 })
        {
            var d = new DateTime(year, 7, 1, 0, 0, 0, DateTimeKind.Utc);
            var off = shanghai.GetUtcOffset(d);
            Show($"  {year}-07-01 上海 UTC 偏移：{off}  DST={shanghai.IsDaylightSavingTime(d)}");
        }
        Show("  中国 1986~1991 年 7 月本应是 +9（夏令时）。上面若显示 +8，说明");
        Show("  本机这份时区数据没带中国的历史 DST 规则——不同平台/版本的 tzdata 覆盖范围不同。");
        Show("  这本身就是个重要教训：**历史时区换算的结果依赖运行环境的 tzdata 版本**，");
        Show("  所以别把「历史时刻的本地时间」当成稳定值来存储或比对。");
        Show();

        Show("── 9. 缓存与刷新：长期运行的服务要注意 ──");
        Show("  TimeZoneInfo 对象一旦取到就会缓存。政府改了时区规则，进程里还是旧数据。");
        Show("  长期运行的服务应该在每天凌晨调一次：");
        Show("    TimeZoneInfo.ClearCachedData();");
        Show($"  当前缓存可清理，测试一下调用不抛：");
        TimeZoneInfo.ClearCachedData();
        Show($"    调用成功，重新取 Asia/Shanghai → {TryFind("Asia/Shanghai")!.BaseUtcOffset}");
        Show();

        Show("── 10. 枚举本机所有时区 ──");
        var all = TimeZoneInfo.GetSystemTimeZones();
        Show($"  本机共 {all.Count} 个时区");
        Show("  按基准偏移排序，前 5 个：");
        foreach (var tz in all.OrderBy(t => t.BaseUtcOffset).Take(5))
            Show($"    {tz.BaseUtcOffset,-9} {tz.Id}");
        Show("  ...");
        foreach (var tz in all.OrderBy(t => t.BaseUtcOffset).Reverse().Take(3))
            Show($"    {tz.BaseUtcOffset,-9} {tz.Id}");
        var dstCount = all.Count(t => t.SupportsDaylightSavingTime);
        Show($"  其中支持夏令时的：{dstCount} 个（约占 {dstCount * 100.0 / all.Count:F0}%）");
        Show();

        Show("── 11. 想验证 DST 逻辑但本机没 DST 时区怎么办 ──");
        Show("  .NET 提供了 CreateCustomTimeZone，可以自己捏一个带 DST 规则的时区：");
        var rule = TimeZoneInfo.AdjustmentRule.CreateAdjustmentRule(
            dateStart: new DateTime(2026, 1, 1),
            dateEnd: new DateTime(2030, 12, 31),
            daylightDelta: TimeSpan.FromHours(1),
            daylightTransitionStart: TimeZoneInfo.TransitionTime.CreateFloatingDateRule(
                new DateTime(1, 1, 1, 2, 0, 0), month: 3, week: 2, DayOfWeek.Sunday),
            daylightTransitionEnd: TimeZoneInfo.TransitionTime.CreateFloatingDateRule(
                new DateTime(1, 1, 1, 2, 0, 0), month: 11, week: 1, DayOfWeek.Sunday));

        var fake = TimeZoneInfo.CreateCustomTimeZone(
            "Fake/Test-DST", TimeSpan.FromHours(-5), "虚构的 DST 时区", "标准时", "夏令时", [rule]);
        Show($"  创建了：{fake.Id}，BaseUtcOffset={fake.BaseUtcOffset}，DST={fake.SupportsDaylightSavingTime}");
        foreach (var m in new[] { 1, 4, 7, 11 })
        {
            var d = new DateTime(2026, m, 15, 12, 0, 0, DateTimeKind.Utc);
            Show($"    2026-{m:D2}-15 12:00 UTC 偏移：{fake.GetUtcOffset(d)}  DST={fake.IsDaylightSavingTime(d)}");
        }
        Show("  这样就能在没 DST 的机器上完整测出自己的 DST 处理逻辑。");
        Show();

        Show("本题要点：");
        Show("  1. 存时间永远存 UTC 或 DateTimeOffset；本地时间只用于「显示」和「用户输入」。");
        Show("  2. 用户输入的本地时间要过三关：IsInvalidTime（跳表）→ IsAmbiguousTime（回拨）→ 再转 UTC。");
        Show("  3. 中国没有夏令时，本地测试覆盖不到 DST bug——要么用 CreateCustomTimeZone 造一个，要么在 CI 里跑 UTC。");
        Show("  4. 跨平台传时区 ID 用 IANA 名（Asia/Shanghai），.NET 6+ 会自动映射到 Windows 名。");
        Show("  5. 长期进程定期 TimeZoneInfo.ClearCachedData()。");
    }
}
