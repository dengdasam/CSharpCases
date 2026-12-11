using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 001 题 · 数字组合
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case001;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case001
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();
        var numbers = new List<int>();

        // 最直白的写法：三重循环 + 跳过重复
        for (var i = 1; i <= 4; i++)
        for (var j = 1; j <= 4; j++)
        for (var k = 1; k <= 4; k++)
        {
            if (i == j || j == k || i == k) continue;
            numbers.Add(i * 100 + j * 10 + k);
        }

        ShowCaptured(sb, "三重循环筛出的三位数：");
        ShowCaptured(sb, string.Join(" ", numbers));
        ShowCaptured(sb);

        // 换一种思路做交叉校验：HashSet 去重后计数
        var distinct = numbers.ToHashSet();
        ShowCaptured(sb, $"共 {distinct.Count} 个（应为 4 × 3 × 2 = 24）");
    }
}
