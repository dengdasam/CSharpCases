using System.Text;
using System.Text.RegularExpressions;

namespace CSharpCases.Viewer;

/// <summary>一道题的元信息。</summary>
public sealed record CaseEntry(
    string Number,
    string Title,
    string Category,
    string Folder,
    string CodePath,
    string ProgramPath)
{
    /// <summary>搜索用的匹配串（编号 + 标题 + 分类）。</summary>
    public bool Matches(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword)) return true;
        keyword = keyword.Trim();
        return Number.Contains(keyword, StringComparison.OrdinalIgnoreCase)
            || Title.Contains(keyword, StringComparison.OrdinalIgnoreCase)
            || Category.Contains(keyword, StringComparison.OrdinalIgnoreCase);
    }
}

/// <summary>
/// 题目目录：把 Samples/ 下的目录和移植大纲里的标题、分类拼到一起。
///
/// 标题和分类来自 <c>CSharp移植大纲.md</c>（那一份是人工维护的权威清单，
/// 200 行齐全）；Samples/ 只有 189 个目录（合并题和 WinForms 题不建目录）。
/// 两边对不上时以 Samples 为准，没标题就退回「第 NNN 题」。
/// </summary>
public static class CaseCatalog
{
    /// <summary>大纲里的五个专题 → 显示名。</summary>
    private static readonly (string Pattern, string Name)[] Sections =
    [
        ("原 100 题",              "一、原 100 题"),
        ("现代 C# 特性",           "二、现代 C# 特性"),
        ("算法与数据结构",         "三、算法与数据结构"),
        ("实用工具",               "四、实用工具"),
        (".NET 标准库专题",        "五、.NET 标准库专题"),
    ];

    public static string RepoRoot { get; private set; } = "";

    /// <summary>题目按分类分组，组内按编号升序。</summary>
    public static IReadOnlyList<(string Category, IReadOnlyList<CaseEntry> Items)> Load()
    {
        var root = FindRepoRoot();
        RepoRoot = root;

        var outline = FindOutline(root);
        var meta = outline is null
            ? new Dictionary<string, (string Title, string Category)>()
            : ReadOutline(outline);
        var samples = Path.Combine(root, "Samples");

        var entries = new List<CaseEntry>();
        foreach (var dir in Directory.EnumerateDirectories(samples))
        {
            var name = Path.GetFileName(dir);
            if (!name.StartsWith("Case", StringComparison.Ordinal)) continue;
            var num = name[4..];
            if (num.Length != 3 || !num.All(char.IsAsciiDigit)) continue;

            var (title, category) = meta.TryGetValue(num, out var m)
                ? m
                : ($"第 {num} 题", "未分类");

            entries.Add(new CaseEntry(
                num,
                title,
                category,
                dir,
                Path.Combine(dir, "Algorithms.cs"),
                Path.Combine(dir, "Program.cs")));
        }

        // 按大纲的五个专题排序，未分类垫底
        var order = Sections.Select((s, i) => (s.Name, Index: i))
                            .ToDictionary(x => x.Name, x => x.Index);

        return entries
            .GroupBy(e => e.Category)
            .OrderBy(g => order.TryGetValue(g.Key, out var i) ? i : 99)
            .Select(g => (g.Key, (IReadOnlyList<CaseEntry>)g.OrderBy(e => e.Number).ToList()))
            .ToList();
    }

    /// <summary>
    /// 从 CSharp移植大纲.md 读「编号 → (标题, 分类)」。
    ///
    /// 表格行形如 <c>| 001 | 数字组合 | 等价 | 三重 for + … | 完成 |</c>。
    /// 注意「按位或」那一题的要点里带竖线字符，所以不能简单按 | 切分——
    /// 用正则在行首取编号和标题两段就够了，后面不关心。
    /// </summary>
    private static Dictionary<string, (string Title, string Category)> ReadOutline(string path)
    {
        var result = new Dictionary<string, (string, string)>();
        if (!File.Exists(path)) return result;

        var currentCategory = "未分类";
        var line = new Regex(@"^\|\s*(\d{3})\s*\|\s*([^|]+?)\s*\|", RegexOptions.Compiled);

        foreach (var raw in File.ReadAllLines(path, Encoding.UTF8))
        {
            var heading = raw.TrimStart('#', ' ');
            if (raw.StartsWith("## ", StringComparison.Ordinal))
            {
                foreach (var (pattern, name) in Sections)
                {
                    if (heading.Contains(pattern, StringComparison.Ordinal))
                    {
                        currentCategory = name;
                        break;
                    }
                }
                continue;
            }

            if (currentCategory == "未分类") continue;   // 表头之前的说明文字，跳过
            var m = line.Match(raw);
            if (!m.Success) continue;

            var num = m.Groups[1].Value;
            var title = m.Groups[2].Value.Trim();
            // 标题里偶尔带反引号（如 `switch` 表达式），去掉更清爽
            title = title.Replace("`", "");
            result[num] = (title, currentCategory);
        }

        return result;
    }

    /// <summary>
    /// 定位仓库。
    ///
    /// 注意 Samples/ 和 CSharp移植大纲.md 不在同一层：大纲是仓库级的（和 Python 版
    /// 的那些资料放一起），Samples/ 在 CSharpCases/ 子目录里。所以分两步找：
    /// 先找含 Samples/ 的目录，再从那往上找大纲。
    ///
    /// 从 exe 位置起找，不依赖当前工作目录——双击 exe 时工作目录是随机的，
    /// 依赖它就等于碰运气。
    /// </summary>
    private static string FindRepoRoot()
    {
        foreach (var start in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
        {
            var dir = new DirectoryInfo(start);
            while (dir is not null)
            {
                if (Directory.Exists(Path.Combine(dir.FullName, "Samples")))
                    return dir.FullName;
                dir = dir.Parent;
            }
        }

        throw new InvalidOperationException(
            "找不到 Samples/ 目录。\n" +
            "请把查看器放在仓库内运行，或从仓库根目录启动。\n" +
            $"当前目录：{Directory.GetCurrentDirectory()}");
    }

    /// <summary>大纲文件在 Samples/ 的上级或更上层，找不到就返回 null（只是少个标题）。</summary>
    private static string? FindOutline(string samplesDir)
    {
        var dir = new DirectoryInfo(samplesDir);
        while (dir is not null)
        {
            var candidate = Path.Combine(dir.FullName, "CSharp移植大纲.md");
            if (File.Exists(candidate)) return candidate;
            dir = dir.Parent;
        }
        return null;
    }
}
