namespace CSharpCases.Cases;

/// <summary>
/// 022 比赛对手：甲乙丙三队，甲说不是 A 对手，丙说不是 A、C 对手，编程列出对阵表。
/// 教学点：三重循环 + 约束剪枝；用 char 做选手代号，用 HashSet 校验一一对应。
/// </summary>
public static class Case022
{
    public static string Number => "022";
    public static string Title => "比赛对手";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        var solutions = new List<(char A, char B, char C)>();

        for (var x = 'X'; x <= 'Z'; x++)     // 甲
        for (var y = 'X'; y <= 'Z'; y++)     // 乙
        for (var z = 'X'; z <= 'Z'; z++)     // 丙
        {
            if (x == y || y == z || x == z) continue;   // 对手互不相同
            if (x == 'X') continue;                     // 甲不是 X（原题：甲说与 X 打）
            if (z == 'X' || z == 'Z') continue;         // 丙不是 X 也不是 Z
            solutions.Add((x, y, z));
        }

        sb.AppendLine("满足条件的对阵表：");
        foreach (var (a, b, c) in solutions)
            sb.AppendLine($"  甲 vs {a}   乙 vs {b}   丙 vs {c}");

        sb.AppendLine();
        sb.AppendLine($"解的数量：{solutions.Count}（唯一解应为 甲=Z 乙=X 丙=Y）");

        sb.AppendLine();
        sb.AppendLine("约束回顾：三队对手两两不同；甲≠X；丙≠X 且 丙≠Z。");
        sb.AppendLine("用排列枚举（3! = 6 种）再筛选也可以，但三重循环 + continue 更贴近原题思路。");
        return sb.ToString().TrimEnd();
    }
}
