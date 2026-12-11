using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 090 题 · 列表详解
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case090;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case090
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        var list = new List<int>();
        ShowCaptured(sb, $"新建空列表：Count={list.Count}, Capacity={list.Capacity}");

        // 扩容过程
        ShowCaptured(sb);
        ShowCaptured(sb, "逐个 Add 观察 Capacity 的 2 倍扩容：");
        for (var i = 1; i <= 17; i++)
        {
            var before = list.Capacity;
            list.Add(i);
            if (list.Capacity != before)
                ShowCaptured(sb, $"  第 {i,2} 个元素加入时 Capacity {before,2} → {list.Capacity,2}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, $"最终：Count={list.Count}, Capacity={list.Capacity}");
        ShowCaptured(sb, $"内容：[{string.Join(", ", list)}]");

        ShowCaptured(sb);
        ShowCaptured(sb, "增删改查：");
        list.Insert(0, 999);
        ShowCaptured(sb, $"  Insert(0, 999)          → [{Short(list)}]");
        list.Remove(999);
        ShowCaptured(sb, $"  Remove(999)             → [{Short(list)}]");
        list.RemoveAt(0);
        ShowCaptured(sb, $"  RemoveAt(0)             → [{Short(list)}]");
        list.RemoveAll(x => x % 2 == 0);
        ShowCaptured(sb, $"  RemoveAll(x => x%2==0)  → [{Short(list)}]");

        ShowCaptured(sb);
        ShowCaptured(sb, "查找：");
        var search = new List<int> { 5, 3, 9, 3, 7 };
        ShowCaptured(sb, $"  数据 [{string.Join(", ", search)}]");
        ShowCaptured(sb, $"  IndexOf(3)   = {search.IndexOf(3)}（第一个匹配）");
        ShowCaptured(sb, $"  LastIndexOf(3)= {search.LastIndexOf(3)}（最后一个匹配）");
        ShowCaptured(sb, $"  Contains(9)  = {search.Contains(9)}");
        ShowCaptured(sb, $"  Find(x=>x>5) = {search.Find(x => x > 5)}（第一个满足的）");
        ShowCaptured(sb, $"  FindAll(x=>x>4) = [{string.Join(", ", search.FindAll(x => x > 5))}]");
        ShowCaptured(sb, $"  FindIndex(x=>x>5) = {search.FindIndex(x => x > 5)}");

        ShowCaptured(sb);
        ShowCaptured(sb, "内存优化：");
        var trimmed = new List<int>(1000) { 1, 2, 3 };
        ShowCaptured(sb, $"  new List<int>(1000) 只放 3 个 → Count=3, Capacity={trimmed.Capacity}（浪费 3976 字节）");
        trimmed.TrimExcess();
        ShowCaptured(sb, $"  TrimExcess() 后          → Count=3, Capacity={trimmed.Capacity}");

        ShowCaptured(sb);
        ShowCaptured(sb, "其他常用：");
        ShowCaptured(sb, $"  ToArray()     → 数组拷贝");
        ShowCaptured(sb, $"  GetRange(0,2) → 区间拷贝");
        ShowCaptured(sb, $"  Reverse()     → 原地反转");
        ShowCaptured(sb, $"  Sort()        → 原地排序（内省排序）");

        ShowCaptured(sb);
        ShowCaptured(sb, "性能要点：");
        ShowCaptured(sb, "  · Add 均摊 O(1)，但扩容时有 O(n) 拷贝 → 已知规模时用 new List<T>(capacity)");
        ShowCaptured(sb, "  · Insert / RemoveAt 中部操作 O(n)（要搬移后续元素）");
        ShowCaptured(sb, "  · Contains / IndexOf 是 O(n) 线性扫描，频繁查找改用 HashSet<T> 或 Dictionary");
    }

    private static string Short<T>(List<T> list) =>
            list.Count <= 12 ? string.Join(", ", list) : $"{string.Join(", ", list.Take(12))} … 共 {list.Count} 项";
}
