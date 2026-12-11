using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 074 题 · 列表排序、连接
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case074;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case074
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();
        var a = new List<int> { 5, 2, 8, 1 };
        var b = new List<int> { 9, 2, 7 };

        ShowCaptured(sb, $"列表 a = [{string.Join(", ", a)}]");
        ShowCaptured(sb, $"列表 b = [{string.Join(", ", b)}]");
        ShowCaptured(sb);

        var copy = new List<int>(a);
        copy.Sort();
        ShowCaptured(sb, $"a 排序（原地）：        [{string.Join(", ", copy)}]");
        copy.Sort((x, y) => y.CompareTo(x));
        ShowCaptured(sb, $"a 降序（自定义比较器）：[{string.Join(", ", copy)}]");

        var ordered = a.OrderBy(x => x);
        ShowCaptured(sb, $"a.OrderBy（不改正本）： [{string.Join(", ", ordered)}]");
        ShowCaptured(sb, $"原列表 a 仍是：         [{string.Join(", ", a)}]");

        ShowCaptured(sb);
        ShowCaptured(sb, "拼接的几种方式：");
        ShowCaptured(sb, $"  a.Concat(b)          = [{string.Join(", ", a.Concat(b))}]  （惰性，保留重复）");
        ShowCaptured(sb, $"  a.Union(b)           = [{string.Join(", ", a.Union(b))}]  （去重，保持首次出现顺序）");
        ShowCaptured(sb, $"  a.Intersect(b)       = [{string.Join(", ", a.Intersect(b))}]  （交集）");
        ShowCaptured(sb, $"  a.Except(b)          = [{string.Join(", ", a.Except(b))}]  （差集）");

        var addRange = new List<int>(a);
        addRange.AddRange(b);
        ShowCaptured(sb, $"  a 复制后 AddRange(b) = [{string.Join(", ", addRange)}]  （就地追加，保留重复）");

        ShowCaptured(sb);
        ShowCaptured(sb, "排序稳定性对比（同名按拼音排）：");
        var words = new[] { "banana", "Apple", "blueberry", "apricot" };
        ShowCaptured(sb, $"  原序：{string.Join(", ", words)}");
        ShowCaptured(sb, $"  OrderBy(首字母，稳定)：{string.Join(", ", words.OrderBy(w => w[0]))}");
        var wordsCopy = words.ToArray();
        Array.Sort(wordsCopy, (x, y) => x[0].CompareTo(y[0]));
        ShowCaptured(sb, $"  Array.Sort(比较器，不稳定)：{string.Join(", ", wordsCopy)}");

        ShowCaptured(sb);
        ShowCaptured(sb, "复杂度：List.Sort 是内省排序（introsort，O(n log n)，最坏也保证 O(n log n)）；");
        ShowCaptured(sb, "OrderBy 是稳定排序，会额外分配一个数组。");
    }
}
