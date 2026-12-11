namespace CSharpCases.Cases;

/// <summary>
/// 127 二分查找边界：找左右边界（lower / upper bound）。
/// 教学点：上一题（126）解决「有没有」，这题解决「有多少个、从哪开始」。
/// 在重复元素很多的数组里，"找到任意一个" 没有业务价值——
/// 真正有用的是「第一个 ≥ x 的位置」和「第一个 > x 的位置」，
/// 两者相减就是 x 的出现次数。这是 C++ <c>lower_bound</c>/<c>upper_bound</c> 的语义，
/// 也是所有「区间查询 + 二分」算法的地基。
/// </summary>
public static class Case127
{
    public static string Number => "127";
    public static string Title => "二分查找边界";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();
        int[] data = [1, 2, 2, 2, 3, 5, 5, 8, 8, 8, 8];

        sb.AppendLine($"有序数组（含重复）：[{string.Join(", ", data)}]");
        sb.AppendLine();
        sb.AppendLine("值   LowerBound(第一个≥v)   UpperBound(第一个>v)   出现次数");
        foreach (var v in new[] { 1, 2, 3, 5, 8, 0, 4, 9 })
        {
            var lb = LowerBound(data, v);
            var ub = UpperBound(data, v);
            sb.AppendLine($"{v,2}   {lb,18}   {ub,18}   {ub - lb,7}");
        }
        sb.AppendLine("观察：出现次数 = UpperBound - LowerBound，一行算完，不需要遍历统计。");

        sb.AppendLine();
        sb.AppendLine("── 1. LowerBound 的标准写法：半开区间 [lo, hi) ──");
        sb.AppendLine("  lo = 0, hi = length");
        sb.AppendLine("  while (lo < hi) { mid = lo + (hi - lo) / 2;");
        sb.AppendLine("      if (data[mid] < target) lo = mid + 1;");
        sb.AppendLine("      else hi = mid;                        // 不 -1！mid 可能就是答案");
        sb.AppendLine("  }");
        sb.AppendLine("  return lo;                                 // 循环结束时 lo == hi，就是插入点");
        sb.AppendLine("关键差异：这里用**半开区间**和「不 +/-1」的另一侧——正是为了「不错过第一个满足条件的位置」。");

        sb.AppendLine();
        sb.AppendLine("── 2. UpperBound = 找「第一个 > target」 ──");
        sb.AppendLine("只需把条件从 < 改成 <=：");
        sb.AppendLine("  if (data[mid] <= target) lo = mid + 1;");
        sb.AppendLine("  else hi = mid;");
        sb.AppendLine("这样等于 target 的元素会被「推开」，最终停在它后面第一个更大的位置。");

        sb.AppendLine();
        sb.AppendLine("── 3. 三个边界值都合法（不越界）──");
        var arr = new[] { 1, 2, 2, 3 };
        sb.AppendLine($"数组 [{string.Join(",", arr)}]，长度 {arr.Length}");
        sb.AppendLine($"LowerBound(0) = {LowerBound(arr, 0)}（比所有元素小 → 返回 0，即「插在最前」）");
        sb.AppendLine($"LowerBound(9) = {LowerBound(arr, 9)}（比所有元素大 → 返回 {arr.Length}，即「插在最后」，是个合法下标）");
        sb.AppendLine("这就是为什么用 length 而不是 length-1 当 hi——返回 length 是合理结果，不是越界。");

        sb.AppendLine();
        sb.AppendLine("── 4. 用 LowerBound 解「区间计数」──");
        sb.AppendLine($"统计 [3, 8] 区间内的元素个数：");
        sb.AppendLine($"  UpperBound(8) - LowerBound(3) = {UpperBound(data, 8)} - {LowerBound(data, 3)} = {UpperBound(data, 8) - LowerBound(data, 3)}");
        sb.AppendLine($"手工数一遍：{data.Count(x => x is >= 3 and <= 8)}（一致）");

        sb.AppendLine();
        sb.AppendLine("── 5. 与 Array.BinarySearch 的关系 ──");
        sb.AppendLine("Array.BinarySearch 命中时返回「任意一个」下标，不保证是第一个/最后一个；");
        sb.AppendLine("所以想拿边界必须自己写，或者用「命中后往两边扩」的笨办法（O(n)，最坏退化成线性）。");
        sb.AppendLine("这也是 BCL 至今没有内置 LowerBound 的原因之一（语义容易搞混，不如让调用方明写）。");

        sb.AppendLine();
        sb.AppendLine("── 6. 泛型版本：任何 IComparable 都能用 ──");
        var names = new[] { "apple", "banana", "banana", "cherry" };
        sb.AppendLine($"字符串数组 [{string.Join(", ", names)}]");
        sb.AppendLine($"LowerBoundGeneric(\"banana\") = {LowerBoundGeneric(names, "banana")}");
        sb.AppendLine($"UpperBoundGeneric(\"banana\") = {UpperBoundGeneric(names, "banana")}");
        sb.AppendLine("注意：字符串比较默认走 Comparer<string>.Default（文化敏感），");
        sb.AppendLine("      「排序时用的比较器」和「查找时用的比较器」必须一致，否则二分失效——这是超大坑。");

        sb.AppendLine();
        sb.AppendLine("── 7. 实战：在有序成绩表里找排名区间 ──");
        int[] scores = [60, 72, 72, 72, 85, 85, 91, 98];
        sb.AppendLine($"成绩（降序排好后再二分需先反转，这里直接用升序）：[{string.Join(", ", scores)}]");
        foreach (var s in new[] { 72, 85 })
        {
            var lo = LowerBound(scores, s);
            var hi = UpperBound(scores, s);
            sb.AppendLine($"  {s} 分：共 {hi - lo} 人，第 {lo + 1} 名到第 {hi} 名（并列）");
        }

        sb.AppendLine();
        sb.AppendLine("── 8. 记忆口诀 ──");
        sb.AppendLine("  「找左边界：小于就右移，否则收缩左」");
        sb.AppendLine("  「找右边界：小于等于就右移，否则收缩左」");
        sb.AppendLine("  两句话只差一个等号，但决定了最终停在「第一个」还是「最后一个之后」。");

        return sb.ToString().TrimEnd();
    }

    /// <summary>第一个 ≥ target 的下标；全部小于时返回 length。</summary>
    internal static int LowerBound(int[] data, int target)
    {
        var lo = 0;
        var hi = data.Length;
        while (lo < hi)
        {
            var mid = lo + (hi - lo) / 2;
            if (data[mid] < target) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }

    /// <summary>第一个 &gt; target 的下标；全部 ≤ target 时返回 length。</summary>
    internal static int UpperBound(int[] data, int target)
    {
        var lo = 0;
        var hi = data.Length;
        while (lo < hi)
        {
            var mid = lo + (hi - lo) / 2;
            if (data[mid] <= target) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }

    internal static int LowerBoundGeneric<T>(T[] data, T target) where T : IComparable<T>
    {
        var lo = 0;
        var hi = data.Length;
        while (lo < hi)
        {
            var mid = lo + (hi - lo) / 2;
            if (data[mid].CompareTo(target) < 0) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }

    internal static int UpperBoundGeneric<T>(T[] data, T target) where T : IComparable<T>
    {
        var lo = 0;
        var hi = data.Length;
        while (lo < hi)
        {
            var mid = lo + (hi - lo) / 2;
            if (data[mid].CompareTo(target) <= 0) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}
