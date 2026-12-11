using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 039 题 · 有序列表插入元素
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case039;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case039
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();
        var list = new List<int> { 1, 3, 5, 7, 9 };
        ShowCaptured(sb, $"原列表：[{string.Join(", ", list)}]");
        ShowCaptured(sb);

        foreach (var value in new[] { 6, 0, 10, 3, 4 })
        {
            var byScan = InsertByScan([.. list], value);
            var byBinary = InsertByBinary([.. list], value);
            var byListApi = new List<int>(list);
            byListApi.Insert(IndexOfFirstGreater(byListApi, value), value);

            var same = byScan.SequenceEqual(byBinary) && byBinary.SequenceEqual(byListApi);
            ShowCaptured(sb, $"插入 {value,2} → [{string.Join(", ", byListApi)}]  三种写法一致={same}");
        }

        ShowCaptured(sb);
        var demo = new List<int> { 1, 3, 5, 7, 9 };
        ShowCaptured(sb, $"重复元素处理（插入 3）：List.Insert 会在第一个 >3 的位置插，得到 [{string.Join(", ", InsertByBinary([..demo], 3))}]");
        ShowCaptured(sb, $"List<T>.Insert(下标, 值) 要自己先找下标；BinarySearch 找不到时返回按位取反的插入点。");
        ShowCaptured(sb);
        ShowCaptured(sb, "复杂度提醒：");
        ShowCaptured(sb, "  数组/List 中部插入 O(n)（要搬移后面所有元素）");
        ShowCaptured(sb, "  频繁插删 → 用 LinkedList<T>（O(1) 插入）或 SortedSet<T>（自动有序 O(log n)）");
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
