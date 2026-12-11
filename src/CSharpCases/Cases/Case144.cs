using System.Diagnostics;
using System.Text;

namespace CSharpCases.Cases;

/// <summary>
/// 144 0-1 背包：二维 DP → 一维滚动数组。
/// 教学点：0-1 背包是「选或不选」类 DP 的祖师爷，整个背包家族（完全背包、多重背包、分组背包）
/// 都是在它的转移方程上改一行。
/// 最关键的细节：**一维版必须倒序遍历容量**。倒序保证「本轮的物品只用一次」，
/// 正序就变成了完全背包（物品能用无限次）——这是面试最爱考的坑。
/// </summary>
public static class Case144
{
    public static string Number => "144";
    public static string Title => "0-1 背包";

    public static string Run()
    {
        var sb = new StringBuilder();

        var items = new (string Name, int Weight, int Value)[]
        {
            ("金条", 2, 3),
            ("银块", 3, 4),
            ("钻石", 4, 5),
            ("玉石", 5, 8),
        };
        const int capacity = 8;

        sb.AppendLine("── 1. 问题：每件物品只有一件，选或不选 ──");
        sb.AppendLine($"背包容量 = {capacity}");
        sb.AppendLine(string.Format("  {0,-8}{1,-8}{2,-8}{3}", "物品", "重量", "价值", "性价比"));
        foreach (var (name, w, v) in items)
            sb.AppendLine(string.Format("  {0,-8}{1,-8}{2,-8}{3:F2}", name, w, v, (double)v / w));
        sb.AppendLine("注意：性价比最高的「玉石」单独拿未必是最优——这正是贪心失效、必须用 DP 的原因。");

        sb.AppendLine();
        sb.AppendLine("── 2. 贪心为什么错：反例 ──");
        sb.AppendLine($"  本例（容量 {capacity}）：");
        var greedyPick = Greedy(items, capacity);
        sb.AppendLine($"    贪心按性价比先拿「玉石」(1.60)、再拿「金条」(1.50)，得 {greedyPick.Value}（选 {string.Join("、", greedyPick.Names)}）");
        sb.AppendLine($"    DP 拿到 {Knapsack2D(items, capacity).Max}（选 {string.Join("、", Knapsack2D(items, capacity).Picked)}）");
        sb.AppendLine("  贪心差在「先拿性价比最高的，就把容量切碎了」，剩下 1 格装不了任何东西。");
        var greedySmall = Knapsack1DCore([4, 3, 2], [6, 5, 4], 5, true);
        sb.AppendLine("  更纯粹的反例（容量 5）：A(重 4, 值 6)、B(重 3, 值 5)、C(重 2, 值 4)");
        sb.AppendLine($"    贪心先拿 A(性价比 1.5) 剩 1 格 → 总价值 6；DP 拿 B+C = {greedySmall}");
        sb.AppendLine("贪心在「物品可以切割」的分数背包里是对的，但 0-1 背包不允许切割，就失效了。");

        sb.AppendLine();
        sb.AppendLine("── 3. 二维 DP：dp[i][w] 的含义 ──");
        sb.AppendLine("状态：dp[i][w] = 只考虑前 i 件物品、容量为 w 时的最大价值");
        sb.AppendLine("转移：dp[i][w] = max(dp[i-1][w],                        // 不拿第 i 件");
        sb.AppendLine("                   dp[i-1][w - wt[i]] + val[i])          // 拿第 i 件（前提 w >= wt[i]）");
        var dp2 = BuildTable(items, capacity);
        sb.AppendLine();
        sb.AppendLine("  填表过程（行 = 前 i 件物品，列 = 容量 0~8）：");
        sb.Append("        ");
        for (var w = 0; w <= capacity; w++) sb.Append($"{w,4}");
        sb.AppendLine();
        for (var i = 0; i < dp2.GetLength(0); i++)
        {
            var label = i == 0 ? "空" : items[i - 1].Name;
            sb.Append($"{label,7} ");
            for (var w = 0; w <= capacity; w++) sb.Append($"{dp2[i, w],4}");
            sb.AppendLine();
        }
        sb.AppendLine("最后一行最后一格就是答案——这个表就是「动态规划」四个字最直观的图解。");

        sb.AppendLine();
        sb.AppendLine("── 4. 回溯出到底拿了哪些东西 ──");
        var (maxValue, picked) = Knapsack2D(items, capacity);
        sb.AppendLine($"最大价值 = {maxValue}，拿的物品：{string.Join("、", picked)}");
        sb.AppendLine($"总重量 = {items.Where(x => picked.Contains(x.Name)).Sum(x => x.Weight)} / {capacity}");
        sb.AppendLine("回溯方法：从右下角往左上走，比较 dp[i][w] 和 dp[i-1][w]，");
        sb.AppendLine("不相等说明拿了第 i 件，于是跳到 (i-1, w - wt[i])，继续往左上走。");

        sb.AppendLine();
        sb.AppendLine("── 5. 一维滚动数组：空间从 O(nW) 降到 O(W) ──");
        int[] weights = [.. items.Select(x => x.Weight)];
        int[] values = [.. items.Select(x => x.Value)];
        var (v1d, picked1d) = Knapsack1D(weights, values, capacity);
        sb.AppendLine($"一维版结果 = {v1d}，拿的物品：{string.Join("、", picked1d)}");
        sb.AppendLine("和二维版一致吗？" + (v1d == maxValue ? "一致 ✔" : "不一致 ✘"));
        sb.AppendLine("原理：dp[i][w] 只依赖上一行，所以可以把「行」这一维压掉。");
        sb.AppendLine("但压掉之后，必须**倒序**遍历容量 w，否则用的就是本行刚更新的值。");

        sb.AppendLine();
        sb.AppendLine("── 6. 关键细节：倒序 vs 正序，结果天差地别 ──");
        // 用「一件重量 2、价值 3」的单物品，容量 6：倒序只能拿 1 件，正序能拿 3 件
        int[] oneWeight = [2];
        int[] oneValue = [3];
        var reversed = Knapsack1DCore(oneWeight, oneValue, 6, descending: true);
        var forward = Knapsack1DCore(oneWeight, oneValue, 6, descending: false);
        sb.AppendLine("  用最小的例子看清差别：只有一件物品，重量 2、价值 3，背包容量 6");
        sb.AppendLine($"    倒序（0-1 背包，每件只能用一次）  = {reversed}");
        sb.AppendLine($"    正序（变成完全背包，可重复使用）  = {forward}   ← 拿了 3 件");
        sb.AppendLine("正序时 dp[w] 会用到「同一轮刚算出的 dp[w - wt]」，等价于该物品可以被反复拿。");
        sb.AppendLine("所以：**0-1 背包倒序，完全背包正序**——一句话记牢，笔试就不会在这里翻车。");
        sb.AppendLine($"  回到本例（多物品、容量 {capacity}）：倒序 = {Knapsack1DCore(weights, values, capacity, true)}，正序 = {Knapsack1DCore(weights, values, capacity, false)}");
        sb.AppendLine("  多物品时两者可能碰巧相同（容量被别的物品占满就没法重复拿），别被巧合骗了。");

        sb.AppendLine();
        sb.AppendLine("── 7. 从 0-1 背包出发的家族 ──");
        var rows = new (string Variant, string Change, string Meaning)[]
        {
            ("0-1 背包", "容量维度倒序遍历", "每件最多一件"),
            ("完全背包", "容量维度正序遍历", "每件可以无限件"),
            ("多重背包", "内层加一层「取几件」循环", "每件有数量上限"),
            ("分组背包", "每组内最多选一件", "互斥选择"),
            ("二维费用背包", "再加一个容量维度", "同时受两种资源限制"),
        };
        sb.AppendLine(string.Format("{0,-16}{1,-26}{2}", "变体", "改动点", "语义"));
        foreach (var (v, c, m) in rows) sb.AppendLine(string.Format("{0,-16}{1,-26}{2}", v, c, m));

        sb.AppendLine();
        sb.AppendLine("── 8. 性能：二维 vs 一维 ──");
        const int itemCount = 200;
        const int cap = 5_000;
        var rnd = new Random(44);
        var bigW = Enumerable.Range(0, itemCount).Select(_ => rnd.Next(1, 200)).ToArray();
        var bigV = Enumerable.Range(0, itemCount).Select(_ => rnd.Next(1, 500)).ToArray();

        var sw = Stopwatch.StartNew();
        var ans2d = Knapsack1DCore(bigW, bigV, cap, true);
        var t1d = sw.Elapsed.TotalMilliseconds;

        sw.Restart();
        var ans2dReal = Knapsack2DCore(bigW, bigV, cap);
        var t2d = sw.Elapsed.TotalMilliseconds;

        sb.AppendLine($"  {itemCount} 件物品，容量 {cap:N0}：");
        sb.AppendLine($"    一维滚动   {t1d,8:F1} ms   答案 {ans2d}   内存 O(W) ≈ {cap * 4L / 1024:F0} KB");
        sb.AppendLine($"    二维表格   {t2d,8:F1} ms   答案 {ans2dReal}   内存 O(nW) ≈ {(long)itemCount * (cap + 1) * 4 / 1024:F0} KB");
        sb.AppendLine($"    结果一致：{ans2d == ans2dReal}");
        sb.AppendLine("一维版不仅省内存，还更快（少一层数组寻址、缓存更友好）——所以能用一维就用一维。");

        sb.AppendLine();
        sb.AppendLine("── 9. 一句话总结 ──");
        sb.AppendLine("0-1 背包 = 把「选或不选」翻译成 max(不选, 选)，然后倒着扫容量。");
        sb.AppendLine("这个模板能吃下 LeetCode 上至少 20 道「子集和 / 分割等和 / 目标和」类题目，");
        sb.AppendLine("它们本质都是「背包容量 = 目标值，物品重量 = 数值」的换皮。");

        return sb.ToString().TrimEnd();
    }

    /// <summary>二维 DP 版本，返回 (最大价值, 选中物品名)。</summary>
    internal static (int Max, List<string> Picked) Knapsack2D((string Name, int Weight, int Value)[] items, int capacity)
    {
        var n = items.Length;
        var dp = new int[n + 1, capacity + 1];
        for (var i = 1; i <= n; i++)
        {
            var (_, wt, val) = items[i - 1];
            for (var w = 0; w <= capacity; w++)
            {
                dp[i, w] = dp[i - 1, w];
                if (w >= wt) dp[i, w] = Math.Max(dp[i, w], dp[i - 1, w - wt] + val);
            }
        }

        var picked = new List<string>();
        var curW = capacity;
        for (var i = n; i >= 1; i--)
        {
            if (dp[i, curW] == dp[i - 1, curW]) continue;
            picked.Add(items[i - 1].Name);
            curW -= items[i - 1].Weight;
        }
        picked.Reverse();
        return (dp[n, capacity], picked);
    }

    internal static int[,] BuildTable((string Name, int Weight, int Value)[] items, int capacity)
    {
        var n = items.Length;
        var dp = new int[n + 1, capacity + 1];
        for (var i = 1; i <= n; i++)
        {
            var (_, wt, val) = items[i - 1];
            for (var w = 0; w <= capacity; w++)
            {
                dp[i, w] = dp[i - 1, w];
                if (w >= wt) dp[i, w] = Math.Max(dp[i, w], dp[i - 1, w - wt] + val);
            }
        }
        return dp;
    }

    /// <summary>一维滚动数组版，倒序遍历容量。</summary>
    internal static (int Max, List<string> Picked) Knapsack1D(int[] weights, int[] values, int capacity, string[]? names = null)
    {
        var dp = new int[capacity + 1];
        var take = new bool[weights.Length, capacity + 1];
        for (var i = 0; i < weights.Length; i++)
        {
            for (var w = capacity; w >= weights[i]; w--)
            {
                var candidate = dp[w - weights[i]] + values[i];
                if (candidate <= dp[w]) continue;
                dp[w] = candidate;
                take[i, w] = true;
            }
        }

        var picked = new List<string>();
        var curW = capacity;
        for (var i = weights.Length - 1; i >= 0; i--)
        {
            if (!take[i, curW]) continue;
            picked.Add(names?[i] ?? $"物品{i + 1}");
            curW -= weights[i];
        }
        picked.Reverse();
        return (dp[capacity], picked);
    }

    /// <summary>一维核心：descending = true 是 0-1 背包，false 是完全背包。</summary>
    internal static int Knapsack1DCore(int[] weights, int[] values, int capacity, bool descending)
    {
        var dp = new int[capacity + 1];
        for (var i = 0; i < weights.Length; i++)
        {
            if (descending)
                for (var w = capacity; w >= weights[i]; w--)
                    dp[w] = Math.Max(dp[w], dp[w - weights[i]] + values[i]);
            else
                for (var w = weights[i]; w <= capacity; w++)
                    dp[w] = Math.Max(dp[w], dp[w - weights[i]] + values[i]);
        }
        return dp[capacity];
    }

    internal static int Knapsack2DCore(int[] weights, int[] values, int capacity)
    {
        var n = weights.Length;
        var prev = new int[capacity + 1];
        var cur = new int[capacity + 1];
        for (var i = 0; i < n; i++)
        {
            for (var w = 0; w <= capacity; w++)
            {
                cur[w] = prev[w];
                if (w >= weights[i]) cur[w] = Math.Max(cur[w], prev[w - weights[i]] + values[i]);
            }
            (prev, cur) = (cur, prev);
        }
        return prev[capacity];
    }

    /// <summary>按性价比贪心，反面教材。</summary>
    internal static (int Value, List<string> Names) Greedy((string Name, int Weight, int Value)[] items, int capacity)
    {
        var names = new List<string>();
        var remaining = capacity;
        var total = 0;
        foreach (var (name, wt, val) in items.OrderByDescending(x => (double)x.Value / x.Weight))
        {
            if (wt > remaining) continue;
            remaining -= wt;
            total += val;
            names.Add(name);
        }
        return (total, names);
    }
}
