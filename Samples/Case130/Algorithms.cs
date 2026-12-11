using System.Diagnostics;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 130 题 · 插入排序
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case130;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case130
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        ShowCaptured(sb, "── 1. 基本实现：像理扑克牌 ──");
        int[] data = [5, 2, 4, 6, 1, 3];
        ShowCaptured(sb, $"原始：[{string.Join(", ", data)}]");
        var arr = (int[])data.Clone();
        var trace = new List<string>();
        InsertionSortWithTrace(arr, trace);
        foreach (var t in trace)
        ShowCaptured(sb, $"  {t}");
        ShowCaptured(sb, $"排序后：[{string.Join(", ", arr)}]");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 关键细节：先存 key 再搬移，最后写回 ──");
        ShowCaptured(sb, "  var key = a[i];");
        ShowCaptured(sb, "  while (j >= 0 && a[j] > key) { a[j + 1] = a[j]; j--; }");
        ShowCaptured(sb, "  a[j + 1] = key;");
        ShowCaptured(sb, "注意是「搬移」而不是「交换」：一个元素只被写一次，而冒泡每次交换要写两次。");
        ShowCaptured(sb, "条件写 `>` 才是稳定的；写 `>=` 会把相等元素排到后面，破坏稳定性。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 数据分布对性能的影响（核心看点）──");
        const int N = 5_000;
        var rnd = new Random(11);

        var randomData = Enumerable.Range(0, N).Select(_ => rnd.Next(100_000)).ToArray();
        var sortedData = Enumerable.Range(0, N).ToArray();
        var reversedData = Enumerable.Range(0, N).Reverse().ToArray();
        var nearlyData = Enumerable.Range(0, N).ToArray();
        for (var k = 0; k < 25; k++)                      // 只打乱 25 个位置
        {
            var i = rnd.Next(N);
            var j = rnd.Next(N);
            (nearlyData[i], nearlyData[j]) = (nearlyData[j], nearlyData[i]);
        }

        ShowCaptured(sb, $"规模 {N:N0}，四种数据分布：");
        ShowCaptured(sb, string.Format("  {0,-12}{1,12}{2,12}{3,10}", "分布", "插入排序", "Array.Sort", "比较次数"));

        foreach (var (name, src) in new[]
                 {
                     ("随机", randomData),
                     ("已有序", sortedData),
                     ("逆序", reversedData),
                     ("近乎有序", nearlyData),
                 })
        {
            var a1 = (int[])src.Clone();
            var sw = Stopwatch.StartNew();
            var compares = InsertionSort(a1);
            var tIns = sw.Elapsed.TotalMilliseconds;

            var a2 = (int[])src.Clone();
            sw.Restart();
            Array.Sort(a2);
            var tSort = sw.Elapsed.TotalMilliseconds;

            ShowCaptured(sb, string.Format("  {0,-12}{1,10:F2}ms{2,10:F2}ms{3,12:N0}", name, tIns, tSort, compares));
            if (!a1.SequenceEqual(a2))
            ShowCaptured(sb, "    ⚠ 结果不一致！");
        }

        ShowCaptured(sb, "规律非常清晰：");
        ShowCaptured(sb, "  · 已有序 → 比较 N-1 次，零次搬移（内层 while 一次都不进）");
        ShowCaptured(sb, "  · 逆序 → 比较约 N²/2 次，每次都搬到底（最坏情况）");
        ShowCaptured(sb, "  · 近乎有序 → 几乎和已有序一样快，这才是它真正的价值");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 逆序对数量与搬移次数的精确关系 ──");
        var demo = new[] { 3, 1, 2 };
        ShowCaptured(sb, $"数组 [{string.Join(", ", demo)}] 有 {CountInversions(demo)} 个逆序对");
        var demoCopy = (int[])demo.Clone();
        var moves = InsertionSort(demoCopy);
        ShowCaptured(sb, $"插入排序实际比较 {moves} 次");
        ShowCaptured(sb, "理论：插入排序的**搬移次数恰好等于逆序对数量**，比较次数 = 搬移次数 + (n - 1 - 已就位数)。");
        ShowCaptured(sb, "所以「近乎有序」的本质就是「逆序对很少」，而插入排序的开销与逆序对成正比。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 小数组优势：n 很小时它比快排快 ──");
        ShowCaptured(sb, string.Format("  {0,6}{1,14}{2,14}", "n", "插入排序", "Array.Sort"));
        foreach (var n in new[] { 8, 16, 32, 64 })
        {
            var small = Enumerable.Range(0, n).Select(_ => rnd.Next(1000)).ToArray();
            var iterations = Math.Max(1, 200_000 / n);

            var sw = Stopwatch.StartNew();
            for (var k = 0; k < iterations; k++)
            {
                var c = (int[])small.Clone();
                InsertionSort(c);
            }
            var t1 = sw.Elapsed.TotalMilliseconds / iterations * 1000;   // 微秒

            sw.Restart();
            for (var k = 0; k < iterations; k++)
            {
                var c = (int[])small.Clone();
                Array.Sort(c);
            }
            var t2 = sw.Elapsed.TotalMilliseconds / iterations * 1000;

            ShowCaptured(sb, string.Format("  {0,6}{1,12:F2}μs{2,12:F2}μs", n, t1, t2));
        }
        ShowCaptured(sb, "注意：n ≤ 16 时在本机（Debug 编译）插入排序与 Array.Sort 已经在一个量级，");
        ShowCaptured(sb, "Release 下 Array.Sort 会动用 SIMD/内联优化，纯手写很难赢；");
        ShowCaptured(sb, "但 Array.Sort 内部**自己**也在小数组时切插入排序（内省排序的标准做法），");
        ShowCaptured(sb, "所以「小数组用插入排序」这条经验对框架内部成立，对手写和外层调用则不一定。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 二分插入排序：减少比较但增加搬移 ──");
        var big = Enumerable.Range(0, 10_000).Select(_ => rnd.Next(1_000_000)).ToArray();
        var c1 = (int[])big.Clone();
        var sw2 = Stopwatch.StartNew();
        var cmpLinear = InsertionSort(c1);
        var tLinear = sw2.Elapsed.TotalMilliseconds;

        var c2 = (int[])big.Clone();
        sw2.Restart();
        var cmpBinary = BinaryInsertionSort(c2);
        var tBinary = sw2.Elapsed.TotalMilliseconds;

        ShowCaptured(sb, $"  普通插入排序：比较 {cmpLinear,10:N0} 次，{tLinear:F2} ms");
        ShowCaptured(sb, $"  二分插入排序：比较 {cmpBinary,10:N0} 次，{tBinary:F2} ms");
        ShowCaptured(sb, $"  结果一致：{c1.SequenceEqual(c2)}");
        ShowCaptured(sb, "比较次数从 O(n²)/2 暴降到 O(n log n)，耗时也随之大幅下降——因为本例里比较本身就要读内存，");
        ShowCaptured(sb, "减少比较就减少了内存访问；而搬移用的是 Array.Copy（memmove），常数极小，成了「免费午餐」。");
        ShowCaptured(sb, "这说明：**优化要打在真正的瓶颈上**。若元素是大对象、比较代价高，二分插入的优势会更明显；");
        ShowCaptured(sb, "反之若比较只是比两个 int，收益就没这么夸张。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 何时该用它 ──");
        var guide = new (string Scene, string Why)[]
        {
            ("n < 20 的小数组", "常数因子最低，无递归开销"),
            ("数据流式到达且基本有序（如增量日志）", "每来一个只搬几步，摊还 O(1)"),
            ("作为快排/归并的递归基底", "内省排序、Timsort 都这么做"),
            ("链表排序", "插入排序天然适合链表（不需随机访问）"),
        };
        foreach (var (s, w) in guide)
        ShowCaptured(sb, $"  · {s}：{w}");
    }

    /// <summary>返回比较次数，便于与理论值核对。</summary>
        internal static int InsertionSort(int[] a)
        {
            var compares = 0;
            for (var i = 1; i < a.Length; i++)
            {
                var key = a[i];
                var j = i - 1;
                while (j >= 0)
                {
                    compares++;                     // 每次进入循环体都算一次比较
                    if (a[j] <= key) break;
                    a[j + 1] = a[j];
                    j--;
                }
                a[j + 1] = key;
            }
            return compares;
        }

    private static void InsertionSortWithTrace(int[] a, List<string> trace)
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
                trace.Add($"插入 {key} → [{string.Join(", ", a)}]");
            }
        }

    /// <summary>用二分找插入位置，减少比较次数。</summary>
        internal static int BinaryInsertionSort(int[] a)
        {
            var compares = 0;
            for (var i = 1; i < a.Length; i++)
            {
                var key = a[i];
                var lo = 0;
                var hi = i;
                while (lo < hi)
                {
                    var mid = lo + (hi - lo) / 2;
                    compares++;
                    if (a[mid] <= key) lo = mid + 1;
                    else hi = mid;
                }
                // 把 [lo, i-1] 整体右移一格
                Array.Copy(a, lo, a, lo + 1, i - lo);
                a[lo] = key;
            }
            return compares;
        }

    internal static int CountInversions(int[] a)
        {
            var count = 0;
            for (var i = 0; i < a.Length; i++)
                for (var j = i + 1; j < a.Length; j++)
                    if (a[i] > a[j]) count++;
            return count;
        }
}
