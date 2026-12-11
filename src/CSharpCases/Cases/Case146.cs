using System.Diagnostics;
using System.Text;

namespace CSharpCases.Cases;

/// <summary>
/// 146 回溯：全排列与组合。
/// 教学点：回溯 = 「递归 + 撤销选择」，本质是在解空间树上走 DFS。
/// 三个必备要素：① 路径（已经做的选择）② 选择列表（当前还能做什么）③ 结束条件。
/// 最容易混的一对：
///   排列 —— 顺序有关，[1,2] 和 [2,1] 是两个解，所以要 used 数组防止重复选自己；
///   组合 —— 顺序无关，[1,2] 和 [2,1] 是同一个解，所以用 start 参数保证只往后选。
/// 剪枝是回溯从「能跑」到「能跑得动」的唯一出路——组合总和、N 皇后都靠它。
/// </summary>
public static class Case146
{
    public static string Number => "146";
    public static string Title => "回溯：全排列与组合";

    public static string Run()
    {
        var sb = new StringBuilder();

        sb.AppendLine("── 1. 全排列：n! 个解 ──");
        int[] arr = [1, 2, 3];
        var perms = Permute(arr);
        sb.AppendLine($"输入 [{string.Join(", ", arr)}]，共 {perms.Count} 个排列：");
        foreach (var p in perms) sb.AppendLine($"  [{string.Join(", ", p)}]");
        sb.AppendLine($"数量 = {arr.Length}! = {Factorial(arr.Length)}");

        sb.AppendLine();
        sb.AppendLine("── 2. 回溯的三要素，看清每一步 ──");
        foreach (var line in PermuteTrace([1, 2, 3])) sb.AppendLine("  " + line);
        sb.AppendLine("骨架永远是：");
        sb.AppendLine("    if (路径长度 == n) { 收集答案; return; }");
        sb.AppendLine("    foreach (可选元素) {");
        sb.AppendLine("        做选择;   dfs();   撤销选择;   // ← 这三行就是「回溯」的全部");
        sb.AppendLine("    }");
        sb.AppendLine("「撤销选择」是回溯和普通 DFS 的唯一差别——不撤销，后面的分支就全错了。");

        sb.AppendLine();
        sb.AppendLine("── 3. 组合：C(n,k)，顺序无关所以要 start ──");
        foreach (var (n, k) in new[] { (4, 2), (5, 3), (5, 5) })
        {
            var combos = Combine(n, k);
            sb.AppendLine($"  C({n},{k}) 共 {combos.Count} 组（公式值 {Binomial(n, k)}）：");
            foreach (var c in combos) sb.AppendLine($"    [{string.Join(", ", c)}]");
        }
        sb.AppendLine("组合用 `start` 参数：每次递归只从 `i+1` 开始选，天然避免 [1,2] 和 [2,1] 重复。");
        sb.AppendLine("排列用 `used[]` 数组：允许回头选，但每个元素只能用一次。");

        sb.AppendLine();
        sb.AppendLine("── 4. 组合总和：带剪枝的经典 ──");
        int[] candidates = [2, 3, 6, 7];
        const int target = 7;
        var sums = CombinationSum(candidates, target);
        sb.AppendLine($"候选 [{string.Join(", ", candidates)}]，目标 {target}（数字可重复用）：");
        foreach (var c in sums) sb.AppendLine($"  [{string.Join(", ", c)}]");
        sb.AppendLine("剪枝：先排序，循环里 `if (剩余 < candidates[i]) break;`——");
        sb.AppendLine("因为数组有序，后面更大的数更不可能满足，直接跳出而不是 continue。");
        sb.AppendLine("这一行 break 能把搜索树砍掉一大半，是从「超时」到「通过」的关键。");

        sb.AppendLine();
        sb.AppendLine("── 5. 子集：2^n 个解 ──");
        int[] subsetInput = [1, 2, 3];
        var subsets = Subsets(subsetInput);
        sb.AppendLine($"输入 [{string.Join(", ", subsetInput)}]，共 {subsets.Count} 个子集：");
        foreach (var s in subsets) sb.AppendLine($"  [{string.Join(", ", s)}]");
        sb.AppendLine($"数量 = 2^{subsetInput.Length} = {1 << subsetInput.Length}");
        sb.AppendLine("子集问题的精髓：**每个元素都有「选 / 不选」两种可能**，所以解空间是二叉树。");
        sb.AppendLine("也可以用位掩码枚举：从 0 到 2^n-1，第 i 位为 1 表示选第 i 个。");

        sb.AppendLine();
        sb.AppendLine("── 6. 括号生成：回溯 + 合法性剪枝 ──");
        foreach (var n in new[] { 2, 3 })
        {
            var parens = GenerateParenthesis(n);
            sb.AppendLine($"  n={n} 共 {parens.Count} 种：{string.Join(" ", parens)}");
        }
        sb.AppendLine("两条剪枝规则：① 左括号数 < n 才能加左括号；② 右括号数 < 左括号数才能加右括号。");
        sb.AppendLine("这两条规则直接砍掉了所有非法前缀，不需要「先全部生成再过滤」。");

        sb.AppendLine();
        sb.AppendLine("── 7. 性能：剪枝到底省了多少 ──");
        int[] bigCandidates = [2, 3, 5, 7, 11, 13, 17, 19];
        const int bigTarget = 60;

        var sw = Stopwatch.StartNew();
        var withPrune = CombinationSum(bigCandidates, bigTarget);
        var tPrune = sw.Elapsed.TotalMilliseconds;

        sw.Restart();
        var noPrune = CombinationSumNoPrune(bigCandidates, bigTarget);
        var tNoPrune = sw.Elapsed.TotalMilliseconds;

        sb.AppendLine($"  候选 8 个数，目标和 {bigTarget}：");
        sb.AppendLine($"    带剪枝    {tPrune,8:F1} ms   {withPrune.Count} 个解");
        sb.AppendLine($"    无剪枝    {tNoPrune,8:F1} ms   {noPrune.Count} 个解");
        sb.AppendLine($"    解法数量一致：{withPrune.Count == noPrune.Count}");
        sb.AppendLine($"    加速比 {tNoPrune / Math.Max(tPrune, 0.001):F1}×（剪枝只影响速度，不影响答案正确性）");

        sb.AppendLine();
        sb.AppendLine("── 8. 全排列的去重版：有重复元素怎么办 ──");
        int[] dup = [1, 1, 2];
        var dupPerms = PermuteUnique(dup);
        sb.AppendLine($"输入 [{string.Join(", ", dup)}]，去重后 {dupPerms.Count} 个排列：");
        foreach (var p in dupPerms) sb.AppendLine($"  [{string.Join(", ", p)}]");
        sb.AppendLine("关键剪枝：排序后，若 `i > 0 && nums[i] == nums[i-1] && !used[i-1]` 就跳过。");
        sb.AppendLine("含义是「相同元素必须按原顺序被使用」——这条规则保证同一排列只被生成一次。");

        sb.AppendLine();
        sb.AppendLine("── 9. 回溯 vs DP：什么时候用哪个 ──");
        var rows = new (string Need, string Choice, string Reason)[]
        {
            ("只问最优值", "DP", "回溯会枚举所有解，浪费"),
            ("要输出所有解/方案", "回溯", "DP 只能给值，给不了方案"),
            ("解空间 ≤ 几十万", "回溯", "暴力枚举在可接受时间内"),
            ("解空间爆炸但有强剪枝", "回溯 + 剪枝", "剪枝后实际搜索量可能很小"),
            ("有重叠子问题", "DP / 记忆化", "回溯会重复计算同一子问题"),
        };
        sb.AppendLine(string.Format("{0,-22}{1,-18}{2}", "需求", "选择", "原因"));
        foreach (var (n, c, r) in rows) sb.AppendLine(string.Format("{0,-22}{1,-18}{2}", n, c, r));

        sb.AppendLine();
        sb.AppendLine("── 10. 一句话总结 ──");
        sb.AppendLine("回溯 = DFS 一棵「决策树」，节点是状态、边是选择、叶子是解。");
        sb.AppendLine("写回溯先别想优化，把所有解都正确枚举出来，再考虑从哪儿剪——");
        sb.AppendLine("顺序反了会陷入「剪枝剪错了还不知道为什么答案少」的泥潭。");

        return sb.ToString().TrimEnd();
    }

    internal static List<List<int>> Permute(int[] nums)
    {
        var result = new List<List<int>>();
        var path = new List<int>();
        var used = new bool[nums.Length];
        Dfs();
        return result;

        void Dfs()
        {
            if (path.Count == nums.Length)
            {
                result.Add([.. path]);
                return;
            }
            for (var i = 0; i < nums.Length; i++)
            {
                if (used[i]) continue;
                used[i] = true;
                path.Add(nums[i]);
                Dfs();
                path.RemoveAt(path.Count - 1);      // 撤销选择
                used[i] = false;
            }
        }
    }

    internal static List<List<int>> PermuteUnique(int[] nums)
    {
        var result = new List<List<int>>();
        var sorted = (int[])nums.Clone();
        Array.Sort(sorted);
        var path = new List<int>();
        var used = new bool[sorted.Length];
        Dfs();
        return result;

        void Dfs()
        {
            if (path.Count == sorted.Length)
            {
                result.Add([.. path]);
                return;
            }
            for (var i = 0; i < sorted.Length; i++)
            {
                if (used[i]) continue;
                // 相同元素必须按原顺序使用
                if (i > 0 && sorted[i] == sorted[i - 1] && !used[i - 1]) continue;
                used[i] = true;
                path.Add(sorted[i]);
                Dfs();
                path.RemoveAt(path.Count - 1);
                used[i] = false;
            }
        }
    }

    internal static List<List<int>> Combine(int n, int k)
    {
        var result = new List<List<int>>();
        var path = new List<int>();
        Dfs(1);
        return result;

        void Dfs(int start)
        {
            if (path.Count == k)
            {
                result.Add([.. path]);
                return;
            }
            // 剪枝：剩下的数不够凑满 k 个时直接停
            for (var i = start; i <= n - (k - path.Count) + 1; i++)
            {
                path.Add(i);
                Dfs(i + 1);
                path.RemoveAt(path.Count - 1);
            }
        }
    }

    internal static List<List<int>> CombinationSum(int[] candidates, int target)
    {
        var result = new List<List<int>>();
        var sorted = (int[])candidates.Clone();
        Array.Sort(sorted);
        var path = new List<int>();
        Dfs(0, target);
        return result;

        void Dfs(int start, int remaining)
        {
            if (remaining == 0)
            {
                result.Add([.. path]);
                return;
            }
            for (var i = start; i < sorted.Length; i++)
            {
                if (sorted[i] > remaining) break;         // ← 剪枝：有序，后面的更大
                path.Add(sorted[i]);
                Dfs(i, remaining - sorted[i]);            // i 不加 1：允许重复使用
                path.RemoveAt(path.Count - 1);
            }
        }
    }

    internal static List<List<int>> CombinationSumNoPrune(int[] candidates, int target)
    {
        var result = new List<List<int>>();
        var path = new List<int>();
        Dfs(0, target);
        return result;

        void Dfs(int start, int remaining)
        {
            if (remaining == 0)
            {
                result.Add([.. path]);
                return;
            }
            if (remaining < 0) return;
            for (var i = start; i < candidates.Length; i++)
            {
                path.Add(candidates[i]);
                Dfs(i, remaining - candidates[i]);
                path.RemoveAt(path.Count - 1);
            }
        }
    }

    internal static List<List<int>> Subsets(int[] nums)
    {
        var result = new List<List<int>>();
        var path = new List<int>();
        Dfs(0);
        return result;

        void Dfs(int start)
        {
            result.Add([.. path]);                        // 每个节点都是一个解
            for (var i = start; i < nums.Length; i++)
            {
                path.Add(nums[i]);
                Dfs(i + 1);
                path.RemoveAt(path.Count - 1);
            }
        }
    }

    internal static List<string> GenerateParenthesis(int n)
    {
        var result = new List<string>();
        var path = new StringBuilder();
        Dfs(0, 0);
        return result;

        void Dfs(int open, int close)
        {
            if (path.Length == n * 2)
            {
                result.Add(path.ToString());
                return;
            }
            if (open < n)
            {
                path.Append('(');
                Dfs(open + 1, close);
                path.Length--;
            }
            if (close < open)
            {
                path.Append(')');
                Dfs(open, close + 1);
                path.Length--;
            }
        }
    }

    internal static List<string> PermuteTrace(int[] nums)
    {
        var lines = new List<string>();
        var path = new List<int>();
        var used = new bool[nums.Length];
        Dfs(0);
        return lines;

        void Dfs(int depth)
        {
            var indent = new string(' ', depth * 2);
            if (path.Count == nums.Length)
            {
                lines.Add($"{indent}✔ 收集 [{string.Join(", ", path)}]");
                return;
            }
            for (var i = 0; i < nums.Length; i++)
            {
                if (used[i]) continue;
                lines.Add($"{indent}选 {nums[i]}（路径 → [{string.Join(", ", path.Append(nums[i]))}]）");
                used[i] = true;
                path.Add(nums[i]);
                Dfs(depth + 1);
                path.RemoveAt(path.Count - 1);
                used[i] = false;
            }
        }
    }

    internal static long Factorial(int n)
    {
        long r = 1;
        for (var i = 2; i <= n; i++) r *= i;
        return r;
    }

    internal static long Binomial(int n, int k)
    {
        if (k < 0 || k > n) return 0;
        long r = 1;
        for (var i = 1; i <= k; i++) r = r * (n - k + i) / i;
        return r;
    }
}
