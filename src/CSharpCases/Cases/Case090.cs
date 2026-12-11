namespace CSharpCases.Cases;

/// <summary>
/// 090 列表详解：List&lt;T&gt; 常用 API 全景。
/// 教学点：Add/Insert/Remove/RemoveAt/RemoveAll/IndexOf/Contains/Find/Capacity/TrimExcess；
/// 以及「Capacity 扩容是 2 倍」这个性能知识点。
/// </summary>
public static class Case090
{
    public static string Number => "090";
    public static string Title => "列表详解";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        var list = new List<int>();
        sb.AppendLine($"新建空列表：Count={list.Count}, Capacity={list.Capacity}");

        // 扩容过程
        sb.AppendLine();
        sb.AppendLine("逐个 Add 观察 Capacity 的 2 倍扩容：");
        for (var i = 1; i <= 17; i++)
        {
            var before = list.Capacity;
            list.Add(i);
            if (list.Capacity != before)
                sb.AppendLine($"  第 {i,2} 个元素加入时 Capacity {before,2} → {list.Capacity,2}");
        }

        sb.AppendLine();
        sb.AppendLine($"最终：Count={list.Count}, Capacity={list.Capacity}");
        sb.AppendLine($"内容：[{string.Join(", ", list)}]");

        sb.AppendLine();
        sb.AppendLine("增删改查：");
        list.Insert(0, 999);
        sb.AppendLine($"  Insert(0, 999)          → [{Short(list)}]");
        list.Remove(999);
        sb.AppendLine($"  Remove(999)             → [{Short(list)}]");
        list.RemoveAt(0);
        sb.AppendLine($"  RemoveAt(0)             → [{Short(list)}]");
        list.RemoveAll(x => x % 2 == 0);
        sb.AppendLine($"  RemoveAll(x => x%2==0)  → [{Short(list)}]");

        sb.AppendLine();
        sb.AppendLine("查找：");
        var search = new List<int> { 5, 3, 9, 3, 7 };
        sb.AppendLine($"  数据 [{string.Join(", ", search)}]");
        sb.AppendLine($"  IndexOf(3)   = {search.IndexOf(3)}（第一个匹配）");
        sb.AppendLine($"  LastIndexOf(3)= {search.LastIndexOf(3)}（最后一个匹配）");
        sb.AppendLine($"  Contains(9)  = {search.Contains(9)}");
        sb.AppendLine($"  Find(x=>x>5) = {search.Find(x => x > 5)}（第一个满足的）");
        sb.AppendLine($"  FindAll(x=>x>4) = [{string.Join(", ", search.FindAll(x => x > 5))}]");
        sb.AppendLine($"  FindIndex(x=>x>5) = {search.FindIndex(x => x > 5)}");

        sb.AppendLine();
        sb.AppendLine("内存优化：");
        var trimmed = new List<int>(1000) { 1, 2, 3 };
        sb.AppendLine($"  new List<int>(1000) 只放 3 个 → Count=3, Capacity={trimmed.Capacity}（浪费 3976 字节）");
        trimmed.TrimExcess();
        sb.AppendLine($"  TrimExcess() 后          → Count=3, Capacity={trimmed.Capacity}");

        sb.AppendLine();
        sb.AppendLine("其他常用：");
        sb.AppendLine($"  ToArray()     → 数组拷贝");
        sb.AppendLine($"  GetRange(0,2) → 区间拷贝");
        sb.AppendLine($"  Reverse()     → 原地反转");
        sb.AppendLine($"  Sort()        → 原地排序（内省排序）");

        sb.AppendLine();
        sb.AppendLine("性能要点：");
        sb.AppendLine("  · Add 均摊 O(1)，但扩容时有 O(n) 拷贝 → 已知规模时用 new List<T>(capacity)");
        sb.AppendLine("  · Insert / RemoveAt 中部操作 O(n)（要搬移后续元素）");
        sb.AppendLine("  · Contains / IndexOf 是 O(n) 线性扫描，频繁查找改用 HashSet<T> 或 Dictionary");

        return sb.ToString().TrimEnd();
    }

    private static string Short<T>(List<T> list) =>
        list.Count <= 12 ? string.Join(", ", list) : $"{string.Join(", ", list.Take(12))} … 共 {list.Count} 项";
}
