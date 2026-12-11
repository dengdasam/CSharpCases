using System.Text;

namespace CSharpCases.Cases;

/// <summary>
/// 098 磁盘写入II：读一个文件，把内容转成大写，写到另一个文件。
/// 教学点：ToUpperInvariant vs ToUpper（土耳其语 ı/i 陷阱）、
/// 读写顺序（写完必须关句柄再读）、以及流式处理大文件的正确姿势。
/// </summary>
public static class Case098
{
    public static string Number => "098";
    public static string Title => "磁盘写入II";

    public static string Run()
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

            sb.AppendLine("原文件：");
            foreach (var line in File.ReadAllLines(src, Encoding.UTF8)) sb.AppendLine($"  {line}");
            sb.AppendLine();
            sb.AppendLine("转大写后：");
            foreach (var line in File.ReadAllLines(dst, Encoding.UTF8)) sb.AppendLine($"  {line}");

            sb.AppendLine();
            sb.AppendLine("ToUpper vs ToUpperInvariant（土耳其语陷阱）：");
            const string tricky = "istanbul";
            sb.AppendLine($"  \"{tricky}\".ToUpper()             = \"{tricky.ToUpper()}\"");
            sb.AppendLine($"  \"{tricky}\".ToUpperInvariant()    = \"{tricky.ToUpperInvariant()}\"");
            sb.AppendLine("  土耳其语区域下，无点的 ı 会转成 I（而不是 i→I 的常规规则），");
            sb.AppendLine("  导致同一份数据在土耳其服务器上和生产结果不同。");
            sb.AppendLine("  → 凡是做数据规范化、比较、存储键，一律用 Invariant 版本。");

            sb.AppendLine();
            sb.AppendLine("流式处理大文件（不要一次 ReadAllText）：");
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
                sb.AppendLine($"  逐行处理 {count} 行，内存占用恒定（不随文件大小增长）");
            }

            sb.AppendLine($"  结果首行：{File.ReadLines(bigResult, Encoding.UTF8).First()}");

            sb.AppendLine();
            sb.AppendLine("这次踩过的坑（Python 版也踩过同一个）：");
            sb.AppendLine("  用 `using` 的 StreamWriter 写完必须离开作用域（句柄关闭）才能被另一处读取；");
            sb.AppendLine("  否则会撞 IOException「文件正被另一进程使用」。");
            sb.AppendLine("  File.WriteAllText 内部会自动关闭，同理 StreamWriter 必须靠 using 或显式 Dispose。");
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }

        return sb.ToString().TrimEnd();
    }
}
