using System.Runtime.InteropServices;

namespace CSharpCases.Cases;

/// <summary>
/// 067 交换位置：把列表/数组里两个位置的元素互换。
/// 教学点：元组解构交换（最干净）、ref 局部引用（C# 7.3+）、
/// Interlocked.Exchange（多线程原子交换，普通交换在并发下会丢更新）。
/// </summary>
public static class Case067
{
    public static string Number => "067";
    public static string Title => "交换位置";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        var list = new List<string> { "A", "B", "C", "D", "E" };
        sb.AppendLine($"原列表：[{string.Join(", ", list)}]");
        sb.AppendLine();

        SwapByTuple(list, 0, 4);
        sb.AppendLine($"元组解构交换 0 与 4：[{string.Join(", ", list)}]");

        SwapByRef(list, 1, 3);
        sb.AppendLine($"ref 局部引用交换 1 与 3：[{string.Join(", ", list)}]");

        var arr = new[] { 10, 20, 30 };
        SwapArray(arr, 0, 2);
        sb.AppendLine($"数组交换：[{string.Join(", ", arr)}]");

        sb.AppendLine();
        sb.AppendLine("并发场景：普通交换在竞态下会丢更新，用 Interlocked.Exchange");
        var atom = 1;
        var old = Interlocked.Exchange(ref atom, 2);
        sb.AppendLine($"  Interlocked.Exchange(ref x, 2) → 旧值 {old}，新值 {atom}（整个读改写是一步原子操作）");

        sb.AppendLine();
        sb.AppendLine("三种写法的取舍：");
        sb.AppendLine("  (list[i], list[j]) = (list[j], list[i]);   ← 最简洁，绝大多数场景就用这个");
        sb.AppendLine("  ref var a = ref list[i]; ...               ← 避免重复下标运算（含结构体时省一次拷贝）");
        sb.AppendLine("  Interlocked.Exchange                      ← 多线程共享字段的唯一正确做法");

        return sb.ToString().TrimEnd();
    }

    internal static void SwapByTuple<T>(List<T> list, int i, int j) =>
        (list[i], list[j]) = (list[j], list[i]);

    internal static void SwapByRef<T>(List<T> list, int i, int j)
    {
        ref var a = ref CollectionsMarshal.AsSpan(list)[i];   // List<T> 元素不能用 ref 直接取，先转 Span
        ref var b = ref CollectionsMarshal.AsSpan(list)[j];
        (a, b) = (b, a);
    }

    internal static void SwapArray<T>(T[] array, int i, int j) =>
        (array[i], array[j]) = (array[j], array[i]);
}
