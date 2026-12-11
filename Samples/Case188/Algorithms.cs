using System.Numerics;
using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 188 题 · 有理数与分数
///
/// Python 有 <c>fractions.Fraction</c>，C# 没有内置的。但 C# 有运算符重载——
/// 手写一个 <see cref="Fraction"/> struct，让它像 int 一样直接做 + - * / 比较，
/// 用起来比 Python 还顺手。
///
/// 核心就四件事：
///   1. 存「约分后的分子/分母」，且分母恒为正
///   2. 加减乘除后立刻约分（约分 = 同除 gcd）
///   3. 分母为 0 要抛，不能默默变成 NaN
///   4. 重载 == / != 时必须同时重写 Equals + GetHashCode，否则编译警告且行为诡异
/// </summary>
public static class Case188
{
    /// <summary>
    /// 有理数。内部永远保持「已约分 + 分母为正」，所以两个相等的值
    /// 一定字面相同，直接用 == 比分子分母就够。
    /// </summary>
    public readonly struct Fraction : IEquatable<Fraction>, IComparable<Fraction>
    {
        public BigInteger Numerator { get; }
        public BigInteger Denominator { get; }

        public Fraction(BigInteger numerator, BigInteger denominator)
        {
            if (denominator.IsZero)
                throw new DivideByZeroException("分母不能为 0");

            // 统一把符号收到分子上：1/(-2) 和 (-1)/2 必须是同一个值
            if (denominator.Sign < 0)
            {
                numerator = -numerator;
                denominator = -denominator;
            }

            var g = BigInteger.GreatestCommonDivisor(BigInteger.Abs(numerator), denominator);
            if (!g.IsZero && g > BigInteger.One)
            {
                numerator /= g;
                denominator /= g;
            }

            Numerator = numerator;
            Denominator = denominator;
        }

        public Fraction(BigInteger value) : this(value, BigInteger.One) { }

        // ── 运算符 ───────────────────────────────────────────
        // 注意每一步都 `/ new Fraction(...)`：构造器负责约分，写起来最省事。
        public static Fraction operator +(Fraction a, Fraction b)
            => new(a.Numerator * b.Denominator + b.Numerator * a.Denominator,
                   a.Denominator * b.Denominator);

        public static Fraction operator -(Fraction a, Fraction b)
            => new(a.Numerator * b.Denominator - b.Numerator * a.Denominator,
                   a.Denominator * b.Denominator);

        public static Fraction operator *(Fraction a, Fraction b)
            => new(a.Numerator * b.Numerator, a.Denominator * b.Denominator);

        public static Fraction operator /(Fraction a, Fraction b)
            => b.Numerator.IsZero
                ? throw new DivideByZeroException("除以 0 的分数")
                : new(a.Numerator * b.Denominator, a.Denominator * b.Numerator);

        public static Fraction operator -(Fraction a) => new(-a.Numerator, a.Denominator);

        public static bool operator ==(Fraction a, Fraction b) => a.Equals(b);
        public static bool operator !=(Fraction a, Fraction b) => !a.Equals(b);
        public static bool operator <(Fraction a, Fraction b) => a.CompareTo(b) < 0;
        public static bool operator >(Fraction a, Fraction b) => a.CompareTo(b) > 0;
        public static bool operator <=(Fraction a, Fraction b) => a.CompareTo(b) <= 0;
        public static bool operator >=(Fraction a, Fraction b) => a.CompareTo(b) >= 0;

        // int 之间也要能直接混算：2 * f、f / 3 这种写法
        public static Fraction operator +(Fraction a, int b) => a + new Fraction(b);
        public static Fraction operator *(Fraction a, int b) => a * new Fraction(b);
        public static Fraction operator /(Fraction a, int b) => a / new Fraction(b);

        // ── 比较与相等 ───────────────────────────────────────
        public bool Equals(Fraction other)
            => Numerator == other.Numerator && Denominator == other.Denominator;

        public override bool Equals(object? obj) => obj is Fraction f && Equals(f);

        public override int GetHashCode() => HashCode.Combine(Numerator, Denominator);

        public int CompareTo(Fraction other)
        {
            // 交叉相乘避免通分：a/b ? c/d  <=>  a*d ? c*b（b,d 都是正数，不等号方向不变）
            return (Numerator * other.Denominator).CompareTo(other.Numerator * Denominator);
        }

        /// <summary>转 double。只用于「跟 Python 结果对照」这类场景，本身会丢精度。</summary>
        public double ToDouble() => (double)Numerator / (double)Denominator;

        public override string ToString()
            => Denominator.IsOne ? Numerator.ToString() : $"{Numerator}/{Denominator}";

        /// <summary>带分数形式：7/3 → "2 1/3"。整数和真分数原样输出。</summary>
        public string ToMixedString()
        {
            if (Denominator.IsOne) return Numerator.ToString();
            var whole = BigInteger.DivRem(Numerator, Denominator, out var rem);
            if (whole.IsZero) return $"{rem}/{Denominator}";
            var sign = whole.Sign < 0 || rem.Sign < 0 ? "-" : "";
            return $"{sign}{BigInteger.Abs(whole)} {BigInteger.Abs(rem)}/{Denominator}";
        }
    }

    /// <summary>连分数展开：π 的小数近似 → 收敛分数序列。经典用法之一。</summary>
    public static List<Fraction> ContinuedFraction(double x, int terms)
    {
        var result = new List<Fraction>();
        var value = x;
        BigInteger p0 = 0, p1 = 1;   // 分子递推
        BigInteger q0 = 1, q1 = 0;   // 分母递推

        for (var i = 0; i < terms; i++)
        {
            var a = new BigInteger(Math.Floor(value));
            var p = a * p1 + p0;
            var q = a * q1 + q0;
            result.Add(new Fraction(p, q));
            (p0, p1) = (p1, p);
            (q0, q1) = (q1, q);

            var frac = value - Math.Floor(value);
            if (frac <= 0) break;            // 已经是整数，到此为止
            value = 1.0 / frac;
        }
        return result;
    }

    public static void Run()
    {
        Show("── 1. 创建：自动约分，符号归到分子 ──");
        var half = new Fraction(1, 2);
        var twoThird = new Fraction(2, 3);
        Show($"  new Fraction(2, 4)      → {new Fraction(2, 4)}   ← 2/4 自动约成 1/2");
        Show($"  new Fraction(1, -2)     → {new Fraction(1, -2)}  ← 负号搬到分子");
        Show($"  new Fraction(-6, -8)    → {new Fraction(-6, -8)}  ← 两个负号一起消掉");
        Show($"  new Fraction(5, 5)      → {new Fraction(5, 5)}   ← 整数只显示分子");
        Show($"  从 int 隐式风格创建     → {new Fraction(7)}");
        Show();

        Show("── 2. 四则运算：写法和 int 完全一样 ──");
        Show($"  1/2 + 2/3 = {half + twoThird}");
        Show($"  1/2 - 2/3 = {half - twoThird}");
        Show($"  1/2 × 2/3 = {half * twoThird}");
        Show($"  1/2 ÷ 2/3 = {half / twoThird}");
        Show($"  -1/2      = {-half}");
        Show($"  1/2 × 4   = {half * 4}   ← 跟 int 直接混算");
        Show();

        Show("── 3. 浮点算不对的经典题，分数一次就对 ──");
        // 0.1 + 0.2 != 0.3 是浮点数的著名坑
        var d = 0.1 + 0.2;
        Show($"  double：0.1 + 0.2 == 0.3 ？ {d == 0.3}");
        Show($"  实际值：0.1 + 0.2 = {d:R}");
        var f = new Fraction(1, 10) + new Fraction(2, 10);
        Show($"  分数：  1/10 + 2/10 = {f}，== 3/10 ？ {f == new Fraction(3, 10)}");
        Show();

        Show("── 4. 等比数列求和：1/2 + 1/4 + ... + 1/1024 ──");
        // 二进制下这些数都是精确的，所以 double 也准；但分数能给出精确的分数答案
        var sum = new Fraction(0);
        var term = new Fraction(1, 2);
        for (var i = 0; i < 10; i++)
        {
            sum += term;
            term = term / 2;
        }
        Show($"  分数结果：{sum}（= 1 - 1/1024，严格相等 → {sum == new Fraction(1023, 1024)}）");
        Show($"  double 结果：{sum.ToDouble():R}");
        Show();

        Show("── 5. 调和级数 H(10)：分数是精确值，double 会攒误差 ──");
        var h = new Fraction(0);
        for (var i = 1; i <= 10; i++) h += new Fraction(1, i);
        Show($"  精确：{h}  （= {h.Numerator}/{h.Denominator}）");
        Show($"  约值：{h.ToDouble():F10}");
        // H(10) 的分母是 lcm(1..10) = 2520，约分之后分母仍是 2520 的因数
        Show($"  校验：分母 {h.Denominator} 是 lcm(1..10)=2520 的因数 → {2520 % h.Denominator == 0}");
        Show("  （H(n) 的分母必然是 lcm(1..n) 的因数；H(10) 约分后正好等于 2520。）");
        Show();

        Show("── 6. 比较：交叉相乘，不丢精度 ──");
        Show($"  1/3 < 1/2 ？ {new Fraction(1, 3) < new Fraction(1, 2)}");
        Show($"  2/4 == 1/2 ？ {new Fraction(2, 4) == new Fraction(1, 2)}  ← 约分后字面相同");
        Show($"  355/113 > 22/7 ？ {new Fraction(355, 113) > new Fraction(22, 7)}"
             + $"  ← 355/113≈{new Fraction(355, 113).ToDouble():F6}，22/7≈{new Fraction(22, 7).ToDouble():F6}");
        Show($"  （22/7 是偏大的近似，355/113 是偏小的近似，所以前者更大。）");
        Show();

        Show("── 7. 带分数展示：7/3 → 「2 1/3」 ──");
        foreach (var (n, m) in new[] { (7, 3), (11, 4), (1, 3), (-7, 3), (5, 1) })
        {
            var fr = new Fraction(n, m);
            Show($"  {n}/{m,-2} → {fr.ToMixedString()}");
        }
        Show();

        Show("── 8. 连分数逼近 π：1, 3, 22/7, 333/106, 355/113 … ──");
        var convergents = ContinuedFraction(Math.PI, 6);
        for (var i = 0; i < convergents.Count; i++)
        {
            var c = convergents[i];
            var err = Math.Abs(c.ToDouble() - Math.PI);
            Show($"  第 {i + 1} 项：{c,-12} = {c.ToDouble():F10}   误差 {err:E2}");
        }
        Show("  「355/113」误差约 2.7e-7，在分母小于 33102 的所有分数里是最佳逼近，"
             + "所以它成了古代算 π 的经典分数。");
        Show();

        Show("── 9. 异常：分母为 0 必须炸，不能默默变 NaN ──");
        try
        {
            _ = new Fraction(1, 0);
        }
        catch (DivideByZeroException e)
        {
            Show($"  构造 1/0 → DivideByZeroException：{e.Message}");
        }
        try
        {
            _ = new Fraction(1, 2) / new Fraction(0, 5);
        }
        catch (DivideByZeroException e)
        {
            Show($"  1/2 ÷ 0/5 → DivideByZeroException：{e.Message}");
        }
        Show();

        Show("── 10. 精度对比：double 在第几项开始骗你 ──");
        Show("  累加 1/i 十次：");
        var fd = 0.0;
        var ff = new Fraction(0);
        for (var i = 1; i <= 10; i++)
        {
            fd += 1.0 / i;
            ff += new Fraction(1, i);
        }
        Show($"    double        {fd:R}");
        Show($"    分数转 double {ff.ToDouble():R}");
        Show($"    两者差        {Math.Abs(fd - ff.ToDouble()):E3}");
        Show("  这里差得不多，但换成分母互不整除的场景（如 1/7 + 1/11 + 1/13 反复加几万次），"
             + "double 的舍入误差会一路放大；分数永远精确。");
        Show();

        Show("── 11. 什么时候不该用分数 ──");
        var big = new Fraction(0);
        for (var i = 1; i <= 100; i++) big += new Fraction(1, i);
        Show($"  H(100) 的分子有 {big.Numerator.ToString().Length} 位数字");
        Show("  BigInteger 撑得住，但每次运算都要算 gcd、乘大数——比 double 慢几个数量级。");
        Show("  经验：需要「精确相等 / 精确比例」时用分数；只是量级估算、图形坐标之类，double 就够。");
        Show();

        Show("本题要点：");
        Show("  1. 构造器里统一约分 + 符号归一，之后所有相等比较都能直接比字面。");
        Show("  2. 重载 == 必须同时重写 Equals 和 GetHashCode，否则编译器警告 WRN 且字典/集合行为出错。");
        Show("  3. 比较用交叉相乘而不是转 double——转 double 就把精度优势丢了。");
        Show("  4. 内部用 BigInteger，代价是慢；只要 int 范围的话把 BigInteger 换成 long 会快很多。");
    }
}
