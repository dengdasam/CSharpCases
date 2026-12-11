using System.Diagnostics;
using System.Numerics;
using System.Text;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 147 题 · N 皇后
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case147;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case147
{
    public static void Run()
    {
        var sb = new StringBuilder();

        ShowCaptured(sb, "── 1. 问题：N 个皇后互不攻击 ──");
        ShowCaptured(sb, "规则：任意两个皇后不能在同一行、同一列、同一条对角线。");
        ShowCaptured(sb, "关键观察：**每行必须恰好放一个皇后**——所以按行递归，冲突判断只需看列和对角线。");
        ShowCaptured(sb, "这一条观察把搜索空间从 C(n², n) 降到 n!，是整个解法成立的前提。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. N=4 的两个解 ──");
        var solutions4 = SolveNQueens(4);
        ShowCaptured(sb, $"共 {solutions4.Count} 个解：");
        foreach (var sol in solutions4)
        {
            foreach (var line in RenderBoard(sol))
            ShowCaptured(sb, "  " + line);
            ShowCaptured(sb);
        }

        ShowCaptured(sb, "── 3. 全部 N 的解数（经典序列）──");
        ShowCaptured(sb, "  N  解数   说明");
        for (var n = 1; n <= 10; n++)
        {
            var count = CountSolutions(n);
            var note = n switch
            {
                1 => "平凡解",
                2 or 3 => "无解——这两个是最常被忽视的边界",
                _ => "",
            };
            ShowCaptured(sb, $"  {n,2} {count,5}   {note}");
        }
        ShowCaptured(sb, "这个序列是 OEIS A000170。N=2、N=3 无解是个必须知道的坑。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 三个位掩码怎么工作 ──");
        ShowCaptured(sb, "用 N=4、已在前两行放下 (0,1) 和 (1,3) 的情况举例：");
        foreach (var line in ExplainBitmasks(4))
        ShowCaptured(sb, "  " + line);

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 位运算的核心三行 ──");
        ShowCaptured(sb, "  int available = ~(cols | diag1 | diag2) & mask;   // 本行可放的位置");
        ShowCaptured(sb, "  int bit = available & -available;                 // 取最低位的 1（= 最左可放列）");
        ShowCaptured(sb, "  dfs(cols | bit, (diag1 | bit) << 1, (diag2 | bit) >> 1);");
        ShowCaptured(sb, "`x & -x` 是取最低位 1 的经典技巧（lowbit），在树状数组、状态压缩 DP 里到处都是。");
        ShowCaptured(sb, "diag1 左移、diag2 右移——因为每往下一行，对角线在列方向各偏移一格。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. N=6 的全部 4 个解 ──");
        var solutions6 = SolveNQueens(6);
        ShowCaptured(sb, $"共 {solutions6.Count} 个解。抽第一个看看：");
        foreach (var line in RenderBoard(solutions6[0]))
        ShowCaptured(sb, "  " + line);
        ShowCaptured(sb, $"（其余解：{string.Join("；", solutions6.Skip(1).Select(s => string.Join(",", s.Select(c => c + 1))))}）");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 位运算 vs 数组标记：性能对照 ──");
        const int perfN = 12;
        var sw = Stopwatch.StartNew();
        var bitCount = CountSolutions(perfN);
        var tBit = sw.Elapsed.TotalMilliseconds;

        sw.Restart();
        var arrCount = CountSolutionsArray(perfN);
        var tArr = sw.Elapsed.TotalMilliseconds;

        ShowCaptured(sb, $"  N = {perfN}：");
        ShowCaptured(sb, $"    位运算版  {tBit,8:F1} ms   解数 {bitCount}");
        ShowCaptured(sb, $"    数组标记版 {tArr,8:F1} ms   解数 {arrCount}");
        ShowCaptured(sb, $"    加速比 {tArr / Math.Max(tBit, 0.001):F2}×，结果一致：{bitCount == arrCount}");
        ShowCaptured(sb, "位运算赢在「一次整数与运算代替三次数组访问」，且整个状态装在一个寄存器里。");
        ShowCaptured(sb, "N 越大差距越明显——N=13 时位运算版通常还能在百毫秒内跑完。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 位运算的几个易错点 ──");
        var rows = new (string Pitfall, string Detail, string Fix)[]
        {
            ("忘了 & mask", "C# 的 int 是 32 位有符号", "用 ~(...) 后必须 & ((1<<n)-1) "),
            ("对角线移位方向搞反", "diag1 左移、diag2 右移", "画格子验证：往下一行，主对角线右移"),
            ("边界 N=32", "1 << 32 在 int 里溢出", "N ≤ 31 时用 int，更大要换 long/BigInteger"),
            ("行列号搞混", "board[r] = c 还是 board[c] = r", "统一约定：board[行] = 列"),
        };
        ShowCaptured(sb, string.Format("{0,-20}{1,-30}{2}", "坑", "现象", "修法"));
        foreach (var (p, d, f) in rows)
        ShowCaptured(sb, string.Format("{0,-20}{1,-30}{2}", p, d, f));

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 一句忠告 ──");
        ShowCaptured(sb, "面试写 N 皇后，先写数组标记版（能跑、好懂），说明「位运算可以进一步优化」；");
        ShowCaptured(sb, "只有在明确要求性能时才写位运算版——因为位运算版一旦写错，调试成本远高于数组版。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 10. 一句话总结 ──");
        ShowCaptured(sb, "N 皇后 = 按行回溯 + 三组冲突标记。位运算是把「三组 bool 数组」压进 1 个整数，");
        ShowCaptured(sb, "省的是常数不是复杂度——真正的剪枝来自「每行只放一个」这条观察。");
    }

    /// <summary>求 N 皇后的所有解，每个解是 board[行] = 列。</summary>
        internal static List<int[]> SolveNQueens(int n)
        {
            var result = new List<int[]>();
            var board = new int[n];
            Dfs(0, 0, 0, 0);
            return result;

            void Dfs(int row, int cols, int diag1, int diag2)
            {
                if (row == n)
                {
                    result.Add((int[])board.Clone());
                    return;
                }
                var mask = (1 << n) - 1;
                var available = ~(cols | diag1 | diag2) & mask;
                while (available != 0)
                {
                    var bit = available & -available;          // 取最低位 1
                    available ^= bit;                          // 清掉这一位
                    board[row] = BitOperations.TrailingZeroCount(bit);
                    Dfs(row + 1, cols | bit, (diag1 | bit) << 1, (diag2 | bit) >> 1);
                }
            }
        }

    internal static int CountSolutions(int n)
        {
            var count = 0;
            var mask = (1 << n) - 1;
            Dfs(0, 0, 0, 0);
            return count;

            void Dfs(int row, int cols, int diag1, int diag2)
            {
                if (row == n) { count++; return; }
                var available = ~(cols | diag1 | diag2) & mask;
                while (available != 0)
                {
                    var bit = available & -available;
                    available ^= bit;
                    Dfs(row + 1, cols | bit, (diag1 | bit) << 1, (diag2 | bit) >> 1);
                }
            }
        }

    /// <summary>数组标记版，仅用于性能对照。</summary>
        internal static int CountSolutionsArray(int n)
        {
            var count = 0;
            var colUsed = new bool[n];
            var d1Used = new bool[2 * n];
            var d2Used = new bool[2 * n];
            Dfs(0);
            return count;

            void Dfs(int row)
            {
                if (row == n) { count++; return; }
                for (var c = 0; c < n; c++)
                {
                    var d1 = row + c;
                    var d2 = row - c + n;
                    if (colUsed[c] || d1Used[d1] || d2Used[d2]) continue;
                    colUsed[c] = d1Used[d1] = d2Used[d2] = true;
                    Dfs(row + 1);
                    colUsed[c] = d1Used[d1] = d2Used[d2] = false;
                }
            }
        }

    internal static List<string> RenderBoard(int[] queens)
        {
            var n = queens.Length;
            var lines = new List<string>();
            for (var r = 0; r < n; r++)
            {
                var cells = new char[n];
                for (var c = 0; c < n; c++) cells[c] = queens[r] == c ? '♛' : '·';
                lines.Add(string.Join(" ", cells));
            }
            return lines;
        }

    /// <summary>展示 (0,1)、(1,3) 两行已放后各掩码的二进制形态。</summary>
        internal static List<string> ExplainBitmasks(int n)
        {
            var lines = new List<string>();
            var mask = (1 << n) - 1;
            int cols = 0, diag1 = 0, diag2 = 0;
            var placed = new (int Row, int Col)[] { (0, 1), (1, 3) };
            foreach (var (row, col) in placed)
            {
                var bit = 1 << col;
                cols |= bit;
                diag1 = (diag1 | bit) << 1;
                diag2 = (diag2 | bit) >> 1;
                lines.Add($"放完第 {row} 行到第 {col} 列后：");
                lines.Add($"  cols  = {ToBits(cols, n)}  ({cols})  ← 第 {col} 列被占");
                lines.Add($"  diag1 = {ToBits(diag1 & mask, n)}  ({(diag1 & mask)})  ← 主对角线，每行左移");
                lines.Add($"  diag2 = {ToBits(diag2 & mask, n)}  ({(diag2 & mask)})  ← 副对角线，每行右移");
            }
            var blocked = (cols | diag1 | diag2) & mask;
            var available = ~blocked & mask;
            lines.Add($"三者合并后本行可放位置：");
    lines.Add($"  blocked   = {ToBits(blocked, n)}");
            lines.Add($"  available = {ToBits(available, n)}  → 可放在第 {(available == 0 ? "无" : string.Join("、", Enumerable.Range(0, n).Where(i => (available & (1 << i)) != 0)))} 列");
            return lines;
        }

    private static string ToBits(int value, int width)
        {
            var chars = new char[width];
            for (var i = 0; i < width; i++) chars[width - 1 - i] = (value & (1 << i)) != 0 ? '1' : '0';
            return new string(chars);
        }
}
