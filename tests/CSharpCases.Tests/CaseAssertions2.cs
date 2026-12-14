using Xunit;

namespace CSharpCases.Tests;

/// <summary>
/// 188~200 题（.NET 基础库专题）的关键值断言。
///
/// 这批题都已经改造成「每文件一个可独立运行的 Exe」（Samples/CaseNNN）。
/// 它们的算法方法没有暴露给测试项目（也没有必要暴露——直接用会更方便，但那样
/// 就测不到「能不能 dotnet run」这件事），所以统一用 SampleRunner 起子进程，
/// 断言 stdout 里的关键句。这样一条断言同时锁住两件事：算得对、跑得起来。
///
/// 有随机/计时成分的题（189/194/200）只断言结构性文案，
/// 具体数值每次都在变，断死会常年飘红。
///
/// 归属 <see cref="SamplesBuiltCollection"/>：这些断言要起子进程执行 SampleNNN.dll，
/// 必须等夹具把示例编译完再跑。
/// </summary>
[Collection(SamplesBuiltCollection.Name)]
public sealed class CaseAssertions2
{
    // ── 188 有理数与分数 ──────────────────────────────────────
    [Fact]
    public void Case188_构造即约分且符号归到分子()
    {
        var output = SampleRunner.Run("188");
        Assert.Contains("new Fraction(2, 4)      → 1/2", output);
        Assert.Contains("new Fraction(1, -2)     → -1/2", output);
        Assert.Contains("new Fraction(-6, -8)    → 3/4", output);
    }

    [Fact]
    public void Case188_分数没有浮点误差()
    {
        var output = SampleRunner.Run("188");
        // double 版是 False，分数版是 True —— 这是整题的核心对照
        Assert.Contains("double：0.1 + 0.2 == 0.3 ？ False", output);
        Assert.Contains("0.30000000000000004", output);
        Assert.Contains("分数：  1/10 + 2/10 = 3/10，== 3/10 ？ True", output);
    }

    [Fact]
    public void Case188_调和级数H10等于7381比2520()
    {
        var output = SampleRunner.Run("188");
        Assert.Contains("精确：7381/2520", output);
        Assert.Contains("1/2 + 2/3 = 7/6", output);
        Assert.Contains("1/2 ÷ 2/3 = 3/4", output);
    }

    [Fact]
    public void Case188_连分数收敛到π且分母为0抛异常()
    {
        var output = SampleRunner.Run("188");
        Assert.Contains("22/7", output);
        Assert.Contains("355/113", output);
        Assert.Contains("103993/33102", output);
        Assert.Contains("DivideByZeroException：分母不能为 0", output);
    }

    // ── 189 随机数 ────────────────────────────────────────────
    [Fact]
    public void Case189_同种子可复现()
    {
        var output = SampleRunner.Run("189");
        Assert.Contains("两次完全一致：True", output);
        Assert.Contains("Random.Shared", output);
    }

    [Fact]
    public void Case189_区间语义与取模偏差()
    {
        var output = SampleRunner.Run("189");
        // Next(10,10) 返回 min；Next(10,5) 才抛
        Assert.Contains("min == max，直接返回 min", output);
        Assert.Contains("min > max 才是真错", output);
        Assert.Contains("不要自己 %", output);
    }

    [Fact]
    public void Case189_费雪耶茨洗牌偏差远小于朴素交换()
    {
        var output = SampleRunner.Run("189");
        Assert.Contains("最大偏差：", output);
        Assert.Contains("Fisher-Yates", output);
        // 朴素交换的概率分布是 4:5:5:5:5:4，这行结论必须出现
        Assert.Contains("4:5:5:5:5:4", output);
    }

    [Fact]
    public void Case189_密码学随机与加权抽样()
    {
        var output = SampleRunner.Run("189");
        Assert.Contains("RandomNumberGenerator", output);
        Assert.Contains("6 位数字验证码：", output);
        Assert.Contains("|x| ≤ 1：", output);
        Assert.Contains("|x| ≤ 3：", output);
    }

    // ── 190 日期时间 ──────────────────────────────────────────
    [Fact]
    public void Case190_Kind不参与运算这个坑()
    {
        var output = SampleRunner.Run("190");
        Assert.Contains("b - a = 08:00:00", output);
        Assert.Contains("DateTime 减法只比字面数字", output);
        // DateTimeOffset 才是正解
        Assert.Contains("A == B ？ True", output);
        Assert.Contains(".DateTime 几乎总是错的", output);
    }

    [Fact]
    public void Case190_AddMonths会夹到月末()
    {
        var output = SampleRunner.Run("190");
        Assert.Contains("AddMonths(1)  → 2026-02-28", output);
        Assert.Contains("闰日 2024-02-29 + 1 年 → 2025-02-28", output);
    }

    [Fact]
    public void Case190_跨天算天数别用TotalDays()
    {
        var output = SampleRunner.Run("190");
        // (int)TotalDays 把 2 小时截断成 0，这正是要讲的坑
        Assert.Contains("(int)span.TotalDays = 0", output);
        Assert.Contains("日历上差 1 天", output);
    }

    // ── 191 时区 ──────────────────────────────────────────────
    [Fact]
    public void Case191_中国时区不支持夏令时()
    {
        var output = SampleRunner.Run("191");
        Assert.Contains("支持夏令时                     = False", output);
        Assert.Contains("1986~1991 实行过夏令时", output);
    }

    [Fact]
    public void Case191_夏令时两个陷阱()
    {
        var output = SampleRunner.Run("191");
        // 春季跳表：不存在的时刻
        Assert.Contains("IsInvalidTime = True", output);
        Assert.Contains("ArgumentException", output);
        // 秋季回拨：重复的时刻
        Assert.Contains("IsAmbiguousTime = True", output);
        Assert.Contains("存储时永远存 UTC 或 DateTimeOffset", output);
    }

    [Fact]
    public void Case191_同一瞬间换算到多个时区()
    {
        var output = SampleRunner.Run("191");
        Assert.Contains("上海：2026-03-15 20:00", output);
        Assert.Contains("东京：2026-03-15 21:00", output);
    }

    // ── 192 日历 ──────────────────────────────────────────────
    [Fact]
    public void Case192_月历对齐正确()
    {
        var output = SampleRunner.Run("192");
        // 2026 年 3 月 1 日是周日，周一开头的网格里第一行应该全是空位
        Assert.Contains("Mon Tue Wed Thu Fri Sat Sun", output);
        Assert.Contains("2026 年 3 月", output);
        // 周日开头版本：1 号落在第一格
        Assert.Contains("Sun Mon Tue Wed Thu Fri Sat", output);
    }

    [Fact]
    public void Case192_同一时刻九种历法()
    {
        var output = SampleRunner.Run("192");
        Assert.Contains("公历 Gregorian   2026-03-15", output);
        Assert.Contains("中国农历 ChineseLunisolar", output);
        Assert.Contains("伊斯兰历 Hijri", output);
        Assert.Contains("共 9 种", output);
    }

    [Fact]
    public void Case192_GetYear不需要加1900()
    {
        var output = SampleRunner.Run("192");
        Assert.Contains("GetYear(2026-03-15) = 2026", output);
        Assert.Contains("会算错", output);
    }

    // ── 193 路径操作 ──────────────────────────────────────────
    [Fact]
    public void Case193_Combine会被绝对路径顶掉()
    {
        var output = SampleRunner.Run("193");
        Assert.Contains("绝对路径直接顶掉前面的", output);
        Assert.Contains("路径穿越漏洞入口", output);
    }

    [Fact]
    public void Case193_StartsWith校验是假阳性()
    {
        var output = SampleRunner.Run("193");
        // case193-safe 与 case193-safeevil 前缀相同，StartsWith 会被骗
        Assert.Contains("假阳性", output);
        Assert.Contains("→ 在目录内：False", output);
    }

    [Fact]
    public void Case193_双扩展名是攻击手法()
    {
        var output = SampleRunner.Run("193");
        Assert.Contains("a.tar.gz             扩展名 = \".gz\"", output);
        Assert.Contains(".gitignore           扩展名 = \".gitignore\"", output);
    }

    // ── 194 路径 API 对比 ─────────────────────────────────────
    [Fact]
    public void Case194_FileInfo会缓存元数据()
    {
        var output = SampleRunner.Run("194");
        Assert.Contains("磁盘上删掉文件后（不 Refresh）：cached.Exists = True", output);
        Assert.Contains("手动 cached.Refresh() 之后：cached.Exists = False", output);
    }

    [Fact]
    public void Case194_静态与对象两种风格()
    {
        var output = SampleRunner.Run("194");
        Assert.Contains("静态风格（Path / File）", output);
        Assert.Contains("对象风格（FileInfo）", output);
        Assert.Contains("复用 FileInfo 对象", output);
    }

    // ── 195 文件操作 ──────────────────────────────────────────
    [Fact]
    public void Case195_字节数与字符数不同()
    {
        var output = SampleRunner.Run("195");
        Assert.Contains("字符数 = 12，字节数 = 33", output);
    }

    [Fact]
    public void Case195_共享模式看双方意图是否兼容()
    {
        var output = SampleRunner.Run("195");
        Assert.Contains("IOException", output);
        Assert.Contains("双方声明的共享意图是否兼容", output);
        Assert.Contains("打开成功", output);
    }

    [Fact]
    public void Case195_没Flush就可能丢日志()
    {
        var output = SampleRunner.Run("195");
        Assert.Contains("Flush(flushToDisk: true)", output);
        Assert.Contains("已 Write 到缓冲区，未 Flush", output);
    }

    // ── 196 临时文件 ──────────────────────────────────────────
    [Fact]
    public void Case196_GetTempFileName的三个坑()
    {
        var output = SampleRunner.Run("196");
        Assert.Contains("坑 1：它在磁盘上留下一个真文件", output);
        Assert.Contains("坑 2：名字格式固定为 tmpXXXX.tmp", output);
        Assert.Contains("坑 3：名字可预测", output);
        // 只有名字、不碰磁盘的那个才是好选择
        Assert.Contains("不创建文件、随机性强", output);
    }

    [Fact]
    public void Case196_DeleteOnClose最省心但有限制()
    {
        var output = SampleRunner.Run("196");
        Assert.Contains("using 块结束后 File.Exists = False", output);
        Assert.Contains("FileShare.None", output);
    }

    [Fact]
    public void Case196_CreateNew才是原子创建()
    {
        var output = SampleRunner.Run("196");
        Assert.Contains("FileMode.CreateNew", output);
        Assert.Contains("第二次 CreateNew", output);
    }

    // ── 197 泛型与约束 ────────────────────────────────────────
    [Fact]
    public void Case197_六类约束与顺序规则()
    {
        var output = SampleRunner.Run("197");
        Assert.Contains("Max(3, 7)            = 7", output);
        Assert.Contains("Max(\"apple\", \"banana\")= banana", output);
        Assert.Contains("必须放最后", output);
        Assert.Contains("CS0401", output);
    }

    [Fact]
    public void Case197_unmanaged约束信号大小()
    {
        var output = SampleRunner.Run("197");
        Assert.Contains("SizeOfUnmanaged<int>()    = 4 字节", output);
        Assert.Contains("SizeOfUnmanaged<Guid>()   = 16 字节", output);
    }

    [Fact]
    public void Case197_泛型运行时具体化()
    {
        var output = SampleRunner.Run("197");
        Assert.Contains("typeof(List<int>) == typeof(List<string>) ？ False", output);
    }

    // ── 198 二进制打包 ────────────────────────────────────────
    [Fact]
    public void Case198_字节序与三套API()
    {
        var output = SampleRunner.Run("198");
        Assert.Contains("BitConverter.IsLittleEndian = True", output);
        Assert.Contains("小端 WriteInt32LittleEndian → 04 03 02 01", output);
        Assert.Contains("大端 WriteInt32BigEndian    → 01 02 03 04", output);
        Assert.Contains("网络字节序", output);
    }

    [Fact]
    public void Case198_打包解包往返一致()
    {
        var output = SampleRunner.Run("198");
        Assert.Contains("共 36 字节", output);
        Assert.Contains("magic    = 43 41 53 45", output);
        Assert.Contains("解包结果：name=\"宁波港\", version=2, values=[10, 20, 30, -40]", output);
    }

    [Fact]
    public void Case198_struct直接memcpy有padding()
    {
        var output = SampleRunner.Run("198");
        Assert.Contains("padding", output);
        Assert.Contains("长度前缀为什么必须有", output);
    }

    // ── 199 深浅拷贝 ──────────────────────────────────────────
    [Fact]
    public void Case199_struct赋值不是深拷贝()
    {
        var output = SampleRunner.Run("199");
        Assert.Contains("s1.Number = 1, s2.Number = 99", output);
        Assert.Contains("ReferenceEquals(s1.Items, s2.Items) = True", output);
        Assert.Contains("「struct 赋值是深拷贝」是错的", output);
    }

    [Fact]
    public void Case199_浅拷贝共享内部引用()
    {
        var output = SampleRunner.Run("199");
        Assert.Contains("ReferenceEquals(orig, shallow) = False", output);
        Assert.Contains("ReferenceEquals(orig.Tags, shallow.Tags) = True", output);
        Assert.Contains("变成杭州", output);
    }

    [Fact]
    public void Case199_深拷贝完全独立()
    {
        var output = SampleRunner.Run("199");
        Assert.Contains("ReferenceEquals(orig2.Tags, deep.Tags) = False", output);
        Assert.Contains("orig2.Home.City = 宁波", output);
        Assert.Contains("ReferenceEquals(orig3.Tags, json.Tags) = False", output);
    }

    [Fact]
    public void Case199_字符串不可变所以不怕浅拷贝()
    {
        var output = SampleRunner.Run("199");
        Assert.Contains("str = \"hello\", str2 = \"hello world\"", output);
        Assert.Contains("不可变", output);
    }

    // ── 200 线程与异步 ────────────────────────────────────────
    [Fact]
    public void Case200_竞态复现后两种修法都正确()
    {
        var output = SampleRunner.Run("200");
        // 无保护时必然丢更新（具体数字每次不同，只断言「丢了」和「不等于 800000」）
        Assert.Contains("期望 800,000", output);
        Assert.Contains("这就是竞态", output);
        // lock 与 Interlocked 版本必须一次不丢
        Assert.Contains("lock 版本结果：800,000", output);
        Assert.Contains("Interlocked 版本结果：800,000", output);
    }

    [Fact]
    public void Case200_并发比串行快且不占线程()
    {
        var output = SampleRunner.Run("200");
        Assert.Contains("串行 4 × 100ms", output);
        Assert.Contains("并发 4 × 100ms", output);
        Assert.Contains("Task.Delay 期间不占线程", output);
    }

    [Fact]
    public void Case200_并发集合与取消()
    {
        var output = SampleRunner.Run("200");
        Assert.Contains("ConcurrentBag 装进 10,000 个（应 10,000）", output);
        Assert.Contains("ConcurrentDictionary 计数 = 10,000（应 10,000）", output);
        Assert.Contains("完成 0 个，取消 10 个", output);
    }
}
