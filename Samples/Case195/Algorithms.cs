using System.Text;
using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 195 题 · 文件操作
///
/// 读写文件的 API 有四层，从「最省事」到「最灵活」：
///
///   File.ReadAllText / WriteAllText      一行搞定，内部帮你开、读写、关
///   File.ReadAllLines / WriteAllLines    按行，适合中小文本
///   File.OpenText / StreamReader         流式读，适合大文件
///   FileStream + Span<byte>              字节级，完全控制
///
/// 还有 FileStream 的一堆 options（异步、共享模式、缓冲、刷盘），
/// 选错会出现「文件被占用」或「数据没落盘」这类难查的 bug。
/// </summary>
public static class Case195
{
    public static void Run()
    {
        var root = Path.Combine(Path.GetTempPath(), "case195-file");
        if (Directory.Exists(root)) Directory.Delete(root, recursive: true);
        Directory.CreateDirectory(root);

        try
        {
            Show("── 1. 最常用：一句话读写 ──");
            var p1 = Path.Combine(root, "one.txt");
            File.WriteAllText(p1, "第一行\n第二行\n第三行\n", Encoding.UTF8);
            Show($"  File.WriteAllText → {File.Exists(p1)}，长度 {new FileInfo(p1).Length} 字节");
            Show($"  File.ReadAllText  → {File.ReadAllText(p1).Replace("\n", "\\n")}");
            Show("  注意「字节数」和「字符数」不同：中文一个字 3 字节（UTF-8）。");
            Show($"  字符数 = {File.ReadAllText(p1).Length}，字节数 = {new FileInfo(p1).Length}");
            Show();

            Show("── 2. 按行读写 ──");
            var p2 = Path.Combine(root, "lines.txt");
            string[] lines = ["apple", "banana", "cherry"];
            File.WriteAllLines(p2, lines);
            Show($"  WriteAllLines(\"apple\",\"banana\",\"cherry\")");
            Show($"  ReadAllLines  → {string.Join(" | ", File.ReadAllLines(p2))}");
            Show($"  ReadLines（惰性）→ {string.Join(" | ", File.ReadLines(p2))}");
            Show("  ReadAllLines 一次返回 string[]；ReadLines 返回 IEnumerable，边读边产，大文件更省内存。");
            Show();

            Show("── 3. 追加与覆盖 ──");
            var p3 = Path.Combine(root, "append.txt");
            File.WriteAllText(p3, "line1\n");
            Show($"  初始：{File.ReadAllText(p3).Replace("\n", "\\n")}");
            File.AppendAllText(p3, "line2\n");
            Show($"  AppendAllText 后：{File.ReadAllText(p3).Replace("\n", "\\n")}");
            File.AppendAllText(p3, "line3\n");
            Show($"  再 Append：{File.ReadAllText(p3).Replace("\n", "\\n")}");
            Show($"  ⚠ 如果文件不存在，WriteAllText 会创建，AppendAllText 也会创建——行为一致。");
            Show($"  但 WriteAllText 是**截断重写**，AppendAllText 是**追加**，选错会丢数据。");
            Show();

            Show("── 4. 编码：写死 UTF-8，不要用默认 ──");
            var p4 = Path.Combine(root, "encoding.txt");
            File.WriteAllText(p4, "中文ABC", new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            var bytes = File.ReadAllBytes(p4);
            Show($"  写入「中文ABC」，UTF-8 无 BOM → {bytes.Length} 字节：{Convert.ToHexString(bytes)}");
            File.WriteAllText(p4, "中文ABC", new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
            var bytesBom = File.ReadAllBytes(p4);
            Show($"  带 BOM → {bytesBom.Length} 字节：{Convert.ToHexString(bytesBom)[..12]}...");
            Show("  前 3 字节 EF BB BF 就是 BOM。BOM 的问题：");
            Show("    · 某些解析器会把 BOM 当成第一个字符（JSON 解析失败、「看起来一样但不相等」）");
            Show("    · Linux 工具链普遍不需要 BOM");
            Show("  建议：UTF-8 无 BOM。.NET 的 File.WriteAllText 默认就是无 BOM。");
            Show($"  注意 File.ReadAllText 在不指定编码时：先尝试 UTF-8，失败则回退到系统默认。");
            Show($"  检测 BOM：某文件首字节 {bytesBom[0]:X2} {bytesBom[1]:X2} {bytesBom[2]:X2}");
            Show();

            Show("── 5. 流式读取：大文件不能 ReadAllText ──");
            var p5 = Path.Combine(root, "big.txt");
            // 造一个 5 万行的文件
            using (var w = new StreamWriter(p5, false, Encoding.UTF8))
                for (var i = 1; i <= 50_000; i++) w.WriteLine($"第 {i} 行, 内容 filler-{i:D6}");
            var sizeKb = new FileInfo(p5).Length / 1024.0;
            Show($"  造了个 {sizeKb:N0} KB 的文件（5 万行）");
            Show();
            Show("  方式 A：ReadAllText 全读进内存");
            var all = File.ReadAllText(p5);
            Show($"    ReadAllText → {all.Length:N0} 字符（{all.Length * 2:N0} 字节以上的内存占用）");
            Show();
            Show("  方式 B：StreamReader 逐行读，内存恒定");
            long chars = 0;
            var count = 0;
            using (var sr = new StreamReader(p5, Encoding.UTF8))
            {
                while (sr.ReadLine() is { } line)
                {
                    chars += line.Length;
                    count++;
                    if (count % 10_000 == 0) Show($"      已读 {count:N0} 行（累计 {chars:N0} 字符）");
                }
            }
            Show($"    逐行读完 {count:N0} 行，累计 {chars:N0} 字符——内存只占一行的大小。");
            Show();

            Show("── 6. FileStream 的共享模式：解决「文件被占用」 ──");
            var p6 = Path.Combine(root, "share.txt");
            File.WriteAllText(p6, "shared content");
            Show("  File.OpenRead 默认 FileShare.Read，别的进程要以写模式打开会被拒。");
            // 自己先占着一个读句柄
            using (var hold = new FileStream(p6, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                Show($"  已持有一个 FileAccess.Read + FileShare.Read 的句柄");
                try
                {
                    using var w2 = new FileStream(p6, FileMode.Open, FileAccess.Write, FileShare.None);
                    Show("    另一句柄以 FileShare.None 写模式打开 → 成功（不该发生）");
                }
                catch (IOException e)
                {
                    Show($"    另一句柄以写模式打开 → IOException ✓（{e.GetType().Name}）");
                }
                Show("  关键点：能不能打开，取决于**双方声明的共享意图是否兼容**。");
                Show("    已有句柄声明 FileShare.Read（我允许别人读），");
                Show("    新句柄要 FileAccess.Write（我要写）→ 不兼容 → 拒绝。");
                try
                {
                    using var w3 = new FileStream(p6, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                    Show("    新句柄改成 FileAccess.Read + FileShare.ReadWrite → 打开成功 ✓（读是允许的）");
                }
                catch (IOException)
                {
                    Show("    新句柄 FileAccess.Read 也被拒（不该发生）");
                }
                Show();
            }

            Show("── 7. 写日志的经典错误：没 Flush 就崩了 ──");
            var p7 = Path.Combine(root, "log.txt");
            File.WriteAllText(p7, "");
            Show("  写入后不 Flush，进程异常退出 → 缓冲区里的数据全丢。");
            {
                using var fs = new FileStream(p7, FileMode.Append, FileAccess.Write);
                var buf = Encoding.UTF8.GetBytes("关键日志\n");
                fs.Write(buf);
                Show($"  已 Write 到缓冲区，未 Flush。此时文件大小（磁盘上）= {new FileInfo(p7).Length} 字节");
                fs.Flush(flushToDisk: true);
                Show($"  Flush(flushToDisk: true) 之后 = {new FileInfo(p7).Length} 字节");
            }
            Show("  using 的 Dispose 会自动 Flush 到操作系统，但**不保证落盘**（还在 OS 页缓存里）。");
            Show("  要真正确保落盘（如财务凭证），用 Flush(flushToDisk: true) 或 FileOptions.WriteThrough。");
            Show();

            Show("── 8. 原子写：先写临时文件再改名 ──");
            var final = Path.Combine(root, "config.json");
            var temp = final + ".tmp";
            Show("  直接 File.WriteAllText(final, ...)：写到一半崩了 → 文件残缺，配置全丢。");
            Show("  正确做法：");
            File.WriteAllText(temp, "{\"version\": 2}");
            if (File.Exists(final)) File.Replace(temp, final, null);
            else File.Move(temp, final);
            Show($"    WriteAllText(\"{Path.GetFileName(temp)}\", ...) → File.Replace 覆盖 {Path.GetFileName(final)}");
            Show($"    结果：{File.ReadAllText(final)}");
            Show("  File.Move / File.Replace 在同一分区内是**原子操作**，读者要么看到旧内容、要么看到新内容，");
            Show("  永远不会读到写了一半的文件。这是配置热更新的标准做法。");
            Show("  ⚠ File.Replace 要求源和目标在同一卷，跨盘会抛 IOException。");
            Show();

            Show("── 9. 文件锁：用 FileStream 当互斥锁 ──");
            var lockFile = Path.Combine(root, "app.lock");
            Show("  多进程互斥（比 Mutex 更直观，进程崩了锁自动释放）：");
            FileStream? lockHandle = null;
            try
            {
                lockHandle = new FileStream(lockFile, FileMode.OpenOrCreate,
                                            FileAccess.ReadWrite, FileShare.None,
                                            bufferSize: 1, FileOptions.DeleteOnClose);
                Show($"    取得锁 ✓（{Path.GetFileName(lockFile)}）");
                try
                {
                    using var second = new FileStream(lockFile, FileMode.OpenOrCreate,
                                                     FileAccess.ReadWrite, FileShare.None);
                    Show("    第二个实例也拿到了锁（不该发生）");
                }
                catch (IOException)
                {
                    Show("    第二个实例尝试取锁 → IOException ✓（说明互斥生效）");
                }
            }
            finally
            {
                lockHandle?.Dispose();
                if (File.Exists(lockFile)) File.Delete(lockFile);
            }
            Show("  FileOptions.DeleteOnClose 让持锁进程一退出（哪怕崩溃）系统就删掉锁文件。");
            Show();

            Show("── 10. 常用操作速查 ──");
            var src = Path.Combine(root, "src.txt");
            var dst = Path.Combine(root, "dst.txt");
            var moved = Path.Combine(root, "moved.txt");
            File.WriteAllText(src, "content");
            Show($"  File.Exists   → {File.Exists(src)}");
            File.Copy(src, dst);
            Show($"  File.Copy     → dst 存在 {File.Exists(dst)}，内容 {File.ReadAllText(dst)}");
            File.Move(dst, moved);
            Show($"  File.Move     → dst 存在 {File.Exists(dst)}，moved 存在 {File.Exists(moved)}");
            Show($"  File.GetAttributes(moved) = {File.GetAttributes(moved)}");
            File.SetAttributes(moved, FileAttributes.ReadOnly);
            Show($"  SetAttributes(ReadOnly) 后 = {File.GetAttributes(moved)}");
            File.SetAttributes(moved, FileAttributes.Normal);
            var len1 = new FileInfo(moved).Length;
            File.Delete(moved);
            Show($"  File.Delete   → moved 存在 {File.Exists(moved)}（删前 {len1} 字节）");
            try { File.Delete(moved); } catch (Exception e) { Show($"  重复删除 → {e.GetType().Name}"); }
            Show("  File.Delete 删不存在的文件**不抛异常**（跟 Directory.Delete 一样），所以它天生幂等。");
            Show();

            Show("── 11. 异步 IO：只有真 IO 才值得 async ──");
            var pAsync = Path.Combine(root, "async.txt");
            var sw = System.Diagnostics.Stopwatch.StartNew();
            File.WriteAllText(pAsync, "sync");
            for (var i = 0; i < 50; i++) File.AppendAllText(pAsync, " line");
            sw.Stop();
            Show($"  同步写 50 次：{sw.Elapsed.TotalMilliseconds:F1} ms");
            Show("  异步版要用 WriteAllTextAsync / AppendAllTextAsync / StreamWriter.WriteAsync。");
            Show("  但注意：本地小文件异步反而更慢（线程切换 + 状态机开销 > IO 时间）。");
            Show("  异步的价值在「高并发 + 真慢 IO」（网络盘、数据库、大量并发请求），不是让单次操作更快。");
            Show();

            Show("本题要点：");
            Show("  1. 小文件一律 ReadAllText / WriteAllText，别自己 new StreamReader。");
            Show("  2. 大文件用 StreamReader.ReadLine / EnumerateLines 流式处理，内存恒定。");
            Show("  3. 编码显式指定 UTF-8 无 BOM；不要依赖系统默认编码。");
            Show("  4. 配置类文件更新走「写临时文件 + File.Replace」保证原子性。");
            Show("  5. 进程互斥用 FileShare.None + FileOptions.DeleteOnClose，崩了自动释放。");
        }
        finally
        {
            try { Directory.Delete(root, recursive: true); } catch { /* 清理失败不影响演示 */ }
        }
    }
}
