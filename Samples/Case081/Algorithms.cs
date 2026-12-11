using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 081 题 · 求未知数
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case081;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case081
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        // 原题形式：求 x 使 (x + 3) * 5 - 7 = 58
        ShowCaptured(sb, "方程：(x + 3) × 5 - 7 = 58");
        var bySearch = SolveBySearch();
        ShowCaptured(sb, $"  穷举得 x = {bySearch}");
        var byAlgebra = (58 + 7) / 5 - 3;
        ShowCaptured(sb, $"  代数解 x = {byAlgebra}");
        ShowCaptured(sb, $"  一致：{bySearch == byAlgebra}");

        ShowCaptured(sb);
        ShowCaptured(sb, "二元方程组穷举（x + y = 10, 2x - y = 2）：");
        var pairs = new List<(int X, int Y)>();
        for (var x = -100; x <= 100; x++)
        {
            var y = 10 - x;
            if (2 * x - y == 2) pairs.Add((x, y));
        }
        foreach (var (x, y) in pairs)
            ShowCaptured(sb, $"  x = {x}, y = {y}  → 验证 x+y={x + y}, 2x-y={2 * x - y}");

        ShowCaptured(sb);
        ShowCaptured(sb, "穷举 vs 代数：");
        ShowCaptured(sb, $"  穷举 201 组候选才命中 {pairs.Count} 个解；解空间的规模决定穷举是否可行。");
        ShowCaptured(sb, "  真实工程（约束求解、线性规划）用单纯形法 / SAT 求解器，不是嵌套 for。");

        ShowCaptured(sb);
        ShowCaptured(sb, "溢出示例（checked 让静默溢出变成异常）：");
        try
        {
            var max = int.MaxValue;
            var two = 2;
            var overflow = checked(max * two);
            ShowCaptured(sb, $"  checked(int.MaxValue * 2) = {overflow}");
        }
        catch (OverflowException)
        {
            ShowCaptured(sb, "  checked(int.MaxValue * 2) → OverflowException（而不是静默变负数）");
        }

        var uncheckedValue = new Func<int>(() => { var max = int.MaxValue; var two = 2; return unchecked(max * two); })();
        ShowCaptured(sb, $"  unchecked(int.MaxValue * 2) = {uncheckedValue}（静默回绕，危险）");
    }

    private static int SolveBySearch()
        {
            for (var x = -1000; x <= 1000; x++)
                if ((x + 3) * 5 - 7 == 58) return x;
            return int.MinValue;
        }
}
