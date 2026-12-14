using System.Diagnostics;
using System.Text;
using Xunit;

namespace CSharpCases.Tests;

/// <summary>
/// 关键：先把 189 个示例并发编译完，再放 smoke test 进来跑。
///
/// 如果让每个测试自己触发构建，xUnit 默认并发跑测试类，会变成「189 个进程
/// 同时抢 dotnet build」，反而更慢、还可能互相锁 obj 目录。所以用集合夹具
/// 在测试开始前一次性编完（4 路并发，约两分钟），测试本身只负责跑进程。
/// </summary>
public sealed class SamplesBuiltFixture : IDisposable
{
    public SamplesBuiltFixture()
    {
        var numbers = SmokeTests.CaseNumbers();
        SampleBuilder.BuildAll(numbers);
        BuiltCount = numbers.Count;
    }

    public int BuiltCount { get; }

    public void Dispose() { }
}

[CollectionDefinition(Name)]
public sealed class SamplesBuiltCollection : ICollectionFixture<SamplesBuiltFixture>
{
    public const string Name = "SamplesBuilt";
}

/// <summary>
/// 冒烟测试：把 Samples/CaseNNN 编出来的可执行文件当进程跑一遍。
///
/// 这跟用户的真实使用方式完全一致——`dotnet run --project Samples/Case001`
/// 的底层就是 `dotnet Sample001.dll`。所以这里不反射、不引用程序集，
/// 直接起子进程，检查四件事：
///   1. 退出码 0（没崩）
///   2. stderr 空（没有未处理异常）
///   3. stdout 非空（真打了东西）
///   4. 不超时（没有死循环）
///
/// 具体业务断言的测试写在 CaseAssertions.cs 里。
///
/// 编译由 <see cref="SamplesBuiltFixture"/> 在测试开始前统一完成，
/// 所以 clone 后直接 `dotnet test` 就能跑，不必先手动 build。
/// </summary>
[Collection(SamplesBuiltCollection.Name)]
public sealed class SmokeTests
{
    /// <summary>仓库根目录（含 Samples/ 的那一层）。</summary>
    private static string RepoRoot => SampleBuilder.RepoRoot;

    private static readonly string SamplesDir = Path.Combine(RepoRoot, "Samples");

    /// <summary>扫盘取出所有示例编号。新增 Samples/CaseNNN 目录会自动被纳入。</summary>
    public static IReadOnlyList<string> CaseNumbers()
    {
        var list = new List<string>();
        if (!Directory.Exists(SamplesDir)) return list;
        foreach (var d in Directory.GetDirectories(SamplesDir).OrderBy(x => x, StringComparer.Ordinal))
        {
            var name = Path.GetFileName(d);
            if (name.Length == 7 && name.StartsWith("Case", StringComparison.Ordinal)
                && name[4..].All(char.IsDigit))
                list.Add(name);
        }
        return list;
    }

    public static TheoryData<string> AllCaseNumbers()
    {
        var data = new TheoryData<string>();
        foreach (var n in CaseNumbers()) data.Add(n);
        return data;
    }

    [Fact]
    public void 示例目录里至少有_100_题()
    {
        Assert.True(CaseNumbers().Count >= 100, $"只找到 {CaseNumbers().Count} 个 Samples/CaseNNN");
    }

    [Fact]
    public void 编号唯一且格式为_Case_加三位数字()
    {
        var numbers = CaseNumbers();
        Assert.Equal(numbers.Count, numbers.Distinct().Count());
        Assert.All(numbers, n => Assert.Matches(@"^Case\d{3}$", n));
    }

    [Theory]
    [MemberData(nameof(AllCaseNumbers))]
    public void 每题都能独立运行且有输出(string number)
    {
        // 夹具已经编过一遍；这里再校验一次，是为了「单独跑某个 case」时也能自动补编
        SampleBuilder.EnsureBuilt(number);

        var exe = SampleBuilder.ArtifactPath(number);
        Assert.True(File.Exists(exe), $"{number} 的编译产物不见了：{exe}");

        var psi = new ProcessStartInfo("dotnet", $"\"{exe}\"")
        {
            WorkingDirectory = Path.GetDirectoryName(exe)!,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            RedirectStandardInput = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
            UseShellExecute = false,
        };

        using var p = Process.Start(psi)!;
        p.StandardInput.Close();          // 没有交互输入，立刻给对方一个 EOF
        var stdout = p.StandardOutput.ReadToEnd();
        var stderr = p.StandardError.ReadToEnd();

        if (!p.WaitForExit(60_000))
        {
            try { p.Kill(entireProcessTree: true); } catch { /* 可能刚好退出 */ }
            Assert.Fail($"{number} 超过 60 秒没结束，疑似死循环");
        }

        Assert.True(p.ExitCode == 0, $"{number} 退出码 {p.ExitCode}。stderr:\n{stderr}");
        Assert.True(string.IsNullOrWhiteSpace(stderr), $"{number} 往 stderr 写了东西：\n{stderr}");
        Assert.False(string.IsNullOrWhiteSpace(stdout), $"{number} 一行输出都没有");
    }
}
