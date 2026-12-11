using System.Diagnostics;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 134 题 · 计数排序
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case134;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case134
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        ShowCaptured(sb, "── 1. 基本流程：数一数，再按个数铺开 ──");
        int[] data = [4, 2, 2, 8, 3, 3, 1];
        ShowCaptured(sb, $"原始：[{string.Join(", ", data)}]");
        var sorted = CountingSort(data, out var counts);
        ShowCaptured(sb, $"计数表：{string.Join(" ", counts.Select((c, v) => $"{v}×{c}"))}");
        ShowCaptured(sb, $"输出：[{string.Join(", ", sorted)}]");
        ShowCaptured(sb, "关键点：这里没有比较过任何两个元素——排序信息完全来自「值 → 出现次数」的映射。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 值域是硬前提 ──");
        ShowCaptured(sb, $"数组 [{string.Join(", ", data)}] 值域 {data.Min()}~{data.Max()}，需要 {data.Max() - data.Min() + 1} 个计数器");
        var wide = new[] { 1, 1_000_000, 5 };
        ShowCaptured(sb, $"但如果数组是 [{string.Join(", ", wide)}]，值域 1~1,000,000，就得开 100 万个计数器——");
        ShowCaptured(sb, $"而实际只有 {wide.Length} 个元素。空间浪费 25 万倍，完全不可用。");
        ShowCaptured(sb, "所以计数排序只适合：成绩（0~100）、年龄（0~150）、ASCII（0~127）这类**小值域**场景。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 空间优化：偏移以最小值为基准 ──");
        var shifted = new[] { 1000, 1003, 1000, 1001 };
        var optimised = CountingSortWithOffset(shifted, out var min, out var max);
        ShowCaptured(sb, $"数组 [{string.Join(", ", shifted)}]");
        ShowCaptured(sb, $"  不做偏移：要开 {max + 1} 个计数器（下标 0~{max}，前面 1000 个全是空转）");
        ShowCaptured(sb, $"  做偏移后：只需 {max - min + 1} 个计数器（把 {min} 映射到下标 0）");
        ShowCaptured(sb, $"  结果：[{string.Join(", ", optimised)}]");
        ShowCaptured(sb, "偏移量 = min，把 [1000,1003] 映射到 [0,3]，空间从 1001 降到 4。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 稳定版：前缀和确定输出位置 ──");
        ShowCaptured(sb, "要稳定（相等元素保持原序），不能「按个数直接铺」，必须：");
        ShowCaptured(sb, "  ① 统计每个值的出现次数");
        ShowCaptured(sb, "  ② 计算前缀和 → 得到每个值在输出中的**起始下标**");
        ShowCaptured(sb, "  ③ 按**原数组顺序**扫描，落位到起始下标后把它 +1");
        ShowCaptured(sb, "  稳定性全部来自第 ③ 步：谁先被扫到，谁就占靠前的位置。");
        ShowCaptured(sb, "  所以扫描方向不能反——反了就等于「后来者插队」，同值元素的相对次序被倒过来。");

        var items = new[] { (2, "A"), (1, "B"), (2, "C"), (1, "D") };
        var correct = CountingSortStable(items);
        var buggy = CountingSortWrong(items);
        ShowCaptured(sb, $"  原始：         {string.Join(" ", items.Select(x => $"{x.Item1}{x.Item2}"))}");
        ShowCaptured(sb, $"  ✔ 从左往右回填：{string.Join(" ", correct.Select(x => $"{x.Item1}{x.Item2}"))}   ← 同值保持原序，稳定");
        ShowCaptured(sb, $"  ✘ 从右往左回填：{string.Join(" ", buggy.Select(x => $"{x.Item1}{x.Item2}"))}   ← 同值被倒过来，不稳定");
        ShowCaptured(sb, "  两者代码只差一个循环方向，结果就一个稳定一个不稳定。");
        ShowCaptured(sb, $"  原数组里 1 的两个元素是 {string.Join("、", items.Where(x => x.Item1 == 1).Select(x => $"「1{x.Item2}」"))}；");
        ShowCaptured(sb, $"  ✔ 从左往右后仍是 {string.Join("、", correct.Where(x => x.Item1 == 1).Select(x => $"「1{x.Item2}」"))} —— 顺序保持");
        ShowCaptured(sb, $"  ✘ 从右往左后变成 {string.Join("、", buggy.Where(x => x.Item1 == 1).Select(x => $"「1{x.Item2}」"))} —— 顺序颠倒");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 性能：线性的代价与收益 ──");
        const int N = 1_000_000;
        var rnd = new Random(21);
        var scores = Enumerable.Range(0, N).Select(_ => rnd.Next(0, 101)).ToArray();   // 成绩 0~100

        var sw = Stopwatch.StartNew();
        var c1 = CountingSort(scores, out _);
        var tCount = sw.Elapsed.TotalMilliseconds;

        var s2 = (int[])scores.Clone();
        sw.Restart();
        Array.Sort(s2);
        var tSort = sw.Elapsed.TotalMilliseconds;

        ShowCaptured(sb, $"  {N:N0} 个 0~100 的成绩：");
        ShowCaptured(sb, $"    计数排序  {tCount,7:F1} ms  O(n + k)");
        ShowCaptured(sb, $"    Array.Sort{tSort,7:F1} ms  O(n log n)");
        ShowCaptured(sb, $"    结果一致：{c1.SequenceEqual(s2)}");
        ShowCaptured(sb, $"    加速比：{tSort / Math.Max(tCount, 0.01):F2}×（数据量越大、值域越窄，优势越明显）");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 反向用例：值域大时计数排序会输 ──");
        var wideData = Enumerable.Range(0, N).Select(_ => rnd.Next()).ToArray();       // 全 int 值域
        sw.Restart();
        var w1 = CountingSort(wideData, out var wideCounts);
        var tWide = sw.Elapsed.TotalMilliseconds;
        var s3 = (int[])wideData.Clone();
        sw.Restart();
        Array.Sort(s3);
        var tWideSort = sw.Elapsed.TotalMilliseconds;
        ShowCaptured(sb, $"  {N:N0} 个全值域随机数：");
        ShowCaptured(sb, $"    计数排序  {tWide,7:F1} ms（要开 {wideCounts.Length:N0} 个计数器，内存 ≈ {wideCounts.Length * 4L / 1024 / 1024:N0} MB）");
        ShowCaptured(sb, $"    Array.Sort{tWideSort,7:F1} ms");
        ShowCaptured(sb, $"    结果一致：{w1.SequenceEqual(s3)}");
        ShowCaptured(sb, "值域宽到 int 范围时，光初始化计数器数组就是 O(k)，k ≈ 2^32，完全不可行。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 从计数排序出发的三个变体 ──");
        var variants = new (string Name, string Idea, string When)[]
        {
            ("桶排序", "按范围分桶，桶内再排序", "数据均匀分布、值域大但可分区"),
            ("基数排序", "按位从低到高做多轮计数排序", "整数/定长字符串，值域大但位数少"),
            ("位图去重", "1 bit 表示一个值是否存在", "只关心「在不在」不关心顺序和次数"),
        };
        ShowCaptured(sb, string.Format("{0,-12}{1,-32}{2}", "变体", "核心思想", "适用前提"));
        foreach (var (n, i, w) in variants)
        ShowCaptured(sb, string.Format("{0,-12}{1,-32}{2}", n, i, w));

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 一句话总结 ──");
        ShowCaptured(sb, "比较排序的下界是 O(n log n)（信息论决定的）；");
        ShowCaptured(sb, "计数排序绕开比较，靠「值域可枚举」把下界降到 O(n)——");
        ShowCaptured(sb, "这不是推翻了下界，而是**换了一个前提**，下界本来就不适用于非比较排序。");
    }

    /// <summary>基础计数排序：值域 [0, max]。</summary>
        internal static int[] CountingSort(int[] input, out int[] counts)
        {
            var max = input.Length == 0 ? 0 : input.Max();
            counts = new int[max + 1];
            foreach (var x in input) counts[x]++;

            var result = new int[input.Length];
            var idx = 0;
            for (var v = 0; v <= max; v++)
                for (var c = 0; c < counts[v]; c++)
                    result[idx++] = v;
            return result;
        }

    /// <summary>带偏移的版本：适合值域集中但起点不为 0 的数据。</summary>
        internal static int[] CountingSortWithOffset(int[] input, out int min, out int max)
        {
            min = input.Min();
            max = input.Max();
            var counts = new int[max - min + 1];
            foreach (var x in input) counts[x - min]++;

            var result = new int[input.Length];
            var idx = 0;
            for (var v = 0; v < counts.Length; v++)
                for (var c = 0; c < counts[v]; c++)
                    result[idx++] = v + min;
            return result;
        }

    /// <summary>正确版：前缀和 + **从左往右**回填 —— 先处理的占靠前位置，稳定。</summary>
        internal static (int Key, string Tag)[] CountingSortStable((int Key, string Tag)[] input)
        {
            var max = input.Max(x => x.Key);
            var counts = new int[max + 1];
            foreach (var x in input) counts[x.Key]++;

            var start = new int[max + 1];
            var sum = 0;
            for (var v = 0; v <= max; v++)
            {
                start[v] = sum;
                sum += counts[v];
            }

            var result = new (int, string)[input.Length];
            for (var i = 0; i < input.Length; i++)
                result[start[input[i].Key]++] = input[i];
            return result;
        }

    /// <summary>错误示范：前缀和 + **从右往左**回填 —— 同值元素被倒序，不稳定。</summary>
        internal static (int Key, string Tag)[] CountingSortWrong((int Key, string Tag)[] input)
        {
            var max = input.Max(x => x.Key);
            var counts = new int[max + 1];
            foreach (var x in input) counts[x.Key]++;

            var start = new int[max + 1];
            var sum = 0;
            for (var v = 0; v <= max; v++)
            {
                start[v] = sum;
                sum += counts[v];
            }

            var result = new (int, string)[input.Length];
            for (var i = input.Length - 1; i >= 0; i--)      // ← 从右往左：靠后的先占靠前位置，顺序被倒过来
                result[start[input[i].Key]++] = input[i];
            return result;
        }
}
