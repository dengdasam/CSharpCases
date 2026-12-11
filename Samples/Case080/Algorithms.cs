using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 080 题 · 猴子分桃
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case080;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case080
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        foreach (var monkeys in new[] { 3, 5, 7 })
        {
            var total = MinPeaches(monkeys);
            ShowCaptured(sb, $"{monkeys} 只猴子 → 最少桃子 {total}");
            ShowCaptured(sb, $"  正向验证：{Verify(monkeys, total)}");
            ShowCaptured(sb);
        }

        ShowCaptured(sb, "经典 5 猴版答案是 3121：");
        ShowCaptured(sb, $"  {Verify(5, 3121)}");
        ShowCaptured(sb);
        ShowCaptured(sb, "公式：设最后剩 r 个，则第 i 只猴子面对的数量 = r * n / (n-1) + 1");
        ShowCaptured(sb, "      从 r = n-1 起试，保证每一步都整除。");
    }

    /// <summary>从最后剩余 n-1 开始逆推，直到每一步都整除。</summary>
        internal static long MinPeaches(int monkeys)
        {
            for (long remain = monkeys - 1; ; remain += monkeys - 1)
            {
                var x = remain;
                var ok = true;
                for (var i = 0; i < monkeys; i++)
                {
                    if ((x * monkeys) % (monkeys - 1) != 0) { ok = false; break; }
                    x = x * monkeys / (monkeys - 1) + 1;
                }
                if (ok) return x;
            }
        }

    /// <summary>正向模拟，验证每只猴子都能整分。</summary>
        internal static string Verify(int monkeys, long total)
        {
            var x = total;
            var trace = new List<long>();
            for (var i = 1; i <= monkeys; i++)
            {
                if ((x - 1) % monkeys != 0) return $"✗ 第 {i} 只猴子时 {x} 无法整分";
                var taken = (x - 1) / monkeys;
                x = x - taken - 1;
                trace.Add(taken);
            }
            return $"✓ 每只各拿 [{string.Join(", ", trace)}]，最后剩 {x}";
        }
}
