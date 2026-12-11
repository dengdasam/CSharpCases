namespace CSharpCases.Cases;

/// <summary>
/// 048 数字比大小：三个数比大小，输出最大/最小。
/// 教学点：Math.Max/Min 链式、三元表达式、排序取首尾三种；顺带讲 Math.Max 只支持两参数，
/// 多值场景 LINQ 的 Max()/Min() 更顺手。
/// </summary>
public static class Case048
{
    public static string Number => "048";
    public static string Title => "数字比大小";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("    a     b     c  | Math.Max  三元  LINQ  排序");

        foreach (var (a, b, c) in new[] { (3, 1, 2), (9, 9, 1), (-5, -1, -9), (100, 2, 50) })
        {
            var byMath = Math.Max(a, Math.Max(b, c));
            var byTernary = a > b ? (a > c ? a : c) : (b > c ? b : c);
            var byLinq = new[] { a, b, c }.Max();
            var bySort = new[] { a, b, c };
            Array.Sort(bySort);

            var same = byMath == byTernary && byTernary == byLinq && byLinq == bySort[^1];
            sb.AppendLine($"{a,5} {b,5} {c,5}  |  {byMath,6}  {byTernary,5}  {byLinq,5}  {bySort[^1],6}  {(same ? "✓" : "✗")}");
        }

        sb.AppendLine();
        sb.AppendLine("最小值同理：");
        int[] nums = { 7, 2, 9, -3, 5 };
        sb.AppendLine($"  数据 [{string.Join(", ", nums)}]");
        sb.AppendLine($"  Math.Min 链式需要手写多次；LINQ Min() 一个就够 → {nums.Min()}");
        sb.AppendLine($"  Max = {nums.Max()}，Min = {nums.Min()}");
        sb.AppendLine($"  Math.Clamp(15, 0, 10) = {Math.Clamp(15, 0, 10)}（把越界值夹到区间内）");

        sb.AppendLine();
        sb.AppendLine("注意：Math.Max 只有两参数重载，三值以上要嵌套调用，容易数错括号。");
        return sb.ToString().TrimEnd();
    }
}
