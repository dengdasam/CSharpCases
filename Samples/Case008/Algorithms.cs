using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 008 题 · 九九乘法表
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case008;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case008
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        ShowCaptured(sb, "完整下三角（9×9）：");
        for (var i = 1; i <= 9; i++)
        {
            for (var j = 1; j <= i; j++)
                WriteCaptured(sb, $"{j}×{i}={i * j}".PadRight(7));
            ShowCaptured(sb);
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "用插值对齐语法 {:宽度} 排版（左对齐），只打印 1~5：");
        for (var i = 1; i <= 5; i++)
        {
            var cells = new List<string>();
            for (var j = 1; j <= i; j++) cells.Add($"{j}×{i}={i * j}");
            ShowCaptured(sb, string.Join("  ", cells.Select(c => c.PadRight(7))));
        }

        ShowCaptured(sb);
        ShowCaptured(sb, $"口诀条目数：{Enumerable.Range(1, 9).Sum(i => i)} 条（1+2+...+9）");
    }
}
