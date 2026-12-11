namespace CSharpCases.Cases;

/// <summary>
/// 052 按位或：用 | 合并标志位。
/// 教学点：[Flags] 枚举 + | 组合权限、ToString 自动展开、HasFlag 性能坑（装箱）、
/// 以及 enum 底层类型固定为整数。
/// </summary>
public static class Case052
{
    public static string Number => "052";
    public static string Title => "按位或";

    [Flags]
    internal enum Access
    {
        None = 0,
        Read = 0b_0001,
        Write = 0b_0010,
        Delete = 0b_0100,
        Admin = 0b_1000,
    }

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        var guest = Access.Read;
        var editor = Access.Read | Access.Write;
        var owner = Access.Read | Access.Write | Access.Delete | Access.Admin;

        sb.AppendLine("用 | 逐级合并权限：");
        sb.AppendLine($"  访客  Read                    = {guest,3} ({(int)guest})  → {guest}");
        sb.AppendLine($"  编辑  Read | Write            = {editor,3} ({(int)editor})  → {editor}");
        sb.AppendLine($"  所有者 Read|Write|Delete|Admin= {owner,3} ({(int)owner})  → {owner}");

        sb.AppendLine();
        sb.AppendLine("合并后可继续判断/追加/移除：");
        var merged = editor | Access.Delete;
        sb.AppendLine($"  editor | Delete       = {merged}");
        sb.AppendLine($"  merged & ~Write       = {merged & ~Access.Write}  （用 & ~ 移除位，或 XOR）");
        sb.AppendLine($"  merged ^ Write        = {merged ^ Access.Write}  （XOR 也能翻位，但前提是原来确实有）");
        sb.AppendLine($"  是否有 Admin：{(owner & Access.Admin) != 0}；editor 是否有 Admin：{(editor & Access.Admin) != 0}");

        sb.AppendLine();
        sb.AppendLine("解析字符串也能用 | 组合：");
        var parsed = Enum.Parse<Access>("Read, Write");
        sb.AppendLine($"  Enum.Parse<Access>(\"Read, Write\") = {parsed} ({(int)parsed})");
        sb.AppendLine($"  与 editor 相等：{parsed == editor}");

        sb.AppendLine();
        sb.AppendLine("性能提醒：");
        sb.AppendLine($"  perm.HasFlag(Write) 等价于 (perm & Write) == Write，但 HasFlag 有装箱开销；");
        sb.AppendLine("  热路径里建议直接写位运算，别用 HasFlag。");

        return sb.ToString().TrimEnd();
    }
}
