namespace CSharpCases.Cases;

/// <summary>
/// 044 矩阵相加：两个二维数组逐元素相加。
/// 教学点：int[,] 用 GetLength(dim) 取维度、不能用 Length 当行列数；
/// 行列数不一致时必须显式校验，别指望运行时帮你挡。
/// </summary>
public static class Case044
{
    public static string Number => "044";
    public static string Title => "矩阵相加";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();
        int[,] a =
        {
            { 1, 2, 3 },
            { 4, 5, 6 },
        };
        int[,] b =
        {
            { 10, 20, 30 },
            { 40, 50, 60 },
        };

        sb.AppendLine("矩阵 A：");
        sb.AppendLine(Print(a));
        sb.AppendLine("矩阵 B：");
        sb.AppendLine(Print(b));

        var sum = Add(a, b);
        sb.AppendLine("A + B：");
        sb.AppendLine(Print(sum));

        sb.AppendLine();
        sb.AppendLine($"维度：A 是 {a.GetLength(0)}×{a.GetLength(1)}，a.Length = {a.Length}（元素总数，不是行数！）");

        // 尺寸不符时必须显式抛异常
        int[,] c = { { 1, 2 }, { 3, 4 }, { 5, 6 } };
        try
        {
            Add(a, c);
        }
        catch (ArgumentException ex)
        {
            sb.AppendLine($"尺寸不匹配时抛异常：{ex.Message}");
        }

        return sb.ToString().TrimEnd();
    }

    internal static int[,] Add(int[,] x, int[,] y)
    {
        if (x.GetLength(0) != y.GetLength(0) || x.GetLength(1) != y.GetLength(1))
            throw new ArgumentException($"矩阵尺寸不一致：{x.GetLength(0)}×{x.GetLength(1)} vs {y.GetLength(0)}×{y.GetLength(1)}");

        var rows = x.GetLength(0);
        var cols = x.GetLength(1);
        var result = new int[rows, cols];
        for (var i = 0; i < rows; i++)
        for (var j = 0; j < cols; j++)
            result[i, j] = x[i, j] + y[i, j];
        return result;
    }

    internal static string Print(int[,] m)
    {
        var sb = new System.Text.StringBuilder();
        for (var i = 0; i < m.GetLength(0); i++)
        {
            sb.Append("  ");
            for (var j = 0; j < m.GetLength(1); j++) sb.Append($"{m[i, j],5}");
            sb.AppendLine();
        }
        return sb.ToString().TrimEnd();
    }
}
