namespace CSharpCases.Cases;

/// <summary>
/// 051 按位与：用 &amp; 做掩码取位、判奇偶、判权限。
/// 教学点：&amp; 与 &amp;&amp; 不是一回事（前者位运算无短路）；掩码取低 4 位、取指定位；
/// 权限标志位组合是最常见的生产用法。
/// </summary>
public static class Case051
{
    public static string Number => "051";
    public static string Title => "按位与";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        var a = 0b_1100_1010;   // 202
        var b = 0b_1010_1100;   // 172
        sb.AppendLine($"a = {a} = {Bin(a)}");
        sb.AppendLine($"b = {b} = {Bin(b)}");
        sb.AppendLine($"a & b = {a & b} = {Bin(a & b)}   （只有同为 1 的位保留）");

        sb.AppendLine();
        sb.AppendLine("掩码取低 4 位（& 0b_1111）：");
        foreach (var n in new[] { 0b_1100_1010, 0b_0000_1111, 255, 256 })
            sb.AppendLine($"  {n,4} ({Bin(n)}) & 0b1111 = {n & 0b_1111}");

        sb.AppendLine();
        sb.AppendLine($"判奇偶：n & 1 比 n % 2 快一点，且对负数行为一致");
        foreach (var n in new[] { 7, 8, -7, -8 })
        {
            var kind = (n & 1) == 1 ? "奇数" : "偶数";
            var mod = n % 2;
            sb.AppendLine($"  {n,4} & 1 = {n & 1}   → {kind}   （{n} % 2 = {mod}）");
        }

        sb.AppendLine();
        sb.AppendLine("权限标志位：[Flags] 枚举 + & 判断，这是 & 最实用的场景");
        var perm = Permission.Read | Permission.Write;
        sb.AppendLine($"  perm = Read | Write = {perm} ({(int)perm})");
        sb.AppendLine($"  perm.HasFlag(Read)  = {perm.HasFlag(Permission.Read)}");
        sb.AppendLine($"  perm.HasFlag(Delete)= {perm.HasFlag(Permission.Delete)}");
        sb.AppendLine($"  手写位判断 (perm & Read) != 0 = {(perm & Permission.Read) != 0}");

        sb.AppendLine();
        sb.AppendLine("陷阱：");
        sb.AppendLine("  & 是位运算、不短路；&& 是逻辑与、会短路。");
        sb.AppendLine("  写 if (a & b) 时会两个都求值，可能触发不该触发的副作用。");

        return sb.ToString().TrimEnd();
    }

    [Flags]
    internal enum Permission
    {
        None = 0,
        Read = 1 << 0,
        Write = 1 << 1,
        Execute = 1 << 2,
        Delete = 1 << 3,
    }

    internal static string Bin(int n) => Convert.ToString(n, 2).PadLeft(8, '0');
}
