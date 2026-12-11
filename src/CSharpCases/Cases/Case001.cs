using CSharpCases.Core;

namespace CSharpCases.Cases;

/// <summary>
/// 001 数字组合：1/2/3/4 能组成多少个互不相同且无重复数字的三位数，并全部输出。
/// </summary>
public static class Case001
{
    public static string Number => "001";
    public static string Title => "数字组合";

    public static string Run()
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

        sb.AppendLine("三重循环筛出的三位数：");
        sb.AppendLine(string.Join(" ", numbers));
        sb.AppendLine();

        // 换一种思路做交叉校验：HashSet 去重后计数
        var distinct = numbers.ToHashSet();
        sb.AppendLine($"共 {distinct.Count} 个（应为 4 × 3 × 2 = 24）");

        return sb.ToString().TrimEnd();
    }
}
