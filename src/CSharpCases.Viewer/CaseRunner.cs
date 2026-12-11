using System.Diagnostics;
using System.Text;

namespace CSharpCases.Viewer;

/// <summary>一次运行的结果。</summary>
public sealed record RunResult(int ExitCode, string Output, TimeSpan Elapsed, bool TimedOut)
{
    public bool Ok => !TimedOut && ExitCode == 0;
}

/// <summary>
/// 跑一道题：<c>dotnet run --project Samples/CaseNNN -c Release</c>，把输出实时回传。
///
/// 为什么走子进程而不是反射调用？因为 189 个示例是独立 Exe，各自的 Program.cs 都要
/// 先设 Console.OutputEncoding 再跑 Run()——反射调 Run() 会绕过那一步，中文变成问号。
/// 子进程还有个好处：某道题栈溢出或者死循环，杀掉进程就行，查看器不受影响。
/// </summary>
public static class CaseRunner
{
    /// <summary>
    /// 运行一题。<paramref name="onLine"/> 在后台线程上被调用，UI 侧需自行 Invoke。
    /// </summary>
    public static async Task<RunResult> RunAsync(
        CaseEntry entry,
        Action<string> onLine,
        CancellationToken cancel,
        TimeSpan? timeout = null)
    {
        var limit = timeout ?? TimeSpan.FromMinutes(2);
        var sw = Stopwatch.StartNew();
        var buffer = new StringBuilder();

        var psi = new ProcessStartInfo("dotnet")
        {
            WorkingDirectory = CaseCatalog.RepoRoot,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            RedirectStandardInput = true,
            UseShellExecute = false,
            CreateNoWindow = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
        };
        psi.ArgumentList.Add("run");
        psi.ArgumentList.Add("--project");
        psi.ArgumentList.Add(Path.Combine("Samples", "Case" + entry.Number));
        psi.ArgumentList.Add("-c");
        psi.ArgumentList.Add("Release");
        psi.ArgumentList.Add("--nologo");

        using var p = new Process { StartInfo = psi, EnableRaisingEvents = true };

        var gate = new object();
        void Emit(string line, bool isError)
        {
            lock (gate)
            {
                buffer.AppendLine(isError ? line : line);
                onLine(line);
            }
        }

        p.OutputDataReceived += (_, e) => { if (e.Data is not null) Emit(e.Data, false); };
        p.ErrorDataReceived += (_, e) => { if (e.Data is not null) Emit(e.Data, true); };

        p.Start();
        p.StandardInput.Close();     // 有些题会等 Console.ReadLine，直接关掉 stdin 让它立刻往下走
        p.BeginOutputReadLine();
        p.BeginErrorReadLine();

        using var timeoutCts = new CancellationTokenSource(limit);
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancel, timeoutCts.Token);

        var timedOut = false;
        try
        {
            await p.WaitForExitAsync(linked.Token);
        }
        catch (OperationCanceledException)
        {
            timedOut = timeoutCts.IsCancellationRequested;
            try { p.Kill(entireProcessTree: true); } catch { /* 已退出 */ }
            try { await p.WaitForExitAsync(CancellationToken.None); } catch { /* 忽略 */ }
        }

        sw.Stop();
        lock (gate)
            return new RunResult(timedOut ? -1 : p.ExitCode, buffer.ToString(), sw.Elapsed, timedOut);
    }
}
