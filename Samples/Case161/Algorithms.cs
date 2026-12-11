using System.Text;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 161 题 · 路径与环境变量
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case161;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case161
{
    public static void Run()
    {
        var sb = new StringBuilder();

        ShowCaptured(sb, "── 1. Path.Combine：最有用也最容易用错 ──");
        ShowCaptured(sb, $"  平台分隔符：DirectorySeparatorChar = '{Path.DirectorySeparatorChar}'，AltDirectorySeparatorChar = '{Path.AltDirectorySeparatorChar}'");
        ShowCaptured(sb);
        var combos = new (string A, string B, string Note)[]
        {
            ("data", "app.log", "普通相对拼接"),
            ("data/", "app.log", "尾部已有分隔符，不重复"),
            ("/var/log", "app.log", "绝对 + 相对"),
            ("/var/log", "/etc/passwd", "★ 后者以分隔符开头 → 前面的 /var/log 被丢弃"),
            ("C:\\logs", "D:\\data\\x.txt", "★ 后者是完整路径 → 前者被丢弃（Windows）"),
            ("", "app.log", "空基准 → 直接返回后者"),
            ("data", "", "空相对 → 返回带尾分隔符的基准"),
        };
        ShowCaptured(sb, $"  {"A",-22}{"B",-18}{"Combine 结果",-32}说明");
        foreach (var (a, b, note) in combos)
            ShowCaptured(sb, $"  {a,-22}{b,-18}{Path.Combine(a, b),-32}{note}");
        ShowCaptured(sb);
        ShowCaptured(sb, "  最坑的是第 4 行：拼接出来的不是「/var/log/etc/passwd」，而是「/etc/passwd」。");
        ShowCaptured(sb, "  攻击者只需要控制文件名参数为 `/etc/passwd`，就能读到任意文件——这就是**路径穿越**漏洞。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 防路径穿越：GetFullPath + 前缀校验 ──");
        using var ws = TempWorkspace.Create("161");
        var safeRoot = Path.GetFullPath(ws.Root);
        var attempts = new[] { "report.txt", "sub/report.txt", "../outside.txt", "/etc/passwd", "..\\..\\windows\\win.ini" };
        ShowCaptured(sb, $"  允许的根目录：{Path.GetFileName(safeRoot)}/（沙箱）");
        ShowCaptured(sb, $"  {"用户输入",-26}{"解析后",-34}判定");
        foreach (var input in attempts)
        {
            var resolved = Path.GetFullPath(Path.Combine(safeRoot, input));
            var inside = IsUnder(resolved, safeRoot);
            var shown = resolved.Length > 32 ? "…" + resolved[^30..] : resolved;
            ShowCaptured(sb, $"  {input,-26}{shown,-34}{(inside ? "放行" : "拒绝 ← 越界")}");
        }
        ShowCaptured(sb);
        ShowCaptured(sb, "  判定逻辑：`Path.GetFullPath(Path.Combine(root, userInput))` 之后，");
        ShowCaptured(sb, "  检查结果是否以 `root + 分隔符` 开头（大小写按平台规则）。");
        ShowCaptured(sb, "  注意别用 `StartsWith(root)`——`/data/app` 会误放行 `/data/app-evil`。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 分解与重组：Path 的七个常用方法 ──");
        var sample = Path.Combine("opt", "myapp", "bin", "release", "myapp.dll");
        ShowCaptured(sb, $"  样本：{sample}");
        ShowCaptured(sb, $"    GetDirectoryName      {Path.GetDirectoryName(sample)}");
        ShowCaptured(sb, $"    GetFileName           {Path.GetFileName(sample)}");
        ShowCaptured(sb, $"    GetFileNameWithoutExtension  {Path.GetFileNameWithoutExtension(sample)}");
        ShowCaptured(sb, $"    GetExtension          {Path.GetExtension(sample)}");
        ShowCaptured(sb, $"    ChangeExtension(\".exe\")  {Path.ChangeExtension(sample, ".exe")}");
        var sampleRoot = Path.GetPathRoot(sample);
        ShowCaptured(sb, $"    GetPathRoot           {(string.IsNullOrEmpty(sampleRoot) ? "(空串 → 相对路径)" : sampleRoot)}");
        ShowCaptured(sb, $"    IsPathRooted          {Path.IsPathRooted(sample)}");
        ShowCaptured(sb);
        ShowCaptured(sb, $"  相对路径版本（无根）：{Path.Combine("data", "x.txt")}");
        var relRoot = Path.GetPathRoot(Path.Combine("data", "x.txt"));
        ShowCaptured(sb, $"    GetPathRoot           {(string.IsNullOrEmpty(relRoot) ? "(空串 → 相对路径)" : relRoot)}  ← 注意是空串不是 null");
        ShowCaptured(sb, $"    IsPathRooted          {Path.IsPathRooted(Path.Combine("data", "x.txt"))}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 跨平台差异：GetFileName 对 '/' 的态度 ──");
        ShowCaptured(sb, $"  输入 \"a/b.txt\"（正斜杠）");
        ShowCaptured(sb, $"    GetFileName = {Path.GetFileName("a/b.txt")}");
        ShowCaptured(sb, "    Windows：'/' 和 '\\' 都算分隔符 → 返回 b.txt");
        ShowCaptured(sb, "    Linux  ：只有 '/' 算分隔符   → 同样返回 b.txt（碰巧一致）");
        ShowCaptured(sb);
        var backslashInput = "a" + Path.DirectorySeparatorChar + "b.txt";
        var isWin = OperatingSystem.IsWindows();
        ShowCaptured(sb, $"  输入 a\\b.txt（反斜杠分隔）");
        ShowCaptured(sb, $"    GetFileName = {Path.GetFileName(backslashInput)}");
        ShowCaptured(sb, $"    本机是 {(isWin ? "Windows" : "Linux/macOS")}：{(isWin ? "反斜杠是分隔符 → 返回 b.txt" : "反斜杠是合法文件名字符 → 返回整串")}");
        ShowCaptured(sb, "    同一段代码在两个平台语义完全不同——所以路径解析永远交给 Path，别自己 split。");
        ShowCaptured(sb);
        ShowCaptured(sb, $"  无效字符检查：Path.GetInvalidFileNameChars() 共 {Path.GetInvalidFileNameChars().Length} 个");
        ShowCaptured(sb, $"    Windows 包含 < > : \" / \\ | ? * 和控制字符；Linux 上只有 '/' 和 '\\0'");
        ShowCaptured(sb, $"    Path.GetInvalidPathChars() 共 {Path.GetInvalidPathChars().Length} 个");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 特殊文件夹：别硬编码 ──");
        var folders = new (string Name, Environment.SpecialFolder Kind)[]
        {
            ("用户目录", Environment.SpecialFolder.UserProfile),
            ("ApplicationData", Environment.SpecialFolder.ApplicationData),
            ("LocalApplicationData", Environment.SpecialFolder.LocalApplicationData),
            ("Temp", Environment.SpecialFolder.InternetCache),
            ("我的文档", Environment.SpecialFolder.MyDocuments),
            ("ProgramFiles", Environment.SpecialFolder.ProgramFiles),
        };
        ShowCaptured(sb, $"  {"位置",-22}{"实际路径"}");
        foreach (var (name, kind) in folders)
            ShowCaptured(sb, $"  {name,-22}{Environment.GetFolderPath(kind)}");
        ShowCaptured(sb);
        ShowCaptured(sb, $"  Path.GetTempPath()  →  {Path.GetTempPath()}");
        ShowCaptured(sb, $"  AppContext.BaseDirectory  →  {AppContext.BaseDirectory}");
        ShowCaptured(sb, "  `AppContext.BaseDirectory` 是「程序集所在目录」，比 `Directory.GetCurrentDirectory()` 可靠——");
        ShowCaptured(sb, "  后者会被用户在命令行里 `cd` 改掉，读配置/找资源就全错了。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 环境变量：读、写、三档作用域 ──");
        const string probe = "CSHARPCASES_PROBE";
        ShowCaptured(sb, $"  读取不存在的变量：Environment.GetEnvironmentVariable(\"{probe}\") = {Environment.GetEnvironmentVariable(probe) ?? "null"}");
        ShowCaptured(sb, $"  带默认值写法：GetEnvironmentVariable(\"{probe}\") ?? \"{probe}_DEFAULT\" → {Environment.GetEnvironmentVariable(probe) ?? probe + "_DEFAULT"}");
        ShowCaptured(sb);
        Environment.SetEnvironmentVariable(probe, "process-scope");
        ShowCaptured(sb, $"  进程内设置后读取：{Environment.GetEnvironmentVariable(probe)}");
        Environment.SetEnvironmentVariable(probe, null);
        ShowCaptured(sb, $"  设为 null 即删除：{Environment.GetEnvironmentVariable(probe) ?? "null"}");
        ShowCaptured(sb);
        ShowCaptured(sb, "  三档作用域（第二个参数 EnvironmentalVariableTarget）：");
        ShowCaptured(sb, "    Process  ← 只在当前进程有效，子进程继承。默认值，最适合测试与程序内部传参");
        ShowCaptured(sb, "    User     ← 写入当前用户注册表（Windows）/ shell profile（Linux 需谨慎）");
        ShowCaptured(sb, "    Machine  ← 全机器共享，需要管理员权限");
        ShowCaptured(sb, "  生产里**不要**用 User/Machine 档——你改的是别人的机器，卸载时也清不掉。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 大小写敏感性：Linux 与 Windows 的分水岭 ──");
        ShowCaptured(sb, $"  Environment.GetEnvironmentVariable(\"PATH\") 非空：{!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("PATH"))}");
        ShowCaptured(sb, $"  Environment.GetEnvironmentVariable(\"path\") 非空：{!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("path"))}");
        ShowCaptured(sb, "  本机为 Windows：查 \"path\" 也能命中（不区分大小写）。");
        ShowCaptured(sb, "  在 Linux 上查 \"path\" 通常返回 null——部署脚本里变量名拼错就一直读不到。");
        ShowCaptured(sb, "  教训：环境变量名统一用全大写下划线风格（DB_HOST），跨平台一致。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 环境变量多值：PATH 这类列表 ──");
        var pathVar = Environment.GetEnvironmentVariable("PATH") ?? "";
        var entries = pathVar.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries);
        ShowCaptured(sb, $"  PATH 分隔符：'{Path.PathSeparator}'（Windows 是 ';'，Linux 是 ':'）");
        ShowCaptured(sb, $"  本机 PATH 共 {entries.Length} 项，前 5 项：");
        foreach (var entry in entries.Take(5))
            ShowCaptured(sb, $"    {entry}");
        var suspicious = entries.Where(e => e.Length <= 2 && !e.Contains(Path.DirectorySeparatorChar)).ToList();
        if (suspicious.Count > 0)
        {
            var cleaned = entries.Except(suspicious, StringComparer.OrdinalIgnoreCase)
                                 .Distinct(StringComparer.OrdinalIgnoreCase)
                                 .ToList();
            ShowCaptured(sb, $"  ⚠ 本机 PATH 里有 {suspicious.Count} 个无效项（{string.Join("、", suspicious.Distinct())}）：只有盘符没有具体路径");
            ShowCaptured(sb, $"  按上面的规矩清理后：{entries.Length} 项 → {cleaned.Count} 项（去掉了无效项和重复项）");
        }
        ShowCaptured(sb, "  增量修改的正确姿势是「读出来 → split → 去重去空 → 加新项 → join 回去」，");
        ShowCaptured(sb, "  而不是 `PATH = newDir + \";\" + PATH`（会重复、会有尾分隔符、顺序还反了）。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 与其他语言对照 ──");
        var compare = new (string Topic, string Python, string CSharp)[]
        {
            ("拼接", "os.path.join / pathlib 的 /", "Path.Combine"),
            ("规范化", "os.path.abspath / resolve()", "Path.GetFullPath"),
            ("取文件名", "os.path.basename", "Path.GetFileName"),
            ("取扩展名", "os.path.splitext", "Path.GetExtension / ChangeExtension"),
            ("临时目录", "tempfile.gettempdir()", "Path.GetTempPath()"),
            ("特殊目录", "pathlib.Path.home()", "Environment.GetFolderPath"),
            ("环境变量", "os.environ / os.getenv", "Environment.GetEnvironmentVariable"),
            ("当前目录", "os.getcwd()", "Directory.GetCurrentDirectory()"),
        };
        ShowCaptured(sb, $"  {Pad("关注点", 10)}{Pad("Python", 28)}C#");
        foreach (var (topic, py, cs) in compare)
            ShowCaptured(sb, $"  {Pad(topic, 10)}{Pad(py, 28)}{cs}");
        ShowCaptured(sb);
        ShowCaptured(sb, "  C# 里没有 Python `pathlib.Path` 那样「路径即对象」的写法（.NET 6+ 有 FileInfo/DirectoryInfo，");
        ShowCaptured(sb, "  但它们是**文件系统实体**，不像 Path 对象可以脱离磁盘存在）。这是两种设计哲学的差异。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 10. 一句话总结 ──");
        ShowCaptured(sb, "  路径只用 Path.* 拼，绝不手写分隔符；接用户输入必须 GetFullPath + 前缀校验。");
        ShowCaptured(sb, "  「我这台机器能跑」是路径 bug 的典型发言——跨平台差异就藏在这些细节里。");
    }

    /// <summary>
        /// 判断 <paramref name="child"/> 是否在 <paramref name="root"/> 之下。
        /// 必须带尾分隔符比较，否则 /data/app 会误认为 /data/app-evil 在其下。
        /// </summary>
        internal static bool IsUnder(string child, string root)
        {
            var normalizedRoot = root.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                                 + Path.DirectorySeparatorChar;
            var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
            return child.StartsWith(normalizedRoot, comparison);
        }

    /// <summary>按显示宽度补空格（汉字占 2 宽）。</summary>
        internal static string Pad(string text, int width)
        {
            var display = text.Sum(c => c >= 0x2E80 ? 2 : 1);
            return text + new string(' ', Math.Max(0, width - display));
        }
}
