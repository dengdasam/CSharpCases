namespace CSharpCases.Cases;

/// <summary>
/// 080 猴子分桃：5 只猴子分桃，每只拿走一份并多扔一个，求最少桃子数。
/// 教学点：逆推公式 x = (x-1) * n / (n-1) 的整数约束；
/// 与其枚举试错，不如用 long 一路逆推，避免溢出。
/// </summary>
public static class Case080
{
    public static string Number => "080";
    public static string Title => "猴子分桃";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        foreach (var monkeys in new[] { 3, 5, 7 })
        {
            var total = MinPeaches(monkeys);
            sb.AppendLine($"{monkeys} 只猴子 → 最少桃子 {total}");
            sb.AppendLine($"  正向验证：{Verify(monkeys, total)}");
            sb.AppendLine();
        }

        sb.AppendLine("经典 5 猴版答案是 3121：");
        sb.AppendLine($"  {Verify(5, 3121)}");
        sb.AppendLine();
        sb.AppendLine("公式：设最后剩 r 个，则第 i 只猴子面对的数量 = r * n / (n-1) + 1");
        sb.AppendLine("      从 r = n-1 起试，保证每一步都整除。");
        return sb.ToString().TrimEnd();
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
