using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 108 题 · enum 枚举
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case108;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case108
{
    public static string Title => "enum 枚举";

    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        ShowCaptured(sb, "── 1. 基本用法与底层类型 ──");
        var status = OrderStatus.Shipped;
        ShowCaptured(sb, $"OrderStatus.Shipped → {(int)status}（{status}）");
        ShowCaptured(sb, $"ToString() → {status}，底层类型 {Enum.GetUnderlyingType(typeof(OrderStatus)).Name}");
        ShowCaptured(sb, $"全部成员：{string.Join(", ", Enum.GetNames<OrderStatus>())}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 强转出来的「非法值」──");
        var bogus = (OrderStatus)99;
        ShowCaptured(sb, $"(OrderStatus)99 → {(int)bogus}，Enum.IsDefined 判定 {Enum.IsDefined(bogus)}");
        ShowCaptured(sb, $"ToString 也不报错，直接返回数字 → \"{bogus}\"");
        ShowCaptured(sb, "这是 C# enum 与 Python Enum 最大的区别：**没有运行时校验**。");
        ShowCaptured(sb, "所以从外部输入（JSON/命令行/数据库）来的值必须自己 IsDefined 一遍。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. TryParse 的安全解析 ──");
        foreach (var text in new[] { "Shipped", "shipped", "2", "99", "不存在的名字" })
        {
            var ok = Enum.TryParse<OrderStatus>(text, ignoreCase: true, out var parsed) && Enum.IsDefined(parsed);
            ShowCaptured(sb, $"  TryParse(\"{text}\") → {ok,-5} {(ok ? parsed.ToString() : "(拒绝)")}");
        }
        ShowCaptured(sb, "注意：Enum.TryParse(\"2\") 会成功返回 Paid —— 它对数字永远放行，所以必须配 IsDefined。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. [Flags]：把 enum 当位集合用 ──");
        var perms = Permission.Read | Permission.Write;
        ShowCaptured(sb, $"Read | Write → {perms}（HasFlag(Read) = {perms.HasFlag(Permission.Read)}）");
        ShowCaptured(sb, $"再看一个组合：{Permission.Read | Permission.Write | Permission.Execute}");

        var all = Enum.GetValues<Permission>().Aggregate((Permission)0, (a, b) => a | b);
        ShowCaptured(sb, $"全量掩码 All = {all} = {(int)all}");
        ShowCaptured(sb, $"是否包含 Delete → {perms.HasFlag(Permission.Delete)}");

        ShowCaptured(sb);
        ShowCaptured(sb, "Flags 必须用 2 的幂来定义，否则组合会撞车：");
        ShowCaptured(sb, $"  Read = {(int)Permission.Read}、Write = {(int)Permission.Write}、Execute = {(int)Permission.Execute}、Delete = {(int)Permission.Delete}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. Flags 的经典 bug：用 == 判断组合 ──");
        var rw = Permission.Read | Permission.Write;
        ShowCaptured(sb, $"rw == (Read | Write) → {rw == (Permission.Read | Permission.Write)}（全等，可以）");
        ShowCaptured(sb, $"rw == Read → {rw == Permission.Read}（错，用 == 判断「是否包含」会漏）");
        ShowCaptured(sb, $"rw.HasFlag(Read) → {rw.HasFlag(Permission.Read)}（对）");
        ShowCaptured(sb, $"rw & Read != 0 → {(rw & Permission.Read) != 0}（等价写法，比 HasFlag 快，推荐热路径用）");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 位运算增删权限 ──");
        var current = Permission.Read;
        ShowCaptured(sb, $"初始：{current}");
        current |= Permission.Write;
        ShowCaptured(sb, $"加 Write：|= → {current}");
        current &= ~Permission.Read;
        ShowCaptured(sb, $"去 Read： &= ~ → {current}");
        current ^= Permission.Write;
        ShowCaptured(sb, $"切换 Write：^= → {(int)current}（{(current == 0 ? "空集" : current.ToString())}）");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 遍历与分组 ──");
        ShowCaptured(sb, $"按值排序：{string.Join(", ", Enum.GetValues<OrderStatus>().OrderBy(v => (int)v))}");
        ShowCaptured(sb, $"按字节大小：{string.Join(", ", Enum.GetValues<FileSize>().Select(v => $"{v}={(long)v}"))}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 什么时候不该用 enum ──");
        var guide = new (string Scene, string Advice)[]
        {
            ("状态机/固定选项/权限位", "enum 正合适"),
            ("需要附带大量元数据（显示名、颜色、价格）", "用 class/record + 静态实例，枚举值只当 ID"),
            ("值来自服务端、数量会增长", "用常量字符串或 lookup 表，enum 改动要重新发版"),
            ("需要序列化稳定性", "显式写 [(int)] 或 [EnumMember]，别依赖默认顺序"),
        };
        ShowCaptured(sb, string.Format("{0,-42}{1}", "场景", "建议"));
        foreach (var (scene, advice) in guide)
            ShowCaptured(sb, string.Format("{0,-42}{1}", scene, advice));
    }

    internal enum OrderStatus
        {
            Pending = 0,
            Paid = 1,
            Shipped = 2,
            Completed = 3,
            Cancelled = 9,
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

    internal enum FileSize : long
        {
            KB = 1024,
            MB = 1024 * 1024,
            GB = 1024L * 1024 * 1024,
        }
}
