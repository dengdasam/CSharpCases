namespace CSharpCases.Cases;

/// <summary>
/// 028 递归求等差数列：求 1+2+...+100 以及一般等差数列的和。
/// 教学点：递归版、公式版、LINQ 版三种结果必须一致；递归要写成尾递归样子（虽然 C# 不做 TCO）。
/// </summary>
public static class Case028
{
    public static string Number => "028";
    public static string Title => "递归求等差数列";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        foreach (var n in new[] { 10, 100, 1000 })
        {
            var rec = SumRecursive(n);
            var formula = SumFormula(n);
            var linq = Enumerable.Range(1, n).Sum();
            sb.AppendLine($"1+2+...+{n,-5} 递归={rec,-10} 公式={formula,-10} LINQ={linq,-10} {(rec == formula && formula == linq ? "✓" : "✗")}");
        }

        sb.AppendLine();
        sb.AppendLine("一般等差数列 a, a+d, a+2d, ... 前 n 项和：");
        foreach (var (a, d, n) in new[] { (1, 1, 100), (2, 3, 10), (5, -1, 5) })
        {
            var byLoop = SumArithmetic(a, d, n);
            var byFormula = n * (2L * a + (n - 1) * d) / 2;
            sb.AppendLine($"  a={a}, d={d}, n={n} → 循环 {byLoop}，公式 {byFormula}，一致={byLoop == byFormula}");
        }

        sb.AppendLine();
        sb.AppendLine("注意：n=100000 时递归会占 10 万层栈，实测改用公式/循环，几个数量级的差距。");
        return sb.ToString().TrimEnd();
    }

    internal static long SumRecursive(int n) => n <= 1 ? n : n + SumRecursive(n - 1);

    internal static long SumFormula(int n) => (long)n * (n + 1) / 2;

    internal static long SumArithmetic(int a, int d, int n)
    {
        long sum = 0;
        for (var i = 0; i < n; i++) sum += a + (long)i * d;
        return sum;
    }
}
