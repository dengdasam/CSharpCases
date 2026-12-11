using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 038 题 · 矩阵对角线之和
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case038;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case038
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();
        int[,] m =
        {
            { 1, 2, 3 },
            { 4, 5, 6 },
            { 7, 8, 9 },
        };

        ShowCaptured(sb, "矩阵：");
        for (var i = 0; i < 3; i++)
            ShowCaptured(sb, "  " + string.Join("  ", Enumerable.Range(0, 3).Select(j => m[i, j].ToString().PadLeft(2))));

        var main = Enumerable.Range(0, 3).Sum(i => m[i, i]);
        var anti = Enumerable.Range(0, 3).Sum(i => m[i, 2 - i]);
        var both = main + anti;                     // 中心元素重复算
        var distinct = main + anti - m[1, 1];       // 去重后

        ShowCaptured(sb);
        ShowCaptured(sb, $"主对角线 {string.Join(" + ", Enumerable.Range(0, 3).Select(i => m[i, i]))} = {main}");
        ShowCaptured(sb, $"副对角线 {string.Join(" + ", Enumerable.Range(0, 3).Select(i => m[i, 2 - i]))} = {anti}");
        ShowCaptured(sb, $"两对角线之和（含重复中心）= {both}");
        ShowCaptured(sb, $"去重后（中心 m[1,1]={m[1, 1]} 只算一次）= {distinct}");

        ShowCaptured(sb);
        ShowCaptured(sb, "int[,] 与 int[][] 的区别：");
        ShowCaptured(sb, "  int[,]  矩形数组，各维长度固定，索引 m[i, j]，元素连续存放");
        ShowCaptured(sb, "  int[][] 交错数组，每行长度可以不同，索引 m[i][j]，需分别 new");
        var jagged = new[] { new[] { 1, 2 }, new[] { 3, 4, 5 } };
        ShowCaptured(sb, $"  交错数组示例：{string.Join(" / ", jagged.Select(r => string.Join(",", r)))}（两行长度不同）");
    }
}
