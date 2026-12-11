using System.Diagnostics;
using System.Text;

namespace CSharpCases.Cases;

/// <summary>
/// 145 LCS 与编辑距离：二维字符串 DP。
/// 教学点：这两个问题是「双序列 DP」的原型，状态是二维的 dp[i][j]。
/// 关键在于 dp[i][j] 用**前 i / 前 j 个字符**而不是「第 i / 第 j 个」——
/// 把下标改成「长度」之后，i-1 和 j-1 的下标运算才不会错。
/// 编辑距离的三个转移对应三种编辑操作：插入、删除、替换。
/// C# 里没有现成的编辑距离，但字符串相似度、拼写纠错、diff 工具全靠它。
/// </summary>
public static class Case145
{
    public static string Number => "145";
    public static string Title => "LCS 与编辑距离";

    public static string Run()
    {
        var sb = new StringBuilder();

        const string s1 = "ABCBDAB";
        const string s2 = "BDCABA";
        sb.AppendLine("── 1. 最长公共子序列（LCS）──");
        sb.AppendLine($"s1 = {s1}");
        sb.AppendLine($"s2 = {s2}");
        var (len, sub) = Lcs(s1, s2);
        sb.AppendLine($"LCS 长度 = {len}");
        sb.AppendLine($"其中一个 LCS = {sub}");
        sb.AppendLine("注意「子序列」不要求连续，「子串」才要求连续——这两个问题解法完全不同。");

        sb.AppendLine();
        sb.AppendLine("── 2. LCS 的 DP 表 ──");
        var table = BuildLcsTable(s1, s2);
        sb.Append("       ");
        foreach (var c in " " + s2) sb.Append($"{c,3}");
        sb.AppendLine();
        for (var i = 0; i <= s1.Length; i++)
        {
            sb.Append($"{(i == 0 ? ' ' : s1[i - 1]),6} ");
            for (var j = 0; j <= s2.Length; j++) sb.Append($"{table[i, j],3}");
            sb.AppendLine();
        }
        sb.AppendLine("转移方程：");
        sb.AppendLine("  若 s1[i-1] == s2[j-1]：dp[i][j] = dp[i-1][j-1] + 1        ← 相同就斜着走");
        sb.AppendLine("  否则：                dp[i][j] = max(dp[i-1][j], dp[i][j-1])  ← 不同就取上/左较大");
        sb.AppendLine("这个「相同斜走、不同取max」的模式是所有双序列 DP 的基础。");

        sb.AppendLine();
        sb.AppendLine("── 3. 回溯出具体的子序列 ──");
        sb.AppendLine($"从右下角往左上走，遇到相等字符就记录：{sub}");
        sb.AppendLine("路径方向的意义：↖ 表示这个字符被选中，↑ 表示跳过 s1 的字符，← 表示跳过 s2 的字符。");
        sb.AppendLine("这条「回溯路径」的价值不只是输出结果——所有「求最优方案本身」的题都靠它。");

        sb.AppendLine();
        sb.AppendLine("── 4. 编辑距离：三种操作的最小代价 ──");
        var pairs = new (string A, string B)[]
        {
            ("kitten", "sitting"),
            ("horse", "ros"),
            ("intention", "execution"),
            ("abc", "abc"),
            ("", "abc"),
        };
        foreach (var (a, b) in pairs)
            sb.AppendLine($"  \"{a}\" → \"{b}\"：距离 {EditDistance(a, b)}");
        sb.AppendLine("转移方程：");
        sb.AppendLine("  dp[i][j] = min(dp[i-1][j] + 1,      // 删除 a[i-1]");
        sb.AppendLine("                 dp[i][j-1] + 1,      // 插入 b[j-1]");
        sb.AppendLine("                 dp[i-1][j-1] + cost) // 替换（相同则 cost = 0）");

        sb.AppendLine();
        sb.AppendLine("── 5. 编辑距离的 DP 表（kitten → sitting）──");
        var editTable = BuildEditTable("kitten", "sitting");
        const string ea = "kitten";
        const string eb = "sitting";
        sb.Append("       ");
        foreach (var c in " " + eb) sb.Append($"{c,3}");
        sb.AppendLine();
        for (var i = 0; i <= ea.Length; i++)
        {
            sb.Append($"{(i == 0 ? ' ' : ea[i - 1]),6} ");
            for (var j = 0; j <= eb.Length; j++) sb.Append($"{editTable[i, j],3}");
            sb.AppendLine();
        }
        sb.AppendLine("第一行是「空串变成 sitting 需要插入几次」，第一列是「kitten 变成空串要删几次」。");
        sb.AppendLine("这两条边界的初始化经常写错——记住：空串 → 长度 n 的串，距离就是 n。");

        sb.AppendLine();
        sb.AppendLine("── 6. 回溯出编辑操作序列 ──");
        foreach (var op in EditScript("kitten", "sitting")) sb.AppendLine("  " + op);
        sb.AppendLine("这就是 diff 工具的内核：把「编辑脚本」渲染成绿加红删，就是你在 Git 里看到的那样。");

        sb.AppendLine();
        sb.AppendLine("── 7. 实战：用编辑距离做模糊匹配 ──");
        string[] dict = ["apple", "apply", "ape", "applet", "banana"];
        const string query = "appel";
        sb.AppendLine($"词典：[{string.Join(", ", dict)}]，查询 \"{query}\"");
        foreach (var word in dict.OrderBy(w => EditDistance(query, w)))
            sb.AppendLine($"  {word,-10} 距离 {EditDistance(query, word)}");
        sb.AppendLine("拼写纠错、地址模糊匹配、DNA 序列比对，底层都是这个算法。");

        sb.AppendLine();
        sb.AppendLine("── 8. 空间优化：从 O(mn) 降到 O(n) ──");
        var (full, opt, same) = SpaceCompare();
        sb.AppendLine($"  完整二维表：{full}    一维滚动：{opt}    一致：{same}");
        sb.AppendLine("每个格子只依赖「左上、上、左」三个格子，所以保留上一行 + 一个变量就够。");
        sb.AppendLine("这也是为什么真实的 diff 工具能处理几万行的文件——不是靠时间优化，是靠空间。");

        sb.AppendLine();
        sb.AppendLine("── 9. 性能实测 ──");
        var rnd = new Random(45);
        var bigA = RandomString(rnd, 800);
        var bigB = RandomString(rnd, 800);
        var sw = Stopwatch.StartNew();
        var d1 = EditDistance(bigA, bigB);
        var t1 = sw.Elapsed.TotalMilliseconds;
        sw.Restart();
        var d2 = EditDistance1D(bigA, bigB);
        var t2 = sw.Elapsed.TotalMilliseconds;
        sb.AppendLine($"  两个 800 字符的随机串：");
        sb.AppendLine($"    二维表  {t1,7:F1} ms   距离 {d1}");
        sb.AppendLine($"    一维滚动 {t2,7:F1} ms   距离 {d2}");
        sb.AppendLine($"    结果一致：{d1 == d2}；一维版省下 {800 * 801 * 4L / 1024:F0} KB 内存");
        sb.AppendLine($"  提示：编辑距离是 O(mn)，两个 5000 字符的串就要算 2500 万个格子 ≈ 秒级。");
        sb.AppendLine("  真实场景用 Myers diff（O(nd)，d 是差异数）或 ukkonen 算法，而不是朴素 DP。");

        sb.AppendLine();
        sb.AppendLine("── 10. 一句话总结 ──");
        sb.AppendLine("双序列 DP 的模板只有一套：dp[i][j] 表示「A 前 i 个 与 B 前 j 个」的某指标，");
        sb.AppendLine("然后根据「末尾字符是否相等」分成两支转移。LCS、编辑距离、最长公共子串、");
        sb.AppendLine("正则匹配、通配符匹配，全都是这个模板的变体。");

        return sb.ToString().TrimEnd();
    }

    /// <summary>最长公共子序列，返回长度与其中一个解。</summary>
    internal static (int Length, string Subsequence) Lcs(string a, string b)
    {
        var dp = BuildLcsTable(a, b);
        var chars = new List<char>();
        var i = a.Length;
        var j = b.Length;
        while (i > 0 && j > 0)
        {
            if (a[i - 1] == b[j - 1]) { chars.Add(a[i - 1]); i--; j--; }
            else if (dp[i - 1, j] >= dp[i, j - 1]) i--;
            else j--;
        }
        chars.Reverse();
        return (dp[a.Length, b.Length], new string([.. chars]));
    }

    internal static int[,] BuildLcsTable(string a, string b)
    {
        var dp = new int[a.Length + 1, b.Length + 1];
        for (var i = 1; i <= a.Length; i++)
            for (var j = 1; j <= b.Length; j++)
                dp[i, j] = a[i - 1] == b[j - 1] ? dp[i - 1, j - 1] + 1 : Math.Max(dp[i - 1, j], dp[i, j - 1]);
        return dp;
    }

    /// <summary>编辑距离（Levenshtein 距离），二维版。</summary>
    internal static int EditDistance(string a, string b) => BuildEditTable(a, b)[a.Length, b.Length];

    internal static int[,] BuildEditTable(string a, string b)
    {
        var dp = new int[a.Length + 1, b.Length + 1];
        for (var i = 0; i <= a.Length; i++) dp[i, 0] = i;
        for (var j = 0; j <= b.Length; j++) dp[0, j] = j;
        for (var i = 1; i <= a.Length; i++)
        {
            for (var j = 1; j <= b.Length; j++)
            {
                var cost = a[i - 1] == b[j - 1] ? 0 : 1;
                dp[i, j] = Math.Min(Math.Min(dp[i - 1, j] + 1, dp[i, j - 1] + 1), dp[i - 1, j - 1] + cost);
            }
        }
        return dp;
    }

    /// <summary>一维滚动数组版编辑距离。</summary>
    internal static int EditDistance1D(string a, string b)
    {
        var prev = new int[b.Length + 1];
        var cur = new int[b.Length + 1];
        for (var j = 0; j <= b.Length; j++) prev[j] = j;
        for (var i = 1; i <= a.Length; i++)
        {
            cur[0] = i;
            for (var j = 1; j <= b.Length; j++)
            {
                var cost = a[i - 1] == b[j - 1] ? 0 : 1;
                cur[j] = Math.Min(Math.Min(prev[j] + 1, cur[j - 1] + 1), prev[j - 1] + cost);
            }
            (prev, cur) = (cur, prev);
        }
        return prev[b.Length];
    }

    /// <summary>回溯出编辑操作序列（插入 / 删除 / 替换 / 保留）。</summary>
    internal static List<string> EditScript(string a, string b)
    {
        var dp = BuildEditTable(a, b);
        var ops = new List<string>();
        var i = a.Length;
        var j = b.Length;
        while (i > 0 || j > 0)
        {
            if (i > 0 && j > 0 && dp[i, j] == dp[i - 1, j - 1] && a[i - 1] == b[j - 1])
            {
                ops.Add($"保留 '{a[i - 1]}'");
                i--; j--;
            }
            else if (i > 0 && j > 0 && dp[i, j] == dp[i - 1, j - 1] + 1)
            {
                ops.Add($"替换 '{a[i - 1]}' → '{b[j - 1]}'");
                i--; j--;
            }
            else if (j > 0 && dp[i, j] == dp[i, j - 1] + 1)
            {
                ops.Add($"插入 '{b[j - 1]}'");
                j--;
            }
            else
            {
                ops.Add($"删除 '{a[i - 1]}'");
                i--;
            }
        }
        ops.Reverse();
        return ops;
    }

    internal static (int Full, int Optimized, bool Same) SpaceCompare()
    {
        const string a = "intention";
        const string b = "execution";
        var full = EditDistance(a, b);
        var opt = EditDistance1D(a, b);
        return (full, opt, full == opt);
    }

    private static string RandomString(Random rnd, int length)
    {
        const string alphabet = "abcdefghij";
        return new string([.. Enumerable.Range(0, length).Select(_ => alphabet[rnd.Next(alphabet.Length)])]);
    }
}
