using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.RegularExpressions;

namespace CSharpCases.Cases;

/// <summary>
/// 168 数据校验器：规则链 vs DataAnnotations。
/// 教学点：校验器的核心不是「怎么判断合法」，而是**错误怎么收集**：
///   ① 一个字段可能违反多条规则，应该**全部报出来**，而不是遇到第一条就 return；
///   ② 校验结果要能对应到**具体字段**，前端才知道把红字标在哪里；
///   ③ 错误消息要能**本地化**并带上参数（「长度需在 2~20 之间」，不是「长度不合法」）；
///   ④ 跨字段校验（确认密码、结束时间晚于开始时间）用单字段特性表达不了。
/// .NET 内置的是 `System.ComponentModel.DataAnnotations`：`[Required]` `[Range]` `[StringLength]`
/// `[RegularExpression]` `[EmailAddress]` 等，配 `Validator.TryValidateObject` 一次收全部错误。
/// 但它有两个局限：**不支持嵌套对象的自动递归**（要自己展开）、**跨字段校验很别扭**（要写 IValidatableObject）。
/// 本题两条路线都实现一遍，再对比差异。
/// </summary>
public static partial class Case168
{
    public static string Number => "168";
    public static string Title => "数据校验器";

    [GeneratedRegex(@"^1[3-9]\d{9}$")]
    private static partial Regex MobileRegex();

    public static string Run()
    {
        var sb = new StringBuilder();

        sb.AppendLine("── 1. 一份「到处都错」的注册表单 ──");
        var bad = new UserForm
        {
            Username = "a",                      // 太短
            Password = "123456",                 // 太短、全是数字
            ConfirmPassword = "654321",          // 与密码不一致
            Email = "not-an-email",              // 格式错
            Phone = "12345678901",               // 号段不对
            Age = 200,                           // 超出范围
            Website = "ftp://example.com",       // 协议不允许
            Bio = new string('x', 600),          // 超长
        };
        var valid = new UserForm
        {
            Username = "张三",
            Password = "Str0ng!Pass",
            ConfirmPassword = "Str0ng!Pass",
            Email = "zhangsan@example.com",
            Phone = "13800138000",
            Age = 28,
            Website = "https://example.com",
            Bio = "独立开发者",
        };

        sb.AppendLine("  先看结果：");
        sb.AppendLine($"    错误表单 → {Describe(Validator168.Validate(bad))}");
        sb.AppendLine($"    正确表单 → {Describe(Validator168.Validate(valid))}");
        sb.AppendLine();
        sb.AppendLine("  ★ 第一个设计决策：错误表单有 8 处问题，校验器应该**全部报出来**，");
        sb.AppendLine("    而不是「遇到第一条就返回」——否则用户要来回改 8 次。");

        sb.AppendLine();
        sb.AppendLine("── 2. 错误明细：字段 + 消息 ──");
        var errors = Validator168.Validate(bad);
        sb.AppendLine($"    {Pad("字段", 16)}{Pad("消息", 44)}来源");
        foreach (var e in errors)
            sb.AppendLine($"    {Pad(e.Field, 16)}{Pad(e.Message, 44)}{e.Rule}");
        sb.AppendLine();
        sb.AppendLine("  每条错误都带**字段名**，前端拿到就能 `document.querySelector('[name=email]')` 标红。");
        sb.AppendLine("  只返回一个 string[] 的校验器，前端无法定位——这是新手最常见的缺口。");

        sb.AppendLine();
        sb.AppendLine("── 3. 规则链 vs 特性：同一批规则的两种写法 ──");
        sb.AppendLine("  【规则链（手写）】");
        sb.AppendLine("    new FieldRule<UserForm>(Username, x => x.Username)");
        sb.AppendLine("        .Required(\"用户名不能为空\");");
        sb.AppendLine("        .MinLength(2, \"用户名至少 2 个字\");");
        sb.AppendLine("        .MaxLength(20, \"用户名最多 20 个字\");");
        sb.AppendLine();
        sb.AppendLine("  【特性（DataAnnotations）】");
        sb.AppendLine("    [Required(ErrorMessage = \"用户名不能为空\")]");
        sb.AppendLine("    [StringLength(20, MinimumLength = 2, ErrorMessage = \"用户名长度需在 2~20 之间\")]");
        sb.AppendLine("    public string Username { get; set; } = \"\";");
        sb.AppendLine();
        sb.AppendLine("  对比：");
        var compare = new (string Topic, string Chain, string Attr)[]
        {
            ("位置", "规则与模型分离，集中在 Validator 里", "规则贴在模型属性上"),
            ("可读性", "一段流程读下来很顺", "字段一多，特性堆成山"),
            ("跨字段", "天然支持（lambda 能拿到整个对象）", "要写 IValidatableObject 或自定义特性"),
            ("复用", "规则可组合、可参数化", "特性类是编译期固定的"),
            ("错误顺序", "按声明顺序，可控", "顺序由反射决定，不可控"),
        };
        sb.AppendLine($"    {Pad("维度", 12)}{Pad("规则链", 34)}特性");
        foreach (var (topic, chain, attr) in compare)
            sb.AppendLine($"    {Pad(topic, 12)}{Pad(chain, 34)}{attr}");

        sb.AppendLine();
        sb.AppendLine("── 4. DataAnnotations 实测 ──");
        var annotationErrors = new List<ValidationResult>();
        var context = new ValidationContext(bad);
        var ok = Validator.TryValidateObject(bad, context, annotationErrors, validateAllProperties: true);
        sb.AppendLine($"  Validator.TryValidateObject(..., validateAllProperties: true) = {ok}");
        sb.AppendLine($"  收集到 {annotationErrors.Count} 条：");
        foreach (var r in annotationErrors)
            sb.AppendLine($"    {string.Join("、", r.MemberNames.DefaultIfEmpty("(对象级)"))}：{r.ErrorMessage}");
        sb.AppendLine();
        sb.AppendLine("  ★ 关键参数 `validateAllProperties: true` —— 不加它只会校验 `[Required]`，");
        sb.AppendLine("    其他特性被静默跳过。这是 DataAnnotations 最坑的一个默认值。");

        sb.AppendLine();
        sb.AppendLine("── 5. 跨字段校验：确认密码 ──");
        var mismatch = new UserForm { Username = "张三", Password = "Str0ng!Pass", ConfirmPassword = "different", Email = "a@b.co", Phone = "13800138000", Age = 20 };
        var crossErrors = Validator168.Validate(mismatch).Where(e => e.Field == "ConfirmPassword").ToList();
        foreach (var e in crossErrors)
            sb.AppendLine($"    {e.Field}：{e.Message}");
        sb.AppendLine();
        sb.AppendLine("  DataAnnotations 的写法（要额外实现 IValidatableObject）：");
        sb.AppendLine("    public IEnumerable<ValidationResult> Validate(ValidationContext ctx)");
        sb.AppendLine("    {");
        sb.AppendLine("        if (Password != ConfirmPassword)");
        sb.AppendLine("            yield return new ValidationResult(\"两次密码不一致\", [nameof(ConfirmPassword)]);");
        sb.AppendLine("    }");
        sb.AppendLine("  这种特性表达不了「属性 A 与属性 B 的关系」，只能靠接口方法把对象整个拿到手里。");

        sb.AppendLine();
        sb.AppendLine("── 6. 停止条件：什么时候该提前返回 ──");
        var nullish = new UserForm { Username = "", Password = "", ConfirmPassword = "", Email = "", Phone = "", Age = -1 };
        var allErrors = Validator168.Validate(nullish);
        var firstOnly = Validator168.ValidateFirstOnly(nullish);
        sb.AppendLine($"  全部报出：{allErrors.Count} 条错误");
        sb.AppendLine($"  每字段只留第一条：{firstOnly.Count} 条");
        sb.AppendLine();
        sb.AppendLine("  什么时候该「一字段只报一条」？字段很多时（>15），一次刷 40 条红字用户会崩溃。");
        sb.AppendLine("  折中方案：全部校验（开销一样），但**每字段只显示第一条**，同时汇总「共 N 处待修正」。");

        sb.AppendLine();
        sb.AppendLine("── 7. 校验 vs 业务规则：别混在一起 ──");
        var levels = new (string Level, string Example, string Behavior)[]
        {
            ("格式校验", "邮箱像不像邮箱、手机号 11 位", "同步、纯函数、可完全前移到前端"),
            ("业务规则", "用户名是否已被占用、余额是否足够", "要查库/调服务、会失败、必须后端做"),
            ("权限校验", "这个用户能不能改这条订单", "要在服务端、错误码要区分 403 与 400"),
        };
        sb.AppendLine($"    {Pad("层次", 12)}{Pad("例子", 34)}特点");
        foreach (var (level, example, behavior) in levels)
            sb.AppendLine($"    {Pad(level, 12)}{Pad(example, 34)}{behavior}");
        sb.AppendLine();
        sb.AppendLine("  把「用户名是否被占用」写成 DataAnnotations 特性是个经典错误——");
        sb.AppendLine("  特性是同步的、拿不到 DbContext，只能靠静态服务定位器硬取，测试时根本没法替换。");
        sb.AppendLine("  正确做法：格式用特性/规则链，存在性用**领域服务**单独校验，两层错误合并返回。");

        sb.AppendLine();
        sb.AppendLine("── 8. 错误消息的写法：具体 > 笼统 ──");
        var messages = new (string Bad, string Good)[]
        {
            ("输入不合法", "用户名长度需在 2~20 之间（当前 1 个字）"),
            ("邮箱错误", "邮箱格式不正确，示例：name@example.com"),
            ("年龄超出范围", "年龄需在 0~150 之间（当前填的是 200）"),
            ("两次密码不一致", "两次输入的密码不一致，请重新确认"),
        };
        sb.AppendLine($"    {Pad("差的写法", 28)}好的写法");
        foreach (var (badMsg, goodMsg) in messages)
            sb.AppendLine($"    {Pad(badMsg, 28)}{goodMsg}");
        sb.AppendLine();
        sb.AppendLine("  好的错误消息包含三要素：**哪里错**、**期望什么**、**实际是什么**。");
        sb.AppendLine("  把当前值回显给用户（如「当前 1 个字」）能省掉一半的客服咨询。");

        sb.AppendLine();
        sb.AppendLine("── 9. 一个必须注意的安全点 ──");
        sb.AppendLine("  错误消息里**不要回显用户输入的全部内容**——它可能被用来做 XSS 注入。");
        sb.AppendLine("    · 前端渲染时必须转义（或用 textContent 而不是 innerHTML）；");
        sb.AppendLine("    · 后端日志里也要转义，防止伪造日志行（换行注入）；");
        sb.AppendLine("    · 密码类字段的错误消息里**永远不要**包含原值。");
        sb.AppendLine();
        var malicious = new UserForm { Username = "<script>alert(1)</script>", Password = "123456", ConfirmPassword = "123456", Email = "<img onerror=x>", Phone = "1", Age = 10 };
        var safe = Validator168.Validate(malicious).FirstOrDefault(e => e.Field == "Email");
        sb.AppendLine($"  恶意输入 Email=\"<img onerror=x>\" 的错误消息：");
        sb.AppendLine($"    {safe?.Message ?? "（无）"}");
        sb.AppendLine("  本例刻意**不回显原值**，这是安全默认值。");

        sb.AppendLine();
        sb.AppendLine("── 10. 速查表：常用特性 ──");
        var cheats = new (string Attribute, string Meaning)[]
        {
            ("[Required]", "非空（注意：空字符串视为「已提供」，要配 AllowEmptyStrings=false）"),
            ("[StringLength(max, MinimumLength=min)]", "字符串长度区间"),
            ("[Range(min, max)]", "数值/日期范围"),
            ("[RegularExpression(pattern)]", "正则匹配（整串匹配，不是子串）"),
            ("[EmailAddress]", "邮箱格式（宽松，允许 a@b.co）"),
            ("[Url]", "URL（同样宽松，ftp:// 也会通过）"),
            ("[Compare(other)]", "两字段相等（确认密码的标准写法）"),
            ("[CreditCard] / [Phone]", "信用卡号（Luhn 校验）/ 电话（极宽松，几乎不拦）"),
            ("[CustomValidation(typeof(T), name)]", "挂一个静态方法做自定义校验"),
        };
        sb.AppendLine($"    {Pad("特性", 44)}含义");
        foreach (var (attribute, meaning) in cheats)
            sb.AppendLine($"    {Pad(attribute, 44)}{meaning}");
        sb.AppendLine();
        sb.AppendLine("  注意后三个都很宽松：[Url] 放行 ftp://、[Phone] 几乎不拦任何东西、[EmailAddress] 允许 a@b。");
        sb.AppendLine("  业务要求严的时候必须自己写正则或用 [RegularExpression]。");

        sb.AppendLine();
        sb.AppendLine("── 11. 一句话总结 ──");
        sb.AppendLine("  校验器的价值在「错误收集的质量」：全量、带字段、消息具体、不漏同一字段的后续规则。");
        sb.AppendLine("  格式校验可前移到前端省一次往返；存在性/权限校验**必须**在后端——两者别混在同一层。");

        return sb.ToString();
    }

    private static string Describe(List<FieldError> errors) =>
        errors.Count == 0 ? "通过" : $"{errors.Count} 处错误";

    /// <summary>按显示宽度补空格（汉字占 2 宽）。</summary>
    internal static string Pad(string text, int width)
    {
        var display = text.Sum(c => c >= 0x2E80 ? 2 : 1);
        return text + new string(' ', Math.Max(0, width - display));
    }

    /// <summary>一条字段级错误：字段名 + 消息 + 触发它的规则名。</summary>
    internal sealed record FieldError(string Field, string Message, string Rule);

    /// <summary>手写规则链校验器。字段名显式传入，便于前端定位。</summary>
    internal static class Validator168
    {
        public static List<FieldError> Validate(UserForm form)
        {
            var errors = new List<FieldError>();

            // 用户名
            var username = form.Username ?? "";
            if (username.Length == 0)
                errors.Add(new FieldError("Username", "用户名不能为空", "Required"));
            else if (username.Length < 2)
                errors.Add(new FieldError("Username", $"用户名至少 2 个字（当前 {username.Length} 个字）", "MinLength"));
            else if (username.Length > 20)
                errors.Add(new FieldError("Username", $"用户名最多 20 个字（当前 {username.Length} 个字）", "MaxLength"));

            // 密码：三条规则，全量报出
            var password = form.Password ?? "";
            if (password.Length < 8)
                errors.Add(new FieldError("Password", $"密码至少 8 位（当前 {password.Length} 位）", "MinLength"));
            if (password.Length > 0 && password.All(char.IsDigit))
                errors.Add(new FieldError("Password", "密码不能全部是数字", "Complexity"));

            // 确认密码：跨字段
            if (!string.Equals(password, form.ConfirmPassword, StringComparison.Ordinal))
                errors.Add(new FieldError("ConfirmPassword", "两次输入的密码不一致", "CrossField"));

            // 邮箱
            var email = form.Email ?? "";
            if (email.Length == 0)
                errors.Add(new FieldError("Email", "邮箱不能为空", "Required"));
            else if (!IsEmail(email))
                errors.Add(new FieldError("Email", "邮箱格式不正确，示例：name@example.com", "Format"));

            // 手机号
            var phone = form.Phone ?? "";
            if (phone.Length == 0)
                errors.Add(new FieldError("Phone", "手机号不能为空", "Required"));
            else if (!MobileRegex().IsMatch(phone))
                errors.Add(new FieldError("Phone", "手机号格式不正确（需为 11 位大陆手机号）", "Format"));

            // 年龄
            if (form.Age < 0 || form.Age > 150)
                errors.Add(new FieldError("Age", $"年龄需在 0~150 之间（当前填的是 {form.Age}）", "Range"));

            // 网址：协议白名单
            var website = form.Website ?? "";
            if (website.Length > 0 && !website.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
                                   && !website.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
                errors.Add(new FieldError("Website", "网址必须以 http:// 或 https:// 开头", "Protocol"));

            // 简介
            var bio = form.Bio ?? "";
            if (bio.Length > 500)
                errors.Add(new FieldError("Bio", $"简介最多 500 字（当前 {bio.Length} 字）", "MaxLength"));

            return errors;
        }

        /// <summary>同一字段只保留第一条错误：字段多时避免刷屏。</summary>
        public static List<FieldError> ValidateFirstOnly(UserForm form) =>
            Validate(form).GroupBy(e => e.Field).Select(g => g.First()).ToList();

        /// <summary>不依赖正则引擎的宽松邮箱判断：有且仅有一个 @、@ 两侧非空、域名带点。</summary>
        internal static bool IsEmail(string value)
        {
            var at = value.IndexOf('@');
            if (at <= 0 || at != value.LastIndexOf('@') || at == value.Length - 1) return false;
            var domain = value[(at + 1)..];
            return domain.Contains('.') && !domain.StartsWith('.') && !domain.EndsWith('.');
        }
    }

    /// <summary>表单模型。同时贴上 DataAnnotations 特性，供第 4 节对比。</summary>
    internal sealed class UserForm : IValidatableObject
    {
        [Required(ErrorMessage = "用户名不能为空")]
        [StringLength(20, MinimumLength = 2, ErrorMessage = "用户名长度需在 2~20 之间")]
        public string Username { get; set; } = "";

        [Required(ErrorMessage = "密码不能为空")]
        [MinLength(8, ErrorMessage = "密码至少 8 位")]
        public string Password { get; set; } = "";

        [Compare(nameof(Password), ErrorMessage = "两次输入的密码不一致")]
        public string ConfirmPassword { get; set; } = "";

        [Required(ErrorMessage = "邮箱不能为空")]
        [EmailAddress(ErrorMessage = "邮箱格式不正确")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "手机号不能为空")]
        public string Phone { get; set; } = "";

        [Range(0, 150, ErrorMessage = "年龄需在 0~150 之间")]
        public int Age { get; set; }

        public string? Website { get; set; }

        public string? Bio { get; set; }

        /// <summary>DataAnnotations 的跨字段校验入口。</summary>
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (!string.Equals(Password, ConfirmPassword, StringComparison.Ordinal))
                yield return new ValidationResult("两次输入的密码不一致", [nameof(ConfirmPassword)]);

            if (Website is { Length: > 0 } w
                && !w.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
                && !w.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
                yield return new ValidationResult("网址必须以 http:// 或 https:// 开头", [nameof(Website)]);
        }
    }
}
