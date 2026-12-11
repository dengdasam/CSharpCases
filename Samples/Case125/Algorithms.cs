using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 125 题 · 静态成员与扩展方法
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case125;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case125
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        ShowCaptured(sb, "── 1. 静态成员：属于类型，不属于实例 ──");
        ShowCaptured(sb, $"Counter.Total 初始 = {Counter.Total}");
        var c1 = new Counter();
        var c2 = new Counter();
        c1.Touch();
        c2.Touch();
        ShowCaptured(sb, $"创建 2 个实例并各 Touch 一次 → Total = {Counter.Total}（静态字段全实例共享）");
        ShowCaptured(sb, $"Counter.Create() → {Counter.Create().GetType().Name}（静态工厂方法）");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 静态构造函数：懒执行且线程安全 ──");
        ShowCaptured(sb, $"{SingletonDemo()}");
        ShowCaptured(sb, "静态构造函数由 CLR 保证「只执行一次，且多线程下自动加锁」，这是最简单的线程安全单例写法。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 扩展方法：给别人的类型加方法 ──");
        ShowCaptured(sb, $"\"宁波市海曙区\".Truncate(4) → {"宁波市海曙区".Truncate(4)}");
        ShowCaptured(sb, $"3.Times() → {3.Times()}");
        ShowCaptured(sb, $"[1,2,2,3,3,3].Mode() → {new[] { 1, 2, 2, 3, 3, 3 }.Mode()}");
        ShowCaptured(sb, "定义要求：static class + static 方法 + 第一个参数带 this。");
        ShowCaptured(sb, "调用时看起来像实例方法，实际编译成 StringExtensions.Truncate(\"…\", 4)。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 三条硬限制 ──");
        var limits = new (string Limit, string Detail)[]
        {
            ("不能访问私有成员", "扩展方法在类外部，完全拿不到 private/protected"),
            ("不能重写（无多态）", "编译期静态绑定：声明类型决定调哪个扩展方法，运行时不看实际类型"),
            ("不能覆盖已有方法", "实例方法永远优先，扩展方法只在「找不到实例方法」时才被考虑"),
        };
        foreach (var (l, d) in limits)
        ShowCaptured(sb, $"  · {l}：{d}");

        ShowCaptured(sb);
        ShowCaptured(sb, "第 2 条特别容易踩：");
        Base b = new Derived();
        Derived d2 = new Derived();
        object o = new Derived();

        // 同一个对象，三种不同的「声明类型」，走三个不同的扩展方法
        ShowCaptured(sb, $"  Base b = new Derived();   b.Describe() → {b.Describe()}");
        ShowCaptured(sb, $"  Derived d2 = new Derived(); d2.Describe() → {d2.Describe()}");
        ShowCaptured(sb, $"  object o = new Derived();   o.Describe() → {o.Describe()}");
        ShowCaptured(sb, "  三行指向的是同一个运行时对象，结果却完全不同——因为扩展方法按**声明类型**静态绑定。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 与 Python 猴子补丁的对比 ──");
        var cmp = new (string Dim, string Cs, string Py)[]
        {
            ("生效范围", "仅编译期可见（using 该命名空间）", "运行时全局生效"),
            ("能否访问私有", "不能", "能（Python 没有真正的私有）"),
            ("能否覆盖已有方法", "不能", "能（直接覆盖类属性）"),
            ("是否影响其他程序集", "不影响，需显式引用", "影响同进程所有代码"),
        };
        ShowCaptured(sb, string.Format("{0,-20}{1,-34}{2}", "维度", "C# 扩展方法", "Python monkey patch"));
        foreach (var (dim, cs, py) in cmp)
        ShowCaptured(sb, string.Format("{0,-20}{1,-34}{2}", dim, cs, py));
        ShowCaptured(sb, "结论：C# 扩展方法「作用域可控」，Python 猴补丁「强大但危险」。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. partial class：把类拆到多个文件 ──");
        var user = new PartialUser { Name = "张三" };
        ShowCaptured(sb, $"PartialUser.Validate() → {user.Validate()}");
        ShowCaptured(sb, "典型拆法：一个文件放「生成代码」（XAML 的 .g.cs、EF 的迁移、源生成器产出），");
        ShowCaptured(sb, "另一个文件放「手写逻辑」。重新生成时只覆盖前者，手写部分永远不受影响。");

        ShowCaptured(sb);
        ShowCaptured(sb, "partial 的三条规则：");
        ShowCaptured(sb, "  · 所有部分必须同一程序集、同一命名空间、同名；");
        ShowCaptured(sb, "  · 修饰符可分散写（一部分写 public，另一部分可不写）；");
        ShowCaptured(sb, "  · 接口、基类可分别声明（只要不冲突），成员不能重复。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 什么时候用扩展方法 ──");
        var guide = new (string Scene, string Verdict)[]
        {
            ("给 BCL 类型加通用能力（string/list/DateTime）", "✔ 正合适"),
            ("把工具函数变成「链式可读」风格", "✔ 正合适"),
            ("替代「静态工具类 + 命名空间前缀」", "✔ 正合适"),
            ("需要访问私有状态", "✘ 用成员方法"),
            ("需要多态（子类换实现）", "✘ 用虚方法/接口"),
            ("只是图省事，实际只在一个文件用", "✘ 直接写局部函数更轻"),
        };
        foreach (var (s, v) in guide)
        ShowCaptured(sb, $"  {s,-40}{v}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 命名建议 ──");
        ShowCaptured(sb, "扩展方法所在的命名空间要「最小化引用范围」——放 GlobalUsings 里会让它的存在感过强，");
        ShowCaptured(sb, "容易和 BCL 新增的同名方法冲突（比如 .NET 6 加了 string.Truncate 类 API 后就会歧义）。");
    }

    private static string SingletonDemo()
        {
            var a = Config.Instance;
            var b = Config.Instance;
            return $"Config.Instance 两次访问是同一对象 → {ReferenceEquals(a, b)}（静态构造函数的懒执行保证）";
        }

    internal sealed class Counter
        {
            public static int Total { get; private set; }

            public void Touch() => Total++;

            public static Counter Create() => new();
        }

    internal sealed class Config
        {
            private static int _loadCount;

            // 静态构造函数由 CLR 保证「只跑一次、多线程安全」
            static Config() => Instance = new Config();

            private Config() => LoadOrder = ++_loadCount;

            public static Config Instance { get; }
            public int LoadOrder { get; }
        }

    internal class Base { }

    internal sealed class Derived : Base { }
}

public class Base { }

public sealed class Derived : Base { }

/// <summary>扩展方法必须放在 static class 里。</summary>
internal static class Case125Extensions
{
    public static string Truncate(this string text, int maxLength)
        => text.Length <= maxLength ? text : text[..maxLength] + "…";

    public static int Times(this int n) => Enumerable.Range(1, n).Aggregate(1, (a, b) => a * b);

    public static T Mode<T>(this IEnumerable<T> source)
        => source.GroupBy(x => x).OrderByDescending(g => g.Count()).First().Key;

    public static string Describe(this Base b) => "Base 版本（声明类型是 Base）";

    public static string Describe(this Derived d) => "Derived 版本（声明类型是 Derived）";

    public static string Describe(this object o) => "object 版本（声明类型是 object）";
}

internal sealed partial class PartialUser
{
    public string Name { get; set; } = "";

    /// <summary>手写部分：业务逻辑。</summary>
    public string Validate() => string.IsNullOrWhiteSpace(Name) ? "名称不能为空" : $"{Name} 校验通过";
}
