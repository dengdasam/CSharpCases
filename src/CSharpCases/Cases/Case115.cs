using System.Reflection;

namespace CSharpCases.Cases;

/// <summary>
/// 115 带参数的特性：特性构造函数参数 + 应用示例。
/// 教学点：特性参数必须是**编译期常量**（基本类型、string、Type、enum、数组）。
/// 一旦想传「运行时才知道的值」（比如读配置文件、new 一个对象），就只能退化成
/// 「特性存名字，运行时再解析」。这条限制是 114 里「特性 vs 装饰器」差异的直接后果。
/// </summary>
public static class Case115
{
    public static string Number => "115";
    public static string Title => "带参数的特性";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        sb.AppendLine("── 1. 位置参数 + 命名参数 ──");
        var vm = typeof(UserVm115);
        foreach (var p in vm.GetProperties())
        {
            var label = p.GetCustomAttribute<FieldAttribute>();
            if (label is null) continue;
            sb.AppendLine($"  {p.Name,-12} Label=\"{label.Label}\", Required={label.Required}, Order={label.Order}");
        }
        sb.AppendLine("位置参数走构造函数，命名参数走 public 字段/属性——和普通方法调用一个规则。");

        sb.AppendLine();
        sb.AppendLine("── 2. 数组参数（编译期常量数组）──");
        var table = typeof(UserVm115).GetCustomAttribute<TableAttribute>();
        sb.AppendLine($"Table 特性：Name=\"{table?.Name}\", Indexes=[{string.Join(", ", table?.Indexes ?? [])}]");
        sb.AppendLine("数组参数在特性里是允许的，因为 [] 里的元素都是常量。");

        sb.AppendLine();
        sb.AppendLine("── 3. Type 参数：把类型本身当参数 ──");
        var handler = typeof(UserVm115).GetCustomAttribute<HandlerAttribute>();
        sb.AppendLine($"Handler={handler?.Type.Name}");
        var instance = handler?.Type is null ? null : Activator.CreateInstance(handler.Type);
        sb.AppendLine($"Activator.CreateInstance 造出来的实际类型：{instance?.GetType().Name}");
        sb.AppendLine("typeof(X) 是编译期常量，所以可以放进特性；new X() 不行。");

        sb.AppendLine();
        sb.AppendLine("── 4. 用特性驱动校验：把元数据变成行为 ──");
        var good = new UserVm115 { Name = "张三", Age = 28, Email = "a@b.com" };
        var bad1 = new UserVm115 { Name = "", Age = 200, Email = "not-an-email" };
        foreach (var (label, candidate) in new[] { ("正常数据", good), ("脏数据", bad1) })
        {
            var list = Validator115.Validate(candidate);
            sb.AppendLine($"  {label} → {(list.Count == 0 ? "通过" : string.Join("；", list))}");
        }

        sb.AppendLine();
        sb.AppendLine("── 5. 特性参数的限制清单 ──");
        var limits = new (string Allowed, string Example)[]
        {
            ("基本类型", "int / bool / char / double / long …"),
            ("string", "\"用户名称\""),
            ("Type", "typeof(SomeHandler)"),
            ("enum", "ConsoleColor.Red"),
            ("上述类型的数组", "new[] { \"A\", \"B\" }"),
            ("null", "表示未设置"),
        };
        sb.AppendLine("✔ 允许：" + string.Join("、", limits.Select(x => x.Allowed)));
        sb.AppendLine("✘ 不允许：对象实例、decimal、DateTime、泛型参数、委托、表达式");
        sb.AppendLine("（decimal 不能当特性参数是个历史遗留坑——CLR 自定义特性表里没有 decimal 的编码方式）");

        sb.AppendLine();
        sb.AppendLine("── 6. 继承与读取策略 ──");
        sb.AppendLine("GetCustomAttribute<T>() 默认 inherit=true，子类能读到基类的特性。");
        sb.AppendLine("若特性标了 [AttributeUsage(Inherited = false)]，则不会继承——[AttributeUsage] 本身就是个特性。");
        sb.AppendLine("读取时显式传 inherit: false 可以只看自己声明的：");
        var inheritedDefault = typeof(AdminVm115).GetCustomAttribute<TableAttribute>()?.Name;
        var ownOnly = typeof(AdminVm115).GetCustomAttribute<TableAttribute>(inherit: false)?.Name ?? "(无)";
        sb.AppendLine($"  AdminVm115 继承读取 → {inheritedDefault}；只看自身 → {ownOnly}");

        sb.AppendLine();
        sb.AppendLine("── 7. 什么时候特性参数不够用 ──");
        sb.AppendLine("想传「运行时值」时的三条路：");
        sb.AppendLine("  1. 特性里存 key，运行时从配置读：  [FromConfig(\"Smtp:Host\")]");
        sb.AppendLine("  2. 特性里存 Type，运行时 Activator 创建： [Handler(typeof(XxxHandler))]");
        sb.AppendLine("  3. 干脆别用特性，用注册表（Dictionary<string, Action>）——最灵活，但失去「声明式」的好处");

        return sb.ToString().TrimEnd();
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
