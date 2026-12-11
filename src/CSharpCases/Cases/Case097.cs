using System.Text;

namespace CSharpCases.Cases;

/// <summary>
/// 097 磁盘写入：把数据写入文件。
/// 教学点：File.WriteAllText（一行）、StreamWriter（追加/逐行）、
/// FileMode/FileAccess/FileShare 的组合、以及必须显式指定 Encoding；
/// 本机演示用临时目录，不留残留文件。
/// </summary>
public static class Case097
{
    public static string Number => "097";
    public static string Title => "磁盘写入";

    public static string Run()
    {
        var sb = new StringBuilder();
        var dir = Path.Combine(Path.GetTempPath(), "csharpcases097_" + Guid.NewGuid().ToString("N")[..8]);
        Directory.CreateDirectory(dir);

        try
        {
            var pathA = Path.Combine(dir, "simple.txt");
            var lines = new[] { "第一行", "second line", "第三行 with 中文" };

            // 1. 一次写全部
            File.WriteAllLines(pathA, lines, Encoding.UTF8);
            sb.AppendLine($"1. File.WriteAllLines → {new FileInfo(pathA).Length} 字节");
            sb.AppendLine($"   内容行数：{File.ReadAllLines(pathA).Length}");

            // 2. StreamWriter 逐行写
            var pathB = Path.Combine(dir, "stream.txt");
            using (var writer = new StreamWriter(pathB, append: false, Encoding.UTF8))
            {
                writer.WriteLine("# 由 StreamWriter 写入");
                for (var i = 1; i <= 3; i++) writer.WriteLine($"第 {i} 条记录");
            }
            sb.AppendLine($"2. StreamWriter 逐行写 → {new FileInfo(pathB).Length} 字节");

            // 3. 追加模式
            File.AppendAllText(pathB, "追加的一行\n", Encoding.UTF8);
            var allLines = File.ReadAllLines(pathB);
            sb.AppendLine($"3. AppendAllText 之后共 {allLines.Length} 行：");
            foreach (var line in allLines) sb.AppendLine($"     {line}");

            // 4. 编码差异
            var pathUtf8 = Path.Combine(dir, "utf8.txt");
            var pathAscii = Path.Combine(dir, "ascii.txt");
            File.WriteAllText(pathUtf8, "中文", Encoding.UTF8);
            File.WriteAllText(pathAscii, "中文", Encoding.ASCII);
            sb.AppendLine($"4. 写「中文」：UTF-8 → {new FileInfo(pathUtf8).Length} 字节；ASCII → {new FileInfo(pathAscii).Length} 字节（问号）");

            // 5. 文件共享与并发
            var pathC = Path.Combine(dir, "shared.txt");
            using (var fs = new FileStream(pathC, FileMode.Create, FileAccess.Write, FileShare.Read))
            {
                fs.Write("共享写入"u8);
                // 不关闭的情况下，其他进程可以读，但不能写
                sb.AppendLine($"5. FileShare.Read 打开中，可以 File.ReadAllText 读吗？ {CanRead(pathC)}");
            }

            sb.AppendLine();
            sb.AppendLine("常用 API 一览：");
            sb.AppendLine("  File.WriteAllText(path, text, encoding)     一次写字符串");
            sb.AppendLine("  File.WriteAllLines(path, lines, encoding)   一次写多行");
            sb.AppendLine("  File.AppendAllText(path, text, encoding)    追加");
            sb.AppendLine("  new StreamWriter(path, append, encoding)    需要逐条写/长期持有");
            sb.AppendLine("  new FileStream(path, mode, access, share)   要控制并发共享时");
            sb.AppendLine();
            sb.AppendLine("关键提醒：");
            sb.AppendLine("  · 不指定 Encoding 时默认 UTF-8（无 BOM），老 Windows 记事本可能识别成乱码");
            sb.AppendLine("  · 需要 Excel 打开不乱码 → new UTF8Encoding(true) 带 BOM");
            sb.AppendLine("  · WriteAllText 会覆盖原文件，追加请用 AppendAllText");
            sb.AppendLine("  · 目录不存在不会自动建，要 Directory.CreateDirectory");
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }

        return sb.ToString().TrimEnd();
    }

    private static bool CanRead(string path)
    {
        try
        {
            _ = File.ReadAllText(path, Encoding.UTF8);
            return true;
        }
        catch (IOException)
        {
            return false;
        }
    }
}
