using System.Reflection;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 114 题 · 特性与反射
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case114;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case114
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();
        var t = typeof(OrderService114);

        ShowCaptured(sb, "── 1. 读取类上的特性 ──");
        var desc = t.GetCustomAttribute<DescriptionAttribute>();
        ShowCaptured(sb, $"[Description(\"{desc?.Text}\")] 挂在 {t.Name} 上 → 读到 \"{desc?.Text}\"");
        var tags = t.GetCustomAttributes<TagAttribute>().Select(a => a.Name).ToArray();
        ShowCaptured(sb, $"AllowMultiple 的特性 → [{string.Join(", ", tags)}]（可以挂多个）");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 读取方法上的特性：像一个迷你路由表 ──");
        ShowCaptured(sb, string.Format("{0,-24}{1,-10}{2}", "方法", "HTTP", "路径"));
        foreach (var m in t.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
        {
            var route = m.GetCustomAttribute<RouteAttribute>();
            if (route is null) continue;
            ShowCaptured(sb, string.Format("{0,-24}{1,-10}{2}", m.Name, route.Method, route.Path));
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 反射调用：把路由表跑起来 ──");
        var svc = new OrderService114();
        foreach (var (path, expected) in new[] { ("/orders", "列表"), ("/orders/42", "42") })
        {
            var hit = t.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                       .Select(m => (Method: m, Route: m.GetCustomAttribute<RouteAttribute>()))
                       .FirstOrDefault(x => x.Route is not null && x.Route.Path == path);
            if (hit.Method is null)
            {
                ShowCaptured(sb, $"  {path} → 未命中路由");
                continue;
            }
            var result = (string?)hit.Method.Invoke(svc, null);
            ShowCaptured(sb, $"  {path} → {hit.Method.Name}() 返回 \"{result}\"（期望含 {expected}）");
        }
        ShowCaptured(sb, "这就是 ASP.NET Core 路由、xUnit 的 [Fact]、Entity Framework 的 [Key] 的运作方式——");
        ShowCaptured(sb, "框架启动时扫一遍特性，建表，然后按表分发。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 反射的性能代价 ──");
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var m1 = t.GetMethod(nameof(OrderService114.List))!;
        for (var i = 0; i < 10_000; i++) m1.Invoke(svc, null);
        ShowCaptured(sb, $"反射调用 10000 次：{sw.Elapsed.TotalMilliseconds:F2} ms");
        sw.Restart();
        for (var i = 0; i < 10_000; i++) _ = svc.List();
        ShowCaptured(sb, $"直接调用 10000 次：{sw.Elapsed.TotalMilliseconds:F3} ms");
        ShowCaptured(sb, "差距在 100 倍量级。所以框架都会缓存 MethodInfo，或用 Expression/源生成器预编译调用。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 特性 vs 装饰器：核心差异 ──");
        var cmp = new (string Dim, string Attr, string Decorator)[]
        {
            ("本质", "元数据标记（存在程序集里）", "高阶函数（代码包装代码）"),
            ("能否改变行为", "不能，必须有人去读", "能，直接替换函数对象"),
            ("生效时机", "运行期反射读取 / 编译期源生成", "定义时立即包裹"),
            ("参数", "只能是编译期常量", "任意 Python 对象"),
            ("能否包装调用前后", "不能（AOP 需借助代理/源生成）", "能，天然支持"),
        };
        ShowCaptured(sb, string.Format("{0,-18}{1,-32}{2}", "维度", "C# Attribute", "Python Decorator"));
        foreach (var (dim, a, d) in cmp)
            ShowCaptured(sb, string.Format("{0,-18}{1,-32}{2}", dim, a, d));

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 常用内置特性 ──");
        var builtins = new (string Name, string Use)[]
        {
            ("[Obsolete]", "标记过时 API，调用方编译告警"),
            ("[Conditional(\"DEBUG\")]", "只在指定符号定义时编译进 IL"),
            ("[DebuggerDisplay]", "调试器里自定义对象显示串"),
            ("[JsonIgnore]", "序列化控制（System.Text.Json）"),
            ("[Flags]", "枚举当位集合（见 108）"),
            ("[CallerMemberName]", "自动填入调用方名字，INotifyPropertyChanged 常用"),
            ("[MemberNotNull]", "给编译器补可空性分析（见 115）"),
        };
        foreach (var (name, use) in builtins)
            ShowCaptured(sb, $"  {name,-28}{use}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 什么时候不用反射 ──");
        ShowCaptured(sb, "· 性能敏感路径 → 用源生成器（[GeneratedRegex]、System.Text.Json 的 source-gen 模式）");
        ShowCaptured(sb, "· 只是想做「几个固定类的分发」→ 手写 switch 更快更清晰，也更好调试");
        ShowCaptured(sb, "· Native AOT 场景 → 反射受限，必须走源生成");
    }

    [AttributeUsage(AttributeTargets.Class)]
        internal sealed class DescriptionAttribute(string text) : Attribute
        {
            public string Text { get; } = text;
        }

    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
        internal sealed class TagAttribute(string name) : Attribute
        {
            public string Name { get; } = name;
        }

    [AttributeUsage(AttributeTargets.Method)]
        internal sealed class RouteAttribute(string method, string path) : Attribute
        {
            public string Method { get; } = method;
            public string Path { get; } = path;
        }

    [Description("订单服务，演示特性 + 反射")]
        [Tag("demo")]
        [Tag("orders")]
        internal sealed class OrderService114
        {
            [Route("GET", "/orders")]
            public string List() => "订单列表";

            [Route("GET", "/orders/42")]
            public string Get() => "42";

            public string Internal() => "没有 Route 特性，不会被路由发现";
        }
}
