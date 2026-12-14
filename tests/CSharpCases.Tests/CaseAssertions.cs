using CSharpCases.Cases;
using Xunit;

namespace CSharpCases.Tests;

/// <summary>
/// 前 100 题的关键值断言。
/// 与 SmokeTests 的「能跑通」互补：这里锁住业务结果，防止改实现时悄悄算错。
/// 只断言确定性输出，随机/计时类题目除外。
///
/// 归属 <see cref="SamplesBuiltCollection"/> 是为了等示例编译完再跑：
/// 这些断言要起子进程执行 SampleNNN.dll，如果和夹具里的并发构建撞在一起，
/// 会读到半成品产物而误报失败。
/// </summary>
[Collection(SamplesBuiltCollection.Name)]
public sealed class CaseAssertions
{
    // ── 001 数字组合 ──────────────────────────────────────────
    [Fact]
    public void Case001_三位数共24个()
    {
        var output = SampleRunner.Run("001");
        Assert.Contains("共 24 个", output);
        Assert.StartsWith("三重循环筛出的三位数", output.TrimStart());
    }

    // ── 002 个税 ─────────────────────────────────────────────
    [Theory]
    [InlineData(30_000, 900.00)]      // 3%
    [InlineData(36_000, 1080.00)]
    [InlineData(100_000, 7480.00)]    // 10% - 2520
    [InlineData(200_000, 23080.00)]   // 20% - 16920
    public void Case002_个税按阶梯计算(decimal taxable, decimal expected)
    {
        Assert.Equal(expected, Case002.Tax(taxable));
    }

    [Fact]
    public void Case002_零应纳税所得额为零税额()
    {
        Assert.Equal(0m, Case002.Tax(0m));
    }

    // ── 003 完全平方数 ────────────────────────────────────────
    [Theory]
    [InlineData("21")]
    [InlineData("-99")]
    [InlineData("261")]
    [InlineData("1581")]
    public void Case003_全部解都在输出中(string n)
    {
        var output = SampleRunner.Run("003");
        Assert.Contains(n, output);
    }

    [Fact]
    public void Case003_加100与加268都是完全平方()
    {
        foreach (var n in new[] { -99L, 21L, 261L, 1581L })
        {
            Assert.True(Case003.IsPerfectSquare(n + 100));
            Assert.True(Case003.IsPerfectSquare(n + 268));
        }
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(1, true)]
    [InlineData(4, true)]
    [InlineData(144, true)]
    [InlineData(2, false)]
    [InlineData(-4, false)]
    public void Case003_完全平方数判定(long x, bool expected)
    {
        Assert.Equal(expected, Case003.IsPerfectSquare(x));
    }

    // ── 004 第几天 ────────────────────────────────────────────
    [Theory]
    [InlineData(2024, 1, 1, 1)]
    [InlineData(2024, 2, 29, 60)]     // 闰年
    [InlineData(2023, 3, 1, 60)]      // 平年
    [InlineData(2024, 12, 31, 366)]   // 闰年整年
    [InlineData(2025, 12, 31, 365)]
    [InlineData(1900, 3, 1, 60)]      // 1900 不是闰年
    [InlineData(2000, 3, 1, 61)]      // 2000 是闰年
    public void Case004_手写DayOfYear与内置一致(int y, int m, int d, int expected)
    {
        Assert.Equal(expected, Case004.ManualDayOfYear(y, m, d));
        Assert.Equal(expected, new DateTime(y, m, d).DayOfYear);
    }

    [Theory]
    [InlineData(2024, true)]
    [InlineData(2023, false)]
    [InlineData(1900, false)]
    [InlineData(2000, true)]
    [InlineData(2100, false)]
    public void Case004_闰年规则(int y, bool expected)
    {
        Assert.Equal(expected, Case004.IsLeapYear(y));
    }

    // ── 005 / 066 三数排序 ────────────────────────────────────
    [Theory]
    [InlineData(new[] { 3, 1, 2 }, new[] { 1, 2, 3 })]
    [InlineData(new[] { 9, 9, 1 }, new[] { 1, 9, 9 })]
    [InlineData(new[] { -5, 0, 7 }, new[] { -5, 0, 7 })]
    [InlineData(new[] { 4, 4, 4 }, new[] { 4, 4, 4 })]
    public void Case005_冒泡排序正确(int[] input, int[] expected)
    {
        Assert.Equal(expected, Case005.BubbleSort(input));
        Assert.Equal(input.OrderBy(x => x).ToArray(), Case005.BubbleSort(input));
    }

    [Theory]
    [InlineData(3, 1, 2, 1, 2, 3)]
    [InlineData(9, 1, 9, 1, 9, 9)]
    [InlineData(-1, -5, 0, -5, -1, 0)]
    public void Case066_三次比较排序正确(int a, int b, int c, int x, int y, int z)
    {
        var (ra, rb, rc) = Case066.Sort3(a, b, c);
        Assert.Equal((x, y, z), (ra, rb, rc));
    }

    // ── 006 / 024 斐波那契 ────────────────────────────────────
    [Fact]
    public void Case006_前20项正确()
    {
        var fib = Case006.Loop(20);
        Assert.Equal(20, fib.Length);
        Assert.Equal(1, (int)fib[0]);
        Assert.Equal(1, (int)fib[1]);
        Assert.Equal(6765, (int)fib[19]);
        Assert.Equal(fib, Enumerable.Range(1, 20).Select(i => Case006.Recursive(i)).ToArray());
    }

    [Fact]
    public void Case006_Span填表与循环一致()
    {
        var span = new long[30];
        Case006.FillWithSpan(span);
        Assert.Equal(Case006.Loop(30).Select(x => (long)x), span);
    }

    [Fact]
    public void Case024_记忆化与循环一致()
    {
        var cache = new Dictionary<int, System.Numerics.BigInteger>();
        var memo = Enumerable.Range(1, 30).Select(i => Case024.MemoFib(i, cache)).ToArray();
        Assert.Equal(28, cache.Count);   // 1、2 走短路分支不入缓存
        Assert.Equal(832040, (int)memo[29]);
    }

    // ── 011 养兔子 ────────────────────────────────────────────
    [Theory]
    [InlineData(1, 1)]
    [InlineData(2, 1)]
    [InlineData(12, 144)]
    [InlineData(50, 12586269025)]
    public void Case011_第n月兔子对数(int month, long expected)
    {
        Assert.Equal(expected, (long)Case011.Pairs(month));
    }

    [Fact]
    public void Case011_第100月递推关系成立()
    {
        Assert.Equal(Case011.Pairs(100), Case011.Pairs(99) + Case011.Pairs(98));
        Assert.True(Case011.Pairs(100) > long.MaxValue);
    }

    // ── 012 素数 ──────────────────────────────────────────────
    [Fact]
    public void Case012_100到200共21个素数()
    {
        var primes = Case012.FindByTrialDivision(100, 200);
        Assert.Equal(21, primes.Count);
        Assert.Equal(101, primes[0]);
        Assert.Equal(199, primes[^1]);
    }

    [Theory]
    [InlineData(2, true)]
    [InlineData(97, true)]
    [InlineData(100, false)]
    [InlineData(1, false)]
    [InlineData(0, false)]
    [InlineData(-7, false)]
    public void Case012_素数判定(int n, bool expected)
    {
        Assert.Equal(expected, Case012.IsPrime(n));
        Assert.Equal(expected, Case012.IsPrime6K(n));
    }

    [Fact]
    public void Case012_筛法与试除结果一致()
    {
        var sieve = Case012.Sieve(10_000);
        var trial = Case012.FindByTrialDivision(2, 10_000);
        Assert.Equal(trial, sieve);
        Assert.Equal(1229, sieve.Count);   // π(10000) = 1229
    }

    // ── 013 水仙花数 ──────────────────────────────────────────
    [Fact]
    public void Case013_三位水仙花数共4个()
    {
        var hits = Enumerable.Range(100, 900).Where(n => Case013.IsArmstrong(n, 3)).ToList();
        Assert.Equal([153, 370, 371, 407], hits);
    }

    // ── 014 分解质因数 ────────────────────────────────────────
    [Theory]
    [InlineData(12, new[] { 2, 2, 3 })]
    [InlineData(90, new[] { 2, 3, 3, 5 })]
    [InlineData(97, new[] { 97 })]
    [InlineData(1001, new[] { 7, 11, 13 })]
    [InlineData(1024, new[] { 2, 2, 2, 2, 2, 2, 2, 2, 2, 2 })]
    public void Case014_质因数分解正确(int n, int[] expected)
    {
        Assert.Equal(expected, Case014.Factorize(n));
    }

    [Fact]
    public void Case014_质数自身为唯一因子()
    {
        Assert.Equal([97], Case014.Factorize(97));
        Assert.Empty(Case014.Factorize(1));
    }

    // ── 015 分数归档 ──────────────────────────────────────────
    [Theory]
    [InlineData(100, "A 优秀")]
    [InlineData(90, "A 优秀")]
    [InlineData(89, "B 良好")]
    [InlineData(60, "D 及格")]
    [InlineData(59, "E 不及格")]
    [InlineData(-1, "非法分数")]
    [InlineData(101, "非法分数")]
    public void Case015_if与switch结果一致(int score, string expected)
    {
        Assert.Equal(expected, Case015.GradeByIf(score));
        Assert.Equal(expected, Case015.GradeBySwitch(score));
    }

    // ── 017 字符串构成 ────────────────────────────────────────
    [Fact]
    public void Case017_统计四类字符()
    {
        var (letters, digits, spaces, others) = Case017.Count("runoob 123 abc");
        Assert.Equal(9, letters);    // runoobabc = 9
        Assert.Equal(3, digits);
        Assert.Equal(2, spaces);
        Assert.Equal(0, others);
    }

    [Fact]
    public void Case017_汉字算字母()
    {
        var (letters, _, _, others) = Case017.Count("中文");
        Assert.Equal(2, letters);
        Assert.Equal(0, others);
    }

    // ── 018 复读机 ────────────────────────────────────────────
    [Theory]
    [InlineData(2, 5, 24690)]
    [InlineData(1, 3, 123)]
    [InlineData(9, 4, 11106)]
    public void Case018_复读相加(int a, int n, long expected)
    {
        Assert.Equal(expected, Case018.SumByNumber(a, n));
        Assert.Equal(expected.ToString(), Case018.SumByString(a, n));
        Assert.Equal(expected, Case018.Terms(a, n).Sum());
    }

    // ── 019 完数 ──────────────────────────────────────────────
    [Fact]
    public void Case019_1000以内完数为6_28_496()
    {
        var hits = Enumerable.Range(2, 999).Where(n => Case019.SumDivisorsFast(n) == n).ToList();
        Assert.Equal([6, 28, 496], hits);
    }

    [Fact]
    public void Case019_暴力法与配对法一致()
    {
        for (var n = 2; n <= 2000; n++)
            Assert.Equal(Case019.SumDivisorsNaive(n), Case019.SumDivisorsFast(n));
    }

    // ── 020 高空抛物 ──────────────────────────────────────────
    [Fact]
    public void Case020_第十次落地与反弹()
    {
        var (distance, bounce) = Case020.Simulate(10);
        Assert.Equal(299.609375, distance, 6);
        Assert.Equal(100.0 / 1024, bounce, 9);   // 第 10 次反弹 = 100 / 2^10
    }

    [Fact]
    public void Case020_第一次落地就是初始高度()
    {
        var (distance, bounce) = Case020.Simulate(1);
        Assert.Equal(100.0, distance, 9);
        Assert.Equal(50.0, bounce, 9);
    }

    // ── 021 猴子偷桃 ──────────────────────────────────────────
    [Fact]
    public void Case021_十天猴子共1534个桃()
    {
        Assert.Equal(1534, Case021.Peaches(10));
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(2, 4)]
    [InlineData(3, 10)]
    public void Case021_小天数逆推(int days, int expected)
    {
        Assert.Equal(expected, Case021.Peaches(days));
    }

    // ── 022 比赛对手 ──────────────────────────────────────────
    [Fact]
    public void Case022_对阵表唯一解()
    {
        var output = SampleRunner.Run("022");
        Assert.Contains("解的数量：1", output);
        Assert.Contains("甲 vs Z", output);
        Assert.Contains("乙 vs X", output);
        Assert.Contains("丙 vs Y", output);
    }

    // ── 023 画菱形 ────────────────────────────────────────────
    [Fact]
    public void Case023_菱形行数与中心宽度()
    {
        var lines = Case023.Diamond(7);
        Assert.Equal(13, lines.Count);   // 2n-1
        Assert.Equal(13, lines[6].Trim().Length);   // 中心行 2*7-1 = 13 星
        Assert.Equal(1, lines[0].Trim().Length);
        Assert.Equal(1, lines[^1].Trim().Length);
    }

    [Fact]
    public void Case023_菱形对称()
    {
        var lines = Case023.Diamond(5);
        for (var i = 0; i < 4; i++) Assert.Equal(lines[i], lines[^(i + 1)]);
    }

    // ── 025 阶乘求和 ──────────────────────────────────────────
    [Fact]
    public void Case025_20阶乘恰好未超long_但21阶乘会超()
    {
        var fact20 = Case025.Factorial(20);
        Assert.Equal("2432902008176640000", fact20.ToString());
        Assert.True(fact20 < long.MaxValue);                        // 2.43e18 < 9.22e18
        Assert.True(Case025.Factorial(21) > long.MaxValue);         // 5.11e19 才溢出
    }

    [Theory]
    [InlineData(0, "1")]
    [InlineData(1, "1")]
    [InlineData(5, "120")]
    [InlineData(10, "3628800")]
    public void Case025_阶乘小值(int n, string expected)
    {
        Assert.Equal(expected, Case025.Factorial(n).ToString());
    }

    // ── 026 递归阶乘 ──────────────────────────────────────────
    [Fact]
    public void Case026_递归与循环一致()
    {
        for (var n = 0; n <= 30; n++) Assert.Equal(Case026.Iterative(n), Case026.Factorial(n));
    }

    // ── 028 等差数列 ──────────────────────────────────────────
    [Theory]
    [InlineData(10, 55)]
    [InlineData(100, 5050)]
    [InlineData(1000, 500500)]
    public void Case028_递归与公式一致(int n, long expected)
    {
        Assert.Equal(expected, Case028.SumRecursive(n));
        Assert.Equal(expected, Case028.SumFormula(n));
    }

    [Fact]
    public void Case028_一般等差数列()
    {
        Assert.Equal(55, Case028.SumArithmetic(1, 1, 10));
        Assert.Equal(155, Case028.SumArithmetic(2, 3, 10));   // 2+5+...+29
        Assert.Equal(15, Case028.SumArithmetic(5, -1, 5));    // 5+4+3+2+1
    }

    // ── 029 反向输出 ──────────────────────────────────────────
    [Fact]
    public void Case029_按字符反转有emoji风险()
    {
        const string emoji = "a👍b";
        // 👍 是代理对，按 char 反转会拆坏
        var broken = string.Concat(emoji.Reverse());
        Assert.NotEqual(emoji, broken);
        Assert.Equal(emoji.Length, broken.Length);
    }

    [Fact]
    public void Case060_按文本元素截断不拆emoji()
    {
        var result = Case060.TruncateByTextElement("a👍b", 2);
        Assert.Equal("a👍", result);
        Assert.Equal(3, result.Length);   // 👍 占 2 code unit
    }

    // ── 030 回文数 ────────────────────────────────────────────
    [Theory]
    [InlineData(121, true)]
    [InlineData(-121, false)]
    [InlineData(10, false)]
    [InlineData(0, true)]
    [InlineData(12321, true)]
    [InlineData(123321, true)]
    [InlineData(1234, false)]
    [InlineData(1000000001, true)]
    public void Case030_回文数两种方法一致(int n, bool expected)
    {
        Assert.Equal(expected, Case030.IsPalindromeByString(n));
        Assert.Equal(expected, Case030.IsPalindromeByNumber(n));
    }

    [Theory]
    [InlineData("A man, a plan, a canal: Panama", true)]
    [InlineData("race a car", false)]
    [InlineData("上海自来水来自海上", true)]
    public void Case030_文本回文(string text, bool expected)
    {
        Assert.Equal(expected, Case030.IsPalindromeText(text));
    }

    // ── 031 星期 ──────────────────────────────────────────────
    [Theory]
    [InlineData(DayOfWeek.Monday, 1)]
    [InlineData(DayOfWeek.Saturday, 6)]
    [InlineData(DayOfWeek.Sunday, 7)]
    public void Case031_ISO星期编号(DayOfWeek day, int expected)
    {
        Assert.Equal(expected, Case031.IsoNumber(day));
    }

    [Fact]
    public void Case031_2026年12月8日是周二()
    {
        Assert.Equal("星期二", Case031.ChineseName(new DateTime(2026, 12, 8).DayOfWeek));
    }

    // ── 036 算素数 ────────────────────────────────────────────
    [Fact]
    public void Case036_前15个素数()
    {
        var primes = Case036.InfinitePrimes().Take(15).ToArray();
        Assert.Equal([2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37, 41, 43, 47], primes);
    }

    [Fact]
    public void Case036_第1000个素数是7919()
    {
        Assert.Equal(7919, Case036.InfinitePrimes().ElementAt(999));
    }

    // ── 037 排序 ──────────────────────────────────────────────
    [Fact]
    public void Case037_冒泡与ArraySort一致()
    {
        int[] source = [64, 34, 25, 12, 22, 11, 90, 5, 77, 43];
        var bubble = Case037.Bubble(source);
        var builtin = (int[])source.Clone();
        Array.Sort(builtin);
        Assert.Equal(builtin, bubble);
        int[] untouched = [64, 34, 25, 12, 22, 11, 90, 5, 77, 43];
        Assert.Equal(untouched, source);   // 未被改
    }

    // ── 039 有序插入 ──────────────────────────────────────────
    [Fact]
    public void Case039_插入后仍有序()
    {
        foreach (var v in new[] { 6, 0, 10, 3, 4 })
        {
            var list = new List<int> { 1, 3, 5, 7, 9 };
            var result = Case039.InsertByBinary(list, v);
            Assert.Equal(result.OrderBy(x => x), result);
            Assert.Contains(v, result);
        }
    }

    [Fact]
    public void Case039_二分与线性结果一致()
    {
        foreach (var v in new[] { -5, 0, 1, 3, 5, 9, 11 })
        {
            var a = Case039.InsertByScan([1, 3, 5, 7, 9], v);
            var b = Case039.InsertByBinary([1, 3, 5, 7, 9], v);
            Assert.Equal(a, b);
        }
    }

    // ── 044 矩阵相加 ──────────────────────────────────────────
    [Fact]
    public void Case044_矩阵相加正确()
    {
        int[,] a = { { 1, 2 }, { 3, 4 } };
        int[,] b = { { 10, 20 }, { 30, 40 } };
        var sum = Case044.Add(a, b);
        Assert.Equal(11, sum[0, 0]);
        Assert.Equal(22, sum[0, 1]);
        Assert.Equal(33, sum[1, 0]);
        Assert.Equal(44, sum[1, 1]);
    }

    [Fact]
    public void Case044_尺寸不符抛异常()
    {
        int[,] a = new int[2, 2];
        int[,] b = new int[3, 2];
        Assert.Throws<ArgumentException>(() => Case044.Add(a, b));
    }

    // ── 047 交换变量 ──────────────────────────────────────────
    [Fact]
    public void Case047_ref传递能真正交换()
    {
        int x = 1, y = 2;
        Swap(ref x, ref y);
        Assert.Equal((2, 1), (x, y));

        static void Swap(ref int a, ref int b) => (a, b) = (b, a);
    }

    // ── 048 比大小 ────────────────────────────────────────────
    [Theory]
    [InlineData(3, 1, 2, 3)]
    [InlineData(9, 9, 1, 9)]
    [InlineData(-5, -1, -9, -1)]
    public void Case048_三数最大值(int a, int b, int c, int expected)
    {
        Assert.Equal(expected, Math.Max(a, Math.Max(b, c)));
        Assert.Equal(expected, new[] { a, b, c }.Max());
    }

    // ── 050 随机数 ────────────────────────────────────────────
    [Fact]
    public void Case050_固定种子可复现()
    {
        Assert.Equal(new Random(42).Next(100), new Random(42).Next(100));
    }

    [Fact]
    public void Case050_Next区间左闭右开()
    {
        var values = Enumerable.Range(0, 3000).Select(_ => Random.Shared.Next(1, 7)).ToList();
        Assert.All(values, v => Assert.InRange(v, 1, 6));   // 永不出现 7
    }

    [Fact]
    public void Case050_洗牌不丢元素()
    {
        var deck = Enumerable.Range(1, 10).ToList();
        Case050.Shuffle(deck);
        Assert.Equal(Enumerable.Range(1, 10), deck.OrderBy(x => x));
    }

    // ── 051 / 052 / 053 / 054 位运算 ──────────────────────────
    [Theory]
    [InlineData(202, 172, 136)]   // 0b11001010 & 0b10101100 = 0b10001000 = 136
    public void Case051_按位与(int a, int b, int expected)
    {
        Assert.Equal(expected, a & b);
    }

    [Fact]
    public void Case051_掩码取低4位()
    {
        Assert.Equal(10, 0b_1100_1010 & 0b_1111);
        Assert.Equal(15, 255 & 0b_1111);
        Assert.Equal(0, 256 & 0b_1111);
    }

    [Fact]
    public void Case052_标志位组合与判断()
    {
        var perm = Case052.Access.Read | Case052.Access.Write;
        Assert.Equal(3, (int)perm);
        Assert.True((perm & Case052.Access.Read) != 0);
        Assert.False((perm & Case052.Access.Admin) != 0);

        var removed = perm & ~Case052.Access.Write;
        Assert.Equal(1, (int)removed);
    }

    [Fact]
    public void Case053_异或找唯一奇数次()
    {
        int[] data = [3, 5, 3, 7, 5, 3, 7, 11, 3];
        Assert.Equal(11, data.Aggregate(0, (a, x) => a ^ x));
    }

    [Fact]
    public void Case053_异或找两个只出现一次的数()
    {
        var (x, y) = Case053.FindTwoOdd([2, 4, 6, 8, 2, 4]);
        Assert.Equal([6, 8], new[] { x, y }.OrderBy(v => v).ToArray());
    }

    [Theory]
    [InlineData(0, -1)]
    [InlineData(5, -6)]
    [InlineData(10, -11)]
    public void Case054_按位取反等于负值减一(int n, int expected)
    {
        Assert.Equal(expected, ~n);
        Assert.Equal(-n - 1, ~n);
    }

    [Fact]
    public void Case054_无符号右移与算术右移不同()
    {
        Assert.Equal(-1 >> 1, -1);
        Assert.Equal(int.MaxValue, -1 >>> 1);
        Assert.Equal(16, 256 >> 4);
        Assert.Equal(16, 256 >>> 4);
    }

    // ── 060 字符串长度 ────────────────────────────────────────
    [Fact]
    public void Case060_emoji占两个codeunit()
    {
        Assert.Equal(4, "a👍b".Length);                       // code unit：a + 2 + b
        Assert.Equal(3, new System.Globalization.StringInfo("a👍b").LengthInTextElements);
        Assert.Equal(2, "👍".Length);
        Assert.Equal(1, new System.Globalization.StringInfo("👍").LengthInTextElements);
    }

    [Fact]
    public void Case060_中文UTF8三字节()
    {
        Assert.Equal(2, "中文".Length);
        Assert.Equal(6, System.Text.Encoding.UTF8.GetByteCount("中文"));
    }

    // ── 061 杨辉三角 ──────────────────────────────────────────
    [Fact]
    public void Case061_前5行内容正确()
    {
        var rows = Case061.Roll(5).ToArray();
        Assert.Equal([1], rows[0]);
        Assert.Equal([1, 1], rows[1]);
        Assert.Equal([1, 2, 1], rows[2]);
        Assert.Equal([1, 3, 3, 1], rows[3]);
        Assert.Equal([1, 4, 6, 4, 1], rows[4]);
    }

    [Fact]
    public void Case061_滚动法与二维数组一致()
    {
        Assert.Equal(Case061.GridRows(12), Case061.Roll(12));
    }

    [Fact]
    public void Case061_二项式系数()
    {
        Assert.Equal(1, Case061.Binomial(5, 0));
        Assert.Equal(5, Case061.Binomial(5, 1));
        Assert.Equal(10, Case061.Binomial(5, 2));
        Assert.Equal(252, Case061.Binomial(10, 5));
    }

    // ── 062 查找字符串 ────────────────────────────────────────
    [Fact]
    public void Case062_大小写敏感与不敏感()
    {
        const string text = "The quick brown fox";
        Assert.Equal(16, text.IndexOf("fox", StringComparison.Ordinal));
        Assert.Equal(-1, text.IndexOf("FOX", StringComparison.Ordinal));
        Assert.Equal(16, text.IndexOf("FOX", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Case062_查找所有出现位置()
    {
        Assert.Equal([0, 2, 4], Case062.AllIndexes("ababab", "ab"));
        Assert.Empty(Case062.AllIndexes("abab", "z"));
    }

    // ── 068 旋转数列 ──────────────────────────────────────────
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(7)]
    [InlineData(10)]
    [InlineData(-2)]
    public void Case068_两种旋转法一致(int k)
    {
        int[] origin = [1, 2, 3, 4, 5, 6, 7];
        Assert.Equal(Case068.BufferRotate(origin, k), Case068.ReverseRotate(origin, k));
        int[] untouched = [1, 2, 3, 4, 5, 6, 7];
        Assert.Equal(untouched, origin);   // 原数组未改
    }

    [Fact]
    public void Case068_右移3位结果()
    {
        int[] origin = [1, 2, 3, 4, 5, 6, 7];
        Assert.Equal([5, 6, 7, 1, 2, 3, 4], Case068.ReverseRotate(origin, 3));
    }

    // ── 069 约瑟夫环 ──────────────────────────────────────────
    [Fact]
    public void Case069_两种模拟结果一致()
    {
        Assert.Equal(Case069.SimulateByList(10, 3), Case069.SimulateByQueue(10, 3));
    }

    [Fact]
    public void Case069_出列顺序与幸存者()
    {
        var order = Case069.SimulateByList(10, 3);
        Assert.Equal([3, 6, 9, 2, 7, 1, 8, 5, 10, 4], order);
        Assert.Equal(4, order[^1]);
    }

    [Fact]
    public void Case069_递推公式()
    {
        Assert.Equal(3, Case069.LastSurvivor(5, 3));    // 0 基
        Assert.Equal(30, Case069.LastSurvivor(41, 3));  // 1 基为 31
    }

    // ── 077 遍历 ──────────────────────────────────────────────
    [Fact]
    public void Case077_四种遍历结果一致()
    {
        var output = SampleRunner.Run("077");
        Assert.Contains("四种结果一致：True", output);
        Assert.Contains("RemoveAll", output);
    }

    // ── 080 猴子分桃 ──────────────────────────────────────────
    [Fact]
    public void Case080_五只猴子最少3121个()
    {
        Assert.Equal(3121, Case080.MinPeaches(5));
    }

    [Fact]
    public void Case080_三只猴子可整分()
    {
        var total = Case080.MinPeaches(3);
        Assert.StartsWith("✓", Case080.Verify(3, total));
    }

    // ── 082 八进制 ────────────────────────────────────────────
    [Theory]
    [InlineData("0", 0)]
    [InlineData("7", 7)]
    [InlineData("10", 8)]
    [InlineData("777", 511)]
    [InlineData("12345", 5349)]
    public void Case082_八进制转换(string octal, int expected)
    {
        Assert.Equal(expected, Case082.FromOctalManual(octal));
        Assert.Equal(expected, Convert.ToInt32(octal, 8));
    }

    [Fact]
    public void Case082_非法八进制抛异常()
    {
        Assert.Throws<FormatException>(() => Case082.FromOctalManual("8"));
        Assert.Throws<FormatException>(() => Case082.FromOctalManual("19"));
    }

    // ── 083 制作奇数 ──────────────────────────────────────────
    [Theory]
    [InlineData("12345", "54321")]
    [InlineData("248", null)]
    [InlineData("111", "111")]
    [InlineData("2468", null)]
    public void Case083_制作最大奇数(string input, string? expected)
    {
        Assert.Equal(expected, Case083.LargestOdd(input));
    }

    [Fact]
    public void Case083_结果末位必为奇数()
    {
        foreach (var input in new[] { "12345", "9870", "111", "13579" })
        {
            var result = Case083.LargestOdd(input);
            Assert.NotNull(result);
            Assert.True((result![^1] - '0') % 2 == 1);
        }
    }

    // ── 085 整除 ────────────────────────────────────────────
    [Theory]
    [InlineData(7, 3, 2, 1)]
    [InlineData(-7, 3, -2, -1)]    // C# 向零取整
    [InlineData(7, -3, -2, 1)]
    [InlineData(-7, -3, 2, -1)]
    public void Case085_除法向零取整(int a, int b, int expectedQ, int expectedR)
    {
        Assert.Equal(expectedQ, a / b);
        Assert.Equal(expectedR, a % b);
    }

    [Theory]
    [InlineData(-7, 3, 2)]   // Python 的 -7 % 3 == 2
    [InlineData(-1, 3, 2)]
    [InlineData(7, 3, 1)]
    public void Case085_非负取模与Python一致(int a, int b, int expected)
    {
        Assert.Equal(expected, Case085.Mod(a, b));
    }

    // ── 088 打印星号 ──────────────────────────────────────────
    [Fact]
    public void Case088_各图形行数与形状()
    {
        Assert.Equal(5, Case088.RightTriangle(5).Count);
        Assert.Equal(5, Case088.Isosceles(5).Count);
        Assert.Equal(4, Case088.HollowSquare(4).Count);
        Assert.Equal(9, Case088.Hourglass(5).Count);      // 2n-1
        Assert.Equal(5, Case088.Pyramid(5).Count);

        Assert.Equal("*****", Case088.RightTriangle(5)[^1]);
        Assert.Equal("*  *", Case088.HollowSquare(4)[1]);   // 空心行：星号 + 两个空格 + 星号
    }

    [Fact]
    public void Case088_等腰三角形对称()
    {
        var lines = Case088.Isosceles(5);
        Assert.StartsWith("    *", lines[0]);
        Assert.Equal(9, lines[^1].Trim().Length);   // 2*5-1
    }

    // ── 090 列表详解 ──────────────────────────────────────────
    [Fact]
    public void Case090_容量按2倍扩容()
    {
        var list = new List<int>();
        var capacities = new List<int>();
        for (var i = 1; i <= 20; i++)
        {
            list.Add(i);
            if (capacities.Count == 0 || capacities[^1] != list.Capacity) capacities.Add(list.Capacity);
        }
        Assert.Equal([4, 8, 16, 32], capacities);
    }

    [Fact]
    public void Case090_TrimExcess收缩容量()
    {
        var list = new List<int>(1000) { 1, 2, 3 };
        Assert.Equal(1000, list.Capacity);
        list.TrimExcess();
        Assert.Equal(3, list.Capacity);
    }

    // ── 096 复读次数 ──────────────────────────────────────────
    [Fact]
    public void Case096_重叠与不重叠口径不同()
    {
        Assert.Equal(3, Case096.CountOverlapping("aaaa", "aa"));
        Assert.Equal(2, Case096.CountNonOverlapping("aaaa", "aa"));

        Assert.Equal(3, Case096.CountNonOverlapping("abcabcabc", "abc"));
        Assert.Equal(0, Case096.CountNonOverlapping("hello", "z"));
    }

    // ── 099 磁盘读写 ──────────────────────────────────────────
    [Fact]
    public void Case099_合并排序去重()
    {
        var output = SampleRunner.Run("099");
        Assert.Contains("本结果匹配：True", output);
        Assert.Contains("10, 20, 30, 30, 50, 60, 70, 80", output);
    }

    // ── 100 列表转字典 ────────────────────────────────────────
    [Fact]
    public void Case100_词频统计()
    {
        var output = SampleRunner.Run("100");
        Assert.Contains("a 出现 3 次", output);
        Assert.Contains("b 出现 2 次", output);
    }

    [Fact]
    public void Case100_重复键会抛异常()
    {
        var dup = new[] { ("cat", 1), ("cat", 2) };
        Assert.Throws<ArgumentException>(() => dup.ToDictionary(p => p.Item1, p => p.Item2));
    }
}
