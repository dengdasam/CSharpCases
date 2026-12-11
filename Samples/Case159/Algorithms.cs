using System.Text;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 159 题 · 命令行参数
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case159;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case159
{
    public static void Run()
    {
        var sb = new StringBuilder();

        ShowCaptured(sb, "── 1. 入口已经替你切好了 ──");
        ShowCaptured(sb, "  static void Main(string[] args)  ← 这就是全部，没有 sys.argv[0] 的程序名");
        ShowCaptured(sb, "  `dotnet run -- build --config Release -v` 传进来的 args 是：");
        ShowCaptured(sb, "    [\"build\", \"--config\", \"Release\", \"-v\"]");
        ShowCaptured(sb, "  `--` 之后的 `dotnet run` 参数不会被 dotnet 吞掉，这是 dotnet CLI 的约定。");
        ShowCaptured(sb, "  含空格的值由 shell 处理引号：`--msg \"hello world\"` → 数组里是一个元素。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 手写解析：定规矩 ──");
        ShowCaptured(sb, "  本题采用的规矩（看清每一条都是决策）：");
        var rules = new[]
        {
            ("长选项", "--name value 或 --name=value 都支持"),
            ("短选项", "-v 布尔；-o file 取值（单个字母）"),
            ("布尔选项", "出现即 true，不接受值；不支持 --verbose=false"),
            ("重复键", "后出现的覆盖先出现的（不做数组累积）"),
            ("未知选项", "抛 UsageException，由调用方决定打印帮助还是退出码 2"),
            ("位置参数", "不以 - 开头的 token，按出现顺序收集"),
            ("值以 - 开头", "允许（`--msg -hello` → \"-hello\"）；但 `--x --y` 这种会被判为缺值"),
            ("单独一个 -", "当作位置参数（约定：表示 stdin）"),
            ("--", "其后全部视为位置参数，不再解析"),
        };
        ShowCaptured(sb, $"    {Pad("规则", 14)}决策");
        foreach (var (topic, decision) in rules)
            ShowCaptured(sb, $"    {Pad(topic, 14)}{decision}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 实测：一条典型命令行 ──");
        var argv = new[] { "build", "--config", "Release", "-v", "--output=./dist", "--tag", "prod", "--tag", "hotfix", "src", "tests" };
        ShowCaptured(sb, $"  输入：{string.Join(" ", argv)}");
        var parsed = ArgParser.Parse(argv, new ArgSpec
        {
            BoolFlags = ["verbose", "v", "dry-run"],
            ValueOptions = ["config", "output", "o", "tag"],
        });
        ShowCaptured(sb, $"  位置参数：{string.Join("、", parsed.Positionals)}");
        foreach (var (key, value) in parsed.Options)
            ShowCaptured(sb, $"    --{key} = {value}");
        ShowCaptured(sb, "  注意 `--tag` 出现两次，只有后一个生效（prod 被 hotfix 覆盖）——这是规矩里明说的。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 边界一：缺值 ──");
        ExpectFailure(sb, ["build", "--config"], ["config"], "选项在末尾且没有值（config 已注册为取值选项）");
        ExpectFailure(sb, ["build", "--config", "--verbose"], ["config"], "下一个 token 是另一个**已注册**的选项");
        ExpectFailure(sb, ["build", "--config", "--some-long"], ["config"], "下一个 token 是形如 --字母开头的长选项（哪怕没注册）");
        ExpectFailure(sb, ["build", "--nope", "x"], ["config"], "拼错的选项名");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 边界二：未知选项 ──");
        ShowCaptured(sb, "  建议：未知选项**必须报错**，不要静默忽略。");
        ShowCaptured(sb, "  静默忽略的后果：用户以为 `--dry-run` 生效了，结果真跑了删除。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 边界三：值以 - 开头 ──");
        var dashValue = ArgParser.Parse(["--msg", "-hello"], new ArgSpec { ValueOptions = ["msg"] });
        ShowCaptured(sb, $"  [--msg -hello] → msg = \"{dashValue.Options["msg"]}\"");
        ShowCaptured(sb, "  代价是 `--config --verbose`（本想给 config 赋值、结果漏了值）也会被当成「config 的值是 --verbose」。");
        ShowCaptured(sb, "  本实现额外拦了一道：下一个 token 若是 `--字母开头` 的长选项形态，直接判缺值。");
        ShowCaptured(sb, "  但 `-hello` 只有一个横线，不像任何注册过的选项，于是放行——这就是规矩要写清楚的原因。");
        ShowCaptured(sb, "  想要更严：一律要求 `--msg=-hello` 形式，遇 `-` 开头直接报错。没有对错，只有「文档里写清楚」。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 边界四：-- 终止解析 ──");
        var afterDash = ArgParser.Parse(["run", "--", "--not-an-option", "-x"], new ArgSpec { BoolFlags = ["x"] });
        ShowCaptured(sb, $"  [run -- --not-an-option -x] → 位置参数 {string.Join("、", afterDash.Positionals)}，选项数 {afterDash.Options.Count}");
        ShowCaptured(sb, "  典型用途：把参数透传给子命令，`git log -- --author` 里的文件名就叫 `--author`。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 综合演练：解析一个真实 CLI ──");
        var realArgv = new[]
        {
            "--input", "data.csv", "--output", "out.json", "--batch=1000",
            "--verbose", "--dry-run", "input2.csv",
        };
        ShowCaptured(sb, $"  输入：{string.Join(" ", realArgv)}");
        var real = ArgParser.Parse(realArgv, new ArgSpec
        {
            BoolFlags = ["verbose", "dry-run", "force"],
            ValueOptions = ["input", "output", "batch", "format"],
            Defaults = new Dictionary<string, string> { ["format"] = "json", ["batch"] = "500" },
        });
        ShowCaptured(sb, "  解析结果：");
        ShowCaptured(sb, $"    input   = {real.Get("input")}");
        ShowCaptured(sb, $"    output  = {real.Get("output")}");
        ShowCaptured(sb, $"    batch   = {real.Get("batch")}  ← 命令行传了 --batch=1000，覆盖默认值 500");
        ShowCaptured(sb, $"    format  = {real.Get("format")}  ← 命令行没传，用默认值");
        ShowCaptured(sb, $"    verbose = {real.HasFlag("verbose")}");
        ShowCaptured(sb, $"    dry-run = {real.HasFlag("dry-run")}");
        ShowCaptured(sb, $"    force   = {real.HasFlag("force")}");
        ShowCaptured(sb, $"    位置参数 = [{string.Join(", ", real.Positionals)}]");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 帮助信息：手写的代价 ──");
        ShowCaptured(sb, "  自动生成的帮助（System.CommandLine / argparse 同款）：");
        ShowCaptured(sb, "    Usage: mytool [options] <files>");
        ShowCaptured(sb, "    Options:");
        ShowCaptured(sb, "      -i, --input <file>   输入文件");
        ShowCaptured(sb, "      -o, --output <file>  输出文件 (default: out.json)");
        ShowCaptured(sb, "          --batch <n>      批大小 (default: 500)");
        ShowCaptured(sb, "          --verbose        详细输出");
        ShowCaptured(sb, "  手写解析器的最大问题：这份帮助文本要自己维护，且选项改名后容易忘记同步。");
        ShowCaptured(sb, "  这就是为什么选项超过 5 个就该换库——帮助、校验、补全、子命令全是免费送的。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 10. 三个库的取舍 ──");
        var libs = new (string Name, string Pro, string Con)[]
        {
            ("手写", "零依赖，规则完全可控", "帮助/校验/补全全要自己写，超过 5 个选项就是负债"),
            ("System.CommandLine", "微软官方，源生成支持，支持子命令/补全/中间件", "API 较啰嗦，版本仍在演进（长期标注 preview）"),
            ("CommandLineParser", "老牌，特性标注式，上手快", "不支持子命令嵌套，维护活跃度一般"),
            ("Spectre.Console.Cli", "类型安全 + 漂亮的彩色帮助/表格", "绑定了 Spectre.Console 的渲染，偏重"),
        };
        ShowCaptured(sb, $"    {Pad("库", 22)}{Pad("优点", 46)}缺点");
        foreach (var (name, pro, con) in libs)
            ShowCaptured(sb, $"    {Pad(name, 22)}{Pad(pro, 46)}{con}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 11. 退出码约定（别自己发明）──");
        var codes = new (string Code, string Meaning)[]
        {
            ("0", "成功"),
            ("1", "未捕获的运行时错误"),
            ("2", "命令行用法错误（参数缺失/非法）"),
            ("126", "文件存在但不可执行（类 Unix）"),
            ("127", "命令未找到（类 Unix）"),
            ("130", "被 Ctrl+C 中断（SIGINT）"),
        };
        ShowCaptured(sb, $"    {Pad("退出码", 8)}含义");
        foreach (var (code, meaning) in codes)
            ShowCaptured(sb, $"    {Pad(code, 8)}{meaning}");
        ShowCaptured(sb, "  脚本和 CI 靠退出码判断成败——用 0/1/2 三分法覆盖 95% 场景。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 12. 一句话总结 ──");
        ShowCaptured(sb, "  参数解析的难点从来不是「切字符串」，而是**边界规则**和**帮助文本**的维护成本。");
        ShowCaptured(sb, "  规则要想清楚、要写进文档；选项一多就换库，别把时间花在重新发明 argparse 上。");
    }

    /// <summary>执行一次预期失败的解析，把异常信息打出来——比藏着不演示有用得多。</summary>
        private static void ExpectFailure(StringBuilder sb, string[] argv, string[] valueOptions, string scenario)
        {
            sb.AppendLine($"  场景：{scenario}");
            sb.AppendLine($"  输入：[{string.Join(" ", argv)}]");
            try
            {
                _ = ArgParser.Parse(argv, new ArgSpec { ValueOptions = valueOptions, BoolFlags = ["verbose"] });
                sb.AppendLine("    没有报错 ← 说明边界没处理，这是 bug");
            }
            catch (UsageException ex)
            {
                sb.AppendLine($"    UsageException：{ex.Message}");
                sb.AppendLine($"    退出码应当是 2");
            }
            sb.AppendLine();
        }

    /// <summary>按显示宽度补空格（汉字占 2 宽）。</summary>
        internal static string Pad(string text, int width)
        {
            var display = text.Sum(c => c >= 0x2E80 ? 2 : 1);
            return text + new string(' ', Math.Max(0, width - display));
        }

    /// <summary>用法错误：命令行参数不合法。</summary>
        internal sealed class UsageException(string message) : Exception(message);

    /// <summary>解析规则声明。把「哪些是开关、哪些要值、默认值是什么」显式写出来。</summary>
    internal sealed class ArgSpec
    {
        /// <summary>布尔开关，出现即 true。</summary>
        public string[] BoolFlags { get; init; } = [];

        /// <summary>需要取值的选项。</summary>
        public string[] ValueOptions { get; init; } = [];

        /// <summary>默认值（键名用长名）。</summary>
        public Dictionary<string, string> Defaults { get; init; } = [];
    }

    /// <summary>解析结果。</summary>
        internal sealed record ParsedArgs(
            IReadOnlyDictionary<string, string> Options,
            IReadOnlyList<string> Positionals,
            IReadOnlySet<string> Flags)
        {
            public string Get(string key) => Options.TryGetValue(key, out var v) ? v : "(未设置)";
            public bool HasFlag(string flag) => Flags.Contains(flag);
        }

    /// <summary>
        /// 手写解析器。约 50 行，覆盖 --key value / --key=value / -k / -k value / -- 终止五条规则。
        /// </summary>
        internal static class ArgParser
        {
            public static ParsedArgs Parse(string[] args, ArgSpec spec)
            {
                var options = new Dictionary<string, string>(spec.Defaults, StringComparer.Ordinal);
                var flags = new HashSet<string>(StringComparer.Ordinal);
                var positionals = new List<string>();

                var valueKeys = new HashSet<string>(spec.ValueOptions, StringComparer.Ordinal);
                var boolKeys = new HashSet<string>(spec.BoolFlags, StringComparer.Ordinal);

                var terminated = false;

                for (var i = 0; i < args.Length; i++)
                {
                    var token = args[i];

                    if (terminated)
                    {
                        positionals.Add(token);
                        continue;
                    }

                    if (token == "--")
                    {
                        terminated = true;
                        continue;
                    }

                    // 单独一个 "-" 通常是 stdin 的约定，当位置参数
                    if (token == "-" || !token.StartsWith('-'))
                    {
                        positionals.Add(token);
                        continue;
                    }

                    var isLong = token.StartsWith("--", StringComparison.Ordinal);
                    var body = isLong ? token[2..] : token[1..];

                    // --key=value 形式
                    var eq = body.IndexOf('=');
                    if (eq >= 0)
                    {
                        var key = body[..eq];
                        var value = body[(eq + 1)..];
                        RequireKnown(key, valueKeys, boolKeys);
                        if (boolKeys.Contains(key))
                            throw new UsageException($"选项 --{key} 是开关，不接受值（收到 \"={value}\"）");
                        options[key] = value;
                        continue;
                    }

                    RequireKnown(body, valueKeys, boolKeys);

                    if (boolKeys.Contains(body))
                    {
                        flags.Add(body);
                        continue;
                    }

                    // 取值：下一个 token 必须是值且不能是另一个选项（除非它跟在 = 后）
                    if (i + 1 >= args.Length)
                        throw new UsageException($"选项 --{body} 缺少值（命令行已结束）");

                    // 判定「下一个 token 到底是值还是另一个选项」是解析器的核心分歧点。
                    // 本实现的规矩：**只有明确注册过的选项名才视为选项**，其余一律当值。
                    // 好处是 `--msg -hello` 能用；坏处是 `--config --verbose`（想写的其实是漏了值）会被当成值吞掉。
                    // 所以我们额外加一条：若下一个 token 长得像 `--长选项`，直接判定缺值（用户几乎不可能想传这个值）。
                    var next = args[i + 1];
                    var nextBody = next.StartsWith("--", StringComparison.Ordinal) ? next[2..] : null;
                    var nextIsRegistered = nextBody is not null
                                           && (valueKeys.Contains(nextBody) || boolKeys.Contains(nextBody));
                    var nextIsLongOption = nextBody is not null && nextBody.Length > 0 && char.IsLetter(nextBody[0]);

                    if (nextIsRegistered || nextIsLongOption)
                        throw new UsageException($"选项 --{body} 缺少值（下一个是长选项 {next}）");

                    options[body] = next;
                    i++;
                }

                return new ParsedArgs(options, positionals, flags);
            }

            private static void RequireKnown(string key, HashSet<string> valueKeys, HashSet<string> boolKeys)
            {
                if (!valueKeys.Contains(key) && !boolKeys.Contains(key))
                    throw new UsageException($"未知选项 --{key}（用 --help 查看可用选项）");
            }

            private static bool IsNegativeNumber(string token) =>
                token.Length > 1 && token[0] == '-' && (char.IsDigit(token[1]) ||
                (token[1] == '.' && token.Length > 2 && char.IsDigit(token[2])));
        }
}
