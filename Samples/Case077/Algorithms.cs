using System.Diagnostics;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 077 题 · 遍历列表
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case077;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case077
{
    public const int N = 200_000;

    public static void Run()
    {
        var sb = new System.Text.StringBuilder();
        var data = Enumerable.Range(1, N).ToArray();

        ShowCaptured(sb, $"数据量：{N:N0} 个 int");
        ShowCaptured(sb);
        ShowCaptured(sb, "遍历方式            耗时       语义说明");

        var (t1, s1) = Measure(() =>
        {
            long sum = 0;
            foreach (var x in data) sum += x;
            return sum;
        });
        ShowCaptured(sb, $"foreach             {t1,7:F2} ms   最清晰，自动释放枚举器");

        var (t2, s2) = Measure(() =>
        {
            long sum = 0;
            for (var i = 0; i < data.Length; i++) sum += data[i];
            return sum;
        });
        ShowCaptured(sb, $"for + 索引           {t2,7:F2} ms   边界要自己算，但数组下有 JIT 优化");

        var (t3, s3) = Measure(() =>
        {
            long sum = 0;
            foreach (var x in data.AsSpan()) sum += x;
            return sum;
        });
        ShowCaptured(sb, $"Span 遍历            {t3,7:F2} ms   零分配，热路径首选");

        var (t4, s4) = Measure(() => data.Sum(x => (long)x));
        ShowCaptured(sb, $"LINQ Sum             {t4,7:F2} ms   最慢，但表达力最好");

        ShowCaptured(sb);
        ShowCaptured(sb, $"四种结果一致：{s1 == s2 && s2 == s3 && s3 == s4}（和 = {s1:N0}）");

        ShowCaptured(sb);
        ShowCaptured(sb, "遍历时删除元素（高频坑）：");
        var list = new List<int> { 1, 2, 3, 4, 5, 6 };
        ShowCaptured(sb, $"  原始 [{string.Join(", ", list)}]");

        try
        {
            foreach (var x in list)
                if (x % 2 == 0) list.Remove(x);
        }
        catch (InvalidOperationException ex)
        {
            ShowCaptured(sb, $"  ✗ foreach 里 Remove → InvalidOperationException：{ex.Message}");
        }

        var copy = new List<int>(list);
        copy.RemoveAll(x => x % 2 == 0);
        ShowCaptured(sb, $"  ✓ RemoveAll(条件) → [{string.Join(", ", copy)}]（一次扫描，O(n)）");

        var backwards = new List<int>(list);
        for (var i = backwards.Count - 1; i >= 0; i--)
            if (backwards[i] % 2 == 0) backwards.RemoveAt(i);
        ShowCaptured(sb, $"  ✓ 倒序 for + RemoveAt → [{string.Join(", ", backwards)}]");

        var filtered = list.Where(x => x % 2 != 0).ToList();
        ShowCaptured(sb, $"  ✓ LINQ Where 生成新表 → [{string.Join(", ", filtered)}]（原表不动）");
    }

    private static (double Ms, long Sum) Measure(Func<long> action)
        {
            action();   // 预热，避免 JIT 时间算进去
            var sw = Stopwatch.StartNew();
            var sum = action();
            return (sw.Elapsed.TotalMilliseconds, sum);
        }
}
