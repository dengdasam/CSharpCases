namespace CSharpCases.Cases;

/// <summary>
/// 007 copy（对应 Python 的 list 浅拷贝）：
/// 教学点：C# 里「拷贝」有四种层次 —— 引用赋值 / MemberwiseClone 浅拷贝 / 拷贝构造 / record 值语义。
/// </summary>
public static class Case007
{
    public static string Number => "007";
    public static string Title => "copy（浅拷贝与深拷贝）";

    private sealed class Bag : ICloneable
    {
        public string Name { get; set; } = "";
        public List<int> Items { get; set; } = [];

        public Bag() { }
        public Bag(Bag other)                       // 拷贝构造：显式控制每一层
        {
            Name = other.Name;
            Items = [.. other.Items];
        }

        public object Clone() => MemberwiseClone(); // 浅拷贝：引用字段依然共享
    }

    private record Person(string Name, List<int> Tags);

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        var origin = new Bag { Name = "原始", Items = [1, 2, 3] };

        var alias = origin;
        var shallow = (Bag)origin.Clone();
        var deep = new Bag(origin);

        origin.Items.Add(99);
        origin.Name = "已改";

        sb.AppendLine("对 origin 追加 99 并改名后：");
        sb.AppendLine($"  alias   （引用赋值）   Items={string.Join(",", alias.Items),-14} Name={alias.Name}   ← 完全同一个对象");
        sb.AppendLine($"  shallow （Clone 浅拷） Items={string.Join(",", shallow.Items),-14} Name={shallow.Name}   ← List 仍是同一引用");
        sb.AppendLine($"  deep    （拷贝构造）   Items={string.Join(",", deep.Items),-14} Name={deep.Name}   ← 完全独立");

        sb.AppendLine();
        sb.AppendLine($"引用相等 origin == alias : {ReferenceEquals(origin, alias)}");
        sb.AppendLine($"引用相等 origin == shallow: {ReferenceEquals(origin, shallow)}");
        sb.AppendLine($"引用相等 origin == deep   : {ReferenceEquals(origin, deep)}");

        // record 的 with 也是浅拷贝：换掉 List 引用才安全
        var p1 = new Person("张三", [1, 2]);
        var p2 = p1 with { Name = "李四" };
        var p3 = p1 with { Tags = [.. p1.Tags] };
        p1.Tags.Add(3);

        sb.AppendLine();
        sb.AppendLine("record with（浅拷贝，List 共享）：");
        sb.AppendLine($"  p1 = {p1.Name} [{string.Join(",", p1.Tags)}]");
        sb.AppendLine($"  p2 = {p2.Name} [{string.Join(",", p2.Tags)}]  ← 只改了 Name，Tags 仍是同一 List");
        sb.AppendLine($"  p3 = {p3.Name} [{string.Join(",", p3.Tags)}]  ← Tags 用集合表达式重建，独立");

        return sb.ToString().TrimEnd();
    }
}
