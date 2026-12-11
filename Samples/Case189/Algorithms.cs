using System.Diagnostics;
using System.Security.Cryptography;
using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 189 题 · 随机数
///
/// C# 里有两条完全不同的随机数路线，混用会出安全事故：
///
///   System.Random           —— 伪随机（PRNG）。快，可播种复现。**不可用于安全场景。**
///   RandomNumberGenerator   —— 密码学安全（CSPRNG）。慢一些，不可复现。令牌/盐/密钥必须用它。
///
/// 还有第三个容易忽略的点：<c>new Random()</c> 在 .NET Framework 时代用时钟播种，
/// 连续 new 出来会拿到完全相同的序列。.NET 6+ 改成了随机种子，并提供了
/// <c>Random.Shared</c> 这个线程安全的共享实例。
/// </summary>
public static class Case189
{
    /// <summary>用 Fisher-Yates 洗牌。注意从后往前遍历，第 i 个位置只跟 [0,i] 交换。</summary>
    public static void Shuffle<T>(T[] items, Random rng)
    {
        for (var i = items.Length - 1; i > 0; i--)
        {
            var j = rng.Next(i + 1);
            (items[i], items[j]) = (items[j], items[i]);
        }
    }

    /// <summary>常见的错误洗牌：每个元素跟随机位置交换。分布不均匀。</summary>
    public static void ShuffleNaive<T>(T[] items, Random rng)
    {
        for (var i = 0; i < items.Length; i++)
        {
            var j = rng.Next(items.Length);
            (items[i], items[j]) = (items[j], items[i]);
        }
    }

    /// <summary>统计每种排列出现次数，用来验证洗牌均匀性。</summary>
    private static Dictionary<string, int> PermutationCounts(int n, int rounds, Action<int[], Random> shuffle)
    {
        var rng = new Random(20240101);
        var counts = new Dictionary<string, int>();
        var buffer = new int[n];
        for (var r = 0; r < rounds; r++)
        {
            for (var i = 0; i < n; i++) buffer[i] = i;
            shuffle(buffer, rng);
            var key = string.Join(",", buffer);
            counts[key] = counts.GetValueOrDefault(key) + 1;
        }
        return counts;
    }

    public static void Run()
    {
        Show("── 1. 可复现的伪随机：同一个种子 → 同一个序列 ──");
        var a = new Random(42);
        var b = new Random(42);
        var seqA = Enumerable.Range(0, 8).Select(_ => a.Next(100)).ToArray();
        var seqB = Enumerable.Range(0, 8).Select(_ => b.Next(100)).ToArray();
        Show($"  种子 42 第一次：{string.Join(", ", seqA)}");
        Show($"  种子 42 第二次：{string.Join(", ", seqB)}");
        Show($"  两次完全一致：{seqA.SequenceEqual(seqB)}");
        Show("  这就是「可复现」——单元测试、模拟实验都靠它。");
        Show();

        Show("── 2. Random.Shared：线程安全，别再自己 new ──");
        Show($"  Random.Shared.Next() 三次：{Random.Shared.Next()}, {Random.Shared.Next()}, {Random.Shared.Next()}");
        Show("  .NET 6 之前每个线程要自己 new 一个 Random，或者加锁；");
        Show("  现在 Random.Shared 内部做了线程本地化，直接调用即可。");
        Show();

        Show("── 3. 各区间写法，容易写错的那几个 ──");
        var r = new Random(7);
        Show($"  Next()            → {r.Next()}（非负 int，上限 int.MaxValue-1）");
        Show($"  Next(10)          → {r.Next(10)}（[0, 10)，不含 10）");
        Show($"  Next(5, 10)       → {r.Next(5, 10)}（[5, 10)，不含 10）");
        Show($"  NextInt64()       → {r.NextInt64()}（long 区间）");
        Show($"  NextDouble()      → {r.NextDouble():F10}（[0.0, 1.0)）");
        Show($"  NextSingle()      → {r.NextSingle():F8}（float）");
        Show($"  NextBytes(buf)    → 直接填满字节数组");
        try
        {
            Show($"  Next(10, 10)      → {r.Next(10, 10)}  ← min == max，直接返回 min（不算异常）");
        }
        catch (ArgumentOutOfRangeException e)
        {
            Show($"  Next(10, 10)      → 抛 ArgumentOutOfRangeException：{e.Message}");
        }
        try
        {
            Show($"  Next(10, 5)       → {r.Next(10, 5)}");
        }
        catch (ArgumentOutOfRangeException)
        {
            Show($"  Next(10, 5)       → 抛 ArgumentOutOfRangeException ✓（min > max 才是真错）");
        }
        Show();

        Show("── 4. 取模偏差：Next() % n 不是均匀的 ──");
        // 用一个小范围演示：Next(1_000_000) % 3 的分布
        var rr = new Random(123);
        var buckets = new int[3];
        const int samples = 300_000;
        for (var i = 0; i < samples; i++) buckets[rr.Next(1_000_000) % 3]++;
        Show($"  Next(1_000_000) % 3，各桶 {samples / 3:N0} 期望：");
        for (var i = 0; i < 3; i++)
            Show($"    桶 {i}：{buckets[i],8:N0}  偏差 {(buckets[i] - samples / 3.0),+8:F0}");
        Show("  这个上限刚好能被 3 整除，所以看不出偏差。真正的坑在 MinValue..MaxValue 全区间：");
        Show("  int.MaxValue+1 = 2^31 不能被 3 整除，取模后低位数字概率略高。");
        Show("  正确做法：用 Next(0, n)（库内部做了无偏处理），不要自己 %。");
        Show();

        Show("── 5. 洗牌：Fisher-Yates vs 朴素交换 ──");
        const int rounds = 120_000;
        var good = PermutationCounts(3, rounds, Shuffle);
        var bad = PermutationCounts(3, rounds, ShuffleNaive);
        Show($"  3 个元素共 {6} 种排列，每种理论上应出现约 {rounds / 6:N0} 次：");
        Show();
        Show("  排列        Fisher-Yates        朴素交换");
        foreach (var key in new[] { "0,1,2", "0,2,1", "1,0,2", "1,2,0", "2,0,1", "2,1,0" })
        {
            var g = good.GetValueOrDefault(key);
            var b2 = bad.GetValueOrDefault(key);
            Show($"  {key,-10}  {g,8:N0} ({g * 100.0 / rounds,5:F2}%)  {b2,8:N0} ({b2 * 100.0 / rounds,5:F2}%)");
        }
        Show();
        var goodMaxDev = new[] { "0,1,2", "0,2,1", "1,0,2", "1,2,0", "2,0,1", "2,1,0" }
            .Max(k => Math.Abs(good.GetValueOrDefault(k) - rounds / 6.0)) / (rounds / 6.0) * 100;
        var badMaxDev = new[] { "0,1,2", "0,2,1", "1,0,2", "1,2,0", "2,0,1", "2,1,0" }
            .Max(k => Math.Abs(bad.GetValueOrDefault(k) - rounds / 6.0)) / (rounds / 6.0) * 100;
        Show($"  最大偏差：Fisher-Yates {goodMaxDev:F2}%，朴素交换 {badMaxDev:F2}%");
        Show("  朴素交换让 6 种排列的概率变成 4:5:5:5:5:4（不是 1:1:1:1:1:1），"
             + "大众点评式的「随机抽奖」如果写成这样，就是可以预测的。");
        Show();

        Show("── 6. 密码学安全随机：RandomNumberGenerator ──");
        var token = RandomNumberGenerator.GetBytes(16);
        Show($"  16 字节随机数（32 位十六进制）：{Convert.ToHexString(token)}");
        Show($"  再取一次：                    {Convert.ToHexString(RandomNumberGenerator.GetBytes(16))}");
        Show($"  6 位数字验证码：{RandomNumberGenerator.GetInt32(0, 1_000_000):D6}");
        Show($"  [10, 20) 之间的随机整数：{RandomNumberGenerator.GetInt32(10, 20)}");
        Show("  与 Random 的区别：");
        Show("    · 不可播种、不可复现（连种子都没有暴露给你）");
        Show("    · 从操作系统熵池取数（Windows 是 BCryptGenRandom）");
        Show("    · 速度慢约 10~100 倍，但每次只取几十字节，感知不到");
        Show();

        Show("── 7. 速度对比：差多少量级 ──");
        const int N = 1_000_000;
        var sw = Stopwatch.StartNew();
        var rnd = new Random(1);
        var acc = 0;
        for (var i = 0; i < N; i++) acc ^= rnd.Next();
        sw.Stop();
        var tPseudo = sw.Elapsed.TotalMilliseconds;

        sw.Restart();
        acc = 0;
        for (var i = 0; i < N; i++) acc ^= RandomNumberGenerator.GetInt32(int.MaxValue);
        sw.Stop();
        var tCrypto = sw.Elapsed.TotalMilliseconds;

        Show($"  Random.Next()                    {N:N0} 次：{tPseudo,8:F1} ms");
        Show($"  RandomNumberGenerator.GetInt32   {N:N0} 次：{tCrypto,8:F1} ms");
        Show($"  慢 {tCrypto / tPseudo:F1} 倍");
        Show($"  （防止 JIT 把循环优化掉，累加结果 {acc & 1}）");
        Show();

        Show("── 8. 常见错误：别用 Random 生成密码/令牌 ──");
        Show("  错误写法：");
        Show("    var token = new Random().Next().ToString(\"X8\");   // 只有 32 位，且可预测");
        Show("  正确写法：");
        Show("    var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));  // 256 位熵");
        Show("  判据很简单：这个东西猜出来会让别人占到便宜吗？会 → 必须 CSPRNG。");
        Show();

        Show("── 9. 概率抽样：加权随机 ──");
        // 按权重抽：A 50%、B 30%、C 20%
        string[] items = ["A", "B", "C"];
        double[] weights = [0.5, 0.3, 0.2];
        var cumulative = new double[weights.Length];
        var running = 0.0;
        for (var i = 0; i < weights.Length; i++) { running += weights[i]; cumulative[i] = running; }

        var picks = new int[items.Length];
        const int draws = 200_000;
        for (var i = 0; i < draws; i++)
        {
            var u = Random.Shared.NextDouble() * running;
            var idx = Array.FindIndex(cumulative, c => u < c);
            picks[idx < 0 ? items.Length - 1 : idx]++;
        }
        Show($"  权重 50% / 30% / 20%，抽 {draws:N0} 次：");
        for (var i = 0; i < items.Length; i++)
            Show($"    {items[i]}：实际 {picks[i] * 100.0 / draws,6:F2}%   期望 {weights[i] * 100,5:F1}%");
        Show("  做法是「累积分布 + 一次 uniform 采样」——O(n) 构建，O(log n) 二分查找。");
        Show();

        Show("── 10. 正态分布：Box-Muller 变换 ──");
        // 两个独立均匀分布 → 一个正态分布
        static double NextGaussian(Random rng)
        {
            // 避免 u1 = 0 导致 log(0) = -∞
            var u1 = 1.0 - rng.NextDouble();
            var u2 = rng.NextDouble();
            return Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2);
        }

        var g2 = new Random(99);
        var gauss = Enumerable.Range(0, 100_000).Select(_ => NextGaussian(g2)).ToArray();
        var mean = gauss.Average();
        var sd = Math.Sqrt(gauss.Select(x => (x - mean) * (x - mean)).Average());
        Show($"  抽 10 万个：均值 {mean:F4}（应≈0），标准差 {sd:F4}（应≈1）");
        var within1 = gauss.Count(x => Math.Abs(x) <= 1) * 100.0 / gauss.Length;
        var within2 = gauss.Count(x => Math.Abs(x) <= 2) * 100.0 / gauss.Length;
        var within3 = gauss.Count(x => Math.Abs(x) <= 3) * 100.0 / gauss.Length;
        Show($"  |x| ≤ 1：{within1:F2}%（理论 68.27%）");
        Show($"  |x| ≤ 2：{within2:F2}%（理论 95.45%）");
        Show($"  |x| ≤ 3：{within3:F2}%（理论 99.73%）");
        Show("  这就是「3σ 原则」的来历。Box-Muller 只要两次 uniform + 一个 log、一个 cos。");
        Show();

        Show("本题要点：");
        Show("  1. 要可复现（测试、模拟）→ new Random(seed)；要高并发共享 → Random.Shared。");
        Show("  2. 要安全（令牌、盐、验证码、抽奖）→ RandomNumberGenerator，绝不用 Random。");
        Show("  3. 取区间用 Next(min, max)，别自己 Next() % n——除非你确认 n 能整除值域。");
        Show("  4. 洗牌必须 Fisher-Yates（从后往前），朴素全区间交换有系统性偏差。");
    }
}
