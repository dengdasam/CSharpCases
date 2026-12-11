using System.Reflection;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 115 题 · 带参数的特性
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case115;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case115
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        ShowCaptured(sb, "── 1. 位置参数 + 命名参数 ──");
        var vm = typeof(UserVm115);
        foreach (var p in vm.GetProperties())
        {
            var label = p.GetCustomAttribute<FieldAttribute>();
            if (label is null) continue;
            ShowCaptured(sb, $"  {p.Name,-12} Label=\"{label.Label}\", Required={label.Required}, Order={label.Order}");
        }
        ShowCaptured(sb, "位置参数走构造函数，命名参数走 public 字段/属性——和普通方法调用一个规则。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 数组参数（编译期常量数组）──");
        var table = typeof(UserVm115).GetCustomAttribute<TableAttribute>();
        ShowCaptured(sb, $"Table 特性：Name=\"{table?.Name}\", Indexes=[{string.Join(", ", table?.Indexes ?? [])}]");
        ShowCaptured(sb, "数组参数在特性里是允许的，因为 [] 里的元素都是常量。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. Type 参数：把类型本身当参数 ──");
        var handler = typeof(UserVm115).GetCustomAttribute<HandlerAttribute>();
        ShowCaptured(sb, $"Handler={handler?.Type.Name}");
        var instance = handler?.Type is null ? null : Activator.CreateInstance(handler.Type);
        ShowCaptured(sb, $"Activator.CreateInstance 造出来的实际类型：{instance?.GetType().Name}");
        ShowCaptured(sb, "typeof(X) 是编译期常量，所以可以放进特性；new X() 不行。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 用特性驱动校验：把元数据变成行为 ──");
        var good = new UserVm115 { Name = "张三", Age = 28, Email = "a@b.com" };
        var bad1 = new UserVm115 { Name = "", Age = 200, Email = "not-an-email" };
        foreach (var (label, candidate) in new[] { ("正常数据", good), ("脏数据", bad1) })
        {
            var list = Validator115.Validate(candidate);
            ShowCaptured(sb, $"  {label} → {(list.Count == 0 ? "通过" : string.Join("；", list))}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 特性参数的限制清单 ──");
        var limits = new (string Allowed, string Example)[]
        {
            ("基本类型", "int / bool / char / double / long …"),
            ("string", "\"用户名称\""),
            ("Type", "typeof(SomeHandler)"),
            ("enum", "ConsoleColor.Red"),
            ("上述类型的数组", "new[] { \"A\", \"B\" }"),
            ("null", "表示未设置"),
        };
        ShowCaptured(sb, "✔ 允许：" + string.Join("、", limits.Select(x => x.Allowed)));
        ShowCaptured(sb, "✘ 不允许：对象实例、decimal、DateTime、泛型参数、委托、表达式");
        ShowCaptured(sb, "（decimal 不能当特性参数是个历史遗留坑——CLR 自定义特性表里没有 decimal 的编码方式）");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 继承与读取策略 ──");
        ShowCaptured(sb, "GetCustomAttribute<T>() 默认 inherit=true，子类能读到基类的特性。");
        ShowCaptured(sb, "若特性标了 [AttributeUsage(Inherited = false)]，则不会继承——[AttributeUsage] 本身就是个特性。");
        ShowCaptured(sb, "读取时显式传 inherit: false 可以只看自己声明的：");
        var inheritedDefault = typeof(AdminVm115).GetCustomAttribute<TableAttribute>()?.Name;
        var ownOnly = typeof(AdminVm115).GetCustomAttribute<TableAttribute>(inherit: false)?.Name ?? "(无)";
        ShowCaptured(sb, $"  AdminVm115 继承读取 → {inheritedDefault}；只看自身 → {ownOnly}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 什么时候特性参数不够用 ──");
        ShowCaptured(sb, "想传「运行时值」时的三条路：");
        ShowCaptured(sb, "  1. 特性里存 key，运行时从配置读：  [FromConfig(\"Smtp:Host\")]");
        ShowCaptured(sb, "  2. 特性里存 Type，运行时 Activator 创建： [Handler(typeof(XxxHandler))]");
        ShowCaptured(sb, "  3. 干脆别用特性，用注册表（Dictionary<string, Action>）——最灵活，但失去「声明式」的好处");
    }

    [AttributeUsage(AttributeTargets.Property)]
        internal sealed class FieldAttribute(string label) : Attribute
        {
            public string Label { get; } = label;
            public bool Required { get; set; }
            public int Order { get; set; }
            public int MinLength { get; set; }
        }

    [AttributeUsage(AttributeTargets.Class)]
        internal sealed class TableAttribute(string name) : Attribute
        {
            public string Name { get; } = name;
            public string[] Indexes { get; set; } = [];
        }

    [AttributeUsage(AttributeTargets.Class)]
        internal sealed class HandlerAttribute(Type type) : Attribute
        {
            public Type Type { get; } = type;
        }

    [Table("users", Indexes = ["idx_name", "idx_email"])]
        [Handler(typeof(UserHandler115))]
        internal class UserVm115
        {
            [Field("姓名", Required = true, Order = 1, MinLength = 1)]
            public string Name { get; set; } = "";

            [Field("年龄", Required = true, Order = 2)]
            public int Age { get; set; }

            [Field("邮箱", Order = 3)]
            public string Email { get; set; } = "";
        }

    internal sealed class AdminVm115 : UserVm115 { }

    internal sealed class UserHandler115
        {
            public override string ToString() => "UserHandler115 实例";
        }

    internal static class Validator115
        {
            /// <summary>按 [Field] 特性做通用校验——新增属性不用改这里。</summary>
            public static List<string> Validate(object model)
            {
                var errors = new List<string>();
                foreach (var p in model.GetType().GetProperties())
                {
                    var attr = p.GetCustomAttribute<FieldAttribute>();
                    if (attr is null) continue;

                    var value = p.GetValue(model);
                    if (attr.Required && (value is null || (value is string s && s.Length == 0)))
                        errors.Add($"{attr.Label}不能为空");

                    if (attr.MinLength > 0 && value is string str && str.Length < attr.MinLength)
                        errors.Add($"{attr.Label}长度至少 {attr.MinLength}");

                    if (p.Name == "Age" && value is int age && (age < 0 || age > 150))
                        errors.Add($"{attr.Label}超出合理范围（{age}）");

                    if (p.Name == "Email" && value is string email && email.Length > 0 && !email.Contains('@'))
                        errors.Add($"{attr.Label}格式不正确");
                }
                return errors;
            }
        }
}
