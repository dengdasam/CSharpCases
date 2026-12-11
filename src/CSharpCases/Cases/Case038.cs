namespace CSharpCases.Cases;

/// <summary>
/// 038 矩阵对角线之和：求 3×3 矩阵两条对角线元素之和。
/// 教学点：C# 二维数组是 int[,]（矩形），不是 int[][]（数组的数组）；
/// 主对角线 i==j，副对角线 i+j==n-1，中心元素只算一次。
/// </summary>
public static class Case038
{
    public static string Number => "038";
    public static string Title => "矩阵对角线之和";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();
        int[,] m =
        {
            { 1, 2, 3 },
            { 4, 5, 6 },
            { 7, 8, 9 },
        };

        sb.AppendLine("矩阵：");
        for (var i = 0; i < 3; i++)
            sb.AppendLine("  " + string.Join("  ", Enumerable.Range(0, 3).Select(j => m[i, j].ToString().PadLeft(2))));

        var main = Enumerable.Range(0, 3).Sum(i => m[i, i]);
        var anti = Enumerable.Range(0, 3).Sum(i => m[i, 2 - i]);
        var both = main + anti;                     // 中心元素重复算
        var distinct = main + anti - m[1, 1];       // 去重后

        sb.AppendLine();
        sb.AppendLine($"主对角线 {string.Join(" + ", Enumerable.Range(0, 3).Select(i => m[i, i]))} = {main}");
        sb.AppendLine($"副对角线 {string.Join(" + ", Enumerable.Range(0, 3).Select(i => m[i, 2 - i]))} = {anti}");
        sb.AppendLine($"两对角线之和（含重复中心）= {both}");
        sb.AppendLine($"去重后（中心 m[1,1]={m[1, 1]} 只算一次）= {distinct}");

        sb.AppendLine();
        sb.AppendLine("int[,] 与 int[][] 的区别：");
        sb.AppendLine("  int[,]  矩形数组，各维长度固定，索引 m[i, j]，元素连续存放");
        sb.AppendLine("  int[][] 交错数组，每行长度可以不同，索引 m[i][j]，需分别 new");
        var jagged = new[] { new[] { 1, 2 }, new[] { 3, 4, 5 } };
        sb.AppendLine($"  交错数组示例：{string.Join(" / ", jagged.Select(r => string.Join(",", r)))}（两行长度不同）");

        return sb.ToString().TrimEnd();
    }
}
