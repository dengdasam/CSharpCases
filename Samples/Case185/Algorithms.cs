using System.Text;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 185 题 · 数学函数
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case185;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case185
{
    public static void Run()
    {
        var sb = new StringBuilder();

        ShowCaptured(sb, "── 1. Math.Round 默认不是四舍五入 ──");
        ShowCaptured(sb, $"    {Pad("输入", 12)}{Pad("Math.Round(x)", 18)}{Pad("Round(x, MidpointRounding.AwayFromZero)", 42)}差异");
        foreach (var x in new[] { 0.5, 1.5, 2.5, 3.5, -0.5, -1.5, -2.5 })
        {
            var banker = Math.Round(x);
            var away = Math.Round(x, MidpointRounding.AwayFromZero);
            ShowCaptured(sb, $"    {Pad(x.ToString("F1"), 12)}{Pad(banker.ToString("F0"), 18)}{Pad(away.ToString("F0"), 42)}{(banker == away ? "—" : "**不同**")}");
        }
        ShowCaptured(sb);
        ShowCaptured(sb, "  **默认是「银行家舍入」（Banker's Rounding）：恰好在 .5 时舍入到最近的偶数。**");
        ShowCaptured(sb, "  所以 `Math.Round(2.5)` = **2**（不是 3）、`Math.Round(3.5)` = **4**。");
        ShowCaptured(sb, "  这不是 bug——统计上它更「公平」（.5 一半进一半舍，不累积偏差），");
        ShowCaptured(sb, "  IEEE 754 和银行系统都用这个。**但财务软件里几乎一定要用 `AwayFromZero`。**");
        ShowCaptured(sb);
        ShowCaptured(sb, "  四种 `MidpointRounding` 模式对 2.5 / 3.5 的效果：");
        ShowCaptured(sb, $"    {Pad("模式", 22)}{Pad("2.5", 10)}{Pad("3.5", 10)}{Pad("-2.5", 10)}说明");
        foreach (var mode in Enum.GetValues<MidpointRounding>())
        {
            ShowCaptured(sb, $"    {Pad(mode.ToString(), 22)}{Pad(Math.Round(2.5, mode).ToString("F0"), 10)}{Pad(Math.Round(3.5, mode).ToString("F0"), 10)}{Pad(Math.Round(-2.5, mode).ToString("F0"), 10)}{DescribeMidpoint(mode)}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. double vs decimal：传说和实测 ──");
        var amountDouble = 2.675;
        var amountDecimal = 2.675m;
        ShowCaptured(sb, "  网上流传最广的例子是「2.675 保留两位，double 给你 2.67，decimal 给你 2.68」。");
        ShowCaptured(sb, "  **本题实测：在 .NET 10 上两者都返回 2.68**——这个传说已经过时了。");
        ShowCaptured(sb, $"    Math.Round(2.675, 2)      → {Math.Round(amountDouble, 2):F2}（double）");
        ShowCaptured(sb, $"    Math.Round(2.675m, 2)     → {Math.Round(amountDecimal, 2):F2}（decimal）");
        ShowCaptured(sb);
        ShowCaptured(sb, "  但**底层的差别依然真实存在**，只是 `Math.Round` 的实现替你吸收了一部分：");
        ShowCaptured(sb, $"    2.675 的 double 精确值（G17）→ {amountDouble:G17}");
        ShowCaptured(sb, $"    2.675m 的 decimal 精确值      → {amountDecimal}");
        ShowCaptured(sb, $"    (decimal)2.675 转回来         → {(decimal)amountDouble}");
        ShowCaptured(sb, "  double 里存的是 2.67499999999999982...，`Math.Round` 会用「十进制最接近值」的规则");
        ShowCaptured(sb, "  把它判成 2.675，所以你看到的是对的——**但这不是 double 精确，是 Round 在补锅**。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  真正的差别在**运算**上，一旦不是「单纯舍入」就立刻显形：");
        ShowCaptured(sb, $"    2.675 * 100（double）  = {amountDouble * 100:R}");
        ShowCaptured(sb, $"    2.675m * 100（decimal）= {amountDecimal * 100}");
        ShowCaptured(sb, "  这里 double 恰好也没错，但换成 0.1 + 0.2 就开始了（见第 7 节）。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  多组数据实测（保留两位，两种类型对比）：");
        ShowCaptured(sb, $"    {Pad("输入", 12)}{Pad("double", 14)}{Pad("decimal", 14)}是否一致");
        foreach (var x in new[] { 1.005, 2.675, 8.965, 0.125, 1.115, 4.005 })
        {
            var dr = Math.Round(x, 2);
            var mr = Math.Round((decimal)x, 2);
            ShowCaptured(sb, $"    {Pad(x.ToString("F3"), 12)}{Pad(dr.ToString("F2"), 14)}{Pad(mr.ToString("F2"), 14)}{(dr == (double)mr ? "✔" : "✘")}");
        }
        ShowCaptured(sb);
        ShowCaptured(sb, "  **所以结论要说得更精确：**");
        ShowCaptured(sb, "    · 「Math.Round(double) 一定会算错」——过时说法，本题范围内它都对；");
        ShowCaptured(sb, "    · 「金融计算该用 decimal」——**依然成立**，但理由不是 Round，而是");
        ShowCaptured(sb, "      加减乘除的累积误差、`==` 比较、以及与数据库 `decimal` 之间来回转换的精度损失。");
        ShowCaptured(sb, "    · 一句话：**别拿过去的知识当现在的结论，也别因为一个例子被修好了就放松警惕**。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. Abs / Floor / Ceiling / Truncate 的边界 ──");
        ShowCaptured(sb, $"    {Pad("表达式", 34)}{Pad("结果", 18)}说明");
        foreach (var (expr, result, note) in new[]
                 {
                     ("Math.Abs(-5)", Math.Abs(-5).ToString(), "正常"),
                     ("Math.Abs(int.MinValue)", SafeAbsInt(int.MinValue), "**抛 OverflowException**"),
                     ("Math.Abs(long.MinValue)", SafeAbsLong(long.MinValue), "**也抛**"),
                     ("Math.Abs(double.MinValue)", Math.Abs(double.MinValue).ToString("E2"), "double 不抛"),
                     ("Math.Abs(double.NaN)", Math.Abs(double.NaN).ToString(), "NaN 原样返回"),
                     ("Math.Abs(double.NegativeInfinity)", Math.Abs(double.NegativeInfinity).ToString(), "变正无穷"),
                 })
        {
            ShowCaptured(sb, $"    {Pad(expr, 34)}{Pad(result, 18)}{note}");
        }
        ShowCaptured(sb);
        ShowCaptured(sb, "  **`Math.Abs(int.MinValue)` 会抛异常**——因为 `-int.MinValue` 超出 int 范围。");
        ShowCaptured(sb, "  这个 bug 经典到有名字（abs(INT_MIN) UB）。实际场景：算「两个金额之差」时");
        ShowCaptured(sb, "  如果差恰好是 `int.MinValue`（约 -21 亿），程序直接崩。修法是**先转 long 再 Abs**。");
        ShowCaptured(sb);
        ShowCaptured(sb, $"    {Pad("表达式", 26)}{Pad("结果", 16)}{Pad("对 -2.5 的行为", 0)}");
        foreach (var (name, fn) in new (string, Func<double, double>)[]
                 {
                     ("Math.Floor", Math.Floor),
                     ("Math.Ceiling", Math.Ceiling),
                     ("Math.Truncate", Math.Truncate),
                     ("Math.Round", x => Math.Round(x)),
                     ("Math.Round(AwayFromZero)", x => Math.Round(x, MidpointRounding.AwayFromZero)),
                 })
        {
            ShowCaptured(sb, $"    {Pad(name, 26)}{Pad(fn(-2.5).ToString("F0"), 16)}（也看 +2.5 → {fn(2.5):F0}）");
        }
        ShowCaptured(sb);
        ShowCaptured(sb, "  **注意 `Truncate` 和 `Floor` 在负数上完全不同**：");
        ShowCaptured(sb, "  `Truncate(-2.5)` = -2（朝零截断）、`Floor(-2.5)` = -3（朝负无穷）——");
        ShowCaptured(sb, "  「取整」这个词在中文里含义模糊，写代码时必须明确是「向零」还是「向下」。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 整数运算的三个必踩坑 ──");
        ShowCaptured(sb, $"    {Pad("表达式", 34)}{Pad("结果", 20)}说明");
        ShowCaptured(sb, $"    {Pad("7 / 2", 34)}{Pad((7 / 2).ToString(), 20)}int 除法，**丢掉小数**");
        ShowCaptured(sb, $"    {Pad("7 / 2.0", 34)}{Pad((7 / 2.0).ToString("F2"), 20)}有 double 就浮点除");
        ShowCaptured(sb, $"    {Pad("7 % 3", 34)}{Pad((7 % 3).ToString(), 20)}正常");
        ShowCaptured(sb, $"    {Pad("-7 % 3", 34)}{Pad((-7 % 3).ToString(), 20)}**C# 取余结果符号跟被除数**");
        ShowCaptured(sb, $"    {Pad("-7 / 3", 34)}{Pad((-7 / 3).ToString(), 20)}向零截断，不是向下取整");
        ShowCaptured(sb, $"    {Pad("Math.DivRem(7, 3)", 34)}{Pad(Math.DivRem(7, 3).ToString(), 20)}一次算商和余（元组）");
        ShowCaptured(sb, $"    {Pad("int.MaxValue + 1 (unchecked)", 34)}{Pad(unchecked(int.MaxValue + 1).ToString(), 20)}**静默回绕成负数**");
        ShowCaptured(sb);
        ShowCaptured(sb, "  ⚠ `-7 % 3 == -1` 而不是 2——**C# 的 `%` 是「余数」（remainder），不是「模」（modulo）**。");
        ShowCaptured(sb, "  要得到数学意义上的模（结果恒非负），得写 `((x % m) + m) % m`：");
        ShowCaptured(sb, $"    (({(-7 % 3)} + 3) % 3) = {((-7 % 3) + 3) % 3}");
        ShowCaptured(sb, "  做哈希、环形数组索引（`index = (index - 1) % size`）时这是必踩的坑。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 指数、对数、幂的边界 ──");
        ShowCaptured(sb, $"    {Pad("表达式", 28)}{Pad("结果", 22)}说明");
        foreach (var (expr, value, note) in new[]
                 {
                     ("Math.Pow(2, 10)", Math.Pow(2, 10).ToString("F0"), "整数幂，但返回 double"),
                     ("Math.Pow(2, 0.5)", Math.Pow(2, 0.5).ToString("F6"), "√2"),
                     ("Math.Pow(-8, 1.0/3)", Math.Pow(-8, 1.0 / 3).ToString(), "**负数的分数次幂 = NaN**"),
                     ("Math.Sqrt(-1)", Math.Sqrt(-1).ToString(), "NaN，不抛异常"),
                     ("Math.Log(0)", Math.Log(0).ToString(), "-∞，不抛异常"),
                     ("Math.Log(-1)", Math.Log(-1).ToString(), "NaN"),
                     ("Math.Log(100, 10)", Math.Log(100, 10).ToString("G17"), "换底，100 这个值恰好准"),
                     ("Math.Log(1000, 10)", Math.Log(1000, 10).ToString("G17"), "**换底，末尾有误差**"),
                     ("Math.Log10(1000)", Math.Log10(1000).ToString("G17"), "专用版精确"),
                     ("Math.Exp(1000)", double.IsInfinity(Math.Exp(1000)) ? "∞" : Math.Exp(1000).ToString(), "溢出成 ∞"),
                 })
        {
            ShowCaptured(sb, $"    {Pad(expr, 28)}{Pad(value, 22)}{note}");
        }
        ShowCaptured(sb);
        ShowCaptured(sb, "  **`Math.Pow(-8, 1.0/3)` 返回 NaN**——数学上立方根 -8 是 -2，但 `Math.Pow`");
        ShowCaptured(sb, "  走的是 `exp(y * ln(x))`，`ln(-8)` 就是 NaN。要算负数立方根得单独处理：");
        ShowCaptured(sb, "    `Math.Sign(x) * Math.Pow(Math.Abs(x), 1.0/3)`");
        ShowCaptured(sb);
        ShowCaptured(sb, "  另外注意 **`Math.Log10` 比 `Math.Log(x, 10)` 更准**——但要用对例子才看得出来：");
        ShowCaptured(sb, $"    {Pad("x", 10)}{Pad("Math.Log(x, 10)", 26)}{Pad("Math.Log10(x)", 20)}差多少");
        foreach (var x in new[] { 100.0, 1000.0, 1e15 })
        {
            var l1 = Math.Log(x, 10);
            var l2 = Math.Log10(x);
            ShowCaptured(sb, $"    {Pad(x.ToString("E0"), 10)}{Pad(l1.ToString("G17"), 26)}{Pad(l2.ToString("G17"), 20)}{Math.Abs(l1 - l2):E1}");
        }
        ShowCaptured(sb);
        ShowCaptured(sb, "  **`Log(1000, 10)` 得到 2.9999999999999996，`Log10(1000)` 得到精确的 3。**");
        ShowCaptured(sb, "  因为换底公式 `ln(x)/ln(10)` 要做两次浮点运算再相除，误差累积；");
        ShowCaptured(sb, "  而 `Log10` 是专门实现，直接算十进制对数。**能用专用版就别用换底通式**。");
        ShowCaptured(sb, "  这也解释了为什么「判断一个整数是不是 10 的幂」不能用 `Math.Log10(n) == 整数`：");
        ShowCaptured(sb, $"    1e15 的 Log10 返回 {Math.Log10(1e15)}，看起来对；但换成 `Math.Log(1e15, 10)` = {Math.Log(1e15, 10)}，就差了 1.8e-15。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. Min/Max/Clamp：.NET 的新老朋友 ──");
        ShowCaptured(sb, $"    Math.Clamp(150, 0, 100)   = {Math.Clamp(150, 0, 100)}");
        ShowCaptured(sb, $"    Math.Clamp(-50, 0, 100)   = {Math.Clamp(-50, 0, 100)}");
        ShowCaptured(sb, $"    Math.Clamp(50, 0, 100)    = {Math.Clamp(50, 0, 100)}");
        ShowCaptured(sb, $"    Math.Max(3, 7)            = {Math.Max(3, 7)}");
        ShowCaptured(sb, $"    Math.Max(Math.Max(3, 7), 5) = {Math.Max(Math.Max(3, 7), 5)}（**只有两参数重载**，多个要自己套）");
        ShowCaptured(sb, $"    ⚠ `Math.Max(3, 7, 5)` 编译不过（CS1501）——.NET 10 仍然只有两参数版；");
        ShowCaptured(sb, $"      但 `int.Max` 旁边有 `Math.Max(params ReadOnlySpan<T>)`？没有，别找了。");
        ShowCaptured(sb, $"      多个值取最大请用 `new[] {{ 3, 7, 5 }}.Max()`，或自己两两嵌套。");
        ShowCaptured(sb);
        ShowCaptured(sb, $"    ⚠ `Math.Clamp` 如果 min > max 会抛 `ArgumentException`：");
        try
        {
            _ = Math.Clamp(5, 100, 0);
        }
        catch (Exception ex)
        {
            ShowCaptured(sb, $"      Math.Clamp(5, 100, 0) → {ex.GetType().Name}: {ex.Message}");
        }
        ShowCaptured(sb, "  这是好事（fail-fast），但意味着**不能把两个从外部读进来的边界直接塞进去**。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. double 的相等比较：永远别用 == ──");
        var a = 0.1 + 0.2;
        var b = 0.3;
        ShowCaptured(sb, $"    0.1 + 0.2 = {a:R}");
        ShowCaptured(sb, $"    0.3       = {b:R}");
        ShowCaptured(sb, $"    (0.1 + 0.2) == 0.3        → {a == b}  ✘");
        ShowCaptured(sb, $"    Math.Abs((0.1+0.2) - 0.3) → {Math.Abs(a - b):E3}（差值不为 0）");
        ShowCaptured(sb, $"    容差比较 |a-b| < 1e-10    → {Math.Abs(a - b) < 1e-10}  ✔");
        ShowCaptured(sb);
        ShowCaptured(sb, "  .NET 里**没有** `double.IsNearlyEqual`（别去找了），标准做法是自己写容差比较。");
        ShowCaptured(sb, "  但绝对容差有个陷阱——**大数据量时它会失效**：");
        var c = 1_000_000.0000000001;
        var d = 1_000_000.0;
        ShowCaptured(sb, $"    两个数：1_000_000.0000000001 vs 1_000_000.0");
        ShowCaptured(sb, $"    实际差值 → {Math.Abs(c - d):E3}");
        ShowCaptured(sb, $"    用 1e-10 绝对容差判等 → {Math.Abs(c - d) < 1e-10}  ✘ 判成「不等」，但它们其实是相邻可表示值");
        ShowCaptured(sb, $"    相对误差 → {Math.Abs(c - d) / d:E3}  ✔ 这个才是「差不多」的正确度量");
        ShowCaptured(sb);
        ShowCaptured(sb, "  原因：**double 的有效数字只有约 15~17 位十进制**，在 1e6 量级上");
        ShowCaptured(sb, $"  相邻两个可表示数（ulp）的间距约 {Math.BitIncrement(d) - d:E3}——");
        ShowCaptured(sb, "  也就是说 1e6 附近根本没有「差 1e-10 以内」的两个不同值，这个容差本身没有意义。");
        ShowCaptured(sb, "  正确写法：`Math.Abs(a - b) <= tolerance * Math.Max(Math.Abs(a), Math.Abs(b))`。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 速查表 ──");
        foreach (var (need, api, pitfall) in new[]
                 {
                     ("四舍五入", "Math.Round(x, AwayFromZero)", "默认银行家舍入：2.5→2"),
                     ("金额计算", "decimal", "误差累积/比较/DB 转换，不是 Round 本身"),
                     ("取绝对值", "Math.Abs((long)x)", "int.MinValue 直接抛异常"),
                     ("向零取整", "Math.Truncate", "≠ Floor，负数上差 1"),
                     ("向下/向上取整", "Math.Floor / Math.Ceiling", "对负数要特别检查"),
                     ("夹在区间内", "Math.Clamp(x, min, max)", "min > max 抛 ArgumentException"),
                     ("数学取模", "((x % m) + m) % m", "C# 的 % 是余数不是模"),
                     ("负数立方根", "Sign(x) * Pow(Abs(x), 1/3)", "直接 Pow 会得 NaN"),
                     ("浮点相等", "相对容差比较", "`==` 几乎永远为 false"),
                 })
        {
            ShowCaptured(sb, $"    {Pad(need, 16)}{Pad(api, 44)}{pitfall}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 一句话总结 ──");
        ShowCaptured(sb, "  Math 的坑不在「不会用」，而在「以为自己会用」：Round 默认银行家舍入、");
        ShowCaptured(sb, "  Abs 对 int.MinValue 抛异常、Truncate 不等于 Floor、`%` 不是模运算。");
        ShowCaptured(sb, "  记住一条铁律：**只要涉及钱，用 `decimal`；只要涉及取整，先问「负数和 .5 怎么算」**。");
    }

    // ────────────────────────── 实现 ──────────────────────────

        internal static string SafeAbsInt(int value)
        {
            try
            {
                return Math.Abs(value).ToString();
            }
            catch (Exception ex)
            {
                return ex.GetType().Name;
            }
        }

    internal static string SafeAbsLong(long value)
        {
            try
            {
                return Math.Abs(value).ToString();
            }
            catch (Exception ex)
            {
                return ex.GetType().Name;
            }
        }

    internal static string DescribeMidpoint(MidpointRounding mode) => mode switch
        {
            MidpointRounding.ToEven => "银行家舍入（默认）：.5 进偶数",
            MidpointRounding.AwayFromZero => "传统四舍五入：.5 远离零",
            MidpointRounding.ToZero => ".5 朝零",
            MidpointRounding.ToNegativeInfinity => ".5 朝负无穷",
            MidpointRounding.ToPositiveInfinity => ".5 朝正无穷",
            _ => "未知",
        };

    internal static string Pad(string text, int width, bool right = false)
    {
        var display = 0;
        foreach (var c in text) display += c >= 0x2E80 ? 2 : 1;
        var fill = Math.Max(0, width - display);
        return right ? new string(' ', fill) + text : text + new string(' ', fill);
    }
}
