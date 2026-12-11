using System.Text;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 170 题 · 文本差异比较
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case170;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case170
{
    public static void Run()
    {
        var sb = new StringBuilder();

        ShowCaptured(sb, "── 1. 先看一个「看起来不难」的对比 ──");
        var oldLines = new[]
        {
            "public class Order",
            "{",
            "    public int Id { get; set; }",
            "    public string Customer { get; set; }",
            "    public decimal Total { get; set; }",
            "}",
        };
        var newLines = new[]
        {
            "public class Order",
            "{",
            "    public int Id { get; set; }",
            "    public string CustomerName { get; set; }",
            "    public string Customer { get; set; }",
            "    public decimal Total { get; set; }",
            "    public DateTime CreatedAt { get; set; }",
            "}",
        };
        ShowCaptured(sb, "  旧版（6 行）：");
        foreach (var l in oldLines)
        ShowCaptured(sb, $"    {l}");
        ShowCaptured(sb, "  新版（8 行）：");
        foreach (var l in newLines)
        ShowCaptured(sb, $"    {l}");
        ShowCaptured(sb);
        ShowCaptured(sb, "  人眼扫一遍就知道：改了一行（Customer → CustomerName）、加了一行（CreatedAt）。");
        ShowCaptured(sb, "  但要让程序说出「改了一行」，就没那么直接——因为程序看到的只是两个字符串数组，");
        ShowCaptured(sb, "  没有任何「这行是改的」的信息。它必须自己算出来。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 最朴素的做法为什么不行：按下标比 ──");
        for (var i = 0; i < Math.Max(oldLines.Length, newLines.Length); i++)
        {
            var o = i < oldLines.Length ? oldLines[i] : "(无)";
            var n = i < newLines.Length ? newLines[i] : "(无)";
            if (o != n)
            ShowCaptured(sb, $"    第 {i + 1} 行不同：旧「{o}」/ 新「{n}」");
        }
        ShowCaptured(sb, "  按下标比的结果是「第 4、5、6、7、8 行全都不同」——共 5 处改动。");
        ShowCaptured(sb, "  而真实改动只有 2 处。差这么远的原因很简单：");
        ShowCaptured(sb, "  **插进去一行，后面所有行的下标都错位了**，逐行比就全被判成改动。");
        ShowCaptured(sb, "  这就是 diff 必须解决的核心问题：**对齐**，而不是比较。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 第一版：LCS 动态规划（好懂，但吃内存） ──");
        var lcs = LcsTable(oldLines, newLines);
        ShowCaptured(sb, $"  两个文件各 {oldLines.Length} / {newLines.Length} 行，LCS 表是 {oldLines.Length + 1}×{newLines.Length + 1}");
        ShowCaptured(sb, "  这就是 DP 表长这样（右下角 = 最长公共子序列长度）：");
        for (var i = 0; i <= oldLines.Length; i++)
        {
            var row = new StringBuilder("    ");
            for (var j = 0; j <= newLines.Length; j++) row.Append(Pad(lcs[i, j].ToString(), 4, true));
            ShowCaptured(sb, row.ToString());
        }
        ShowCaptured(sb, $"  最长公共子序列长度 = {lcs[oldLines.Length, newLines.Length]} 行");
        ShowCaptured(sb, "  6 就是「两边都能对上、不需要动」的行数，剩下的 8 - 6 = 2 行是净新增。");

        ShowCaptured(sb);
        ShowCaptured(sb, "  DP 的致命问题——内存是 O(n·m) 的：");
        var sizes = new[] { 1000, 5000, 10000, 50000 };
        ShowCaptured(sb, $"    {Pad("行数", 10)}{Pad("DP 表元素", 16)}{Pad("≈ 内存", 14)}可用性");
        foreach (var n in sizes)
        {
            var cells = (long)(n + 1) * (n + 1);
            var mb = cells * 4.0 / 1024 / 1024;
            var verdict = mb > 1024 ? "✘ 直接 OOM" : mb > 200 ? "✘ 太重" : mb > 20 ? "△ 勉强" : "✔ 可以";
            ShowCaptured(sb, $"    {Pad($"{n:N0}", 10)}{Pad($"{cells:N0}", 16)}{Pad($"{mb:N1} MB", 14)}{verdict}");
        }
        ShowCaptured(sb, "  一万行文件就要 400MB，五万行要 10GB——而 git 天天在 diff 上万行的文件。");
        ShowCaptured(sb, "  所以真实工具**不用** DP。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 第二版：Myers 算法，diff 真正的做法 ──");
        ShowCaptured(sb, "  Myers（1986）的思路非常漂亮，一句话：");
        ShowCaptured(sb, "    把「编辑距离」看成一张网格图上的最短路径，只沿着**对角边（相同行）**免费走，");
        ShowCaptured(sb, "    水平/垂直走一步就记一次编辑。于是问题变成「最少走几步能到终点」。");
        ShowCaptured(sb, "  关键在复杂度：**O((N+M)·D)**，D 是编辑距离（差异数）。");
        ShowCaptured(sb, "  差异小时 D 很小，实际接近线性；差异大时退化成 O(n·m)，但那种文件本来也没人逐行看。");
        ShowCaptured(sb, "  而且它只需要记住 D 层「前沿」，空间是 O(D)，不是 O(n·m)。");

        ShowCaptured(sb);
        ShowCaptured(sb, "  实测同一对文件，两种算法的产出：");
        var myersOps = MyersDiff(oldLines, newLines);
        var dpOps = DpDiff(oldLines, newLines);
        ShowCaptured(sb, $"    DP 版   编辑操作 {dpOps.Count} 个：{Summarize(dpOps)}");
        ShowCaptured(sb, $"    Myers 版编辑操作 {myersOps.Count} 个：{Summarize(myersOps)}");
        ShowCaptured(sb, $"    两者编辑距离一致：{dpOps.Count} == {myersOps.Count} → {dpOps.Count == myersOps.Count}");
        ShowCaptured(sb, "  长度一致是**必然**的（都求最短编辑），但具体落在哪一行可能不同——");
        ShowCaptured(sb, "  当有多条等长路径时，选哪条取决于「优先删还是优先加」。这就是 diff 的偏好问题。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 「改了名字」到底是删+加，还是改？ ──");
        foreach (var op in myersOps)
            ShowCaptured(sb, $"    {Pad(op.Kind.ToString(), 8)}{Pad(Shorten(op.Text, 46), 48)}");
        ShowCaptured(sb, "  纯 LCS/Myers 只会给出 Delete / Insert / Equal **三种**操作，没有 Update。");
        ShowCaptured(sb, "  「改了一行」在算法眼里 = 删掉旧行 + 插入新行。");
        ShowCaptured(sb, "  各家的补救办法不同：");
        ShowCaptured(sb, "    · `git diff` 默认就按删+加显示，红绿两行并排；");
        ShowCaptured(sb, "    · 字符级 diff（`--word-diff`、`git diff --color-words`）再对「删的那行」和「加的那行」做一次 diff；");
        ShowCaptured(sb, "    · 有些工具用相似度阈值（如 >60%）把相邻的删+加合并成「修改」。");
        ShowCaptured(sb, "  下面第 7 节就演示字符级这一层。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 统一 diff 格式（unified diff） ──");
        var patch = ToUnifiedDiff("Order.cs", oldLines, newLines, context: 2);
        ShowCaptured(sb, $"  上下文 2 行（`git diff -U2` 的等价物），{patch.Count} 行：");
        foreach (var line in patch)
        ShowCaptured(sb, $"    {line}");
        ShowCaptured(sb, "  格式规则只有四条，但每条都有坑：");
        ShowCaptured(sb, "    · 文件头 `--- a/xxx` / `+++ b/xxx`；");
        ShowCaptured(sb, "    · 块头 `@@ -旧起始,行数 +新起始,行数 @@`，**行数是 1 基但起始位置也是 1 基**；");
        ShowCaptured(sb, "    · 每行前缀必须是 ` `（上下文）/ `-`（删）/ `+`（加），一个空格都不能少；");
        ShowCaptured(sb, "    · 行数为 0 时省略 `,0`（写成 `-0,0` 也合法），`git apply` 两者都吃，手写解析器常只认一种。");
        ShowCaptured(sb, "  这个格式能被 `git apply`、`patch -p1` 直接吃——写对了就能自动打补丁。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 字符级 diff：定位到「哪个字」变了 ──");
        var oldLine = "    public string Customer { get; set; }";
        var newLine = "    public string CustomerName { get; set; }";
        var charOps = MyersDiff(oldLine.Select(c => c.ToString()).ToArray(), newLine.Select(c => c.ToString()).ToArray());
        ShowCaptured(sb, $"  旧：{oldLine}");
        ShowCaptured(sb, $"  新：{newLine}");
        ShowCaptured(sb, $"  字符级操作：{Summarize(charOps)}");
        var (inlineOld, inlineNew) = InlineMark(charOps);
        ShowCaptured(sb, $"  标出来：{inlineOld}");
        ShowCaptured(sb, $"          {inlineNew}");
        ShowCaptured(sb, "  这是 GitHub / VS Code 的「行内高亮」实现原理：先做行级 diff，再对成对的删/加行做字符级 diff。");
        ShowCaptured(sb, "  两层 diff，每层都是同一个算法——所以写好一个 Myers 就够用了。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 三个真实坑 ──");
        ShowCaptured(sb, "  ① 行尾差异：CRLF vs LF、末尾有没有换行");
        var a1 = "line1\r\nline2\r\n";
        var a2 = "line1\nline2\n";
        var raw1 = a1.Split('\n');
        var raw2 = a2.Split('\n');
        var naiveEqual = raw1.SequenceEqual(raw2);
        var normalizedEqual = SplitLines(a1).SequenceEqual(SplitLines(a2));
        ShowCaptured(sb, $"    旧 = \"{Escape(a1)}\"，新 = \"{Escape(a2)}\"");
        ShowCaptured(sb, $"    直接按 '\\n' 切行再比 → {(naiveEqual ? "相同" : "**全不同**")}");
        ShowCaptured(sb, $"    先统一行尾再比         → {(normalizedEqual ? "相同" : "全不同")}");
        ShowCaptured(sb, "    不一致的原因：切出来的第一行分别是 `line1\\r` 和 `line1`，多一个 \\r 就判不等。");
        ShowCaptured(sb, "    Windows 上编辑器一保存就变 CRLF，整文件 diff 全红——「为啥我只改了一个字却几百行变更」的元凶。");
        ShowCaptured(sb, "    对策：`.gitattributes` 里 `* text=auto` 统一，或比较前统一规范化行尾。");
        ShowCaptured(sb, "  ② 末尾换行：POSIX 规定文本文件应以换行结尾");
        ShowCaptured(sb, "    git 会在 diff 里输出 `\\ No newline at end of file`，很多手写 patch 工具漏了这行导致打不上。");
        ShowCaptured(sb, "  ③ 二进制文件：diff 行不通");
        ShowCaptured(sb, "    `git diff` 检测到 NUL 字节就直接「Binary files differ」，不给你逐行。");
        ShowCaptured(sb, "    想比图/PDF 要走「感知哈希 / 像素级对比」，不是文本 diff 的范畴。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 性能对比：DP vs Myers ──");
        var small0 = Enumerable.Range(0, 300).Select(i => $"line {i}").ToArray();
        var small1 = small0.ToArray();
        small1[150] = "line 150 CHANGED";
        small1[200] = "line 200 CHANGED";
        var large0 = Enumerable.Range(0, 2000).Select(i => $"line {i}").ToArray();
        var large1 = large0.ToArray();
        for (var i = 0; i < 20; i++) large1[i * 97] = $"line {i * 97} CHANGED";

        // 差异密集的反例：两个文件毫无交集，D 接近 N+M
        var dense0 = Enumerable.Range(0, 1200).Select(i => $"alpha {i}").ToArray();
        var dense1 = Enumerable.Range(0, 1200).Select(i => $"beta {i}").ToArray();

        ShowCaptured(sb, $"    {Pad("数据规模", 30)}{Pad("DP", 12)}{Pad("Myers", 12)}结论");
        foreach (var (name, l, r) in new (string, string[], string[])[]
                 {
                     ("300 行 / 2 处改动（稀疏）", small0, small1),
                     ("2000 行 / 20 处改动（稀疏）", large0, large1),
                     ("1200 行 / 完全不重叠（密集）", dense0, dense1),
                 })
        {
            var dpMs = Bench(() => DpDiff(l, r));
            var myMs = Bench(() => MyersDiff(l, r));
            var speed = dpMs / Math.Max(myMs, 0.001);
            var label = speed >= 1 ? $"{speed,5:F0}× 快于 DP" : $"{1 / speed,5:F1}× 慢于 DP";
            ShowCaptured(sb, $"    {Pad(name, 30)}{Pad($"{dpMs:F2} ms", 12)}{Pad($"{myMs:F3} ms", 12)}{label}");
        }
        ShowCaptured(sb, "  规律很清楚，而且和教科书上的「Myers 总是更快」不完全一样：");
        ShowCaptured(sb, "    · **差异稀疏**（D 小，现实里 99% 的情况）→ Myers 快一到两个数量级；");
        ShowCaptured(sb, "    · **差异密集**（D ≈ N+M）→ Myers 反而慢，见上表最后一行。");
        ShowCaptured(sb, "  密集时为什么反而慢？两个原因：");
        ShowCaptured(sb, "    ① 时间复杂度确实退化到 O((N+M)·D) ≈ O(n²)，和 DP 同阶；");
        ShowCaptured(sb, "    ② 常数更差：每一层 D 都要重扫整个前沿，还要保存 D 个快照数组（本题实现为了回溯）。DP 只是两层循环。");
        ShowCaptured(sb, "  但内存上 Myers 仍然占优：DP 是实打实的 n×m 矩阵，Myers 只存前沿快照；");
        ShowCaptured(sb, "  真要省内存还能用线性空间的 Myers 变体（分治 + 双向搜索），只是代码复杂好几倍。");
        ShowCaptured(sb, "  这也解释了 git 为什么除了默认 Myers 还有 `--patience`、`--histogram`：");
        ShowCaptured(sb, "  它们不追求最短编辑，而是在「差异密集 + 有大量重复行（如空行、大括号）」时，");
        ShowCaptured(sb, "  给出更符合人类阅读预期的对齐——毕竟 diff 是给人看的，不是给算法看的。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 10. 该用现成的还是自己写 ──");
        var options = new (string Name, string Note)[]
        {
            ("DiffPlex", "纯 C#、支持行级/字符级/并排视图，最常用"),
            ("System.CommandLine 无 diff", "BCL 里**没有**任何 diff 实现，别找了"),
            ("调用 git diff --no-index", "拿现成结果最省事，但要依赖 git 存在"),
            ("手写 LCS", "只在「几百行以内 + 教学」时合理"),
        };
        ShowCaptured(sb, $"    {Pad("方案", 34)}说明");
        foreach (var (name, note) in options)
            ShowCaptured(sb, $"    {Pad(name, 34)}{note}");
        ShowCaptured(sb, "  .NET 标准库里是真的没有 diff——`System.Text` 只有编码和正则，比较只有 `Equals`/`Compare`。");
        ShowCaptured(sb, "  这题的价值在于：知道 diff 不是魔法，也知道 O(n·m) 那版为什么不能上生产。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 11. 一句话总结 ──");
        ShowCaptured(sb, "  diff = 对齐 + 找最短编辑路径。");
        ShowCaptured(sb, "  对齐靠 LCS 思想，快靠 Myers 的 O((N+M)·D)；");
        ShowCaptured(sb, "  「改了一行」是两次 diff 的产物，不是算法的一次输出。");
    }

    // ────────────────────────── 实现 ──────────────────────────

        internal enum OpKind { Equal, Delete, Insert }

    internal sealed record DiffOp(OpKind Kind, string Text);

    /// <summary>经典 LCS 动态规划表。返回 (n+1)×(m+1) 的矩阵。</summary>
    internal static int[,] LcsTable(IReadOnlyList<string> a, IReadOnlyList<string> b)
    {
        var n = a.Count;
        var m = b.Count;
        var dp = new int[n + 1, m + 1];
        for (var i = 1; i <= n; i++)
            for (var j = 1; j <= m; j++)
                dp[i, j] = a[i - 1] == b[j - 1]
                    ? dp[i - 1, j - 1] + 1
                    : Math.Max(dp[i - 1, j], dp[i, j - 1]);
        return dp;
    }

    /// <summary>DP 回溯产出操作序列。</summary>
        internal static List<DiffOp> DpDiff(IReadOnlyList<string> a, IReadOnlyList<string> b)
        {
            var dp = LcsTable(a, b);
            var ops = new List<DiffOp>();
            int i = a.Count, j = b.Count;
            while (i > 0 || j > 0)
            {
                if (i > 0 && j > 0 && a[i - 1] == b[j - 1])
                {
                    ops.Add(new DiffOp(OpKind.Equal, a[i - 1]));
                    i--; j--;
                }
                else if (j > 0 && (i == 0 || dp[i, j - 1] >= dp[i - 1, j]))
                {
                    ops.Add(new DiffOp(OpKind.Insert, b[j - 1]));
                    j--;
                }
                else
                {
                    ops.Add(new DiffOp(OpKind.Delete, a[i - 1]));
                    i--;
                }
            }
            ops.Reverse();
            return ops;
        }

    /// <summary>Myers 差分，返回最短编辑脚本。空间 O(D²)（保存各层前沿）。</summary>
        internal static List<DiffOp> MyersDiff(IReadOnlyList<string> a, IReadOnlyList<string> b)
        {
            var n = a.Count;
            var m = b.Count;
            var max = n + m;
            var offset = max;
            var v = new int[2 * max + 2];
            var trace = new List<int[]>();

            var found = false;
            for (var d = 0; d <= max; d++)
            {
                var snapshot = new int[2 * max + 2];
                Array.Copy(v, snapshot, v.Length);
                trace.Add(snapshot);

                for (var k = -d; k <= d; k += 2)
                {
                    int x;
                    if (k == -d || (k != d && v[offset + k - 1] < v[offset + k + 1]))
                        x = v[offset + k + 1];              // 向下（插入）
                    else
                        x = v[offset + k - 1] + 1;          // 向右（删除）

                    var y = x - k;
                    while (x < n && y < m && a[x] == b[y]) { x++; y++; }
                    v[offset + k] = x;

                    if (x >= n && y >= m) { found = true; break; }
                }

                if (found) break;
            }

            // 回溯
            var ops = new List<DiffOp>();
            var cx = n;
            var cy = m;
            for (var d = trace.Count - 1; d >= 0; d--)
            {
                var snapshot = trace[d];
                var k = cx - cy;
                int prevK;
                if (k == -d || (k != d && snapshot[offset + k - 1] < snapshot[offset + k + 1]))
                    prevK = k + 1;
                else
                    prevK = k - 1;

                var prevX = d == 0 ? 0 : snapshot[offset + prevK];
                var prevY = prevX - prevK;

                while (cx > prevX && cy > prevY)
                {
                    ops.Add(new DiffOp(OpKind.Equal, a[cx - 1]));
                    cx--; cy--;
                }

                if (d > 0)
                {
                    if (cx == prevX)
                    {
                        ops.Add(new DiffOp(OpKind.Insert, b[cy - 1]));
                        cy--;
                    }
                    else
                    {
                        ops.Add(new DiffOp(OpKind.Delete, a[cx - 1]));
                        cx--;
                    }
                }
            }

            ops.Reverse();
            return ops;
        }

    /// <summary>生成 unified diff 行。context 为每块保留的上下文行数。</summary>
        internal static List<string> ToUnifiedDiff(
            string fileName, IReadOnlyList<string> a, IReadOnlyList<string> b, int context)
        {
            var ops = MyersDiff(a, b);
            var lines = new List<string> { $"--- a/{fileName}", $"+++ b/{fileName}" };

            // 给每个操作标上「旧行号 / 新行号」
            var oldNo = new int[ops.Count];
            var newNo = new int[ops.Count];
            var oi = 1;
            var ni = 1;
            for (var i = 0; i < ops.Count; i++)
            {
                oldNo[i] = oi;
                newNo[i] = ni;
                if (ops[i].Kind != OpKind.Insert) oi++;
                if (ops[i].Kind != OpKind.Delete) ni++;
            }

            var changedIdx = Enumerable.Range(0, ops.Count).Where(i => ops[i].Kind != OpKind.Equal).ToList();
            if (changedIdx.Count == 0) return lines;

            // 按 context 把改动聚成块
            var blocks = new List<List<int>>();
            var current = new List<int>();
            foreach (var idx in changedIdx)
            {
                if (current.Count > 0 && idx - current[^1] > context * 2)
                {
                    blocks.Add(current);
                    current = new List<int>();
                }
                current.Add(idx);
            }
            blocks.Add(current);

            foreach (var block in blocks)
            {
                var from = Math.Max(0, block[0] - context);
                var to = Math.Min(ops.Count - 1, block[^1] + context);
                var slice = Enumerable.Range(from, to - from + 1).ToList();

                var oldStart = ops[slice[0]].Kind == OpKind.Insert ? oldNo[slice[0]] - 1 : oldNo[slice[0]];
                var newStart = ops[slice[0]].Kind == OpKind.Delete ? newNo[slice[0]] - 1 : newNo[slice[0]];
                var oldCount = slice.Count(i => ops[i].Kind != OpKind.Insert);
                var newCount = slice.Count(i => ops[i].Kind != OpKind.Delete);

                lines.Add($"@@ -{oldStart},{oldCount} +{newStart},{newCount} @@");
                foreach (var i in slice)
                {
                    var prefix = ops[i].Kind switch
                    {
                        OpKind.Delete => "-",
                        OpKind.Insert => "+",
                        _ => " ",
                    };
                    lines.Add(prefix + ops[i].Text);
                }
            }

            return lines;
        }

    internal static string Summarize(IReadOnlyList<DiffOp> ops)
        {
            var eq = ops.Count(o => o.Kind == OpKind.Equal);
            var del = ops.Count(o => o.Kind == OpKind.Delete);
            var ins = ops.Count(o => o.Kind == OpKind.Insert);
            return $"= {eq}  - {del}  + {ins}";
        }

    internal static (string Old, string New) InlineMark(IReadOnlyList<DiffOp> ops)
        {
            var oldSb = new StringBuilder();
            var newSb = new StringBuilder();
            foreach (var op in ops)
            {
                switch (op.Kind)
                {
                    case OpKind.Equal:
                        oldSb.Append(op.Text);
                        newSb.Append(op.Text);
                        break;
                    case OpKind.Delete:
                        oldSb.Append('[').Append(op.Text).Append(']');
                        break;
                    case OpKind.Insert:
                        newSb.Append('[').Append(op.Text).Append(']');
                        break;
                }
            }
            return (oldSb.ToString(), newSb.ToString());
        }

    internal static string[] SplitLines(string text) =>
            text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');

    internal static string Escape(string s) =>
        s.Replace("\r", "\\r").Replace("\n", "\\n").Replace("\t", "\\t");

    internal static string Shorten(string s, int width) =>
        s.Length <= width ? s : s[..(width - 3)] + "...";

    internal static string Pad(string text, int width, bool right = false)
    {
        var display = 0;
        foreach (var c in text) display += c >= 0x2E80 ? 2 : 1;
        var fill = Math.Max(0, width - display);
        return right ? new string(' ', fill) + text : text + new string(' ', fill);
    }

    internal static double Bench(Action body)
        {
            for (var i = 0; i < 3; i++) body();
            var sw = System.Diagnostics.Stopwatch.StartNew();
            body();
            sw.Stop();
            return sw.Elapsed.TotalMilliseconds;
        }
}
