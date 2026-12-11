using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 078 题 · 字典
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case078;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case078
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();
        var dict = new Dictionary<string, int>
        {
            ["apple"] = 3,
            ["banana"] = 5,
            ["cherry"] = 7,
        };

        ShowCaptured(sb, "初始字典：");
        foreach (var (k, v) in dict)
        ShowCaptured(sb, $"  {k,-8} = {v}");

        ShowCaptured(sb);
        ShowCaptured(sb, "1. 取值两种写法：");
        ShowCaptured(sb, $"   dict[\"apple\"]           = {dict["apple"]}   ← 键不存在会抛 KeyNotFoundException");
        if (dict.TryGetValue("banana", out var bv))
            ShowCaptured(sb, $"   TryGetValue(\"banana\")  = true, {bv}   ← 推荐");

        try
        {
            _ = dict["durian"];
        }
        catch (KeyNotFoundException)
        {
            ShowCaptured(sb, "   dict[\"durian\"]          → KeyNotFoundException（生产事故高发点）");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "2. 安全取默认值：");
        ShowCaptured(sb, $"   CollectionsMarshal.GetValueRefOrNullRef 不适用（值为 0 无法区分）");
        ShowCaptured(sb, $"   dict.GetValueOrDefault(\"durian\")        = {dict.GetValueOrDefault("durian")}（不抛，返回 0）");
        ShowCaptured(sb, $"   dict.GetValueOrDefault(\"durian\", -1)    = {dict.GetValueOrDefault("durian", -1)}");

        ShowCaptured(sb);
        ShowCaptured(sb, "3. 加与覆盖：");
        dict.Add("durian", 2);
        ShowCaptured(sb, $"   Add(\"durian\", 2)            → 键不存在才加，已存在会抛 ArgumentException");
        dict["durian"] = 4;
        ShowCaptured(sb, $"   dict[\"durian\"] = 4          → 索引器赋值，无论存在与否都写入（现在 {dict["durian"]}）");

        try
        {
            dict.Add("durian", 9);
        }
        catch (ArgumentException)
        {
            ShowCaptured(sb, "   重复 Add 同一键           → ArgumentException");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "4. 遍历时改字典：");
        try
        {
            foreach (var k in dict.Keys)
                if (k == "apple") dict.Remove(k);
        }
        catch (InvalidOperationException)
        {
            ShowCaptured(sb, "   遍历 Keys 时 Remove → InvalidOperationException");
        }
        var toRemove = dict.Where(kv => kv.Value < 5).Select(kv => kv.Key).ToList();
        foreach (var k in toRemove) dict.Remove(k);
        ShowCaptured(sb, $"   先收集键再删 → 剩下 [{string.Join(", ", dict.Keys)}]");

        ShowCaptured(sb);
        ShowCaptured(sb, "5. 排序输出：");
        foreach (var (k, v) in dict.OrderBy(kv => kv.Key, StringComparer.Ordinal))
            ShowCaptured(sb, $"   {k,-8} = {v}");

        ShowCaptured(sb);
        ShowCaptured(sb, "6. 并发场景：Dictionary 非线程安全，多线程必须用 ConcurrentDictionary；");
        ShowCaptured(sb, "   后者提供 GetOrAdd / AddOrUpdate 的原子操作，普通字典要自己加锁。");
    }
}
