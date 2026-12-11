using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 100 题 · 列表转字典
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case100;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case100
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        // 场景 1：唯一键，直接 ToDictionary
        var pairs = new[] { ("apple", 3), ("banana", 5), ("cherry", 7) };
        var dict = pairs.ToDictionary(p => p.Item1, p => p.Item2);
        ShowCaptured(sb, "1. ToDictionary（键唯一）：");
        foreach (var (k, v) in dict.OrderBy(kv => kv.Key))
        ShowCaptured(sb, $"   {k,-8} = {v}");

        ShowCaptured(sb);
        ShowCaptured(sb, "2. 键存在重复时 ToDictionary 会抛 ArgumentException：");
        var dup = new[] { ("cat", 1), ("cat", 2), ("dog", 3) };
        try
        {
            _ = dup.ToDictionary(p => p.Item1, p => p.Item2);
        }
        catch (ArgumentException ex)
        {
            ShowCaptured(sb, $"   {ex.GetType().Name}: {ex.Message}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "3. 键重复的解决方式 A：GroupBy 后聚合（同键求和 / 取最后 / 组成列表）：");
        var grouped = dup.GroupBy(p => p.Item1, p => p.Item2)
            .ToDictionary(g => g.Key, g => g.Sum());
        foreach (var (k, v) in grouped.OrderBy(kv => kv.Key))
        ShowCaptured(sb, $"   {k} → 求和 {v}");

        var takeLast = dup.GroupBy(p => p.Item1, p => p.Item2)
            .ToDictionary(g => g.Key, g => g.Last());
        foreach (var (k, v) in takeLast.OrderBy(kv => kv.Key))
        ShowCaptured(sb, $"   {k} → 取最后 {v}");

        ShowCaptured(sb);
        ShowCaptured(sb, "4. 键重复的解决方式 B：用 ToLookup（一个键对应多个值）：");
        var lookup = dup.ToLookup(p => p.Item1, p => p.Item2);
        foreach (var g in lookup.OrderBy(g => g.Key))
            ShowCaptured(sb, $"   {g.Key} → [{string.Join(", ", g)}]");
        ShowCaptured(sb, $"   lookup[\"cat\"] 得到 [{string.Join(", ", lookup["cat"])}]（不会冲突）");

        ShowCaptured(sb);
        ShowCaptured(sb, "5. 反向：字典转列表");
        var back = dict.Select(kv => (Key: kv.Key, Value: kv.Value)).ToList();
        ShowCaptured(sb, $"   [{string.Join(", ", back.Select(p => $"{p.Key}:{p.Value}"))}]");

        ShowCaptured(sb);
        ShowCaptured(sb, "6. 计数场景（最常见的列表转字典）：词频统计");
        string[] words = ["a", "b", "a", "c", "b", "a"];
        var freq = words.GroupBy(w => w).ToDictionary(g => g.Key, g => g.Count());
        foreach (var (w, c) in freq.OrderByDescending(kv => kv.Value))
            ShowCaptured(sb, $"   {w} 出现 {c} 次");

        ShowCaptured(sb);
        ShowCaptured(sb, "7. 分组场景：按首字母分组");
        var byFirst = words.Distinct().ToLookup(w => w[0]);
        foreach (var g in byFirst)
        ShowCaptured(sb, $"   {g.Key} → [{string.Join(", ", g)}]");

        ShowCaptured(sb);
        ShowCaptured(sb, "API 选择：");
        ShowCaptured(sb, "  ToDictionary   键必须唯一，重复抛异常（最严格，适合数据契约明确的场景）");
        ShowCaptured(sb, "  GroupBy+ToDict 键可重复，自己定义聚合规则（求和/取最后/取第一/计数）");
        ShowCaptured(sb, "  ToLookup       键可重复且都要保留（一键对多值，像多值字典）");
    }
}
