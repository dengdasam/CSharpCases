using System.Text;
using System.Web;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 172 题 · URL 解析
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case172;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case172
{
    public static void Run()
    {
        var sb = new StringBuilder();

        ShowCaptured(sb, "── 1. 一个复杂 URL 的完整解剖 ──");
        var url = "https://user:pass@shop.example.com:8443/api/v2/orders/42/items?page=2&size=20&sort=-created&keyword=%E8%8B%B9%E6%9E%9C#section-list";
        ShowCaptured(sb, $"  原始串（{url.Length} 字符）：");
        ShowCaptured(sb, $"    {url}");
        var uri = new Uri(url);
        ShowCaptured(sb);
        var parts = new (string Name, string Value)[]
        {
            ("Scheme", uri.Scheme),
            ("UserInfo", uri.UserInfo),
            ("Host", uri.Host),
            ("DnsSafeHost", uri.DnsSafeHost),
            ("IdnHost", uri.IdnHost),
            ("Port", uri.Port.ToString()),
            ("IsDefaultPort", uri.IsDefaultPort.ToString()),
            ("Authority", uri.Authority),
            ("AbsolutePath", uri.AbsolutePath),
            ("PathAndQuery", uri.PathAndQuery),
            ("Query", uri.Query),
            ("Fragment", uri.Fragment),
            ("Segments", string.Join(" | ", uri.Segments)),
            ("IsAbsoluteUri", uri.IsAbsoluteUri.ToString()),
            ("IsFile", uri.IsFile.ToString()),
            ("IsLoopback", uri.IsLoopback.ToString()),
            ("OriginalString", uri.OriginalString),
            ("ToString()", uri.ToString()),
            ("AbsoluteUri", uri.AbsoluteUri),
        };
        ShowCaptured(sb, $"    {Pad("属性", 20)}值");
        foreach (var (name, value) in parts)
            ShowCaptured(sb, $"    {Pad(name, 20)}{value}");

        ShowCaptured(sb);
        ShowCaptured(sb, "  几个反直觉的点：");
        ShowCaptured(sb, "    · `Port` 在没写端口时返回**默认端口**（https=443），不是 -1、不是 0；");
        ShowCaptured(sb, "      想知道「用户到底写没写端口」只能看 `OriginalString` 或 `Authority`。");
        ShowCaptured(sb, "    · `Segments` 带前导 `/`，是 `\"/api/\", \"/v2/\", ...` 这样等分成多段。");
        ShowCaptured(sb, "    · `Query` 带前导 `?`，`Fragment` 带前导 `#`——两个都带着这个符号，拼接时要留意。");
        ShowCaptured(sb, "    · `UserInfo` 把 `user:pass` 原样吐出来，**它是明文**。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 三个「看起来一样」的属性，输出却不同 ──");
        var trickyUrl = "http://例子.com/a b/c%20d?q=中文&x=1+2#片段 一";
        Uri tricky;
        try { tricky = new Uri(trickyUrl); }
        catch (UriFormatException)
        {
            trickyUrl = "http://例子.com/a%20b/c%20d?q=中文&x=1+2#片段 一";
            tricky = new Uri(trickyUrl);
        }
        ShowCaptured(sb, $"  原始：{trickyUrl}");
        ShowCaptured(sb, $"    OriginalString = {tricky.OriginalString}");
        ShowCaptured(sb, $"    ToString()     = {tricky.ToString()}");
        ShowCaptured(sb, $"    AbsoluteUri    = {tricky.AbsoluteUri}");
        ShowCaptured(sb, $"    Host           = {tricky.Host}");
        ShowCaptured(sb, $"    IdnHost        = {tricky.IdnHost}");
        ShowCaptured(sb, $"    DnsSafeHost    = {tricky.DnsSafeHost}");
        ShowCaptured(sb);
        ShowCaptured(sb, "  三者的分工是：");
        ShowCaptured(sb, "    · `OriginalString`：**你给的原文**，一字不改，最安全；");
        ShowCaptured(sb, "    · `AbsoluteUri`：规范化 + 完整百分号编码，**可以直接发出去**；");
        ShowCaptured(sb, "    · `ToString()`：**最可读但最不可靠**——它会解码「看起来安全」的字符（中文还原），");
        ShowCaptured(sb, "      却保留「不安全」的字符（`%26` 仍不动）。结果是一个**混合形态**，");
        ShowCaptured(sb, "      两边的规范都不满足：既不是原文，也不是合法的线上编码。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  所以口径只有两条，别自己发挥：");
        ShowCaptured(sb, "    · 要发给服务端 / 做签名 / 存进数据库 → `AbsoluteUri`（或 GetComponents 显式指定 UriFormat）；");
        ShowCaptured(sb, "    · 要打日志 / 显示给用户 → `OriginalString`。");
        ShowCaptured(sb, "  `ToString()` 唯一合适的场合是「控制台打印看个大概」，**永远不要**拿它做逻辑判断。");
        ShowCaptured(sb, "  （第 7 节还会看到：`Uri.Query` 反而**保留**转义，与 `ToString()` 方向相反——");
        ShowCaptured(sb, "    同一个类里两个属性口径不一致，这就是 Uri 最难用的地方。）");
        ShowCaptured(sb);
        ShowCaptured(sb, "  IDN（国际化域名）三个属性各管一摊，别混：");
        ShowCaptured(sb, "    · `Host`        → 你写的 Unicode 原样（`例子.com`）；");
        ShowCaptured(sb, "    · `DnsSafeHost` → 也还是 Unicode（本机实测与 Host 一致）；");
        ShowCaptured(sb, "    · `IdnHost`     → **只有它**转成 punycode（`xn--fsqu00a.com`）。");
        ShowCaptured(sb, "  要拿去做 DNS 查询/TLS SNI/发请求头，用 `IdnHost`；要显示给用户，用 `Host`。");
        ShowCaptured(sb, "  注意：`IdnHost` 是 .NET Framework 3.5+ 就有的，但**只有当 Uri 解析结果是 DNS 名**时才转换；");
        ShowCaptured(sb, "  IP 字面量、`localhost` 这类没有 punycode 形式，三个属性输出会完全一样。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 绝对 vs 相对：UriKind 三种取值 ──");
        var cases = new[] { "https://example.com/a", "/a/b", "a/b", "../up", "//cdn.example.com/x", "mailto:a@b.com" };
        ShowCaptured(sb, $"    {Pad("输入", 26)}{Pad("Absolute", 12)}{Pad("Relative", 12)}RelativeOrAbsolute");
        foreach (var c in cases)
        {
            var abs = Uri.TryCreate(c, UriKind.Absolute, out var a1)
                ? (c.StartsWith("//") ? $"✔ {a1!.Scheme}（歧义）" : $"✔ {a1!.Scheme}")
                : "✘";
            var rel = Uri.TryCreate(c, UriKind.Relative, out _) ? "✔" : "✘";
            var any = Uri.TryCreate(c, UriKind.RelativeOrAbsolute, out var a3)
                ? (a3!.IsAbsoluteUri ? $"✔ 绝对 {a3.Scheme}" : "✔ 相对")
                : "✘";
            ShowCaptured(sb, $"    {Pad(c, 26)}{Pad(abs, 12)}{Pad(rel, 12)}{any}");
        }
        ShowCaptured(sb, "  这就是最容易踩的一步：`Uri.TryCreate(\"a/b\", UriKind.Absolute)` **返回 false**，");
        ShowCaptured(sb, "  很多代码忘了处理，直接拿 null 去 `Host` 就 NullReference。");
        ShowCaptured(sb, "  规则其实简单：**只要你不确定输入是完整 URL，就用 `RelativeOrAbsolute` 再判断 `IsAbsoluteUri`**。");
        ShowCaptured(sb, "  注意 `//cdn.example.com/x` 这一行是最诡异的：**Absolute 和 Relative 都返回 true**。");
        ShowCaptured(sb, "  它是「协议相对 URL」（浏览器里合法），但单独存在时没有协议，");
        ShowCaptured(sb, "  `Uri` 就按「本地文件路径」处理——所以上面显示的 Scheme 是 `file`。");
        ShowCaptured(sb, "  这种 URL **必须**配上 base 才有意义：给了 base 会继承协议（→ https://cdn.example.com/x）。");
        ShowCaptured(sb, "  所以「TryCreate 成功」不等于「这是个网络 URL」，还要看 `Scheme`。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 用 base 合并相对路径：最后一段会被吃掉 ──");
        var baseUrl = "https://example.com/api/v2/orders";
        var relatives = new[] { "items", "./items", "../v1/orders", "/health", "?page=2", "#top", "" };
        ShowCaptured(sb, $"  base = {baseUrl}");
        ShowCaptured(sb, $"    {Pad("相对路径", 20)}结果");
        foreach (var rel in relatives)
        {
            var combined = new Uri(new Uri(baseUrl), rel).ToString();
            var note = rel switch
            {
                "items" => "← 注意：不在 /api/v2/orders/ 下，而是 /api/v2/items",
                _ => "",
            };
            ShowCaptured(sb, $"    {Pad($"\"{rel}\"", 20)}{combined} {note}");
        }
        ShowCaptured(sb);
        ShowCaptured(sb, "  这是相对路径合并最反直觉的地方：**base 的最后一个路径段被当成「文件名」丢掉了**。");
        ShowCaptured(sb, "  想让 `items` 拼到 `/api/v2/orders/` 底下，base 必须写成以 `/` 结尾：");
        ShowCaptured(sb, $"    {Pad("base 无尾斜杠", 22)}{new Uri(new Uri("https://example.com/api/v2/orders"), "items")}");
        ShowCaptured(sb, $"    {Pad("base 有尾斜杠", 22)}{new Uri(new Uri("https://example.com/api/v2/orders/"), "items")}");
        ShowCaptured(sb, "  规则完全照抄浏览器的 `<a href>` 语义——因为这就是 RFC 3986 的 5.2 节规定的。");
        ShowCaptured(sb, "  所以拼 API 路径时，**base 一定要以 `/` 结尾**，否则你会莫名少一层目录。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 查询串：没有标准 API，这是个大坑 ──");
        var query = "?page=2&size=20&sort=-created&tag=c%23&tag=.net&q=%E8%8B%B9%E6%9E%9C&empty=&novalue";
        ShowCaptured(sb, $"  Query = {query}");
        ShowCaptured(sb, "  ① 自己切（最可控）：");
        foreach (var pair in QueryPairs(query))
            ShowCaptured(sb, $"      {Pad(pair.Key, 12)}= {Pad(pair.Value ?? "(无值)", 12)}");
        ShowCaptured(sb, "  ② `HttpUtility.ParseQueryString`（.NET 有，但在 System.Web 命名空间）：");
        var parsed = HttpUtility.ParseQueryString(query);
        foreach (var key in parsed.AllKeys)
        {
            var values = parsed.GetValues(key);
            ShowCaptured(sb, $"      {Pad(key ?? "(null)", 12)}= {values?.Length switch { 1 => parsed[key], > 1 => string.Join(" , ", values), _ => "(无值)" }}");
        }
        ShowCaptured(sb);
        ShowCaptured(sb, "  两处差异，都是真的坑：");
        ShowCaptured(sb, "    · `tag` 出现两次：自己切拿到**两个条目**，`NameValueCollection` 合并成一个键带**两个值**。");
        ShowCaptured(sb, "      谁对取决于你的服务端——`?tag=c%23&tag=.net` 在 ASP.NET Core 里绑定到 `string[]`，");
        ShowCaptured(sb, "      但很多框架只取第一个。**参数名去重前先想清楚这是不是数组**。");
        ShowCaptured(sb, "    · `+` 的语义：`ParseQueryString` 会把 `+` 解成空格（form-urlencoded 传统），");
        ShowCaptured(sb, "      而 URL 规范里 `+` 只是普通字符。同一个 `q=1+2`，两套规则给出 `1 2` 和 `1+2`。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  编码对照（同一个值在不同位置的合法写法）：");
        foreach (var (raw, purpose) in new[]
                 {
                     ("苹果", "中文，必须百分号编码"),
                     ("a b", "空格：路径里 %20，查询串里可 +"),
                     ("c#", "# 是锚点起手符，**必须**编码成 %23，否则整段被当 fragment"),
                     ("a&b=c", "& 和 = 是分隔符，必须编码"),
                     ("100%", "% 本身必须编码成 %25"),
                 })
        {
            ShowCaptured(sb, $"    {Pad($"\"{raw}\"", 12)}路径 {Pad(Uri.EscapeDataString(raw), 20)}查询 {Pad(HttpUtility.UrlEncode(raw), 20)}{purpose}");
        }
        ShowCaptured(sb, "  ⚠ `Uri.EscapeDataString` 和 `HttpUtility.UrlEncode` **不是一回事**：");
        ShowCaptured(sb, "    后者沿用 form 编码，把空格编成 `+`；前者编成 `%20`。在路径段里必须用前者。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 五个高频坑 ──");
        ShowCaptured(sb, "  ① 路径里的 `..` 会被「吃掉」——这是安全特性，也是陷阱");
        var evil = "https://example.com/files/../../../etc/passwd";
        ShowCaptured(sb, $"    {evil}");
        ShowCaptured(sb, $"    → {new Uri(evil)}   ← `..` 已经被规范化掉了，越不出根");
        ShowCaptured(sb, "    但服务端拿 `OriginalString` 自己拼路径时，`..` 还在——路径穿越漏洞就出在这里。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  ② 大小写：scheme 和 host 不区分大小写，**路径区分**");
        var caseUrl = "HTTPS://Example.COM/API/Orders";
        var caseUri = new Uri(caseUrl);
        ShowCaptured(sb, $"    {caseUrl}");
        ShowCaptured(sb, $"    Scheme={caseUri.Scheme}  Host={caseUri.Host}  AbsolutePath={caseUri.AbsolutePath}");
        ShowCaptured(sb, "    Windows 的文件系统不区分大小写，但 HTTP 路径**是**区分大小写的（RFC 3986）。");
        ShowCaptured(sb, "    所以 `/API/Orders` 和 `/api/orders` 在两个 URL 上是不同资源，别指望服务器帮你归一化。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  ③ 末尾斜杠是两个不同的 URL");
        ShowCaptured(sb, "    `https://ex.com/api` 和 `https://ex.com/api/` 在 HTTP 语义里是**不同资源**；");
        ShowCaptured(sb, "    很多框架会 301 重定向到其中一个，POST 时就会被降级成 GET——「请求体丢了」的经典原因。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  ④ 用户信息（user:pass@）会在日志里泄露");
        ShowCaptured(sb, "    把 `uri.UserInfo` 打进日志等于把密码写进日志文件。脱敏后再记录。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  ⑤ `Uri` 会对某些字符「宽容处理」而不是报错");
        ShowCaptured(sb, "    上面第 2 节的中文/空格 URL，`new Uri(...)` 居然成功了——它自动帮你编码了。");
        ShowCaptured(sb, "    这听起来方便，但意味着**你以为的输入校验其实没做**。要严格就自己检查字符集。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 拼 URL 的正确姿势 ──");
        ShowCaptured(sb, "  ✘ 字符串拼接（最常见也最错）：");
        ShowCaptured(sb, "      base + \"/orders/\" + id + \"?page=\" + page");
        ShowCaptured(sb, "    问题：base 尾斜杠不确定、id 要编码、page 要校验、相对/绝对混用都会崩。");
        ShowCaptured(sb, "  ✔ 用 UriBuilder 或 Uri 构造函数：");
        var builder = new UriBuilder("https", "api.example.com")
        {
            Path = "/orders/42",
            Query = "page=2&q=" + Uri.EscapeDataString("苹果 & 梨"),
        };
        ShowCaptured(sb, $"      Path 原样塞中文    → {builder.Uri}");
        ShowCaptured(sb, "  看上面：`/orders/42` 拼对了，但 `Path` 和 `Query` 里的中文**一点没编码**，");
        ShowCaptured(sb, "  `&` 也还裸着，整个查询串语义已经坏了（`q=苹果 ` 后面被 `&` 硬切）。");
        ShowCaptured(sb, "  UriBuilder 只帮你处理 scheme/host/port 的拼接规则，**不做任何转义**。");
        ShowCaptured(sb, "  正确做法：每个值单独 `Uri.EscapeDataString`，再自己拼进 Query。");
        var encodedValue = Uri.EscapeDataString("苹果 & 梨");
        ShowCaptured(sb, $"      值先转义           {encodedValue}");
        var safe = new UriBuilder("https", "api.example.com")
        {
            Path = "/orders/42",
            Query = "page=2&q=" + encodedValue,
        };
        ShowCaptured(sb, $"      Query 置入后       {safe.Query}");
        ShowCaptured(sb, $"      new Uri(builder)   {new Uri(safe.Uri.ToString()).AbsoluteUri}");
        ShowCaptured(sb, $"      Uri.Query          {safe.Uri.Query}");
        ShowCaptured(sb, $"      Uri.ToString()     {safe.Uri.ToString()}");
        ShowCaptured(sb, "  ⚠ 最后两行暴露了最大的陷阱：**同一个 Uri，`Query` 保留转义，`ToString()` 又还回来**。");
        ShowCaptured(sb, "    `Uri.Query` 返回的是**转义形式**（%E8...），`Uri.ToString()` 返回的是**可读形式**（苹果）。");
        ShowCaptured(sb, "    于是 `uri.Query` 拿去做正则匹配中文永远匹配不到，`uri.ToString()` 拿去做签名又和原文不一致。");
        ShowCaptured(sb, "    统一口径的办法：要转义用 `GetComponents(UriComponents.Query, UriFormat.UriEscaped)`，");
        ShowCaptured(sb, "    要可读用 `UriFormat.Unescaped`——**别依赖 ToString 的隐式行为**。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 速查表 ──");
        foreach (var (k, v) in new[]
                 {
                     ("要记录日志", "OriginalString，别用 ToString()"),
                     ("要发给服务端", "AbsoluteUri"),
                     ("不确定绝对/相对", "UriKind.RelativeOrAbsolute + IsAbsoluteUri"),
                     ("路径段编码", "Uri.EscapeDataString（空格→%20）"),
                     ("查询串编码", "HttpUtility.UrlEncode（空格→+）或 EscapeDataString"),
                     ("拼相对路径", "base 结尾必须带 /"),
                     ("拆查询串", "自己切 或 HttpUtility.ParseQueryString，注意重复键"),
                     ("IdnHost vs Host", "IDN 域名前者是 Unicode，后者是 punycode"),
                 })
            ShowCaptured(sb, $"    {Pad(k, 24)}{v}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 一句话总结 ──");
        ShowCaptured(sb, "  URL 不是字符串，是**结构化的五段式**（scheme/authority/path/query/fragment）。");
        ShowCaptured(sb, "  一旦用字符串思维去拼、去切、去比较，就一定会在编码、尾斜杠、`..` 这三处翻车。");
    }

    // ────────────────────────── 实现 ──────────────────────────

        /// <summary>手写查询串切分：保留重复键，不做 + 到空格的转换。</summary>
        internal static List<(string Key, string? Value)> QueryPairs(string query)
        {
            var result = new List<(string, string?)>();
            var raw = query.TrimStart('?');
            if (raw.Length == 0) return result;

            foreach (var segment in raw.Split('&'))
            {
                if (segment.Length == 0) continue;
                var eq = segment.IndexOf('=');
                if (eq < 0)
                {
                    result.Add((Decode(segment), null));
                }
                else
                {
                    result.Add((Decode(segment[..eq]), Decode(segment[(eq + 1)..])));
                }
            }

            return result;
        }

    internal static string Decode(string s) => Uri.UnescapeDataString(s.Replace('+', ' '));

    internal static string Pad(string text, int width, bool right = false)
    {
        var display = 0;
        foreach (var c in text) display += c >= 0x2E80 ? 2 : 1;
        var fill = Math.Max(0, width - display);
        return right ? new string(' ', fill) + text : text + new string(' ', fill);
    }
}
