using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 048 题 · 数字比大小
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case048;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case048
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();
        ShowCaptured(sb, "    a     b     c  | Math.Max  三元  LINQ  排序");

        foreach (var (a, b, c) in new[] { (3, 1, 2), (9, 9, 1), (-5, -1, -9), (100, 2, 50) })
        {
            var byMath = Math.Max(a, Math.Max(b, c));
            var byTernary = a > b ? (a > c ? a : c) : (b > c ? b : c);
            var byLinq = new[] { a, b, c }.Max();
            var bySort = new[] { a, b, c };
            Array.Sort(bySort);

            var same = byMath == byTernary && byTernary == byLinq && byLinq == bySort[^1];
            ShowCaptured(sb, $"{a,5} {b,5} {c,5}  |  {byMath,6}  {byTernary,5}  {byLinq,5}  {bySort[^1],6}  {(same ? "✓" : "✗")}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "最小值同理：");
        int[] nums = { 7, 2, 9, -3, 5 };
        ShowCaptured(sb, $"  数据 [{string.Join(", ", nums)}]");
        ShowCaptured(sb, $"  Math.Min 链式需要手写多次；LINQ Min() 一个就够 → {nums.Min()}");
        ShowCaptured(sb, $"  Max = {nums.Max()}，Min = {nums.Min()}");
        ShowCaptured(sb, $"  Math.Clamp(15, 0, 10) = {Math.Clamp(15, 0, 10)}（把越界值夹到区间内）");

        ShowCaptured(sb);
        ShowCaptured(sb, "注意：Math.Max 只有两参数重载，三值以上要嵌套调用，容易数错括号。");
    }
}
