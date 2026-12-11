namespace CSharpCases.Cases;

/// <summary>
/// 088 打印星号：用嵌套循环打印各种星号图案。
/// 教学点：外层控行、内层控列；先算好每行的空格/星号数再拼，
/// 比边算边打印更容易写对。
/// </summary>
public static class Case088
{
    public static string Number => "088";
    public static string Title => "打印星号";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        sb.AppendLine("1. 直角三角形：");
        foreach (var line in RightTriangle(5)) sb.AppendLine("   " + line);

        sb.AppendLine();
        sb.AppendLine("2. 等腰三角形：");
        foreach (var line in Isosceles(5)) sb.AppendLine("   " + line);

        sb.AppendLine();
        sb.AppendLine("3. 空心正方形（4×4）：");
        foreach (var line in HollowSquare(4)) sb.AppendLine("   " + line);

        sb.AppendLine();
        sb.AppendLine("4. 沙漏：");
        foreach (var line in Hourglass(5)) sb.AppendLine("   " + line);

        sb.AppendLine();
        sb.AppendLine("5. 金字塔（连续星号 + 阶梯）：");
        foreach (var line in Pyramid(5)) sb.AppendLine("   " + line);

        return sb.ToString().TrimEnd();
    }

    internal static List<string> RightTriangle(int n) =>
        Enumerable.Range(1, n).Select(i => new string('*', i)).ToList();

    internal static List<string> Isosceles(int n) =>
        Enumerable.Range(1, n).Select(i => new string(' ', n - i) + new string('*', 2 * i - 1)).ToList();

    internal static List<string> HollowSquare(int n)
    {
        var lines = new List<string>();
        for (var i = 0; i < n; i++)
        {
            if (i == 0 || i == n - 1) lines.Add(new string('*', n));
            else lines.Add("*" + new string(' ', n - 2) + "*");
        }
        return lines;
    }

    internal static List<string> Hourglass(int n)
    {
        var lines = new List<string>();
        for (var i = n; i >= 1; i--) lines.Add(new string(' ', n - i) + new string('*', 2 * i - 1));
        for (var i = 2; i <= n; i++) lines.Add(new string(' ', n - i) + new string('*', 2 * i - 1));
        return lines;
    }

    internal static List<string> Pyramid(int n) =>
        Enumerable.Range(1, n).Select(i => new string(' ', n - i) + string.Concat(Enumerable.Repeat("* ", i))).ToList();
}
