using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 007 题 · copy（浅拷贝与深拷贝）
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case007;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case007
{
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

    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        var origin = new Bag { Name = "原始", Items = [1, 2, 3] };

        var alias = origin;
        var shallow = (Bag)origin.Clone();
        var deep = new Bag(origin);

        origin.Items.Add(99);
        origin.Name = "已改";

        ShowCaptured(sb, "对 origin 追加 99 并改名后：");
        ShowCaptured(sb, $"  alias   （引用赋值）   Items={string.Join(",", alias.Items),-14} Name={alias.Name}   ← 完全同一个对象");
        ShowCaptured(sb, $"  shallow （Clone 浅拷） Items={string.Join(",", shallow.Items),-14} Name={shallow.Name}   ← List 仍是同一引用");
        ShowCaptured(sb, $"  deep    （拷贝构造）   Items={string.Join(",", deep.Items),-14} Name={deep.Name}   ← 完全独立");

        ShowCaptured(sb);
        ShowCaptured(sb, $"引用相等 origin == alias : {ReferenceEquals(origin, alias)}");
        ShowCaptured(sb, $"引用相等 origin == shallow: {ReferenceEquals(origin, shallow)}");
        ShowCaptured(sb, $"引用相等 origin == deep   : {ReferenceEquals(origin, deep)}");

        // record 的 with 也是浅拷贝：换掉 List 引用才安全
        var p1 = new Person("张三", [1, 2]);
        var p2 = p1 with { Name = "李四" };
        var p3 = p1 with { Tags = [.. p1.Tags] };
        p1.Tags.Add(3);

        ShowCaptured(sb);
        ShowCaptured(sb, "record with（浅拷贝，List 共享）：");
        ShowCaptured(sb, $"  p1 = {p1.Name} [{string.Join(",", p1.Tags)}]");
        ShowCaptured(sb, $"  p2 = {p2.Name} [{string.Join(",", p2.Tags)}]  ← 只改了 Name，Tags 仍是同一 List");
        ShowCaptured(sb, $"  p3 = {p3.Name} [{string.Join(",", p3.Tags)}]  ← Tags 用集合表达式重建，独立");
    }
}
