using System.Collections;
using System.Runtime.CompilerServices;
using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 197 题 · 泛型与约束
///
/// C# 的泛型是**运行时具体化**的（reified）——`List&lt;int&gt;` 和 `List&lt;string&gt;`
/// 是两个真实不同的类型，各自有独立的静态字段。这跟 Java 的类型擦除完全不同。
///
/// 本题覆盖五块：
///   1. 五种约束（class / struct / new() / 接口 / 基类）各自解锁什么能力
///   2. 泛型方法 vs 泛型类
///   3. 协变（out）/ 逆变（in）——什么时候能用、什么时候不能
///   4. 泛型与反射：typeof(T)、default(T)、静态字段不共享
///   5. 常见误用：约束加多了失去灵活性、忘了约束导致装箱
/// </summary>
public static class Case197
{
    // ── 1. 约束演示 ──────────────────────────────────────────

    /// <summary>无约束：T 只能当 object 用，啥也不能干。</summary>
    public static string DescribePlain<T>(T value) => $"值 = {value}（类型 {typeof(T).Name}）";

    /// <summary>class 约束：可以用 null 判断、可以赋 null。</summary>
    public static string DescribeRef<T>(T value) where T : class
        => value is null ? "null 引用" : $"引用类型，ToString 长度 {value.ToString()?.Length ?? 0}";

    /// <summary>struct 约束：不会有 null，不装箱。</summary>
    public static string DescribeValue<T>(T value) where T : struct
        => $"值类型，大小 {Unsafe.SizeOf<T>()} 字节，默认值 {default(T)}";

    /// <summary>new() 约束：可以 new T()。</summary>
    public static T CreateInstance<T>() where T : new() => new T();

    /// <summary>接口约束：可以调接口方法。IComparable 是最常用的。</summary>
    public static T Max<T>(T a, T b) where T : IComparable<T>
        => a.CompareTo(b) >= 0 ? a : b;

    /// <summary>基类约束：可以调基类成员。</summary>
    public static string DescribeBase<T>(T value) where T : Exception
        => $"{value.GetType().Name}: {value.Message}";

    /// <summary>多个约束叠加：struct + 接口。顺序必须是主约束在前。</summary>
    public static T CreateAndCompare<T>(T a, T b) where T : struct, IComparable<T>
        => a.CompareTo(b) >= 0 ? a : b;

    /// <summary>notnull 约束（C# 8+）：允许 T 为不可空类型，阻止传可空引用。</summary>
    public static string NotNullDemo<T>(T value) where T : notnull
        => $"notnull 约束，值 = {value}";

    /// <summary>unmanaged 约束（C# 7.3+）：T 必须是「非托管类型」，可直接取指针。</summary>
    public static int SizeOfUnmanaged<T>() where T : unmanaged => Unsafe.SizeOf<T>();

    /// <summary>自引用约束（CRTP 风格）：T 必须继承自 Base&lt;T&gt;。</summary>
    public abstract class Node<T> where T : Node<T>
    {
        public T? Next { get; set; }
        public abstract string Label();
    }

    public sealed class IntNode : Node<IntNode>
    {
        public int Value { get; init; }
        public override string Label() => $"IntNode({Value})";
    }

    // ── 2. 协变与逆变 ────────────────────────────────────────

    public static void Run()
    {
        Show("── 1. 无约束 vs 有约束：约束解锁能力 ──");
        Show($"  DescribePlain(42)          = {DescribePlain(42)}");
        Show($"  DescribePlain(\"abc\")       = {DescribePlain("abc")}");
        Show($"  DescribeRef(\"hello\")       = {DescribeRef("hello")}");
        Show($"  DescribeRef<string>(null!) = {DescribeRef<string>(null!)}");
        Show($"  DescribeValue(3.14)        = {DescribeValue(3.14)}");
        Show($"  DescribeValue(DateTime)    = {DescribeValue(new DateTime(2026, 1, 1))}  ← 8 字节（内部一个 ulong）");
        Show("  无约束的 T 只能当 object：不能 new、不能比大小、不能调任何方法（除 object 自带的）。");
        Show("  约束就是「向编译器承诺 T 有什么能力」，作为交换你获得了调用这些能力的许可。");
        Show();

        Show("── 2. new() 约束：泛型工厂 ──");
        var sb = CreateInstance<System.Text.StringBuilder>();
        Show($"  CreateInstance<StringBuilder>() → {sb.GetType().Name}，容量 {sb.Capacity}");
        var list = CreateInstance<List<int>>();
        list.Add(1); list.Add(2);
        Show($"  CreateInstance<List<int>>()     → 加了两个元素，Count = {list.Count}");
        Show($"  ⚠ new() 只支持无参构造。要带参数只能传委托：Func<int, T>");
        Show();

        Show("── 3. 接口约束：泛型算法的地基 ──");
        Show($"  Max(3, 7)            = {Max(3, 7)}");
        Show($"  Max(\"apple\", \"banana\")= {Max("apple", "banana")}");
        Show($"  Max(3.14, 2.71)      = {Max(3.14, 2.71)}");
        Show($"  Max(DateTime 2026, 2027) = {Max(new DateTime(2026, 1, 1), new DateTime(2027, 1, 1)):yyyy-MM-dd}");
        Show("  一个 IComparable<T> 约束，就让 Max 对所有可比较类型通用，且**零装箱**。");
        Show();

        Show("── 4. 基类约束：能调基类成员 ──");
        Show($"  DescribeBase(new ArgumentException(\"参数不合法\"))");
        Show($"    → {DescribeBase(new ArgumentException("参数不合法"))}");
        Show($"  DescribeBase(new InvalidOperationException(\"状态不对\"))");
        Show($"    → {DescribeBase(new InvalidOperationException("状态不对"))}");
        Show();

        Show("── 5. 约束组合与顺序规则 ──");
        Show($"  CreateAndCompare(1.5, 2.5) = {CreateAndCompare(1.5, 2.5)}（double 有公共无参构造）");
        Show("  顺序硬性规定：");
        Show("    where T : class / struct / notnull / unmanaged   ← 主约束，只能一个，放最前");
        Show("    where T : 基类                                    ← 最多一个");
        Show("    where T : 接口1, 接口2, ...                       ← 任意多个");
        Show("    where T : new()                                   ← 必须放最后");
        Show("  写成 where T : new(), IComparable<T> 会报 CS0401。");
        Show();

        Show("── 6. notnull 与 unmanaged：编译器帮你查空和指针 ──");
        Show($"  NotNullDemo(42)     = {NotNullDemo(42)}");
        Show($"  NotNullDemo(\"x\")    = {NotNullDemo("x")}");
        Show($"  // NotNullDemo<string?>(null) 编译期就警告");
        Show($"  SizeOfUnmanaged<int>()    = {SizeOfUnmanaged<int>()} 字节");
        Show($"  SizeOfUnmanaged<double>() = {SizeOfUnmanaged<double>()} 字节");
        Show($"  SizeOfUnmanaged<Guid>()   = {SizeOfUnmanaged<Guid>()} 字节");
        Show("  unmanaged 约束允许直接 fixed / stackalloc / Span<T>，是做高性能 IO 的必备。");
        Show("  string 不满足 unmanaged（含引用），所以 SizeOfUnmanaged<string>() 编译不过。");
        Show();

        Show("── 7. 自引用约束：泛型链表的类型安全 ──");
        var n1 = new IntNode { Value = 1 };
        var n2 = new IntNode { Value = 2 };
        n1.Next = n2;
        Show($"  n1 = {n1.Label()}, n1.Next = {n1.Next.Label()}");
        Show("  where T : Node<T> 保证「Next 的类型就是子类自己」，不会出现 IntNode.Next 指向别的节点类型。");
        Show("  这个模式叫 CRTP（奇异递归模板模式），EF Core 的实体基类、Builder 模式都用它。");
        Show();

        Show("── 8. 泛型类型是「运行时具体化」的：类型信息保留 ──");
        Show($"  typeof(List<int>) == typeof(List<string>) ？ {typeof(List<int>) == typeof(List<string>)}");
        Show($"  typeof(List<int>).FullName = {typeof(List<int>).FullName}");
        Show($"  typeof(List<>).IsGenericTypeDefinition = {typeof(List<>).IsGenericTypeDefinition}");
        Show($"  typeof(List<int>).GetGenericArguments()[0] = {typeof(List<int>).GetGenericArguments()[0].Name}");
        Show("  这跟 Java 的「类型擦除」完全不同：C# 运行时真的有两个 List 类型。");
        Show();

        Show("── 9. 每个封闭泛型类型有独立的静态字段 ──");
        Counter<int>.Increment();
        Counter<int>.Increment();
        Counter<string>.Increment();
        Show($"  Counter<int>.Count    = {Counter<int>.Count}");
        Show($"  Counter<string>.Count = {Counter<string>.Count}");
        Show("  这就是「泛型缓存」的原理——按类型各存一份，常用来做类型→值的缓存表。");
        Show();

        Show("── 10. 协变（out）：子类集合能当父类集合用 ──");
        // IEnumerable<out T> 是协变的
        IEnumerable<string> strings = new List<string> { "a", "b" };
        IEnumerable<object> objects = strings;    // 合法：string 是 object 的子类型
        Show($"  IEnumerable<string> → IEnumerable<object> 赋值成功，元素 {string.Join(",", objects)}");
        Show($"  原因：IEnumerable<out T> 的 T 只出现在「产出」位置（返回值），不会写入，所以安全。");
        Show();
        Show("  但 List<T> 不能协变：");
        Show($"  List<string> 赋给 List<object> ？→ 编译错误 CS0266");
        Show("  因为 List 有 Add(T)，是「消费」位置；若能协变，就能往 List<string> 里塞 object 了。");
        Show();

        Show("── 11. 逆变（in）：父类比较器能当子类比较器用 ──");
        IComparer<object> objectComparer = Comparer<object>.Create((x, y) =>
            string.Compare(x?.ToString(), y?.ToString(), StringComparison.Ordinal));
        IComparer<string> stringComparer = objectComparer;   // 合法：IComparer<in T>
        var words = new[] { "banana", "apple", "cherry" };
        Array.Sort(words, stringComparer);
        Show($"  IComparer<object> → IComparer<string> 赋值成功");
        Show($"  用它排序结果：{string.Join(", ", words)}");
        Show("  IComparer<in T> 的 T 只在「消费」位置（参数），所以父类比较器能处理子类，安全。");
        Show();

        Show("── 12. 协变逆变的规则一句话 ──");
        Show("  out T（协变）：T 只出现在返回值 → 可以用更**具体**的类型替换");
        Show("  in T（逆变） ：T 只出现在参数   → 可以用更**宽泛**的类型替换");
        Show("  记忆法：out = 从里面出来 = 产出，产出可以当成更抽象的；");
        Show("          in  = 往里面去   = 消费，消费者能吃更抽象的东西就能吃更具体的。");
        Show();

        Show("── 13. 常见误用 A：约束加太多，失去复用性 ──");
        Show("  反例：where T : class, IDisposable, IComparable<T>, new()");
        Show("  四个约束加下去，能用的类型已经没几个，泛型就退化成「只有三五个类型的 union」。");
        Show("  更好的做法：只约束真正用到的那一个能力，其他用接口拆分。");
        Show();

        Show("── 14. 常见误用 B：忘了约束导致装箱 ──");
        Show("  反例（每个值类型都要装箱）：");
        Show("    int Sum(IEnumerable values) { foreach (object o in values) total += (int)o; }");
        Show("  正例（零装箱）：");
        Show($"    T Sum<T>(IEnumerable<T> values) where T : INumber<T>");
        Show("  .NET 7+ 的泛型数学（INumber<T>）让「泛型求和」不用装箱，也不用为每种数值类型写一遍。");
        Show();

        Show("── 15. 泛型方法的类型推断：什么时候要显式写 ──");
        Show($"  Max(3, 7) 自动推断 T=int：{Max(3, 7)}");
        Show($"  Max<long>(3, 7) 显式指定 T=long：{Max<long>(3, 7)}");
        Show($"  推断不出来时要显式写，例如：Max<string>(null!, null!)、CreateInstance<MyType>()");
        Show("  常见报错 CS0411「无法从用法中推断类型参数」——就是这里出的问题。");
        Show();

        Show("本题要点：");
        Show("  1. 约束 = 向编译器承诺能力，换来调用许可；只加真正用到的。");
        Show("  2. new() 必须放最后；class/struct/notnull/unmanaged 只能有一个。");
        Show("  3. out = 协变（产出、可替换成更具体的），in = 逆变（消费、可替换成更宽泛的）。");
        Show("  4. 泛型是运行时具体化的，每个封闭类型有独立静态字段（可做类型缓存）。");
        Show("  5. 泛型 + 约束才能真正零装箱；object + 强转是最差的写法。");
    }

    /// <summary>演示「每个封闭泛型类型独立静态字段」。</summary>
    public static class Counter<T>
    {
        public static int Count { get; private set; }
        public static void Increment() => Count++;
    }
}
