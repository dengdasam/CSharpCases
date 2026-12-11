namespace CSharpCases.Cases;

/// <summary>
/// 105 类型系统与可空性：值类型 / 引用类型 / 可空引用类型 / <see cref="Nullable{T}"/>。
/// 教学点：这是 C# 与 Python 差异最大的一块。Python 里「变量是名字绑定」，类型跟着对象走；
/// C# 里类型是变量的属性，且分成值类型（栈/内联，复制即深拷贝）与引用类型（堆，复制只复制指针）。
/// 判断 null 的能力也完全不同：值类型默认不能为 null，需要 <c>T?</c> 显式包装。
/// </summary>
public static class Case105
{
    public static string Number => "105";
    public static string Title => "类型系统与可空性";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        sb.AppendLine("── 1. 值类型：赋值即拷贝 ──");
        var s1 = new MutablePoint(1, 2);
        var s2 = s1;                 // 逐字段复制
        s2.X = 99;
        sb.AppendLine($"s1 = {s1}, s2 = {s2}  ← 改 s2 不影响 s1");
        sb.AppendLine($"ReferenceEquals(s1, s2) 永远 false → {ReferenceEquals(s1, s2)}（值类型装箱后才是两个不同对象）");

        sb.AppendLine();
        sb.AppendLine("── 2. 引用类型：赋值只复制引用 ──");
        var c1 = new PointClass(1, 2);
        var c2 = c1;
        c2.X = 99;
        sb.AppendLine($"c1 = {c1}, c2 = {c2}  ← 同一个对象，改一个两边都变");
        sb.AppendLine($"ReferenceEquals(c1, c2) → {ReferenceEquals(c1, c2)}");

        sb.AppendLine();
        sb.AppendLine("── 3. 值类型放在哪：栈还是堆？ ──");
        sb.AppendLine("这是面试里最容易被过度简化的问题。准确说法：");
        sb.AppendLine("  · 局部值类型变量 → 栈（或寄存器）");
        sb.AppendLine("  · 引用类型对象的字段 → 跟着对象在堆上，**内联**存放，不是单独分配");
        sb.AppendLine("  · 被装箱 / 作为 object 传递 → 堆上新建一个包装对象");
        sb.AppendLine("  · 静态字段 → 高频堆（High Frequency Heap）");
        var holder = new Holder();
        sb.AppendLine($"Holder 是一个 class，里面的 MutablePoint 字段在堆上内联，不单独分配 → holder.P.X = {holder.P.X}（默认值，说明字段是内联的）");
        sb.AppendLine($"但把它转成 object 就装箱了：ReferenceEquals(holder.P, holder.P) = {ReferenceEquals(holder.P, holder.P)} ← 每次装箱都是新对象");

        sb.AppendLine();
        sb.AppendLine("── 4. 装箱与拆箱：值类型进 object ──");
        object boxed = 42;           // 装箱：堆上分配
        int unboxed = (int)boxed;    // 拆箱：把值抠出来
        sb.AppendLine($"object boxed = 42; (int)boxed → {unboxed}，类型校验通过");
        try
        {
            _ = (long)boxed;         // 拆箱必须精确类型
        }
        catch (InvalidCastException ex)
        {
            sb.AppendLine($"但 (long)boxed 抛 {ex.GetType().Name} —— 拆箱不做隐式转换，只认原始类型");
        }
        sb.AppendLine("装箱是性能杀手：一个 int 装箱要分配 24 字节对象头 + 数据。LINQ 里对值类型集合大量调用 object 方法就会中招。");

        sb.AppendLine();
        sb.AppendLine("── 5. Nullable<T> 的底层 ──");
        int? maybe = null;
        int? maybeNot = 5;
        sb.AppendLine($"int? 的底层类型是 {typeof(int?).Name}，是否结构体 → {typeof(int?).IsValueType}");
        sb.AppendLine($"Nullable.GetUnderlyingType(typeof(int?)) → {Nullable.GetUnderlyingType(typeof(int?))?.Name}");
        sb.AppendLine($"List<int?> 里 null 元素实际存的是 HasValue=false 的空壳 → {new int?[] { null, 5 }.Length} 个元素");
        sb.AppendLine($"maybe = null → HasValue={maybe.HasValue}；maybeNot = 5 → HasValue={maybeNot.HasValue}，Value={maybeNot.Value}");
        sb.AppendLine("坑：int? 有值但值为 0 时，x == null 是 false、x.HasValue 是 true、x.Value 是 0 ——");
        sb.AppendLine("      所以绝不能用 x == null 判断「有没有值」，两者不是一回事。");

        sb.AppendLine();
        sb.AppendLine("── 6. 可空引用类型是编译期注解 ──");
        sb.AppendLine("启用 <Nullable>enable</Nullable> 后：");
        sb.AppendLine("  string  name = null;   → 警告 CS8600（不该给不可空类型赋 null）");
        sb.AppendLine("  string? name = null;   → 合法");
        sb.AppendLine("  name.Length;           → 若 name 是 string? 会警告 CS8602（可能为 null 的解引用）");
        sb.AppendLine("但运行时这两个变量都是同一个 System.String 引用，没有任何检查。");

        sb.AppendLine();
        sb.AppendLine("── 7. 值类型 vs 引用类型速查 ──");
        sb.AppendLine(string.Format("{0,-16}{1,-26}{2}", "维度", "值类型 struct", "引用类型 class"));
        sb.AppendLine(string.Format("{0,-16}{1,-26}{2}", "存储", "栈 / 内联 / 寄存器", "堆，变量存指针"));
        sb.AppendLine(string.Format("{0,-16}{1,-26}{2}", "赋值语义", "逐字段复制", "复制指针（浅拷贝）"));
        sb.AppendLine(string.Format("{0,-16}{1,-26}{2}", "能否为 null", "不能（除非 T?）", "能（除非启用 NRT 并标注）"));
        sb.AppendLine(string.Format("{0,-16}{1,-26}{2}", "默认值", "全零构造", "null"));
        sb.AppendLine(string.Format("{0,-16}{1,-26}{2}", "继承", "不能继承（可实现接口）", "可以继承"));
        sb.AppendLine(string.Format("{0,-16}{1,-26}{2}", "装箱成本", "有（转 object 时）", "无"));
        sb.AppendLine(string.Format("{0,-16}{1,-26}{2}", "适合场景", "小、短命、值语义（坐标/金额）", "有身份、有行为、可能很大"));

        sb.AppendLine();
        sb.AppendLine("── 8. 一个经典陷阱：可变 struct 当字典键 ──");
        var key = new MutablePoint(1, 2);
        var dict = new Dictionary<MutablePoint, string> { [key] = "找到我" };
        key.X = 99;   // 改了键的字段
        sb.AppendLine($"改键之后 dict.TryGetValue(key) → {dict.TryGetValue(key, out var found)}，{(found is null ? "查不到了" : found)}");
        sb.AppendLine("原因：GetHashCode 基于字段值，改了字段就等于换了一把钥匙，旧的 Entry 永远留在桶里。");
        sb.AppendLine("结论：结构体要么设计成 readonly（不可变），要么永远别当字典键。");

        return sb.ToString().TrimEnd();
    }

    /// <summary>可变结构体——反面教材，专门用来演示坑。</summary>
    internal struct MutablePoint(int x, int y)
    {
        public int X = x;
        public int Y = y;
        public override readonly string ToString() => $"({X}, {Y})";
    }

    internal sealed class PointClass(int x, int y)
    {
        public int X { get; set; } = x;
        public int Y { get; set; } = y;
        public override string ToString() => $"({X}, {Y})";
    }

    internal sealed class Holder
    {
        public MutablePoint P;
    }
}
