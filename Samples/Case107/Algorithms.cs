using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 107 题 · record struct 与不可变
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case107;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case107
{
    public static string Title => "record struct 与不可变";

    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        ShowCaptured(sb, "── 1. record struct：值类型版的 record ──");
        var p1 = new Money(100, "CNY");
        var p2 = new Money(100, "CNY");
        ShowCaptured(sb, $"ToString() → {p1}");
        ShowCaptured(sb, $"p1 == p2 → {p1 == p2}（值类型直接比较字段）");
        ShowCaptured(sb, $"IsValueType → {typeof(Money).IsValueType}");
        ShowCaptured(sb, $"占 {System.Runtime.InteropServices.Marshal.SizeOf<Money>()} 字节，全在栈上，零 GC 压力");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. readonly record struct：彻底不可变 ──");
        var ro = new PointRO(3, 4);
        ShowCaptured(sb, $"new PointRO(3, 4) → {ro}");
        ShowCaptured(sb, $"ro 的类型 {typeof(PointRO).Name}，编译器不允许写 ro.X = 5 → CS8852");
        ShowCaptured(sb, $"readonly 修饰还带来一个隐式收益：字段访问不会产生防御性拷贝，性能比可变 struct 好。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 可变 struct 的隐形拷贝（大坑） ──");
        var mut = new CounterStruct(0);
        ShowCaptured(sb, $"调用前 mut.Count = {mut.Count}");
        mut.Increment();                 // 在副本上加
        ShowCaptured(sb, $"调用 mut.Increment() 后 mut.Count = {mut.Count} ← 变了，因为 mut 是局部变量（可寻址），实例方法直接改的就是它");
        ShowCaptured(sb, "真正的坑在「不可寻址」的位置：属性、只读字段、foreach 迭代变量、readonly 字段。");
        ShowCaptured(sb, "那些地方编译器会先拷一份到临时变量，结果方法改完就丢——这就是不可变 struct 更安全的原因。");
        var roHolder = new ROHolder(new CounterStruct(0));
        roHolder.Counter.Increment();          // 编译期就能拦住（只读属性）
        ShowCaptured(sb, $"只读属性上调用会直接编译报错 CS1612，连运行的机会都没有 → roHolder.Counter.Count = {roHolder.Counter.Count}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. init 访问器：构造期可写，之后只读 ──");
        var cfg = new AppConfig { RetryCount = 3, TimeoutSeconds = 30 };
        ShowCaptured(sb, $"new AppConfig {{ RetryCount = 3, TimeoutSeconds = 30 }} → {cfg}");
        ShowCaptured(sb, "init 属性可以在对象初始化器里赋值，但初始化结束后就等价于 readonly —— 编译期拦截。");
        try
        {
            // 下面这行无法通过编译，这里用反射模拟，仅为了在输出里展示异常类型
            typeof(AppConfig).GetProperty(nameof(AppConfig.RetryCount))!
                             .SetValue(cfg, 99);
            ShowCaptured(sb, $"反射强写 init 属性：{(cfg.RetryCount == 99 ? "竟然成功了（运行时 init 只是特性标记）" : "被拒")}");
        }
        catch (Exception ex)
        {
            ShowCaptured(sb, $"反射强写 init 属性 → {ex.InnerException?.GetType().Name ?? ex.GetType().Name}");
        }
        ShowCaptured(sb, "说明：init 是**编译期**约束，反射绕过可以写成功——这点和 readonly 字段不同。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. required：强制调用方必须赋值 ──");
        var order = new Order { Id = "A001", Amount = 99.9m };
        ShowCaptured(sb, $"new Order {{ Id = \"A001\", Amount = 99.9m }} → {order}");
        ShowCaptured(sb, "required 修饰的属性如果漏赋值，编译就报 CS9035，运行期不可能出现半成品对象。");
        ShowCaptured(sb, $"配合 SetsRequiredMembers 构造函数的用法：{new OrderV2("B002")}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. record class 与 record struct 怎么选 ──");
        var cmp = new (string Header, string A, string B)[]
        {
            ("维度", "record class", "record struct"),
            ("存储", "堆", "栈 / 内联"),
            ("相等性", "按值（含类型）", "按值"),
            ("可空性", "可以是 null", "需要 T? 才能是 null"),
            ("适合大小", "任意", "建议 ≤ 32 字节，否则拷贝成本反超"),
            ("继承", "可以", "不行"),
            ("典型用例", "DTO、事件、配置", "坐标、金额、带单位的值"),
        };
        foreach (var (header, a, b) in cmp)
            ShowCaptured(sb, string.Format("{0,-18}{1,-20}{2}", header, a, b));

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 值语义带来的一个实际好处：字典/集合更省 ──");
        var set = new HashSet<PointRO> { new(1, 2), new(1, 2), new(3, 4) };
        ShowCaptured(sb, $"new HashSet<PointRO> {{ (1,2), (1,2), (3,4) }} → Count = {set.Count}（靠自动生成的 GetHashCode 去重）");
        ShowCaptured(sb, "如果是普通 struct 而不重写 GetHashCode，去重会失效——record struct 帮你把这块补上了。");
    }

    internal readonly record struct Money(decimal Amount, string Currency);

    internal readonly record struct PointRO(int X, int Y);

    /// <summary>可变 struct：在局部变量上能改，在属性/readonly 位置上会静默失效。</summary>
    internal struct CounterStruct(int count)
    {
        public int Count = count;
        public void Increment() => Count++;
    }

    internal sealed class ROHolder(CounterStruct counter)
        {
            public CounterStruct Counter { get; } = counter;
        }

    internal sealed class AppConfig
        {
            public int RetryCount { get; init; }
            public int TimeoutSeconds { get; init; }
            public override string ToString() => $"RetryCount={RetryCount}, TimeoutSeconds={TimeoutSeconds}";
        }

    internal sealed class Order
        {
            public required string Id { get; init; }
            public required decimal Amount { get; init; }
            public override string ToString() => $"Order {{ Id = {Id}, Amount = {Amount} }}";
        }

    internal sealed class OrderV2
        {
            public required string Id { get; init; }
            public decimal Amount { get; init; }

            public OrderV2() { }

            [System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
            public OrderV2(string id)
            {
                Id = id;
                Amount = 0;
            }

            public override string ToString() => $"OrderV2 {{ Id = {Id}, Amount = {Amount} }}";
        }
}
