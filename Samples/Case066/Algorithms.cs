using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 066 题 · 三数排序（比较交换法）
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case066;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case066
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();
        ShowCaptured(sb, "三个数排序的「3 次比较」最优解（不只是调用 Sort）：");
        ShowCaptured(sb);

        (int A, int B, int C)[] samples = [(3, 1, 2), (9, 1, 9), (-1, -5, 0), (7, 7, 7)];
        foreach (var (a, b, c) in samples)
        {
            var (x, y, z) = Sort3(a, b, c);
            var check = new[] { a, b, c };
            Array.Sort(check);
            var ok = x == check[0] && y == check[1] && z == check[2];
            ShowCaptured(sb, $"  ({a}, {b}, {c}) → ({x}, {y}, {z})   与 Array.Sort 一致={ok}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "思路（3 次比较必能排出 3 个元素）：");
        ShowCaptured(sb, "  if (a > b) swap(a,b)    // 保证 a ≤ b");
        ShowCaptured(sb, "  if (a > c) swap(a,c)    // 保证 a 是三者最小");
        ShowCaptured(sb, "  if (b > c) swap(b,c)    // 保证 b ≤ c，排序完成");
        ShowCaptured(sb);
        ShowCaptured(sb, "关于原题重复：005 与 066 都是「三数排序」，本题侧重比较次数与交换过程，");
        ShowCaptured(sb, "005 侧重「手写 vs 内置 vs LINQ」三种工具链的对照，两者互补。");
    }

    /// <summary>3 次比较完成三数排序，返回升序元组。</summary>
        internal static (int A, int B, int C) Sort3(int a, int b, int c)
        {
            if (a > b) (a, b) = (b, a);
            if (a > c) (a, c) = (c, a);
            if (b > c) (b, c) = (c, b);
            return (a, b, c);
        }
}
