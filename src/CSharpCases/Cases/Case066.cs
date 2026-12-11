namespace CSharpCases.Cases;

/// <summary>
/// 066 三数排序（另一写法）：用「比较交换」思路对三个数排序，与 005 对照。
/// 教学点：三次显式比较交换可以做到最少比较次数；也顺便说明 005/066 的重叠关系。
/// </summary>
public static class Case066
{
    public static string Number => "066";
    public static string Title => "三数排序（比较交换法）";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("三个数排序的「3 次比较」最优解（不只是调用 Sort）：");
        sb.AppendLine();

        (int A, int B, int C)[] samples = [(3, 1, 2), (9, 1, 9), (-1, -5, 0), (7, 7, 7)];
        foreach (var (a, b, c) in samples)
        {
            var (x, y, z) = Sort3(a, b, c);
            var check = new[] { a, b, c };
            Array.Sort(check);
            var ok = x == check[0] && y == check[1] && z == check[2];
            sb.AppendLine($"  ({a}, {b}, {c}) → ({x}, {y}, {z})   与 Array.Sort 一致={ok}");
        }

        sb.AppendLine();
        sb.AppendLine("思路（3 次比较必能排出 3 个元素）：");
        sb.AppendLine("  if (a > b) swap(a,b)    // 保证 a ≤ b");
        sb.AppendLine("  if (a > c) swap(a,c)    // 保证 a 是三者最小");
        sb.AppendLine("  if (b > c) swap(b,c)    // 保证 b ≤ c，排序完成");
        sb.AppendLine();
        sb.AppendLine("关于原题重复：005 与 066 都是「三数排序」，本题侧重比较次数与交换过程，");
        sb.AppendLine("005 侧重「手写 vs 内置 vs LINQ」三种工具链的对照，两者互补。");
        return sb.ToString().TrimEnd();
    }

    /// <summary>3 次比较完成三数排序，返回升序元组。</summary>
    internal static (int A, int B, int C) Sort3(int a, int b, int c)
    {
        if (a > b) (a, b) = (b, a);
        if (a > c) (a, c) = (c, a);
        if (b > c) (b, c) = (c, b);
        return (a, b, c);
    }
}
