using System.Diagnostics;
using System.Text;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 139 题 · 双指针技巧
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case139;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case139
{
    public static void Run()
    {
        var sb = new StringBuilder();

        ShowCaptured(sb, "── 1. 有序数组两数之和（对撞指针）──");
        int[] sorted = [1, 2, 4, 7, 11, 15];
        const int target = 15;
        var (i1, i2) = TwoSumSorted(sorted, target);
        ShowCaptured(sb, $"数组 [{string.Join(", ", sorted)}]，目标 {target}");
        ShowCaptured(sb, i1 >= 0
            ? $"找到：下标 {i1} + {i2} → {sorted[i1]} + {sorted[i2]} = {target}"
            : "没找到");
        ShowCaptured(sb, "为什么能 O(n)：和太小 → 左指针右移（只有变大的可能）；和太大 → 右指针左移。");
        ShowCaptured(sb, "每一步都**确定排除**了一整行或一整列候选——这是对撞指针成立的前提。");
        ShowCaptured(sb, "如果数组无序，这个策略立刻失效，必须先排序（O(n log n)）或用字典（O(n) 空间）。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 原地删除重复元素（快慢指针）──");
        int[] withDup = [1, 1, 2, 2, 2, 3, 4, 4];
        var original = (int[])withDup.Clone();
        var dedupLen = RemoveDuplicates(withDup);
        ShowCaptured(sb, $"原始：[{string.Join(", ", original)}]");
        ShowCaptured(sb, $"去重后前 {dedupLen} 个：[{string.Join(", ", withDup.Take(dedupLen))}]");
        ShowCaptured(sb, $"数组尾部残留（可忽略）：[{string.Join(", ", withDup.Skip(dedupLen))}]");
        ShowCaptured(sb, "注意这是**原地**算法：原数组被改写了，尾部残留的是脏数据，只有前 N 个有效。");
        ShowCaptured(sb, "不变量：`[0, slow)` 区间是已经去重的结果，`slow` 是新元素要写入的位置。");
        ShowCaptured(sb, "返回长度而非新数组——这是 C 风格 API 的约定，C# 里也能省一次分配。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 移动零到末尾（保持非零相对顺序）──");
        int[] withZero = [0, 1, 0, 3, 12];
        ShowCaptured(sb, $"原始：[{string.Join(", ", withZero)}]");
        MoveZeroes(withZero);
        ShowCaptured(sb, $"移动后：[{string.Join(", ", withZero)}]");
        ShowCaptured(sb, "技巧：快指针找非零，找到就和慢指针交换——一遍扫描同时完成「前移」和「补零」。");
        ShowCaptured(sb, "等价写法是先写非零再补齐 0（两遍扫描），交换版更优雅，只需一遍。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 盛最多水的容器（对撞指针的经典证明题）──");
        int[] heights = [1, 8, 6, 2, 5, 4, 8, 3, 7];
        var (area, li, ri) = MaxWater(heights);
        ShowCaptured(sb, $"高度：[{string.Join(", ", heights)}]");
        ShowCaptured(sb, $"最大面积 = {area}（下标 {li} 高 {heights[li]} 与下标 {ri} 高 {heights[ri]}，宽 {ri - li}）");
        ShowCaptured(sb, "为什么每次移动**较矮**的那一侧：面积 = min(左,右) × 宽，");
        ShowCaptured(sb, "移动较高侧时 min 不变而宽变小，面积必减——所以那一步一定是无效的，可以直接跳过。");
        ShowCaptured(sb, "这就是双指针的思维内核：**每一步都要能证明自己没漏掉最优解**。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 三数之和（排序 + 固定一个 + 对撞）──");
        int[] nums = [-1, 0, 1, 2, -1, -4];
        var triplets = ThreeSum(nums);
        ShowCaptured(sb, $"数组：[{string.Join(", ", nums)}]");
        ShowCaptured(sb, $"和为 0 的三元组（{triplets.Count} 组）：");
        foreach (var t in triplets)
        ShowCaptured(sb, $"  [{string.Join(", ", t)}]");
        ShowCaptured(sb, "降维思路：固定第一个数 a，问题变成「在剩余部分找两数之和 = -a」。");
        ShowCaptured(sb, "去重是关键：排序后跳过相邻重复值，否则同一组答案会出现多次。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 归并两个有序数组到第一个数组（逆向双指针）──");
        var nums1 = new int?[] { 1, 2, 3, null, null, null };
        var nums2 = new[] { 2, 5, 6 };
        ShowCaptured(sb, $"nums1 = [{string.Join(", ", nums1.Select(x => x?.ToString() ?? "_"))}]（后 3 位是空位）");
        ShowCaptured(sb, $"nums2 = [{string.Join(", ", nums2)}]");
        MergeFromEnd(nums1, nums2);
        ShowCaptured(sb, $"合并后 [{string.Join(", ", nums1)}]");
        ShowCaptured(sb, "逆向双指针：从后往前填，避免正着填会覆盖 nums1 还没处理的数据。");
        ShowCaptured(sb, "这是「同一个数组里合并」的标准解法，LeetCode 88 原题。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 性能：双指针 O(n) vs 暴力 O(n²) ──");
        const int N = 20_000;
        var big = Enumerable.Range(0, N).Select(x => x * 2).ToArray();     // 有序
        var targetVal = big[N - 1] + big[N - 2];

        var sw = Stopwatch.StartNew();
        var (f1, f2) = TwoSumSorted(big, targetVal);
        var tFast = sw.Elapsed.TotalMilliseconds;

        sw.Restart();
        var (s1, s2) = TwoSumNaive(big, targetVal);
        var tSlow = sw.Elapsed.TotalMilliseconds;

        ShowCaptured(sb, $"  n = {N:N0}，目标 = 末尾两数之和：");
        ShowCaptured(sb, $"    双指针   {tFast,8:F2} ms   答案 [{f1}, {f2}]");
        ShowCaptured(sb, $"    暴力双层  {tSlow,8:F1} ms   答案 [{s1}, {s2}]");
        ShowCaptured(sb, $"    加速比 {tSlow / Math.Max(tFast, 0.001):F0}×");
        ShowCaptured(sb, "注意双指针这里的最坏情况是「答案在中间」，但也只是 O(n)——而暴力在答案靠后时特别惨。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 双指针题型速查 ──");
        var rows = new (string Problem, string Kind, string Condition)[]
        {
            ("两数之和（有序）", "对撞", "数组有序，靠单调性排除"),
            ("盛最多水", "对撞", "移动较矮侧，可证明无遗漏"),
            ("三数之和", "排序 + 对撞", "固定一个再降维"),
            ("合并有序数组", "逆向对撞", "从后往前填避免覆盖"),
            ("原地去重", "快慢同向", "慢指针前是已处理区"),
            ("移动零", "快慢同向 + 交换", "一遍扫描完成前移和补零"),
            ("链表找中点", "快慢（2:1 速度）", "快指针走两步"),
            ("环形链表检测", "快慢（2:1 速度）", "相遇即有环"),
        };
        ShowCaptured(sb, string.Format("{0,-22}{1,-18}{2}", "问题", "类型", "成立条件"));
        foreach (var (p, k, c) in rows)
        ShowCaptured(sb, string.Format("{0,-22}{1,-18}{2}", p, k, c));

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 一句话总结 ──");
        ShowCaptured(sb, "对撞指针靠**单调性**，快慢指针靠**不变量**。");
        ShowCaptured(sb, "写之前先问自己一句：我移动这一步，能不能证明排除了不可能的解？");
        ShowCaptured(sb, "答不上来，就说明这个双指针是错的——只是碰巧在小数据上对。");
    }

    /// <summary>有序数组两数之和，返回下标对（找不到返回 (-1,-1)）。</summary>
        internal static (int I, int J) TwoSumSorted(int[] sorted, int target)
        {
            var lo = 0;
            var hi = sorted.Length - 1;
            while (lo < hi)
            {
                var sum = sorted[lo] + sorted[hi];
                if (sum == target) return (lo, hi);
                if (sum < target) lo++;
                else hi--;
            }
            return (-1, -1);
        }

    /// <summary>暴力 O(n²) 版，仅用于性能对照。</summary>
        internal static (int I, int J) TwoSumNaive(int[] data, int target)
        {
            for (var i = 0; i < data.Length; i++)
                for (var j = i + 1; j < data.Length; j++)
                    if (data[i] + data[j] == target) return (i, j);
            return (-1, -1);
        }

    /// <summary>原地删除有序数组的重复元素，返回新长度。</summary>
        internal static int RemoveDuplicates(int[] data)
        {
            if (data.Length == 0) return 0;
            var slow = 1;                                   // data[0] 一定保留
            for (var fast = 1; fast < data.Length; fast++)
            {
                if (data[fast] == data[slow - 1]) continue;
                data[slow++] = data[fast];
            }
            return slow;
        }

    /// <summary>把所有 0 移到末尾，非零元素保持原相对顺序（原地）。</summary>
        internal static void MoveZeroes(int[] data)
        {
            var slow = 0;
            for (var fast = 0; fast < data.Length; fast++)
            {
                if (data[fast] == 0) continue;
                (data[slow], data[fast]) = (data[fast], data[slow]);
                slow++;
            }
        }

    /// <summary>盛最多水的容器，返回 (最大面积, 左下标, 右下标)。</summary>
        internal static (int Area, int Left, int Right) MaxWater(int[] heights)
        {
            var lo = 0;
            var hi = heights.Length - 1;
            var best = 0;
            var bestLo = lo;
            var bestHi = hi;
            while (lo < hi)
            {
                var area = Math.Min(heights[lo], heights[hi]) * (hi - lo);
                if (area > best)
                {
                    best = area;
                    bestLo = lo;
                    bestHi = hi;
                }
                if (heights[lo] < heights[hi]) lo++;
                else hi--;
            }
            return (best, bestLo, bestHi);
        }

    /// <summary>三数之和为 0 的全部不重复三元组。</summary>
        internal static List<int[]> ThreeSum(int[] nums)
        {
            var result = new List<int[]>();
            var arr = (int[])nums.Clone();
            Array.Sort(arr);
            for (var i = 0; i < arr.Length - 2; i++)
            {
                if (i > 0 && arr[i] == arr[i - 1]) continue;          // 首数去重
                if (arr[i] > 0) break;                                // 最小的都 > 0，后面不可能凑 0
                var lo = i + 1;
                var hi = arr.Length - 1;
                while (lo < hi)
                {
                    var sum = arr[i] + arr[lo] + arr[hi];
                    if (sum == 0)
                    {
                        result.Add([arr[i], arr[lo], arr[hi]]);
                        while (lo < hi && arr[lo] == arr[lo + 1]) lo++;   // 二数去重
                        while (lo < hi && arr[hi] == arr[hi - 1]) hi--;
                        lo++;
                        hi--;
                    }
                    else if (sum < 0) lo++;
                    else hi--;
                }
            }
            return result;
        }

    /// <summary>把 nums2 合并进 nums1 的空位里（nums1 末尾有 nums2.Length 个 null）。</summary>
        internal static void MergeFromEnd(int?[] nums1, int[] nums2)
        {
            var m = nums1.Length - nums2.Length;
            var p1 = m - 1;
            var p2 = nums2.Length - 1;
            var write = nums1.Length - 1;
            while (p2 >= 0)
            {
                if (p1 >= 0 && nums1[p1] > nums2[p2]) nums1[write--] = nums1[p1--];
                else nums1[write--] = nums2[p2--];
            }
        }
}
