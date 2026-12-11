using System.Numerics;
using System.Text;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 187 题 · 高精度计算
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case187;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case187
{
    public static void Run()
    {
        var sb = new StringBuilder();

        ShowCaptured(sb, "── 1. BigInteger 的定位 ──");
        ShowCaptured(sb, $"    {Pad("类型", 22)}{Pad("位数", 16)}精度");
        ShowCaptured(sb, $"    {Pad("int", 22)}{Pad("32 位", 16)}约 ±21 亿");
        ShowCaptured(sb, $"    {Pad("long", 22)}{Pad("64 位", 16)}约 ±9.2×10^18");
        ShowCaptured(sb, $"    {Pad("decimal", 22)}{Pad("128 位", 16)}28~29 位有效数字，10 进制精确");
        ShowCaptured(sb, $"    {Pad("double", 22)}{Pad("64 位", 16)}15~17 位有效数字，2 进制");
        ShowCaptured(sb, $"    {Pad("BigInteger", 22)}{Pad("任意", 16)}任意精度整数，**只支持整数**");
        ShowCaptured(sb);
        ShowCaptured(sb, "  关键区别：**`decimal` 是「定点十进制」，`BigInteger` 是「任意精度整数」，" +
                      "`double` 是「浮点」。三者互不替代。**");
        ShowCaptured(sb, "    · 算钱 → `decimal`（有小数、要十进制精确）；");
        ShowCaptured(sb, "    · 算阶乘 / 哈希 / 大素数 → `BigInteger`（只整数）；");
        ShowCaptured(sb, "    · 算科学计算 → `double`（要小数、不缺精度到 1e15 就够）。");
        ShowCaptured(sb, "  **`BigInteger` 没有小数版本**，.NET 到现在都没有 `BigDecimal`——");
        ShowCaptured(sb, "  这是 .NET 与 Java（有 `BigDecimal`）的一个真实差距。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 阶乘：int/long 什么时候溢出 ──");
        ShowCaptured(sb, $"    {Pad("n", 8)}{Pad("n!", 26)}{Pad("类型上限", 22)}状态");
        foreach (var n in new[] { 10, 12, 13, 20, 21, 25 })
        {
            var exact = FactorialBig(n);
            var longValue = FactorialLong(n, out var longOk);
            var intValue = FactorialInt(n, out var intOk);
            var state = intOk ? "int 够" : longOk ? "int 溢出，long 够" : "long 也溢出";
            ShowCaptured(sb, $"    {Pad(n.ToString(), 8)}{Pad(exact.ToString(), 26)}{Pad(intOk ? $"int 可容纳" : longOk ? "long 可容纳" : "超出 long", 22)}{state}");
        }
        ShowCaptured(sb);
        ShowCaptured(sb, $"  **12! = {FactorialBig(12)} 是 `int` 的上限**（12! = 479001600，13! 就超了）；");
        ShowCaptured(sb, $"  **20! = {FactorialBig(20)} 是 `long` 的上限**（21! = {FactorialBig(21)}）。");
        ShowCaptured(sb, "  这两个数字值得记住：**很多组合数学题的溢出就发生在 13 和 21 这两个坎上**。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. BigInteger 的位数增长速度 ──");
        ShowCaptured(sb, $"    {Pad("n", 8)}{Pad("n! 的位数", 14)}{Pad("n! 的前 30 位", 40)}");
        foreach (var n in new[] { 20, 50, 100, 500, 1000, 5000 })
        {
            var f = FactorialBig(n);
            var s = f.ToString();
            var head = s.Length > 30 ? s[..30] + "…" : s;
            ShowCaptured(sb, $"    {Pad(n.ToString(), 8)}{Pad(s.Length.ToString(), 14)}{head}");
        }
        ShowCaptured(sb);
        ShowCaptured(sb, "  位数按 **斯特林公式** 增长：ln(n!) ≈ n·ln(n) - n，所以位数 ≈ n·log₁₀(n/e)。");
        ShowCaptured(sb, $"    · 1000! 约 {FactorialBig(1000).ToString().Length} 位；");
        ShowCaptured(sb, $"    · 5000! 约 {FactorialBig(5000).ToString().Length:N0} 位——**一个数就占 20KB 内存**。");
        ShowCaptured(sb, "  这就是为什么「算 100 万阶乘」这种题必须用 BigInteger，而它也确实能算，只是慢。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 关键认知：BigInteger 是不可变值类型 ──");
        var x = BigInteger.Parse("100000000000000000000");
        var y = x;
        x += 1;
        ShowCaptured(sb, $"    var x = {y};");
        ShowCaptured(sb, $"    var y = x;");
        ShowCaptured(sb, $"    x += 1;");
        ShowCaptured(sb, $"    → x = {x}，y = {y}  （**y 没变**）");
        ShowCaptured(sb);
        ShowCaptured(sb, "  所以 `y = x` 是**结构体拷贝**，`x += 1` 是**分配新对象**，不是原地修改。");
        ShowCaptured(sb, "  后果：**循环里 `acc = acc * i` 每轮都新分配一个 BigInteger 并拷贝全部位数**。");
        ShowCaptured(sb, "  这是 BigInteger 的性能本质——它没有「原地追加」的 API。");
        ShowCaptured(sb);
        ShowCaptured(sb, $"    验证：`BigInteger` 是不是值类型 → {typeof(BigInteger).IsValueType}");
        ShowCaptured(sb, $"    `ReferenceEquals(x, y)` 对值类型无意义（永远是 false，因为装箱）");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 性能：位数增长让耗时非线性 ──");
        ShowCaptured(sb, $"    {Pad("n", 10)}{Pad("n! 位数", 12)}{Pad("耗时", 14)}{Pad("平均每位耗时", 18)}说明");
        foreach (var n in new[] { 1_000, 5_000, 10_000, 20_000, 50_000 })
        {
            var ms = Bench(() => FactorialBig(n).GetHashCode(), rounds: 3);
            var digits = (n * (Math.Log10(n) - Math.Log10(Math.E)) + 0.5 * Math.Log10(2 * Math.PI * n));
            ShowCaptured(sb, $"    {Pad($"{n:N0}", 10)}{Pad($"{digits:N0}", 12)}{Pad($"{ms:F2} ms", 14)}{Pad($"{ms / digits:E2} ms", 18)}{(n <= 5_000 ? "毫秒级" : "已明显变慢")}");
        }
        ShowCaptured(sb);
        ShowCaptured(sb, "  **注意耗时不是线性增长**：n 涨 10 倍，位数涨约 13 倍，而耗时涨得更多。");
        ShowCaptured(sb, "  原因是三重叠加：");
        ShowCaptured(sb, "    ① 每轮乘法位数变大 → 单次乘法更贵（BigInteger 内部按位数切算法：小学算法 → Karatsuba → Toom-Cook）；");
        ShowCaptured(sb, "    ② 每轮都要分配新的 BigInteger 对象，GC 压力随位数上升；");
        ShowCaptured(sb, "    ③ n 次循环 × 平均 n·log(n) 位 = O(n² log n) 级的字符量。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 除法与取模：BigInteger 最慢的一环 ──");
        var bigA = BigInteger.Pow(2, 4096);
        var bigB = BigInteger.Parse("12345678901234567890");
        var tMul = Bench(() => (bigA * bigB).GetHashCode());
        var tDiv = Bench(() => (bigA / bigB).GetHashCode());
        var tMod = Bench(() => BigInteger.Remainder(bigA, bigB).GetHashCode());
        ShowCaptured(sb, $"    4096 位的 bigA，除以 64 位的 bigB：");
        ShowCaptured(sb, $"    {Pad("bigA * bigB", 22)}{tMul,8:F4} ms   {tMul / tMul,5:F1}×");
        ShowCaptured(sb, $"    {Pad("bigA / bigB", 22)}{tDiv,8:F4} ms   {tDiv / tMul,5:F1}×");
        ShowCaptured(sb, $"    {Pad("bigA % bigB", 22)}{tMod,8:F4} ms   {tMod / tMul,5:F1}×");
        ShowCaptured(sb);
        ShowCaptured(sb, "  **除法比乘法慢一个量级是常态**——乘法有 Karatsuba 之类的快速算法，");
        ShowCaptured(sb, "  而 `BigInteger` 的除法和取模仍是**基于长除法的 O(n²)**。");
        ShowCaptured(sb, "  如果算法里大量做大数取模（比如 RSA、大素数判定），性能瓶颈几乎一定在这里。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 实用功能清单 ──");
        ShowCaptured(sb, $"    {Pad("API", 40)}说明");
        foreach (var (api, note) in new[]
                 {
                     ("BigInteger.Pow(base, exp)", "幂，exp 只能 int，但结果任意位数"),
                     ("BigInteger.ModPow(a, e, m)", "模幂，**RSA/加密必用**，内部优化过"),
                     ("BigInteger.GreatestCommonDivisor(a, b)", "GCD，欧几里得算法"),
                     ("BigInteger.IsEven / IsOne / Sign", "快速判断，不用转字符串"),
                     ("BigInteger.Parse / TryParse", "解析字符串，超慢，注意格式"),
                     ("BigInteger.ToByteArray / new(byte[])", "二进制互转，用于序列化"),
                     ("BigInteger.Log / Log10", "返回 double，只能近似"),
                     ("(BigInteger)double", "会抛 OverflowException，除非它是整数"),
                 })
        {
            ShowCaptured(sb, $"    {Pad(api, 40)}{note}");
        }
        ShowCaptured(sb);
        ShowCaptured(sb, "  实测几个常用例子：");
        ShowCaptured(sb, $"    2^1000 = {BigInteger.Pow(2, 1000)}");
        ShowCaptured(sb, $"      位数 {BigInteger.Pow(2, 1000).ToString().Length}");
        ShowCaptured(sb, $"    ModPow(3, 1000, 1000000007) = {BigInteger.ModPow(3, 1000, 1_000_000_007)}");
        ShowCaptured(sb, $"      相比之下 Pow(3,1000) 有 {BigInteger.Pow(3, 1000).ToString().Length} 位——ModPow 边算边取模，结果恒小于 m");
        ShowCaptured(sb, $"    GCD(123456789, 987654321) = {BigInteger.GreatestCommonDivisor(123456789, 987654321)}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 什么时候不该用 BigInteger ──");
        foreach (var (scene, verdict, why) in new[]
                 {
                     ("金额计算", "✘ 用 decimal", "BigInteger 只能整数，无法表示 19.99"),
                     ("科学计算", "✘ 用 double", "要小数、且不需要无限精度"),
                     ("哈希/校验和", "✘ 用 ulong", "固定位宽就够，BigInteger 白慢几十倍"),
                     ("大整数乘法（< 128 位）", "✘ 用 Int128", ".NET 7+ 有 Int128/UInt128，栈上分配，快得多"),
                     ("阶乘 / 组合数", "✔ BigInteger", "位数无上限，正是它的场景"),
                     ("大素数 / RSA", "✔ BigInteger", "ModPow 有优化，但注意除法成本"),
                     ("精确大数累加", "△ 看你", "位数 < 30 时 decimal 更快"),
                 })
        {
            ShowCaptured(sb, $"    {Pad(scene, 26)}{Pad(verdict, 16)}{why}");
        }
        ShowCaptured(sb);
        ShowCaptured(sb, "  **`.NET 7` 新增的 `Int128` / `UInt128` 是个重要的中间选项**：");
        ShowCaptured(sb, $"    Int128 最大值 ≈ 1.7×10^38（38 位十进制），是值类型、栈上分配、无 GC 压力。");
        ShowCaptured(sb, "  它比 BigInteger 快一个量级以上，覆盖了绝大多数「long 不够但也不需要无限」的场景。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  实测 Int128 与 BigInteger 的差距（100 万次乘加）：");
        var t128 = Bench(() => BenchInt128(), rounds: 3);
        var tBig = Bench(() => BenchBigInteger(), rounds: 3);
        ShowCaptured(sb, $"    {Pad("Int128", 22)}{t128,8:F2} ms   {t128 / t128,5:F1}×");
        ShowCaptured(sb, $"    {Pad("BigInteger", 22)}{tBig,8:F2} ms   {tBig / t128,5:F1}×");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 速查表 ──");
        foreach (var (need, how, pitfall) in new[]
                 {
                     ("任意精度整数", "BigInteger", "只整数，没有 BigDecimal"),
                     ("38 位以内", "Int128（.NET 7+）", "快一个量级，优先选它"),
                     ("模幂", "BigInteger.ModPow", "别用 Pow 再取模，会先算出完整巨数"),
                     ("阶乘/组合数", "BigInteger + 循环", "n>13 就超 int，n>20 超 long"),
                     ("大数除法", "尽量避开", "O(n²) 长除法，是性能瓶颈"),
                     ("判等/比较", "用 < > 运算符", "BigInteger 重载了全部比较运算符"),
                     ("转字符串", "ToString()", "O(n²)！大数别反复转"),
                 })
        {
            ShowCaptured(sb, $"    {Pad(need, 16)}{Pad(how, 26)}{pitfall}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "── 10. 一句话总结 ──");
        ShowCaptured(sb, "  `BigInteger` 是「任意精度整数」，能算 5000! 这种怪物，但**每次运算都分配新对象**。");
        ShowCaptured(sb, "  实战判断顺序：**能用 long 就 long → 38 位以内用 Int128 → 真要无限才 BigInteger**。");
        ShowCaptured(sb, "  还有一条最容易忘：**金额永远用 `decimal`，BigInteger 帮不了你**。");
    }

    // ────────────────────────── 实现 ──────────────────────────

        internal static BigInteger FactorialBig(int n)
        {
            var result = BigInteger.One;
            for (var i = 2; i <= n; i++) result *= i;
            return result;
        }

    internal static long FactorialLong(int n, out bool ok)
        {
            try
            {
                checked
                {
                    long result = 1;
                    for (var i = 2; i <= n; i++) result *= i;
                    ok = true;
                    return result;
                }
            }
            catch (OverflowException)
            {
                ok = false;
                return -1;
            }
        }

    internal static int FactorialInt(int n, out bool ok)
        {
            try
            {
                checked
                {
                    var result = 1;
                    for (var i = 2; i <= n; i++) result *= i;
                    ok = true;
                    return result;
                }
            }
            catch (OverflowException)
            {
                ok = false;
                return -1;
            }
        }

    internal static int BenchInt128()
        {
            Int128 acc = 1;
            Int128 seed = 10;
            for (var i = 0; i < 1_000_000; i++)
            {
                acc = acc * seed + i;
                if ((i & 0xFFFF) == 0) acc = 1;     // 防止无限膨胀，模拟真实“有界大数”
            }
            return acc.GetHashCode();
        }

    internal static int BenchBigInteger()
        {
            BigInteger acc = 1;
            BigInteger seed = 10;
            for (var i = 0; i < 1_000_000; i++)
            {
                acc = acc * seed + i;
                if ((i & 0xFFFF) == 0) acc = 1;
            }
            return acc.GetHashCode();
        }

    internal static double Bench(Func<int> body, int rounds = 5)
        {
            for (var i = 0; i < 2; i++) _ = body();
            var best = double.MaxValue;
            for (var i = 0; i < rounds; i++)
            {
                var sw = System.Diagnostics.Stopwatch.StartNew();
                _ = body();
                sw.Stop();
                best = Math.Min(best, sw.Elapsed.TotalMilliseconds);
            }
            return best;
        }

    internal static string Pad(string text, int width, bool right = false)
        {
            var display = 0;
            foreach (var c in text) display += c >= 0x2E80 ? 2 : 1;
            var fill = Math.Max(0, width - display);
            return right ? new string(' ', fill) + text : text + new string(' ', fill);
        }
}
