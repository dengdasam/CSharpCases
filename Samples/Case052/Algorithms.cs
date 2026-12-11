using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 052 题 · 按位或
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case052;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case052
{
    [Flags]
    internal enum Access
    {
        None = 0,
        Read = 0b_0001,
        Write = 0b_0010,
        Delete = 0b_0100,
        Admin = 0b_1000,
    }

    public static void Run()
        {
            var sb = new System.Text.StringBuilder();

            var guest = Access.Read;
            var editor = Access.Read | Access.Write;
            var owner = Access.Read | Access.Write | Access.Delete | Access.Admin;

            ShowCaptured(sb, "用 | 逐级合并权限：");
            ShowCaptured(sb, $"  访客  Read                    = {guest,3} ({(int)guest})  → {guest}");
            ShowCaptured(sb, $"  编辑  Read | Write            = {editor,3} ({(int)editor})  → {editor}");
            ShowCaptured(sb, $"  所有者 Read|Write|Delete|Admin= {owner,3} ({(int)owner})  → {owner}");

            ShowCaptured(sb);
            ShowCaptured(sb, "合并后可继续判断/追加/移除：");
            var merged = editor | Access.Delete;
            ShowCaptured(sb, $"  editor | Delete       = {merged}");
            ShowCaptured(sb, $"  merged & ~Write       = {merged & ~Access.Write}  （用 & ~ 移除位，或 XOR）");
            ShowCaptured(sb, $"  merged ^ Write        = {merged ^ Access.Write}  （XOR 也能翻位，但前提是原来确实有）");
            ShowCaptured(sb, $"  是否有 Admin：{(owner & Access.Admin) != 0}；editor 是否有 Admin：{(editor & Access.Admin) != 0}");

            ShowCaptured(sb);
            ShowCaptured(sb, "解析字符串也能用 | 组合：");
            var parsed = Enum.Parse<Access>("Read, Write");
            ShowCaptured(sb, $"  Enum.Parse<Access>(\"Read, Write\") = {parsed} ({(int)parsed})");
            ShowCaptured(sb, $"  与 editor 相等：{parsed == editor}");

            ShowCaptured(sb);
            ShowCaptured(sb, "性能提醒：");
            ShowCaptured(sb, $"  perm.HasFlag(Write) 等价于 (perm & Write) == Write，但 HasFlag 有装箱开销；");
            ShowCaptured(sb, "  热路径里建议直接写位运算，别用 HasFlag。");
        }
}
