namespace CSharpCases.Cases;

/// <summary>
/// 081 求未知数：解一个多元一次方程组（穷举法）。
/// 教学点：穷举 + 提前剪枝；checked 让溢出显式化；
/// 也说明「穷举能解但慢」——实际问题该用线性代数。
/// </summary>
public static class Case081
{
    public static string Number => "081";
    public static string Title => "求未知数";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        // 原题形式：求 x 使 (x + 3) * 5 - 7 = 58
        sb.AppendLine("方程：(x + 3) × 5 - 7 = 58");
        var bySearch = SolveBySearch();
        sb.AppendLine($"  穷举得 x = {bySearch}");
        var byAlgebra = (58 + 7) / 5 - 3;
        sb.AppendLine($"  代数解 x = {byAlgebra}");
        sb.AppendLine($"  一致：{bySearch == byAlgebra}");

        sb.AppendLine();
        sb.AppendLine("二元方程组穷举（x + y = 10, 2x - y = 2）：");
        var pairs = new List<(int X, int Y)>();
        for (var x = -100; x <= 100; x++)
        {
            var y = 10 - x;
            if (2 * x - y == 2) pairs.Add((x, y));
        }
        foreach (var (x, y) in pairs)
            sb.AppendLine($"  x = {x}, y = {y}  → 验证 x+y={x + y}, 2x-y={2 * x - y}");

        sb.AppendLine();
        sb.AppendLine("穷举 vs 代数：");
        sb.AppendLine($"  穷举 201 组候选才命中 {pairs.Count} 个解；解空间的规模决定穷举是否可行。");
        sb.AppendLine("  真实工程（约束求解、线性规划）用单纯形法 / SAT 求解器，不是嵌套 for。");

        sb.AppendLine();
        sb.AppendLine("溢出示例（checked 让静默溢出变成异常）：");
        try
        {
            var max = int.MaxValue;
            var two = 2;
            var overflow = checked(max * two);
            sb.AppendLine($"  checked(int.MaxValue * 2) = {overflow}");
        }
        catch (OverflowException)
        {
            sb.AppendLine("  checked(int.MaxValue * 2) → OverflowException（而不是静默变负数）");
        }

        var uncheckedValue = new Func<int>(() => { var max = int.MaxValue; var two = 2; return unchecked(max * two); })();
        sb.AppendLine($"  unchecked(int.MaxValue * 2) = {uncheckedValue}（静默回绕，危险）");

        return sb.ToString().TrimEnd();
    }

    private static int SolveBySearch()
    {
        for (var x = -1000; x <= 1000; x++)
            if ((x + 3) * 5 - 7 == 58) return x;
        return int.MinValue;
    }
}
