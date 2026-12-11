namespace CSharpCases.Cases;

/// <summary>
/// 106 record 记录类型：对应 Python 的 <c>@dataclass</c>，但能力更强。
/// 教学点：<c>record</c> 一行声明就自动生成「按值相等 + 可打印 + 可解构 + 不可变副本(with)」四件套，
/// 且它是引用类型（堆上），和 <c>record struct</c>（值类型，见 107）形成对照。
/// </summary>
public static class Case106
{
    public static string Number => "106";
    public static string Title => "record 记录类型";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        sb.AppendLine("── 1. 一行声明换来的四个能力 ──");
        var p1 = new Person("张三", 28);
        var p2 = new Person("张三", 28);
        sb.AppendLine($"ToString() 自动重写 → {p1}");
        sb.AppendLine($"p1.Equals(p2) → {p1.Equals(p2)}（按值比较，不用手写）");
        sb.AppendLine($"p1 == p2 → {p1 == p2}（record 自动重载了 ==，class 不会）");
        sb.AppendLine($"p1.GetHashCode() == p2.GetHashCode() → {p1.GetHashCode() == p2.GetHashCode()}");
        var (name, age) = p1;
        sb.AppendLine($"解构 var (name, age) = p1 → {name}, {age}");

        sb.AppendLine();
        sb.AppendLine("── 2. 对比：普通 class 必须手写这些 ──");
        var c1 = new PersonClass("张三", 28);
        var c2 = new PersonClass("张三", 28);
        sb.AppendLine($"class 版本 ToString() → {c1}（默认是类型全名）");
        sb.AppendLine($"class 版本 c1.Equals(c2) → {c1.Equals(c2)}（引用比较）");
        sb.AppendLine($"class 版本 c1 == c2 → {c1 == c2}（没重载，还是引用比较）");

        sb.AppendLine();
        sb.AppendLine("── 3. with 表达式：非破坏性修改 ──");
        var older = p1 with { Age = 29 };
        sb.AppendLine($"p1 = {p1}");
        sb.AppendLine($"p1 with {{ Age = 29 }} → {older}");
        sb.AppendLine($"原对象没变：p1.Age = {p1.Age}，新对象是新引用：ReferenceEquals(p1, older) = {ReferenceEquals(p1, older)}");
        sb.AppendLine("with 是浅拷贝——字段是引用类型时，新旧对象共享同一个子对象（见第 6 节）。");

        sb.AppendLine();
        sb.AppendLine("── 4. 继承：record 只能是 record 的子类 ──");
        var emp = new Employee("李四", 30, "研发部");
        sb.AppendLine($"Employee(\"李四\", 30, \"研发部\") → {emp}");
        sb.AppendLine($"它同时是 Person → {emp is Person}，ToString 会自动带上子类属性");
        sb.AppendLine("规则：record class 可以继承 record class，但不能继承普通 class（反之亦然）。");

        sb.AppendLine();
        sb.AppendLine("── 5. record 的相等性包含类型 ──");
        Person baseRef = new Person("张三", 28);
        sb.AppendLine($"Person 与 Employee 名字相同但 {baseRef.Equals(new Employee("张三", 28, "研发部"))} ← 类型不同就不相等");
        sb.AppendLine("注意：== 和 Equals 在 record 上都按「类型 + 全部字段」比较，但 == 是静态解析的，");
        sb.AppendLine("      拿基类引用比较子类实例时结果可能出乎意料——这是 record 的已知设计取舍。");

        sb.AppendLine();
        sb.AppendLine("── 6. 浅拷贝陷阱 ──");
        var team1 = new Team("A组", ["张三", "李四"]);
        var team2 = team1 with { Name = "B组" };
        team2.Members.Add("王五");
        sb.AppendLine($"team1 = {team1}");
        sb.AppendLine($"team2 = {team2}");
        sb.AppendLine($"team1.Members.Count = {team1.Members.Count} ← 被影响了！因为 with 只复制了列表的指针");
        sb.AppendLine("要真正隔离，要么在 with 里手动 new List，要么把集合字段设计成不可变（ImmutableList / IReadOnlyList + 构造时复制）。");

        sb.AppendLine();
        sb.AppendLine("── 7. 位置记录 vs 普通记录 ──");
        sb.AppendLine("位置记录（主构造函数）：public record Person(string Name, int Age);");
        sb.AppendLine("普通记录（手写属性）：public record Person { public string Name { get; init; } }");
        sb.AppendLine("区别：位置记录的属性是 init-only 且自动参与解构；普通记录的解构要自己写 Deconstruct。");

        sb.AppendLine();
        sb.AppendLine("── 8. record 适合什么，不适合什么 ──");
        sb.AppendLine($"{"场景",-24}{"合适",-10}理由");
        sb.AppendLine($"{"DTO / 消息 / 事件",-24}{"✓",-10}天然按值比较，改配置用 with 干净");
        sb.AppendLine($"{"领域实体（有身份）",-24}{"✗",-10}两个 id 相同的用户应是同一个，不该按字段比");
        sb.AppendLine($"{"需要频繁修改的可变对象",-24}{"✗",-10}每次 with 都新建对象，GC 压力大，用 class");
        sb.AppendLine($"{"手写重写 Equals 的旧代码",-24}{"✓",-10}迁移到 record 可以删掉几十行样板");

        return sb.ToString().TrimEnd();
    }

    internal record Person(string Name, int Age);

    internal record Employee(string Name, int Age, string Department) : Person(Name, Age);

    internal record Team(string Name, List<string> Members);

    /// <summary>对照用的普通 class，同样实现值语义需要写一大堆样板。</summary>
    internal sealed class PersonClass(string name, int age)
    {
        public string Name { get; } = name;
        public int Age { get; } = age;
    }
}
