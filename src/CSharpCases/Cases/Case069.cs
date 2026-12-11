namespace CSharpCases.Cases;

/// <summary>
/// 069 报数（约瑟夫环）：n 个人围成一圈，数到 m 的人出列，求出列顺序。
/// 教学点：数组模拟（直观）、Queue 模拟（更贴近语义）、数学递推（O(n) 求最后幸存者）。
/// </summary>
public static class Case069
{
    public static string Number => "069";
    public static string Title => "报数（约瑟夫环）";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();
        const int n = 10;
        const int m = 3;

        sb.AppendLine($"{n} 个人围成一圈，每数到 {m} 出列。");
        sb.AppendLine();

        var order = SimulateByList(n, m);
        sb.AppendLine($"数组模拟出列顺序：{string.Join(" ", order)}");
        sb.AppendLine($"最后留下的人（从 1 编号）：{order[^1]}");

        var byQueue = SimulateByQueue(n, m);
        sb.AppendLine($"Queue 模拟一致：{order.SequenceEqual(byQueue)}");

        sb.AppendLine();
        sb.AppendLine("数学递推（O(n) 时间、O(1) 空间求最后幸存者，不需要模拟）：");
        foreach (var total in new[] { 5, 10, 20, 41 })
            sb.AppendLine($"  n={total,2}, m=3 → 幸存者位置 {LastSurvivor(total, 3)}（0 基索引）");

        sb.AppendLine();
        sb.AppendLine("经典背景：约瑟夫和 40 个同伴，报数到 3 自尽，最后活下来的两个位置是 31 与 16（1 基）。");
        sb.AppendLine($"  验证 n=41, m=3 的 1 基幸存者 = {LastSurvivor(41, 3) + 1}");

        return sb.ToString().TrimEnd();
    }

    /// <summary>用 List 模拟，每次 RemoveAt（O(n²) 但直观）。</summary>
    internal static List<int> SimulateByList(int n, int m)
    {
        var circle = Enumerable.Range(1, n).ToList();
        var result = new List<int>();
        var index = 0;
        while (circle.Count > 0)
        {
            index = (index + m - 1) % circle.Count;
            result.Add(circle[index]);
            circle.RemoveAt(index);
        }
        return result;
    }

    /// <summary>用 Queue 模拟：前 m-1 个移到队尾，第 m 个出列。</summary>
    internal static List<int> SimulateByQueue(int n, int m)
    {
        var q = new Queue<int>(Enumerable.Range(1, n));
        var result = new List<int>();
        while (q.Count > 0)
        {
            for (var i = 0; i < m - 1; i++) q.Enqueue(q.Dequeue());
            result.Add(q.Dequeue());
        }
        return result;
    }

    /// <summary>递推：f(1)=0，f(i)=(f(i-1)+m)%i，结果为 0 基索引。</summary>
    internal static int LastSurvivor(int n, int m)
    {
        var f = 0;
        for (var i = 2; i <= n; i++) f = (f + m) % i;
        return f;
    }
}
