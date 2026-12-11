using System.Runtime.InteropServices;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 067 题 · 交换位置
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case067;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case067
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        var list = new List<string> { "A", "B", "C", "D", "E" };
        ShowCaptured(sb, $"原列表：[{string.Join(", ", list)}]");
        ShowCaptured(sb);

        SwapByTuple(list, 0, 4);
        ShowCaptured(sb, $"元组解构交换 0 与 4：[{string.Join(", ", list)}]");

        SwapByRef(list, 1, 3);
        ShowCaptured(sb, $"ref 局部引用交换 1 与 3：[{string.Join(", ", list)}]");

        var arr = new[] { 10, 20, 30 };
        SwapArray(arr, 0, 2);
        ShowCaptured(sb, $"数组交换：[{string.Join(", ", arr)}]");

        ShowCaptured(sb);
        ShowCaptured(sb, "并发场景：普通交换在竞态下会丢更新，用 Interlocked.Exchange");
        var atom = 1;
        var old = Interlocked.Exchange(ref atom, 2);
        ShowCaptured(sb, $"  Interlocked.Exchange(ref x, 2) → 旧值 {old}，新值 {atom}（整个读改写是一步原子操作）");

        ShowCaptured(sb);
        ShowCaptured(sb, "三种写法的取舍：");
        ShowCaptured(sb, "  (list[i], list[j]) = (list[j], list[i]);   ← 最简洁，绝大多数场景就用这个");
        ShowCaptured(sb, "  ref var a = ref list[i]; ...               ← 避免重复下标运算（含结构体时省一次拷贝）");
        ShowCaptured(sb, "  Interlocked.Exchange                      ← 多线程共享字段的唯一正确做法");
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
