using System.Diagnostics;
using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 196 题 · 临时文件
///
/// 「创建临时文件」看着是一行代码的事，实际上有四个坑：
///
///   1. Path.GetTempFileName() **真的创建文件**，而且只允许 65535 个，用完就抛 IOException
///   2. 忘了删 = 磁盘垃圾；进程崩了更是删不掉 → 要用 DeleteOnClose
///   3. 临时目录可能被配置到别的盘（TMP/TEMP 环境变量），硬编码 /tmp 会出问题
///   4. 临时文件名不等于安全文件名——共享临时目录是可预测路径攻击的温床
///
/// 本题从「最差写法」逐步改进到「生产级写法」。
/// </summary>
public static class Case196
{
    public static void Run()
    {
        Show("── 1. 临时目录在哪：不要硬编码 /tmp ──");
        Show($"  Path.GetTempPath()                  = {Path.GetTempPath()}");
        Show($"  Path.GetTempPath() 结尾带分隔符     = {Path.GetTempPath().EndsWith(Path.DirectorySeparatorChar)}");
        Show($"  环境变量 TMP                        = {Environment.GetEnvironmentVariable("TMP") ?? "(空)"}");
        Show($"  环境变量 TEMP                       = {Environment.GetEnvironmentVariable("TEMP") ?? "(空)"}");
        Show("  谁决定这个值：Windows 看 TMP/TEMP 环境变量，Linux 看 TMPDIR，都没设则用 /tmp。");
        Show("  容器里经常被指到 /dev/shm 或挂载的 emptyDir——所以永远用 GetTempPath()，别写死。");
        Show();

        Show("── 2. Path.GetTempFileName()：三个坑 ──");
        var t1 = Path.GetTempFileName();
        Show($"  调用结果：{t1}");
        Show($"  文件真的被创建了吗？File.Exists = {File.Exists(t1)}  ← 真的创建了！");
        Show($"  大小为 {new FileInfo(t1).Length} 字节（空文件）");
        Show();
        Show("  坑 1：它在磁盘上留下一个真文件。只是想要个「名字」的人会被这行为坑到。");
        Show("  坑 2：名字格式固定为 tmpXXXX.tmp（XXXX 是 4 位十六进制），");
        Show("        也就是最多 65535 个。用完就抛 IOException——高并发场景会撞墙。");
        Show("  坑 3：名字可预测。同机其他进程能猜到你在用哪个名字，做符号链接攻击。");
        File.Delete(t1);
        Show($"  已清理：File.Exists = {File.Exists(t1)}");
        Show();

        Show("── 3. Path.GetRandomFileName()：只要名字，不碰磁盘 ──");
        for (var i = 0; i < 3; i++)
        {
            var name = Path.GetRandomFileName();
            Show($"  第 {i + 1} 次：{name}   （12 字符，8.3 格式，加密级随机）");
        }
        Show("  优点：不创建文件、随机性强（内部用 CSPRNG）、数量无限。");
        Show("  用法：Path.Combine(Path.GetTempPath(), Path.GetRandomFileName())");
        Show("  ⚠ 但「生成名字」和「创建文件」之间仍有竞态窗口（TOCTOU）——");
        Show("    安全敏感场景要用 FileStream 的 FileMode.CreateNew（原子创建，已存在就抛）。");
        Show();

        Show("── 4. 正确姿势 A：FileOptions.DeleteOnClose（最省心） ──");
        var tmpPath = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Show($"  目标路径：{tmpPath}");
        using (var fs = new FileStream(tmpPath, FileMode.CreateNew, FileAccess.ReadWrite,
                                       FileShare.None, 4096, FileOptions.DeleteOnClose))
        {
            Show($"  打开后 File.Exists = {File.Exists(tmpPath)}");
            var data = "临时数据，进程退出前有效"u8.ToArray();
            fs.Write(data);
            fs.Flush();
            Show($"  写入 {data.Length} 字节");
            fs.Position = 0;
            using var reader = new StreamReader(fs, leaveOpen: true);
            Show($"  读回：{reader.ReadToEnd()}");
        }
        // using 块结束，句柄关闭，文件自动删除
        Show($"  using 块结束后 File.Exists = {File.Exists(tmpPath)}  ← 自动删掉了");
        Show("  哪怕进程被强杀，只要句柄关闭，系统也会删——这是最不容易漏的做法。");
        Show("  ⚠ 局限：文件在句柄关闭前不能被别的进程打开（FileShare.None），");
        Show("    所以这个文件没法传给外部程序处理时（除非先关掉句柄）。");
        Show();

        Show("── 5. 正确姿势 B：try/finally 显式删（要传给外部程序时） ──");
        var t2 = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName() + ".txt");
        try
        {
            File.WriteAllText(t2, "需要给外部程序读的内容");
            Show($"  写入 {Path.GetFileName(t2)}，{new FileInfo(t2).Length} 字节");
            Show($"  此时可以交给其他进程读（句柄已关闭）");
            Show($"  内容：{File.ReadAllText(t2)}");
        }
        finally
        {
            if (File.Exists(t2))
            {
                File.Delete(t2);
                Show($"  finally 里删除：File.Exists = {File.Exists(t2)}");
            }
        }
        Show("  注意删之前先判 Exists——File.Delete 删不存在的文件不抛，但判一下更清楚。");
        Show();

        Show("── 6. 临时目录的隔离：别往公共临时目录扔文件 ──");
        var appTemp = Path.Combine(Path.GetTempPath(), "case196-app-" + Path.GetRandomFileName()[..6]);
        Directory.CreateDirectory(appTemp);
        Show($"  建个专属子目录：{appTemp}");
        Show("  理由：");
        Show("    1. 公共临时目录权限通常是 777（Linux），别人能列目录、能预占你的文件名");
        Show("    2. 自己建子目录，清理时直接删整个目录，不用担心误删别人的文件");
        Show("    3. 崩溃残留集中在一处，排查和运维都方便");
        try
        {
            // 演示：目录里放两个文件，最后整目录删掉
            for (var i = 1; i <= 3; i++)
                File.WriteAllText(Path.Combine(appTemp, $"part{i}.txt"), new string('a', i * 100));
            Show($"  目录内文件：{string.Join(", ", Directory.GetFiles(appTemp).Select(Path.GetFileName))}");
        }
        finally
        {
            Directory.Delete(appTemp, recursive: true);
            Show($"  整目录递归删除：Directory.Exists = {Directory.Exists(appTemp)}");
        }
        Show();

        Show("── 7. 文件名唯一性：CreateNew 才是原子的 ──");
        var baseName = Path.Combine(Path.GetTempPath(), "case196-atomic");
        Show("  错误做法（竞态）：");
        Show("    if (!File.Exists(p)) File.Create(p);   // 检查与创建之间，别人可能插进来");
        Show("  正确做法（原子）：");
        try
        {
            using var created = new FileStream(baseName, FileMode.CreateNew, FileAccess.Write);
            Show($"    new FileStream(p, FileMode.CreateNew) → 创建成功 ✓");
        }
        catch (IOException)
        {
            Show($"    创建失败（已存在）—— 但它不会覆盖已有文件 ✓");
        }
        try
        {
            using var again = new FileStream(baseName, FileMode.CreateNew, FileAccess.Write);
            Show("    第二次 CreateNew 也成功了（不该发生）");
        }
        catch (IOException e)
        {
            Show($"    第二次 CreateNew → IOException ✓（{e.GetType().Name}）");
            Show("    FileMode.CreateNew 在操作系统层面是原子的「创建或失败」，中间没有窗口期。");
        }
        File.Delete(baseName);
        Show();

        Show("── 8. 临时文件 vs 内存：小于多少该用内存？ ──");
        Show("  规则：");
        Show($"    < 1 MB     → 直接用 MemoryStream / byte[]，不碰磁盘");
        Show($"    1~100 MB   → 临时文件（.NET 有 ArrayPool + FileStream 可以混用）");
        Show($"    > 100 MB   → 临时文件，且要考虑流式处理，不要整体加载");
        Show();
        var small = new MemoryStream();
        var pay = "小数据"u8.ToArray();
        small.Write(pay);
        Show($"  MemoryStream 演示：写了 {small.Length} 字节，完全不碰磁盘，Dispose 即释放");
        Show("  ASP.NET Core 的 IFormFile 也是这个策略：OpenReadStream() 背后可能是内存，也可能是临时文件，");
        Show("  取决于上传大小阈值（默认 64 KB 进内存，超过走临时文件）。");
        Show();

        Show("── 9. 清理策略：谁负责删残留 ──");
        Show("  三种方案：");
        Show("    1. DeleteOnClose —— 进程正常/崩溃退出都会删（最优先）");
        Show("    2. 启动时扫自己的临时子目录，删掉超过 N 小时的 —— 兜底");
        Show("    3. 交给系统：Windows 磁盘清理 / Linux systemd-tmpfiles —— 但不能指望");
        Show();
        // 演示方案 2
        var sweepDir = Path.Combine(Path.GetTempPath(), "case196-sweep-" + Path.GetRandomFileName()[..6]);
        Directory.CreateDirectory(sweepDir);
        try
        {
            for (var i = 0; i < 3; i++)
            {
                var f = Path.Combine(sweepDir, $"old{i}.tmp");
                File.WriteAllText(f, "x");
                File.SetLastWriteTime(f, DateTime.Now.AddHours(-10 - i));
            }
            File.WriteAllText(Path.Combine(sweepDir, "fresh.tmp"), "x");
            Show($"  造了 3 个「10 小时前」的文件 + 1 个刚写的文件");
            var cutoff = DateTime.Now.AddHours(-6);
            var victims = new DirectoryInfo(sweepDir).GetFiles("*.tmp")
                .Where(f => f.LastWriteTime < cutoff).ToArray();
            Show($"  超过 6 小时待清理：{victims.Length} 个 → {string.Join(", ", victims.Select(f => f.Name))}");
            foreach (var f in victims) f.Delete();
            Show($"  清理后剩余：{string.Join(", ", new DirectoryInfo(sweepDir).GetFiles().Select(f => f.Name))}");
        }
        finally
        {
            Directory.Delete(sweepDir, recursive: true);
        }
        Show();

        Show("── 10. 临时文件名的安全性：可预测 = 可攻击 ──");
        Show("  攻击场景（Linux 共享 /tmp，权限 777）：");
        Show("    1. 攻击者提前建好 /tmp/myapp-temp.txt 的符号链接，指向 /etc/passwd");
        Show("    2. 你的程序以 root 运行，打开同名文件写入 → 实际写进了 /etc/passwd");
        Show("  防御：");
        Show("    · 用 Path.GetRandomFileName()（CSPRNG，猜不到）");
        Show("    · 用 FileMode.CreateNew（已存在就失败，不会跟随符号链接写入）");
        Show("    · 用 FileOptions.DeleteOnClose（减少暴露窗口）");
        Show("    · 建自己的私有子目录并设权限（Unix: 0700）");
        Show();

        Show("── 11. 速度：临时文件真的比内存慢多少 ──");
        const int rounds = 200;
        var payloadBytes = new byte[4096];
        Random.Shared.NextBytes(payloadBytes);

        var sw = Stopwatch.StartNew();
        for (var i = 0; i < rounds; i++)
        {
            var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            File.WriteAllBytes(path, payloadBytes);
            _ = File.ReadAllBytes(path);
            File.Delete(path);
        }
        sw.Stop();
        var tFile = sw.Elapsed.TotalMilliseconds;

        sw.Restart();
        for (var i = 0; i < rounds; i++)
        {
            using var ms = new MemoryStream();
            ms.Write(payloadBytes);
            ms.Position = 0;
            _ = ms.ToArray();
        }
        sw.Stop();
        var tMem = sw.Elapsed.TotalMilliseconds;

        Show($"  写+读+删一个 4 KB 临时文件 × {rounds}：{tFile,8:F1} ms");
        Show($"  同样数据走 MemoryStream        × {rounds}：{tMem,8:F1} ms");
        Show($"  文件慢 {tFile / Math.Max(tMem, 0.001):F0} 倍");
        Show("  临时文件每次操作都是三次系统调用（open/write/read/unlink）+ 元数据更新，");
        Show("  所以能在内存里解决就别落盘。");
        Show();

        Show("本题要点：");
        Show("  1. Path.GetTempPath() 拿目录，Path.GetRandomFileName() 拿名字——不要用 GetTempFileName()。");
        Show("  2. 首选 FileOptions.DeleteOnClose：崩溃也会清理，不需要 try/finally。");
        Show("  3. 要传给外部程序就先关句柄，用 try/finally 删。");
        Show("  4. 建自己的私有子目录，别直接往公共临时目录扔文件。");
        Show("  5. 原子创建用 FileMode.CreateNew，不要用 Exists + Create。");
    }
}
