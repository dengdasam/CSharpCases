using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using CSharpCases.Core;

namespace CSharpCases.Cases;

/// <summary>
/// 151 JSON 读写：System.Text.Json 序列化与配置。
/// 教学点：.NET Core 3.0 之后内置 `System.Text.Json`，不再需要 Newtonsoft.Json。
/// 三个最常踩的坑：
///   ① 默认输出中文会被转义成 \uXXXX（要设 Encoder）；
///   ② 属性名默认 PascalCase，与其他语言的 snake_case/camelCase 不兼容（要设命名策略）；
///   ③ `JsonSerializer.Deserialize` 对 null 返回 null 而不是抛异常，忘判空会 NRE。
/// 性能上 System.Text.Json 比 Newtonsoft 快 2~3 倍，且零依赖——新项目没理由再用 Newtonsoft。
/// </summary>
public static class Case151
{
    public static string Number => "151";
    public static string Title => "JSON 读写";

    public static string Run()
    {
        var sb = new StringBuilder();

        var person = new Person151
        {
            Id = 1001,
            Name = "张三",
            Age = 28,
            Email = "zhangsan@example.com",
            Tags = ["研发", "后端"],
            JoinedAt = new DateTime(2023, 5, 20, 0, 0, 0, DateTimeKind.Utc),
            Address = new Address151("杭州市", "西湖区", "文三路 100 号"),
        };

        sb.AppendLine("── 1. 最简序列化：Serialize 一行 ──");
        var json = JsonSerializer.Serialize(person);
        sb.AppendLine(json);
        sb.AppendLine("注意两个现象：中文被转义了（\\u5F20），属性名是 PascalCase。");
        sb.AppendLine("这两个默认行为在真实项目里都是坑——下面逐个修。");

        sb.AppendLine();
        sb.AppendLine("── 2. 修中文转义：UnsafeRelaxedJsonEscaping ──");
        var readable = new JsonSerializerOptions
        {
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            WriteIndented = true,
        };
        sb.AppendLine(JsonSerializer.Serialize(person, readable));
        sb.AppendLine("`UnsafeRelaxedJsonEscaping` 名字里的 Unsafe 指的是「不转义 HTML 敏感字符」。");
        sb.AppendLine("直接输出到网页 **有 XSS 风险**，输出到文件/日志则完全安全——搞清楚用途再用。");

        sb.AppendLine();
        sb.AppendLine("── 3. 修命名：PropertyNamingPolicy ──");
        var camel = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        };
        var camelJson = JsonSerializer.Serialize(person, camel);
        sb.AppendLine(camelJson);
        sb.AppendLine("CamelCase / SnakeCaseLower / KebabCaseLower 都是内置策略，对应主流 API 风格。");

        sb.AppendLine();
        sb.AppendLine("── 4. 反序列化与空值陷阱 ──");
        var back = JsonSerializer.Deserialize<Person151>(camelJson, camel);
        sb.AppendLine($"反序列化回来：{back?.Name}，{back?.Age} 岁，地址 {back?.Address?.City}");
        Person151? nullResult = JsonSerializer.Deserialize<Person151>("null");
        sb.AppendLine($"Deserialize(\"null\") 返回 null 而不是抛异常 → 结果 = {(nullResult is null ? "null" : "非 null")}");
        sb.AppendLine("所以业务代码里必须 `?? throw` 或判空，不要把 Deserialize 的返回值直接解引用。");
        try
        {
            _ = JsonSerializer.Deserialize<Person151>("{ 这不是合法 JSON }");
        }
        catch (JsonException ex)
        {
            sb.AppendLine($"非法 JSON 抛 {nameof(JsonException)}：{ex.Message.Split('.')[0]}。");
        }

        sb.AppendLine();
        sb.AppendLine("── 5. 提前编译的序列化上下文：AOT 友好的思路 ──");
        sb.AppendLine("`[JsonSerializable]` + `JsonSerializerContext` 会在**编译期**生成序列化代码，");
        sb.AppendLine("运行时零反射、启动更快，且支持 Native AOT 裁剪——这是 .NET 8+ 的推荐做法。");
        sb.AppendLine("用法：`JsonSerializer.Serialize(obj, MyContext.Default.MyType)`。");
        sb.AppendLine("（本题所在项目是多文件嵌套类聚合，源生成器只在顶层 partial 类上工作，");
        sb.AppendLine(" 所以这里只讲解用法、不实际运行——真实项目里把这个上下文类放到独立文件即可。）");

        sb.AppendLine();
        sb.AppendLine("── 6. 自定义转换器：枚举写成字符串 ──");
        var withConverter = new JsonSerializerOptions
        {
            Converters = { new JsonStringEnumConverter() },
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        };
        var order = new Order151("ORD-001", OrderStatus151.Shipped, 299.00m);
        sb.AppendLine($"默认序列化：{JsonSerializer.Serialize(order)}");
        sb.AppendLine($"加转换器后：{JsonSerializer.Serialize(order, withConverter)}");
        sb.AppendLine("默认把 enum 写成数字，前端拿到 2 根本不知道是什么状态；");
        sb.AppendLine("加 `JsonStringEnumConverter` 写成 \"Shipped\"，可读性立刻提升——这是最值得加的一行配置。");

        sb.AppendLine();
        sb.AppendLine("── 7. 真实读写文件（临时沙箱）──");
        using var work = TempWorkspace.Create("151");
        var filePath = work.Path_("data/person.json");
        File.WriteAllText(filePath, JsonSerializer.Serialize(person, readable), Encoding.UTF8);
        var info = new FileInfo(filePath);
        sb.AppendLine($"写入 {work.Relative(filePath)}，{info.Length} 字节");
        var reloaded = JsonSerializer.Deserialize<Person151>(File.ReadAllText(filePath));
        sb.AppendLine($"读回：{reloaded?.Name} / {reloaded?.Email}");
        sb.AppendLine("注意用 `File.WriteAllText(path, text, Encoding.UTF8)` —— 不传 Encoding 时默认是 UTF-8 无 BOM，");
        sb.AppendLine("但显式写出来更稳妥，也避免不同 .NET 版本默认值变化带来的意外。");

        sb.AppendLine();
        sb.AppendLine("── 8. System.Text.Json vs Newtonsoft.Json ──");
        var rows = new (string Aspect, string Stj, string Newtonsoft)[]
        {
            ("内置", "✔ 框架自带", "✘ 需装包"),
            ("性能", "快 2~3 倍", "较慢，但功能全"),
            ("内存占用", "Span 解析，低", "较高"),
            ("循环引用", "默认抛异常", "可配置 ReferenceLoopHandling"),
            ("动态类型", "需 JsonNode", "JObject/JToken 更灵活"),
            ("AOT/AOT 裁剪", "✔ 源生成支持", "⚠ 部分反射不可裁剪"),
            ("注释/尾逗号", "ReadCommentHandling 可开", "默认支持"),
        };
        sb.AppendLine(string.Format("{0,-16}{1,-24}{2}", "维度", "System.Text.Json", "Newtonsoft.Json"));
        foreach (var (a, s, n) in rows) sb.AppendLine(string.Format("{0,-16}{1,-24}{2}", a, s, n));

        sb.AppendLine();
        sb.AppendLine("── 9. JsonNode：动态 JSON 的现代写法 ──");
        using var doc = JsonDocument.Parse("""{"name":"李四","scores":[{"subject":"数学","score":95}]}""");
        var root = doc.RootElement;
        sb.AppendLine($"JsonDocument 只读访问：name = {root.GetProperty("name").GetString()}");
        sb.AppendLine($"数组长度：{root.GetProperty("scores").GetArrayLength()}");
        var node = JsonNode151.Parse("""{"a":{"b":1}}""");
        node["a"]["b"] = 2;
        node["c"] = "新增";
        sb.AppendLine($"JsonNode 可修改：{node.ToJsonString()}");
        sb.AppendLine("JsonDocument 是只读 + 高性能（基于 UTF-8 字节池，要 Dispose）；");
        sb.AppendLine("JsonNode 是可变的 DOM，适合「读进来改一改再写出去」的场景。");

        sb.AppendLine();
        sb.AppendLine("── 10. 一句话总结 ──");
        sb.AppendLine("写 JSON 的第一件事永远是建一个共享的 `JsonSerializerOptions`（static readonly 缓存）；");
        sb.AppendLine("每次 new 一个 Options 会让内部的反射缓存全部作废，性能掉一个数量级——这是最常见的隐藏性能坑。");

        return sb.ToString().TrimEnd();
    }

    internal sealed record Address151(string City, string District, string Street);

    internal sealed class Person151
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int Age { get; set; }
        public string Email { get; set; } = "";
        public string[] Tags { get; set; } = [];
        public DateTime JoinedAt { get; set; }
        public Address151? Address { get; set; }
    }

    internal enum OrderStatus151 { Pending, Paid, Shipped, Completed, Cancelled }

    internal sealed record Order151(string OrderNo, OrderStatus151 Status, decimal Amount);

    /// <summary>
    /// JsonNode 的最小包装：.NET 的 JsonNode 支持索引器语法，但需要 using System.Text.Json.Nodes。
    /// 这里用一个内部静态类转一下，避免题目文件顶部堆太多 using。
    /// </summary>
    internal static class JsonNode151
    {
        public static System.Text.Json.Nodes.JsonNode Parse(string json) =>
            System.Text.Json.Nodes.JsonNode.Parse(json)!;
    }
}
