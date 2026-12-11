using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 032 题 · 反向输出II
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case032;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case032
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        int[] origin = [1, 2, 3, 4, 5];
        ShowCaptured(sb, $"原数组：          [{string.Join(", ", origin)}]");

        // 原地反转：调用方数组被改
        var sameArray = origin;
        Array.Reverse(sameArray);
        ShowCaptured(sb, $"Array.Reverse 后： [{string.Join(", ", origin)}]  ← origin 也被改了（同一个数组）");

        // 非破坏：先复制再反转
        int[] again = [1, 2, 3, 4, 5];
        var copyReversed = (int[])again.Clone();
        Array.Reverse(copyReversed);
        ShowCaptured(sb, $"复制后反转：      [{string.Join(", ", copyReversed)}]  原数组仍是 [{string.Join(", ", again)}]");

        // LINQ：返回延迟序列，不改原数组
        ShowCaptured(sb, $"LINQ Reverse：    [{string.Join(", ", Enumerable.Reverse(again))}]  原数组仍是 [{string.Join(", ", again)}]");

        // Span 版：零分配
        Span<int> span = stackalloc int[5];
        again.AsSpan().CopyTo(span);
        span.Reverse();
        ShowCaptured(sb, $"Span 反转：       [{string.Join(", ", span.ToArray())}]  零堆分配");

        ShowCaptured(sb);
        ShowCaptured(sb, "选择建议：");
        ShowCaptured(sb, "  · 数组归你独占 → Array.Reverse，原地最快");
        ShowCaptured(sb, "  · 数组是别人的 → Clone 后再反转，或直接用 LINQ");
        ShowCaptured(sb, "  · 高频调用 → Span.Reverse，无 GC 压力");
    }
}
