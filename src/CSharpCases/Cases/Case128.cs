using System.Diagnostics;

namespace CSharpCases.Cases;

/// <summary>
/// 128 冒泡排序：优化版（提前退出）+ 稳定性说明。
/// 教学点：冒泡是唯一一个「优化后能到 O(n)」的 O(n²) 排序——
/// 因为它的每轮扫描本身就带「是否已经有序」的信息。这个性质在真实数据里非常有用：
/// 近乎有序的输入（比如只追加了几条的日志）用优化冒泡比快排还快。
/// </summary>
public static class Case128
{
    public static string Number => "128";
    public static string Title => "冒泡排序";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        sb.AppendLine("── 1. 最朴素的冒泡 ──");
        int[] data = [5, 2, 9, 1, 5, 6];
        sb.AppendLine($"原始：[{string.Join(", ", data)}]");
        var naive = (int[])data.Clone();
        var naiveSwaps = BubbleNaive(naive);
        sb.AppendLine($"排序后：[{string.Join(", ", naive)}]，比较 {CountNaive(data)} 次，交换 {naiveSwaps} 次");

        sb.AppendLine();
        sb.AppendLine("── 2. 优化 1：已有序时提前退出 ──");
        var opt = (int[])data.Clone();
        var optSwaps = BubbleOptimized(opt);
        sb.AppendLine($"排序后：[{string.Join(", ", opt)}]，交换 {optSwaps} 次");

        var sorted = new[] { 1, 2, 3, 4, 5, 6 };
        var bestCase = (int[])sorted.Clone();
        var bestSwaps = BubbleOptimized(bestCase);
        sb.AppendLine($"对已经有序的数组 [{string.Join(", ", sorted)}] → 只交换 {bestSwaps} 次，一趟就返回（O(n)）");
        sb.AppendLine("这是冒泡最独特的性质：**优化后最好情况是 O(n)**（插入排序也有，但冒泡的代码最直白）。");

        sb.AppendLine();
        sb.AppendLine("── 3. 优化 2：记录最后一次交换位置 ──");
        var mixed = new[] { 1, 2, 3, 4, 5, 0 };
        var lastSwap = (int[])mixed.Clone();
        var (passes, swaps2) = BubbleWithLastSwap(lastSwap);
        sb.AppendLine($"对 [{string.Join(", ", mixed)}]（只有一个 0 需要挪到最前）");
        sb.AppendLine($"  → {passes} 趟完成，交换 {swaps2} 次");
        sb.AppendLine("记录「最后一次交换的位置」后，后面的元素已经是最大的几个，下一趟不用再扫——");
        sb.AppendLine("这个优化对「前面乱、后面有序」的数据特别有效。");

        sb.AppendLine();
        sb.AppendLine("── 4. 稳定性：相等元素不交换 ──");
        var pairs = new (int Key, string Tag)[] { (3, "A"), (1, "B"), (3, "C"), (2, "D") };
        var before = string.Join(" ", pairs.Select(p => $"{p.Key}{p.Tag}"));
        var stable = BubbleStable(pairs);
        sb.AppendLine($"原始：{before}");
        sb.AppendLine($"排序后：{string.Join(" ", stable.Select(p => $"{p.Key}{p.Tag}"))}");
        sb.AppendLine("注意两个 3：A 在 C 前面，排序后仍然是 A 在前——这就是稳定。");
        sb.AppendLine("条件必须写 `>` 而不是 `>=`：写 `>=` 会把相等元素也交换，稳定性就丢了。");

        sb.AppendLine();
        sb.AppendLine("── 5. 为什么现实中不用冒泡 ──");
        const int N = 3_000;
        var rnd = new Random(42);
        var origin = Enumerable.Range(0, N).Select(_ => rnd.Next(10_000)).ToArray();

        var a1 = (int[])origin.Clone();
        var sw = Stopwatch.StartNew();
        BubbleOptimized(a1);
        var tBubble = sw.Elapsed.TotalMilliseconds;

        var a2 = (int[])origin.Clone();
        sw.Restart();
        Array.Sort(a2);
        var tBuiltIn = sw.Elapsed.TotalMilliseconds;

        var a3 = (int[])origin.Clone();
        sw.Restart();
        InsertionSort(a3);
        var tInsert = sw.Elapsed.TotalMilliseconds;

        sb.AppendLine($"随机 {N:N0} 个元素：");
        sb.AppendLine($"  优化冒泡        {tBubble,8:F2} ms");
        sb.AppendLine($"  插入排序        {tInsert,8:F2} ms");
        sb.AppendLine($"  Array.Sort      {tBuiltIn,8:F2} ms（内省排序：快排 + 堆排 + 插入排序混合）");
        sb.AppendLine($"  结果一致：{a1.SequenceEqual(a2) && a2.SequenceEqual(a3)}");
        sb.AppendLine("冒泡的交换次数是 O(n²) 级别，每次交换要写两次内存；插入排序是「搬移」——一个元素先存起来，再把大的一段整体后移，最后只写一次，常数小得多。");

        sb.AppendLine();
        sb.AppendLine("── 6. 冒泡的正确教学价值 ──");
        var values = new[]
        {
            "它是「循环不变量」最好的入门例子：每趟结束，末尾就多一个确定的元素",
            "它直观展示「比较 + 交换」这对基本操作——所有排序都是这两件事的不同组织方式",
            "它的优化路径（提前退出、记录位置）展示了「如何从暴力走向自适应」",
            "它的稳定性由比较符号决定，是理解「>= 还是 >」影响的最好素材",
        };
        foreach (var v in values) sb.AppendLine($"  · {v}");

        sb.AppendLine();
        sb.AppendLine("── 7. 什么时候它真的够用 ──");
        sb.AppendLine("  · n < 20 的小数组：常数因子低，代码短，不引入依赖");
        sb.AppendLine("  · 近乎有序（只差几个元素）：优化版接近 O(n)，比快排稳");
        sb.AppendLine("  · 教学/面试：被要求「手写一个排序」时最不容易写错的");

        return sb.ToString().TrimEnd();
    }

    private static int CountNaive(int[] src) => src.Length * (src.Length - 1) / 2;

    /// <summary>朴素版：固定 n-1 趟，每趟扫到底。</summary>
    internal static int BubbleNaive(int[] a)
    {
        var swaps = 0;
        for (var i = 0; i < a.Length - 1; i++)
            for (var j = 0; j < a.Length - 1 - i; j++)
            {
                if (a[j] <= a[j + 1]) continue;
                (a[j], a[j + 1]) = (a[j + 1], a[j]);
                swaps++;
            }
        return swaps;
    }

    /// <summary>优化版：一趟内没发生交换就说明已有序。</summary>
    internal static int BubbleOptimized(int[] a)
    {
        var swaps = 0;
        var n = a.Length;
        while (n > 1)
        {
            var swapped = false;
            for (var j = 0; j < n - 1; j++)
            {
                if (a[j] <= a[j + 1]) continue;
                (a[j], a[j + 1]) = (a[j + 1], a[j]);
                swapped = true;
                swaps++;
            }
            if (!swapped) break;       // 提前退出：最好情况 O(n)
            n--;
        }
        return swaps;
    }

    /// <summary>优化版 2：记最后一次交换位置，缩短下一趟的边界。</summary>
    internal static (int Passes, int Swaps) BubbleWithLastSwap(int[] a)
    {
        var n = a.Length;
        var passes = 0;
        var swaps = 0;
        while (n > 1)
        {
            var last = 0;
            for (var j = 0; j < n - 1; j++)
            {
                if (a[j] <= a[j + 1]) continue;
                (a[j], a[j + 1]) = (a[j + 1], a[j]);
                last = j + 1;
                swaps++;
            }
            passes++;
            if (last == 0) break;
            n = last;
        }
        return (passes, swaps);
    }

    /// <summary>稳定版：只在严格大于时才交换。</summary>
    internal static (int Key, string Tag)[] BubbleStable((int Key, string Tag)[] input)
    {
        var a = ((int Key, string Tag)[])input.Clone();
        for (var i = 0; i < a.Length - 1; i++)
            for (var j = 0; j < a.Length - 1 - i; j++)
                if (a[j].Key > a[j + 1].Key)          // 严格大于才换 → 稳定
                    (a[j], a[j + 1]) = (a[j + 1], a[j]);
        return a;
    }

    private static void InsertionSort(int[] a)
    {
        for (var i = 1; i < a.Length; i++)
        {
            var key = a[i];
            var j = i - 1;
            while (j >= 0 && a[j] > key)
            {
                a[j + 1] = a[j];
                j--;
            }
            a[j + 1] = key;
        }
    }
}
