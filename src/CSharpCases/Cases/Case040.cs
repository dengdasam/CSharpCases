namespace CSharpCases.Cases;

/// <summary>
/// 040 逆序列表：把列表倒过来。
/// 教学点：List.Reverse（原地）、Enumerable.Reverse（惰性、不改原列表）、
/// 以及「倒序」和「降序排序」完全是两件事——这是新手最常混的一对。
/// </summary>
public static class Case040
{
    public static string Number => "040";
    public static string Title => "逆序列表";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();
        var list = new List<int> { 3, 1, 4, 1, 5, 9 };
        sb.AppendLine($"原列表：{string.Join(", ", list)}");

        var inPlace = new List<int>(list);
        inPlace.Reverse();
        sb.AppendLine($"List.Reverse()（原地）：  {string.Join(", ", inPlace)}");

        sb.AppendLine($"Enumerable.Reverse（惰性）：{string.Join(", ", Enumerable.Reverse(list))}");
        sb.AppendLine($"原列表未被改：           {string.Join(", ", list)}");

        var sorted = string.Join(", ", list.OrderByDescending(x => x));
        sb.AppendLine();
        sb.AppendLine($"注意区分：降序排序 = {sorted}");
        sb.AppendLine($"          逆序 = {string.Join(", ", Enumerable.Reverse(list))}");
        sb.AppendLine("这组数据里两者明显不同：逆序保留重复项位置，降序重新按大小排列。");

        sb.AppendLine();
        sb.AppendLine("三种逆序方式的选择：");
        sb.AppendLine("  · List<T>.Reverse()  原地改，返回 void，零分配");
        sb.AppendLine("  · Enumerable.Reverse 返回延迟序列，可继续链式 Where/Select");
        sb.AppendLine("  · ToArray 后 Array.Reverse  要具体数组的场景");

        sb.AppendLine();
        var lines = new List<string> { "第一行", "第二行", "第三行" };
        sb.AppendLine($"字符串列表逆序：{string.Join(" / ", Enumerable.Reverse(lines))}");

        return sb.ToString().TrimEnd();
    }
}
