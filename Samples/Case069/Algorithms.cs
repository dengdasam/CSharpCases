using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 069 题 · 报数（约瑟夫环）
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case069;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case069
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();
        const int n = 10;
        const int m = 3;

        ShowCaptured(sb, $"{n} 个人围成一圈，每数到 {m} 出列。");
        ShowCaptured(sb);

        var order = SimulateByList(n, m);
        ShowCaptured(sb, $"数组模拟出列顺序：{string.Join(" ", order)}");
        ShowCaptured(sb, $"最后留下的人（从 1 编号）：{order[^1]}");

        var byQueue = SimulateByQueue(n, m);
        ShowCaptured(sb, $"Queue 模拟一致：{order.SequenceEqual(byQueue)}");

        ShowCaptured(sb);
        ShowCaptured(sb, "数学递推（O(n) 时间、O(1) 空间求最后幸存者，不需要模拟）：");
        foreach (var total in new[] { 5, 10, 20, 41 })
            ShowCaptured(sb, $"  n={total,2}, m=3 → 幸存者位置 {LastSurvivor(total, 3)}（0 基索引）");

        ShowCaptured(sb);
        ShowCaptured(sb, "经典背景：约瑟夫和 40 个同伴，报数到 3 自尽，最后活下来的两个位置是 31 与 16（1 基）。");
        ShowCaptured(sb, $"  验证 n=41, m=3 的 1 基幸存者 = {LastSurvivor(41, 3) + 1}");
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
