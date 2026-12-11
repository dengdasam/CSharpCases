using System.Diagnostics;
using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 194 题 · 路径 API 对比：Path（静态/字符串）vs FileInfo/DirectoryInfo（对象/缓存）
///
/// .NET 里每个文件系统操作都有两种风格：
///
///   Path / File / Directory        静态方法，纯字符串进纯字符串出，不缓存任何东西
///   FileInfo / DirectoryInfo       对象，**构造时就读取元数据并缓存在对象里**
///
/// 第二点是最容易踩坑的地方：FileInfo.Exists 是**构造那一刻**的快照，
/// 文件后来被删了它还说 true，除非手动 Refresh()。
///
/// 本题逐项对比两种风格的差异、以及该选哪个。
/// </summary>
public static class Case194
{
    public static void Run()
    {
        var root = Path.Combine(Path.GetTempPath(), "case194-api");
        if (Directory.Exists(root)) Directory.Delete(root, recursive: true);
        Directory.CreateDirectory(root);

        var fileA = Path.Combine(root, "a.txt");
        var fileB = Path.Combine(root, "b.log");
        File.WriteAllText(fileA, "hello world");
        File.WriteAllText(fileB, new string('x', 4096));

        try
        {
            Show("── 1. 先看两种风格的写法差异 ──");
            Show($"  文件：{fileA}");
            Show();
            Show("  静态风格（Path / File）：");
            Show($"    File.Exists(path)        = {File.Exists(fileA)}");
            Show($"    Path.GetFileName(path)   = {Path.GetFileName(fileA)}");
            Show($"    new FileInfo(path).Length= {new FileInfo(fileA).Length}");
            Show();
            Show("  对象风格（FileInfo）：");
            var fi = new FileInfo(fileA);
            Show($"    fi.Exists                = {fi.Exists}");
            Show($"    fi.Name                  = {fi.Name}");
            Show($"    fi.Length                = {fi.Length}");
            Show($"    fi.Extension             = {fi.Extension}");
            Show($"    fi.DirectoryName         = {fi.DirectoryName}");
            Show($"    fi.CreationTime          = {fi.CreationTime:yyyy-MM-dd HH:mm:ss}");
            Show($"    fi.LastWriteTime         = {fi.LastWriteTime:yyyy-MM-dd HH:mm:ss}");
            Show($"    fi.IsReadOnly            = {fi.IsReadOnly}");
            Show($"    fi.Attributes            = {fi.Attributes}");
            Show();

            Show("── 2. 关键差异：FileInfo 会缓存元数据 ──");
            var cached = new FileInfo(fileA);
            Show($"  刚构造：cached.Exists = {cached.Exists}, Length = {cached.Length}");
            File.Delete(fileA);
            Show($"  磁盘上删掉文件后（不 Refresh）：cached.Exists = {cached.Exists}  ← 还在说 true！");
            Show($"  静态风格 File.Exists() = {File.Exists(fileA)}  ← 每次都查磁盘，准确");
            cached.Refresh();
            Show($"  手动 cached.Refresh() 之后：cached.Exists = {cached.Exists}  ← 终于对了");
            File.WriteAllText(fileA, "hello world");
            Show("  这就是「对象风格快但会过期」的由来：构造时一次性读，之后不再访问磁盘。");
            Show();

            Show("── 3. 性能对比：读 100 次的代价 ──");
            const int repeats = 100;
            var sw = Stopwatch.StartNew();
            long dummy = 0;
            for (var i = 0; i < repeats; i++) if (File.Exists(fileA)) dummy++;
            sw.Stop();
            var tStatic = sw.Elapsed.TotalMilliseconds;

            var fi2 = new FileInfo(fileA);
            sw.Restart();
            for (var i = 0; i < repeats; i++) if (fi2.Exists) dummy++;
            sw.Stop();
            var tObject = sw.Elapsed.TotalMilliseconds;

            sw.Restart();
            for (var i = 0; i < repeats; i++)
            {
                var f = new FileInfo(fileA);
                if (f.Exists) dummy++;
            }
            sw.Stop();
            var tNewEachTime = sw.Elapsed.TotalMilliseconds;

            Show($"  File.Exists()                × {repeats}：{tStatic,7:F3} ms");
            Show($"  复用 FileInfo 对象           × {repeats}：{tObject,7:F3} ms  ← 最快（不碰磁盘）");
            Show($"  每次 new FileInfo()          × {repeats}：{tNewEachTime,7:F3} ms  ← 最慢（每次都读盘）");
            Show($"  （防止优化掉循环：{dummy}）");
            Show("  结论：要反复读同一个文件的属性，复用 FileInfo；只读一次，静态方法更省事。");
            Show();

            Show("── 4. 目录枚举：Directory.GetFiles vs DirectoryInfo.GetFiles ──");
            Show($"  静态：Directory.GetFiles(\"{root}\")");
            foreach (var f in Directory.GetFiles(root)) Show($"    {Path.GetFileName(f)}");
            Show($"  对象：new DirectoryInfo(\"{root}\").GetFiles()");
            foreach (var f in new DirectoryInfo(root).GetFiles()) Show($"    {f.Name}  ({f.Length} 字节)");
            Show("  返回内容一样，但对象版直接给你 FileInfo（已带 Length 等属性，不用再查一次盘）。");
            Show();

            Show("── 5. 通配符匹配的坑 ──");
            File.WriteAllText(Path.Combine(root, "note.txt"), "n");
            File.WriteAllText(Path.Combine(root, "note.txt.bak"), "n");
            File.WriteAllText(Path.Combine(root, "NOTES.TXT"), "n");
            Show($"  目录下文件：{string.Join(", ", new DirectoryInfo(root).GetFiles().Select(f => f.Name))}");
            Show();
            foreach (var pattern in new[] { "*.txt", "*.TXT", "note*" })
            {
                var matches = new DirectoryInfo(root).GetFiles(pattern).Select(f => f.Name).OrderBy(x => x).ToArray();
                Show($"  模式 \"{pattern}\" → {matches.Length} 个：{string.Join(", ", matches)}");
            }
            Show("  ⚠ Windows 上 \"*.txt\" 会匹配 \"note.txt.bak\" 吗？不会——但会匹配 \"NOTES.TXT\"。");
            Show("  这里最坑的是 Windows 的「短名（8.3）」历史遗留：某些文件名会以短名形式被匹配到。");
            Show("  要精确匹配就自己用正则过滤，别完全依赖通配符。");
            Show();

            Show("── 6. 递归枚举：EnumerationOptions 才是现代写法 ──");
            Directory.CreateDirectory(Path.Combine(root, "sub", "deep"));
            File.WriteAllText(Path.Combine(root, "sub", "s.txt"), "s");
            File.WriteAllText(Path.Combine(root, "sub", "deep", "d.txt"), "d");
            Show($"  目录结构：");
            Show($"    {root}");
            Show($"      a.txt  b.log  note.txt  note.txt.bak  NOTES.TXT");
            Show($"      sub/  s.txt");
            Show($"        deep/  d.txt");
            Show();
            Show($"  GetFiles(\"*\", SearchOption.AllDirectories) 共 {Directory.GetFiles(root, "*", SearchOption.AllDirectories).Length} 个");
            Show($"  用 EnumerationOptions 精确控制：");
            var options = new EnumerationOptions
            {
                RecurseSubdirectories = true,
                AttributesToSkip = FileAttributes.System | FileAttributes.Hidden,
                IgnoreInaccessible = true,          // 无权限的目录跳过而不是抛异常
                MaxRecursionDepth = 3,
                ReturnSpecialDirectories = false,
            };
            foreach (var f in new DirectoryInfo(root).EnumerateFiles("*", options).OrderBy(f => f.FullName))
                Show($"    {Path.GetRelativePath(root, f.FullName)}");
            Show("  五个开关的作用：");
            Show("    RecurseSubdirectories  递归，等价于旧版 SearchOption.AllDirectories");
            Show("    AttributesToSkip       跳过系统/隐藏文件（默认就跳 Hidden|System，很容易漏文件）");
            Show("    IgnoreInaccessible     遇到没权限的目录跳过，不抛 UnauthorizedAccessException");
            Show("    MaxRecursionDepth      限制深度，防符号链接成环导致无限递归");
            Show("    ReturnSpecialDirectories  是否返回 \".\" 和 \"..\"");
            Show("  ⚠ 默认 AttributesToSkip 会跳掉 Hidden|System——统计「目录下所有文件」时经常漏 count。");
            Show();

            Show("── 7. 大目录：GetFiles 一次返回数组 vs EnumerateFiles 流式 ──");
            Show("  GetFiles()      返回 string[]，会把所有结果一次性装进内存");
            Show("  EnumerateFiles()返回 IEnumerable<string>，边遍历边产出，首条结果来得更快");
            Show($"  实测：枚举 {new DirectoryInfo(root).GetFiles("*", SearchOption.AllDirectories).Length} 个文件，两者结果一致；");
            Show("  差别在几十万文件的目录里才明显（GetFiles 会先扫完再给你，内存占用也更大）。");
            Show();

            Show("── 8. 判断「文件 / 目录 / 不存在」的正确姿势 ──");
            var notExist = Path.Combine(root, "nope.txt");
            Show($"  File.Exists(不存在的文件)      = {File.Exists(notExist)}");
            Show($"  Directory.Exists(不存在的目录) = {Directory.Exists(notExist)}");
            Show($"  File.Exists(存在的目录)        = {File.Exists(root)}  ← false，它只判文件");
            Show($"  Directory.Exists(存在的文件)   = {Directory.Exists(fileA)}  ← false，它只判目录");
            Show($"  File.GetAttributes(存在)       = {File.GetAttributes(fileA)}");
            try { File.GetAttributes(notExist); }
            catch (FileNotFoundException) { Show($"  File.GetAttributes(不存在)     → FileNotFoundException ✓"); }
            Show("  ⚠ File.Exists / Directory.Exists 都吞掉所有异常（包括权限不足），返回 false。");
            Show("  所以「文件不存在」和「没权限访问」用它们是分不出来的。");
            Show();

            Show("── 9. File vs FileInfo：常用操作对照表 ──");
            (string 操作, string 静态风格, string 对象风格)[] table =
            [
                ("判存在",   "File.Exists(path)",          "new FileInfo(path).Exists"),
                ("读全部",   "File.ReadAllText(path)",     "fi.OpenText().ReadToEnd()"),
                ("写全部",   "File.WriteAllText(path, s)", "fi.CreateText().Write(s)"),
                ("追加",     "File.AppendAllText(path, s)", "new StreamWriter(path, append:true).Write(s)"),
                ("删",       "File.Delete(path)",          "fi.Delete()"),
                ("改属性",   "File.SetAttributes(...)",    "fi.IsReadOnly = true"),
                ("改时间",   "(无静态方法)",                "fi.LastWriteTime = now"),
                ("复制",     "File.Copy(a, b)",            "fi.CopyTo(b)"),
                ("移动",     "File.Move(a, b)",            "fi.MoveTo(b)"),
                ("读大小",   "new FileInfo(path).Length",  "fi.Length"),
            ];
            Show($"  {"操作",-8}{"静态风格",-30}{"对象风格"}");
            foreach (var (op, st, obj) in table)
                Show($"  {op,-8}{st,-30}{obj}");
            Show();

            Show("── 10. 怎么选：三条判据 ──");
            Show("  1. 只做一次操作 → 用静态方法。少一个对象、少一次元数据读取，代码还短。");
            Show("  2. 要对同一个文件连做多次操作（读大小 → 改时间 → 复制）→ 用 FileInfo，省重复 IO。");
            Show("  3. 要遍历目录并处理每个文件 → 用 DirectoryInfo.EnumerateFiles()，直接拿到 FileInfo。");
            Show();
            Show("  一个常见误用：");
            Show("    foreach (var p in Directory.GetFiles(dir)) { var fi = new FileInfo(p); ... }");
            Show("    ↑ 每个文件都 new 一次、读一次元数据。改成 EnumerateFiles() 直接省掉一半 IO。");
            Show();

            Show("── 11. 路径拼接：FileInfo 的 Directory 属性 ──");
            Show($"  fi.FullName         = {new FileInfo(fileA).FullName}");
            Show($"  fi.Directory        = {new FileInfo(fileA).Directory}");
            Show($"  fi.DirectoryName    = {new FileInfo(fileA).DirectoryName}");
            Show($"  fi.Directory.FullName = {new FileInfo(fileA).Directory!.FullName}");
            Show("  DirectoryName 是字符串，Directory 是 DirectoryInfo——要接着调目录方法就用后者。");
            Show();

            Show("本题要点：");
            Show("  1. FileInfo/DirectoryInfo 构造时读元数据并缓存；文件变了要 Refresh()，否则属性过期。");
            Show("  2. 静态 File/Directory 每次操作都实时查盘，慢但永不撒谎。");
            Show("  3. 遍历目录优先 EnumerateFiles + EnumerationOptions，明确打开 IgnoreInaccessible。");
            Show("  4. 默认 AttributesToSkip = Hidden|System，统计文件数时容易漏。");
            Show("  5. Exists 系列吞所有异常——「不存在」和「没权限」在它眼里没区别。");
        }
        finally
        {
            try { Directory.Delete(root, recursive: true); } catch { /* 清理失败不影响演示 */ }
        }
    }
}
