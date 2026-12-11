namespace CSharpCases.Cases;

/// <summary>
/// 005 三数排序（含原 066）：输入三个整数，从小到大输出。
/// 教学点：手写冒泡、Array.Sort、LINQ OrderBy 三种写法结果一致。
/// </summary>
public static class Case005
{
    public static string Number => "005";
    public static string Title => "三数排序";

    public static string Run()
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
            sb.AppendLine($"{a,4}, {b,4}, {c,4}  →  手写 [{string.Join(", ", manual)}]   内置 [{string.Join(", ", builtin)}]   LINQ [{string.Join(", ", linq)}]   {(same ? "✓" : "✗")}");
        }

        sb.AppendLine();
        sb.AppendLine("手写冒泡做 n-1 轮，每轮把最大值冒到末尾；Array.Sort 是内省排序（O(n log n)）。");
        return sb.ToString().TrimEnd();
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
