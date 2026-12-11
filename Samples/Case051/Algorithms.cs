using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 051 题 · 按位与
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case051;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case051
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        var a = 0b_1100_1010;   // 202
        var b = 0b_1010_1100;   // 172
        ShowCaptured(sb, $"a = {a} = {Bin(a)}");
        ShowCaptured(sb, $"b = {b} = {Bin(b)}");
        ShowCaptured(sb, $"a & b = {a & b} = {Bin(a & b)}   （只有同为 1 的位保留）");

        ShowCaptured(sb);
        ShowCaptured(sb, "掩码取低 4 位（& 0b_1111）：");
        foreach (var n in new[] { 0b_1100_1010, 0b_0000_1111, 255, 256 })
            ShowCaptured(sb, $"  {n,4} ({Bin(n)}) & 0b1111 = {n & 0b_1111}");

        ShowCaptured(sb);
        ShowCaptured(sb, $"判奇偶：n & 1 比 n % 2 快一点，且对负数行为一致");
        foreach (var n in new[] { 7, 8, -7, -8 })
        {
            var kind = (n & 1) == 1 ? "奇数" : "偶数";
            var mod = n % 2;
            ShowCaptured(sb, $"  {n,4} & 1 = {n & 1}   → {kind}   （{n} % 2 = {mod}）");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "权限标志位：[Flags] 枚举 + & 判断，这是 & 最实用的场景");
        var perm = Permission.Read | Permission.Write;
        ShowCaptured(sb, $"  perm = Read | Write = {perm} ({(int)perm})");
        ShowCaptured(sb, $"  perm.HasFlag(Read)  = {perm.HasFlag(Permission.Read)}");
        ShowCaptured(sb, $"  perm.HasFlag(Delete)= {perm.HasFlag(Permission.Delete)}");
        ShowCaptured(sb, $"  手写位判断 (perm & Read) != 0 = {(perm & Permission.Read) != 0}");

        ShowCaptured(sb);
        ShowCaptured(sb, "陷阱：");
        ShowCaptured(sb, "  & 是位运算、不短路；&& 是逻辑与、会短路。");
        ShowCaptured(sb, "  写 if (a & b) 时会两个都求值，可能触发不该触发的副作用。");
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
