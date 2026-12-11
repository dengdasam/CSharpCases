namespace CSharpCases.Cases;

/// <summary>
/// 008 九九乘法表：输出下三角口诀表。
/// 教学点：嵌套循环 + 对齐控制；用插值字符串的对齐语法代替 Python 的 format。
/// </summary>
public static class Case008
{
    public static string Number => "008";
    public static string Title => "九九乘法表";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        sb.AppendLine("完整下三角（9×9）：");
        for (var i = 1; i <= 9; i++)
        {
            for (var j = 1; j <= i; j++)
                sb.Append($"{j}×{i}={i * j}".PadRight(7));
            sb.AppendLine();
        }

        sb.AppendLine();
        sb.AppendLine("用插值对齐语法 {:宽度} 排版（左对齐），只打印 1~5：");
        for (var i = 1; i <= 5; i++)
        {
            var cells = new List<string>();
            for (var j = 1; j <= i; j++) cells.Add($"{j}×{i}={i * j}");
            sb.AppendLine(string.Join("  ", cells.Select(c => c.PadRight(7))));
        }

        sb.AppendLine();
        sb.AppendLine($"口诀条目数：{Enumerable.Range(1, 9).Sum(i => i)} 条（1+2+...+9）");
        return sb.ToString().TrimEnd();
    }
}
