using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 005 题 · 三数排序
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case005;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case005
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        (int A, int B, int C)[] samples =
        [
            (3, 1, 2), (9, 9, 1), (-5, 0, 7), (100, 2, 50), (4, 4, 4),
        ];

        foreach (var (a, b, c) in samples)
        {
            var manual = BubbleSort([a, b, c]);
            var builtin = new[] { a, b, c };
            Array.Sort(builtin);
            var linq = new[] { a, b, c }.OrderBy(x => x).ToArray();

            var same = manual.SequenceEqual(builtin) && builtin.SequenceEqual(linq);
            ShowCaptured(sb, $"{a,4}, {b,4}, {c,4}  →  手写 [{string.Join(", ", manual)}]   内置 [{string.Join(", ", builtin)}]   LINQ [{string.Join(", ", linq)}]   {(same ? "✓" : "✗")}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "手写冒泡做 n-1 轮，每轮把最大值冒到末尾；Array.Sort 是内省排序（O(n log n)）。");
    }

    internal static int[] BubbleSort(int[] src)
        {
            var a = (int[])src.Clone();
            for (var i = 0; i < a.Length - 1; i++)
            for (var j = 0; j < a.Length - 1 - i; j++)
                if (a[j] > a[j + 1]) (a[j], a[j + 1]) = (a[j + 1], a[j]);
            return a;
        }
}
