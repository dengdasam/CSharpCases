namespace CSharpCases.Cases;

/// <summary>
/// 003 完全平方数：一个整数加 100 后是完全平方数，再加 268 仍是完全平方数，求该数。
/// 教学点：判断完全平方数的两种写法 —— 浮点 sqrt 回代 vs Math.Sqrt 截断后自乘比较。
/// </summary>
public static class Case003
{
    public static string Number => "003";
    public static string Title => "完全平方数";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();
        var hits = new List<long>();

        for (long n = -100; n <= 100_000 && hits.Count < 6; n++)
        {
            if (IsPerfectSquare(n + 100) && IsPerfectSquare(n + 268))
                hits.Add(n);
        }

        sb.AppendLine("满足 n+100 与 n+268 都是完全平方数的 n：");
        sb.AppendLine(string.Join(", ", hits));
        sb.AppendLine();

        // 交叉校验：解方程 (a²-100)+268 = b² → b² - a² = 168，可反推
        foreach (var n in hits)
        {
            var a = (long)Math.Sqrt(n + 100);
            var b = (long)Math.Sqrt(n + 268);
            sb.AppendLine($"n={n,3}  (n+100)={n + 100,6}= {a}²   (n+268)={n + 268,6}= {b}²");
        }

        return sb.ToString().TrimEnd();
    }

    /// <summary>用整数运算判定，避免浮点误差：截断后自乘回代。</summary>
    internal static bool IsPerfectSquare(long x)
    {
        if (x < 0) return false;
        var r = (long)Math.Sqrt(x);
        // Math.Sqrt 对大数可能差 1，两侧都验
        return r * r == x || (r + 1) * (r + 1) == x;
    }
}
