namespace CSharpCases.Cases;

/// <summary>
/// 045 求和：对一组数求和。
/// 教学点：Enumerable.Sum 的溢出行为（checked 会抛、unchecked 会静默回绕）、
/// 大数用 long/BigInteger、以及 Aggregate 做自定义累加。
/// </summary>
public static class Case045
{
    public static string Number => "045";
    public static string Title => "求和";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        int[] nums = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
        sb.AppendLine($"数据：{string.Join(" + ", nums)}");
        sb.AppendLine();

        sb.AppendLine($"Enumerable.Sum()：        {nums.Sum()}");
        sb.AppendLine($"手写 for 累加：            {SumByLoop(nums)}");
        sb.AppendLine($"Aggregate：               {nums.Aggregate((acc, x) => acc + x)}");
        sb.AppendLine($"Aggregate 带初值：        {nums.Aggregate(100, (acc, x) => acc + x)}（从 100 起加）");
        sb.AppendLine($"Range(1,10).Sum()：       {Enumerable.Range(1, 10).Sum()}");
        sb.AppendLine();

        // 溢出：int 在 unchecked 下静默回绕
        var big = Enumerable.Repeat(int.MaxValue, 3).ToArray();
        sb.AppendLine($"溢出演示：3 个 int.MaxValue 相加");
        sb.AppendLine($"  未检查的 int 累加：{big.Aggregate(0, (acc, x) => unchecked(acc + x))}   ← 3×2147483647 溢出后回绕成正数，静默出错");
        sb.AppendLine("  说明：Enumerable.Sum 内部是 checked 的，溢出会直接抛 OverflowException；");
        sb.AppendLine("        这里用 unchecked 手写同样的加法，演示「不检查时」会发生什么。");
        sb.AppendLine($"  先转 long 再 Sum：      {big.Sum(x => (long)x)}   ← 正确");

        try
        {
            _ = big.Sum();   // Enumerable.Sum 是 checked 的
            sb.AppendLine("  Enumerable.Sum 未抛异常");
        }
        catch (OverflowException)
        {
            sb.AppendLine("  Enumerable.Sum 抛 OverflowException（LINQ 的 Sum 默认 checked，这点和手写累加相反）");
        }

        try
        {
            var checkedSum = 0;
            foreach (var x in big) checkedSum = checked(checkedSum + x);
            sb.AppendLine($"  checked 块：{checkedSum}");
        }
        catch (OverflowException)
        {
            sb.AppendLine("  checked 块：抛 OverflowException（把溢出变成显式错误）");
        }

        sb.AppendLine();
        sb.AppendLine($"大数求和（1000 个 1000000000 相加）：{Enumerable.Repeat(1_000_000_000L, 1000).Sum()}，用 long 才装得下");
        return sb.ToString().TrimEnd();
    }

    internal static long SumByLoop(int[] data)
    {
        long sum = 0;
        foreach (var x in data) sum += x;
        return sum;
    }
}
