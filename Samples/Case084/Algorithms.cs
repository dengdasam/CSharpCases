using System.Diagnostics;
using System.Text;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 084 题 · 连接字符串（含 086）
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case084;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case084
{
    private const int N = 20_000;

    public static void Run()
    {
        var sb = new StringBuilder();
        var parts = Enumerable.Range(1, N).Select(i => i.ToString()).ToArray();

        ShowCaptured(sb, $"拼接 {N:N0} 个短字符串，四种方式耗时：");
        ShowCaptured(sb);

        var t1 = Measure(() =>
        {
            var s = "";
            foreach (var p in parts) s += p;
            return s.Length;
        });
        ShowCaptured(sb, $"  s += p（循环内加号）    {t1,9:F1} ms   ← O(n²)，每次都要复制整串");

        var t2 = Measure(() =>
        {
            var b = new StringBuilder();
            foreach (var p in parts) b.Append(p);
            return b.Length;
        });
        ShowCaptured(sb, $"  StringBuilder.Append   {t2,9:F1} ms   ← 按需扩容，接近 O(n)");

        var t3 = Measure(() => string.Join("", parts).Length);
        ShowCaptured(sb, $"  string.Join(\"\", parts)  {t3,9:F1} ms   ← 一次算好总长，最快");

        var t4 = Measure(() => string.Concat(parts).Length);
        ShowCaptured(sb, $"  string.Concat(parts)   {t4,9:F1} ms   ← 定长场景同 Join 级别");

        ShowCaptured(sb);
        ShowCaptured(sb, $"加速比（加号 / Join）≈ {t1 / Math.Max(t3, 0.001):F0} 倍");

        ShowCaptured(sb);
        ShowCaptured(sb, "口诀：");
        ShowCaptured(sb, "  · 循环拼接 → StringBuilder（或先收集再 Join）");
        ShowCaptured(sb, "  · 已知集合一次拼 → string.Join");
        ShowCaptured(sb, "  · 少量固定拼接（a + b + c）→ 加号或插值，编译器会转成 Concat");
        ShowCaptured(sb, "  · 千万别在循环里用 += 拼上百条——这是最典型的性能雪崩点");

        ShowCaptured(sb);
        ShowCaptured(sb, "StringBuilder 还有 Capacity 预热的好处：");
        var prealloc = Measure(() =>
        {
            var b = new StringBuilder(parts.Length * 6);   // 预估总长，避免多次扩容
            foreach (var p in parts) b.Append(p);
            return b.Length;
        });
        ShowCaptured(sb, $"  StringBuilder(预估容量) {prealloc,8:F1} ms   ← 少了扩容时的复制");

        ShowCaptured(sb);
        ShowCaptured(sb, "插值字符串的隐藏成本：");
        var t5 = Measure(() =>
        {
            var s = "";
            for (var i = 0; i < 1000; i++) s = $"{s}-{i}";
            return s.Length;
        });
        ShowCaptured(sb, $"  1000 次 s = $\"{{s}}-{{i}}\"      {t5,9:F1} ms   ← 插值不是免费，同样 O(n²)");
    }

    private static double Measure(Func<int> action)
        {
            action();   // 预热
            var sw = Stopwatch.StartNew();
            _ = action();
            return sw.Elapsed.TotalMilliseconds;
        }
}
