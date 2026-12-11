using System.Globalization;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 002 题 · 个税计算
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case002;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case002
{
    private sealed record Bracket(decimal Upper, decimal Rate, decimal QuickDeduction);

    private static readonly Bracket[] Table =
    [
        new(36_000m, 0.03m, 0m),
        new(144_000m, 0.10m, 2_520m),
        new(300_000m, 0.20m, 16_920m),
        new(420_000m, 0.25m, 31_920m),
        new(660_000m, 0.30m, 52_920m),
        new(960_000m, 0.35m, 85_920m),
        new(decimal.MaxValue, 0.45m, 181_920m),
    ];

    public static void Run()
    {
        var sb = new System.Text.StringBuilder();
        ShowCaptured(sb, "年度应纳税所得额 → 个税（起征点已扣除）");

        foreach (var taxable in new[] { 30_000m, 100_000m, 200_000m, 500_000m, 1_200_000m })
        {
            var byIf = ByIfElse(taxable);
            var byTable = ByTable(taxable);
            var rate = RateOf(taxable);
            ShowCaptured(sb, $"{taxable,12:N0} 元 → 税率 {rate:P0}  个税 {byTable,10:N2} 元  （if 版 {byIf:N2}，一致={byIf == byTable}）");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "注意：应纳税所得额不含 6 万元年度起征点与专项附加扣除。");
    }

    /// <summary>最直白的阶梯写法，逐级判断。</summary>
        private static decimal ByIfElse(decimal taxable)
        {
            if (taxable <= 36_000m) return taxable * 0.03m;
            if (taxable <= 144_000m) return taxable * 0.10m - 2_520m;
            if (taxable <= 300_000m) return taxable * 0.20m - 16_920m;
            if (taxable <= 420_000m) return taxable * 0.25m - 31_920m;
            if (taxable <= 660_000m) return taxable * 0.30m - 52_920m;
            if (taxable <= 960_000m) return taxable * 0.35m - 85_920m;
            return taxable * 0.45m - 181_920m;
        }

    /// <summary>查表写法：找到第一个上界大于 taxable 的档，扩展性更好。</summary>
        private static decimal ByTable(decimal taxable)
        {
            foreach (var b in Table)
                if (taxable <= b.Upper)
                    return Math.Round(taxable * b.Rate - b.QuickDeduction, 2, MidpointRounding.AwayFromZero);
            return 0m;
        }

    private static decimal RateOf(decimal taxable) =>
            Table.First(b => taxable <= b.Upper).Rate;

    internal static decimal Tax(decimal taxable) => ByTable(taxable);

    internal static string Format(decimal value) => value.ToString("N2", CultureInfo.InvariantCulture);
}
