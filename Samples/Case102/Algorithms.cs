using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 102 题 · 空值处理
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case102;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case102
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        ShowCaptured(sb, "── 1. 空条件运算符 ?. 与 ?[] ──");
        Address? noAddress = null;
        var addr = new Address("宁波市", "浙江省", null);
        ShowCaptured(sb, $"noAddress?.City           → {noAddress?.City ?? "(null)"}");
        ShowCaptured(sb, $"addr?.City                → {addr?.City}");
        ShowCaptured(sb, $"addr?.Province.Length     → {addr?.Province?.Length}（整条链任一环 null 就短路）");
        ShowCaptured(sb, $"noAddress?.City?.Length   → {(noAddress?.City?.Length)?.ToString() ?? "(null)"}");

        string[]? maybeNull = null;
        ShowCaptured(sb, $"maybeNull?[0]             → {(maybeNull?[0]) ?? "(null，不会抛 IndexOutOfRange)"}");
        var arr = new[] { "a", "b" };
        ShowCaptured(sb, $"arr?[1]                   → {arr?[1]}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. ?. 和 . 混用的经典 bug ──");
        ShowCaptured(sb, "错误写法：addr?.Province.ToUpper()   ← 只保护了 addr，Province 为 null 照样炸");
        ShowCaptured(sb, "正确写法：addr?.Province?.ToUpper()  ← 每一环都要问一次");
        try
        {
            var broken = new Address("宁波市", null!, "");
            var _ = broken?.Province.ToUpper();
            ShowCaptured(sb, "（上面这句居然没抛？说明 Province 不是 null）");
        }
        catch (NullReferenceException)
        {
            ShowCaptured(sb, "实测：addr?.Province.ToUpper() 在 Province 为 null 时抛 NullReferenceException ✓");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. ?? 与 ??= ──");
        string? input = null;
        ShowCaptured(sb, $"input ?? \"默认值\"          → {input ?? "默认值"}");
        ShowCaptured(sb, $"input ??= \"惰性赋值\"        → {input ??= "惰性赋值"}（此时 input 被写入）");
        ShowCaptured(sb, $"input ??= \"再也不会执行\"    → {input ??= "再也不会执行"}（左边非 null，右边不求值）");

        ShowCaptured(sb);
        ShowCaptured(sb, "?? 的右侧是惰性求值（短路），可以放昂贵操作：");
        var cheap = "已有值";
        ShowCaptured(sb, $"  cheap ?? ExpensiveCall() → {cheap ?? ExpensiveCall().ToString()}（ExpensiveCall 没被调用）");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 链式兜底：?? 是右结合 ──");
        string? a = null, b = null, c = "第三个";
        ShowCaptured(sb, $"a ?? b ?? c              → {a ?? b ?? c}（等价于 a ?? (b ?? c)）");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 可空值类型 Nullable<T> ──");
        int? nullableInt = null;
        ShowCaptured(sb, $"int? x = null; x.HasValue → {nullableInt.HasValue}");
        ShowCaptured(sb, $"x.GetValueOrDefault()     → {nullableInt.GetValueOrDefault()}（null 给默认值，不抛）");
        ShowCaptured(sb, $"x ?? -1                   → {nullableInt ?? -1}");
        nullableInt = 42;
        ShowCaptured(sb, $"x = 42; x.Value           → {nullableInt.Value}（x 为 null 时访问 .Value 抛 InvalidOperationException）");

        int? crash = null;
        try { _ = crash!.Value; }
        catch (InvalidOperationException ex)
        {
            ShowCaptured(sb, $"实测 null.Value 抛：{ex.GetType().Name}（不是 NullReferenceException！）");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 可空引用类型只是编译期提示 ──");
        ShowCaptured(sb, "string? 与 string 在 IL 层是同一个 System.String，没有运行时区别。");
        ShowCaptured(sb, $"typeof(string?) 直接写会报 CS8639 —— 编译器压根不让你把 ? 带到运行时");
        ShowCaptured(sb, $"typeof(string).FullName → {typeof(string).FullName}，Nullable.GetUnderlyingType(string) → {Nullable.GetUnderlyingType(typeof(string))?.FullName ?? "(null，说明 string 不是 Nullable<T>)"}");
        ShowCaptured(sb, "所以 string? 挡不住反射/JSON 塞进来的 null，边界处仍要显式校验。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 别用 == null 判断 string.IsNullOrEmpty ──");
        foreach (var s in new string?[] { null, "", "  ", "x" })
        {
            ShowCaptured(sb, $"  {Format_Show(s),-8} IsNullOrEmpty={string.IsNullOrEmpty(s),-6} IsNullOrWhiteSpace={string.IsNullOrWhiteSpace(s)}");
        }
    }

    private static string Format_Show(string? s) => s is null ? "null" : $"\"{s}\"";

    private static int ExpensiveCall() => throw new InvalidOperationException("不该被调用");

    // typeof(string?) 无法编译（CS8639），这个演示改成运行时查 Nullable<T> 了

    internal sealed record Address(string City, string Province, string? District);
}
