namespace CSharpCases.Cases;

/// <summary>
/// 020 高空抛物：球从 100 米自由落下，每次反弹回原高度一半，
/// 求第 10 次落地时共经过多少米、第 10 次反弹多高。
/// 教学点：浮点累加的口径陷阱——「第 10 次落地经过的路程」不含第 10 次反弹；
/// double 输出需限制小数位，否则会看到 299.60937500000003 这类尾巴。
/// </summary>
public static class Case020
{
    public static string Number => "020";
    public static string Title => "高空抛物";

    private const double InitialHeight = 100.0;
    private const double BounceRatio = 0.5;

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        var (distance, lastBounce) = Simulate(10);
        sb.AppendLine($"初始高度 {InitialHeight} m，每次反弹回上一半：");
        sb.AppendLine($"  第 10 次落地时共经过 {distance:F6} m");
        sb.AppendLine($"  第 10 次反弹高度   {lastBounce:F6} m");
        sb.AppendLine();

        sb.AppendLine("逐次累加明细（落地次数 / 本次下落高度 / 累计路程 / 本次反弹高度）：");
        double h = InitialHeight, total = InitialHeight;
        for (var i = 1; i <= 10; i++)
        {
            var bounce = h * BounceRatio;
            sb.AppendLine($"  {i,2}   {h,14:F6}   {total,16:F6}   {bounce,14:F6}");
            total += bounce * 2;   // 下次落地要多走「上去 + 下来」
            h = bounce;
        }

        sb.AppendLine();
        // 闭式解：落地 n 次的总路程 = H + 2H(1 - (1/2)^(n-1))
        const int n = 10;
        var closed = InitialHeight + 2 * InitialHeight * (1 - Math.Pow(BounceRatio, n - 1));
        sb.AppendLine($"闭式解校验：H + 2H(1 - 2^-(n-1)) = {closed:F6} m，与模拟一致 {Math.Abs(closed - distance) < 1e-9}");

        sb.AppendLine();
        sb.AppendLine("口径提醒：若问「第 10 次落地后还能弹多高」是 "
                      + $"{lastBounce:F6} m；若问「到第 10 次落地总共走了多远」，第 10 次的反弹路程不计入。");
        return sb.ToString().TrimEnd();
    }

    /// <summary>返回（第 n 次落地总路程，第 n 次反弹高度）。</summary>
    internal static (double Distance, double Bounce) Simulate(int times)
    {
        double h = InitialHeight;
        double total = InitialHeight;   // 第一次落地
        for (var i = 1; i < times; i++)
        {
            h *= BounceRatio;
            total += h * 2;
        }
        return (total, h * BounceRatio);
    }
}
