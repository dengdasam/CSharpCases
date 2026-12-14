using System.Collections.Concurrent;
using System.Diagnostics;

namespace CSharpCases.Tests;

/// <summary>
/// 示例项目的按需构建器。
///
/// 为什么需要它：<c>Samples/</c> 下 189 个示例项目**不纳入解决方案**
/// （理由见 README「为什么每道题是独立 Exe」），所以 <c>dotnet test</c> 不会顺带
/// 编译它们。而 SmokeTests 要把每题的 exe 当进程真跑一遍，没有 dll 就没法跑。
///
/// 早先的做法是「让用户自己先跑 scripts/build_samples.py」——结果每个新 clone
/// 的人第一次 <c>dotnet test</c> 都会看到一整屏红。现在改成测试自己按需构建：
/// 缺哪个编哪个，编一遍缓存住，189 题并发 4 路大约两分钟。
///
/// 用 <c>dotnet build</c> 子进程而不是调 MSBuild API：前者跟用户手动敲的命令
/// 完全一致，出问题时看到的报错也一样；后者要额外引 Microsoft.Build 包。
/// </summary>
internal static class SampleBuilder
{
    private static readonly object Gate = new();
    private static readonly ConcurrentDictionary<string, Lazy<bool>> Built = new();

    /// <summary>仓库根目录（含 Samples/ 的那一层）。</summary>
    internal static string RepoRoot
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

    /// <summary>某个示例编译产物（SampleNNN.dll）的路径。</summary>
    internal static string ArtifactPath(string caseName) =>
        Path.Combine(RepoRoot, "Samples", caseName, "bin", "Release", "net10.0-windows",
                     $"Sample{caseName[4..]}.dll");

    /// <summary>
    /// 确保某个示例已编译。已编过就直接返回 true（进程内只编一次）。
    /// 构建失败抛 <see cref="Xunit.Sdk.XunitException"/>，把编译错误原样带出来。
    /// </summary>
    internal static void EnsureBuilt(string caseName)
    {
        var lazy = Built.GetOrAdd(caseName, name => new Lazy<bool>(() => BuildOne(name)));
        if (!lazy.Value)
            throw new InvalidOperationException($"{caseName} 构建失败（详见上方 dotnet build 输出）");
    }

    private static bool BuildOne(string caseName)
    {
        var artifact = ArtifactPath(caseName);

        // 已经有产物且比源码新，就不重复编译
        if (File.Exists(artifact) && !IsStale(caseName, artifact))
            return true;

        var project = Path.Combine(RepoRoot, "Samples", caseName, $"{caseName}.csproj");
        var log = RunDotnet($"build \"{project}\" -c Release -v q --nologo", out var exitCode);

        if (exitCode != 0 || !File.Exists(artifact))
        {
            lock (Gate)
            {
                Console.Error.WriteLine($"[SampleBuilder] {caseName} 编译失败：");
                Console.Error.WriteLine(log);
            }
            return false;
        }
        return true;
    }

    /// <summary>产物比该目录下任何源文件都旧 → 视为过期，需要重编。</summary>
    private static bool IsStale(string caseName, string artifact)
    {
        var dir = Path.Combine(RepoRoot, "Samples", caseName);
        var artifactTime = File.GetLastWriteTimeUtc(artifact);
        foreach (var f in Directory.EnumerateFiles(dir, "*.*", SearchOption.TopDirectoryOnly))
        {
            var ext = Path.GetExtension(f);
            if (ext is ".cs" or ".csproj" && File.GetLastWriteTimeUtc(f) > artifactTime)
                return true;
        }
        return false;
    }

    /// <summary>
    /// 一次性并发预构建全部示例。给 smoke test 的集合夹具用：与其让 189 个测试
    /// 各自串行触发构建，不如先并发编完再到测试里纯跑进程。
    /// </summary>
    internal static void BuildAll(IEnumerable<string> caseNames, int parallelism = 4)
    {
        var names = caseNames.ToArray();
        Parallel.ForEach(names, new ParallelOptions { MaxDegreeOfParallelism = parallelism },
            name =>
            {
                try { EnsureBuilt(name); }
                catch (Exception ex) { Console.Error.WriteLine($"[SampleBuilder] {name}: {ex.Message}"); }
            });

        var missing = names.Where(n => !File.Exists(ArtifactPath(n))).ToArray();
        if (missing.Length > 0)
            throw new InvalidOperationException(
                $"有 {missing.Length} 个示例编译失败，无法跑冒烟测试：{string.Join(", ", missing)}");
    }

    private static string RunDotnet(string args, out int exitCode)
    {
        var psi = new ProcessStartInfo("dotnet", args)
        {
            WorkingDirectory = RepoRoot,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };

        using var p = Process.Start(psi)!;
        var outText = p.StandardOutput.ReadToEnd();
        var errText = p.StandardError.ReadToEnd();
        p.WaitForExit();
        exitCode = p.ExitCode;
        return outText + errText;
    }
}
