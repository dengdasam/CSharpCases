using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 015 题 · 分数归档
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case015;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case015
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();
        ShowCaptured(sb, "分数    等级（if 版）   等级（switch 版）   一致");

        foreach (var score in new[] { 100, 95, 90, 89, 80, 75, 60, 59, 0, -1, 101 })
        {
            var a = GradeByIf(score);
            var b = GradeBySwitch(score);
            ShowCaptured(sb, $"{score,5}    {a,-10}   {b,-14}  {(a == b ? "✓" : "✗")}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "switch 表达式用关系模式 (>= 90) 和弃元 (_) 兜底，可读性明显好于长 if 链。");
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
