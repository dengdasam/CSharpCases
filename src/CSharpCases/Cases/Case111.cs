using System.Diagnostics;

namespace CSharpCases.Cases;

/// <summary>
/// 111 LINQ 查询：方法语法 vs 查询语法（对应 Python 的列表推导式 / 生成器表达式）。
/// 教学点：Python 的推导式是语言内建的语法糖；C# 的 LINQ 是**库 + 语法糖**两层，
/// 查询语法（<c>from x in xs where ... select</c>）在编译期被翻译成方法调用，最终都是
/// <see cref="Enumerable"/> 上的静态方法。理解这层翻译，才能看懂两种写法其实是同一份代码。
/// </summary>
public static class Case111
{
    public static string Number => "111";
    public static string Title => "LINQ 查询";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();
        var people = Sample();

        sb.AppendLine($"样本：{people.Count} 个人，字段 Name/Dept/Age/Salary");
        sb.AppendLine();

        sb.AppendLine("── 1. 同一份逻辑，两种写法 ──");
        var method = people
            .Where(p => p.Dept == "研发" && p.Age < 40)
            .OrderByDescending(p => p.Salary)
            .Select(p => p.Name)
            .ToList();

        var query =
            from p in people
            where p.Dept == "研发" && p.Age < 40
            orderby p.Salary descending
            select p.Name;

        sb.AppendLine($"方法语法：{string.Join(", ", method)}");
        sb.AppendLine($"查询语法：{string.Join(", ", query)}");
        sb.AppendLine($"结果一致：{method.SequenceEqual(query)}");
        sb.AppendLine("dotnet 编译器会把查询语法翻译成完全相同的 Enumerable.Where/OrderBy/Select 调用。");

        sb.AppendLine();
        sb.AppendLine("── 2. 查询语法才能优雅表达的东西：join ──");
        var depts = new[] { new Dept("研发", "杭州"), new Dept("销售", "宁波") };
        var joined =
            from p in people
            join d in depts on p.Dept equals d.Name
            where p.Age >= 30
            orderby d.City, p.Name
            select $"{p.Name}({p.Dept}@{d.City})";
        sb.AppendLine(string.Join("  ", joined));
        sb.AppendLine("into 续接（相当于 method chaining 里的 GroupBy + 再 Select）：");
        var grouped =
            from p in people
            group p by p.Dept into g
            orderby g.Count() descending
            select $"{g.Key}:{g.Count()}人 平均{g.Average(x => x.Salary):F0}元";
        sb.AppendLine(string.Join("  |  ", grouped));

        sb.AppendLine();
        sb.AppendLine("── 3. 延迟执行：LINQ 不会立刻跑 ──");
        var counter = 0;
        var lazy = people.Where(p =>
        {
            counter++;
            return p.Age > 25;
        });
        sb.AppendLine($"构建查询后 counter = {counter}（此时一次都没执行）");
        _ = lazy.ToList();
        sb.AppendLine($"ToList() 之后 counter = {counter}（才开始真正遍历）");
        _ = lazy.ToList();
        sb.AppendLine($"再 ToList() 一次 → counter = {counter}（每次都重新执行！）");
        sb.AppendLine("结论：LINQ 查询是「配方」不是「结果」，遍历几次就执行几次。要结果就显式 ToList/ToArray。");

        sb.AppendLine();
        sb.AppendLine("── 4. 多次枚举的坑：同一查询跑两遍 ──");
        var probes = 0;
        IEnumerable<Person111> Probe() { foreach (var p in people) { probes++; yield return p; } }

        var q1 = Probe().Where(x => x.Age > 25);   // 只建查询，不遍历
        sb.AppendLine($"var q = Probe().Where(...) 构建完 → probes = {probes}（0 次，因为 yield 是惰性的）");
        _ = q1.Any();
        sb.AppendLine($"q.Any() → probes = {probes}（Any 命中第一个就停，不必跑完）");
        _ = q1.First();
        sb.AppendLine($"q.First() → probes = {probes}（又独立跑了一遍，从头发起）");
        var materialized = q1.ToList();
        var afterMaterialize = probes;
        _ = materialized.Any();
        _ = materialized.First();
        _ = materialized.Count;
        sb.AppendLine($"ToList() 物化后（probes = {afterMaterialize}），后续 Any/First/Count 都是 {probes - afterMaterialize} 次遍历 → 零额外成本");
        sb.AppendLine("正确姿势：var list = lazy.ToList(); 之后 All/Any/First 都在 list 上跑。");

        sb.AppendLine();
        sb.AppendLine("── 5. 常用算子速查 ──");
        var table = new (string Api, string Meaning, string Result)[]
        {
            ("Where", "过滤", $"{people.Count(p => p.Age > 30)} 人 >30 岁"),
            ("Select", "投影", $"{people.Select(p => p.Name).Count()} 个名字"),
            ("SelectMany", "拍平嵌套", $"{people.SelectMany(p => p.Name).Count()} 个字符（姓名字符数）"),
            ("OrderBy/ThenBy", "多级排序", people.OrderBy(p => p.Dept).ThenByDescending(p => p.Age).First().Name),
            ("GroupBy", "分组", $"{people.GroupBy(p => p.Dept).Count()} 个部门"),
            ("Distinct", "去重", $"{people.Select(p => p.Dept).Distinct().Count()} 个不同部门"),
            ("Skip/Take", "分页", string.Join(",", people.Skip(3).Take(2).Select(p => p.Name))),
            ("Any/All", "存在/全部", $"Any(>50岁)={people.Any(p => p.Age > 50)}, All(>20岁)={people.All(p => p.Age > 20)}"),
            ("First/FirstOrDefault", "取首个", $"{people.FirstOrDefault(p => p.Age > 100)?.Name ?? "(无)"}"),
            ("Sum/Average/Max", "聚合", $"{people.Sum(p => p.Salary):F0} / {people.Average(p => p.Age):F1} / {people.Max(p => p.Salary):F0}"),
            ("Count() vs Count", "计数", $"Count()={people.Count()}，" + $"List.Count 属性={(people as ICollection<Person111>).Count}，两者都 O(1)"),
            ("ToList/ToArray", "物化", "把延迟查询变成确定的集合"),
        };
        sb.AppendLine(string.Format("{0,-22}{1,-12}{2}", "算子", "语义", "示例结果"));
        foreach (var (api, meaning, result) in table)
            sb.AppendLine(string.Format("{0,-22}{1,-12}{2}", api, meaning, result));

        sb.AppendLine();
        sb.AppendLine("── 6. 集合运算：Intersect / Except / Union ──");
        var setA = new[] { 1, 2, 3, 4, 5 };
        var setB = new[] { 4, 5, 6, 7 };
        sb.AppendLine($"A∩B = [{string.Join(",", setA.Intersect(setB))}]");
        sb.AppendLine($"A-B = [{string.Join(",", setA.Except(setB))}]");
        sb.AppendLine($"A∪B = [{string.Join(",", setA.Union(setB))}]");
        sb.AppendLine($"A 与 B 的对称差 = [{string.Join(",", setA.Except(setB).Union(setB.Except(setA)))}]");

        sb.AppendLine();
        sb.AppendLine("── 7. 性能陷阱：小数据别乱用 LINQ ──");
        sb.AppendLine("· 每次 Where/Select 都新建一个迭代器对象（堆分配）");
        sb.AppendLine("· 值类型序列经过 LINQ 容易被装箱，热路径改用 for + Span");
        sb.AppendLine("· OrderBy 是稳定的（相同键保持原序），但需要 O(n log n) 和额外数组");
        sb.AppendLine("· Any() 优于 Count() > 0 —— 后者会遍历整个序列");

        return sb.ToString().TrimEnd();
    }

    internal static List<Person111> Sample() =>
    [
        new("张三", "研发", 28, 18000),
        new("李四", "研发", 35, 25000),
        new("王五", "研发", 42, 32000),
        new("赵六", "销售", 30, 15000),
        new("钱七", "销售", 26, 12000),
        new("孙八", "运营", 38, 20000),
        new("周九", "运营", 45, 22000),
        new("吴十", "研发", 24, 14000),
    ];

    internal sealed record Person111(string Name, string Dept, int Age, decimal Salary);

    internal sealed record Dept(string Name, string City);
}
