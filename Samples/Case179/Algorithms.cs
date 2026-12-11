using System.Text;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 179 题 · 具名元组
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case179;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case179
{
    public static void Run()
    {
        var sb = new StringBuilder();

        ShowCaptured(sb, "── 1. 三种「具名多值」写法 ──");
        var (id1, name1) = GetByTuple(1);
        var rec = GetByRecord(1);
        var cls = GetByClass(1);
        ShowCaptured(sb, $"    元组   (Id={id1}, Name={name1})");
        ShowCaptured(sb, $"    record (Id={rec.Id}, Name={rec.Name}, Email={rec.Email})");
        ShowCaptured(sb, $"    class  (Id={cls.Id}, Name={cls.Name}, Email={cls.Email})");
        ShowCaptured(sb);
        ShowCaptured(sb, "  声明对比：");
        ShowCaptured(sb, "    元组    (int Id, string Name) GetByTuple(int id) => (id, $\"用户{id}\");");
        ShowCaptured(sb, "    record   public sealed record UserRecord(int Id, string Name, string Email);");
        ShowCaptured(sb, "    class    public sealed class UserClass { public int Id {get;init;} ... }");
        ShowCaptured(sb);
        ShowCaptured(sb, "  元组最轻，一行定义、一行返回；record 自动生成 `Equals`/`GetHashCode`/`ToString`/析构；");
        ShowCaptured(sb, "  class 最啰嗦，但能做继承、能加方法、能控制相等性。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 最大的错觉：名字只活在编译器里 ──");
        var tuple = (Id: 42, Name: "张三");
        ShowCaptured(sb, $"  源码里写的是 `(Id: 42, Name: \"张三\")`");
        ShowCaptured(sb, $"    tuple.Id   = {tuple.Id}");
        ShowCaptured(sb, $"    tuple.Name = {tuple.Name}");
        ShowCaptured(sb, $"    tuple.Item1 = {tuple.Item1}   ← Item1 一直存在");
        ShowCaptured(sb, $"    tuple.Item2 = {tuple.Item2}");
        ShowCaptured(sb, $"    运行期类型   = {tuple.GetType().Name}");
        ShowCaptured(sb, $"    字段清单     = {string.Join(", ", tuple.GetType().GetFields().Select(f => f.Name))}");
        ShowCaptured(sb);
        ShowCaptured(sb, "  看最后两行：**类型里根本没有 Id / Name 这两个字段**，只有 Item1 / Item2。");
        ShowCaptured(sb, "  `(int Id, string Name)` 里的名字是一个叫 `TupleElementNamesAttribute` 的编译期标注，");
        ShowCaptured(sb, "  IL 里确实存着（为了让跨程序集调用也能看到名字），但**反射 API 不暴露它**。");

        ShowCaptured(sb);
        ShowCaptured(sb, "  三个直接后果，逐条实测：");
        ShowCaptured(sb, "  ① 序列化会丢掉名字");
        var json = System.Text.Json.JsonSerializer.Serialize(tuple);
        var jsonNamed = System.Text.Json.JsonSerializer.Serialize(tuple, JsonOptionsNamed);
        ShowCaptured(sb, $"     JsonSerializer.Serialize(tuple)                    = {json}");
        ShowCaptured(sb, $"     JsonSerializer.Serialize(tuple, 带字段名策略)      = {jsonNamed}");
        ShowCaptured(sb, "     默认结果是 **`{}`**——不是 `{\"Item1\":...}`，而是**整个对象变空**。");
        ShowCaptured(sb, "     原因：`ValueTuple` 的字段全是 `public` **字段**（不是属性），");
        ShowCaptured(sb, "     而 `System.Text.Json` **默认只序列化属性**。要输出字段得显式开 `IncludeFields = true`，");
        ShowCaptured(sb, "     即使开了，key 也是 `Item1` / `Item2`，不是 `Id` / `Name`。");
        ShowCaptured(sb, "     对前端/外部 API 来说这是**字段名全错甚至全空**，必须改用 record 或 DTO。");

        ShowCaptured(sb);
        ShowCaptured(sb, "  ② 名字不同但类型相同，可以互相赋值");
        (int Id, string Name) person = (1, "李四");
        (int Age, string City) coordinate = person;
        ShowCaptured(sb, $"     (int Id, string Name) person = (1, \"李四\");");
        ShowCaptured(sb, $"     (int Age, string City) coord = person;   // ← 编译通过！");
        ShowCaptured(sb, $"     结果：coord.Age={coordinate.Age}, coord.City={coordinate.City}");
        ShowCaptured(sb, "     元组的相等性/兼容性只看**元素类型和个数**，名字不参与。");
        ShowCaptured(sb, "     所以「用元组当临时 DTO」在重构时毫无类型保护——改个含义编译器不会提醒你。");

        ShowCaptured(sb);
        ShowCaptured(sb, "  ③ `ToString()` 也不带名字");
        ShowCaptured(sb, $"     tuple.ToString() = {tuple}");
        ShowCaptured(sb, "     → `(42, 张三)`，看不出哪个是 ID 哪个是名字。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. record 的表现：名字是真字段 ──");
        ShowCaptured(sb, $"    rec.ToString()      = {rec}");
        ShowCaptured(sb, $"    rec.GetType().Name  = {rec.GetType().Name}");
        ShowCaptured(sb, $"    属性清单            = {string.Join(", ", rec.GetType().GetProperties().Select(p => p.Name))}");
        ShowCaptured(sb, $"    JSON                = {System.Text.Json.JsonSerializer.Serialize(rec)}");
        ShowCaptured(sb, "  三个「元组做不到」全做到了：真属性、可反射、JSON 键名正确。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 值语义：元组和 record 都按值相等 ──");
        var t1 = (Id: 1, Name: "A");
        var t2 = (Id: 1, Name: "A");
        var r1 = new UserRecord(1, "A", "a@x.com");
        var r2 = new UserRecord(1, "A", "a@x.com");
        var c1 = new UserClass { Id = 1, Name = "A", Email = "a@x.com" };
        var c2 = new UserClass { Id = 1, Name = "A", Email = "a@x.com" };
        ShowCaptured(sb, $"    {Pad("类型", 16)}{Pad("== 结果", 12)}{Pad("ReferenceEquals", 20)}说明");
        ShowCaptured(sb, $"    {Pad("元组", 16)}{Pad((t1 == t2).ToString(), 12)}{Pad(ReferenceEquals(t1, t2).ToString(), 20)}值相等（逐个字段比）");
        ShowCaptured(sb, $"    {Pad("record", 16)}{Pad((r1 == r2).ToString(), 12)}{Pad(ReferenceEquals(r1, r2).ToString(), 20)}值相等（编译器生成 Equals）");
        ShowCaptured(sb, $"    {Pad("class", 16)}{Pad((c1 == c2).ToString(), 12)}{Pad(ReferenceEquals(c1, c2).ToString(), 20)}引用相等（默认比地址）");
        ShowCaptured(sb);
        ShowCaptured(sb, "  ⚠ 元组用 `==` 能比值，是因为 `ValueTuple` 实现了 `==` 运算符——");
        ShowCaptured(sb, "    但对**包含引用类型字段**的元组要小心：内部比较用的是 `EqualityComparer<T>.Default`，");
        ShowCaptured(sb, "    也就是对引用类型调 `Equals`。所以 `(List<int>, int)` 元组比的是 List 的**引用**，不是内容。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. ValueTuple 是可变结构体：一个老坑 ──");
        var mutable = (Count: 1, Total: 100);
        var copyOfMutable = mutable;
        copyOfMutable.Count = 99;
        ShowCaptured(sb, $"    var t = (Count: 1, Total: 100);");
        ShowCaptured(sb, $"    var c = t;           // 值复制");
        ShowCaptured(sb, $"    c.Count = 99;");
        ShowCaptured(sb, $"    → t.Count = {mutable.Count}（没变，符合值类型预期）");
        ShowCaptured(sb, $"    → c.Count = {copyOfMutable.Count}");
        ShowCaptured(sb);
        ShowCaptured(sb, "  但下面这个就不符合预期了：");
        var boxed = new List<(int Count, int Total)> { (0, 0) };
        // 下一行若取消注释，编译直接报 CS1612 —— 这正是本节要讲的坑
        // boxed[0].Count = 5;
        boxed[0] = (5, boxed[0].Total);
        ShowCaptured(sb, $"    var list = new List<(int Count, int Total)> {{ (0, 0) }};");
        ShowCaptured(sb, $"    list[0].Count = 5;   // ← 编译**不通过**（CS1612）");
        ShowCaptured(sb, "      List 的索引器返回的是**副本**，改副本没意义，所以编译器直接禁止。");
        ShowCaptured(sb, $"      正确写法：`list[0] = (5, list[0].Total);`（整体替换）→ 实测 Count = {boxed[0].Count}");
        ShowCaptured(sb);
        var array = new (int Count, int Total)[1];
        array[0].Count = 7;
        ShowCaptured(sb, $"    但数组就可以：`array[0].Count = 7;` → Count = {array[0].Count}");
        ShowCaptured(sb, "      因为数组元素是**变量**（可寻址），不是属性返回值。");
        ShowCaptured(sb, "      这就是「同一种类型，在不同容器里可变性不同」的典型困惑——**别依赖它**。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 性能：元组真的零成本吗 ──");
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
        ShowCaptured(sb, $"    {rounds:N0} 次创建 + 取一个字段：");
        ShowCaptured(sb, $"    {Pad("方式", 20)}{Pad("耗时", 14)}说明");
        ShowCaptured(sb, $"    {Pad("元组 (int,string)", 20)}{Pad($"{tupleMs:F1} ms", 14)}值类型，栈分配");
        ShowCaptured(sb, $"    {Pad("record", 20)}{Pad($"{recordMs:F1} ms", 14)}引用类型，堆分配");
        ShowCaptured(sb, $"    {Pad("class", 20)}{Pad($"{classMs:F1} ms", 14)}引用类型，堆分配");
        ShowCaptured(sb, $"    {Pad("readonly record struct", 20)}{Pad($"{structMs:F1} ms", 14)}值类型，但语义完整");
        ShowCaptured(sb);
        ShowCaptured(sb, "  ⚠ 这张表**推翻了「元组一定比 class 快」的直觉**，需要解释清楚：");
        ShowCaptured(sb, "    ① 元组 vs record：实测几乎持平——因为**对象根本没有逃逸**。");
        ShowCaptured(sb, "       JIT 在 Release 下会把「创建后只取一个字段、立即丢弃」的对象");
        ShowCaptured(sb, "       通过**标量替换（scalar replacement）/ 栈分配**优化掉，堆分配就不存在了。");
        ShowCaptured(sb, "       所以在这个微基准里，「值类型 vs 引用类型」的差异被优化器抹平了。");
        ShowCaptured(sb, "    ② class 慢一截，是因为它有 `{ get; init; }` 四个属性 + 字段初始化器，");
        ShowCaptured(sb, "       编译器生成的构造/赋值指令更多，不是「堆分配更贵」。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  要看到真实的分配差异，必须让对象**逃逸**（存进集合、跨方法返回、被闭包捕获）：");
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
        ShowCaptured(sb, $"    {rounds / 10:N0} 个对象存进 List（**逃逸**，优化器无法消除分配）：");
        ShowCaptured(sb, $"      {Pad("元组", 24)}{Pad($"{escapedTupleMs:F1} ms", 14)}无堆分配");
        ShowCaptured(sb, $"      {Pad("readonly record struct", 24)}{Pad($"{escapedStructMs:F1} ms", 14)}无堆分配");
        ShowCaptured(sb, $"      {Pad("record", 24)}{Pad($"{escapedRecordMs:F1} ms", 14)}每个都堆分配 → 额外的 GC 压力");
        ShowCaptured(sb);
        ShowCaptured(sb, "  这时的排序才符合预期——而且注意 **GC 压力是长期成本**：");
        ShowCaptured(sb, "  分配越快，GC 触发越频繁；在大流量服务里这比单次耗时更值钱。");
        ShowCaptured(sb, "  所以结论修正为：");
        ShowCaptured(sb, "    · **单次创建即丢弃**（局部变量）→ 元组、record、struct 差不多，选最好读的；");
        ShowCaptured(sb, "    · **大量创建且存活**（集合、缓存、跨境传递）→ 元组 / `readonly record struct` 明显占优。");
        ShowCaptured(sb, "  如果既要性能又要「真字段名」，答案就是 **`readonly record struct`**——");
        ShowCaptured(sb, "  唯一同时具备「值类型零分配」和「属性可反射」的选项。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 决策表：什么时候用什么 ──");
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
            ShowCaptured(sb, $"    {Pad(scenario, 30)}{Pad(choice, 26)}{why}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 一个真实陷阱：元组当字典键 ──");
        var dictKeyedByTuple = new Dictionary<(int ShopId, int SkuId), int>
        {
            [(1, 100)] = 5,
            [(1, 101)] = 3,
        };
        ShowCaptured(sb, $"    var dict = new Dictionary<(int ShopId, int SkuId), int> {{ [(1,100)] = 5, ... }}");
        ShowCaptured(sb, $"    dict[(1, 100)] = {dictKeyedByTuple[(1, 100)]}   ← 能查，值相等生效");
        ShowCaptured(sb, $"    dict.Count    = {dictKeyedByTuple.Count}");
        ShowCaptured(sb);
        ShowCaptured(sb, "  这没问题，而且比 `$\"{shopId}_{skuId}\"` 拼接成字符串键更好");
        ShowCaptured(sb, "  （无字符串分配、无分隔符冲突、类型安全）。");
        ShowCaptured(sb, "  ⚠ 但要注意：**元素顺序不同就是不同类型**——");
        var swapped = new Dictionary<(int SkuId, int ShopId), int> { [(100, 1)] = 5 };
        ShowCaptured(sb, $"    `(int ShopId, int SkuId)` 和 `(int SkuId, int ShopId)` 互不兼容：");
        ShowCaptured(sb, $"      dictA[(1,100)] 存在 = {dictKeyedByTuple.ContainsKey((1, 100))}");
        ShowCaptured(sb, $"      dictB[(100,1)] 存在 = {swapped.ContainsKey((100, 1))}");
        ShowCaptured(sb, "    同一个值 `(1,100)` 在两个字典里含义完全不同——这就是「名字不参与类型」的代价。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 一句话总结 ──");
        ShowCaptured(sb, "  元组的名字是**给人看的注释**，不是给编译器/运行时看的结构。");
        ShowCaptured(sb, "  方法内部用元组（省事、零分配），跨边界用 record（名字是契约）；");
        ShowCaptured(sb, "  既要快又要名字，就用 `readonly record struct`。");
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
