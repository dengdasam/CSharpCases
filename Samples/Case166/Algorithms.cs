using System.Text;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 166 题 · 区间合并
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case166;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case166
{
    public static void Run()
    {
        var sb = new StringBuilder();

        ShowCaptured(sb, "── 1. 输入：一堆乱序且重叠的区间 ──");
        var raw = new (int Start, int End, string Label)[]
        {
            (1, 3, "A"), (2, 6, "B"), (8, 10, "C"), (15, 18, "D"),
            (17, 20, "E"), (5, 9, "F"), (21, 22, "G"), (30, 30, "H"),
        };
        foreach (var (s, e, label) in raw)
            ShowCaptured(sb, $"    {label}: [{s}, {e}]");
        ShowCaptured(sb);
        ShowCaptured(sb, "  画成数轴（每个字符 = 1 个单位）：");
        ShowCaptured(sb, Ruler(raw));

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 按起点排序（合并算法的第一步）──");
        var sorted = raw.OrderBy(x => x.Start).ThenBy(x => x.End).ToList();
        foreach (var (s, e, label) in sorted)
            ShowCaptured(sb, $"    {label}: [{s}, {e}]");
        ShowCaptured(sb, "  排序之后，任何重叠的两个区间一定相邻 —— 这是整个算法成立的前提。");
        ShowCaptured(sb, "  少了这一步，就得两两比较，复杂度从 O(n log n) 退化到 O(n²)。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 标准合并：重叠或相接都合并 ──");
        var merged = Merge(sorted.Select(x => (x.Start, x.End)));
        ShowCaptured(sb, $"  {raw.Length} 个区间 → {merged.Count} 个：");
        foreach (var (s, e) in merged)
            ShowCaptured(sb, $"    [{s}, {e}]");
        ShowCaptured(sb, $"  总长度 {merged.Sum(x => x.End - x.Start)}；覆盖的整数点 {merged.Sum(x => x.End - x.Start + 1)} 个");
        ShowCaptured(sb, "  注意「长度」和「点数」差 1 —— 闭区间 [1,3] 长度是 2，但包含 1、2、3 三个整数点。");
        ShowCaptured(sb, "  这个 off-by-one 是区间类 bug 的头号来源。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 边界一：端点相接算不算重叠 ──");
        var touch = new[] { (1, 5), (5, 9) };
        var touchMerged = Merge(touch, mergeTouching: true);
        var touchKept = Merge(touch, mergeTouching: false);
        ShowCaptured(sb, $"  输入 [1,5] 和 [5,9]");
        ShowCaptured(sb, $"    mergeTouching=true  → {Format(touchMerged)}  ← 时间区间用这个（5 点同时属于两段，合并后无空隙）");
        ShowCaptured(sb, $"    mergeTouching=false → {Format(touchKept)}  ← 数值区间/整型区间用这个（[1,5] 和 [5,9] 的重叠只有 5 一个点）");
        ShowCaptured(sb);
        ShowCaptured(sb, "  怎么选：问「合并后丢不丢信息」。");
        ShowCaptured(sb, "    · 排班表：9:00-12:00 和 12:00-18:00 合并成 9:00-18:00 是对的；");
        ShowCaptured(sb, "    · 内存分配：[0,1024) 和 [1024,2048) 应该合并成一个连续块 [0,2048)。");
        ShowCaptured(sb, "    · 但如果是「哪些人参加了这些活动」，5 号同时属于两场，合并会丢掉「两场」这个事实。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 边界二：相邻但不相接 ──");
        var adjacent = new[] { (1, 5), (6, 9) };
        var gapMerged = Merge(adjacent, mergeAdjacent: true);
        var gapKept = Merge(adjacent, mergeAdjacent: false);
        ShowCaptured(sb, $"  输入 [1,5] 和 [6,9]");
        ShowCaptured(sb, $"    不合并相邻 → {Format(gapKept)}");
        ShowCaptured(sb, $"    合并相邻   → {Format(gapMerged)}  ← 整数语义下 [1,5] 和 [6,9] 之间没有缺失的整数");
        ShowCaptured(sb);
        ShowCaptured(sb, "  判断条件就是一行：`if (next.Start > current.End + 1) 断开`。");
        ShowCaptured(sb, "  对整数闭区间，`+1` 就是「无空隙」的判据；对实数区间则不该加。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 边界三：空区间与反序区间 ──");
        var weird = new[] { (3, 3), (5, 2), (10, 12) };
        ShowCaptured(sb, "  输入 [3,3]（单点）、[5,2]（起点大于终点）、[10,12]");
        foreach (var mode in new[] { true, false })
        {
            var result = Merge(weird, normalizeReversed: mode);
            ShowCaptured(sb, $"    normalizeReversed={mode,-6}→ {Format(result)}");
        }
        ShowCaptured(sb);
        ShowCaptured(sb, "    · [3,3] 是合法区间（长度 0，含 1 个整数点），保留；");
        ShowCaptured(sb, "    · [5,2] 起点大于终点：normalize 时自动交换成 [2,5]，否则直接丢弃并计入告警。");
        ShowCaptured(sb, "    真实业务里更稳的做法是**校验后拒绝**，而不是悄悄纠正——纠正会让错误数据永远藏在水面下。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 边界四：溯源 ──");
        var withSource = MergeWithSource(raw);
        ShowCaptured(sb, $"    {"合并结果",-16}来源");
        foreach (var (s, e, names) in withSource)
            ShowCaptured(sb, $"    {Format1(s, e),-16}{string.Join(" + ", names)}");
        ShowCaptured(sb);
        ShowCaptured(sb, "  实际业务几乎都需要溯源：合并了订单时段要能反查是哪几单，合并了 IP 段要能说是哪个机房。");
        ShowCaptured(sb, "  实现上就是给每个合并结果带一个 `List<string> Sources`，合并时拼接。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 逆操作：求补集（未被覆盖的部分）──");
        var universe = (Start: 0, End: 35);
        var gaps = Complement(merged, universe);
        ShowCaptured(sb, $"  在 [{universe.Start}, {universe.End}] 范围内，未被覆盖的区间：");
        foreach (var (s, e) in gaps)
            ShowCaptured(sb, $"    [{s}, {e}]  跨度 {e - s}，含 {e - s + 1} 个整数点");
        ShowCaptured(sb, "  求补集的标准写法：把「上一个区间的终点 + 1」到「下一个区间的起点 - 1」收集起来。");
        ShowCaptured(sb, "  注意头尾两个特殊情形：开头若第一个区间不从 0 开始，要补 [0, first.Start-1]。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 插入一个新区间（保持有序不重叠）──");
        var insertTarget = merged.ToList();
        ShowCaptured(sb, $"  原区间：{Format(insertTarget)}");
        foreach (var candidate in new[] { (4, 7), (23, 28), (31, 33), (0, 0) })
        {
            var after = Insert(merged, candidate, mergeAdjacent: true);
            ShowCaptured(sb, $"    插入 [{candidate.Item1}, {candidate.Item2}] → {Format(after)}");
        }
        ShowCaptured(sb, "  这个操作是「日程表追加会议」「IP 白名单加一段」的核心，必须保持不重叠且有序。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 10. 性能：为什么必须排序 ──");
        var rnd = new Random(166);
        var big = Enumerable.Range(0, 200_000)
                            .Select(_ => { var s = rnd.Next(0, 1_000_000); return (s, s + rnd.Next(1, 1000)); })
                            .ToArray();

        var swSorted = System.Diagnostics.Stopwatch.StartNew();
        var fast = Merge(big);
        swSorted.Stop();

        const int naiveScale = 5_000;
        var naiveInput = big.Take(naiveScale).ToArray();
        var swNaive = System.Diagnostics.Stopwatch.StartNew();
        var slow = MergeNaive(naiveInput);
        swNaive.Stop();
        var swFastSame = System.Diagnostics.Stopwatch.StartNew();
        var fastSame = Merge(naiveInput);
        swFastSame.Stop();

        ShowCaptured(sb, $"    {big.Length:N0} 个随机区间：");
        ShowCaptured(sb, $"    排序 + 扫描   {swSorted.Elapsed.TotalMilliseconds,8:F1} ms  → {fast.Count:N0} 个结果");
        ShowCaptured(sb);
        ShowCaptured(sb, $"  公平对比（都用前 {naiveScale:N0} 个区间，否则朴素版会跑上几分钟）：");
        ShowCaptured(sb, $"    排序 + 扫描   {swFastSame.Elapsed.TotalMilliseconds,8:F2} ms  → {fastSame.Count} 个结果");
        ShowCaptured(sb, $"    两两比较      {swNaive.Elapsed.TotalMilliseconds,8:F2} ms  → {slow.Count} 个结果（一致：{fastSame.Count == slow.Count}）");
        if (swNaive.Elapsed.TotalMilliseconds > 0.01)
            ShowCaptured(sb, $"    加速比 {swNaive.Elapsed.TotalMilliseconds / Math.Max(0.001, swFastSame.Elapsed.TotalMilliseconds):N0}×");
        ShowCaptured(sb, "  两两比较是 O(n²)：5000 个区间就要 1250 万次比较，20 万个就是 200 亿次——只能当「正确性对照」。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 11. 一句话总结 ──");
        ShowCaptured(sb, "  区间问题的骨架永远是「排序 + 扫描」，剩下的全是边界口径：");
        ShowCaptured(sb, "  端点接不接、相邻合不合、空区间留不留、反序纠不纠、要不要溯源。把这些写进文档再写代码。");
    }

    private static string Format(IEnumerable<(int Start, int End)> ranges) =>
            string.Join(" ", ranges.Select(r => Format1(r.Start, r.End)));

    private static string Format1(int start, int end) => $"[{start},{end}]";

    /// <summary>画一条粗糙的数轴，用字符标出每个区间覆盖的范围。</summary>
    private static string Ruler((int Start, int End, string Label)[] ranges)
    {
        const int width = 36;
        var sb = new StringBuilder();
        for (var row = 0; row < ranges.Length; row++)
        {
            var (s, e, label) = ranges[row];
            var line = new char[width];
            Array.Fill(line, '·');
            for (var i = s; i <= Math.Min(e, width - 1); i++) line[i] = '#';
            sb.AppendLine($"    {label,-3}|{new string(line)}|");
        }
        sb.AppendLine($"       |{new string('-', width)}|");
        sb.AppendLine("       |0         1         2         3   |");
        return sb.ToString().TrimEnd('\n', '\r');
    }

    /// <summary>
        /// 标准区间合并。三个可选开关分别对应三种业务口径，默认全开（最宽松的合并）。
        /// </summary>
        internal static List<(int Start, int End)> Merge(
            IEnumerable<(int Start, int End)> input,
            bool mergeTouching = true,
            bool mergeAdjacent = false,
            bool normalizeReversed = false)
        {
            var list = new List<(int Start, int End)>();
            foreach (var (s, e) in input)
            {
                if (s > e)
                {
                    if (!normalizeReversed) continue;         // 丢弃非法区间
                    list.Add((e, s));
                }
                else
                {
                    list.Add((s, e));
                }
            }

            if (list.Count == 0) return list;
            list.Sort((a, b) => a.Start != b.Start ? a.Start.CompareTo(b.Start) : a.End.CompareTo(b.End));

            var extra = mergeAdjacent ? 1 : 0;
            var result = new List<(int Start, int End)> { list[0] };

            foreach (var (s, e) in list.Skip(1))
            {
                var last = result[^1];
                // 关键判据：后一个区间的起点，是否落进「可达范围」
                //   mergeTouching=false 时端点相接不算重叠 → 必须 s < last.End 才算
                //   mergeTouching=true  时端点相接也算       → s <= last.End
                //   mergeAdjacent=true  时再放宽一格        → s <= last.End + 1
                var threshold = last.End + extra - (mergeTouching ? 0 : 1);
                if (s <= threshold)
                {
                    result[^1] = (last.Start, Math.Max(last.End, e));
                }
                else
                {
                    result.Add((s, e));
                }
            }
            return result;
        }

    /// <summary>带溯源的合并：每个结果记住它由哪些原始区间合并而来。</summary>
        internal static List<(int Start, int End, List<string> Sources)> MergeWithSource(
            IEnumerable<(int Start, int End, string Label)> input)
        {
            var sorted = input.OrderBy(x => x.Start).ThenBy(x => x.End).ToList();
            var result = new List<(int Start, int End, List<string> Sources)>();
            if (sorted.Count == 0) return result;

            var (cs, ce, cl) = sorted[0];
            var current = (Start: cs, End: ce, Sources: new List<string> { cl });

            foreach (var (s, e, label) in sorted.Skip(1))
            {
                if (s <= current.End)
                {
                    current.End = Math.Max(current.End, e);
                    current.Sources.Add(label);
                }
                else
                {
                    result.Add(current);
                    current = (s, e, [label]);
                }
            }
            result.Add(current);
            return result;
        }

    /// <summary>在 [universeStart, universeEnd] 内求未覆盖部分。</summary>
        internal static List<(int Start, int End)> Complement(
            IEnumerable<(int Start, int End)> merged,
            (int Start, int End) universe)
        {
            var gaps = new List<(int, int)>();
            var cursor = universe.Start;

            foreach (var (s, e) in merged.OrderBy(x => x.Start))
            {
                if (s > cursor) gaps.Add((cursor, Math.Min(s - 1, universe.End)));
                cursor = Math.Max(cursor, e + 1);
                if (cursor > universe.End) break;
            }

            if (cursor <= universe.End) gaps.Add((cursor, universe.End));
            return gaps.Where(g => g.Item1 <= g.Item2).ToList();
        }

    /// <summary>插入一个区间并保持有序不重叠。</summary>
        internal static List<(int Start, int End)> Insert(
            IEnumerable<(int Start, int End)> existing, (int Start, int End) candidate, bool mergeAdjacent = false)
        {
            return Merge(existing.Append(candidate), mergeAdjacent: mergeAdjacent);
        }

    /// <summary>
        /// 朴素两两比较版：只用于验证结果一致性，性能是 O(n²)，绝不能上生产。
        /// 规模已限制，避免在演示里跑几分钟。
        /// </summary>
        internal static List<(int Start, int End)> MergeNaive((int Start, int End)[] input)
        {
            // 逐个区间尝试插入结果集，能合就合，合不了就按顺序插进去。
            // 复杂度 O(n × k)，k 是结果个数 —— 比真两两比较稍好，但仍是 O(n²) 级别。
            var result = new List<(int Start, int End)>();
            foreach (var (s, e) in input.OrderBy(x => x.Start))
            {
                var placed = false;
                for (var i = 0; i < result.Count; i++)
                {
                    var (rs, re) = result[i];
                    // 完全在左边：插进去
                    if (e < rs)
                    {
                        result.Insert(i, (s, e));
                        placed = true;
                        break;
                    }
                    // 有交集（含端点相接）：合并
                    if (s <= re)
                    {
                        result[i] = (Math.Min(rs, s), Math.Max(re, e));
                        placed = true;
                        break;
                    }
                }
                if (!placed) result.Add((s, e));
            }
            return result;
        }
}
