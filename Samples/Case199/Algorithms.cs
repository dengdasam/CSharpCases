using System.Text.Json;
using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 199 题 · 深浅拷贝
///
/// C# 里没有 Python 的 copy.deepcopy，也没有通用的 deep clone 语法糖。
/// 复制一个对象有三种不同的语义，选错会出「改了副本，原件也变了」这类诡异 bug：
///
///   值拷贝      struct / 基本类型，赋值即复制全部内容（但字段里若有引用，只复制引用）
///   浅拷贝      复制对象本身 + 所有字段的**引用**，引用指向的堆对象是共享的
///   深拷贝      递归复制整个对象图，副本完全独立
///
/// 本题把三种都实测一遍，包括最容易踩的「struct 里套引用类型」这个陷阱。
/// </summary>
public static class Case199
{
    /// <summary>经典的浅拷贝实现：MemberwiseClone 是 object 的 protected 方法。</summary>
    public class Person
    {
        public string Name { get; set; } = "";
        public int Age { get; set; }
        public List<string> Tags { get; set; } = [];
        public Address Home { get; set; } = new();

        /// <summary>浅拷贝：字段逐个按位复制，引用类型只复制引用。</summary>
        public Person ShallowCopy() => (Person)MemberwiseClone();

        /// <summary>深拷贝（手写）：每个引用类型字段都新建一份。</summary>
        public Person DeepCopy() => new()
        {
            Name = Name,                          // string 不可变，直接赋引用就行
            Age = Age,
            Tags = [.. Tags],                     // 复制列表内容
            Home = new Address { City = Home.City, Street = Home.Street },
        };

        /// <summary>深拷贝（序列化）：要求类型能被 JSON 序列化，简单但慢。</summary>
        public Person DeepCopyByJson()
            => JsonSerializer.Deserialize<Person>(JsonSerializer.Serialize(this))!;
    }

    public class Address
    {
        public string City { get; set; } = "";
        public string Street { get; set; } = "";
        public override string ToString() => $"{City}{Street}";
    }

    /// <summary>值类型 struct 里套引用类型——这是「struct 赋值就是深拷贝」的反例。</summary>
    public struct Box
    {
        public int Number;
        public List<int> Items;      // 引用类型！
        public Box(int n, List<int> items) { Number = n; Items = items; }
    }

    public static void Run()
    {
        Show("── 1. 值类型赋值：真的复制 ──");
        var s1 = new Box(1, [1, 2, 3]);
        var s2 = s1;               // struct 赋值 = 逐字段复制
        s2.Number = 99;
        Show($"  s1.Number = {s1.Number}, s2.Number = {s2.Number}  ← 互不影响 ✓");
        Show();

        Show("── 2. 但 struct 里的引用字段还是共享的 ──");
        s2.Items.Add(4);
        Show($"  s2.Items.Add(4) 之后：");
        Show($"    s1.Items = [{string.Join(",", s1.Items)}]");
        Show($"    s2.Items = [{string.Join(",", s2.Items)}]");
        Show($"  ReferenceEquals(s1.Items, s2.Items) = {ReferenceEquals(s1.Items, s2.Items)}  ← 同一个 List");
        Show("  「struct 赋值是深拷贝」是错的。它只复制字段值，引用类型字段复制的是地址。");
        Show();

        Show("── 3. 引用类型直接赋值：只复制地址 ──");
        var p1 = new Person { Name = "张三", Age = 30, Tags = ["a"], Home = new Address { City = "宁波", Street = "海曙" } };
        var p2 = p1;
        Show($"  p2 = p1 之后，ReferenceEquals(p1, p2) = {ReferenceEquals(p1, p2)}");
        p2.Name = "李四";
        Show($"  改 p2.Name = \"李四\" → p1.Name = \"{p1.Name}\"  ← 根本就是同一个对象");
        Show();

        Show("── 4. 浅拷贝：对象本身新建，内部引用共享 ──");
        var orig = new Person
        {
            Name = "张三", Age = 30,
            Tags = ["vip", "old"],
            Home = new Address { City = "宁波", Street = "海曙区" },
        };
        var shallow = orig.ShallowCopy();
        Show($"  ReferenceEquals(orig, shallow) = {ReferenceEquals(orig, shallow)}  ← 不是同一个对象 ✓");
        Show($"  ReferenceEquals(orig.Tags, shallow.Tags) = {ReferenceEquals(orig.Tags, shallow.Tags)}  ← 但列表是同一个");
        Show($"  ReferenceEquals(orig.Home, shallow.Home) = {ReferenceEquals(orig.Home, shallow.Home)}  ← 地址对象也是同一个");
        Show();
        shallow.Age = 31;
        shallow.Tags.Add("new");
        shallow.Home.City = "杭州";
        Show("  改浅拷贝副本的 Age / Tags / Home 之后：");
        Show($"    orig.Age       = {orig.Age}    （没变，值类型字段独立 ✓）");
        Show($"    orig.Tags      = [{string.Join(",", orig.Tags)}]  （多了 new！共享 ✓）");
        Show($"    orig.Home.City = {orig.Home.City} （变成杭州！共享 ✓）");
        Show();

        Show("── 5. 深拷贝（手写）：完全独立 ──");
        var orig2 = new Person
        {
            Name = "张三", Age = 30,
            Tags = ["vip", "old"],
            Home = new Address { City = "宁波", Street = "海曙区" },
        };
        var deep = orig2.DeepCopy();
        Show($"  ReferenceEquals(orig2.Tags, deep.Tags) = {ReferenceEquals(orig2.Tags, deep.Tags)}  ← 不同列表 ✓");
        Show($"  ReferenceEquals(orig2.Home, deep.Home) = {ReferenceEquals(orig2.Home, deep.Home)}  ← 不同对象 ✓");
        deep.Tags.Add("new");
        deep.Home.City = "杭州";
        deep.Age = 31;
        Show("  改深拷贝副本之后：");
        Show($"    orig2.Age       = {orig2.Age}    （不变 ✓）");
        Show($"    orig2.Tags      = [{string.Join(",", orig2.Tags)}]  （不变 ✓）");
        Show($"    orig2.Home.City = {orig2.Home.City} （不变 ✓）");
        Show();

        Show("── 6. 深拷贝（JSON 序列化）：省事但有前提 ──");
        var orig3 = new Person { Name = "张三", Age = 30, Tags = ["x"], Home = new Address { City = "宁波", Street = "y" } };
        var json = orig3.DeepCopyByJson();
        Show($"  序列化往返后：Name={json.Name}, Age={json.Age}, Tags=[{string.Join(",", json.Tags)}], City={json.Home.City}");
        Show($"  ReferenceEquals(orig3.Tags, json.Tags) = {ReferenceEquals(orig3.Tags, json.Tags)}  ← 独立 ✓");
        Show("  前提与代价：");
        Show("    · 类型必须可 JSON 序列化（public 属性、无循环引用）");
        Show("    · 会丢掉 private 字段、事件、委托、只读字段的「隐藏状态」");
        Show("    · 慢（先转字符串再解析），数据量大时不合适");
        Show();

        Show("── 7. 字符串为什么不怕浅拷贝 ──");
        var str = "hello";
        var str2 = str;
        Show($"  str2 = str，ReferenceEquals = {ReferenceEquals(str, str2)}  ← 同一个实例");
        str2 += " world";
        Show($"  str2 += \" world\" 之后：str = \"{str}\", str2 = \"{str2}\"");
        Show("  因为 string 是**不可变**的：+= 会新建一个字符串，原字符串纹丝不动。");
        Show("  所以浅拷贝里 string 字段不需要特殊处理——这也是为什么自定义类型最好尽量用不可变字段。");
        Show();

        Show("── 8. 数组的浅拷贝：三种写法 ──");
        int[] arr = [1, 2, 3, 4, 5];
        var copy1 = (int[])arr.Clone();
        var copy2 = arr.ToArray();
        var copy3 = new int[arr.Length];
        arr.CopyTo(copy3, 0);
        copy1[0] = 99;
        Show($"  原数组 [{string.Join(",", arr)}]");
        Show($"  Clone 后改 copy1[0]=99 → copy1=[{string.Join(",", copy1)}]，原数组不变 ✓");
        Show($"  ToArray()       = [{string.Join(",", copy2)}]");
        Show($"  CopyTo          = [{string.Join(",", copy3)}]");
        Show("  对**值类型**数组，这三种都是真复制。对**引用类型**数组，三种都只是浅拷贝：");
        var refs = new[] { new Address { City = "A" }, new Address { City = "B" } };
        var refsCopy = (Address[])refs.Clone();
        refsCopy[0].City = "变了";
        Show($"    Address[] 数组 Clone 后改元素属性 → refs[0].City = {refs[0].City}  ← 原件也被改了");
        Show();

        Show("── 9. 怎么选：一张表 ──");
        (string 场景, string 建议)[] guide =
        [
            ("只读共享数据", "不用拷贝，直接传引用"),
            ("要改副本但字段都是不可变类型", "浅拷贝（MemberwiseClone）够用"),
            ("字段里有 List/Dictionary/自定义对象", "必须深拷贝，否则改副本会污染原件"),
            ("DTO / 跨层传递", "JSON 或源码生成器序列化"),
            ("高频路径、性能敏感", "手写 DeepCopy，别用序列化"),
            ("有循环引用", "手写 + 用字典记录已访问对象，或直接放弃深拷贝改设计"),
        ];
        foreach (var (scene, advice) in guide)
            Show($"  {scene,-34} → {advice}");
        Show();

        Show("── 10. MemberwiseClone 的三个限制 ──");
        Show("  1. 它是 protected 方法，只能在类内部调用（所以通常包一层 ShallowCopy）");
        Show("  2. 它不调用构造函数，所以字段初始化器、构造函数里的校验逻辑都不会跑");
        Show("  3. 它是**浅**的，引用字段直接共享——这是最常见的误用");
        var noCtor = new Person().ShallowCopy();
        Show($"  实测：MemberwiseClone 出来的对象 Tags 不是 null 而是空列表 → {noCtor.Tags.Count} 个元素");
        Show("    因为 MemberwiseClone 复制的是**当前对象的字段值**，而构造函数早初始化过了。");
        Show("    （如果原对象字段是 null，副本也是 null——它不会帮你初始化。）");
        Show();

        Show("── 11. record 的 with 表达式：浅拷贝语法糖 ──");
        var r1 = new PersonRecord("张三", 30, ["vip"]);
        var r2 = r1 with { Age = 31 };
        Show($"  r1 = {r1}");
        Show($"  r2 = r1 with {{ Age = 31 }} → {r2}");
        Show($"  ReferenceEquals(r1.Tags, r2.Tags) = {ReferenceEquals(r1.Tags, r2.Tags)}  ← with 是浅拷贝！");
        Show("  record 的 with 只复制字段引用，集合字段仍然共享。要深拷贝还得自己写。");
        Show();

        Show("── 12. 一个真实的坑：把浅拷贝当深拷贝用 ──");
        var config = new Person { Name = "默认配置", Age = 0, Tags = [], Home = new Address { City = "宁波", Street = "默认" } };
        var userConfig = config.ShallowCopy();
        userConfig.Home.City = "杭州";
        userConfig.Tags.Add("用户配置");
        Show("  典型 bug 现场：");
        Show($"    默认配置的 Home.City 变成了：{config.Home.City}  ← 被用户配置污染了！");
        Show($"    默认配置的 Tags：[{string.Join(",", config.Tags)}]  ← 也被污染");
        Show("  如果这个「默认配置」是个静态单例，所有后续用户都会看到被污染的版本。");
        Show("  修法：要么用 DeepCopy，要么干脆让配置类不可变（record + 只读集合）。");
        Show();

        Show("本题要点：");
        Show("  1. 引用赋值不复制对象；struct 赋值复制字段，但引用字段仍共享。");
        Show("  2. MemberwiseClone 是浅拷贝，且绕过构造函数与字段初始化器。");
        Show("  3. 有集合/嵌套对象的类型，必须显式深拷贝，否则一定出事。");
        Show("  4. JSON 序列化可以偷懒做深拷贝，但有性能与可序列化限制。");
        Show("  5. record 的 with 也是浅拷贝，集合字段照样共享。");
    }

    public record PersonRecord(string Name, int Age, List<string> Tags);
}
