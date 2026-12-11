using System.Text;

namespace CSharpCases.Cases;

/// <summary>
/// 179 具名元组：ValueTuple 具名元素 vs record vs class。
/// 教学点：C# 的「具名元组」有个巨大的错觉——**名字是编译期的，运行期不存在**。
///   `(int Id, string Name)` 编译后就是 `ValueTuple&lt;int, string&gt;`，
///   字段叫 `Item1` / `Item2`。这带来三个后果：
///   ① 反射拿不到名字；② 序列化成 `{"Item1":1,"Item2":"x"}`；③ 两个「元素名不同但类型相同」的元组可以互相赋值。
///   另外 `ValueTuple` 是**可变结构体**——按值传递时改它不影响外部，但通过字段访问就改了原件，
///   这个不一致是所有「值类型可变」问题的老根。
/// </summary>
public static class Case179
{
    public static string Number => "179";
    public static string Title => "具名元组";

    public static string Run()
    {
        var sb = new StringBuilder();

        sb.AppendLine("── 1. 三种「具名多值」写法 ──");
        var (id1, name1) = GetByTuple(1);
        var rec = GetByRecord(1);
        var cls = GetByClass(1);
        sb.AppendLine($"    元组   (Id={id1}, Name={name1})");
        sb.AppendLine($"    record (Id={rec.Id}, Name={rec.Name}, Email={rec.Email})");
        sb.AppendLine($"    class  (Id={cls.Id}, Name={cls.Name}, Email={cls.Email})");
        sb.AppendLine();
        sb.AppendLine("  声明对比：");
        sb.AppendLine("    元组    (int Id, string Name) GetByTuple(int id) => (id, $\"用户{id}\");");
        sb.AppendLine("    record   public sealed record UserRecord(int Id, string Name, string Email);");
        sb.AppendLine("    class    public sealed class UserClass { public int Id {get;init;} ... }");
        sb.AppendLine();
        sb.AppendLine("  元组最轻，一行定义、一行返回；record 自动生成 `Equals`/`GetHashCode`/`ToString`/析构；");
        sb.AppendLine("  class 最啰嗦，但能做继承、能加方法、能控制相等性。");

        sb.AppendLine();
        sb.AppendLine("── 2. 最大的错觉：名字只活在编译器里 ──");
        var tuple = (Id: 42, Name: "张三");
        sb.AppendLine($"  源码里写的是 `(Id: 42, Name: \"张三\")`");
        sb.AppendLine($"    tuple.Id   = {tuple.Id}");
        sb.AppendLine($"    tuple.Name = {tuple.Name}");
        sb.AppendLine($"    tuple.Item1 = {tuple.Item1}   ← Item1 一直存在");
        sb.AppendLine($"    tuple.Item2 = {tuple.Item2}");
        sb.AppendLine($"    运行期类型   = {tuple.GetType().Name}");
        sb.AppendLine($"    字段清单     = {string.Join(", ", tuple.GetType().GetFields().Select(f => f.Name))}");
        sb.AppendLine();
        sb.AppendLine("  看最后两行：**类型里根本没有 Id / Name 这两个字段**，只有 Item1 / Item2。");
        sb.AppendLine("  `(int Id, string Name)` 里的名字是一个叫 `TupleElementNamesAttribute` 的编译期标注，");
        sb.AppendLine("  IL 里确实存着（为了让跨程序集调用也能看到名字），但**反射 API 不暴露它**。");

        sb.AppendLine();
        sb.AppendLine("  三个直接后果，逐条实测：");
        sb.AppendLine("  ① 序列化会丢掉名字");
        var json = System.Text.Json.JsonSerializer.Serialize(tuple);
        var jsonNamed = System.Text.Json.JsonSerializer.Serialize(tuple, JsonOptionsNamed);
        sb.AppendLine($"     JsonSerializer.Serialize(tuple)                    = {json}");
        sb.AppendLine($"     JsonSerializer.Serialize(tuple, 带字段名策略)      = {jsonNamed}");
        sb.AppendLine("     默认结果是 **`{}`**——不是 `{\"Item1\":...}`，而是**整个对象变空**。");
        sb.AppendLine("     原因：`ValueTuple` 的字段全是 `public` **字段**（不是属性），");
        sb.AppendLine("     而 `System.Text.Json` **默认只序列化属性**。要输出字段得显式开 `IncludeFields = true`，");
        sb.AppendLine("     即使开了，key 也是 `Item1` / `Item2`，不是 `Id` / `Name`。");
        sb.AppendLine("     对前端/外部 API 来说这是**字段名全错甚至全空**，必须改用 record 或 DTO。");

        sb.AppendLine();
        sb.AppendLine("  ② 名字不同但类型相同，可以互相赋值");
        (int Id, string Name) person = (1, "李四");
        (int Age, string City) coordinate = person;
        sb.AppendLine($"     (int Id, string Name) person = (1, \"李四\");");
        sb.AppendLine($"     (int Age, string City) coord = person;   // ← 编译通过！");
        sb.AppendLine($"     结果：coord.Age={coordinate.Age}, coord.City={coordinate.City}");
        sb.AppendLine("     元组的相等性/兼容性只看**元素类型和个数**，名字不参与。");
        sb.AppendLine("     所以「用元组当临时 DTO」在重构时毫无类型保护——改个含义编译器不会提醒你。");

        sb.AppendLine();
        sb.AppendLine("  ③ `ToString()` 也不带名字");
        sb.AppendLine($"     tuple.ToString() = {tuple}");
        sb.AppendLine("     → `(42, 张三)`，看不出哪个是 ID 哪个是名字。");

        sb.AppendLine();
        sb.AppendLine("── 3. record 的表现：名字是真字段 ──");
        sb.AppendLine($"    rec.ToString()      = {rec}");
        sb.AppendLine($"    rec.GetType().Name  = {rec.GetType().Name}");
        sb.AppendLine($"    属性清单            = {string.Join(", ", rec.GetType().GetProperties().Select(p => p.Name))}");
        sb.AppendLine($"    JSON                = {System.Text.Json.JsonSerializer.Serialize(rec)}");
        sb.AppendLine("  三个「元组做不到」全做到了：真属性、可反射、JSON 键名正确。");

        sb.AppendLine();
        sb.AppendLine("── 4. 值语义：元组和 record 都按值相等 ──");
        var t1 = (Id: 1, Name: "A");
        var t2 = (Id: 1, Name: "A");
        var r1 = new UserRecord(1, "A", "a@x.com");
        var r2 = new UserRecord(1, "A", "a@x.com");
        var c1 = new UserClass { Id = 1, Name = "A", Email = "a@x.com" };
        var c2 = new UserClass { Id = 1, Name = "A", Email = "a@x.com" };
        sb.AppendLine($"    {Pad("类型", 16)}{Pad("== 结果", 12)}{Pad("ReferenceEquals", 20)}说明");
        sb.AppendLine($"    {Pad("元组", 16)}{Pad((t1 == t2).ToString(), 12)}{Pad(ReferenceEquals(t1, t2).ToString(), 20)}值相等（逐个字段比）");
        sb.AppendLine($"    {Pad("record", 16)}{Pad((r1 == r2).ToString(), 12)}{Pad(ReferenceEquals(r1, r2).ToString(), 20)}值相等（编译器生成 Equals）");
        sb.AppendLine($"    {Pad("class", 16)}{Pad((c1 == c2).ToString(), 12)}{Pad(ReferenceEquals(c1, c2).ToString(), 20)}引用相等（默认比地址）");
        sb.AppendLine();
        sb.AppendLine("  ⚠ 元组用 `==` 能比值，是因为 `ValueTuple` 实现了 `==` 运算符——");
        sb.AppendLine("    但对**包含引用类型字段**的元组要小心：内部比较用的是 `EqualityComparer<T>.Default`，");
        sb.AppendLine("    也就是对引用类型调 `Equals`。所以 `(List<int>, int)` 元组比的是 List 的**引用**，不是内容。");

        sb.AppendLine();
        sb.AppendLine("── 5. ValueTuple 是可变结构体：一个老坑 ──");
        var mutable = (Count: 1, Total: 100);
        var copyOfMutable = mutable;
        copyOfMutable.Count = 99;
        sb.AppendLine($"    var t = (Count: 1, Total: 100);");
        sb.AppendLine($"    var c = t;           // 值复制");
        sb.AppendLine($"    c.Count = 99;");
        sb.AppendLine($"    → t.Count = {mutable.Count}（没变，符合值类型预期）");
        sb.AppendLine($"    → c.Count = {copyOfMutable.Count}");
        sb.AppendLine();
        sb.AppendLine("  但下面这个就不符合预期了：");
        var boxed = new List<(int Count, int Total)> { (0, 0) };
        // 下一行若取消注释，编译直接报 CS1612 —— 这正是本节要讲的坑
        // boxed[0].Count = 5;
        boxed[0] = (5, boxed[0].Total);
        sb.AppendLine($"    var list = new List<(int Count, int Total)> {{ (0, 0) }};");
        sb.AppendLine($"    list[0].Count = 5;   // ← 编译**不通过**（CS1612）");
        sb.AppendLine("      List 的索引器返回的是**副本**，改副本没意义，所以编译器直接禁止。");
        sb.AppendLine($"      正确写法：`list[0] = (5, list[0].Total);`（整体替换）→ 实测 Count = {boxed[0].Count}");
        sb.AppendLine();
        var array = new (int Count, int Total)[1];
        array[0].Count = 7;
        sb.AppendLine($"    但数组就可以：`array[0].Count = 7;` → Count = {array[0].Count}");
        sb.AppendLine("      因为数组元素是**变量**（可寻址），不是属性返回值。");
        sb.AppendLine("      这就是「同一种类型，在不同容器里可变性不同」的典型困惑——**别依赖它**。");

        sb.AppendLine();
        sb.AppendLine("── 6. 性能：元组真的零成本吗 ──");
        const int rounds = 2_000_000;
        var tupleMs = Bench(() =>
        {
            var sum = 0;
            for (var i = 0; i < rounds; i++)
            {
                var t = MakeTuple(i);
                sum += t.Id;
            }
            return sum;
        });
        var recordMs = Bench(() =>
        {
            var sum = 0;
            for (var i = 0; i < rounds; i++)
            {
                var r = MakeRecord(i);
                sum += r.Id;
            }
            return sum;
        });
        var classMs = Bench(() =>
        {
            var sum = 0;
            for (var i = 0; i < rounds; i++)
            {
                var c = MakeClass(i);
                sum += c.Id;
            }
            return sum;
        });
        var structMs = Bench(() =>
        {
            var sum = 0;
            for (var i = 0; i < rounds; i++)
            {
                var s = MakeStruct(i);
                sum += s.Id;
            }
            return sum;
        });
        sb.AppendLine($"    {rounds:N0} 次创建 + 取一个字段：");
        sb.AppendLine($"    {Pad("方式", 20)}{Pad("耗时", 14)}说明");
        sb.AppendLine($"    {Pad("元组 (int,string)", 20)}{Pad($"{tupleMs:F1} ms", 14)}值类型，栈分配");
        sb.AppendLine($"    {Pad("record", 20)}{Pad($"{recordMs:F1} ms", 14)}引用类型，堆分配");
        sb.AppendLine($"    {Pad("class", 20)}{Pad($"{classMs:F1} ms", 14)}引用类型，堆分配");
        sb.AppendLine($"    {Pad("readonly record struct", 20)}{Pad($"{structMs:F1} ms", 14)}值类型，但语义完整");
        sb.AppendLine();
        sb.AppendLine("  ⚠ 这张表**推翻了「元组一定比 class 快」的直觉**，需要解释清楚：");
        sb.AppendLine("    ① 元组 vs record：实测几乎持平——因为**对象根本没有逃逸**。");
        sb.AppendLine("       JIT 在 Release 下会把「创建后只取一个字段、立即丢弃」的对象");
        sb.AppendLine("       通过**标量替换（scalar replacement）/ 栈分配**优化掉，堆分配就不存在了。");
        sb.AppendLine("       所以在这个微基准里，「值类型 vs 引用类型」的差异被优化器抹平了。");
        sb.AppendLine("    ② class 慢一截，是因为它有 `{ get; init; }` 四个属性 + 字段初始化器，");
        sb.AppendLine("       编译器生成的构造/赋值指令更多，不是「堆分配更贵」。");
        sb.AppendLine();
        sb.AppendLine("  要看到真实的分配差异，必须让对象**逃逸**（存进集合、跨方法返回、被闭包捕获）：");
        var escapedTupleMs = Bench(() =>
        {
            var list = new List<(int Id, string Name)>(rounds / 10);
            for (var i = 0; i < rounds / 10; i++) list.Add(MakeTuple(i));
            return list.Count;
        });
        var escapedRecordMs = Bench(() =>
        {
            var list = new List<UserRecord>(rounds / 10);
            for (var i = 0; i < rounds / 10; i++) list.Add(MakeRecord(i));
            return list.Count;
        });
        var escapedStructMs = Bench(() =>
        {
            var list = new List<UserStruct>(rounds / 10);
            for (var i = 0; i < rounds / 10; i++) list.Add(MakeStruct(i));
            return list.Count;
        });
        sb.AppendLine($"    {rounds / 10:N0} 个对象存进 List（**逃逸**，优化器无法消除分配）：");
        sb.AppendLine($"      {Pad("元组", 24)}{Pad($"{escapedTupleMs:F1} ms", 14)}无堆分配");
        sb.AppendLine($"      {Pad("readonly record struct", 24)}{Pad($"{escapedStructMs:F1} ms", 14)}无堆分配");
        sb.AppendLine($"      {Pad("record", 24)}{Pad($"{escapedRecordMs:F1} ms", 14)}每个都堆分配 → 额外的 GC 压力");
        sb.AppendLine();
        sb.AppendLine("  这时的排序才符合预期——而且注意 **GC 压力是长期成本**：");
        sb.AppendLine("  分配越快，GC 触发越频繁；在大流量服务里这比单次耗时更值钱。");
        sb.AppendLine("  所以结论修正为：");
        sb.AppendLine("    · **单次创建即丢弃**（局部变量）→ 元组、record、struct 差不多，选最好读的；");
        sb.AppendLine("    · **大量创建且存活**（集合、缓存、跨境传递）→ 元组 / `readonly record struct` 明显占优。");
        sb.AppendLine("  如果既要性能又要「真字段名」，答案就是 **`readonly record struct`**——");
        sb.AppendLine("  唯一同时具备「值类型零分配」和「属性可反射」的选项。");

        sb.AppendLine();
        sb.AppendLine("── 7. 决策表：什么时候用什么 ──");
        foreach (var (scenario, choice, why) in new[]
                 {
                     ("私有方法返回 2 个值", "(int a, string b)", "最轻，不暴露给外部"),
                     ("公共 API 返回值", "record / record struct", "名字是契约，必须可序列化"),
                     ("要 JSON 序列化", "record", "元组会输出 Item1/Item2"),
                     ("高频创建、字段少、无继承", "readonly record struct", "零分配 + 有名字"),
                     ("要加方法 / 继承 / 复杂逻辑", "class", "record 不适合放行为"),
                     ("LINQ 中间结果（Select 里）", "匿名类型 或 元组", "只在方法内用，元组更方便"),
                     ("要当字典键", "record（值相等）", "元组也能当键，但名字丢失易错"),
                 })
            sb.AppendLine($"    {Pad(scenario, 30)}{Pad(choice, 26)}{why}");

        sb.AppendLine();
        sb.AppendLine("── 8. 一个真实陷阱：元组当字典键 ──");
        var dictKeyedByTuple = new Dictionary<(int ShopId, int SkuId), int>
        {
            [(1, 100)] = 5,
            [(1, 101)] = 3,
        };
        sb.AppendLine($"    var dict = new Dictionary<(int ShopId, int SkuId), int> {{ [(1,100)] = 5, ... }}");
        sb.AppendLine($"    dict[(1, 100)] = {dictKeyedByTuple[(1, 100)]}   ← 能查，值相等生效");
        sb.AppendLine($"    dict.Count    = {dictKeyedByTuple.Count}");
        sb.AppendLine();
        sb.AppendLine("  这没问题，而且比 `$\"{shopId}_{skuId}\"` 拼接成字符串键更好");
        sb.AppendLine("  （无字符串分配、无分隔符冲突、类型安全）。");
        sb.AppendLine("  ⚠ 但要注意：**元素顺序不同就是不同类型**——");
        var swapped = new Dictionary<(int SkuId, int ShopId), int> { [(100, 1)] = 5 };
        sb.AppendLine($"    `(int ShopId, int SkuId)` 和 `(int SkuId, int ShopId)` 互不兼容：");
        sb.AppendLine($"      dictA[(1,100)] 存在 = {dictKeyedByTuple.ContainsKey((1, 100))}");
        sb.AppendLine($"      dictB[(100,1)] 存在 = {swapped.ContainsKey((100, 1))}");
        sb.AppendLine("    同一个值 `(1,100)` 在两个字典里含义完全不同——这就是「名字不参与类型」的代价。");

        sb.AppendLine();
        sb.AppendLine("── 9. 一句话总结 ──");
        sb.AppendLine("  元组的名字是**给人看的注释**，不是给编译器/运行时看的结构。");
        sb.AppendLine("  方法内部用元组（省事、零分配），跨边界用 record（名字是契约）；");
        sb.AppendLine("  既要快又要名字，就用 `readonly record struct`。");

        return sb.ToString();
    }

    // ────────────────────────── 实现 ──────────────────────────

    internal static (int Id, string Name) GetByTuple(int id) => (id, $"用户{id}");

    internal static UserRecord GetByRecord(int id) => new(id, $"用户{id}", $"user{id}@example.com");

    internal static UserClass GetByClass(int id) => new() { Id = id, Name = $"用户{id}", Email = $"user{id}@example.com" };

    internal static (int Id, string Name) MakeTuple(int i) => (i, "x");

    internal static UserRecord MakeRecord(int i) => new(i, "x", "x@x.com");

    internal static UserClass MakeClass(int i) => new() { Id = i, Name = "x", Email = "x@x.com" };

    internal static UserStruct MakeStruct(int i) => new(i, "x", "x@x.com");

    internal static readonly System.Text.Json.JsonSerializerOptions JsonOptionsNamed = new()
    {
        IncludeFields = true,
    };

    internal sealed record UserRecord(int Id, string Name, string Email);

    internal sealed class UserClass
    {
        public int Id { get; init; }
        public string Name { get; init; } = "";
        public string Email { get; init; } = "";
    }

    internal readonly record struct UserStruct(int Id, string Name, string Email);

    internal static double Bench(Func<int> body)
    {
        body();
        var best = double.MaxValue;
        for (var i = 0; i < 3; i++)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            body();
            sw.Stop();
            best = Math.Min(best, sw.Elapsed.TotalMilliseconds);
        }
        return best;
    }

    internal static string Pad(string text, int width, bool right = false)
    {
        var display = 0;
        foreach (var c in text) display += c >= 0x2E80 ? 2 : 1;
        var fill = Math.Max(0, width - display);
        return right ? new string(' ', fill) + text : text + new string(' ', fill);
    }
}
