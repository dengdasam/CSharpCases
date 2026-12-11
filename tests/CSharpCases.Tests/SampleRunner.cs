using System.Diagnostics;
using System.Text;

namespace CSharpCases.Tests;

/// <summary>
/// 按用户的真实方式跑一题示例：起子进程执行 Samples/CaseNNN 的产物，把 stdout 抓回来。
///
/// 为什么不在测试进程里直接调 Run()？因为新写法是「每文件一个可独立运行的 Exe」，
/// Run() 变成了 void、把内容写到控制台。要验证输出，就只能真跑一遍。
/// 好处是顺便把「能不能 dotnet run 起来」这件事也测了。
/// </summary>
public static class SampleRunner
{
    private static readonly string SamplesDir = FindSamplesDir();

    private static string FindSamplesDir()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, "Samples")))
            dir = dir.Parent;
        if (dir is null) throw new InvalidOperationException("找不到含 Samples/ 的仓库根目录");
        return Path.Combine(dir.FullName, "Samples");
    }

    /// <summary>跑一题，返回 stdout。失败就抛，带完整上下文，方便定位。</summary>
    public static string Run(string number)
    {
        var dll = Path.Combine(SamplesDir, $"Case{number}", "bin", "Release", "net10.0-windows", $"Sample{number}.dll");
        if (!File.Exists(dll))
            throw new InvalidOperationException($"还没编译：{dll}\n先跑 dotnet build Samples/Case{number}");

        var psi = new ProcessStartInfo("dotnet", $"\"{dll}\"")
        {
            WorkingDirectory = Path.GetDirectoryName(dll)!,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            RedirectStandardInput = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
            UseShellExecute = false,
        };

        using var p = Process.Start(psi)!;
        p.StandardInput.Close();
        var stdout = p.StandardOutput.ReadToEnd();
        var stderr = p.StandardError.ReadToEnd();

        if (!p.WaitForExit(60_000))
        {
            try { p.Kill(entireProcessTree: true); } catch { /* 已退出 */ }
            throw new TimeoutException($"{number} 超过 60 秒没结束");
        }
        if (p.ExitCode != 0)
            throw new InvalidOperationException($"{number} 退出码 {p.ExitCode}\nstderr:\n{stderr}");

        return stdout;
    }

    /// <summary>编号 + 三位数字都能传：Run("1") 和 Run("001") 等价。</summary>
    public static string Run(int number) => Run(number.ToString("D3"));
}
