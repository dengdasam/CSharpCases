using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 022 题 · 比赛对手
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case022;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case022
{
    public static void Run()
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

        ShowCaptured(sb, "满足条件的对阵表：");
        foreach (var (a, b, c) in solutions)
            ShowCaptured(sb, $"  甲 vs {a}   乙 vs {b}   丙 vs {c}");

        ShowCaptured(sb);
        ShowCaptured(sb, $"解的数量：{solutions.Count}（唯一解应为 甲=Z 乙=X 丙=Y）");

        ShowCaptured(sb);
        ShowCaptured(sb, "约束回顾：三队对手两两不同；甲≠X；丙≠X 且 丙≠Z。");
        ShowCaptured(sb, "用排列枚举（3! = 6 种）再筛选也可以，但三重循环 + continue 更贴近原题思路。");
    }
}
