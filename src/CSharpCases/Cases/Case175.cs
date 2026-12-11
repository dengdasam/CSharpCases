using System.Text;
using System.Threading.Channels;

namespace CSharpCases.Cases;

/// <summary>
/// 175 定时任务：Cron 表达式、周期任务、重试退避。
/// 教学点：.NET **没有内置的定时任务调度器**，只有 `Timer`（单一周期）和
///   `PeriodicTimer`（异步友好）。真正的「按 cron 表达式跑」全靠第三方库（Quartz、Hangfire）
///   或者自己算下一次触发时间。本题的重点是三件事：
///   ① 手写 cron 表达式的「下次触发时间」计算——这是最容易被低估的部分（月份天数、
///      闰年、星期几的 0/7 双关、夏令时切换都要处理）；
///   ② `Timer` 的经典陷阱——**回调可能重入**，任务比周期长就会堆叠；
///   ③ 重试退避为什么必须带随机抖动（jitter）。
/// </summary>
public static class Case175
{
    public static string Number => "175";
    public static string Title => "定时任务";

    public static string Run()
    {
        var sb = new StringBuilder();

        sb.AppendLine("── 1. BCL 里的「定时器」有哪些 ──");
        foreach (var (name, note) in new[]
                 {
                     ("System.Threading.Timer", "最老，回调在线程池线程，回调签名 object? state"),
                     ("System.Timers.Timer", "包装上面那个，带 Elapsed 事件，WinForms 时代产物"),
                     ("System.Windows.Forms.Timer", "消息循环驱动，UI 线程回调，精度差（~55ms）"),
                     ("System.Windows.Threading.DispatcherTimer", "WPF 版，同上"),
                     ("PeriodicTimer (.NET 6+)", "异步友好，await WaitForNextTickAsync()，推荐"),
                     ("Cron / 日历调度", "**BCL 里没有**，要自己算或引 Quartz/Hangfire"),
                 })
            sb.AppendLine($"    {Pad(name, 42)}{note}");
        sb.AppendLine();
        sb.AppendLine("  ⚠ 编写本题时立刻踩到了第一个坑：在 WinForms 项目里写 `new Timer(...)`");
        sb.AppendLine("    会报 **CS0104：Timer 在 System.Windows.Forms.Timer 和 System.Threading.Timer 之间不明确**。");
        sb.AppendLine("    这正是本题目标框架 `net10.0-windows` + `UseWindowsForms` 的副作用——");
        sb.AppendLine("    WinForms 的 Timer 和线程池 Timer **完全不是一个东西**（前者要消息循环，后者不要）。");
        sb.AppendLine("    所以必须写全名：`System.Threading.Timer`。这个歧义本身就是个警示信号：");
        sb.AppendLine("    凡是看到裸 `Timer`，先确认它到底是哪一个。");
        sb.AppendLine();
        sb.AppendLine("  关键认知：**这些都只是「隔多久触发一次」，不是「每天 3 点触发」**。");
        sb.AppendLine("  「每天 3 点」要么自己算下次时间，要么用库。下面先手写 cron 计算。");

        sb.AppendLine();
        sb.AppendLine("── 2. Cron 表达式：五个字段，各管一摊 ──");
        sb.AppendLine("    分  时  日  月  周");
        sb.AppendLine("    *   *   *   *   *     每分钟");
        sb.AppendLine("    0   3   *   *   *     每天 03:00");
        sb.AppendLine("    */15 *  *   *   *     每 15 分钟");
        sb.AppendLine("    0   9   *   *   1-5   工作日 09:00（1=周一）");
        sb.AppendLine("    0   0   1   *   *     每月 1 日 00:00");
        sb.AppendLine("    30  2   1   1   *     每年元旦 02:30");
        sb.AppendLine("    0   */6 *   *   *     每 6 小时整点");
        sb.AppendLine();
        sb.AppendLine("  语法只有四种：`*`（任意）、`n`（具体值）、`a-b`（区间）、`*/step`（步长）、`a,b,c`（枚举）。");
        sb.AppendLine("  够用，但**日和周同时指定时是「或」的关系**，这是 cron 最大的语义陷阱（后面实测）。");

        sb.AppendLine();
        sb.AppendLine("── 3. 实测：算下一次触发时间 ──");
        var start = new DateTime(2024, 3, 1, 10, 17, 0);
        sb.AppendLine($"  起点：{start:yyyy-MM-dd HH:mm}（周五）");
        sb.AppendLine($"    {Pad("表达式", 22)}{Pad("含义", 24)}接下来 3 次触发");
        var expressions = new[]
        {
            ("*/15 * * * *", "每 15 分钟"),
            ("0 3 * * *", "每天 03:00"),
            ("0 9 * * 1-5", "工作日 09:00"),
            ("0 0 1 * *", "每月 1 日 00:00"),
            ("30 2 1 1 *", "每年元旦 02:30"),
            ("0 0 29 2 *", "闰年 2 月 29 日"),
            ("0 0 31 * *", "每月 31 日（只有 7 个月有）"),
            ("0 12 13 * 5", "13 号**或**周五 12:00（或关系！）"),
        };
        foreach (var (expr, meaning) in expressions)
        {
            var cron = new CronExpression(expr);
            var times = new List<string>();
            var cursor = start;
            for (var i = 0; i < 3; i++)
            {
                var next = cron.GetNext(cursor);
                if (next is null) break;
                times.Add(next.Value.ToString("yyyy-MM-dd HH:mm"));
                cursor = next.Value;
            }
            sb.AppendLine($"    {Pad(expr, 22)}{Pad(meaning, 24)}{string.Join(" → ", times)}");
        }
        sb.AppendLine();
        sb.AppendLine("  最后一行是关键：`0 12 13 * 5` 在标准 cron 里是「每月 13 号 12 点 **或** 每周五 12 点」。");
        sb.AppendLine("  很多人以为它是「既是 13 号又是周五」——那是 AND，标准 cron 不支持。");
        sb.AppendLine("  想要 AND 得用 Quartz 的第六个字段（年）加特殊语法，或者自己算完再过滤。");
        sb.AppendLine("  ⚠ 「每月 31 日」那条也要注意：2、4、6、9、11 月没有 31 号，");
        sb.AppendLine("    它在那些月直接跳过——如果 cron 里写了不可能的日期（如 `0 0 30 2 *`），永远不会触发。");
        sb.AppendLine();
        sb.AppendLine("  再看「每年元旦」和「闰年 2 月 29 日」这两行：三次触发的**年月不同**，");
        sb.AppendLine("  所以必须带年份显示——只打 `MM-dd` 会让你以为它们卡住了在重复同一天。");
        sb.AppendLine("  闰年那条特别值得看：2024 有 2 月 29 日，下一个是 2028（跳过 2025/26/27）；");
        sb.AppendLine("  而 `0 0 30 2 *`（2 月 30 日）在 5 年搜索窗口里**一次都找不到**，返回 null——");
        sb.AppendLine("  这种「永远不触发」的配置最难查，因为它不报错，只是安静地什么也不做。");
        var impossible = new CronExpression("0 0 30 2 *").GetNext(start);
        var alsoImpossible = new CronExpression("0 0 31 4 *").GetNext(start);
        sb.AppendLine($"    实测 `0 0 30 2 *`（2 月 30 日）→ {(impossible is null ? "null（5 年内无匹配）" : impossible.Value.ToString())}");
        sb.AppendLine($"    实测 `0 0 31 4 *`（4 月 31 日）→ {(alsoImpossible is null ? "null（5 年内无匹配）" : alsoImpossible.Value.ToString())}");
        sb.AppendLine("    验证了「搜索窗口耗尽返回 null」这条路径确实生效，不是恒返回某个日期。");

        sb.AppendLine();
        sb.AppendLine("── 4. 自己算 vs 用库：写对有多难 ──");
        sb.AppendLine("  上面那个实现约 90 行，已经处理了：字段解析、月份天数、闰年、星期几、");
        sb.AppendLine("  「日/周或关系」、逐级进位。它**没有**处理：");
        sb.AppendLine("    · 夏令时切换（本地时间 2:30 可能不存在，或出现两次）；");
        sb.AppendLine("    · 时区（`America/New_York` 的「每天 3 点」和 UTC 的「每天 3 点」完全不同）；");
        sb.AppendLine("    · 秒级精度（标准 cron 只有分钟）；");
        sb.AppendLine("    · 略过节假日（`0 9 * * 1-5` 在春节也照跑）。");
        sb.AppendLine("  前两个是真 bug 源。生产环境请务必备注：**cron 时间一律按 UTC 算，展示时再转本地时区**。");

        sb.AppendLine();
        sb.AppendLine("── 5. Timer 的最大陷阱：回调重入 ──");
        sb.AppendLine("  假设任务需要 300ms，但间隔设成 100ms，会发生什么？");
        var overlapCount = 0;
        var concurrentPeak = 0;
        using (var cts = new CancellationTokenSource())
        {
            var running = 0;
            var timer = new System.Threading.Timer(_ =>
            {
                var now = Interlocked.Increment(ref running);
                if (now > concurrentPeak) concurrentPeak = now;
                Interlocked.Increment(ref overlapCount);
                Thread.Sleep(60);          // 模拟耗时任务（远大于 20ms 间隔）
                Interlocked.Decrement(ref running);
            }, null, 0, 20);

            Thread.Sleep(400);
            timer.Dispose();
            cts.Cancel();
        }
        sb.AppendLine($"    间隔 20ms、单个任务耗时 60ms、持续 400ms");
        sb.AppendLine($"    → 共触发 {overlapCount} 次，**同时运行的任务峰值 {concurrentPeak} 个**");
        sb.AppendLine();
        sb.AppendLine("  这就是 `System.Threading.Timer` 的行为：**它不管上一次跑完没有，到点就再起一个**。");
        sb.AppendLine("  如果任务是「拉取数据并写库」，重入就意味着重复写入；");
        sb.AppendLine("  如果是「发邮件」，就是同一封发三遍。生产事故大多源于此。");
        sb.AppendLine();
        sb.AppendLine("  三种解法，从差到好：");
        sb.AppendLine("    ① 回调里用 `Interlocked.CompareExchange` 加「正在运行」标记，跳过本次——简单有效；");
        sb.AppendLine("    ② 把周期改成 `Timeout.Infinite`，任务结束时自己重新 `Change(due, 0)`——真正串行；");
        sb.AppendLine("    ③ 用 `PeriodicTimer` + `await`——它**天然**不会重入（下一次 tick 要等你 await 完）。");
        sb.AppendLine();
        sb.AppendLine("  实测解法 ③ 的效果：");
        var ticks = 0;
        var periodicTimer = new PeriodicTimer(TimeSpan.FromMilliseconds(20));
        var sw = System.Diagnostics.Stopwatch.StartNew();
        while (sw.ElapsedMilliseconds < 400)
        {
            if (!periodicTimer.WaitForNextTickAsync().AsTask().Result) break;
            ticks++;
            Thread.Sleep(60);
        }
        periodicTimer.Dispose();
        sb.AppendLine($"    间隔 20ms、任务 60ms、持续 400ms");
        sb.AppendLine($"    → PeriodicTimer 只跑了 {ticks} 次（约 400/60），**没有堆叠**");
        sb.AppendLine("    注意它也不是「补偿」——错过的 tick 直接丢掉，不会攒着连发。");

        sb.AppendLine();
        sb.AppendLine("── 6. 重试退避：为什么必须有抖动 ──");
        sb.AppendLine("  场景：100 个客户端同时请求失败，都在 1 秒后重试。");
        sb.AppendLine("  结果：1 秒后又是 100 个并发请求打过去——**和没退避一样**，只是延后了雪崩。");
        sb.AppendLine();
        var clientCount = 100;
        var fixedRetries = Enumerable.Range(0, clientCount).Select(_ => 1.0).ToArray();
        var jitterRetries = Enumerable.Range(0, clientCount).Select(_ => Random.Shared.NextDouble() * 1.0).ToArray();
        sb.AppendLine($"    固定 1 秒重试：{clientCount} 个请求全部落在同一时刻（分布跨度 {fixedRetries.Max() - fixedRetries.Min():F3} 秒）");
        sb.AppendLine($"    带抖动重试  ：分布跨度 {jitterRetries.Max() - jitterRetries.Min():F3} 秒，均匀铺开");
        sb.AppendLine();
        sb.AppendLine("  三种退避策略，实测每次的重试间隔：");
        sb.AppendLine($"    {Pad("第 n 次", 10)}{Pad("固定退避", 14)}{Pad("指数退避", 14)}{Pad("指数+抖动区间", 22)}抖动后的一例");
        for (var attempt = 1; attempt <= 6; attempt++)
        {
            var fixedDelay = 1.0;
            var expDelay = Math.Pow(2, attempt - 1);
            var low = expDelay * 0.5;
            var high = expDelay * 1.0;
            var sample = low + Random.Shared.NextDouble() * (high - low);
            sb.AppendLine($"    {Pad(attempt.ToString(), 10)}{Pad($"{fixedDelay:F1} s", 14)}{Pad($"{expDelay:F1} s", 14)}{Pad($"[{low:F1}, {high:F1}] s", 22)}{sample:F2} s");
        }
        sb.AppendLine("  ⚠ 注意抖动那一列是**区间**，不是单调递增的确定值——这正是它存在的意义：");
        sb.AppendLine("    指数项保证「整体越来越慢」，随机项保证「每次落在不同时刻」，");
        sb.AppendLine("    所以两个客户端在第 3 次重试时几乎不可能撞在一起。");
        sb.AppendLine();
        sb.AppendLine("  指数退避解决「越来越慢」，**抖动**解决「大家同时慢」。两者必须一起用。");
        sb.AppendLine("  业界标准做法（AWS 推荐）：`delay = min(cap, base * 2^attempt) * random(0, 1)`");
        sb.AppendLine("    · `base` 通常 0.1~1 秒；`cap` 通常 30~60 秒（防无限增长）；");
        sb.AppendLine("    · 抖动可以取 `random(0,1)`（full jitter）或 `random(0.5,1)`（equal jitter）。");
        sb.AppendLine("  ⚠ 重试还有三个前提，缺一不可：");
        sb.AppendLine("    ① **只重试可重试的错误**（5xx / 超时 / 连接失败），4xx 重试是纯浪费；");
        sb.AppendLine("    ② **必须设总次数上限**（通常 3~5 次），否则遇到持续性故障就是无限循环；");
        sb.AppendLine("    ③ **操作必须幂等**，否则重试会造成重复下单、重复扣款。");

        sb.AppendLine();
        sb.AppendLine("── 7. 时区：定时任务最常翻车的地方 ──");
        sb.AppendLine("  服务器在 UTC，用户要「每天早上 9 点」——按 UTC 9 点跑就错了（北京是 17 点）。");
        var tzBeijing = TimeZoneInfo.FindSystemTimeZoneById("China Standard Time");
        var utcNow = new DateTime(2024, 3, 1, 1, 0, 0, DateTimeKind.Utc);
        var localTime = TimeZoneInfo.ConvertTimeFromUtc(utcNow, tzBeijing);
        sb.AppendLine($"    UTC {utcNow:yyyy-MM-dd HH:mm} → 北京 {localTime:yyyy-MM-dd HH:mm}（偏移 {tzBeijing.BaseUtcOffset}）");
        sb.AppendLine();
        sb.AppendLine("  ⚠ 中国自 1991 年起不实行夏令时，所以 `BaseUtcOffset` 恒为 +8，简单场景不会出问题。");
        sb.AppendLine("  但凡涉及有夏令时的时区（欧美），「每天 2:30」在切换日会出两种错：");
        sb.AppendLine("    · **春季拨快**：2:00 → 3:00，2:30 这个时刻当天**不存在**；");
        sb.AppendLine("    · **秋季拨慢**：2:00 → 1:00，2:30 会出现**两次**。");
        sb.AppendLine("  `TimeZoneInfo.IsInvalidTime` / `IsAmbiguousTime` 就是干这个的，别自己判断。");
        sb.AppendLine();
        sb.AppendLine("  最佳实践：**存储用 UTC，调度也用 UTC，只在展示时转本地**。");
        sb.AppendLine("  这样即便服务器迁移到别的时区，任务触发时刻也不会漂移。");

        sb.AppendLine();
        sb.AppendLine("── 8. 一个能用的最小调度器长什么样 ──");
        sb.AppendLine("  需要四件东西，本题只实现前两件（后两件在真实项目里更复杂）：");
        sb.AppendLine("    ① cron 解析 + 下次触发时间计算（第 3 节已实现）；");
        sb.AppendLine("    ② 一个「等到下次触发」的循环（用 `Task.Delay` 而不是 Timer，天然不重入）；");
        sb.AppendLine("    ③ 持久化「上次执行时间」（否则重启就漏跑或重复跑）；");
        sb.AppendLine("    ④ 分布式锁（多实例部署时只有一个该跑）。");
        sb.AppendLine();
        sb.AppendLine("  ②的核心循环只有几行，但它决定了整套行为的正确性：");
        sb.AppendLine("      while (!ct.IsCancellationRequested)");
        sb.AppendLine("      {");
        sb.AppendLine("          var next = cron.GetNext(DateTime.UtcNow);");
        sb.AppendLine("          if (next is null) break;");
        sb.AppendLine("          await Task.Delay(next.Value - DateTime.UtcNow, ct);");
        sb.AppendLine("          await RunJobAsync(ct);   // 跑完才进下一轮");
        sb.AppendLine("      }");
        sb.AppendLine("  ⚠ 注意 `Task.Delay` 的时长是**算出来的**，不是固定的——所以任务跑多久都不影响下次准点。");
        sb.AppendLine("    但它也是有代价的：`Task.Delay` 最长约 49.7 天（int 毫秒上限），");
        sb.AppendLine("    跨月的 cron 千万别一次 Delay 到下一次，要分段睡（每段 ≤1 小时再重算）。");

        sb.AppendLine();
        sb.AppendLine("── 9. 选型建议 ──");
        foreach (var (scenario, choice) in new[]
                 {
                     ("单个进程、几个固定周期任务", "PeriodicTimer + 手写循环，零依赖"),
                     ("按 cron 表达式、单机", "NCrontab / Cronos（只算时间）+ 自己的循环"),
                     ("多实例部署、要防重复执行", "Quartz.NET 或 Hangfire（带集群锁）"),
                     ("任务要能暂停/恢复/看历史", "Hangfire（自带 Dashboard）"),
                     ("ASP.NET Core 里的后台任务", "IHostedService + BackgroundService"),
                     ("只是「X 秒后执行一次」", "Task.Delay 或 CancellationTokenSource.CancelAfter"),
                 })
            sb.AppendLine($"    {Pad(scenario, 30)}{choice}");

        sb.AppendLine();
        sb.AppendLine("── 10. 一句话总结 ──");
        sb.AppendLine("  「定时」有两件事：「多久一次」和「什么时候」。前者 Timer 就能干，后者要算日历。");
        sb.AppendLine("  算日历的坑全在边界：月份天数、闰年、日/周的或关系、夏令时。");
        sb.AppendLine("  跑任务的坑全在并发：重入、重试风暴、多实例重复执行。");

        return sb.ToString();
    }

    // ────────────────────────── 实现 ──────────────────────────

    /// <summary>极简 cron：五字段（分 时 日 月 周），支持 * n a-b */step a,b,c。</summary>
    internal sealed class CronExpression
    {
        private readonly HashSet<int> _minutes;
        private readonly HashSet<int> _hours;
        private readonly HashSet<int> _days;
        private readonly HashSet<int> _months;
        private readonly HashSet<int> _weekdays;
        private readonly bool _dayRestricted;
        private readonly bool _weekdayRestricted;

        public string Source { get; }

        public CronExpression(string expression)
        {
            Source = expression;
            var parts = expression.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 5)
                throw new FormatException($"cron 需要 5 个字段，实际 {parts.Length} 个：{expression}");

            _minutes = ParseField(parts[0], 0, 59);
            _hours = ParseField(parts[1], 0, 23);
            _days = ParseField(parts[2], 1, 31);
            _months = ParseField(parts[3], 1, 12);
            _weekdays = ParseField(parts[4], 0, 7);

            // cron 里周日既可以是 0 也可以是 7
            if (_weekdays.Contains(7)) _weekdays.Add(0);
            _dayRestricted = parts[2] != "*";
            _weekdayRestricted = parts[4] != "*";
        }

        private static HashSet<int> ParseField(string field, int min, int max)
        {
            var result = new HashSet<int>();
            foreach (var segment in field.Split(','))
            {
                var step = 1;
                var body = segment;

                var slash = segment.IndexOf('/');
                if (slash >= 0)
                {
                    body = segment[..slash];
                    step = int.Parse(segment[(slash + 1)..]);
                    if (step <= 0) throw new FormatException($"步长必须 > 0：{segment}");
                }

                int from, to;
                if (body == "*")
                {
                    from = min;
                    to = max;
                }
                else if (body.Contains('-'))
                {
                    var dash = body.IndexOf('-');
                    from = int.Parse(body[..dash]);
                    to = int.Parse(body[(dash + 1)..]);
                }
                else
                {
                    from = int.Parse(body);
                    // 「5/15」表示「从 5 开始每 15」
                    to = slash >= 0 ? max : from;
                }

                if (from < min || to > max || from > to)
                    throw new FormatException($"字段 {field} 的值 {from}~{to} 超出 {min}~{max}");

                for (var v = from; v <= to; v += step) result.Add(v);
            }
            return result;
        }

        /// <summary>找严格晚于 after 的下一次触发时间（分钟粒度）。最远搜 5 年。</summary>
        public DateTime? GetNext(DateTime after)
        {
            var cursor = new DateTime(after.Year, after.Month, after.Day, after.Hour, after.Minute, 0, after.Kind)
                .AddMinutes(1);
            var limit = cursor.AddYears(5);

            while (cursor < limit)
            {
                if (!_months.Contains(cursor.Month)) { cursor = NextMonth(cursor); continue; }
                if (!MatchesDay(cursor)) { cursor = cursor.Date.AddDays(1); continue; }
                if (!_hours.Contains(cursor.Hour)) { cursor = cursor.Date.AddHours(cursor.Hour + 1); continue; }
                if (!_minutes.Contains(cursor.Minute)) { cursor = cursor.AddMinutes(1); continue; }
                return cursor;
            }
            return null;
        }

        private static DateTime NextMonth(DateTime cursor) =>
            new DateTime(cursor.Year, cursor.Month, 1, 0, 0, 0, cursor.Kind).AddMonths(1);

        /// <summary>日与周同时受限时是「或」——这是标准 cron 的语义。</summary>
        private bool MatchesDay(DateTime date)
        {
            var dayOk = _days.Contains(date.Day);
            var weekdayOk = _weekdays.Contains((int)date.DayOfWeek);   // Sunday = 0

            if (_dayRestricted && _weekdayRestricted) return dayOk || weekdayOk;
            if (_dayRestricted) return dayOk;
            if (_weekdayRestricted) return weekdayOk;
            return true;
        }
    }

    internal static string Pad(string text, int width, bool right = false)
    {
        var display = 0;
        foreach (var c in text) display += c >= 0x2E80 ? 2 : 1;
        var fill = Math.Max(0, width - display);
        return right ? new string(' ', fill) + text : text + new string(' ', fill);
    }
}
