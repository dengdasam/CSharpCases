using System.Globalization;
using System.Text;
using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 192 题 · 日历
///
/// .NET 有两套「日历」概念，很容易混淆：
///
///   System.Globalization.Calendar —— **日历系统**（公历、农历、伊斯兰历、佛历…）
///                                    管的是「哪一年哪一月哪一日」怎么数
///   System.DateTime                —— 一个时间点，可以按不同 Calendar 解读
///
/// 中国用户最常碰到的坑是「农历」：.NET 内置 Calendar **没有中国农历**
/// （有 ChineseLunisolarCalendar，但它以 1901-01-01 为基准年，年份映射需要额外处理）。
/// 生产环境算农历一般直接用现成库，本题只演示 Calendar 类的正确用法。
/// </summary>
public static class Case192
{
    /// <summary>打印一个月的月历。这是 Calendar 类最直观的用途。</summary>
    public static string RenderMonth(int year, int month, DayOfWeek firstDayOfWeek = DayOfWeek.Monday)
    {
        var days = DateTime.DaysInMonth(year, month);
        var sb = new StringBuilder();

        sb.AppendLine($"      {year} 年 {month} 月");
        // 表头：从 firstDayOfWeek 开始排一圈
        var heads = new List<string>();
        for (var i = 0; i < 7; i++)
            heads.Add(CultureInfo.InvariantCulture.DateTimeFormat.AbbreviatedDayNames[((int)firstDayOfWeek + i) % 7]);
        sb.AppendLine("  " + string.Join(" ", heads));

        // 1 号是周几，决定前面空几格
        var lead = ((int)new DateTime(year, month, 1).DayOfWeek - (int)firstDayOfWeek + 7) % 7;

        // 把整个月铺成一维格子：前 lead 格留空，之后是 1..days
        // 每 7 格一行，比边算边换行不容易错位
        var cells = new List<string>();
        for (var i = 0; i < lead; i++) cells.Add("  ");
        for (var d = 1; d <= days; d++) cells.Add($"{d,2}");

        for (var i = 0; i < cells.Count; i += 7)
        {
            var row = cells.Skip(i).Take(7).ToList();
            sb.AppendLine("  " + string.Join(" ", row));
        }
        return sb.ToString().TrimEnd();
    }

    /// <summary>把日期转成另一种日历系统的说法。</summary>
    public static string DescribeIn(DateTime date, Calendar cal, string name)
    {
        return $"{name,-14} {cal.GetYear(date)}-{cal.GetMonth(date):D2}-{cal.GetDayOfMonth(date):D2}"
             + $"  （当年第 {cal.GetDayOfYear(date)} 天）";
    }

    public static void Run()
    {
        Show("── 1. 公历月历：手写一个 ──");
        Show(RenderMonth(2026, 3));
        Show();

        Show("── 2. 换个「一周从周日开始」的地区习惯 ──");
        Show(RenderMonth(2026, 3, DayOfWeek.Sunday));
        Show("  同一份数据，只是 firstDayOfWeek 不同。做国际化 UI 时这个参数必须可配。");
        Show();

        Show("── 3. .NET 内置了哪些日历系统 ──");
        (Calendar Cal, string Name)[] optional =
        [
            (new GregorianCalendar(), "公历 Gregorian"),
            (new ChineseLunisolarCalendar(), "中国农历 ChineseLunisolar"),
            (new JapaneseCalendar(), "和历 Japanese"),
            (new HijriCalendar(), "伊斯兰历 Hijri"),
            (new HebrewCalendar(), "希伯来历 Hebrew"),
            (new ThaiBuddhistCalendar(), "佛历 ThaiBuddhist"),
            (new PersianCalendar(), "波斯历 Persian"),
            (new UmAlQuraCalendar(), "沙特乌姆库拉 UmAlQura"),
            (new JulianCalendar(), "儒略历 Julian"),
        ];
        foreach (var (cal, name) in optional)
            Show($"  {name,-30} 类型 {cal.GetType().Name}");
        Show($"  共 {optional.Length} 种（不含 KoreanLunisolar / TaiwanLunisolar 等变体）");
        Show();

        Show("── 4. 同一个时刻，不同日历的说法 ──");
        var d = new DateTime(2026, 3, 15);
        Show($"  公历日期：{d:yyyy-MM-dd}（{d.DayOfWeek}）");
        Show();
        foreach (var (cal, name) in optional)
        {
            try
            {
                Show("  " + DescribeIn(d, cal, name));
            }
            catch (ArgumentOutOfRangeException)
            {
                Show($"  {name,-14} 超出该日历支持范围");
            }
        }
        Show("  「2026-03-15」在伊斯兰历里是 1447 年 9 月 26 日——同一瞬间，不同历法。");
        Show();

        Show("── 5. 中国农历的几个坑 ──");
        var lunar = new ChineseLunisolarCalendar();
        Show($"  MinSupportedDateTime = {lunar.MinSupportedDateTime:yyyy-MM-dd}");
        Show($"  MaxSupportedDateTime = {lunar.MaxSupportedDateTime:yyyy-MM-dd}");
        var lunarYear = lunar.GetYear(d);
        Show($"  GetYear(2026-03-15) = {lunarYear}（直接就是农历年份，不需要加减偏移）");
        Show("  注意：ChineseLunisolarCalendar 的 GetYear 已经处理好偏移，返回的就是农历纪年。");
        Show("  网上不少老代码写 `GetYear(d) + 1900`，那是 .NET Framework 早期某些日历的旧习惯，");
        Show("  用在 ChineseLunisolarCalendar 上会算错——务必以当前 SDK 实测为准。");
        Show($"  闰月情况：GetLeapMonth({lunarYear}) = {lunar.GetLeapMonth(lunarYear)}（0 表示当年无闰月）");
        Show();
        Show("  闰月年份的月份编号会「跳号」：正常是 1~12，有闰 6 月就变成 1~13，");
        Show("  其中 6 是六月、7 是闰六月、8 是七月……判断闰月要用 GetLeapMonth 对比。");
        for (var y = 2020; y <= 2030; y++)
        {
            var leap = lunar.GetLeapMonth(y);
            if (leap > 0) Show($"    农历 {y} 年有闰月：闰 {leap - 1} 月");
        }
        Show();

        Show("── 6. 中国没有内置「干支 + 生肖」换算，得自己写 ──");
        // 干支：天干 10 个，地支 12 个，60 年一轮。1984 年是甲子年。
        string[] stems = ["甲", "乙", "丙", "丁", "戊", "己", "庚", "辛", "壬", "癸"];
        string[] branches = ["子", "丑", "寅", "卯", "辰", "巳", "午", "未", "申", "酉", "戌", "亥"];
        string[] zodiac = ["鼠", "牛", "虎", "兔", "龙", "蛇", "马", "羊", "猴", "鸡", "狗", "猪"];

        Show("  年份    天干地支   生肖");
        foreach (var y in new[] { 1984, 2000, 2008, 2020, 2026, 2027 })
        {
            var idx = ((y - 1984) % 60 + 60) % 60;
            Show($"  {y}    {stems[idx % 10]}{branches[idx % 12]}年     {zodiac[idx % 12]}");
        }
        Show("  1984 = 甲子，之后每 60 年一轮。公式：(year - 1984) mod 60 定位。");
        Show("  ⚠ 严格说生肖按「农历正月初一」切换，不是公历 1 月 1 日。");
        Show();

        Show("── 7. 第几周：ISO 8601 vs 美式，差一周 ──");
        var samples = new[]
        {
            new DateTime(2026, 1, 1), new DateTime(2026, 1, 4), new DateTime(2026, 1, 5),
            new DateTime(2026, 12, 31), new DateTime(2027, 1, 1),
        };
        Show("  日期          ISO 周（周一开始）  美式周（周日开始）");
        foreach (var s in samples)
        {
            var iso = ISOWeek.GetWeekOfYear(s);
            var us = CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(
                s, CalendarWeekRule.FirstDay, DayOfWeek.Sunday);
            Show($"  {s:yyyy-MM-dd}    W{iso:D2}（{ISOWeek.GetYear(s)} 年）      W{us:D2}");
        }
        Show("  ISO 8601 规定：含 1 月 4 日的那一周是第 1 周。所以 12/31 可能属于下一年的第 1 周。");
        Show($"  例：2026-12-31 的 ISO 周 = {ISOWeek.GetWeekOfYear(new DateTime(2026, 12, 31))}，"
             + $"属于 {ISOWeek.GetYear(new DateTime(2026, 12, 31))} 年");
        Show();

        Show("── 8. 找「第 N 个周几」：感恩节是 11 月第 4 个周四 ──");
        static DateOnly NthWeekdayOfMonth(int year, int month, DayOfWeek dow, int n)
        {
            var first = new DateOnly(year, month, 1);
            var delta = ((int)dow - (int)first.DayOfWeek + 7) % 7;
            return first.AddDays(delta + (n - 1) * 7);
        }
        Show($"  2026 年感恩节（11 月第 4 个周四）= {NthWeekdayOfMonth(2026, 11, DayOfWeek.Thursday, 4)}");
        Show($"  2026 年美国母亲节（5 月第 2 个周日）= {NthWeekdayOfMonth(2026, 5, DayOfWeek.Sunday, 2)}");
        Show($"  2026 年中国教师节（9 月 10 日，固定）= 2026-09-10");
        Show($"  2026 年 3 月最后一天是周几：{new DateOnly(2026, 3, 31).DayOfWeek}");
        Show();

        Show("── 9. 打印 2026 全年，检查闰年逻辑 ──");
        Show($"  2026 是平年，2 月 {DateTime.DaysInMonth(2026, 2)} 天，全年 365 天");
        Show($"  2024 是闰年，2 月 {DateTime.DaysInMonth(2024, 2)} 天，全年 {new DateTime(2024, 12, 31).DayOfYear} 天");
        Show();
        foreach (var m in new[] { 1, 2 })
            Show(RenderMonth(2026, m));
        Show();

        Show("── 10. 日期区间计算：一个季度有多少天 ──");
        (string Name, DateTime Start, DateTime End)[] quarters =
        [
            ("Q1", new DateTime(2026, 1, 1), new DateTime(2026, 3, 31)),
            ("Q2", new DateTime(2026, 4, 1), new DateTime(2026, 6, 30)),
            ("Q3", new DateTime(2026, 7, 1), new DateTime(2026, 9, 30)),
            ("Q4", new DateTime(2026, 10, 1), new DateTime(2026, 12, 31)),
        ];
        foreach (var (name, start, end) in quarters)
        {
            var daysInclusive = (end - start).Days + 1;
            Show($"  {name}：{start:MM-dd} ~ {end:MM-dd}，含首尾共 {daysInclusive} 天");
        }
        Show();

        Show("── 11. Calendar 与 DateTime 的关系（容易搞混的地方） ──");
        Show("  DateTime 只记「公历的 year/month/day」这一组数字；");
        Show("  Calendar 决定「这组数字怎么解读」。同一个 DateTime 传给不同 Calendar，得到不同结果。");
        Show($"  d = new DateTime(2026, 3, 15)");
        Show($"    GregorianCalendar → {DescribeIn(d, new GregorianCalendar(), "公历")}");
        Show($"    该 DateTime 的 Year 属性固定是 {d.Year}（因为属性本身就用公历）");
        Show($"    上面那行是错的——DateTime.Year 永远按公历返回，与 Calendar 无关。");
        Show();

        Show("── 12. 什么时候该用 Calendar，什么时候不该 ──");
        Show("  该用：显示 → 需要在别的历法下呈现日期（如给日本用户显示「令和八年」）");
        Show("       解析 → 收到「佛历 2569 年」这样的字符串，要转成公历");
        Show("  不该用：存储 → 永远存 UTC 的 DateTime / DateTimeOffset，别存「某历法的年月日」");
        Show("          比较 → 用 DateTime 直接比，不要通过 Calendar 拆成三段再比");
        Show();

        Show("本题要点：");
        Show("  1. 月历渲染的难点是「1 号是周几 → 前面空几格」，一行取模就够。");
        Show("  2. 周数有 ISO 8601 和美式两套，跨年边界会差一周；国际化项目必须明确用哪套。");
        Show("  3. .NET 的 ChineseLunisolarCalendar 可用但别扭（年份要 +1900，闰月要查 GetLeapMonth）。");
        Show("  4. 干支/生肖没有内置，公式是 (year - 1984) mod 60。");
        Show("  5. Calendar 只负责「呈现与解析」，存储永远用公历 UTC。");
    }
}
