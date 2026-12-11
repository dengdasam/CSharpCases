using System.Diagnostics;
using System.Text;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 143 题 · 动态规划入门
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case143;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case143
{
    public static void Run()
    {
        var sb = new StringBuilder();

        ShowCaptured(sb, "── 1. 爬楼梯：一维 DP 的最小样本 ──");
        ShowCaptured(sb, "问题：每次能走 1 阶或 2 阶，爬到第 n 阶有多少种走法？");
        for (var n = 1; n <= 10; n++)
        {
            var ways = ClimbStairs(n);
            ShowCaptured(sb, $"  n={n,2} → {ways,3} 种");
        }
        ShowCaptured(sb, "状态：dp[i] = 爬到第 i 阶的走法数");
        ShowCaptured(sb, "转移：dp[i] = dp[i-1] + dp[i-2]（最后一步要么跨 1 阶，要么跨 2 阶）");
        ShowCaptured(sb, "初始：dp[0] = 1（站着不动算一种），dp[1] = 1");
        ShowCaptured(sb, "本质就是斐波那契——所以这题的价值不在答案，而在于让你背下 DP 的三步。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 三种写法对比：递归 / 记忆化 / 滚动变量 ──");
        const int N = 35;
        var sw = Stopwatch.StartNew();
        var r1 = ClimbStairsNaive(N);
        var t1 = sw.Elapsed.TotalMilliseconds;

        sw.Restart();
        var memo = new long[N + 1];
        var r2 = ClimbStairsMemo(N, memo);
        var t2 = sw.Elapsed.TotalMilliseconds;

        sw.Restart();
        var r3 = ClimbStairs(N);
        var t3 = sw.Elapsed.TotalMilliseconds;

        ShowCaptured(sb, $"  n = {N}：");
        ShowCaptured(sb, $"    朴素递归（无记忆）  {t1,9:F2} ms   结果 {r1}");
        ShowCaptured(sb, $"    递归 + 记忆数组      {t2,9:F2} ms   结果 {r2}");
        ShowCaptured(sb, $"    迭代滚动变量        {t3,9:F2} ms   结果 {r3}");
        ShowCaptured(sb, $"    三者一致：{r1 == r2 && r2 == r3}");
        ShowCaptured(sb, $"朴素递归是 O(2^n)——n=35 就要算几千万次。这就是为什么「记忆化」是 DP 的第一步。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 空间压缩：从 O(n) 数组到 O(1) 变量 ──");
        ShowCaptured(sb, "dp[i] 只依赖 dp[i-1] 和 dp[i-2]，那还开 n 长的数组干什么？");
        ShowCaptured(sb, "两个变量滚动即可——" + "`a, b = b, a + b` 一行搞定。");
        ShowCaptured(sb, "这是 DP 优化的第一大套路：**观察依赖的维度，能砍就砍**。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 打家劫舍：带选择的 DP ──");
        int[] houses = [2, 7, 9, 3, 1];
        var (maxRob, picked) = RobberWithPath(houses);
        ShowCaptured(sb, $"房屋金额：[{string.Join(", ", houses)}]");
        ShowCaptured(sb, $"最多能偷 = {maxRob}（选择下标 [{string.Join(", ", picked)}]）");
        ShowCaptured(sb, "状态：dp[i] = 考虑前 i 间房能偷到的最大值");
        ShowCaptured(sb, "转移：dp[i] = max(dp[i-1],           // 不偷第 i 间");
        ShowCaptured(sb, "                dp[i-2] + nums[i])   // 偷第 i 间，那 i-1 就不能偷");
        ShowCaptured(sb, "这题的关键是理解「决策」——每一步都在「偷」和「不偷」之间选，所以转移里有 max。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 最长上升子序列（LIS）：O(n²) 版 ──");
        int[] seq = [10, 9, 2, 5, 3, 7, 101, 18];
        var lis = LisQuadratic(seq);
        ShowCaptured(sb, $"数组：[{string.Join(", ", seq)}]");
        ShowCaptured(sb, $"LIS 长度 = {lis}");
        ShowCaptured(sb, "状态：dp[i] = 以第 i 个元素结尾的最长上升子序列长度");
        ShowCaptured(sb, "转移：dp[i] = 1 + max(dp[j]) for j < i 且 nums[j] < nums[i]");
        ShowCaptured(sb, "注意状态定义里的「以 i 结尾」——这个限定是整个 DP 能成立的关键，");
        ShowCaptured(sb, "如果定义成「前 i 个元素里的 LIS」，转移就无法推导了。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. LIS 的 O(n log n) 版：贪心 + 二分 ──");
        ShowCaptured(sb, $"LIS 长度（二分版）= {LisBinarySearch(seq)}");
        ShowCaptured(sb, "维护一个 tails 数组：tails[k] = 长度为 k+1 的上升子序列的**最小可能结尾**。");
        ShowCaptured(sb, "每来一个数，二分找到它该替换的位置——这个数组天然有序，所以能二分。");
        ShowCaptured(sb, "复杂度和 DP 完全不在一档，但**思路**很难自己想出来，属于「知道就行」的技巧。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 性能：LIS 两种解法 ──");
        const int M = 3_000;
        var rnd = new Random(43);
        var big = Enumerable.Range(0, M).Select(_ => rnd.Next(0, 1_000_000)).ToArray();

        sw.Restart();
        var len1 = LisQuadratic(big);
        var tq = sw.Elapsed.TotalMilliseconds;

        sw.Restart();
        var len2 = LisBinarySearch(big);
        var tb = sw.Elapsed.TotalMilliseconds;

        ShowCaptured(sb, $"  n = {M:N0}：");
        ShowCaptured(sb, $"    O(n²) DP    {tq,8:F1} ms   长度 {len1}");
        ShowCaptured(sb, $"    O(n log n)  {tb,8:F1} ms   长度 {len2}");
        ShowCaptured(sb, $"    加速比 {tq / Math.Max(tb, 0.001):F1}×，结果一致：{len1 == len2}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. DP 解题四问（照着问就不会错）──");
        var rows = new (string Question, string Example, string Note)[]
        {
            ("① 状态是什么？", "dp[i] = 前 i 个元素的最优值", "必须能完整描述子问题"),
            ("② 转移从哪来？", "dp[i] 由 dp[i-1]、dp[i-2] 推出", "想清楚「最后一步」有几种选法"),
            ("③ 初始值是什么？", "dp[0] = 1，dp[1] = 1", "空集和单元素的边界容易错"),
            ("④ 答案在哪个格？", "dp[n] 还是 max(dp)", "有的题答案在最后一格，有的在全局最大值"),
        };
        ShowCaptured(sb, string.Format("{0,-20}{1,-30}{2}", "四问", "示例", "易错点"));
        foreach (var (q, e, n) in rows)
        ShowCaptured(sb, string.Format("{0,-20}{1,-30}{2}", q, e, n));

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. DP 不适用的场景 ──");
        ShowCaptured(sb, "① 子问题不重叠 → 分治更快（如归并排序，没有重复子问题）");
        ShowCaptured(sb, "② 需要输出**所有**解 → 回溯（DP 只给最优值，不给所有路径）");
        ShowCaptured(sb, "③ 状态维度爆炸（如 20 个物品的三维状态）→ 剪枝搜索或近似算法");
        ShowCaptured(sb, "④ 有后效性 → 说明状态定义错了，得加维度把「历史影响」编码进状态");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 10. 一句话总结 ──");
        ShowCaptured(sb, "DP = 「把大问题拆成小问题，小问题的答案存起来不重复算」。");
        ShowCaptured(sb, "写不出转移方程，99% 是「状态定义得不够清楚」——先把 dp[i] 的中文含义写下来。");
    }

    /// <summary>爬楼梯：滚动变量版 O(n) 时间 O(1) 空间。</summary>
        internal static long ClimbStairs(int n)
        {
            if (n <= 1) return 1;
            long a = 1, b = 1;
            for (var i = 2; i <= n; i++)
            {
                var next = a + b;
                a = b;
                b = next;
            }
            return b;
        }

    /// <summary>朴素递归 O(2^n)，反面教材。</summary>
        internal static long ClimbStairsNaive(int n) => n <= 1 ? 1 : ClimbStairsNaive(n - 1) + ClimbStairsNaive(n - 2);

    /// <summary>递归 + 记忆化（自顶向下）。</summary>
    internal static long ClimbStairsMemo(int n, long[] memo)
    {
        if (n <= 1) return 1;
        if (memo[n] != 0) return memo[n];
        return memo[n] = ClimbStairsMemo(n - 1, memo) + ClimbStairsMemo(n - 2, memo);
    }

    /// <summary>打家劫舍：返回最大金额与选中的房屋下标。</summary>
        internal static (int Max, List<int> Picked) RobberWithPath(int[] nums)
        {
            if (nums.Length == 0) return (0, []);
            if (nums.Length == 1) return (nums[0], [0]);

            var dp = new int[nums.Length];
            dp[0] = nums[0];
            dp[1] = Math.Max(nums[0], nums[1]);
            for (var i = 2; i < nums.Length; i++)
                dp[i] = Math.Max(dp[i - 1], dp[i - 2] + nums[i]);

            // 回溯路径
            var picked = new List<int>();
            var idx = nums.Length - 1;
            while (idx >= 0)
            {
                if (idx == 0) { picked.Add(0); break; }
                if (idx == 1)
                {
                    picked.Add(nums[0] >= nums[1] ? 0 : 1);
                    break;
                }
                if (dp[idx] == dp[idx - 1]) idx--;                 // 没偷第 idx 间
                else { picked.Add(idx); idx -= 2; }                // 偷了第 idx 间
            }
            picked.Reverse();
            return (dp[^1], picked);
        }

    /// <summary>最长上升子序列 O(n²) DP 版。</summary>
        internal static int LisQuadratic(int[] nums)
        {
            if (nums.Length == 0) return 0;
            var dp = new int[nums.Length];
            Array.Fill(dp, 1);
            var best = 1;
            for (var i = 1; i < nums.Length; i++)
            {
                for (var j = 0; j < i; j++)
                    if (nums[j] < nums[i]) dp[i] = Math.Max(dp[i], dp[j] + 1);
                best = Math.Max(best, dp[i]);
            }
            return best;
        }

    /// <summary>最长上升子序列 O(n log n)：贪心 + 二分。</summary>
        internal static int LisBinarySearch(int[] nums)
        {
            var tails = new List<int>();
            foreach (var x in nums)
            {
                var pos = LowerBound(tails, x);
                if (pos == tails.Count) tails.Add(x);
                else tails[pos] = x;
            }
            return tails.Count;
        }

    private static int LowerBound(List<int> sorted, int target)
        {
            var lo = 0;
            var hi = sorted.Count;
            while (lo < hi)
            {
                var mid = lo + (hi - lo) / 2;
                if (sorted[mid] < target) lo = mid + 1;
                else hi = mid;
            }
            return lo;
        }
}
