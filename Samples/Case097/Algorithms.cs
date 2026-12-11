using System.Text;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 097 题 · 磁盘写入
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case097;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case097
{
    public static void Run()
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
            ShowCaptured(sb, $"1. File.WriteAllLines → {new FileInfo(pathA).Length} 字节");
            ShowCaptured(sb, $"   内容行数：{File.ReadAllLines(pathA).Length}");

            // 2. StreamWriter 逐行写
            var pathB = Path.Combine(dir, "stream.txt");
            using (var writer = new StreamWriter(pathB, append: false, Encoding.UTF8))
            {
                writer.WriteLine("# 由 StreamWriter 写入");
                for (var i = 1; i <= 3; i++) writer.WriteLine($"第 {i} 条记录");
            }
            ShowCaptured(sb, $"2. StreamWriter 逐行写 → {new FileInfo(pathB).Length} 字节");

            // 3. 追加模式
            File.AppendAllText(pathB, "追加的一行\n", Encoding.UTF8);
            var allLines = File.ReadAllLines(pathB);
            ShowCaptured(sb, $"3. AppendAllText 之后共 {allLines.Length} 行：");
            foreach (var line in allLines)
            ShowCaptured(sb, $"     {line}");

            // 4. 编码差异
            var pathUtf8 = Path.Combine(dir, "utf8.txt");
            var pathAscii = Path.Combine(dir, "ascii.txt");
            File.WriteAllText(pathUtf8, "中文", Encoding.UTF8);
            File.WriteAllText(pathAscii, "中文", Encoding.ASCII);
            ShowCaptured(sb, $"4. 写「中文」：UTF-8 → {new FileInfo(pathUtf8).Length} 字节；ASCII → {new FileInfo(pathAscii).Length} 字节（问号）");

            // 5. 文件共享与并发
            var pathC = Path.Combine(dir, "shared.txt");
            using (var fs = new FileStream(pathC, FileMode.Create, FileAccess.Write, FileShare.Read))
            {
                fs.Write("共享写入"u8);
                // 不关闭的情况下，其他进程可以读，但不能写
                ShowCaptured(sb, $"5. FileShare.Read 打开中，可以 File.ReadAllText 读吗？ {CanRead(pathC)}");
            }

            ShowCaptured(sb);
            ShowCaptured(sb, "常用 API 一览：");
            ShowCaptured(sb, "  File.WriteAllText(path, text, encoding)     一次写字符串");
            ShowCaptured(sb, "  File.WriteAllLines(path, lines, encoding)   一次写多行");
            ShowCaptured(sb, "  File.AppendAllText(path, text, encoding)    追加");
            ShowCaptured(sb, "  new StreamWriter(path, append, encoding)    需要逐条写/长期持有");
            ShowCaptured(sb, "  new FileStream(path, mode, access, share)   要控制并发共享时");
            ShowCaptured(sb);
            ShowCaptured(sb, "关键提醒：");
            ShowCaptured(sb, "  · 不指定 Encoding 时默认 UTF-8（无 BOM），老 Windows 记事本可能识别成乱码");
            ShowCaptured(sb, "  · 需要 Excel 打开不乱码 → new UTF8Encoding(true) 带 BOM");
            ShowCaptured(sb, "  · WriteAllText 会覆盖原文件，追加请用 AppendAllText");
            ShowCaptured(sb, "  · 目录不存在不会自动建，要 Directory.CreateDirectory");
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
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
