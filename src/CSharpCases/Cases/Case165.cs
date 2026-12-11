using System.Text;

namespace CSharpCases.Cases;

/// <summary>
/// 165 成绩报表：分组统计 + 排名 + 排名规则的五种口径。
/// 教学点：排名看起来是「按分数排序后标个序号」，但业务上一问就分歧：
///   ① 并列怎么办？90、90、85 —— 是 1、2、3 还是 1、1、3（并列跳号）还是 1、1、2（密集排名）？
///   ② 排序稳定性？同分的人谁在前，取决于原顺序还是姓名？
///   ③ 百分位 vs 名次？「前 10%」和「第 3 名」是两回事，大班里前者更合理。
///   ④ 缺考怎么算？算 0 分会拉低平均分，应该**排除出统计**但保留在名单里。
/// 本题把五种排名口径并排算出来，让差异直接可见——这比讲一百句规则有用。
/// </summary>
public static class Case165
{
    public static string Number => "165";
    public static string Title => "成绩报表";

    public static string Run()
    {
        var sb = new StringBuilder();

        var scores = new List<Score165>
        {
            new("张三", "一班", 92, 88, 85),
            new("李四", "一班", 78, 82, 90),
            new("王五", "一班", 92, 88, 85),      // 与张三总分完全相同
            new("赵六", "一班", 65, 70, null),     // 第三次缺考
            new("钱七", "二班", 88, 95, 91),
            new("孙八", "二班", 55, 62, 58),
            new("周九", "二班", 99, 100, 98),
            new("吴十", "二班", 92, 88, 85),      // 与张三、王五总分相同，但跨班
            new("郑一", "三班", 70, 65, 72),
        };

        sb.AppendLine("── 1. 原始成绩单 ──");
        sb.AppendLine($"    {"姓名",-8}{"班级",-8}{"语文",-6}{"数学",-6}{"英语",-6}总分");
        foreach (var s in scores)
        {
            var eng = s.English?.ToString() ?? "缺考";
            var total = s.Total?.ToString() ?? "—";
            sb.AppendLine($"    {s.Name,-8}{s.Class,-8}{s.Chinese,-6}{s.Math,-6}{eng,-6}{total}");
        }
        sb.AppendLine();
        sb.AppendLine("  赵六英语缺考：总分显示「—」而不是把缺考当 0 分。");
        sb.AppendLine("  把缺考当 0 会让他总分 135，和实际「考了两科」的信息完全混淆——这是成绩系统最常见的错。");

        sb.AppendLine();
        sb.AppendLine("── 2. 每个人都 92/88/85 的那三位 ──");
        var tied = scores.Where(s => s.Total == 265).ToList();
        sb.AppendLine($"  总分 265 的有 {tied.Count} 人：{string.Join("、", tied.Select(s => $"{s.Name}（{s.Class}）"))}");
        sb.AppendLine("  排名规则的差异，全在「这三人怎么排」上现形。");

        sb.AppendLine();
        sb.AppendLine("── 3. 五种排名口径并排对比 ──");
        var ranked = scores.Where(s => s.Total.HasValue).ToList();
        var table = Ranking165.Compute(ranked);
        sb.AppendLine($"    {"姓名",-8}{"总分",-6}{"序号",-6}{"并列跳号",-10}{"密集",-6}{"修正",-6}百分位");
        foreach (var row in table)
            sb.AppendLine($"    {row.Name,-8}{row.Total,-6}{row.Sequence,-6}{row.Standard,-10}{row.Dense,-6}{row.Modified,-6}{row.Percentile,6:F1}%");

        sb.AppendLine();
        sb.AppendLine("  五种口径的含义（看表里 265 分那三位就懂了）：");
        var rules = new (string Name, string Desc, string Example)[]
        {
            ("序号", "纯顺序，不认并列（1,2,3,4）", "排序后直接 Index+1 —— 最常见也最错"),
            ("并列跳号", "同名次并列，后续**跳号**（1,1,1,4）", "学校成绩单的标准做法"),
            ("密集", "同名次并列，后续**不跳号**（1,1,1,2）", "常用于「第几档」"),
            ("修正排名", "名次 = (并列前的名次 + 并列后的名次) / 2", "三个并列第 4、5、6 → 都算 5"),
            ("百分位", "从低往高算「击败了多少 percent」", "排第 1 是 100%，排最后是 0%"),
        };
        sb.AppendLine($"    {Pad("口径", 12)}{Pad("规则", 44)}例子");
        foreach (var (name, desc, example) in rules)
            sb.AppendLine($"    {Pad(name, 12)}{Pad(desc, 44)}{example}");
        sb.AppendLine();
        sb.AppendLine("  国内学校成绩单通常用**并列跳号**，因为「第 4 名」意味着前面确实有 3 人。");
        sb.AppendLine("  但奖学金的「前 10%」名额用**百分位**更合理——用「第几名」会因班级人数不同而不公平。");

        sb.AppendLine();
        sb.AppendLine("── 4. 分组统计：按班级 ──");
        var byClass = scores.GroupBy(s => s.Class)
                            .Select(g => new
                            {
                                Class = g.Key,
                                Count = g.Count(),
                                Present = g.Count(s => s.Total.HasValue),
                                Avg = g.Where(s => s.Total.HasValue).Select(s => s.Total!.Value).DefaultIfEmpty(0).Average(),
                                Max = g.Where(s => s.Total.HasValue).Select(s => s.Total!.Value).DefaultIfEmpty(0).Max(),
                                Min = g.Where(s => s.Total.HasValue).Select(s => s.Total!.Value).DefaultIfEmpty(0).Min(),
                                Absent = g.Count(s => !s.Total.HasValue),
                            })
                            .OrderBy(x => x.Class, StringComparer.Ordinal)
                            .ToList();

        sb.AppendLine($"    {Pad("班级", 8)}{Pad("人数", 8)}{Pad("实考", 8)}{Pad("平均", 10)}{Pad("最高", 8)}{Pad("最低", 8)}缺考");
        foreach (var c in byClass)
            sb.AppendLine($"    {Pad(c.Class, 8)}{Pad(c.Count.ToString(), 8)}{Pad(c.Present.ToString(), 8)}{Pad(c.Avg.ToString("F1"), 10)}{Pad(c.Max.ToString(), 8)}{Pad(c.Min.ToString(), 8)}{c.Absent}");
        sb.AppendLine();
        sb.AppendLine("  ★ 关键：平均分只对**实考**的人算。把缺考按 0 分计入会严重拉低平均分：");
        var classOne = scores.Where(x => x.Class == "一班").ToList();
        var withZero = classOne.Select(x => x.Total ?? 0).Average();
        var excludeAbsent = classOne.Where(x => x.Total.HasValue).Select(x => x.Total!.Value).Average();
        sb.AppendLine($"    一班总分平均：把缺考当 0 → {withZero:F0} 分；排除缺考 → {excludeAbsent:F0} 分");
        sb.AppendLine($"    折成单科平均：{withZero / 3:F1} 分 vs {excludeAbsent / 3:F1} 分（差 {excludeAbsent / 3 - withZero / 3:F1} 分）");

        sb.AppendLine();
        sb.AppendLine("── 5. 单科统计：区分度 ──");
        sb.AppendLine("  一个更好的问题不是「平均分多少」，而是「这门课能不能把学生区分开」：");
        sb.AppendLine($"    {Pad("科目", 10)}{Pad("平均", 10)}{Pad("标准差", 10)}{Pad("极差", 8)}及格率    优秀率");
        foreach (var (subject, selector) in new (string, Func<Score165, int?>)[]
        {
            ("语文", s => s.Chinese),
            ("数学", s => s.Math),
            ("英语", s => s.English),
        })
        {
            var values = scores.Select(selector).Where(v => v.HasValue).Select(v => (double)v!.Value).ToList();
            var avg = values.Average();
            var sd = Math.Sqrt(values.Sum(v => (v - avg) * (v - avg)) / values.Count);
            var range = values.Max() - values.Min();
            var passRate = values.Count(v => v >= 60) * 100.0 / values.Count;
            var excellentRate = values.Count(v => v >= 85) * 100.0 / values.Count;
            sb.AppendLine($"    {Pad(subject, 10)}{Pad(avg.ToString("F1"), 10)}{Pad(sd.ToString("F1"), 10)}{Pad(range.ToString(), 8)}{passRate,5:F0}%{excellentRate,9:F0}%");
        }
        sb.AppendLine();
        sb.AppendLine("  标准差小说明分数挤在一起（题目要么太简单要么太难），标准差大说明区分度好。");
        sb.AppendLine("  英语缺考 1 人，所以统计基数 8 而不是 9 —— 每个百分比的**分母**都要写清楚。");

        sb.AppendLine();
        sb.AppendLine("── 6. 成绩分布：分档统计 ──");
        var buckets = new (string Label, int Low, int High)[]
        {
            ("优秀 (≥90)", 90, 100),
            ("良好 (80-89)", 80, 89),
            ("中等 (70-79)", 70, 79),
            ("及格 (60-69)", 60, 69),
            ("不及格 (<60)", 0, 59),
        };
        var totals = scores.Where(s => s.Total.HasValue).Select(s => s.Total!.Value / 3.0).ToList();
        foreach (var (label, low, high) in buckets)
        {
            var count = totals.Count(v => v >= low && v <= high);
            var bar = new string('█', count * 2);
            sb.AppendLine($"    {Pad(label, 16)}{count,2} 人  {bar}");
        }
        sb.AppendLine("  这里用「平均分」分档，而不是总分——三科总分 270 的满分是 300，和单科分数不可比。");

        sb.AppendLine();
        sb.AppendLine("── 7. 班级排名：只在班内比较 ──");
        foreach (var classGroup in scores.GroupBy(s => s.Class).OrderBy(g => g.Key, StringComparer.Ordinal))
        {
            var inClass = classGroup.Where(s => s.Total.HasValue)
                                    .OrderByDescending(s => s.Total)
                                    .ThenBy(s => s.Name, StringComparer.Ordinal)
                                    .ToList();
            var classRanked = Ranking165.Compute(inClass);
            sb.AppendLine($"    {classGroup.Key}：{string.Join("、", classRanked.Select(r => $"{r.Name}(第{r.Standard}名)"))}");
        }
        sb.AppendLine();
        sb.AppendLine("  注意一班的张三、王五并列第 1，李四因此是第 3 名而不是第 2 名。");
        sb.AppendLine("  缺考应当标「—」而不是「第 4 名」——他根本没参与排名。");

        sb.AppendLine();
        sb.AppendLine("── 8. 排名的三个实现陷阱 ──");
        var traps = new (string Trap, string Detail)[]
        {
            ("用 OrderBy 后直接 Index+1", "并列会被排成不同名次。必须先按分数分组，再给整组同一个名次"),
            ("用 GroupBy(分数) 算密集排名", "只能用 Count 累加，不能用 g.Key 的序号——否则分数不连续时会算错"),
            ("浮点分数直接比相等", "总分是 int 所以安全；如果用了 double（如加权平均），必须用容差比较"),
        };
        sb.AppendLine($"    {Pad("陷阱", 28)}说明");
        foreach (var (trap, detail) in traps)
            sb.AppendLine($"    {Pad(trap, 28)}{detail}");

        sb.AppendLine();
        sb.AppendLine("── 9. 输出形式：给三种读者 ──");
        sb.AppendLine("  · 给老师：全班明细表（谁多少分、第几名、哪科弱）");
        sb.AppendLine("  · 给家长：单人的成绩条（各科分数 + 班内位置 + 与上次对比，不显示别人名字）");
        sb.AppendLine("  · 给年级组：班级汇总（平均分/及格率/优秀率/标准差，用于横向比较）");
        sb.AppendLine();
        sb.AppendLine("  ★ 第一条是**隐私红线**：发给家长的报表里绝不能出现其他学生的姓名和分数。");
        sb.AppendLine("    很多学校的成绩系统就是因为「家长能看到全班排名表」被投诉的。");

        sb.AppendLine();
        sb.AppendLine("── 10. 一句话总结 ──");
        sb.AppendLine("  成绩报表的技术难度为零，业务难度全在「口径」：并列怎么算、缺考怎么算、百分比的分母是谁。");
        sb.AppendLine("  把这几个口径写在报表页脚，比写十页代码更能减少返工。");

        return sb.ToString();
    }

    /// <summary>按显示宽度补空格（汉字占 2 宽）。</summary>
    internal static string Pad(string text, int width)
    {
        var display = text.Sum(c => c >= 0x2E80 ? 2 : 1);
        return text + new string(' ', Math.Max(0, width - display));
    }

    internal sealed record Score165(string Name, string Class, int Chinese, int Math, int? English)
    {
        /// <summary>总分。英语缺考则返回 null —— 宁可为空，也不要假装 0 分。</summary>
        public int? Total => English is null ? null : Chinese + Math + English.Value;
    }

    internal sealed record RankRow(
        string Name,
        int Total,
        int Sequence,
        int Standard,
        int Dense,
        int Modified,
        double Percentile);

    /// <summary>
    /// 五种排名口径一次算完，便于对照。
    /// 关键分歧只有两点：**并列者是否共享名次**、**并列组之后是否跳号**。
    /// </summary>
    internal static class Ranking165
    {
        public static List<RankRow> Compute(IReadOnlyList<Score165> descending)
        {
            var rows = new List<RankRow>();
            if (descending.Count == 0) return rows;

            var sorted = descending.OrderByDescending(x => x.Total!.Value)
                                   .ThenBy(x => x.Name, StringComparer.Ordinal)
                                   .ToList();

            var lastTotal = int.MinValue;
            var denseRank = 0;
            var groupRank = 0;          // 本并列组共享的名次

            for (var i = 0; i < sorted.Count; i++)
            {
                var total = sorted[i].Total!.Value;

                if (total != lastTotal)
                {
                    denseRank++;                // 密集：每出现一个新分值 +1
                    groupRank = i + 1;          // 并列跳号：名次 = 本组第一个人的位置
                    lastTotal = total;
                }

                // 找本组结束位置：用于修正排名与百分位
                var groupEnd = i;
                while (groupEnd + 1 < sorted.Count && sorted[groupEnd + 1].Total!.Value == total) groupEnd++;

                var modified = (i + 1 + groupEnd + 1) / 2.0;
                var below = sorted.Count - 1 - groupEnd;
                var percentile = sorted.Count <= 1 ? 100.0 : below * 100.0 / (sorted.Count - 1);

                rows.Add(new RankRow(
                    sorted[i].Name,
                    total,
                    Sequence: i + 1,
                    Standard: groupRank,
                    Dense: denseRank,
                    Modified: (int)Math.Round(modified, MidpointRounding.AwayFromZero),
                    Percentile: Math.Round(percentile, 1)));
            }

            return rows;
        }
    }
}
