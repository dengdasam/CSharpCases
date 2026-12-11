using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 003 题 · 完全平方数
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case003;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case003
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();
        var hits = new List<long>();

        for (long n = -100; n <= 100_000 && hits.Count < 6; n++)
        {
            if (IsPerfectSquare(n + 100) && IsPerfectSquare(n + 268))
                hits.Add(n);
        }

        ShowCaptured(sb, "满足 n+100 与 n+268 都是完全平方数的 n：");
        ShowCaptured(sb, string.Join(", ", hits));
        ShowCaptured(sb);

        // 交叉校验：解方程 (a²-100)+268 = b² → b² - a² = 168，可反推
        foreach (var n in hits)
        {
            var a = (long)Math.Sqrt(n + 100);
            var b = (long)Math.Sqrt(n + 268);
            ShowCaptured(sb, $"n={n,3}  (n+100)={n + 100,6}= {a}²   (n+268)={n + 268,6}= {b}²");
        }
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
