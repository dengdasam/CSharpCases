using System.Text;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 167 题 · 版本号比较
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case167;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case167
{
    public static void Run()
    {
        var sb = new StringBuilder();

        ShowCaptured(sb, "── 1. 第一个坑：字符串比较 vs 数字比较 ──");
        var a = "1.10.0";
        var b = "1.9.0";
        ShowCaptured(sb, $"  \"{a}\".CompareTo(\"{b}\") = {string.CompareOrdinal(a, b),-3} ← 字典序认为 1.10 < 1.9（因为 '1' < '9'）");
        ShowCaptured(sb, $"  SemVer.Compare(\"{a}\", \"{b}\") = {SemVer.Compare(a, b),-3} ← 数字比较认为 1.10 > 1.9（10 > 9）");
        ShowCaptured(sb, "  任何「排序后的版本列表」如果是字典序排的，一定会在 1.9 / 1.10 这里错位。");
        ShowCaptured(sb, "  软件包仓库按字符串排序，是无数「为啥新版本没发出去」事故的根源。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. System.Version 能干什么、不能干什么 ──");
        var v1 = new Version("1.10.0");
        var v2 = new Version("1.9.0");
        ShowCaptured(sb, $"  new Version(\"1.10.0\") vs new Version(\"1.9.0\") → CompareTo = {v1.CompareTo(v2)}（正确）");
        ShowCaptured(sb, $"  Version 支持 2~4 段：{new Version("1.0").ToString()}、{new Version("1.0.0").ToString()}、{new Version("1.0.0.0").ToString()}");
        ShowCaptured(sb, $"  未指定的段显示为 -1：new Version(\"1.0\").Minor={new Version("1.0").Minor}，Build={new Version("1.0").Build}");
        ShowCaptured(sb);
        try
        {
            _ = new Version("1.0.0.0.0");
            ShowCaptured(sb, "  5 段版本居然通过了？（不该发生）");
        }
        catch (Exception ex) when (ex is ArgumentException or FormatException)
        {
            ShowCaptured(sb, $"  new Version(\"1.0.0.0.0\") → {ex.GetType().Name}（只支持 2~4 段）");
        }
        try
        {
            _ = new Version("1.0.0-beta");
            ShowCaptured(sb, "  预发布标签居然通过了？（不该发生）");
        }
        catch (Exception ex) when (ex is ArgumentException or FormatException)
        {
            ShowCaptured(sb, $"  new Version(\"1.0.0-beta\") → {ex.GetType().Name}：{Trim(ex.Message)}");
            ShowCaptured(sb, "  ★ 这是 System.Version 最致命的局限：**它不认识 SemVer 的预发布标签和构建元数据**。");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 位数不等怎么比 ──");
        var pairs = new (string Left, string Right)[]
        {
            ("1.2", "1.2.0"),
            ("1.2", "1.2.0.0"),
            ("1.0", "1"),
            ("2", "1.9.9.9"),
        };
        ShowCaptured(sb, $"    {"左",-10}{"右",-12}{"System.Version",-16}{"本实现（补零）"}");
        foreach (var (left, right) in pairs)
        {
            string versionResult;
            try
            {
                var cmp = new Version(left).CompareTo(new Version(right));
                versionResult = cmp switch { < 0 => "左 < 右", 0 => "相等", _ => "左 > 右" };
            }
            catch (Exception ex) when (ex is ArgumentException or FormatException)
            {
                versionResult = "抛异常";
            }
            var myCmp = SemVer.Compare(left, right);
            var myResult = myCmp switch { < 0 => "左 < 右", 0 => "相等", _ => "左 > 右" };
            ShowCaptured(sb, $"    {left,-10}{right,-12}{versionResult,-16}{myResult}");
        }
        ShowCaptured(sb);
        ShowCaptured(sb, "  System.Version 把缺的段当作 -1，所以 `1.2` < `1.2.0`（Build: -1 vs 0）——**语义上很反直觉**。");
        ShowCaptured(sb, "  本实现选择「缺的段补 0」，于是三者相等。选哪种取决于业务：");
        ShowCaptured(sb, "    · 语义化版本（SemVer）要求必须写全三段，`1.2` 本身就不合法；");
        ShowCaptured(sb, "    · 但用户/运维常写 `1.2`，宽容处理为 `1.2.0` 更实用。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. SemVer 完整规则 ──");
        ShowCaptured(sb, "  格式：MAJOR.MINOR.PATCH[-PRERELEASE][+BUILDMETADATA]");
        ShowCaptured(sb, "    例：1.2.3-beta.2+20240315.sha.abc123");
        ShowCaptured(sb);
        var rules = new (string Part, string Meaning, string Example)[]
        {
            ("MAJOR", "不兼容的 API 变更", "1.0.0 → 2.0.0"),
            ("MINOR", "向后兼容地新增功能", "1.2.0 → 1.3.0"),
            ("PATCH", "向后兼容地修 bug", "1.2.3 → 1.2.4"),
            ("PRERELEASE", "预发布标识，比正式版**小**", "1.0.0-alpha < 1.0.0"),
            ("BUILDMETADATA", "构建元数据，**不参与比较**", "1.0.0+abc 与 1.0.0+def 视为相同"),
        };
        ShowCaptured(sb, $"    {Pad("部分", 16)}{Pad("含义", 30)}例子");
        foreach (var (part, meaning, example) in rules)
            ShowCaptured(sb, $"    {Pad(part, 16)}{Pad(meaning, 30)}{example}");
        ShowCaptured(sb);
        ShowCaptured(sb, "  ★ 最后一行最容易错：`1.0.0+build1` 和 `1.0.0+build2` 在 SemVer 里是**完全相等**的。");
        ShowCaptured(sb, "    构建号只是元信息，表示「同一份代码在某次 CI 里编出来的」，不影响版本先后。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 预发布标签的排序规则 ──");
        ShowCaptured(sb, "  规则：① 有预发布标签的 < 没有的（1.0.0-rc < 1.0.0）");
        ShowCaptured(sb, "        ② 按点分段逐个比，数字段按数值、字符串段按字典序");
        ShowCaptured(sb, "        ③ 数字段 < 字符串段（1.0.0-1 < 1.0.0-alpha）");
        ShowCaptured(sb, "        ④ 段数少的 < 段数多的（1.0.0-alpha < 1.0.0-alpha.1）");
        ShowCaptured(sb);
        var chain = new[]
        {
            "1.0.0-alpha", "1.0.0-alpha.1", "1.0.0-alpha.beta", "1.0.0-beta",
            "1.0.0-beta.2", "1.0.0-beta.11", "1.0.0-rc.1", "1.0.0",
        };
        ShowCaptured(sb, "  SemVer 官方文档给出的完整升序链（本实现逐对验证）：");
        var allOk = true;
        for (var i = 0; i < chain.Length; i++)
        {
            var ok = i == 0 || SemVer.Compare(chain[i - 1], chain[i]) < 0;
            if (!ok) allOk = false;
            var mark = i == 0 ? "  " : (ok ? "↑ " : "✘ ");
            ShowCaptured(sb, $"    {mark}{chain[i]}");
        }
        ShowCaptured(sb, $"  全部验证通过：{allOk}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 实测排序：乱序版本列表 ──");
        var versions = new[]
        {
            "2.0.0", "1.10.0", "1.9.0", "1.9.1", "1.0.0-rc.1", "1.0.0",
            "1.0.0-alpha", "1.0.0-beta.11", "1.0.0-beta.2", "0.9.99", "1.0.0+build99",
        };
        ShowCaptured(sb, $"  输入：{string.Join("  ", versions)}");
        ShowCaptured(sb);
        // 注意：SemVer 认为 1.0.0 与 1.0.0+build99 相等，OrderBy 是稳定排序，
        // 所以它们会保持输入顺序 —— 「相等但字符串不同」的项靠稳定排序决定先后。
        var sorted = versions.OrderBy(v => v, Comparer<string>.Create(SemVer.Compare)).ToList();
        ShowCaptured(sb, $"  ★ 注意 1.0.0 与 1.0.0+build99 在 SemVer 下相等（构建元数据不参与比较），");
        ShowCaptured(sb, $"    排序后它们相邻且保持输入顺序，这是稳定排序的效果，不是比较器的结果。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  按字典序排（错的）：");
        foreach (var v in versions.OrderBy(v => v, StringComparer.Ordinal))
            ShowCaptured(sb, $"    {v}");
        ShowCaptured(sb);
        ShowCaptured(sb, "  按 SemVer 排（对的）：");
        foreach (var v in sorted)
            ShowCaptured(sb, $"    {v}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 判定「是否需要升级」 ──");
        ShowCaptured(sb, "  版本差异分三级，运维策略完全不同：");
        var diffs = new (string From, string To, string Label)[]
        {
            ("1.2.3", "1.2.4", "PATCH"),
            ("1.2.3", "1.3.0", "MINOR"),
            ("1.2.3", "2.0.0", "MAJOR"),
        };
        ShowCaptured(sb, $"    {"升级",-20}{"类型",-10}风险与建议");
        foreach (var (from, to, label) in diffs)
        {
            var kind = SemVer.ClassifyChange(from, to);
            var advice = kind switch
            {
                SemVer.ChangeKind.Patch => "自动升级无风险，CI 里可以直接 merge",
                SemVer.ChangeKind.Minor => "可自动升级，但要看 release notes 确认没有行为变更",
                SemVer.ChangeKind.Major => "**必须人工评估**，可能有不兼容 API 变更",
                SemVer.ChangeKind.Prerelease => "预发布，不能上生产",
                _ => "降级或未知，需人工介入",
            };
            ShowCaptured(sb, $"    {from + " → " + to,-20}{label,-10}{advice}");
        }
        ShowCaptured(sb);
        ShowCaptured(sb, "  `^1.2.3`（npm 风格）含义是「允许 1.x.x 内升级，即 MINOR/PATCH」；");
        ShowCaptured(sb, "  `~1.2.3` 是「只允许 1.2.x，即 PATCH」。这就是「版本范围」的语义基础。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 实际踩过的四个坑 ──");
        var pitfalls = new (string Case, string Detail)[]
        {
            ("1.0.0-rc.10 vs 1.0.0-rc.9", "字符串比会认为 rc.10 < rc.9，必须拆段做数字比较"),
            ("1.0.0+build 与 1.0.0+build2", "SemVer 认为相等；但 Docker 镜像 tag 不同 → 拉取到的可能是两份不同产物"),
            ("少写一段：1.2", "SemVer 不合法，但 Windows 文件版本常见；跨系统比较时容易判不等"),
            ("前导零：1.02.3", "SemVer 明确禁止前导零，但要宽容解析，否则用户输入就报错"),
        };
        ShowCaptured(sb, $"    {Pad("坑", 28)}说明");
        foreach (var (c, detail) in pitfalls)
            ShowCaptured(sb, $"    {Pad(c, 28)}{detail}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 何时该用哪个方案 ──");
        var choices = new (string Scenario, string Choice)[]
        {
            ("程序集版本 / 文件版本", "System.Version —— 它天生就是给这个用的，4 段数字"),
            ("NuGet / npm 包版本", "SemVer 语义 + Semver 库（NuGet 包名 Semver）"),
            ("产品对外版本号", "SemVer，但对外常只显示 MAJOR.MINOR"),
            ("内部构建号", "别塞进版本号，用单独的 build number 字段"),
        };
        ShowCaptured(sb, $"    {Pad("场景", 26)}选择");
        foreach (var (scenario, choice) in choices)
            ShowCaptured(sb, $"    {Pad(scenario, 26)}{choice}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 10. 一句话总结 ──");
        ShowCaptured(sb, "  版本号是**结构化数据**，不是字符串。用字符串比大小，1.10 就永远小于 1.9。");
        ShowCaptured(sb, "  预发布标签决定「能不能上生产」，构建元数据决定「是不是同一份产物」——两件事别混。");
    }

    private static string Trim(string message) =>
            message.Length > 60 ? message[..60] + "…" : message;

    /// <summary>按显示宽度补空格（汉字占 2 宽）。</summary>
    internal static string Pad(string text, int width)
    {
        var display = text.Sum(c => c >= 0x2E80 ? 2 : 1);
        return text + new string(' ', Math.Max(0, width - display));
    }

    /// <summary>
        /// 手写 SemVer 2.0.0 比较器。缺的段补 0，容忍前导零与位数不等。
        /// </summary>
        internal static class SemVer
        {
            internal enum ChangeKind { Same, Patch, Minor, Major, Prerelease, Downgrade, Unknown }

            internal sealed record Parsed(
                int Major, int Minor, int Patch,
                string[] Prerelease,
                string Build);

            public static int Compare(string left, string right)
            {
                var a = Parse(left);
                var b = Parse(right);

                var cmp = a.Major.CompareTo(b.Major);
                if (cmp != 0) return Math.Sign(cmp);
                cmp = a.Minor.CompareTo(b.Minor);
                if (cmp != 0) return Math.Sign(cmp);
                cmp = a.Patch.CompareTo(b.Patch);
                if (cmp != 0) return Math.Sign(cmp);

                // 核心：没有预发布标签的版本更大（1.0.0 > 1.0.0-rc.1）
                var aPre = a.Prerelease.Length == 0;
                var bPre = b.Prerelease.Length == 0;
                if (aPre && bPre) return 0;                    // 构建元数据不参与比较
                if (aPre) return 1;
                if (bPre) return -1;

                return ComparePrerelease(a.Prerelease, b.Prerelease);
            }

            private static int ComparePrerelease(string[] left, string[] right)
            {
                var length = Math.Min(left.Length, right.Length);
                for (var i = 0; i < length; i++)
                {
                    var cmp = CompareIdentifier(left[i], right[i]);
                    if (cmp != 0) return cmp;
                }
                // 段数少的更小：alpha < alpha.1
                return left.Length.CompareTo(right.Length);
            }

            private static int CompareIdentifier(string left, string right)
            {
                var leftIsNum = left.All(char.IsDigit);
                var rightIsNum = right.All(char.IsDigit);

                if (leftIsNum && rightIsNum)
                {
                    // 数字段按数值比较（处理前导零和超长数字：用 BigInteger 太重，比长度再比字典序）
                    var l = left.TrimStart('0');
                    var r = right.TrimStart('0');
                    l = l.Length == 0 ? "0" : l;
                    r = r.Length == 0 ? "0" : r;
                    if (l.Length != r.Length) return l.Length.CompareTo(r.Length);
                    return Math.Sign(string.CompareOrdinal(l, r));
                }

                // 数字段 < 字符串段
                if (leftIsNum) return -1;
                if (rightIsNum) return 1;

                return Math.Sign(string.CompareOrdinal(left, right));
            }

            /// <summary>拆出主版本三段、预发布段数组、构建元数据。</summary>
            internal static Parsed Parse(string version)
            {
                var build = "";
                var core = version;

                var plus = core.IndexOf('+');
                if (plus >= 0)
                {
                    build = core[(plus + 1)..];
                    core = core[..plus];
                }

                var prerelease = Array.Empty<string>();
                var dash = core.IndexOf('-');
                if (dash >= 0)
                {
                    prerelease = core[(dash + 1)..].Split('.', StringSplitOptions.RemoveEmptyEntries);
                    core = core[..dash];
                }

                var numbers = core.Split('.');
                int Part(int index)
                {
                    if (index >= numbers.Length) return 0;              // 缺段补 0
                    var text = numbers[index].TrimStart('0');            // 容忍前导零
                    if (text.Length == 0) return 0;
                    return int.TryParse(text, out var value) ? value : 0;
                }

                return new Parsed(Part(0), Part(1), Part(2), prerelease, build);
            }

            /// <summary>判断两个版本之间是哪种级别的变更。</summary>
            public static ChangeKind ClassifyChange(string from, string to)
            {
                var cmp = Compare(from, to);
                if (cmp == 0) return ChangeKind.Same;
                if (cmp > 0) return ChangeKind.Downgrade;

                var a = Parse(from);
                var b = Parse(to);

                if (b.Major != a.Major) return ChangeKind.Major;
                if (b.Minor != a.Minor) return ChangeKind.Minor;
                if (b.Patch != a.Patch) return ChangeKind.Patch;
                // 主版本相同但 from 有预发布、to 没有 → 正式发布
                if (a.Prerelease.Length > 0 && b.Prerelease.Length == 0) return ChangeKind.Patch;
                return ChangeKind.Prerelease;
            }
        }
}
