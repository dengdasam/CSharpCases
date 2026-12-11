namespace CSharpCases.Cases;

/// <summary>
/// 100 列表转字典：把键值对列表转成字典。
/// 教学点：ToDictionary（重复键会抛）、GroupBy + ToDictionary、Lookup（允许重复键）；
/// 以及「列表转字典」时最常见的键冲突问题。
/// </summary>
public static class Case100
{
    public static string Number => "100";
    public static string Title => "列表转字典";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        // 场景 1：唯一键，直接 ToDictionary
        var pairs = new[] { ("apple", 3), ("banana", 5), ("cherry", 7) };
        var dict = pairs.ToDictionary(p => p.Item1, p => p.Item2);
        sb.AppendLine("1. ToDictionary（键唯一）：");
        foreach (var (k, v) in dict.OrderBy(kv => kv.Key)) sb.AppendLine($"   {k,-8} = {v}");

        sb.AppendLine();
        sb.AppendLine("2. 键存在重复时 ToDictionary 会抛 ArgumentException：");
        var dup = new[] { ("cat", 1), ("cat", 2), ("dog", 3) };
        try
        {
            _ = dup.ToDictionary(p => p.Item1, p => p.Item2);
        }
        catch (ArgumentException ex)
        {
            sb.AppendLine($"   {ex.GetType().Name}: {ex.Message}");
        }

        sb.AppendLine();
        sb.AppendLine("3. 键重复的解决方式 A：GroupBy 后聚合（同键求和 / 取最后 / 组成列表）：");
        var grouped = dup.GroupBy(p => p.Item1, p => p.Item2)
            .ToDictionary(g => g.Key, g => g.Sum());
        foreach (var (k, v) in grouped.OrderBy(kv => kv.Key)) sb.AppendLine($"   {k} → 求和 {v}");

        var takeLast = dup.GroupBy(p => p.Item1, p => p.Item2)
            .ToDictionary(g => g.Key, g => g.Last());
        foreach (var (k, v) in takeLast.OrderBy(kv => kv.Key)) sb.AppendLine($"   {k} → 取最后 {v}");

        sb.AppendLine();
        sb.AppendLine("4. 键重复的解决方式 B：用 ToLookup（一个键对应多个值）：");
        var lookup = dup.ToLookup(p => p.Item1, p => p.Item2);
        foreach (var g in lookup.OrderBy(g => g.Key))
            sb.AppendLine($"   {g.Key} → [{string.Join(", ", g)}]");
        sb.AppendLine($"   lookup[\"cat\"] 得到 [{string.Join(", ", lookup["cat"])}]（不会冲突）");

        sb.AppendLine();
        sb.AppendLine("5. 反向：字典转列表");
        var back = dict.Select(kv => (Key: kv.Key, Value: kv.Value)).ToList();
        sb.AppendLine($"   [{string.Join(", ", back.Select(p => $"{p.Key}:{p.Value}"))}]");

        sb.AppendLine();
        sb.AppendLine("6. 计数场景（最常见的列表转字典）：词频统计");
        string[] words = ["a", "b", "a", "c", "b", "a"];
        var freq = words.GroupBy(w => w).ToDictionary(g => g.Key, g => g.Count());
        foreach (var (w, c) in freq.OrderByDescending(kv => kv.Value))
            sb.AppendLine($"   {w} 出现 {c} 次");

        sb.AppendLine();
        sb.AppendLine("7. 分组场景：按首字母分组");
        var byFirst = words.Distinct().ToLookup(w => w[0]);
        foreach (var g in byFirst) sb.AppendLine($"   {g.Key} → [{string.Join(", ", g)}]");

        sb.AppendLine();
        sb.AppendLine("API 选择：");
        sb.AppendLine("  ToDictionary   键必须唯一，重复抛异常（最严格，适合数据契约明确的场景）");
        sb.AppendLine("  GroupBy+ToDict 键可重复，自己定义聚合规则（求和/取最后/取第一/计数）");
        sb.AppendLine("  ToLookup       键可重复且都要保留（一键对多值，像多值字典）");

        return sb.ToString().TrimEnd();
    }
}
