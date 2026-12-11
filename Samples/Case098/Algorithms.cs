using System.Text;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 098 题 · 磁盘写入II
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case098;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case098
{
    public static void Run()
    {
        var sb = new StringBuilder();
        var dir = Path.Combine(Path.GetTempPath(), "csharpcases098_" + Guid.NewGuid().ToString("N")[..8]);
        Directory.CreateDirectory(dir);

        try
        {
            var src = Path.Combine(dir, "input.txt");
            var dst = Path.Combine(dir, "output.txt");

            File.WriteAllLines(src, ["hello world", "Second Line", "中文不会变", "istanbul ıI"], Encoding.UTF8);

            // 读 → 转换 → 写，务必先关闭写句柄再读
            var content = File.ReadAllText(src, Encoding.UTF8);
            var upper = content.ToUpperInvariant();
            File.WriteAllText(dst, upper, Encoding.UTF8);

            ShowCaptured(sb, "原文件：");
            foreach (var line in File.ReadAllLines(src, Encoding.UTF8))
            ShowCaptured(sb, $"  {line}");
            ShowCaptured(sb);
            ShowCaptured(sb, "转大写后：");
            foreach (var line in File.ReadAllLines(dst, Encoding.UTF8))
            ShowCaptured(sb, $"  {line}");

            ShowCaptured(sb);
            ShowCaptured(sb, "ToUpper vs ToUpperInvariant（土耳其语陷阱）：");
            const string tricky = "istanbul";
            ShowCaptured(sb, $"  \"{tricky}\".ToUpper()             = \"{tricky.ToUpper()}\"");
            ShowCaptured(sb, $"  \"{tricky}\".ToUpperInvariant()    = \"{tricky.ToUpperInvariant()}\"");
            ShowCaptured(sb, "  土耳其语区域下，无点的 ı 会转成 I（而不是 i→I 的常规规则），");
            ShowCaptured(sb, "  导致同一份数据在土耳其服务器上和生产结果不同。");
            ShowCaptured(sb, "  → 凡是做数据规范化、比较、存储键，一律用 Invariant 版本。");

            ShowCaptured(sb);
            ShowCaptured(sb, "流式处理大文件（不要一次 ReadAllText）：");
            var big = Path.Combine(dir, "big.txt");
            var bigResult = Path.Combine(dir, "big_upper.txt");

            using (var w = new StreamWriter(big, false, Encoding.UTF8))
                for (var i = 0; i < 1000; i++) w.WriteLine($"line {i}");

            using (var reader = new StreamReader(big, Encoding.UTF8))
            using (var writer = new StreamWriter(bigResult, false, Encoding.UTF8))
            {
                string? line;
                var count = 0;
                while ((line = reader.ReadLine()) is not null)
                {
                    writer.WriteLine(line.ToUpperInvariant());
                    count++;
                }
                ShowCaptured(sb, $"  逐行处理 {count} 行，内存占用恒定（不随文件大小增长）");
            }

            ShowCaptured(sb, $"  结果首行：{File.ReadLines(bigResult, Encoding.UTF8).First()}");

            ShowCaptured(sb);
            ShowCaptured(sb, "这次踩过的坑（Python 版也踩过同一个）：");
            ShowCaptured(sb, "  用 `using` 的 StreamWriter 写完必须离开作用域（句柄关闭）才能被另一处读取；");
            ShowCaptured(sb, "  否则会撞 IOException「文件正被另一进程使用」。");
            ShowCaptured(sb, "  File.WriteAllText 内部会自动关闭，同理 StreamWriter 必须靠 using 或显式 Dispose。");
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }
}
