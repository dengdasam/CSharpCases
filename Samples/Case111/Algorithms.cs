using System.Diagnostics;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 111 题 · LINQ 查询
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case111;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case111
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();
        var people = Sample();

        ShowCaptured(sb, $"样本：{people.Count} 个人，字段 Name/Dept/Age/Salary");
        ShowCaptured(sb);

        ShowCaptured(sb, "── 1. 同一份逻辑，两种写法 ──");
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

        ShowCaptured(sb, $"方法语法：{string.Join(", ", method)}");
        ShowCaptured(sb, $"查询语法：{string.Join(", ", query)}");
        ShowCaptured(sb, $"结果一致：{method.SequenceEqual(query)}");
        ShowCaptured(sb, "dotnet 编译器会把查询语法翻译成完全相同的 Enumerable.Where/OrderBy/Select 调用。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 查询语法才能优雅表达的东西：join ──");
        var depts = new[] { new Dept("研发", "杭州"), new Dept("销售", "宁波") };
        var joined =
            from p in people
            join d in depts on p.Dept equals d.Name
            where p.Age >= 30
            orderby d.City, p.Name
            select $"{p.Name}({p.Dept}@{d.City})";
        ShowCaptured(sb, string.Join("  ", joined));
        ShowCaptured(sb, "into 续接（相当于 method chaining 里的 GroupBy + 再 Select）：");
        var grouped =
            from p in people
            group p by p.Dept into g
            orderby g.Count() descending
            select $"{g.Key}:{g.Count()}人 平均{g.Average(x => x.Salary):F0}元";
        ShowCaptured(sb, string.Join("  |  ", grouped));

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 延迟执行：LINQ 不会立刻跑 ──");
        var counter = 0;
        var lazy = people.Where(p =>
        {
            counter++;
            return p.Age > 25;
        });
        ShowCaptured(sb, $"构建查询后 counter = {counter}（此时一次都没执行）");
        _ = lazy.ToList();
        ShowCaptured(sb, $"ToList() 之后 counter = {counter}（才开始真正遍历）");
        _ = lazy.ToList();
        ShowCaptured(sb, $"再 ToList() 一次 → counter = {counter}（每次都重新执行！）");
        ShowCaptured(sb, "结论：LINQ 查询是「配方」不是「结果」，遍历几次就执行几次。要结果就显式 ToList/ToArray。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 多次枚举的坑：同一查询跑两遍 ──");
        var probes = 0;
        IEnumerable<Person111> Probe() { foreach (var p in people) { probes++; yield return p; } }

        var q1 = Probe().Where(x => x.Age > 25);   // 只建查询，不遍历
        ShowCaptured(sb, $"var q = Probe().Where(...) 构建完 → probes = {probes}（0 次，因为 yield 是惰性的）");
        _ = q1.Any();
        ShowCaptured(sb, $"q.Any() → probes = {probes}（Any 命中第一个就停，不必跑完）");
        _ = q1.First();
        ShowCaptured(sb, $"q.First() → probes = {probes}（又独立跑了一遍，从头发起）");
        var materialized = q1.ToList();
        var afterMaterialize = probes;
        _ = materialized.Any();
        _ = materialized.First();
        _ = materialized.Count;
        ShowCaptured(sb, $"ToList() 物化后（probes = {afterMaterialize}），后续 Any/First/Count 都是 {probes - afterMaterialize} 次遍历 → 零额外成本");
        ShowCaptured(sb, "正确姿势：var list = lazy.ToList(); 之后 All/Any/First 都在 list 上跑。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 常用算子速查 ──");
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
        ShowCaptured(sb, string.Format("{0,-22}{1,-12}{2}", "算子", "语义", "示例结果"));
        foreach (var (api, meaning, result) in table)
            ShowCaptured(sb, string.Format("{0,-22}{1,-12}{2}", api, meaning, result));

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 集合运算：Intersect / Except / Union ──");
        var setA = new[] { 1, 2, 3, 4, 5 };
        var setB = new[] { 4, 5, 6, 7 };
        ShowCaptured(sb, $"A∩B = [{string.Join(",", setA.Intersect(setB))}]");
        ShowCaptured(sb, $"A-B = [{string.Join(",", setA.Except(setB))}]");
        ShowCaptured(sb, $"A∪B = [{string.Join(",", setA.Union(setB))}]");
        ShowCaptured(sb, $"A 与 B 的对称差 = [{string.Join(",", setA.Except(setB).Union(setB.Except(setA)))}]");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 性能陷阱：小数据别乱用 LINQ ──");
        ShowCaptured(sb, "· 每次 Where/Select 都新建一个迭代器对象（堆分配）");
        ShowCaptured(sb, "· 值类型序列经过 LINQ 容易被装箱，热路径改用 for + Span");
        ShowCaptured(sb, "· OrderBy 是稳定的（相同键保持原序），但需要 O(n log n) 和额外数组");
        ShowCaptured(sb, "· Any() 优于 Count() > 0 —— 后者会遍历整个序列");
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
