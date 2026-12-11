namespace CSharpCases.Cases;

/// <summary>
/// 074 列表排序、连接：对列表排序并拼接。
/// 教学点：List.Sort（原地，不稳定）、Enumerable.OrderBy（返回新序列，稳定）、
/// Concat（惰性，不去重）vs AddRange（就地追加）vs Union（去重）；
/// 以及 Sort 的比较器参数。
/// </summary>
public static class Case074
{
    public static string Number => "074";
    public static string Title => "列表排序、连接";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();
        var a = new List<int> { 5, 2, 8, 1 };
        var b = new List<int> { 9, 2, 7 };

        sb.AppendLine($"列表 a = [{string.Join(", ", a)}]");
        sb.AppendLine($"列表 b = [{string.Join(", ", b)}]");
        sb.AppendLine();

        var copy = new List<int>(a);
        copy.Sort();
        sb.AppendLine($"a 排序（原地）：        [{string.Join(", ", copy)}]");
        copy.Sort((x, y) => y.CompareTo(x));
        sb.AppendLine($"a 降序（自定义比较器）：[{string.Join(", ", copy)}]");

        var ordered = a.OrderBy(x => x);
        sb.AppendLine($"a.OrderBy（不改正本）： [{string.Join(", ", ordered)}]");
        sb.AppendLine($"原列表 a 仍是：         [{string.Join(", ", a)}]");

        sb.AppendLine();
        sb.AppendLine("拼接的几种方式：");
        sb.AppendLine($"  a.Concat(b)          = [{string.Join(", ", a.Concat(b))}]  （惰性，保留重复）");
        sb.AppendLine($"  a.Union(b)           = [{string.Join(", ", a.Union(b))}]  （去重，保持首次出现顺序）");
        sb.AppendLine($"  a.Intersect(b)       = [{string.Join(", ", a.Intersect(b))}]  （交集）");
        sb.AppendLine($"  a.Except(b)          = [{string.Join(", ", a.Except(b))}]  （差集）");

        var addRange = new List<int>(a);
        addRange.AddRange(b);
        sb.AppendLine($"  a 复制后 AddRange(b) = [{string.Join(", ", addRange)}]  （就地追加，保留重复）");

        sb.AppendLine();
        sb.AppendLine("排序稳定性对比（同名按拼音排）：");
        var words = new[] { "banana", "Apple", "blueberry", "apricot" };
        sb.AppendLine($"  原序：{string.Join(", ", words)}");
        sb.AppendLine($"  OrderBy(首字母，稳定)：{string.Join(", ", words.OrderBy(w => w[0]))}");
        var wordsCopy = words.ToArray();
        Array.Sort(wordsCopy, (x, y) => x[0].CompareTo(y[0]));
        sb.AppendLine($"  Array.Sort(比较器，不稳定)：{string.Join(", ", wordsCopy)}");

        sb.AppendLine();
        sb.AppendLine("复杂度：List.Sort 是内省排序（introsort，O(n log n)，最坏也保证 O(n log n)）；");
        sb.AppendLine("OrderBy 是稳定排序，会额外分配一个数组。");
        return sb.ToString().TrimEnd();
    }
}
