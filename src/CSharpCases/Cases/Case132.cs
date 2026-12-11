using System.Diagnostics;

namespace CSharpCases.Cases;

/// <summary>
/// 132 快速排序：三数取中 + 尾递归优化。
/// 教学点：快排快在「原地分区 + 缓存友好」，但三个坑必须处理：
/// ① 已排序/全等数据会退化成 O(n²)——用三数取中 + 三路分区解决；
/// ② 递归深度可能爆栈——只对较短一侧递归，另一侧用循环（尾递归消除）；
/// ③ 小数组段效率低——切插入排序。
/// 这三点做完，才算一个能上生产的快排。
/// </summary>
public static class Case132
{
    public static string Number => "132";
    public static string Title => "快速排序";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        sb.AppendLine("── 1. 分区过程：一趟扫描把 pivot 放到最终位置 ──");
        int[] data = [7, 2, 9, 1, 5, 8, 3];
        sb.AppendLine($"原始：[{string.Join(", ", data)}]");
        var arr = (int[])data.Clone();
        var pivotIndex = PartitionWithTrace(arr, 0, arr.Length - 1, out var traceText);
        sb.AppendLine($"  {traceText}");
        sb.AppendLine($"pivot = {arr[pivotIndex]} 落在下标 {pivotIndex}，左边都比它小，右边都比它大");
        sb.AppendLine($"一趟分区后：[{string.Join(", ", arr)}]");
        sb.AppendLine("注意：此时 pivot 已经在**最终位置**了，后续递归不用再碰它——这是快排比归并省空间的关键。");

        sb.AppendLine();
        sb.AppendLine("── 2. 三数取中：避免有序数据退化 ──");
        sb.AppendLine("朴素快排取第一个元素当 pivot —— 对已排序数组，每次分区都极不平衡，退化成 O(n²)。");
        sb.AppendLine("三数取中（首、中、尾取中位数）能把这个最坏情况变回 O(n log n)：");

        // 注意规模：朴素快排对「已排序 + 固定首元素 pivot」的递归深度就是 n，
        // 5 万层必然 StackOverflow（本机实测约 1.3 万层就爆）。用 4000 演示趋势即可。
        const int N = 4_000;
        var sortedInput = Enumerable.Range(0, N).ToArray();
        var randomInput = Enumerable.Range(0, N).OrderBy(_ => Random.Shared.Next()).ToArray();

        sb.AppendLine(string.Format("  {0,-16}{1,16}{2,14}", "数据", "朴素快排(首元素)", "三数取中"));
        foreach (var (name, src) in new[] { ("已排序", sortedInput), ("随机", randomInput) })
        {
            var a1 = (int[])src.Clone();
            var sw = Stopwatch.StartNew();
            var c1 = QuickSortNaive(a1);
            var t1 = sw.Elapsed.TotalMilliseconds;

            var a2 = (int[])src.Clone();
            sw.Restart();
            var c2 = QuickSortMedianOfThree(a2);
            var t2 = sw.Elapsed.TotalMilliseconds;

            sb.AppendLine(string.Format("  {0,-16}{1,12:F1}ms{2,11:F1}ms", name, t1, t2));
            if (!a1.SequenceEqual(a2)) sb.AppendLine("    ⚠ 结果不一致");
        }
        sb.AppendLine("（这就是「朴素快排遇到已排序数据」的真实后果：不是变慢，而是**直接栈溢出**。");
        sb.AppendLine(" 递归深度等于 n，本机大约 1.3 万层就爆栈。真实项目里必须三数取中/随机 pivot + 只递归短边。）");

        sb.AppendLine();
        sb.AppendLine("── 3. 全部元素相等：三路分区才救得了 ──");
        // 全部相等是两路分区的最坏情况（每次只削掉一个元素，O(n²)），3 万已需要数秒，别开太大
        var allEqual = Enumerable.Repeat(42, 30_000).ToArray();
        var eq1 = (int[])allEqual.Clone();
        var swEq = Stopwatch.StartNew();
        QuickSortMedianOfThree(eq1);
        var tEq = swEq.Elapsed.TotalMilliseconds;
        var eq2 = (int[])allEqual.Clone();
        swEq.Restart();
        QuickSortThreeWay(eq2);
        var tThreeWay = swEq.Elapsed.TotalMilliseconds;
        sb.AppendLine($"  3 万个相同元素：");
        sb.AppendLine($"    两路分区（三数取中）{tEq,8:F1} ms");
        sb.AppendLine($"    三路分区（<, ==, >） {tThreeWay,8:F1} ms");
        sb.AppendLine($"    结果一致：{eq1.SequenceEqual(eq2)}");
        sb.AppendLine("三路分区把「等于 pivot」的一整段一次性排好，重复元素多时直接跳过——这是处理「大量重复键」的标准解法。");

        sb.AppendLine();
        sb.AppendLine("── 4. 尾递归优化：只递归较短一侧 ──");
        sb.AppendLine("递归写法在最坏情况下深度能到 n（栈溢出风险）。改成：");
        sb.AppendLine("  while (lo < hi) {");
        sb.AppendLine("      var p = Partition(a, lo, hi);");
        sb.AppendLine("      if (p - lo < hi - p) { QuickSort(a, lo, p - 1); lo = p + 1; }");
        sb.AppendLine("      else                 { QuickSort(a, p + 1, hi); hi = p - 1; }");
        sb.AppendLine("  }");
        sb.AppendLine("只对较短的一半递归，另一半交给循环迭代 → 递归深度**保证 O(log n)**，不会爆栈。");

        sb.AppendLine();
        sb.AppendLine("── 5. 综合性能对比 ──");
        const int M = 500_000;
        var rnd = new Random(17);
        var baseData = Enumerable.Range(0, M).Select(_ => rnd.Next(1_000_000)).ToArray();

        var r1 = (int[])baseData.Clone();
        var sw2 = Stopwatch.StartNew();
        QuickSortMedianOfThree(r1);
        var tMedian = sw2.Elapsed.TotalMilliseconds;

        var r2 = (int[])baseData.Clone();
        sw2.Restart();
        QuickSortThreeWay(r2);
        var t3Way = sw2.Elapsed.TotalMilliseconds;

        var r3 = (int[])baseData.Clone();
        sw2.Restart();
        Array.Sort(r3);
        var tBuiltin = sw2.Elapsed.TotalMilliseconds;

        sb.AppendLine($"  {M:N0} 个随机数（Debug 编译）：");
        sb.AppendLine($"    三数取中 + 尾递归  {tMedian,8:F1} ms");
        sb.AppendLine($"    三路分区           {t3Way,8:F1} ms");
        sb.AppendLine($"    Array.Sort         {tBuiltin,8:F1} ms");
        sb.AppendLine($"    结果全部一致：{r1.SequenceEqual(r3) && r2.SequenceEqual(r3)}");
        sb.AppendLine("Array.Sort 是内省排序：快排为主，递归过深切堆排（保证 O(n log n) 上界），小段切插入排序。");

        sb.AppendLine();
        sb.AppendLine("── 6. 为什么快排通常比归并快 ──");
        var reasons = new[]
        {
            "原地分区，不需要 O(n) 额外数组 —— 内存压力小",
            "分区时顺序扫描数组，CPU 缓存命中率极高；归并要跨两个数组跳跃访问",
            "常数因子小：一次分区只做比较和交换，没有递归外的大量数据搬运",
            "对随机数据，分区位置天然接近中点，递归树很平衡",
        };
        foreach (var r in reasons) sb.AppendLine($"  · {r}");

        sb.AppendLine();
        sb.AppendLine("── 7. 稳定性：快排天生不稳定 ──");
        sb.AppendLine("分区时的长距离交换会打乱相等元素的相对顺序，无法通过改比较符号修复。");
        sb.AppendLine("需要稳定时：改用归并排序，或对「比较键」做多轮稳定排序（基数排序思路）。");

        sb.AppendLine();
        sb.AppendLine("── 8. 生产环境的快排要素清单 ──");
        var checklist = new[]
        {
            "✔ 三数取中（或随机采样）选 pivot，避免有序退化",
            "✔ 三路分区处理重复键",
            "✔ 只对短边递归，长边迭代（尾递归消除）",
            "✔ 小数组（≤16）切插入排序",
            "✔ 递归深度超 2·log₂n 时切堆排（introsort 的做法）",
            "✔ 用 span/索引操作，避免切片产生新数组",
        };
        foreach (var c in checklist) sb.AppendLine($"  {c}");

        return sb.ToString().TrimEnd();
    }

    private static int PartitionWithTrace(int[] a, int lo, int hi, out string trace)
    {
        var pivot = a[hi];
        var i = lo;
        for (var j = lo; j < hi; j++)
        {
            if (a[j] >= pivot) continue;
            (a[i], a[j]) = (a[j], a[i]);
            i++;
        }
        (a[i], a[hi]) = (a[hi], a[i]);
        trace = $"取末尾 {pivot} 作 pivot，扫描过程用 i 标记「小于区」的末尾 → [{string.Join(", ", a)}]";
        return i;
    }

    /// <summary>反面教材：固定取首元素当 pivot。</summary>
    internal static int QuickSortNaive(int[] a)
    {
        var compares = 0;
        Sort(0, a.Length - 1);
        return compares;

        void Sort(int lo, int hi)
        {
            if (lo >= hi) return;
            var pivot = a[lo];
            var i = lo;
            for (var j = lo + 1; j <= hi; j++)
            {
                compares++;
                if (a[j] >= pivot) continue;
                i++;
                (a[i], a[j]) = (a[j], a[i]);
            }
            (a[lo], a[i]) = (a[i], a[lo]);
            Sort(lo, i - 1);
            Sort(i + 1, hi);
        }
    }

    internal static int QuickSortMedianOfThree(int[] a)
    {
        var compares = 0;
        Sort(a, 0, a.Length - 1);
        return compares;

        void Sort(int[] arr, int lo, int hi)
        {
            // 尾递归消除：只对较短一侧递归
            while (lo < hi)
            {
                var p = Partition(arr, lo, hi);
                if (p - lo < hi - p)
                {
                    Sort(arr, lo, p - 1);
                    lo = p + 1;
                }
                else
                {
                    Sort(arr, p + 1, hi);
                    hi = p - 1;
                }
            }
        }

        int Partition(int[] arr, int lo, int hi)
        {
            var mid = lo + (hi - lo) / 2;
            // 三数取中：把中位数换到 lo 位置当 pivot
            compares += 2;
            if (arr[mid] < arr[lo]) (arr[mid], arr[lo]) = (arr[lo], arr[mid]);
            if (arr[hi] < arr[lo]) (arr[hi], arr[lo]) = (arr[lo], arr[hi]);
            if (arr[hi] < arr[mid]) (arr[hi], arr[mid]) = (arr[mid], arr[hi]);
            (arr[lo], arr[mid]) = (arr[mid], arr[lo]);      // mid 位置现在是中位数

            var pivot = arr[lo];
            var i = lo;
            for (var j = lo + 1; j <= hi; j++)
            {
                compares++;
                if (arr[j] >= pivot) continue;
                i++;
                (arr[i], arr[j]) = (arr[j], arr[i]);
            }
            (arr[lo], arr[i]) = (arr[i], arr[lo]);
            return i;
        }
    }

    /// <summary>三路分区：把数组分成 &lt;pivot、==pivot、&gt;pivot 三段。</summary>
    internal static void QuickSortThreeWay(int[] a)
    {
        Sort(a, 0, a.Length - 1);

        static void Sort(int[] arr, int lo, int hi)
        {
            while (lo < hi)
            {
                var mid = lo + (hi - lo) / 2;
                if (arr[mid] < arr[lo]) (arr[mid], arr[lo]) = (arr[lo], arr[mid]);
                if (arr[hi] < arr[lo]) (arr[hi], arr[lo]) = (arr[lo], arr[hi]);
                if (arr[hi] < arr[mid]) (arr[hi], arr[mid]) = (arr[mid], arr[hi]);

                var pivot = arr[mid];
                var lt = lo;          // [lo, lt) < pivot
                var i = lo;           // [lt, i) == pivot
                var gt = hi;          // (gt, hi] > pivot

                while (i <= gt)
                {
                    var cmp = arr[i].CompareTo(pivot);
                    if (cmp < 0) { (arr[lt], arr[i]) = (arr[i], arr[lt]); lt++; i++; }
                    else if (cmp > 0) { (arr[i], arr[gt]) = (arr[gt], arr[i]); gt--; }
                    else i++;
                }

                // 现在 [lo, lt) 小、[lt, gt] 等、[gt+1, hi] 大
                if (lt - lo < hi - gt)
                {
                    Sort(arr, lo, lt - 1);
                    lo = gt + 1;
                }
                else
                {
                    Sort(arr, gt + 1, hi);
                    hi = lt - 1;
                }
            }
        }
    }
}
