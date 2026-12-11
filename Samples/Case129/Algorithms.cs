using System.Diagnostics;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 129 题 · 选择排序
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case129;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case129
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        ShowCaptured(sb, "── 1. 基本实现：每趟选出最小的放到前面 ──");
        int[] data = [64, 25, 12, 22, 11];
        ShowCaptured(sb, $"原始：[{string.Join(", ", data)}]");
        var arr = (int[])data.Clone();
        var trace = new List<string>();
        var (compares, swaps) = SelectionSortWithTrace(arr, trace);
        foreach (var t in trace)
        ShowCaptured(sb, $"  {t}");
        ShowCaptured(sb, $"排序后：[{string.Join(", ", arr)}]");
        ShowCaptured(sb, $"比较 {compares} 次，交换 {swaps} 次");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 核心性质：比较次数固定，交换次数极少 ──");
        foreach (var n in new[] { 5, 10, 100, 1000 })
        {
            var maxCompares = n * (n - 1) / 2;
            ShowCaptured(sb, $"  n = {n,4}：比较固定 {maxCompares,7:N0} 次，交换最多 {n - 1,3} 次（比例 {maxCompares / Math.Max(n - 1, 1),6:N0} : 1）");
        }
        ShowCaptured(sb, "无论数据是否已经有序，比较次数都一模一样——这是它相对冒泡/插入的最大劣势。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 交换次数实测：选择 vs 冒泡 ──");
        var rnd = new Random(7);
        var sample = Enumerable.Range(0, 200).Select(_ => rnd.Next(1000)).ToArray();
        var forSel = (int[])sample.Clone();
        var forBub = (int[])sample.Clone();
        var (_, selSwaps) = SelectionSortWithTrace(forSel, null);
        var bubSwaps = BubbleSwaps(forBub);
        ShowCaptured(sb, $"200 个随机数：");
        ShowCaptured(sb, $"  选择排序交换 {selSwaps,4} 次");
        ShowCaptured(sb, $"  冒泡排序交换 {bubSwaps,4} 次");
        ShowCaptured(sb, $"  结果一致：{forSel.SequenceEqual(forBub)}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 逆序数据：选择排序的「高光时刻」──");
        var reversed = Enumerable.Range(1, 100).Reverse().ToArray();
        var selRev = (int[])reversed.Clone();
        var bubRev = (int[])reversed.Clone();
        var (compSel, swapSel) = SelectionSortWithTrace(selRev, null);
        var swapBub = BubbleSwaps(bubRev);
        ShowCaptured(sb, $"100 个完全逆序的数：");
        ShowCaptured(sb, $"  选择：比较 {compSel,5} 次，交换 {swapSel,4} 次");
        ShowCaptured(sb, $"  冒泡：交换 {swapBub,4} 次（逆序是冒泡的最坏情况）");
        ShowCaptured(sb, $"  结果一致：{selRev.SequenceEqual(bubRev)}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 为什么交换少就有意义 ──");
        var why = new[]
        {
            "写入成本高的介质：flash/EEPROM 有擦写寿命，少写一次就多活一次",
            "大数据结构：交换两个 1KB 的对象要 memcpy 好几轮，比较只是读几个字段",
            "持久化结构：某些语言里「赋值」会触发写屏障/引用计数，代价远高于比较",
            "不可变数据：交换意味着重建对象，比较不需要",
        };
        foreach (var w in why)
        ShowCaptured(sb, $"  · {w}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 不稳定：这是它的硬伤 ──");
        var pairs = new (int Key, string Tag)[] { (2, "A"), (2, "B"), (1, "C") };
        ShowCaptured(sb, $"原始：{string.Join(" ", pairs.Select(p => $"{p.Key}{p.Tag}"))}");
        var unstable = SelectionSortUnstable(pairs);
        ShowCaptured(sb, $"选择排序后：{string.Join(" ", unstable.Select(p => $"{p.Key}{p.Tag}"))}");
        ShowCaptured(sb, "原因：把最小的 1C 换到最前面时，原来的 2A 被扔到了末尾——跨越了 2B。");
        ShowCaptured(sb, "（要稳定就得改成「插入」而不是「交换」，那就退化成插入排序了。）");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 性能实测 ──");
        const int N = 2_000;
        var big = Enumerable.Range(0, N).Select(_ => rnd.Next(10_000)).ToArray();
        var b1 = (int[])big.Clone();
        var sw = Stopwatch.StartNew();
        SelectionSortWithTrace(b1, null);
        var tSel = sw.Elapsed.TotalMilliseconds;
        var b2 = (int[])big.Clone();
        sw.Restart();
        Array.Sort(b2);
        var tSort = sw.Elapsed.TotalMilliseconds;
        ShowCaptured(sb, $"  {N:N0} 个随机数：选择排序 {tSel:F2} ms，Array.Sort {tSort:F3} ms");
        ShowCaptured(sb, $"  结果一致：{b1.SequenceEqual(b2)}");
        ShowCaptured(sb, "选择排序的交换虽少，但比较是 O(n²)，数据量大时依然不可用。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 三种 O(n²) 排序的取舍 ──");
        var cmp = new (string Algo, string Compares, string Swaps, string Stable, string Best)[]
        {
            ("冒泡", "最好 n-1，最坏 n²/2", "最多 n²/2", "稳定", "近乎有序的数据"),
            ("选择", "恒为 n²/2", "最多 n-1", "不稳定", "交换代价极高的场景"),
            ("插入", "最好 n-1，最坏 n²/2", "最多 n²/2（搬移）", "稳定", "小数组、近乎有序"),
        };
        ShowCaptured(sb, string.Format("{0,-8}{1,-26}{2,-18}{3,-8}{4}", "算法", "比较次数", "交换/搬移", "稳定性", "适用"));
        foreach (var (a, c, s, st, b) in cmp)
            ShowCaptured(sb, string.Format("{0,-8}{1,-26}{2,-18}{3,-8}{4}", a, c, s, st, b));
    }

    internal static (int Compares, int Swaps) SelectionSortWithTrace(int[] a, List<string>? trace)
        {
            var compares = 0;
            var swaps = 0;
            for (var i = 0; i < a.Length - 1; i++)
            {
                var minIdx = i;
                for (var j = i + 1; j < a.Length; j++)
                {
                    compares++;
                    if (a[j] < a[minIdx]) minIdx = j;
                }

                if (minIdx != i)
                {
                    (a[i], a[minIdx]) = (a[minIdx], a[i]);
                    swaps++;
                    trace?.Add($"第 {i + 1} 趟：最小值 {a[i]} 从下标 {minIdx} 换到 {i} → [{string.Join(", ", a)}]");
                }
                else
                {
                    trace?.Add($"第 {i + 1} 趟：最小值已在位置 {i}（{a[i]}），不交换 → [{string.Join(", ", a)}]");
                }
            }
            return (compares, swaps);
        }

    private static int BubbleSwaps(int[] a)
        {
            var swaps = 0;
            for (var i = 0; i < a.Length - 1; i++)
                for (var j = 0; j < a.Length - 1 - i; j++)
                    if (a[j] > a[j + 1])
                    {
                        (a[j], a[j + 1]) = (a[j + 1], a[j]);
                        swaps++;
                    }
            return swaps;
        }

    internal static (int Key, string Tag)[] SelectionSortUnstable((int Key, string Tag)[] input)
        {
            var a = ((int Key, string Tag)[])input.Clone();
            for (var i = 0; i < a.Length - 1; i++)
            {
                var min = i;
                for (var j = i + 1; j < a.Length; j++)
                    if (a[j].Key < a[min].Key) min = j;
                if (min != i) (a[i], a[min]) = (a[min], a[i]);   // 长距离交换破坏稳定性
            }
            return a;
        }
}
