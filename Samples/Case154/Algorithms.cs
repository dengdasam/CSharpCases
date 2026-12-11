using System.Text;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 154 题 · 批量重命名
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case154;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case154
{
    public static void Run()
    {
        var sb = new StringBuilder();

        using var ws = TempWorkspace.Create("154");

        // 造一批样例文件
        var files = new[]
        {
            ("IMG_20230501_上海.jpg", "旅行"),
            ("IMG_20230502_杭州.JPG", "旅行"),
            ("notes.txt", "笔记"),
            ("Photo.PNG", "截图"),
            ("readme.md", "说明"),
        };
        foreach (var (name, _) in files) File.WriteAllText(ws.Path_(name), "");

        ShowCaptured(sb, "── 1. 起点：一批命名混乱的文件 ──");
        foreach (var path in Directory.EnumerateFiles(ws.Root).OrderBy(p => p, StringComparer.Ordinal))
            ShowCaptured(sb, $"  {Path.GetFileName(path)}");
        ShowCaptured(sb, "（全部创建在临时沙箱目录里，跑完自动删除，不碰你的真实文件）");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 第一步：只算映射，不动文件（预演） ──");
        var plan = BuildRenamePlan(ws.Root, "2023_", preserveExtension: true);
        foreach (var (from, to) in plan)
            ShowCaptured(sb, $"  {Path.GetFileName(from),-28} → {Path.GetFileName(to)}");
        var conflicts = FindConflicts(plan);
        ShowCaptured(sb, $"  冲突检查：{(conflicts.Count == 0 ? "无冲突，可以执行" : $"发现 {conflicts.Count} 个冲突")}");
        ShowCaptured(sb, "先把完整的「旧名→新名」表算出来再动手，是批量操作的铁律。");
        ShowCaptured(sb, "边遍历边改名最危险：改到一半时，目录内容已经和你遍历时不一样了。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 第二步：两阶段执行 ──");
        var log = TwoPhaseRename(plan);
        foreach (var line in log)
        ShowCaptured(sb, $"  {line}");
        ShowCaptured(sb, "为什么要两阶段？因为 a→b、b→c 这种链式改名，直接改会把 b 覆盖掉。");
        ShowCaptured(sb, "先全部挪到唯一临时名，再挪到最终名，就不存在「目标名被占」的问题。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 冲突场景实测：环形改名 a→b、b→a ──");
        var ringRoot = ws.Path_("ring");
        Directory.CreateDirectory(ringRoot);
        File.WriteAllText(Path.Combine(ringRoot, "a.txt"), "A 的内容");
        File.WriteAllText(Path.Combine(ringRoot, "b.txt"), "B 的内容");
        var ringPlan = new (string From, string To)[]
        {
            (Path.Combine(ringRoot, "a.txt"), Path.Combine(ringRoot, "b.txt")),
            (Path.Combine(ringRoot, "b.txt"), Path.Combine(ringRoot, "a.txt")),
        };
        ShowCaptured(sb, "  ①File.Move(a→b) 默认 overwrite:false —— 遇到已存在的目标会直接抛：");
        try
        {
            File.Move(ringPlan[0].From, ringPlan[0].To);
            ShowCaptured(sb, "    居然成功了？（不该发生）");
        }
        catch (IOException ex)
        {
            ShowCaptured(sb, $"    IOException：{ex.Message}");
            ShowCaptured(sb, "    ← 还好它抛了，内容没丢。但注意：这是「运气好」，异常路径下程序会停在这里，");
            ShowCaptured(sb, "      如果外层 catch 了继续往下跑，很可能接着做出更糟的事。");
        }
        foreach (var f in Directory.EnumerateFiles(ringRoot).OrderBy(p => p, StringComparer.Ordinal))
            ShowCaptured(sb, $"    当前目录：{Path.GetFileName(f)} = 「{File.ReadAllText(f)}」");

        ShowCaptured(sb);
        ShowCaptured(sb, "  ②有人为了「不报错」加了 overwrite:true —— 这才是真正的事故：");
        File.Move(ringPlan[0].From, ringPlan[0].To, overwrite: true);
        File.Move(ringPlan[1].From, ringPlan[1].To, overwrite: true);
        foreach (var f in Directory.EnumerateFiles(ringRoot).OrderBy(p => p, StringComparer.Ordinal))
            ShowCaptured(sb, $"    当前目录：{Path.GetFileName(f)} = 「{File.ReadAllText(f)}」");
        ShowCaptured(sb, "    表面看两个文件都还在——但 B 的内容彻底没了：");
        ShowCaptured(sb, "    第一步 a→b 覆盖掉 b 里的 B（A 占了 b 的位置），第二步 b→a 又把这份 A 搬回去盖掉 a。");
        ShowCaptured(sb, "    转一圈的结果：两个文件都叫 A，B 永久消失。");
        ShowCaptured(sb, "    没有异常、没有提示、没有日志——最坏的一类故障：静默数据丢失。");
        ShowCaptured(sb, "    这就是为什么必须用两阶段：中间名让「目标」永远不会是「还没搬走的源」。");

        ShowCaptured(sb);
        ShowCaptured(sb, "  ③两阶段改名（重置场景后）：");
        File.WriteAllText(Path.Combine(ringRoot, "a.txt"), "A 的内容");
        File.WriteAllText(Path.Combine(ringRoot, "b.txt"), "B 的内容");
        var ringLog = TwoPhaseRename(ringPlan);
        foreach (var line in ringLog)
        ShowCaptured(sb, $"    {line}");
        foreach (var f in Directory.EnumerateFiles(ringRoot).OrderBy(p => p, StringComparer.Ordinal))
            ShowCaptured(sb, $"    当前目录：{Path.GetFileName(f)} = 「{File.ReadAllText(f)}」");
        ShowCaptured(sb, "    内容完整交换，一个都没丢。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 冲突检测：三种冲突 ──");
        var dirtyPlan = new (string From, string To)[]
        {
            (ws.Path_("x/1.txt"), ws.Path_("x/2.txt")),
            (ws.Path_("x/3.txt"), ws.Path_("x/2.txt")),   // 两个源抢同一个目标
        };
        Directory.CreateDirectory(ws.Path_("x"));
        File.WriteAllText(dirtyPlan[0].From, "");
        File.WriteAllText(dirtyPlan[1].From, "");
        var dirty = FindConflicts(dirtyPlan);
        ShowCaptured(sb, $"  目标名重复：{string.Join("、", dirty.DuplicateTargets.Select(static p => Path.GetFileName(p.To)))} ← 两个源文件想叫同一个名字");
        ShowCaptured(sb);
        var occupied = new (string From, string To)[]
        {
            (ws.Path_("y/src.txt"), ws.Path_("y/exists.txt")),
        };
        Directory.CreateDirectory(ws.Path_("y"));
        File.WriteAllText(occupied[0].From, "");
        File.WriteAllText(occupied[0].To, "已存在的文件");
        var occ = FindConflicts(occupied);
        ShowCaptured(sb, $"  目标已存在：{string.Join("、", occ.ExistingTargets.Select(static p => Path.GetFileName(p.To)))} ← 会覆盖别人");
        ShowCaptured(sb);
        var noChange = new[] { (ws.Path_("z/same.txt"), ws.Path_("z/same.txt")) };
        Directory.CreateDirectory(ws.Path_("z"));
        File.WriteAllText(noChange[0].Item1, "");
        var nc = FindConflicts(noChange);
        ShowCaptured(sb, $"  名为「不变」实则改名：{nc.NoOpCount} 个（源=目标，应该跳过而不是当冲突）");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 三个平台坑 ──");
        ShowCaptured(sb, "  Windows 不区分大小写：readme.md → README.md 会被判为「同一路径」，File.Move 抛「文件已存在」");
        ShowCaptured(sb, "                      —— 此时文件根本没挪，必须走临时名中转，或用 File.Move(src, dst, overwrite: true)");
        ShowCaptured(sb, "  Linux   区分大小写：同样的操作是合法的，代码在 Windows 测通不代表 Linux 也对");
        ShowCaptured(sb, "  macOS   默认不区分但保留：更麻烦，File.Move 有时成功有时失败");
        ShowCaptured(sb);
        var caseRoot = ws.Path_("case");
        Directory.CreateDirectory(caseRoot);
        var lower = Path.Combine(caseRoot, "readme.md");
        File.WriteAllText(lower, "");
        var upper = Path.Combine(caseRoot, "README.md");
        ShowCaptured(sb, $"  实测：把 readme.md 改成 README.md");
        try
        {
            File.Move(lower, upper);
            ShowCaptured(sb, $"    直接 Move：成功 —— 说明本机文件系统**区分大小写**（Linux / 或 Windows 开了 per-directory case sensitivity）");
            ShowCaptured(sb, "    在普通 Windows 卷上这一步会抛 IOException，代码不能假定它一定成功");
            ShowCaptured(sb, $"    当前目录：{string.Join("、", Directory.EnumerateFiles(caseRoot).Select(Path.GetFileName))}");
        }
        catch (IOException ex)
        {
            ShowCaptured(sb, $"    直接 Move：抛 IOException —— {ex.Message}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 一句话总结 ──");
        ShowCaptured(sb, "  批量文件操作 = 先算全表 → 查冲突 → 两阶段执行 → 出错回滚。");
        ShowCaptured(sb, "  少任何一步，都会在某个用户的机器上制造一次数据丢失事故。");
        ShowCaptured(sb, "  另外：改名前记日志、改名后打校验，是运维能捞回数据的唯二依据。");
    }

    /// <summary>冲突检查结果。三个桶分开列，便于分别处理。</summary>
        internal sealed record ConflictReport(
            IReadOnlyList<(string From, string To)> DuplicateTargets,
            IReadOnlyList<(string From, string To)> ExistingTargets,
            int NoOpCount)
        {
            public int Count => DuplicateTargets.Count + ExistingTargets.Count;
        }

    /// <summary>
        /// 只计算映射，不碰磁盘。目录里的文件按名字排序，再加统一前缀。
        /// </summary>
        internal static List<(string From, string To)> BuildRenamePlan(
            string directory, string prefix, bool preserveExtension)
        {
            var plan = new List<(string, string)>();
            var files = Directory.EnumerateFiles(directory)
                                 .OrderBy(p => p, StringComparer.Ordinal)
                                 .ToList();

            for (var i = 0; i < files.Count; i++)
            {
                var src = files[i];
                var ext = Path.GetExtension(src);
                var newName = preserveExtension
                    ? $"{prefix}{i + 1:D3}{ext}"
                    : $"{prefix}{i + 1:D3}";
                plan.Add((src, Path.Combine(directory, newName)));
            }
            return plan;
        }

    /// <summary>
        /// 三个维度的冲突检查：
        /// ① 两个源指向同一目标（会互相覆盖）；② 目标已存在且不是本批源文件（会覆盖无关文件）；
        /// ③ 源 == 目标（假改名，跳过即可不算冲突）。
        /// </summary>
        internal static ConflictReport FindConflicts(IReadOnlyList<(string From, string To)> plan)
        {
            var sourceSet = new HashSet<string>(plan.Select(p => Path.GetFullPath(p.From)), StringComparer.OrdinalIgnoreCase);

            var duplicates = plan.GroupBy(p => Path.GetFullPath(p.To), StringComparer.OrdinalIgnoreCase)
                                 .Where(g => g.Count() > 1)
                                 .SelectMany(g => g)
                                 .ToList();

            var duplicateTargetSet = new HashSet<string>(duplicates.Select(p => Path.GetFullPath(p.To)), StringComparer.OrdinalIgnoreCase);

            var existing = plan.Where(p =>
            {
                var target = Path.GetFullPath(p.To);
                // 目标存在、且它不在本批的源文件里（不是「自己人腾位置」）、也不算重复目标
                return File.Exists(p.To)
                       && !sourceSet.Contains(target)
                       && !duplicateTargetSet.Contains(target);
            }).ToList();

            var noop = plan.Count(p =>
                string.Equals(Path.GetFullPath(p.From), Path.GetFullPath(p.To), StringComparison.OrdinalIgnoreCase));

            return new ConflictReport(duplicates, existing, noop);
        }

    /// <summary>
        /// 两阶段改名：先把所有源改成唯一临时名，再改成目标名。
        /// 这样链式/环形依赖都不会互相覆盖，且中途失败时临时名仍指向原内容。
        /// </summary>
        internal static List<string> TwoPhaseRename(IReadOnlyList<(string From, string To)> plan)
        {
            var log = new List<string>();

            // 阶段一：源 → 临时名
            var staged = new List<(string Temp, string To)>();
            foreach (var (from, to) in plan)
            {
                var dir = Path.GetDirectoryName(from) ?? ".";
                var temp = Path.Combine(dir, $".rename_tmp_{Guid.NewGuid():N}");
                File.Move(from, temp);
                staged.Add((temp, to));
            }
            log.Add($"阶段一完成：{staged.Count} 个文件挪到临时名（原内容安全保留）");

            // 阶段二：临时名 → 目标名
            foreach (var (temp, to) in staged)
            {
                File.Move(temp, to);
                log.Add($"  {Path.GetFileName(to)}");
            }
            log.Add($"阶段二完成：{staged.Count} 个文件落到最终名字");
            return log;
        }
}
