using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 045 题 · 求和
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case045;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case045
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        int[] nums = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
        ShowCaptured(sb, $"数据：{string.Join(" + ", nums)}");
        ShowCaptured(sb);

        ShowCaptured(sb, $"Enumerable.Sum()：        {nums.Sum()}");
        ShowCaptured(sb, $"手写 for 累加：            {SumByLoop(nums)}");
        ShowCaptured(sb, $"Aggregate：               {nums.Aggregate((acc, x) => acc + x)}");
        ShowCaptured(sb, $"Aggregate 带初值：        {nums.Aggregate(100, (acc, x) => acc + x)}（从 100 起加）");
        ShowCaptured(sb, $"Range(1,10).Sum()：       {Enumerable.Range(1, 10).Sum()}");
        ShowCaptured(sb);

        // 溢出：int 在 unchecked 下静默回绕
        var big = Enumerable.Repeat(int.MaxValue, 3).ToArray();
        ShowCaptured(sb, $"溢出演示：3 个 int.MaxValue 相加");
        ShowCaptured(sb, $"  未检查的 int 累加：{big.Aggregate(0, (acc, x) => unchecked(acc + x))}   ← 3×2147483647 溢出后回绕成正数，静默出错");
        ShowCaptured(sb, "  说明：Enumerable.Sum 内部是 checked 的，溢出会直接抛 OverflowException；");
        ShowCaptured(sb, "        这里用 unchecked 手写同样的加法，演示「不检查时」会发生什么。");
        ShowCaptured(sb, $"  先转 long 再 Sum：      {big.Sum(x => (long)x)}   ← 正确");

        try
        {
            _ = big.Sum();   // Enumerable.Sum 是 checked 的
            ShowCaptured(sb, "  Enumerable.Sum 未抛异常");
        }
        catch (OverflowException)
        {
            ShowCaptured(sb, "  Enumerable.Sum 抛 OverflowException（LINQ 的 Sum 默认 checked，这点和手写累加相反）");
        }

        try
        {
            var checkedSum = 0;
            foreach (var x in big) checkedSum = checked(checkedSum + x);
            ShowCaptured(sb, $"  checked 块：{checkedSum}");
        }
        catch (OverflowException)
        {
            ShowCaptured(sb, "  checked 块：抛 OverflowException（把溢出变成显式错误）");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, $"大数求和（1000 个 1000000000 相加）：{Enumerable.Repeat(1_000_000_000L, 1000).Sum()}，用 long 才装得下");
    }

    internal static long SumByLoop(int[] data)
        {
            long sum = 0;
            foreach (var x in data) sum += x;
            return sum;
        }
}
