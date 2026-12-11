using System.Diagnostics;
using System.Text;

namespace CSharpCases.Cases;

/// <summary>
/// 084 / 086 连接字符串（含原题 086「连接字符串II」）。
/// 教学点：`+` 在循环里 O(n²) 分配；StringBuilder 是可变缓冲；
/// string.Join / string.Concat 对已知集合最快；插值字符串在少量拼接时是零成本包装。
/// 本机实测给出量级对比。
/// </summary>
public static class Case084
{
    private const int N = 20_000;

    public static string Number => "084";
    public static string Title => "连接字符串（含 086）";

    public static string Run()
    {
        var sb = new StringBuilder();
        var parts = Enumerable.Range(1, N).Select(i => i.ToString()).ToArray();

        sb.AppendLine($"拼接 {N:N0} 个短字符串，四种方式耗时：");
        sb.AppendLine();

        var t1 = Measure(() =>
        {
            var s = "";
            foreach (var p in parts) s += p;
            return s.Length;
        });
        sb.AppendLine($"  s += p（循环内加号）    {t1,9:F1} ms   ← O(n²)，每次都要复制整串");

        var t2 = Measure(() =>
        {
            var b = new StringBuilder();
            foreach (var p in parts) b.Append(p);
            return b.Length;
        });
        sb.AppendLine($"  StringBuilder.Append   {t2,9:F1} ms   ← 按需扩容，接近 O(n)");

        var t3 = Measure(() => string.Join("", parts).Length);
        sb.AppendLine($"  string.Join(\"\", parts)  {t3,9:F1} ms   ← 一次算好总长，最快");

        var t4 = Measure(() => string.Concat(parts).Length);
        sb.AppendLine($"  string.Concat(parts)   {t4,9:F1} ms   ← 定长场景同 Join 级别");

        sb.AppendLine();
        sb.AppendLine($"加速比（加号 / Join）≈ {t1 / Math.Max(t3, 0.001):F0} 倍");

        sb.AppendLine();
        sb.AppendLine("口诀：");
        sb.AppendLine("  · 循环拼接 → StringBuilder（或先收集再 Join）");
        sb.AppendLine("  · 已知集合一次拼 → string.Join");
        sb.AppendLine("  · 少量固定拼接（a + b + c）→ 加号或插值，编译器会转成 Concat");
        sb.AppendLine("  · 千万别在循环里用 += 拼上百条——这是最典型的性能雪崩点");

        sb.AppendLine();
        sb.AppendLine("StringBuilder 还有 Capacity 预热的好处：");
        var prealloc = Measure(() =>
        {
            var b = new StringBuilder(parts.Length * 6);   // 预估总长，避免多次扩容
            foreach (var p in parts) b.Append(p);
            return b.Length;
        });
        sb.AppendLine($"  StringBuilder(预估容量) {prealloc,8:F1} ms   ← 少了扩容时的复制");

        sb.AppendLine();
        sb.AppendLine("插值字符串的隐藏成本：");
        var t5 = Measure(() =>
        {
            var s = "";
            for (var i = 0; i < 1000; i++) s = $"{s}-{i}";
            return s.Length;
        });
        sb.AppendLine($"  1000 次 s = $\"{{s}}-{{i}}\"      {t5,9:F1} ms   ← 插值不是免费，同样 O(n²)");

        return sb.ToString().TrimEnd();
    }

    private static double Measure(Func<int> action)
    {
        action();   // 预热
        var sw = Stopwatch.StartNew();
        _ = action();
        return sw.Elapsed.TotalMilliseconds;
    }
}
