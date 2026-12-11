namespace CSharpCases.Cases;

/// <summary>
/// 023 画菱形：用星号打印一个菱形。
/// 教学点：空格数与星号数的推导；先造行再拼，避免边算边输出时算错缩进。
/// </summary>
public static class Case023
{
    public static string Number => "023";
    public static string Title => "画菱形";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();
        const int n = 7;   // 半高（含中线）

        sb.AppendLine($"n = {n} 的菱形：");
        foreach (var line in Diamond(n)) sb.AppendLine(line);

        sb.AppendLine();
        sb.AppendLine("推导：第 i 行（i 从 1 到 n）空格 = n-i，星号 = 2i-1；下半部分镜像。");
        sb.AppendLine("行数统计：" + Diamond(n).Count);

        sb.AppendLine();
        sb.AppendLine("也可以用 PadLeft 直接对齐：");
        for (var i = 1; i <= n; i++)
            sb.AppendLine(new string('*', 2 * i - 1).PadLeft(n + i - 1));
        return sb.ToString().TrimEnd();
    }

    internal static List<string> Diamond(int n)
    {
        var lines = new List<string>();
        for (var i = 1; i <= n; i++)
            lines.Add(new string(' ', n - i) + new string('*', 2 * i - 1));
        for (var i = n - 1; i >= 1; i--)
            lines.Add(new string(' ', n - i) + new string('*', 2 * i - 1));
        return lines;
    }
}
