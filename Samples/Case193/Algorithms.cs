using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 193 题 · 路径操作
///
/// 路径处理看着简单，其实是安全漏洞的高发区。三个必须记住的点：
///
///   1. Path.Combine("/safe", "/etc/passwd") 返回 "/etc/passwd"——第二个参数是绝对路径会**直接覆盖**前面的
///   2. ".." 要靠 Path.GetFullPath 才能消解，字符串里躺着的 ".." 是看不出来的
///   3. 校验「是否在某个目录内」不能用 StartsWith("/safe")，因为 "/safeevil" 也会通过
///
/// 本题前半是 API 全景，后半是这三个坑的实测。
/// </summary>
public static class Case193
{
    public static void Run()
    {
        Show("── 1. 路径拼接：Combine 的覆盖陷阱 ──");
        Show($"  Combine(\"a\", \"b\")        = {Path.Combine("a", "b")}");
        Show($"  Combine(\"a\", \"b\", \"c\")   = {Path.Combine("a", "b", "c")}");
        Show($"  Combine(\"a/\", \"b\")       = {Path.Combine("a/", "b")}");
        Show($"  Combine(\"/root\", \"a\")     = {Path.Combine("/root", "a")}");
        Show($"  Combine(\"/root\", \"/a\")    = {Path.Combine("/root", "/a")}  ← ⚠ 绝对路径直接顶掉前面的！");
        Show($"  Combine(\"/root\", \"\")      = {Path.Combine("/root", "")}");
        Show($"  Combine(\"a\", \"../b\")      = {Path.Combine("a", "../b")}  ← 保留 ..，不解析");
        Show("  第 5 行就是经典的路径穿越漏洞入口。用户传的路径必须先用 GetFullPath 规范化再校验。");
        Show();

        Show("── 2. 各部分拆解 ──");
        var sample = OperatingSystem.IsWindows()
            ? @"C:\Users\dee\Documents\报告.docx"
            : "/home/dee/Documents/报告.docx";
        Show($"  路径：{sample}");
        Show($"    GetDirectoryName   = {Path.GetDirectoryName(sample)}");
        Show($"    GetFileName        = {Path.GetFileName(sample)}");
        Show($"    GetFileNameWithoutExtension = {Path.GetFileNameWithoutExtension(sample)}");
        Show($"    GetExtension       = {Path.GetExtension(sample)}");
        Show($"    GetPathRoot        = {Path.GetPathRoot(sample)}");
        Show($"    HasExtension       = {Path.HasExtension(sample)}");
        Show($"    IsPathFullyQualified = {Path.IsPathFullyQualified(sample)}");
        Show($"    IsPathRooted       = {Path.IsPathRooted(sample)}");
        Show($"    IsPathRooted(\"a/b\")  = {Path.IsPathRooted("a/b")}  ← false 是相对路径");
        Show();

        Show("── 3. 规范化：GetFullPath 是唯一正确处理 \"..\" 的 API ──");
        Show($"  GetFullPath(\"a/../b\")        = {Path.GetFullPath("a/../b")}");
        Show($"  GetFullPath(\"a/./b\")         = {Path.GetFullPath("a/./b")}");
        Show($"  GetFullPath(\"a//b\")          = {Path.GetFullPath("a//b")}");
        Show($"  GetFullPath(\"a/b/../../c\")   = {Path.GetFullPath("a/b/../../c")}");
        Show($"  当前目录：{Environment.CurrentDirectory}");
        Show($"  GetFullPath(\"..\") 会跑到上一级：{Path.GetFullPath("..")}");
        Show("  注意 GetFullPath 依赖「当前工作目录」，而工作目录是多线程共享的可变状态——");
        Show("  服务端代码不要依赖相对路径，一律用绝对路径。");
        Show();

        Show("── 4. 安全校验的三个错误写法 ──");
        var safeRoot = Path.Combine(Path.GetTempPath(), "case193-safe");
        Directory.CreateDirectory(safeRoot);
        Show($"  受保护目录：{safeRoot}");
        Show();

        // 攻击样本
        var attacks = new[]
        {
            Path.Combine(safeRoot, "../evil.txt"),
            Path.Combine(safeRoot, "../../../etc/passwd"),
        };

        Show("  错误写法 A：直接用 Combine 拼，不校验");
        foreach (var a in attacks)
            Show($"    Combine(safeRoot, ...) → {a}");
        Show("    ↑ 字符串里带着 ..，实际指向目录外");
        Show();

        Show("  错误写法 B：StartsWith 判定（会被同前缀目录骗过）");
        var tricky = safeRoot + "evil";
        Show($"    \"{tricky}\".StartsWith(\"{safeRoot}\") = {tricky.StartsWith(safeRoot)}  ← 假阳性！");
        Show($"    {safeRoot} 和 {tricky} 是两个不同目录，但前缀相同");
        Show();

        Show("  正确写法：GetFullPath 规范化 → 比较时补尾分隔符");
        foreach (var a in attacks)
        {
            var full = Path.GetFullPath(a);
            var rootWithSep = Path.TrimEndingDirectorySeparator(Path.GetFullPath(safeRoot))
                              + Path.DirectorySeparatorChar;
            var ok = full.StartsWith(rootWithSep, StringComparison.OrdinalIgnoreCase);
            var okExact = full.Equals(Path.TrimEndingDirectorySeparator(Path.GetFullPath(safeRoot)),
                                      StringComparison.OrdinalIgnoreCase);
            Show($"    输入 {a}");
            Show($"    → 规范化 {full}");
            Show($"    → 在目录内：{ok || okExact}");
        }
        Show();

        Show("── 5. 封装成可复用的方法（生产代码应当这么写） ──");
        Show($"  IsInside(\"{safeRoot}\", \"a/b.txt\")     = {IsInside(safeRoot, "a/b.txt")}     ← 相对路径合法");
        Show($"  IsInside(\"{safeRoot}\", \"../evil.txt\") = {IsInside(safeRoot, "../evil.txt")}    ← 越界被拦");
        Show($"  IsInside(\"{safeRoot}\", \"/etc/passwd\") = {IsInside(safeRoot, "/etc/passwd")}    ← 绝对路径被拦");
        Show($"  IsInside(前缀相同的兄弟目录) → 也能正确判定为不在内");
        Show();

        Show("── 6. 扩展名与「看起来像文件的路径」 ──");
        foreach (var p in new[] { "a.txt", "a.tar.gz", "a", "a.", ".gitignore", "dir/name.tar.gz" })
            Show($"  {p,-20} 扩展名 = \"{Path.GetExtension(p)}\"   无扩展名 = {Path.GetFileNameWithoutExtension(p)}");
        Show("  a.tar.gz 的扩展名只有 .gz——「双扩展名」是攻击手法（shell.php.jpg）");
        Show("  所以校验上传文件类型时，要检查「最后一个扩展名」，而不是 Contains(\".jpg\")");
        Show();

        Show("── 7. 非法字符与长度限制 ──");
        var badChars = Path.GetInvalidFileNameChars();
        var badPath = Path.GetInvalidPathChars();
        Show($"  GetInvalidFileNameChars() 共 {badChars.Length} 个：{Describe(badChars)}");
        Show($"  GetInvalidPathChars()     共 {badPath.Length} 个：{Describe(badPath)}");
        Show("  Windows 还额外保留这些名字（不区分大小写）：CON / PRN / AUX / NUL / COM1~9 / LPT1~9");
        Show("  以及以 . 或空格结尾的名字也会出问题（Win32 内部会裁掉尾部空格）。");
        Show();

        Show("── 8. 跨平台：分隔符不能写死 ──");
        Show($"  DirectorySeparatorChar   = '{Path.DirectorySeparatorChar}'");
        Show($"  AltDirectorySeparatorChar= '{Path.AltDirectorySeparatorChar}'");
        Show($"  PathSeparator            = '{Path.PathSeparator}'（PATH 环境变量的分隔符）");
        Show($"  VolumeSeparatorChar      = '{Path.VolumeSeparatorChar}'");
        Show($"  IsWindows()              = {OperatingSystem.IsWindows()}");
        Show("  Linux 上反斜杠 \"\\\" 是合法的文件名字符，不是分隔符——所以手写 '\\' 拼路径跨平台必炸。");
        Show();

        Show("── 9. 大小写敏感性 ──");
        Show($"  Windows 文件系统不区分大小写，Linux 区分。判定比较时用：");
        Show($"    {(OperatingSystem.IsWindows() ? "OrdinalIgnoreCase" : "Ordinal")}");
        Show($"  也就是 OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal");
        Show($"  本例 IsInside 就是这么写的。");
        Show();

        Show("── 10. 路径与 URI 的区别：别把两者混用 ──");
        Show($"  路径：{sample}");
        Show($"  → URI：{new Uri(sample).AbsoluteUri}");
        Show($"  Path.Combine 处理的是文件系统路径，Uri 处理的是 URL——");
        Show($"  Uri 会做百分号编码（中文变 %XX）和正斜杠化，两者不能互换。");
        var uriWithSpace = new Uri("https://example.com/a b/c.txt");
        Show($"  \"https://example.com/a b/c.txt\" → {uriWithSpace.AbsoluteUri}  ← 空格被编码成 %20");
        Show();

        Show("── 11. 临时目录与特殊文件夹 ──");
        Show($"  Path.GetTempPath()        = {Path.GetTempPath()}");
        var tempFile = Path.GetTempFileName();
        Show($"  Path.GetTempFileName()    = {tempFile}  ← 注意：这个会真的创建文件！");
        File.Delete(tempFile);   // 演示完立刻删掉，别留垃圾
        Show($"  GetRandomFileName()       = {Path.GetRandomFileName()}  ← 只生成名字，不创建");
        Show($"  Environment.CurrentDirectory = {Environment.CurrentDirectory}");
        Show($"  AppContext.BaseDirectory  = {AppContext.BaseDirectory}");
        Show($"  SpecialFolder.LocalApplicationData = {Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)}");
        Show("  GetTempFileName 会在磁盘上留下空文件，忘了删就是垃圾。下一题（196）专门讲这个坑。");
        Show();

        Show("── 12. 相对路径的解析规则 ──");
        Show($"  以当前工作目录为基准：{Environment.CurrentDirectory}");
        Show($"    \"a.txt\"        → {Path.GetFullPath("a.txt")}");
        Show($"    \"./a.txt\"      → {Path.GetFullPath("./a.txt")}");
        Show($"    \"../a.txt\"     → {Path.GetFullPath("../a.txt")}");
        Show("  这就是为什么「双击启动的 exe 找不到配置文件」——工作目录不是 exe 所在目录。");
        Show($"  要用 exe 旁边的文件，应该拼 AppContext.BaseDirectory：");
        Show($"    {Path.Combine(AppContext.BaseDirectory, "config.json")}");
        Show();

        Show("本题要点：");
        Show("  1. Path.Combine 遇到绝对路径会覆盖前面所有内容 → 用户输入必须过 GetFullPath + 目录校验。");
        Show("  2. 目录校验要比较「规范化后的路径 + 尾分隔符」，不能 StartsWith 原字符串。");
        Show("  3. 分隔符、大小写敏感性都随平台变，永远用 Path.* 常量与 OperatingSystem.IsWindows()。");
        Show("  4. GetExtension 只取最后一个点后的部分，双扩展名攻击要留意。");
        Show("  5. 读配置文件用 AppContext.BaseDirectory，不要用当前工作目录。");
    }

    /// <summary>把相对/绝对输入解析成绝对路径，并判断是否落在 root 目录内。</summary>
    public static bool IsInside(string root, string candidate)
    {
        var fullRoot = Path.TrimEndingDirectorySeparator(Path.GetFullPath(root));
        var full = Path.GetFullPath(candidate, fullRoot);   // 相对路径按 root 解析
        // 完全相等（就是 root 本身）或者在 root + 分隔符 之下
        if (full.Equals(fullRoot, StringComparison.OrdinalIgnoreCase)) return true;
        var prefix = fullRoot + Path.DirectorySeparatorChar;
        return full.StartsWith(prefix,
            OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);
    }

    private static string Describe(char[] chars)
    {
        return string.Join(" ", chars.Select(c => c < 32 ? $"\\u{(int)c:X4}" : $"'{c}'"));
    }
}
