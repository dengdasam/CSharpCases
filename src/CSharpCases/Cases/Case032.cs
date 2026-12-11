namespace CSharpCases.Cases;

/// <summary>
/// 032 反向输出II：把一组数组元素倒序输出。
/// 教学点：Array.Reverse 原地反转 vs Enumerable.Reverse 生成新序列；
/// 原地反转会改调用方的数据，这是最常见的「顺手改坏别人数据」事故源。
/// </summary>
public static class Case032
{
    public static string Number => "032";
    public static string Title => "反向输出II";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        int[] origin = [1, 2, 3, 4, 5];
        sb.AppendLine($"原数组：          [{string.Join(", ", origin)}]");

        // 原地反转：调用方数组被改
        var sameArray = origin;
        Array.Reverse(sameArray);
        sb.AppendLine($"Array.Reverse 后： [{string.Join(", ", origin)}]  ← origin 也被改了（同一个数组）");

        // 非破坏：先复制再反转
        int[] again = [1, 2, 3, 4, 5];
        var copyReversed = (int[])again.Clone();
        Array.Reverse(copyReversed);
        sb.AppendLine($"复制后反转：      [{string.Join(", ", copyReversed)}]  原数组仍是 [{string.Join(", ", again)}]");

        // LINQ：返回延迟序列，不改原数组
        sb.AppendLine($"LINQ Reverse：    [{string.Join(", ", Enumerable.Reverse(again))}]  原数组仍是 [{string.Join(", ", again)}]");

        // Span 版：零分配
        Span<int> span = stackalloc int[5];
        again.AsSpan().CopyTo(span);
        span.Reverse();
        sb.AppendLine($"Span 反转：       [{string.Join(", ", span.ToArray())}]  零堆分配");

        sb.AppendLine();
        sb.AppendLine("选择建议：");
        sb.AppendLine("  · 数组归你独占 → Array.Reverse，原地最快");
        sb.AppendLine("  · 数组是别人的 → Clone 后再反转，或直接用 LINQ");
        sb.AppendLine("  · 高频调用 → Span.Reverse，无 GC 压力");

        return sb.ToString().TrimEnd();
    }
}
