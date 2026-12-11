using System.Diagnostics;
using System.Text;
using Xunit;

namespace CSharpCases.Tests;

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
/// </summary>
public sealed class SmokeTests
{
    /// <summary>仓库根目录（含 Samples/ 的那一层）。</summary>
    private static string RepoRoot
    {
        get
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, "Samples")))
                dir = dir.Parent;
            return dir?.FullName
                   ?? throw new InvalidOperationException("找不到仓库根目录（含 Samples/ 的那层）");
        }
    }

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
        var exe = Path.Combine(SamplesDir, number, "bin", "Release", "net10.0-windows",
                               $"Sample{number[4..]}.dll");
        Assert.True(File.Exists(exe),
            $"{number} 还没编译：{exe}\n先跑 dotnet build Samples/{number}，或 scripts/build_samples.py");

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
