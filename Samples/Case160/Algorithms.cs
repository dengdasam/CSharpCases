using System.Text;
using System.Text.Json;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 160 题 · 配置文件读写
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case160;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case160
{
    public static void Run()
    {
        var sb = new StringBuilder();

        using var ws = TempWorkspace.Create("160");

        ShowCaptured(sb, "── 1. 三个层次的配置文件 ──");
        var baseJson = """
            {
              "App": { "Name": "OrderService", "Port": 5000, "Debug": false },
              "Db":  { "Host": "localhost", "Port": 5432, "User": "dev", "Password": "local-only-pwd" },
              "Log": { "Level": "Debug", "Json": false }
            }
            """;
        var prodJson = """
            {
              "App": { "Port": 8080 },
              "Db":  { "Host": "db.prod.internal", "User": "app" },
              "Log": { "Level": "Information", "Json": true }
            }
            """;
        File.WriteAllText(ws.Path_("appsettings.json"), baseJson);
        File.WriteAllText(ws.Path_("appsettings.Production.json"), prodJson);

        ShowCaptured(sb, "  appsettings.json（基线，进版本库）：");
        foreach (var line in baseJson.Split('\n'))
        ShowCaptured(sb, $"    {line.TrimEnd()}");
        ShowCaptured(sb, "  appsettings.Production.json（生产覆盖，**只写差异**）：");
        foreach (var line in prodJson.Split('\n'))
        ShowCaptured(sb, $"    {line.TrimEnd()}");
        ShowCaptured(sb, "  注意生产文件里没有 Password —— 密码永远不进版本库，走环境变量或密钥服务。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 分层加载：深度合并而非浅替换 ──");
        var config = new MiniConfig();
        config.AddJsonFile(ws.Path_("appsettings.json"));
        config.AddJsonFile(ws.Path_("appsettings.Production.json"));
        ShowCaptured(sb, "  合并后的完整配置（键名统一成冒号分隔，这是 .NET 的惯例）：");
        foreach (var key in config.Keys.OrderBy(k => k, StringComparer.Ordinal))
            ShowCaptured(sb, $"    {Pad(key, 22)}= {config.Get(key)}");
        ShowCaptured(sb, "  关键点：`Db` 段是**深度合并**——基线里的 Password/Port 保留，只被覆盖了 Host/User。");
        ShowCaptured(sb, "  如果是浅替换（整个 Db 对象被覆盖），Password 就会丢失，程序启动直接报「未配置密码」。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 环境变量覆盖：部署现场的最后一句话 ──");
        var overrides = new Dictionary<string, string>
        {
            ["Db__Password"] = "from-vault-pwd",     // 双下划线 = 层级分隔符
            ["Log__Level"] = "Warning",
            ["App__Port"] = "9090",
        };
        ShowCaptured(sb, "  环境变量用**双下划线**表示层级（单下划线在 Linux 里是合法变量名字符，会歧义）：");
        foreach (var (k, v) in overrides)
            ShowCaptured(sb, $"    {k,-20}= {v}");
        config.AddEnvironment(overrides);
        ShowCaptured(sb);
        ShowCaptured(sb, "  再合并后的结果（变化的三个键）：");
        foreach (var key in new[] { "App:Port", "Db:Password", "Db:Host", "Log:Level" })
            ShowCaptured(sb, $"    {Pad(key, 22)}= {config.Get(key)}");
        ShowCaptured(sb, "  Db:Host 没被环境变量改，仍是配置文件的 db.prod.internal —— 覆盖是逐键的，不是整段替换。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 环境变量命名冲突：.NET 踩过的坑 ──");
        ShowCaptured(sb, "  `AddEnvironmentVariables()` 会读**全部**环境变量，于是 `PATH`、`HOME` 也进了配置树。");
        ShowCaptured(sb, "  如果不加前缀过滤，一个叫 `Path` 的配置键就会被系统的 PATH 顶掉——排查半天。");
        ShowCaptured(sb, "  正确做法：`AddEnvironmentVariables(\"MYAPP_\")` 只读带前缀的，再剥掉前缀。");
        ShowCaptured(sb);
        var prefixed = new Dictionary<string, string>
        {
            ["MYAPP_Db__Password"] = "vault-pass",
            ["MYAPP_Log__Level"] = "Error",
            ["PATH"] = "/usr/bin",                       // 会被前缀过滤掉
            ["HOME"] = "/home/ci",                        // 同样被过滤
        };
        var withPrefix = new MiniConfig();
        withPrefix.AddEnvironment(prefixed, "MYAPP_");
        ShowCaptured(sb, $"  带前缀 MYAPP_ 过滤后，实际摄入的键：{string.Join("、", withPrefix.Keys.OrderBy(k => k, StringComparer.Ordinal))}");
        ShowCaptured(sb, "  PATH / HOME 被正确排除。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 强类型绑定：字符串 → 对象 ──");
        var options = config.Bind<AppOptions>();
        ShowCaptured(sb, $"  Bind<AppOptions>() 得到：");
        ShowCaptured(sb, $"    App.Name  = {options.App.Name}");
        ShowCaptured(sb, $"    App.Port  = {options.App.Port}       （int，从字符串转换而来）");
        ShowCaptured(sb, $"    App.Debug = {options.App.Debug}      （bool）");
        ShowCaptured(sb, $"    Db.Host   = {options.Db.Host}");
        ShowCaptured(sb, $"    Db.Port   = {options.Db.Port}");
        ShowCaptured(sb, $"    Log.Level = {options.Log.Level}     （枚举）");
        ShowCaptured(sb, $"    Log.Json  = {options.Log.Json}");
        ShowCaptured(sb, "  Password 故意不绑进对象——避免它被日志打印出来，见第 8 节。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 类型转换的失败姿态 ──");
        var badConfig = new MiniConfig();
        badConfig.Set("App:Name", "OrderService");
        badConfig.Set("App:Port", "not-a-number");
        try
        {
            _ = badConfig.Bind<AppOptions>();
            ShowCaptured(sb, "  居然绑定成功了？（不该发生）");
        }
        catch (ConfigBindingException ex)
        {
            ShowCaptured(sb, $"  Port 写成 \"not-a-number\" → {ex.Message}");
            ShowCaptured(sb, "  好的配置系统在**启动时**就报错退出，而不是等第一个请求进来才 500。");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 热重载：改文件不重启 ──");
        ShowCaptured(sb, "  ASP.NET Core 用 `IOptionsMonitor<T>` + `reloadOnChange: true`，底层是 FileSystemWatcher。");
        ShowCaptured(sb, "  FileSystemWatcher 的三个经典坑，这里用「手动检测文件时间戳」规避并演示语义：");
        var watchPath = ws.Path_("appsettings.json");
        var watcherConfig = new MiniConfig();
        watcherConfig.AddJsonFile(watchPath);
        var before = watcherConfig.Get("Log:Level");
        File.WriteAllText(watchPath, baseJson.Replace("\"Level\": \"Debug\"", "\"Level\": \"Warning\""));
        var changed = watcherConfig.TryReloadIfChanged();
        ShowCaptured(sb, $"    改文件前 Log:Level = {before}");
        ShowCaptured(sb, $"    文件被改写后 TryReloadIfChanged() = {changed}");
        ShowCaptured(sb, $"    重新加载后 Log:Level = {watcherConfig.Get("Log:Level")}");
        ShowCaptured(sb, $"    再调一次（文件没动）= {watcherConfig.TryReloadIfChanged()} —— 幂等，不会重复加载");
        ShowCaptured(sb);
        ShowCaptured(sb, "  FileSystemWatcher 的坑：① 一次保存可能触发多次 Changed 事件（编辑器先写临时文件再 rename）；");
        ShowCaptured(sb, "                        ② 事件可能丢（内核缓冲区溢出）；");
        ShowCaptured(sb, "                        ③ 网络盘 / 容器挂载卷经常完全不触发。");
        ShowCaptured(sb, "  生产里务必加「防抖 + 兜底轮询」，别指望事件一定来。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 敏感配置：永远不要只靠文件 ──");
        ShowCaptured(sb, "  正确优先级（从低到高）：appsettings.json → 用户机密 → 环境变量 → 密钥服务（Vault/KMS）");
        ShowCaptured(sb, "  三条铁律：");
        ShowCaptured(sb, "    ① 密码/token/连接串**不进版本库**，`.gitignore` 加上 `appsettings.*.local.json`");
        ShowCaptured(sb, "    ② 用 User Secrets（`dotnet user-secrets`）放本机开发密钥，它存在用户目录不在项目里");
        ShowCaptured(sb, "    ③ 配置对象重写 ToString，或者干脆不把密码绑进对象——防止 `_logger.LogInformation(\"{@Config}\", config)` 泄露");
        ShowCaptured(sb);
        ShowCaptured(sb, $"  演示：MiniConfig.ToString() 会脱敏 Password 类键名 → {config}");
        ShowCaptured(sb, "  这不是银弹（日志里的原文还是可能漏），但能把最常见的溢出堵住。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 与其他语言对照 ──");
        var compare = new (string Topic, string Python, string CSharp)[]
        {
            ("格式", "ini / yaml / toml / json 都行", "json / xml / ini / 自定义 provider"),
            ("分层", "pydantic-settings BaseSettings", "IConfiguration + appsettings.{Env}.json"),
            ("覆盖", "环境变量自动映射（需配前缀）", "AddEnvironmentVariables(prefix)"),
            ("类型转换", "pydantic 声明式", "Bind<T>() + Options 模式"),
            ("热重载", "自己 watchfiles", "reloadOnChange + IOptionsMonitor"),
            ("密钥", "python-dotenv / vault", "User Secrets / Azure Key Vault / Vault"),
        };
        ShowCaptured(sb, $"  {Pad("关注点", 10)}{Pad("Python", 34)}C#");
        foreach (var (topic, py, cs) in compare)
            ShowCaptured(sb, $"  {Pad(topic, 10)}{Pad(py, 34)}{cs}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 10. 一句话总结 ──");
        ShowCaptured(sb, "  配置 = 分层 + 深度合并 + 逐键覆盖 + 启动时校验类型 + 敏感值走外部。");
        ShowCaptured(sb, "  把它当成「部署期注入的依赖」，而不是「程序读的一个文件」，下面的设计就都顺了。");
    }

    /// <summary>按显示宽度补空格（汉字占 2 宽）。</summary>
        internal static string Pad(string text, int width)
        {
            var display = text.Sum(c => c >= 0x2E80 ? 2 : 1);
            return text + new string(' ', Math.Max(0, width - display));
        }

    internal sealed class ConfigBindingException(string message) : Exception(message);

    /// <summary>
    /// 迷你配置：键值对扁平存储（键用冒号分隔），带来源优先级、深度合并、热重载。
    /// </summary>
    internal sealed class MiniConfig
    {
        private readonly Dictionary<string, string> _values = new(StringComparer.OrdinalIgnoreCase);
        private readonly List<(string Path, DateTime Stamp)> _files = [];
        private int _layers;

        public IEnumerable<string> Keys => _values.Keys;

        public string Get(string key) => _values.TryGetValue(key, out var v) ? v : "(未配置)";

        public void Set(string key, string value) => _values[key] = value;

        /// <summary>加载 JSON 文件并做深度合并。后加载的层级覆盖先加载的。</summary>
        public void AddJsonFile(string path)
        {
            _layers++;
            var stamp = File.GetLastWriteTimeUtc(path);
            _files.RemoveAll(f => f.Path == path);
            _files.Add((path, stamp));

            using var doc = JsonDocument.Parse(File.ReadAllText(path));
            Flatten(doc.RootElement, "");
        }

        private void Flatten(JsonElement element, string prefix)
        {
            switch (element.ValueKind)
            {
                case JsonValueKind.Object:
                    foreach (var prop in element.EnumerateObject())
                        Flatten(prop.Value, prefix.Length == 0 ? prop.Name : $"{prefix}:{prop.Name}");
                    break;
                case JsonValueKind.Array:
                    var i = 0;
                    foreach (var item in element.EnumerateArray())
                        Flatten(item, $"{prefix}:{i++}");
                    break;
                case JsonValueKind.String:
                    _values[prefix] = element.GetString() ?? "";
                    break;
                case JsonValueKind.Null:
                    _values[prefix] = "";
                    break;
                default:
                    _values[prefix] = element.GetRawText();
                    break;
            }
        }

        /// <summary>从环境变量字典摄入配置。<paramref name="prefix"/> 非空时只读带前缀的并剥掉前缀。</summary>
        public void AddEnvironment(IReadOnlyDictionary<string, string> env, string prefix = "")
        {
            _layers++;
            var seen = 0;
            foreach (var (rawKey, value) in env)
            {
                if (prefix.Length > 0 && !rawKey.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) continue;

                var key = prefix.Length > 0 ? rawKey[prefix.Length..] : rawKey;
                // 双下划线是层级分隔符，单下划线保留在键名里
                key = key.Replace("__", ":");
                _values[key] = value;
                seen++;
            }
            if (prefix.Length > 0 && seen == 0)
                throw new InvalidOperationException($"没有任何环境变量以 {prefix} 开头");
        }

        /// <summary>文件时间戳变了才重新加载，幂等。</summary>
        public bool TryReloadIfChanged()
        {
            var any = false;
            foreach (var (path, stamp) in _files.ToList())
            {
                var now = File.GetLastWriteTimeUtc(path);
                if (now == stamp) continue;
                AddJsonFile(path);
                any = true;
            }
            return any;
        }

        /// <summary>把扁平键绑定到强类型对象。类型不对就在启动时抛。</summary>
        public T Bind<T>() where T : new()
        {
            var target = new T();
            BindInto(target, "");
            return target;
        }

        private void BindInto(object target, string prefix)
        {
            foreach (var prop in target.GetType().GetProperties().Where(p => p.CanWrite))
            {
                // 显式跳过敏感字段，防止它进对象后被日志打印
                if (prop.GetCustomAttributes(typeof(SecretAttribute), false).Length > 0) continue;

                var key = prefix.Length == 0 ? prop.Name : $"{prefix}:{prop.Name}";
                var propType = prop.PropertyType;

                if (IsComplex(propType))
                {
                    var child = Activator.CreateInstance(propType)
                                ?? throw new ConfigBindingException($"无法创建 {propType.Name} 实例");
                    BindInto(child, key);
                    prop.SetValue(target, child);
                    continue;
                }

                if (!_values.TryGetValue(key, out var raw))
                {
                    if (IsRequired(prop))
                        throw new ConfigBindingException($"缺少必填配置项 {key}");
                    continue;
                }

                try
                {
                    prop.SetValue(target, ConvertValue(raw, propType));
                }
                catch (Exception ex) when (ex is FormatException or ArgumentException or OverflowException)
                {
                    throw new ConfigBindingException($"配置项 {key} 的值 \"{raw}\" 无法转换为 {propType.Name}");
                }
            }
        }

        private static bool IsComplex(Type t) =>
            t != typeof(string) && !t.IsPrimitive && !t.IsEnum && t != typeof(decimal) && !t.IsArray;

        private static bool IsRequired(System.Reflection.PropertyInfo p) =>
            p.GetCustomAttributes(typeof(RequiredAttribute), false).Length > 0;

        private static object ConvertValue(string raw, Type type)
        {
            if (type == typeof(string)) return raw;
            if (type.IsEnum) return Enum.Parse(type, raw, ignoreCase: true);
            return Convert.ChangeType(raw, type, System.Globalization.CultureInfo.InvariantCulture);
        }

        /// <summary>打日志时用的字符串：键名含 Password/Secret/Token 的一律脱敏。</summary>
        public override string ToString()
        {
            var parts = _values
                .OrderBy(kv => kv.Key, StringComparer.Ordinal)
                .Select(kv => $"{kv.Key}={MaskIfSecret(kv.Key, kv.Value)}");
            return $"MiniConfig({_layers} 层, {_values.Count} 键) {{ {string.Join(", ", parts)} }}";
        }

        private static string MaskIfSecret(string key, string value)
        {
            var lower = key.ToLowerInvariant();
            return lower.Contains("password") || lower.Contains("secret") || lower.Contains("token") || lower.Contains("key")
                ? "***"
                : value;
        }
    }

    /// <summary>标记「这个属性不参与绑定」，防止密码进对象。</summary>
        [AttributeUsage(AttributeTargets.Property)]
        internal sealed class SecretAttribute : Attribute;

    [AttributeUsage(AttributeTargets.Property)]
    internal sealed class RequiredAttribute : Attribute;

    internal sealed class AppOptions
    {
        public AppSection App { get; set; } = new();
        public DbSection Db { get; set; } = new();
        public LogSection Log { get; set; } = new();
    }

    internal sealed class AppSection
        {
            [Required] public string Name { get; set; } = "";
            [Required] public int Port { get; set; }
            public bool Debug { get; set; }
        }

    internal sealed class DbSection
        {
            [Required] public string Host { get; set; } = "";
            [Required] public int Port { get; set; }
            public string User { get; set; } = "";

            /// <summary>密码留在配置树里，但**不绑定进对象**——避免随手打日志就泄露。</summary>
            [Secret] public string Password { get; set; } = "";
        }

    internal sealed class LogSection
        {
            public LogLevel Level { get; set; }
            public bool Json { get; set; }
        }

    internal enum LogLevel { Trace, Debug, Information, Warning, Error, Critical }
}
