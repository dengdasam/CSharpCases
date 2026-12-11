using CSharpCases.Core;

namespace CSharpCases;

public static class Program
{
    private const string Divider = "────────────────────────────────────────────────────────────";

    public static int Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        if (args.Length == 0)
        {
            PrintUsage();
            return 0;
        }

        switch (args[0])
        {
            case "list":
                PrintList();
                return 0;
            case "all":
                return RunAll();
            case "check":
                return RunAll(quiet: true);
            default:
                return RunSingle(args[0]);
        }
    }

    private static void PrintUsage()
    {
        Console.WriteLine("C# 版 200 题示例");
        Console.WriteLine();
        Console.WriteLine("  dotnet run                显示本帮助");
        Console.WriteLine("  dotnet run -- list        列出全部题目");
        Console.WriteLine("  dotnet run -- 128         运行第 128 题");
        Console.WriteLine("  dotnet run -- all         依次运行全部题目");
        Console.WriteLine("  dotnet run -- check       全部跑一遍，只报告失败（CI 用）");
        Console.WriteLine();
        Console.WriteLine($"控制台题库共 {CaseRunner.All.Count} 题；056~059/063~065 这 6 题是 WinForms 窗体，");
        Console.WriteLine("见 src/CSharpCases.WinForms。");
    }

    private static void PrintList()
    {
        foreach (var c in CaseRunner.All)
            Console.WriteLine($"{c.Number}  {c.Title}");
        Console.WriteLine();
        Console.WriteLine($"共 {CaseRunner.All.Count} 题");
    }

    private static int RunSingle(string number)
    {
        var info = CaseRunner.Find(number);
        if (info is null)
        {
            Console.Error.WriteLine($"找不到第 {number} 题。用 dotnet run -- list 查看全部编号。");
            return 1;
        }

        Console.WriteLine($"[{info.Number}] {info.Title}");
        Console.WriteLine(Divider);
        var (ok, output, elapsed, error) = CaseRunner.RunOne(info);
        Console.WriteLine(output);
        Console.WriteLine(Divider);
        if (ok)
        {
            Console.WriteLine($"完成，耗时 {elapsed.TotalMilliseconds:F1} ms");
            return 0;
        }

        Console.Error.WriteLine($"[失败] {error!.GetType().Name}: {error.Message}");
        return 1;
    }

    private static int RunAll(bool quiet = false)
    {
        var failed = 0;
        var total = CaseRunner.All.Count;

        foreach (var info in CaseRunner.All)
        {
            var (ok, output, elapsed, error) = CaseRunner.RunOne(info);
            if (ok)
            {
                if (!quiet) Console.WriteLine($"[{info.Number}] {info.Title}  ({elapsed.TotalMilliseconds:F0} ms)");
                continue;
            }

            failed++;
            Console.Error.WriteLine($"[FAIL] {info.Number} {info.Title}: {error!.GetType().Name}: {error.Message}");
        }

        Console.WriteLine();
        Console.WriteLine($"共 {total} 题，通过 {total - failed}，失败 {failed}");
        return failed == 0 ? 0 : 1;
    }
}
