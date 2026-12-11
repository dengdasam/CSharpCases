using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 020 题 · 高空抛物
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case020;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case020
{
    private const double InitialHeight = 100.0;

    private const double BounceRatio = 0.5;

    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        var (distance, lastBounce) = Simulate(10);
        ShowCaptured(sb, $"初始高度 {InitialHeight} m，每次反弹回上一半：");
        ShowCaptured(sb, $"  第 10 次落地时共经过 {distance:F6} m");
        ShowCaptured(sb, $"  第 10 次反弹高度   {lastBounce:F6} m");
        ShowCaptured(sb);

        ShowCaptured(sb, "逐次累加明细（落地次数 / 本次下落高度 / 累计路程 / 本次反弹高度）：");
        double h = InitialHeight, total = InitialHeight;
        for (var i = 1; i <= 10; i++)
        {
            var bounce = h * BounceRatio;
            ShowCaptured(sb, $"  {i,2}   {h,14:F6}   {total,16:F6}   {bounce,14:F6}");
            total += bounce * 2;   // 下次落地要多走「上去 + 下来」
            h = bounce;
        }

        ShowCaptured(sb);
        // 闭式解：落地 n 次的总路程 = H + 2H(1 - (1/2)^(n-1))
        const int n = 10;
        var closed = InitialHeight + 2 * InitialHeight * (1 - Math.Pow(BounceRatio, n - 1));
        ShowCaptured(sb, $"闭式解校验：H + 2H(1 - 2^-(n-1)) = {closed:F6} m，与模拟一致 {Math.Abs(closed - distance) < 1e-9}");

        ShowCaptured(sb);
        ShowCaptured(sb, "口径提醒：若问「第 10 次落地后还能弹多高」是 "
                      + $"{lastBounce:F6} m；若问「到第 10 次落地总共走了多远」，第 10 次的反弹路程不计入。");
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
