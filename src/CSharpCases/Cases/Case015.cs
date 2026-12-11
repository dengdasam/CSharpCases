namespace CSharpCases.Cases;

/// <summary>
/// 015 分数归档：按分数区间给出等级。
/// 教学点：if-else 链 vs C# 8 的 switch 表达式 + 关系模式（>= 90），后者更紧凑且编译期穷尽检查。
/// </summary>
public static class Case015
{
    public static string Number => "015";
    public static string Title => "分数归档";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("分数    等级（if 版）   等级（switch 版）   一致");

        foreach (var score in new[] { 100, 95, 90, 89, 80, 75, 60, 59, 0, -1, 101 })
        {
            var a = GradeByIf(score);
            var b = GradeBySwitch(score);
            sb.AppendLine($"{score,5}    {a,-10}   {b,-14}  {(a == b ? "✓" : "✗")}");
        }

        sb.AppendLine();
        sb.AppendLine("switch 表达式用关系模式 (>= 90) 和弃元 (_) 兜底，可读性明显好于长 if 链。");
        return sb.ToString().TrimEnd();
    }

    internal static string GradeByIf(int score)
    {
        if (score < 0 || score > 100) return "非法分数";
        if (score >= 90) return "A 优秀";
        if (score >= 80) return "B 良好";
        if (score >= 70) return "C 中等";
        if (score >= 60) return "D 及格";
        return "E 不及格";
    }

    internal static string GradeBySwitch(int score) => score switch
    {
        < 0 or > 100 => "非法分数",
        >= 90 => "A 优秀",
        >= 80 => "B 良好",
        >= 70 => "C 中等",
        >= 60 => "D 及格",
        _ => "E 不及格",
    };
}
