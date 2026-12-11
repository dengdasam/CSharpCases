using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 117 题 · 委托与柯里化
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case117;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case117
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        ShowCaptured(sb, "── 1. 委托的三种写法 ──");
        Func<int, int, int> add1 = delegate (int a, int b) { return a + b; };
        Func<int, int, int> add2 = (a, b) => a + b;
        static int AddImpl(int a, int b) => a + b;
        Func<int, int, int> add3 = AddImpl;
        ShowCaptured(sb, $"匿名方法 2+3={add1(2, 3)}，lambda 2+3={add2(2, 3)}，方法组 2+3={add3(2, 3)}");
        ShowCaptured(sb, $"三者最终都是 Func<int,int,int>，编译器生成的类型是 {add2.GetType().Name}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. partial（手动偏应用）：固化前几个参数 ──");
        Func<int, int, int> multiply = (a, b) => a * b;
        var double2 = Partial(multiply, 2);
        var triple = Partial(multiply, 3);
        ShowCaptured(sb, $"Partial(multiply, 2)(21) = {double2(21)}");
        ShowCaptured(sb, $"Partial(multiply, 3)(14) = {triple(14)}");
        ShowCaptured(sb, "实现就是一个 lambda 捕获住第一个参数——没有魔法。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 柯里化：一次只吃一个参数 ──");
        Func<int, Func<int, Func<int, int>>> curriedAdd = a => b => c => a + b + c;
        ShowCaptured(sb, $"curriedAdd(1)(2)(3) = {curriedAdd(1)(2)(3)}");
        var add10 = curriedAdd(10);
        ShowCaptured(sb, $"curriedAdd(10) 得到新函数，add10(1)(2) = {add10(1)(2)}（部分应用）");
        ShowCaptured(sb, "Curry 把 f(a,b,c) 变成 f(a)(b)(c)，每次返回的新函数都是一个闭包。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 通用 Curry / Uncurry ──");
        Func<int, int, int> raw = (a, b) => a * 100 + b;
        var curried = Curry(raw);
        ShowCaptured(sb, $"Curry(raw)(3)(7) = {curried(3)(7)}");
        ShowCaptured(sb, $"Uncurry(Curry(raw))(3, 7) = {Uncurry(curried)(3, 7)}（绕一圈回到原函数）");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 闭包捕获的是变量，不是值（头号坑）──");
        var actions = new List<Func<int>>();
        for (var i = 0; i < 3; i++)
            actions.Add(() => i);          // 捕获的是循环变量 i 本身
        ShowCaptured(sb, $"for 循环里创建 3 个委托，调用结果：[{string.Join(",", actions.Select(a => a()))}] ← 全是 3！");
        ShowCaptured(sb, "修法一：循环体内 var captured = i; 再捕获 captured");
        ShowCaptured(sb, "修法二（C# 5+）：改用 foreach，每次迭代是独立变量");
        var actions2 = new List<Func<int>>();
        foreach (var n in new[] { 0, 1, 2 }) actions2.Add(() => n);
        ShowCaptured(sb, $"foreach 版本：[{string.Join(",", actions2.Select(a => a()))}] ← 正确");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 闭包的生命周期：能延长变量寿命 ──");
        var counter = MakeCounter();
        ShowCaptured(sb, $"连续调用 MakeCounter() 返回的委托三次 → {counter()}, {counter()}, {counter()}");
        var counter2 = MakeCounter();
        ShowCaptured(sb, $"新开一个计数器 → {counter2()}（各自独立，互不影响）");
        ShowCaptured(sb, "闭包让局部变量逃逸到堆上，活得比方法调用还久——这既是能力也是内存泄漏的来源。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 组合（Compose / Pipe）──");
        Func<int, int> inc = x => x + 1;
        Func<int, int> square = x => x * x;
        ShowCaptured(sb, $"Compose(inc, square)(3) = {Compose(inc, square)(3)}（先 inc 再 square）");
        ShowCaptured(sb, $"Compose(square, inc)(3) = {Compose(square, inc)(3)}（先 square 再 inc）");
        ShowCaptured(sb, "Compose 不满足交换律，顺序写错结果就错——这点和数学里的函数复合一致。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 委托的相等性与内存泄漏 ──");
        Action handler = () => { };
        Action handler2 = handler;
        handler += () => { };
        ShowCaptured(sb, $"handler2 == handler → {handler2 == handler}（多播后不再相等）");
        ShowCaptured(sb, $"handler 的调用列表长度 = {handler.GetInvocationList().Length}");
        ShowCaptured(sb, "注册事件后必须用 -= 取消订阅：");
        ShowCaptured(sb, "注册事件后用 -= 取消，否则发布者会一直持有订阅者引用——这是 WPF/WinForms 内存泄漏的头号原因。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 何时该用 Func，何时该用 interface ──");
        var guide = new (string Scene, string Verdict)[]
        {
            ("一次性的简单回调（排序、过滤、事件）", "Func/Action"),
            ("有多个相关方法（仓储、策略）", "interface"),
            ("需要被 DI 容器注入/替换实现", "interface"),
            ("需要被序列化或反射枚举", "interface 或抽象类"),
            ("纯粹的参数化算法", "Func/Action"),
        };
        foreach (var (scene, verdict) in guide)
            ShowCaptured(sb, $"  {scene,-36}{verdict}");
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
