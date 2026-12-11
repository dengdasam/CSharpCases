using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 040 题 · 逆序列表
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case040;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case040
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();
        var list = new List<int> { 3, 1, 4, 1, 5, 9 };
        ShowCaptured(sb, $"原列表：{string.Join(", ", list)}");

        var inPlace = new List<int>(list);
        inPlace.Reverse();
        ShowCaptured(sb, $"List.Reverse()（原地）：  {string.Join(", ", inPlace)}");

        ShowCaptured(sb, $"Enumerable.Reverse（惰性）：{string.Join(", ", Enumerable.Reverse(list))}");
        ShowCaptured(sb, $"原列表未被改：           {string.Join(", ", list)}");

        var sorted = string.Join(", ", list.OrderByDescending(x => x));
        ShowCaptured(sb);
        ShowCaptured(sb, $"注意区分：降序排序 = {sorted}");
        ShowCaptured(sb, $"          逆序 = {string.Join(", ", Enumerable.Reverse(list))}");
        ShowCaptured(sb, "这组数据里两者明显不同：逆序保留重复项位置，降序重新按大小排列。");

        ShowCaptured(sb);
        ShowCaptured(sb, "三种逆序方式的选择：");
        ShowCaptured(sb, "  · List<T>.Reverse()  原地改，返回 void，零分配");
        ShowCaptured(sb, "  · Enumerable.Reverse 返回延迟序列，可继续链式 Where/Select");
        ShowCaptured(sb, "  · ToArray 后 Array.Reverse  要具体数组的场景");

        ShowCaptured(sb);
        var lines = new List<string> { "第一行", "第二行", "第三行" };
        ShowCaptured(sb, $"字符串列表逆序：{string.Join(" / ", Enumerable.Reverse(lines))}");
    }
}
