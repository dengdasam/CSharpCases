namespace CSharpCases.Cases;

/// <summary>
/// 117 委托与柯里化：<c>Func</c> 闭包 + 手写 partial。
/// 教学点：Python 的 <c>functools.partial</c> 和柯里化都是「先固化一部分参数，得到新函数」。
/// C# 没有内建 partial，但用 lambda + 闭包一行就能做到；关键是理解
/// **闭包捕获的是变量而不是值**，这决定了循环里创建委托时的经典 bug。
/// </summary>
public static class Case117
{
    public static string Number => "117";
    public static string Title => "委托与柯里化";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        sb.AppendLine("── 1. 委托的三种写法 ──");
        Func<int, int, int> add1 = delegate (int a, int b) { return a + b; };
        Func<int, int, int> add2 = (a, b) => a + b;
        static int AddImpl(int a, int b) => a + b;
        Func<int, int, int> add3 = AddImpl;
        sb.AppendLine($"匿名方法 2+3={add1(2, 3)}，lambda 2+3={add2(2, 3)}，方法组 2+3={add3(2, 3)}");
        sb.AppendLine($"三者最终都是 Func<int,int,int>，编译器生成的类型是 {add2.GetType().Name}");

        sb.AppendLine();
        sb.AppendLine("── 2. partial（手动偏应用）：固化前几个参数 ──");
        Func<int, int, int> multiply = (a, b) => a * b;
        var double2 = Partial(multiply, 2);
        var triple = Partial(multiply, 3);
        sb.AppendLine($"Partial(multiply, 2)(21) = {double2(21)}");
        sb.AppendLine($"Partial(multiply, 3)(14) = {triple(14)}");
        sb.AppendLine("实现就是一个 lambda 捕获住第一个参数——没有魔法。");

        sb.AppendLine();
        sb.AppendLine("── 3. 柯里化：一次只吃一个参数 ──");
        Func<int, Func<int, Func<int, int>>> curriedAdd = a => b => c => a + b + c;
        sb.AppendLine($"curriedAdd(1)(2)(3) = {curriedAdd(1)(2)(3)}");
        var add10 = curriedAdd(10);
        sb.AppendLine($"curriedAdd(10) 得到新函数，add10(1)(2) = {add10(1)(2)}（部分应用）");
        sb.AppendLine("Curry 把 f(a,b,c) 变成 f(a)(b)(c)，每次返回的新函数都是一个闭包。");

        sb.AppendLine();
        sb.AppendLine("── 4. 通用 Curry / Uncurry ──");
        Func<int, int, int> raw = (a, b) => a * 100 + b;
        var curried = Curry(raw);
        sb.AppendLine($"Curry(raw)(3)(7) = {curried(3)(7)}");
        sb.AppendLine($"Uncurry(Curry(raw))(3, 7) = {Uncurry(curried)(3, 7)}（绕一圈回到原函数）");

        sb.AppendLine();
        sb.AppendLine("── 5. 闭包捕获的是变量，不是值（头号坑）──");
        var actions = new List<Func<int>>();
        for (var i = 0; i < 3; i++)
            actions.Add(() => i);          // 捕获的是循环变量 i 本身
        sb.AppendLine($"for 循环里创建 3 个委托，调用结果：[{string.Join(",", actions.Select(a => a()))}] ← 全是 3！");
        sb.AppendLine("修法一：循环体内 var captured = i; 再捕获 captured");
        sb.AppendLine("修法二（C# 5+）：改用 foreach，每次迭代是独立变量");
        var actions2 = new List<Func<int>>();
        foreach (var n in new[] { 0, 1, 2 }) actions2.Add(() => n);
        sb.AppendLine($"foreach 版本：[{string.Join(",", actions2.Select(a => a()))}] ← 正确");

        sb.AppendLine();
        sb.AppendLine("── 6. 闭包的生命周期：能延长变量寿命 ──");
        var counter = MakeCounter();
        sb.AppendLine($"连续调用 MakeCounter() 返回的委托三次 → {counter()}, {counter()}, {counter()}");
        var counter2 = MakeCounter();
        sb.AppendLine($"新开一个计数器 → {counter2()}（各自独立，互不影响）");
        sb.AppendLine("闭包让局部变量逃逸到堆上，活得比方法调用还久——这既是能力也是内存泄漏的来源。");

        sb.AppendLine();
        sb.AppendLine("── 7. 组合（Compose / Pipe）──");
        Func<int, int> inc = x => x + 1;
        Func<int, int> square = x => x * x;
        sb.AppendLine($"Compose(inc, square)(3) = {Compose(inc, square)(3)}（先 inc 再 square）");
        sb.AppendLine($"Compose(square, inc)(3) = {Compose(square, inc)(3)}（先 square 再 inc）");
        sb.AppendLine("Compose 不满足交换律，顺序写错结果就错——这点和数学里的函数复合一致。");

        sb.AppendLine();
        sb.AppendLine("── 8. 委托的相等性与内存泄漏 ──");
        Action handler = () => { };
        Action handler2 = handler;
        handler += () => { };
        sb.AppendLine($"handler2 == handler → {handler2 == handler}（多播后不再相等）");
        sb.AppendLine($"handler 的调用列表长度 = {handler.GetInvocationList().Length}");
        sb.AppendLine("注册事件后必须用 -= 取消订阅：");
        sb.AppendLine("注册事件后用 -= 取消，否则发布者会一直持有订阅者引用——这是 WPF/WinForms 内存泄漏的头号原因。");

        sb.AppendLine();
        sb.AppendLine("── 9. 何时该用 Func，何时该用 interface ──");
        var guide = new (string Scene, string Verdict)[]
        {
            ("一次性的简单回调（排序、过滤、事件）", "Func/Action"),
            ("有多个相关方法（仓储、策略）", "interface"),
            ("需要被 DI 容器注入/替换实现", "interface"),
            ("需要被序列化或反射枚举", "interface 或抽象类"),
            ("纯粹的参数化算法", "Func/Action"),
        };
        foreach (var (scene, verdict) in guide)
            sb.AppendLine($"  {scene,-36}{verdict}");

        return sb.ToString().TrimEnd();
    }

    internal static Func<T2, TResult> Partial<T1, T2, TResult>(Func<T1, T2, TResult> f, T1 arg1)
        => arg2 => f(arg1, arg2);

    internal static Func<T1, Func<T2, TResult>> Curry<T1, T2, TResult>(Func<T1, T2, TResult> f)
        => a => b => f(a, b);

    internal static Func<T1, T2, TResult> Uncurry<T1, T2, TResult>(Func<T1, Func<T2, TResult>> f)
        => (a, b) => f(a)(b);

    internal static Func<T, TResult> Compose<T, TMid, TResult>(Func<T, TMid> first, Func<TMid, TResult> second)
        => x => second(first(x));

    internal static Func<int> MakeCounter()
    {
        var n = 0;
        return () => ++n;
    }
}
