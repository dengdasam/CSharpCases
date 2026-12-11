using System.Text;
using CSharpCases.Core;

namespace CSharpCases.Cases;

/// <summary>
/// 155 目录树：递归枚举 + 三种致命坑。
/// 教学点：`Directory.GetFiles(path, "*", SearchOption.AllDirectories)` 一行就能递归，
/// 但这一行在生产里会以三种方式炸：
///   ① 符号链接/联接点 → 无限递归（甚至能绕回祖先目录）；
///   ② 无权访问的子目录 → 直接抛 UnauthorizedAccessException，整个枚举全废；
///   ③ 路径超过 MAX_PATH → 老 API 抛 PathTooLongException（.NET Core 已默认解除此限制）。
/// 正确姿势是 `EnumerationOptions`：显式指定 IgnoreInaccessible、AttributesToSkip、MaxRecursionDepth。
/// 另外 `GetFiles` 返回 `string[]` 会把整个结果集载入内存，几十万文件就该用 `EnumerateFiles`。
/// </summary>
public static class Case155
{
    public static string Number => "155";
    public static string Title => "目录树";

    public static string Run()
    {
        var sb = new StringBuilder();

        using var ws = TempWorkspace.Create("155");

        // 造一棵有层次的目录树
        var layout = new (string Path, long Size)[]
        {
            ("README.md", 120),
            ("src/Program.cs", 2048),
            ("src/Core/CaseRunner.cs", 1500),
            ("src/Core/TempWorkspace.cs", 900),
            ("src/Cases/Case001.cs", 700),
            ("tests/SmokeTests.cs", 1100),
            ("tests/Cases/Case101Tests.cs", 800),
            ("docs/guide/install.md", 3000),
            ("docs/guide/config.md", 2200),
            ("docs/faq.md", 1600),
        };
        foreach (var (rel, size) in layout)
            File.WriteAllText(ws.Path_(rel), new string('x', (int)size));

        sb.AppendLine("── 1. 沙箱目录结构 ──");
        sb.AppendLine(Tree(ws.Root, ws.Root));

        sb.AppendLine("── 2. 三种枚举方式对比 ──");
        var all = Directory.GetFiles(ws.Root, "*", SearchOption.AllDirectories);
        sb.AppendLine($"  GetFiles(*, AllDirectories)   {all.Length,3} 个文件   返回 string[]，一次全载入内存");
        var lazy = Directory.EnumerateFiles(ws.Root, "*", SearchOption.AllDirectories);
        sb.AppendLine($"  EnumerateFiles(同上)          惰性序列  拿到第一项时才真正扫描，可 foreach 中途 break");
        var topOnly = Directory.GetFiles(ws.Root, "*", SearchOption.TopDirectoryOnly);
        sb.AppendLine($"  TopDirectoryOnly              {topOnly.Length,3} 个文件   只要当前层，不递归");
        sb.AppendLine();
        sb.AppendLine("  规则：只在「要数总数」时用 GetFiles，其余一律 EnumerateFiles。");
        sb.AppendLine("  10 万文件的目录里，GetFiles 会先分配一个 10 万元素的数组才开始干活。");

        sb.AppendLine();
        sb.AppendLine("── 3. 排序与分组：按扩展名统计 ──");
        var byExt = all.GroupBy(f => Path.GetExtension(f).ToLowerInvariant())
                       .Select(g => (Ext: g.Key, Count: g.Count(), Bytes: g.Sum(f => new FileInfo(f).Length)))
                       .OrderByDescending(x => x.Bytes)
                       .ToList();
        sb.AppendLine($"    {Pad("扩展名", 12)}{Pad("文件数", 8)}{Pad("总字节", 14, right: true)}");
        foreach (var (ext, count, bytes) in byExt)
            sb.AppendLine($"    {Pad(ext.Length == 0 ? "(无)" : ext, 12)}{Pad(count.ToString(), 8)}{Pad(bytes.ToString("N0"), 14, right: true)}");
        sb.AppendLine("  注意 totalBytes 用的是 Length 元数据，不读文件内容——统计大小不要 File.ReadAllBytes().Length。");

        sb.AppendLine();
        sb.AppendLine("── 4. EnumerationOptions：生产环境必须显式配 ──");
        var options = new EnumerationOptions
        {
            RecurseSubdirectories = true,
            IgnoreInaccessible = true,                        // ← 无权限的目录静默跳过，不再整批失败
            AttributesToSkip = FileAttributes.ReparsePoint       // ← 跳过符号链接，避免无限递归
                               | FileAttributes.Hidden
                               | FileAttributes.System,
            MaxRecursionDepth = 8,                            // ← 深度上限，兜底
            ReturnSpecialDirectories = false,                 // ← 不要 . 和 ..
            MatchType = MatchType.Simple,
        };
        var guarded = Directory.EnumerateFiles(ws.Root, "*", options).ToList();
        sb.AppendLine($"  IgnoreInaccessible=true / AttributesToSkip=ReparsePoint|Hidden|System / MaxRecursionDepth=8");
        sb.AppendLine($"  结果：{guarded.Count} 个文件（本例无隐藏文件、无链接，所以和上面相同）");
        sb.AppendLine("  但换成 `C:\\Users\\xxx` 这种真实目录，不加这两个开关通常会直接崩。");

        sb.AppendLine();
        sb.AppendLine("── 5. 坑一：符号链接导致无限递归 ──");
        var linkRoot = ws.Path_("link/lab");
        Directory.CreateDirectory(linkRoot);
        Directory.CreateDirectory(Path.Combine(linkRoot, "real"));
        File.WriteAllText(Path.Combine(linkRoot, "real", "data.txt"), "真实文件");
        var triedLink = false;
        try
        {
            Directory.CreateSymbolicLink(Path.Combine(linkRoot, "real", "loop"), linkRoot);
            triedLink = true;
            sb.AppendLine("  已在 real/ 下建一个指回上级的链接：link/lab/real/loop -> link/lab");
            sb.AppendLine("  这等价于 `ln -s .. loop`，不跳过 ReparsePoint 的递归枚举会一路钻下去。");
            var saver = new EnumerationOptions
            {
                RecurseSubdirectories = true,
                AttributesToSkip = FileAttributes.ReparsePoint,
                MaxRecursionDepth = 32,
                IgnoreInaccessible = true,
            };
            var safeCount = Directory.EnumerateFiles(linkRoot, "*", saver).Count();
            sb.AppendLine($"  加了 AttributesToSkip=ReparsePoint 后：只扫到 {safeCount} 个文件，没有进链接");
            var unsafeCount = Directory.EnumerateFiles(linkRoot, "*", new EnumerationOptions
            {
                RecurseSubdirectories = true,
                MaxRecursionDepth = 4,
                IgnoreInaccessible = true,
            }).Count();
            sb.AppendLine($"  不加（靠 MaxRecursionDepth=4 兜住）：扫到 {unsafeCount} 个 —— 同一个文件被重复计入多次");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or PlatformNotSupportedException)
        {
            sb.AppendLine($"  本机无法创建符号链接（{ex.GetType().Name}：需要管理员权限或开发者模式）");
            sb.AppendLine("  这一点本身也是坑：同一份遍历代码，在有链接的机器上才暴露问题。");
        }
        finally
        {
            // 链接不主动删会让 Directory.Delete 递归删除时踩到，先摘掉
            var loop = Path.Combine(linkRoot, "real", "loop");
            if (triedLink)
            {
                try { Directory.Delete(loop); } catch (IOException) { } catch (UnauthorizedAccessException) { }
            }
        }

        sb.AppendLine();
        sb.AppendLine("── 6. 坑二：无权访问的目录 ──");
        sb.AppendLine("  Directory.GetFiles(..., AllDirectories) 碰到一个拒绝访问的子目录就**整批抛异常**：");
        sb.AppendLine("    UnauthorizedAccessException: Access to the path 'C:\\System Volume Information' is denied.");
        sb.AppendLine("  而那个目录里的文件你其实根本不需要。");
        sb.AppendLine("  解法优先级：① IgnoreInaccessible=true（.NET Core 2.1+，最省事）");
        sb.AppendLine("              ② 自己 try/catch（.NET Framework 时代的老办法，要手写递归）");
        sb.AppendLine("              ③ 用管理员权限跑（最差，扩大了权限面）");

        sb.AppendLine();
        sb.AppendLine("── 7. 手写递归遍历（要精细控制时）──");
        var manual = new List<string>();
        WalkManual(ws.Root, ws.Root, manual, depth: 0, maxDepth: 3);
        sb.AppendLine($"  手写 DFS 收集到 {manual.Count} 个条目（含目录），可控点全在自己手里：");
        sb.AppendLine("    · 遇到异常可以只记日志不中断");
        sb.AppendLine("    · 可以边遍历边处理（比如边算大小边删空目录）");
        sb.AppendLine("    · 可以做「先序/后序」——后序才能安全删空目录");

        sb.AppendLine();
        sb.AppendLine("── 8. 速查表 ──");
        sb.AppendLine($"    {Pad("需求", 16)}{Pad("API", 44)}备注");
        sb.AppendLine($"    {Pad("列当前层文件", 16)}{Pad("GetFiles(dir)", 44)}不含子目录");
        sb.AppendLine($"    {Pad("递归列文件", 16)}{Pad("EnumerateFiles + Options", 44)}别用 SearchOption 裸奔");
        sb.AppendLine($"    {Pad("列目录本身", 16)}{Pad("EnumerateDirectories", 44)}配 DirectoryInfo 拿属性");
        sb.AppendLine($"    {Pad("文件树结构", 16)}{Pad("递归 + Name/FullName", 44)}见本题目录树输出");
        sb.AppendLine($"    {Pad("元信息总览", 16)}{Pad("DirectoryInfo.EnumerateFileSystemInfos()", 44)}FileSystemInfo 统一处理文件和目录");

        return sb.ToString();
    }

    /// <summary>生成 ASCII 目录树（后序闭合，画出手感正确的树枝）。</summary>
    internal static string Tree(string root, string displayRoot)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"  {Path.GetFileName(displayRoot) ?? displayRoot}/");
        Build(root, "");
        return sb.ToString();

        void Build(string dir, string prefix)
        {
            var entries = Directory.EnumerateFileSystemEntries(dir)
                                   .OrderBy(p => File.Exists(p) ? 1 : 0)     // 目录在前
                                   .ThenBy(p => Path.GetFileName(p), StringComparer.Ordinal)
                                   .ToList();
            for (var i = 0; i < entries.Count; i++)
            {
                var isLast = i == entries.Count - 1;
                var entry = entries[i];
                var name = Path.GetFileName(entry);
                var isDir = Directory.Exists(entry);
                sb.AppendLine($"  {prefix}{(isLast ? "└── " : "├── ")}{name}{(isDir ? "/" : "")}");
                if (isDir) Build(entry, prefix + (isLast ? "    " : "│   "));
            }
        }
    }

    /// <summary>手写 DFS：先序访问，可随时中断，异常自己兜。</summary>
    internal static void WalkManual(string dir, string displayRoot, List<string> sink, int depth, int maxDepth)
    {
        if (depth > maxDepth) return;

        IEnumerable<string> dirs;
        IEnumerable<string> files;
        try
        {
            dirs = Directory.EnumerateDirectories(dir).ToList();
            files = Directory.EnumerateFiles(dir).ToList();
        }
        catch (UnauthorizedAccessException) { return; }
        catch (IOException) { return; }

        foreach (var f in files) sink.Add(f);
        foreach (var d in dirs)
        {
            if ((File.GetAttributes(d) & FileAttributes.ReparsePoint) != 0) continue;   // 跳过链接
            sink.Add(d);
            WalkManual(d, displayRoot, sink, depth + 1, maxDepth);
        }
    }

    /// <summary>
    /// 按**显示宽度**补空格。Console 里一个汉字占 2 个 ASCII 宽度，
    /// 直接用 <c>{0,-10}</c> 会让中文列参差不齐——这是控制台排版的老坑。
    /// </summary>
    internal static string Pad(string text, int width, bool right = false)
    {
        var display = text.Sum(c => c >= 0x2E80 ? 2 : 1);        // 粗略：CJK 区按双宽算
        var spaces = Math.Max(0, width - display);
        return right ? new string(' ', spaces) + text : text + new string(' ', spaces);
    }
}
