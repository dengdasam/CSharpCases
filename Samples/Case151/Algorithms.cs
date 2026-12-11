using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 151 题 · JSON 读写
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case151;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case151
{
    public static void Run()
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

        ShowCaptured(sb, "── 1. 最简序列化：Serialize 一行 ──");
        var json = JsonSerializer.Serialize(person);
        ShowCaptured(sb, json);
        ShowCaptured(sb, "注意两个现象：中文被转义了（\\u5F20），属性名是 PascalCase。");
        ShowCaptured(sb, "这两个默认行为在真实项目里都是坑——下面逐个修。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 修中文转义：UnsafeRelaxedJsonEscaping ──");
        var readable = new JsonSerializerOptions
        {
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            WriteIndented = true,
        };
        ShowCaptured(sb, JsonSerializer.Serialize(person, readable));
        ShowCaptured(sb, "`UnsafeRelaxedJsonEscaping` 名字里的 Unsafe 指的是「不转义 HTML 敏感字符」。");
        ShowCaptured(sb, "直接输出到网页 **有 XSS 风险**，输出到文件/日志则完全安全——搞清楚用途再用。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 修命名：PropertyNamingPolicy ──");
        var camel = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        };
        var camelJson = JsonSerializer.Serialize(person, camel);
        ShowCaptured(sb, camelJson);
        ShowCaptured(sb, "CamelCase / SnakeCaseLower / KebabCaseLower 都是内置策略，对应主流 API 风格。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 反序列化与空值陷阱 ──");
        var back = JsonSerializer.Deserialize<Person151>(camelJson, camel);
        ShowCaptured(sb, $"反序列化回来：{back?.Name}，{back?.Age} 岁，地址 {back?.Address?.City}");
        Person151? nullResult = JsonSerializer.Deserialize<Person151>("null");
        ShowCaptured(sb, $"Deserialize(\"null\") 返回 null 而不是抛异常 → 结果 = {(nullResult is null ? "null" : "非 null")}");
        ShowCaptured(sb, "所以业务代码里必须 `?? throw` 或判空，不要把 Deserialize 的返回值直接解引用。");
        try
        {
            _ = JsonSerializer.Deserialize<Person151>("{ 这不是合法 JSON }");
        }
        catch (JsonException ex)
        {
            ShowCaptured(sb, $"非法 JSON 抛 {nameof(JsonException)}：{ex.Message.Split('.')[0]}。");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 提前编译的序列化上下文：AOT 友好的思路 ──");
        ShowCaptured(sb, "`[JsonSerializable]` + `JsonSerializerContext` 会在**编译期**生成序列化代码，");
        ShowCaptured(sb, "运行时零反射、启动更快，且支持 Native AOT 裁剪——这是 .NET 8+ 的推荐做法。");
        ShowCaptured(sb, "用法：`JsonSerializer.Serialize(obj, MyContext.Default.MyType)`。");
        ShowCaptured(sb, "（本题所在项目是多文件嵌套类聚合，源生成器只在顶层 partial 类上工作，");
        ShowCaptured(sb, " 所以这里只讲解用法、不实际运行——真实项目里把这个上下文类放到独立文件即可。）");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 自定义转换器：枚举写成字符串 ──");
        var withConverter = new JsonSerializerOptions
        {
            Converters = { new JsonStringEnumConverter() },
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        };
        var order = new Order151("ORD-001", OrderStatus151.Shipped, 299.00m);
        ShowCaptured(sb, $"默认序列化：{JsonSerializer.Serialize(order)}");
        ShowCaptured(sb, $"加转换器后：{JsonSerializer.Serialize(order, withConverter)}");
        ShowCaptured(sb, "默认把 enum 写成数字，前端拿到 2 根本不知道是什么状态；");
        ShowCaptured(sb, "加 `JsonStringEnumConverter` 写成 \"Shipped\"，可读性立刻提升——这是最值得加的一行配置。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 真实读写文件（临时沙箱）──");
        using var work = TempWorkspace.Create("151");
        var filePath = work.Path_("data/person.json");
        File.WriteAllText(filePath, JsonSerializer.Serialize(person, readable), Encoding.UTF8);
        var info = new FileInfo(filePath);
        ShowCaptured(sb, $"写入 {work.Relative(filePath)}，{info.Length} 字节");
        var reloaded = JsonSerializer.Deserialize<Person151>(File.ReadAllText(filePath));
        ShowCaptured(sb, $"读回：{reloaded?.Name} / {reloaded?.Email}");
        ShowCaptured(sb, "注意用 `File.WriteAllText(path, text, Encoding.UTF8)` —— 不传 Encoding 时默认是 UTF-8 无 BOM，");
        ShowCaptured(sb, "但显式写出来更稳妥，也避免不同 .NET 版本默认值变化带来的意外。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. System.Text.Json vs Newtonsoft.Json ──");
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
        ShowCaptured(sb, string.Format("{0,-16}{1,-24}{2}", "维度", "System.Text.Json", "Newtonsoft.Json"));
        foreach (var (a, s, n) in rows)
        ShowCaptured(sb, string.Format("{0,-16}{1,-24}{2}", a, s, n));

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. JsonNode：动态 JSON 的现代写法 ──");
        using var doc = JsonDocument.Parse("""{"name":"李四","scores":[{"subject":"数学","score":95}]}""");
        var root = doc.RootElement;
        ShowCaptured(sb, $"JsonDocument 只读访问：name = {root.GetProperty("name").GetString()}");
        ShowCaptured(sb, $"数组长度：{root.GetProperty("scores").GetArrayLength()}");
        var node = JsonNode151.Parse("""{"a":{"b":1}}""");
        node["a"]["b"] = 2;
        node["c"] = "新增";
        ShowCaptured(sb, $"JsonNode 可修改：{node.ToJsonString()}");
        ShowCaptured(sb, "JsonDocument 是只读 + 高性能（基于 UTF-8 字节池，要 Dispose）；");
        ShowCaptured(sb, "JsonNode 是可变的 DOM，适合「读进来改一改再写出去」的场景。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 10. 一句话总结 ──");
        ShowCaptured(sb, "写 JSON 的第一件事永远是建一个共享的 `JsonSerializerOptions`（static readonly 缓存）；");
        ShowCaptured(sb, "每次 new 一个 Options 会让内部的反射缓存全部作废，性能掉一个数量级——这是最常见的隐藏性能坑。");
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
