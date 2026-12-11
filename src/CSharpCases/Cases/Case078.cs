namespace CSharpCases.Cases;

/// <summary>
/// 078 字典：Dictionary 的常用操作与坑。
/// 教学点：索引器取值键不存在会抛异常，TryGetValue 才安全；
/// GetOrAdd / AddOrUpdate 只在 ConcurrentDictionary 上有；
/// 遍历时改字典也会抛 InvalidOperationException。
/// </summary>
public static class Case078
{
    public static string Number => "078";
    public static string Title => "字典";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();
        var dict = new Dictionary<string, int>
        {
            ["apple"] = 3,
            ["banana"] = 5,
            ["cherry"] = 7,
        };

        sb.AppendLine("初始字典：");
        foreach (var (k, v) in dict) sb.AppendLine($"  {k,-8} = {v}");

        sb.AppendLine();
        sb.AppendLine("1. 取值两种写法：");
        sb.AppendLine($"   dict[\"apple\"]           = {dict["apple"]}   ← 键不存在会抛 KeyNotFoundException");
        if (dict.TryGetValue("banana", out var bv))
            sb.AppendLine($"   TryGetValue(\"banana\")  = true, {bv}   ← 推荐");

        try
        {
            _ = dict["durian"];
        }
        catch (KeyNotFoundException)
        {
            sb.AppendLine("   dict[\"durian\"]          → KeyNotFoundException（生产事故高发点）");
        }

        sb.AppendLine();
        sb.AppendLine("2. 安全取默认值：");
        sb.AppendLine($"   CollectionsMarshal.GetValueRefOrNullRef 不适用（值为 0 无法区分）");
        sb.AppendLine($"   dict.GetValueOrDefault(\"durian\")        = {dict.GetValueOrDefault("durian")}（不抛，返回 0）");
        sb.AppendLine($"   dict.GetValueOrDefault(\"durian\", -1)    = {dict.GetValueOrDefault("durian", -1)}");

        sb.AppendLine();
        sb.AppendLine("3. 加与覆盖：");
        dict.Add("durian", 2);
        sb.AppendLine($"   Add(\"durian\", 2)            → 键不存在才加，已存在会抛 ArgumentException");
        dict["durian"] = 4;
        sb.AppendLine($"   dict[\"durian\"] = 4          → 索引器赋值，无论存在与否都写入（现在 {dict["durian"]}）");

        try
        {
            dict.Add("durian", 9);
        }
        catch (ArgumentException)
        {
            sb.AppendLine("   重复 Add 同一键           → ArgumentException");
        }

        sb.AppendLine();
        sb.AppendLine("4. 遍历时改字典：");
        try
        {
            foreach (var k in dict.Keys)
                if (k == "apple") dict.Remove(k);
        }
        catch (InvalidOperationException)
        {
            sb.AppendLine("   遍历 Keys 时 Remove → InvalidOperationException");
        }
        var toRemove = dict.Where(kv => kv.Value < 5).Select(kv => kv.Key).ToList();
        foreach (var k in toRemove) dict.Remove(k);
        sb.AppendLine($"   先收集键再删 → 剩下 [{string.Join(", ", dict.Keys)}]");

        sb.AppendLine();
        sb.AppendLine("5. 排序输出：");
        foreach (var (k, v) in dict.OrderBy(kv => kv.Key, StringComparer.Ordinal))
            sb.AppendLine($"   {k,-8} = {v}");

        sb.AppendLine();
        sb.AppendLine("6. 并发场景：Dictionary 非线程安全，多线程必须用 ConcurrentDictionary；");
        sb.AppendLine("   后者提供 GetOrAdd / AddOrUpdate 的原子操作，普通字典要自己加锁。");

        return sb.ToString().TrimEnd();
    }
}
