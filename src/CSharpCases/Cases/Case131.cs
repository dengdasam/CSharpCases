using System.Diagnostics;

namespace CSharpCases.Cases;

/// <summary>
/// 131 归并排序：分治 + 临时数组复用。
/// 教学点：归并排序是唯一「最坏情况也是 O(n log n)」且**稳定**的比较排序，
/// 也是 .NET 里 <c>OrderBy</c>（LINQ 的稳定排序）的底层算法。
/// 两个实践要点：① 不要每次都 new 临时数组（在 n=1e6 时会产生上百万次分配）；
/// ② 小数组段切插入排序能显著提速——这两点正是 <c>Array.Sort</c> 内部的做法。
/// </summary>
public static class Case131
{
    public static string Number => "131";
    public static string Title => "归并排序";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        sb.AppendLine("── 1. 分治结构可视化 ──");
        int[] data = [38, 27, 43, 3, 9, 82, 10];
        sb.AppendLine($"原始：[{string.Join(", ", data)}]");
        var trace = new List<string>();
        var sorted = MergeSortWithTrace((int[])data.Clone(), trace);
        sb.AppendLine("分解 + 合并过程：");
        foreach (var t in trace.Take(24)) sb.AppendLine($"  {t}");
        sb.AppendLine($"排序后：[{string.Join(", ", sorted)}]");

        sb.AppendLine();
        sb.AppendLine("── 2. 合并过程：双指针 + 临时数组 ──");
        var left = new[] { 3, 9, 27 };
        var right = new[] { 10, 38, 43, 82 };
        sb.AppendLine($"左 [{string.Join(", ", left)}] + 右 [{string.Join(", ", right)}] → [{string.Join(", ", MergeTwo(left, right))}]");
        sb.AppendLine("合并的稳定性来自「相等时优先取左边」——这一句决定了一切：");
        sb.AppendLine("  if (left[i] <= right[j]) 取左  ✔ 稳定");
        sb.AppendLine("  if (left[i] <  right[j]) 取左  ✘ 不稳定（相等时会先取右）");

        sb.AppendLine();
        sb.AppendLine("── 3. 稳定性演示 ──");
        var pairs = new (int Key, string Tag)[] { (2, "A"), (1, "B"), (2, "C") };
        var stableSorted = MergeSortStable(pairs);
        sb.AppendLine($"原始：{string.Join(" ", pairs.Select(p => $"{p.Key}{p.Tag}"))}");
        sb.AppendLine($"排序后：{string.Join(" ", stableSorted.Select(p => $"{p.Key}{p.Tag}"))}");
        sb.AppendLine("两个 2：A 在 C 前面，排序后仍然 A 在前 → 稳定。");

        sb.AppendLine();
        sb.AppendLine("── 4. 临时数组复用：一个数值上就能看出来的差异 ──");
        const int N = 300_000;
        var rnd = new Random(3);
        var source = Enumerable.Range(0, N).Select(_ => rnd.Next(1_000_000)).ToArray();

        var a1 = (int[])source.Clone();
        var gcBefore = GC.GetTotalAllocatedBytes(precise: true);
        var sw = Stopwatch.StartNew();
        MergeSortAllocating(a1);
        var tAlloc = sw.Elapsed.TotalMilliseconds;
        var allocated = GC.GetTotalAllocatedBytes(precise: true) - gcBefore;

        var a2 = (int[])source.Clone();
        var gcBefore2 = GC.GetTotalAllocatedBytes(precise: true);
        sw.Restart();
        MergeSortReuseBuffer(a2);
        var tReuse = sw.Elapsed.TotalMilliseconds;
        var allocated2 = GC.GetTotalAllocatedBytes(precise: true) - gcBefore2;

        sb.AppendLine($"  每次 new 临时数组：{tAlloc,8:F1} ms，分配 {allocated / 1024.0 / 1024.0,7:F1} MB");
        sb.AppendLine($"  复用一块缓冲区：  {tReuse,8:F1} ms，分配 {allocated2 / 1024.0,7:F1} KB");
        sb.AppendLine($"  结果一致：{a1.SequenceEqual(a2)}");
        sb.AppendLine("差距主要不在 CPU，而在 GC——每次递归都分配会把 Gen0 塞满，触发大量回收。");

        sb.AppendLine();
        sb.AppendLine("── 5. 自底向上归并：不用递归，天然可并行 ──");
        var b1 = (int[])source.AsSpan(0, 20_000).ToArray();
        var b2 = (int[])b1.Clone();
        MergeSortReuseBuffer(b2);
        var bottomUp = BottomUpMergeSort((int[])b1.Clone());
        sb.AppendLine($"  递归版 vs 自底向上版结果一致：{b2.SequenceEqual(bottomUp)}（n = 20000）");
        sb.AppendLine("自底向上从长度 1 开始两两合并，没有递归开销，也更容易改成并行（每层可并行）。");

        sb.AppendLine();
        sb.AppendLine("── 6. 小数组切插入排序：Array.Sort 的实际做法 ──");
        var sw2 = Stopwatch.StartNew();
        MergeSortReuseBuffer((int[])source.Clone());
        var tPure = sw2.Elapsed.TotalMilliseconds;
        sw2.Restart();
        MergeSortWithInsertionThreshold((int[])source.Clone(), 16);
        var tWithInsert = sw2.Elapsed.TotalMilliseconds;
        sw2.Restart();
        var builtIn = (int[])source.Clone();
        Array.Sort(builtIn);
        var tBuiltIn = sw2.Elapsed.TotalMilliseconds;

        sb.AppendLine($"  纯归并          {tPure,8:F1} ms");
        sb.AppendLine($"  归并 + 插入阈值16 {tWithInsert,8:F1} ms");
        sb.AppendLine($"  Array.Sort      {tBuiltIn,8:F1} ms（内省排序，非归并）");
        sb.AppendLine("递归到 16 个元素时用插入排序收尾，省掉约 3/4 的递归调用和 merge 开销。");

        sb.AppendLine();
        sb.AppendLine("── 7. 与快排的取舍 ──");
        var cmp = new (string Dim, string Merge, string Quick)[]
        {
            ("最坏复杂度", "O(n log n)", "O(n²)（可用三数取中缓解）"),
            ("平均复杂度", "O(n log n)", "O(n log n)（常数更小）"),
            ("空间", "O(n) 额外数组", "O(log n) 递归栈"),
            ("稳定性", "稳定", "不稳定"),
            ("数据分布敏感度", "不敏感", "对有序/重复数据敏感"),
            ("缓存友好度", "合并时跨数组访问，较差", "原地分区，较好"),
            ("典型用途", "需要稳定 / 链表排序 / 外部排序", "通用最快 / Array.Sort"),
        };
        sb.AppendLine(string.Format("{0,-18}{1,-32}{2}", "维度", "归并排序", "快速排序"));
        foreach (var (d, m, q) in cmp) sb.AppendLine(string.Format("{0,-18}{1,-32}{2}", d, m, q));

        sb.AppendLine();
        sb.AppendLine("── 8. 归并的真正王牌：外部排序 ──");
        sb.AppendLine("数据大到放不进内存时，归并是唯一可行的思路：");
        sb.AppendLine("  ① 分块读入内存，排好后写回磁盘（得到若干有序 run）");
        sb.AppendLine("  ② 多路归并这些 run（用优先队列，见 Case133/183）");
        sb.AppendLine("  Unix 的 sort 命令、数据库的 external merge sort 都是这个套路。");

        return sb.ToString().TrimEnd();
    }

    internal static int[] MergeSortWithTrace(int[] a, List<string> trace, int depth = 0)
    {
        if (a.Length <= 1) return a;
        var mid = a.Length / 2;
        var left = MergeSortWithTrace(a[..mid], trace, depth + 1);
        var right = MergeSortWithTrace(a[mid..], trace, depth + 1);
        var merged = MergeTwo(left, right);
        if (trace.Count < 30)
            trace.Add($"{new string(' ', depth * 2)}合并 [{string.Join(",", left)}] + [{string.Join(",", right)}] → [{string.Join(",", merged)}]");
        return merged;
    }

    internal static int[] MergeTwo(int[] left, int[] right)
    {
        var result = new int[left.Length + right.Length];
        int i = 0, j = 0, k = 0;
        while (i < left.Length && j < right.Length)
            result[k++] = left[i] <= right[j] ? left[i++] : right[j++];   // <= 保证稳定
        while (i < left.Length) result[k++] = left[i++];
        while (j < right.Length) result[k++] = right[j++];
        return result;
    }

    internal static (int Key, string Tag)[] MergeSortStable((int Key, string Tag)[] a)
    {
        if (a.Length <= 1) return a;
        var mid = a.Length / 2;
        var left = MergeSortStable(a[..mid]);
        var right = MergeSortStable(a[mid..]);
        var result = new (int, string)[a.Length];
        int i = 0, j = 0, k = 0;
        while (i < left.Length && j < right.Length)
            result[k++] = left[i].Key <= right[j].Key ? left[i++] : right[j++];
        while (i < left.Length) result[k++] = left[i++];
        while (j < right.Length) result[k++] = right[j++];
        return result;
    }

    /// <summary>反面教材：每层都 new 新数组。</summary>
    internal static void MergeSortAllocating(int[] a)
    {
        if (a.Length <= 1) return;
        var mid = a.Length / 2;
        var left = a[..mid];
        var right = a[mid..];
        MergeSortAllocating(left);
        MergeSortAllocating(right);
        var merged = MergeTwo(left, right);
        Array.Copy(merged, a, a.Length);
    }

    /// <summary>正确做法：整块缓冲区反复使用。</summary>
    internal static void MergeSortReuseBuffer(int[] a)
    {
        var buffer = new int[a.Length];
        SortRange(a, buffer, 0, a.Length - 1);
    }

    private static void SortRange(int[] a, int[] buffer, int lo, int hi)
    {
        if (lo >= hi) return;
        var mid = lo + (hi - lo) / 2;
        SortRange(a, buffer, lo, mid);
        SortRange(a, buffer, mid + 1, hi);
        if (a[mid] <= a[mid + 1]) return;          // 已有序则跳过合并（重要优化）

        var i = lo;
        var j = mid + 1;
        var k = lo;
        while (i <= mid && j <= hi)
            buffer[k++] = a[i] <= a[j] ? a[i++] : a[j++];
        while (i <= mid) buffer[k++] = a[i++];
        while (j <= hi) buffer[k++] = a[j++];
        Array.Copy(buffer, lo, a, lo, hi - lo + 1);
    }

    internal static int[] BottomUpMergeSort(int[] a)
    {
        var n = a.Length;
        var buffer = new int[n];
        for (var width = 1; width < n; width *= 2)
            for (var lo = 0; lo < n - width; lo += width * 2)
            {
                var mid = lo + width - 1;
                var hi = Math.Min(lo + width * 2 - 1, n - 1);
                var i = lo;
                var j = mid + 1;
                var k = lo;
                while (i <= mid && j <= hi) buffer[k++] = a[i] <= a[j] ? a[i++] : a[j++];
                while (i <= mid) buffer[k++] = a[i++];
                while (j <= hi) buffer[k++] = a[j++];
                Array.Copy(buffer, lo, a, lo, hi - lo + 1);
            }
        return a;
    }

    internal static void MergeSortWithInsertionThreshold(int[] a, int threshold)
    {
        var buffer = new int[a.Length];
        SortRangeWithThreshold(a, buffer, 0, a.Length - 1, threshold);
    }

    private static void SortRangeWithThreshold(int[] a, int[] buffer, int lo, int hi, int threshold)
    {
        if (hi - lo + 1 <= threshold)
        {
            for (var i = lo + 1; i <= hi; i++)
            {
                var key = a[i];
                var j = i - 1;
                while (j >= lo && a[j] > key) { a[j + 1] = a[j]; j--; }
                a[j + 1] = key;
            }
            return;
        }

        var mid = lo + (hi - lo) / 2;
        SortRangeWithThreshold(a, buffer, lo, mid, threshold);
        SortRangeWithThreshold(a, buffer, mid + 1, hi, threshold);
        if (a[mid] <= a[mid + 1]) return;

        var p = lo;
        var q = mid + 1;
        var r = lo;
        while (p <= mid && q <= hi) buffer[r++] = a[p] <= a[q] ? a[p++] : a[q++];
        while (p <= mid) buffer[r++] = a[p++];
        while (q <= hi) buffer[r++] = a[q++];
        Array.Copy(buffer, lo, a, lo, hi - lo + 1);
    }
}
