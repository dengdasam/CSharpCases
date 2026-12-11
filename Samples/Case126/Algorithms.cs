using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 126 题 · 二分查找
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case126;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case126
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();
        int[] data = [1, 3, 5, 7, 9, 11, 13, 15, 17, 19];

        ShowCaptured(sb, $"有序数组：[{string.Join(", ", data)}]");
        ShowCaptured(sb);
        ShowCaptured(sb, "查找值   手写结果   Array.BinarySearch   Span 版");
        foreach (var target in new[] { 1, 5, 11, 19, 0, 4, 20 })
        {
            var manual = BinarySearch(data, target);
            var builtIn = Array.BinarySearch(data, target);
            var span = data.AsSpan().BinarySearch(target);
            ShowCaptured(sb, $"{target,6}   {manual,8}   {builtIn,17}   {span,7}");
        }
        ShowCaptured(sb, "找不到时返回负数：手写版统一返回 -1；");
        ShowCaptured(sb, "Array.BinarySearch 返回 ~(应插入位置)——这个设计让调用方可以顺便得到「该插在哪」。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 1. 标准写法：闭区间 [lo, hi] ──");
        ShowCaptured(sb, "  while (lo <= hi) { mid = lo + (hi - lo) / 2; ... }");
        ShowCaptured(sb, $"  查找 11 → 下标 {BinarySearch(data, 11)}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 常见错误：mid 溢出 ──");
        ShowCaptured(sb, "  mid = (lo + hi) / 2      // lo、hi 都接近 int.MaxValue 时溢出成负数 → IndexOutOfRange");
        ShowCaptured(sb, "  mid = lo + (hi - lo) / 2 // 正确，差值永远不溢出");
        var lo = 1_500_000_000;
        var hi = 1_900_000_000;
        var wrong = unchecked((lo + hi) / 2);          // 1.5e9 + 1.9e9 = 3.4e9 > int.MaxValue，溢出成负
        var right = lo + (hi - lo) / 2;                 // 差值 4e8，安全
        ShowCaptured(sb, $"  lo = {lo:N0}, hi = {hi:N0}");
        ShowCaptured(sb, $"  (lo + hi) / 2          → {wrong}（负数！因为 {lo:N0}+{hi:N0} 超出 int 上限）");
        ShowCaptured(sb, $"  lo + (hi - lo) / 2     → {right:N0}（正确）");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 循环不变量：这道题的核心 ──");
        ShowCaptured(sb, "闭区间版本 [lo, hi] 的不变量是「目标如果存在，一定在 [lo, hi] 内」。");
        ShowCaptured(sb, "  · 命中 → 立即返回");
        ShowCaptured(sb, "  · data[mid] < target → 目标在右半边，lo = mid + 1（注意 +1，因为 mid 已排除）");
        ShowCaptured(sb, "  · data[mid] > target → 目标在左半边，hi = mid - 1");
        ShowCaptured(sb, "  · lo > hi 时区间为空 → 不存在");
        ShowCaptured(sb, "写错成 lo = mid 或 hi = mid，区间可能不再收缩，直接死循环——这是二分最常见的两个 bug。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 查找次数与 log₂ 的关系 ──");
        foreach (var n in new[] { 10, 1_000, 1_000_000, 1_000_000_000 })
            ShowCaptured(sb, $"  规模 {n,15:N0} → 最多 {Math.Ceiling(Math.Log2(n + 1)),2:F0} 次比较");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 实际测量：二分 vs 线性 ──");
        const int N = 2_000_000;
        var big = Enumerable.Range(0, N).Select(x => x * 2).ToArray();
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var linear = LinearSearch(big, 2 * (N - 1));
        var tLinear = sw.Elapsed.TotalMilliseconds;
        sw.Restart();
        var binary = BinarySearch(big, 2 * (N - 1));
        var tBinary = sw.Elapsed.TotalMilliseconds;
        ShowCaptured(sb, $"线性查找（最坏情况，找最后一个）：下标 {linear}，{tLinear:F2} ms");
        ShowCaptured(sb, $"二分查找（同样目标）：下标 {binary}，{tBinary:F4} ms");
        ShowCaptured(sb, $"快了约 {(tLinear / Math.Max(tBinary, 0.0001)):F0} 倍——数据量越大差距越悬殊。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 什么时候不能用二分 ──");
        var guide = new (string Condition, string Reason)[]
        {
            ("数据无序", "二分的正确性依赖有序性"),
            ("链表等不支持随机访问的结构", "取 mid 要 O(n)，总复杂度退化成 O(n log n)"),
            ("数据频繁增删", "维护有序的成本可能超过查找收益——改用哈希表或跳表"),
            ("比较代价极高", "搜索本身不是瓶颈，先考虑换数据结构"),
        };
        foreach (var (c, r) in guide)
        ShowCaptured(sb, $"  · {c}：{r}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 二分的真正威力：不只是「查有没有」 ──");
        ShowCaptured(sb, "它更常见的用途是「在一个单调的答案空间里找边界」，例如：");
        ShowCaptured(sb, "  · 求平方根（在 [0, n] 上二分答案）");
        ShowCaptured(sb, "  · 找旋转数组的最小值（Case 未列入，但同类思路）");
        ShowCaptured(sb, "  · 「最小的满足条件的值」（Case127 的 lower bound）");
        ShowCaptured(sb, $"  · 本例：SqrtByBinary(2.0) → {SqrtByBinary(2.0):F10}（真实值 {Math.Sqrt(2):F10}）");
    }

    internal static int BinarySearch(int[] data, int target)
        {
            var lo = 0;
            var hi = data.Length - 1;

            while (lo <= hi)
            {
                var mid = lo + (hi - lo) / 2;      // 防溢出写法
                var v = data[mid];
                if (v == target) return mid;
                if (v < target) lo = mid + 1;
                else hi = mid - 1;
            }
            return -1;
        }

    /// <summary>对 Span 版本再实现一遍——它不能拿 Length 当上界例外，逻辑完全一致。</summary>
        internal static int BinarySearch(ReadOnlySpan<int> data, int target)
        {
            var lo = 0;
            var hi = data.Length - 1;
            while (lo <= hi)
            {
                var mid = lo + ((hi - lo) >> 1);
                var v = data[mid];
                if (v == target) return mid;
                if (v < target) lo = mid + 1;
                else hi = mid - 1;
            }
            return -1;
        }

    internal static int LinearSearch(int[] data, int target)
        {
            for (var i = 0; i < data.Length; i++)
                if (data[i] == target) return i;
            return -1;
        }

    /// <summary>用二分逼近平方根——演示「在答案空间上二分」，这是二分最实用的形态。</summary>
        internal static double SqrtByBinary(double target, double epsilon = 1e-12)
        {
            if (target < 0) throw new ArgumentOutOfRangeException(nameof(target));
            double lo = 0, hi = Math.Max(1, target);
            while (hi - lo > epsilon)
            {
                var mid = (lo + hi) / 2;
                if (mid * mid < target) lo = mid;
                else hi = mid;
            }
            return (lo + hi) / 2;
        }
}
