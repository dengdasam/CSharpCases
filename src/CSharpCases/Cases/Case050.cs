using System.Security.Cryptography;

namespace CSharpCases.Cases;

/// <summary>
/// 050 随机数：生成随机数。
/// 教学点：.NET 6+ 用 Random.Shared（线程安全、免 new）；老代码 `new Random()` 在循环里连建
/// 会因时间种子相同而重复；加密安全用 RandomNumberGenerator。
/// </summary>
public static class Case050
{
    public static string Number => "050";
    public static string Title => "随机数";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        // 1. Random.Shared：推荐
        sb.AppendLine("1. Random.Shared（线程安全，进程唯一实例）：");
        sb.AppendLine("   10 个 1~100 随机数：" + string.Join(", ", Enumerable.Range(0, 10).Select(_ => Random.Shared.Next(1, 101))));

        // 2. 区间语义：Next(min, max) 是左闭右开
        sb.AppendLine();
        sb.AppendLine("2. Next 的区间语义（左闭右开，这是最常见的差一错误）：");
        var narrow = Enumerable.Range(0, 2000).Select(_ => Random.Shared.Next(1, 7)).ToList();
        sb.AppendLine($"   Next(1, 7) 2000 次 → 最小值 {narrow.Min()}，最大值 {narrow.Max()}（永远取不到 7）");
        sb.AppendLine($"   想含 7 要写 Next(1, 8)");

        // 3. 老写法陷阱：同一毫秒内 new Random() 会拿到相同种子
        sb.AppendLine();
        sb.AppendLine("3. 陷阱：循环里 new Random() 会重复");
        var bad = new List<int>();
        for (var i = 0; i < 5; i++) bad.Add(new Random().Next(1000));   // 极端快的循环
        sb.AppendLine($"   new Random().Next(1000) × 5 = [{string.Join(", ", bad)}]  ← 有重复风险");
        sb.AppendLine($"   改用共享实例 = [{string.Join(", ", Enumerable.Range(0, 5).Select(_ => Random.Shared.Next(1000)))}]");

        // 4. 加密安全随机
        sb.AppendLine();
        sb.AppendLine("4. 加密安全随机（令牌/密码/盐值必须用这个）：");
        var bytes = RandomNumberGenerator.GetBytes(8);
        sb.AppendLine($"   RandomNumberGenerator.GetBytes(8) = {Convert.ToHexString(bytes)}");
        sb.AppendLine($"   GetInt32(1000) = {RandomNumberGenerator.GetInt32(1000)}");

        // 5. 洗牌
        sb.AppendLine();
        sb.AppendLine("5. Fisher-Yates 洗牌：");
        var deck = Enumerable.Range(1, 10).ToList();
        Shuffle(deck);
        sb.AppendLine($"   1~10 洗牌结果：{string.Join(", ", deck)}");
        sb.AppendLine($"   LINQ 也有 Random.Shared.Shuffle / GetItems（.NET 8+）");

        // 6. 可复现：固定种子
        sb.AppendLine();
        sb.AppendLine("6. 固定种子可复现（单元测试常用）：");
        sb.AppendLine($"   new Random(42).Next(100) 两次 → {new Random(42).Next(100)}, {new Random(42).Next(100)}（相同）");

        return sb.ToString().TrimEnd();
    }

    internal static void Shuffle<T>(List<T> list)
    {
        for (var i = list.Count - 1; i > 0; i--)
        {
            var j = Random.Shared.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}
