namespace CSharpCases.Cases;

/// <summary>
/// 102 空值处理：<c>?.</c> / <c>??</c> / <c>??=</c> 与可空引用类型。
/// 教学点：Python 的 <c>x if x else y</c> 只代理了值，C# 的可空引用类型是编译期的
/// 「别名类型系统」——它不改变运行时行为（<c>string?</c> 和 <c>string</c> 是同一个类型），
/// 只靠编译器警告把「可能为 null」的责任显式化。理解这点才不会误以为它能防住 null。
/// </summary>
public static class Case102
{
    public static string Number => "102";
    public static string Title => "空值处理";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        sb.AppendLine("── 1. 空条件运算符 ?. 与 ?[] ──");
        Address? noAddress = null;
        var addr = new Address("宁波市", "浙江省", null);
        sb.AppendLine($"noAddress?.City           → {noAddress?.City ?? "(null)"}");
        sb.AppendLine($"addr?.City                → {addr?.City}");
        sb.AppendLine($"addr?.Province.Length     → {addr?.Province?.Length}（整条链任一环 null 就短路）");
        sb.AppendLine($"noAddress?.City?.Length   → {(noAddress?.City?.Length)?.ToString() ?? "(null)"}");

        string[]? maybeNull = null;
        sb.AppendLine($"maybeNull?[0]             → {(maybeNull?[0]) ?? "(null，不会抛 IndexOutOfRange)"}");
        var arr = new[] { "a", "b" };
        sb.AppendLine($"arr?[1]                   → {arr?[1]}");

        sb.AppendLine();
        sb.AppendLine("── 2. ?. 和 . 混用的经典 bug ──");
        sb.AppendLine("错误写法：addr?.Province.ToUpper()   ← 只保护了 addr，Province 为 null 照样炸");
        sb.AppendLine("正确写法：addr?.Province?.ToUpper()  ← 每一环都要问一次");
        try
        {
            var broken = new Address("宁波市", null!, "");
            var _ = broken?.Province.ToUpper();
            sb.AppendLine("（上面这句居然没抛？说明 Province 不是 null）");
        }
        catch (NullReferenceException)
        {
            sb.AppendLine("实测：addr?.Province.ToUpper() 在 Province 为 null 时抛 NullReferenceException ✓");
        }

        sb.AppendLine();
        sb.AppendLine("── 3. ?? 与 ??= ──");
        string? input = null;
        sb.AppendLine($"input ?? \"默认值\"          → {input ?? "默认值"}");
        sb.AppendLine($"input ??= \"惰性赋值\"        → {input ??= "惰性赋值"}（此时 input 被写入）");
        sb.AppendLine($"input ??= \"再也不会执行\"    → {input ??= "再也不会执行"}（左边非 null，右边不求值）");

        sb.AppendLine();
        sb.AppendLine("?? 的右侧是惰性求值（短路），可以放昂贵操作：");
        var cheap = "已有值";
        sb.AppendLine($"  cheap ?? ExpensiveCall() → {cheap ?? ExpensiveCall().ToString()}（ExpensiveCall 没被调用）");

        sb.AppendLine();
        sb.AppendLine("── 4. 链式兜底：?? 是右结合 ──");
        string? a = null, b = null, c = "第三个";
        sb.AppendLine($"a ?? b ?? c              → {a ?? b ?? c}（等价于 a ?? (b ?? c)）");

        sb.AppendLine();
        sb.AppendLine("── 5. 可空值类型 Nullable<T> ──");
        int? nullableInt = null;
        sb.AppendLine($"int? x = null; x.HasValue → {nullableInt.HasValue}");
        sb.AppendLine($"x.GetValueOrDefault()     → {nullableInt.GetValueOrDefault()}（null 给默认值，不抛）");
        sb.AppendLine($"x ?? -1                   → {nullableInt ?? -1}");
        nullableInt = 42;
        sb.AppendLine($"x = 42; x.Value           → {nullableInt.Value}（x 为 null 时访问 .Value 抛 InvalidOperationException）");

        int? crash = null;
        try { _ = crash!.Value; }
        catch (InvalidOperationException ex)
        {
            sb.AppendLine($"实测 null.Value 抛：{ex.GetType().Name}（不是 NullReferenceException！）");
        }

        sb.AppendLine();
        sb.AppendLine("── 6. 可空引用类型只是编译期提示 ──");
        sb.AppendLine("string? 与 string 在 IL 层是同一个 System.String，没有运行时区别。");
        sb.AppendLine($"typeof(string?) 直接写会报 CS8639 —— 编译器压根不让你把 ? 带到运行时");
        sb.AppendLine($"typeof(string).FullName → {typeof(string).FullName}，Nullable.GetUnderlyingType(string) → {Nullable.GetUnderlyingType(typeof(string))?.FullName ?? "(null，说明 string 不是 Nullable<T>)"}");
        sb.AppendLine("所以 string? 挡不住反射/JSON 塞进来的 null，边界处仍要显式校验。");

        sb.AppendLine();
        sb.AppendLine("── 7. 别用 == null 判断 string.IsNullOrEmpty ──");
        foreach (var s in new string?[] { null, "", "  ", "x" })
        {
            sb.AppendLine($"  {Show(s),-8} IsNullOrEmpty={string.IsNullOrEmpty(s),-6} IsNullOrWhiteSpace={string.IsNullOrWhiteSpace(s)}");
        }

        return sb.ToString().TrimEnd();
    }

    private static string Show(string? s) => s is null ? "null" : $"\"{s}\"";

    private static int ExpensiveCall() => throw new InvalidOperationException("不该被调用");

    // typeof(string?) 无法编译（CS8639），这个演示改成运行时查 Nullable<T> 了

    internal sealed record Address(string City, string Province, string? District);
}
