namespace CSharpCases.Cases;

/// <summary>
/// 039 有序列表插入元素：往已排好序的数组/列表里插入一个数，保持有序。
/// 教学点：List.Insert（O(n) 搬移）vs 手写后移；BinarySearch 找插入点比自己扫快；
/// 真正高频插删场景应该换 LinkedList 或 SortedSet。
/// </summary>
public static class Case039
{
    public static string Number => "039";
    public static string Title => "有序列表插入元素";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();
        var list = new List<int> { 1, 3, 5, 7, 9 };
        sb.AppendLine($"原列表：[{string.Join(", ", list)}]");
        sb.AppendLine();

        foreach (var value in new[] { 6, 0, 10, 3, 4 })
        {
            var byScan = InsertByScan([.. list], value);
            var byBinary = InsertByBinary([.. list], value);
            var byListApi = new List<int>(list);
            byListApi.Insert(IndexOfFirstGreater(byListApi, value), value);

            var same = byScan.SequenceEqual(byBinary) && byBinary.SequenceEqual(byListApi);
            sb.AppendLine($"插入 {value,2} → [{string.Join(", ", byListApi)}]  三种写法一致={same}");
        }

        sb.AppendLine();
        var demo = new List<int> { 1, 3, 5, 7, 9 };
        sb.AppendLine($"重复元素处理（插入 3）：List.Insert 会在第一个 >3 的位置插，得到 [{string.Join(", ", InsertByBinary([..demo], 3))}]");
        sb.AppendLine($"List<T>.Insert(下标, 值) 要自己先找下标；BinarySearch 找不到时返回按位取反的插入点。");
        sb.AppendLine();
        sb.AppendLine("复杂度提醒：");
        sb.AppendLine("  数组/List 中部插入 O(n)（要搬移后面所有元素）");
        sb.AppendLine("  频繁插删 → 用 LinkedList<T>（O(1) 插入）或 SortedSet<T>（自动有序 O(log n)）");
        return sb.ToString().TrimEnd();
    }

    /// <summary>线性扫描，找到第一个大于 value 的位置插入。</summary>
    internal static List<int> InsertByScan(List<int> list, int value)
    {
        var i = 0;
        while (i < list.Count && list[i] < value) i++;
        list.Insert(i, value);
        return list;
    }

    /// <summary>二分找插入点，O(log n) 查找 + O(n) 搬移。</summary>
    internal static List<int> InsertByBinary(List<int> list, int value)
    {
        var lo = 0;
        var hi = list.Count;
        while (lo < hi)
        {
            var mid = (lo + hi) / 2;
            if (list[mid] < value) lo = mid + 1; else hi = mid;
        }
        list.Insert(lo, value);
        return list;
    }

    private static int IndexOfFirstGreater(List<int> list, int value)
    {
        var i = 0;
        while (i < list.Count && list[i] < value) i++;
        return i;
    }
}
