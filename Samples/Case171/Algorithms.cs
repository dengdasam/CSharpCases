using System.Net;
using System.Net.Sockets;
using System.Text;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 171 题 · IP 地址处理
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case171;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case171
{
    public static void Run()
    {
        var sb = new StringBuilder();

        ShowCaptured(sb, "── 1. 解析：IPAddress.Parse 比你想的宽松得多 ──");
        var samples = new[]
        {
            "192.168.1.1",
            "1",
            "127.1",
            "10",
            "0x7f.1",
            "192.168.1.256",
            "192.168.1",
            "::1",
            "2001:db8::1",
            "::ffff:192.168.1.1",
            "fe80::1%12",
            "not-an-ip",
        };
        ShowCaptured(sb, $"    {Pad("输入", 24)}{Pad("Parse 结果", 32)}{Pad("族", 10)}结论");
        foreach (var sample in samples)
        {
            var ok = IPAddress.TryParse(sample, out var ip);
            var text = ok ? ip!.ToString() : "—";
            var family = ok ? (ip!.AddressFamily == AddressFamily.InterNetwork ? "v4" : "v6") : "—";
            var verdict = !ok ? "✘ 拒绝" : LooksCanonical(sample, ip!) ? "✔ 正常" : "⚠ 被自动补全/改写";
            ShowCaptured(sb, $"    {Pad(sample, 24)}{Pad(text, 32)}{Pad(family, 10)}{verdict}");
        }
        ShowCaptured(sb, "  看清楚这几行：");
        ShowCaptured(sb, "    · `\"1\"` → `0.0.0.1`，`\"127.1\"` → `127.0.0.1`，`\"0x7f.1\"` → `127.0.0.1`");
        ShowCaptured(sb, "      这是**历史遗留**：Windows 的 inet_addr 就支持简写和十六进制，.NET 照搬了。");
        ShowCaptured(sb, "      注意补全方向：`192.168.1` 补的是**中间**的 0（→ 192.168.0.1），不是末尾的 1。");
        ShowCaptured(sb, "    · `\"192.168.1.256\"` → 拒绝（每段必须 ≤255）；而 `\"192.168.1\"` 能过，是因为被补全了。");
        ShowCaptured(sb, "    · `\"not-an-ip\"` → 拒绝，说明它至少不会瞎认。");
        ShowCaptured(sb, "  ⚠ 所以「IPAddress.TryParse 成功」**不能**当作「用户输入合法」。");
        ShowCaptured(sb, "    要严格校验，用 `IPAddress.TryParse` + 回比 `ToString()`，或直接手写四段校验。");

        ShowCaptured(sb);
        ShowCaptured(sb, "  严格校验的正确写法：");
        var strictSamples = new[] { "192.168.1.1", "1", "192.168.01.1", "255.255.255.255", "192.168.1.1 " };
        foreach (var sample in strictSamples)
        {
            var strict = IsStrictIPv4(sample, out var reason);
            ShowCaptured(sb, $"    {Pad($"\"{sample}\"", 22)}{(strict ? "✔ 通过" : "✘ 拒绝")}  {reason}");
        }
        ShowCaptured(sb, "  注意 `192.168.01.1` 也被拒——前导零在旧实现里意味着八进制，是个经典坑。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. IPv4 与 IPv6 的表示差异 ──");
        var v4 = IPAddress.Parse("192.168.1.100");
        var v6 = IPAddress.Parse("2001:0db8:0000:0000:0000:ff00:0042:8329");
        ShowCaptured(sb, $"    v4 原文      192.168.1.100");
        ShowCaptured(sb, $"    v4 ToString  {v4}");
        ShowCaptured(sb, $"    v6 原文      2001:0db8:0000:0000:0000:ff00:0042:8329（39 字符，带全零）");
        ShowCaptured(sb, $"    v6 ToString  {v6}   ← 自动压缩了连续 0 组");
        ShowCaptured(sb, $"    两者字节数  v4 = {v4.GetAddressBytes().Length} 字节，v6 = {v6.GetAddressBytes().Length} 字节");
        ShowCaptured(sb, "  IPv6 的 `::` 压缩规则（RFC 5952）：**只压缩最长的一段连续零组，且只压一次**。");
        ShowCaptured(sb, "  所以同一个地址可能有多种合法写法，比较时必须比**字节**而不是比字符串。");

        ShowCaptured(sb);
        ShowCaptured(sb, "  映射地址（IPv4-mapped IPv6）是最大的混淆源：");
        var mapped = IPAddress.Parse("::ffff:192.168.1.1");
        var plain = IPAddress.Parse("192.168.1.1");
        ShowCaptured(sb, $"    ::ffff:192.168.1.1 → Family={mapped.AddressFamily}, ToString={mapped}");
        ShowCaptured(sb, $"    192.168.1.1        → Family={plain.AddressFamily}, ToString={plain}");
        ShowCaptured(sb, $"    mapped.Equals(plain)        = {mapped.Equals(plain)}   ← 不相等！");
        ShowCaptured(sb, $"    mapped.IsIPv4MappedToIPv6   = {mapped.IsIPv4MappedToIPv6}");
        ShowCaptured(sb, $"    mapped.MapToIPv4()          = {mapped.MapToIPv4()}");
        ShowCaptured(sb, $"    MapToIPv4().Equals(plain)   = {mapped.MapToIPv4().Equals(plain)}   ← 映射后才相等");
        var loopMapped = IPAddress.IsLoopback(IPAddress.Parse("::ffff:127.0.0.1"));
        var loopV4 = IPAddress.IsLoopback(IPAddress.Parse("127.0.0.1"));
        ShowCaptured(sb, $"    两者 IsLoopback：{loopMapped} / {loopV4}   ← 回环判定**认得**映射形式，Equals 却不认");
        ShowCaptured(sb, "  ⚠ 这是 IPv6 环境的经典 bug：日志里是 `::ffff:192.168.1.1`，黑名单里是 `192.168.1.1`，");
        ShowCaptured(sb, "    字符串比不上、Equals 也比不上，拦截就失效了。**统一 MapToIPv4() 再比**。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 六种特殊地址判定 ──");
        var specials = new[]
        {
            "127.0.0.1", "::1", "10.1.2.3", "172.16.5.4", "192.168.1.1",
            "169.254.1.1", "224.0.0.1", "255.255.255.255", "8.8.8.8", "100.64.0.1",
        };
        ShowCaptured(sb, $"    {Pad("地址", 18)}{Pad("回环", 8)}{Pad("内网", 8)}{Pad("链路本地", 12)}{Pad("组播", 8)}{Pad("说明", 0)}");
        foreach (var s in specials)
        {
            var ip = IPAddress.Parse(s);
            ShowCaptured(sb, $"    {Pad(s, 18)}{Pad(IPAddress.IsLoopback(ip) ? "✔" : "", 8)}{Pad(IsPrivate(ip) ? "✔" : "", 8)}" +
                $"{Pad(IsLinkLocal(ip) ? "✔" : "", 12)}{Pad(ip.IsIPv6Multicast || IsMulticastV4(ip) ? "✔" : "", 8)}{Describe(ip)}");
        }
        ShowCaptured(sb, "  注意 `100.64.0.1`（运营商级 NAT / CGNAT 段）——它不是 RFC1918 私有地址，");
        ShowCaptured(sb, "  但公网上不可路由，绝大多数「内网判定」代码漏了它。");
        ShowCaptured(sb, "  完整私有/保留段（IPv4）：");
        foreach (var (cidr, use) in new[]
                 {
                     ("10.0.0.0/8", "RFC1918 A 类私有"),
                     ("172.16.0.0/12", "RFC1918 B 类私有（172.16~172.31）"),
                     ("192.168.0.0/16", "RFC1918 C 类私有"),
                     ("100.64.0.0/10", "RFC6598 CGNAT（运营商 NAT）"),
                     ("127.0.0.0/8", "回环，整段都是本机"),
                     ("169.254.0.0/16", "链路本地（APIPA，DHCP 失败时自配）"),
                     ("0.0.0.0/8", "「本网络」，常作监听地址"),
                     ("224.0.0.0/4", "组播"),
                     ("240.0.0.0/4", "保留（含广播 255.255.255.255）"),
                 })
            ShowCaptured(sb, $"    {Pad(cidr, 20)}{use}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. CIDR：网段判定的正确算法 ──");
        var checks = new (string Ip, string Cidr)[]
        {
            ("192.168.1.100", "192.168.1.0/24"),
            ("192.168.2.100", "192.168.1.0/24"),
            ("192.168.1.100", "192.168.0.0/16"),
            ("10.1.2.3", "10.0.0.0/8"),
            ("10.1.2.3", "10.0.0.0/12"),
            ("172.31.255.255", "172.16.0.0/12"),
            ("172.32.0.1", "172.16.0.0/12"),
        };
        ShowCaptured(sb, $"    {Pad("IP", 20)}{Pad("网段", 20)}{Pad("是否属于", 12)}手算依据");
        foreach (var (ipStr, cidr) in checks)
        {
            var inside = IsInCidr(ipStr, cidr);
            ShowCaptured(sb, $"    {Pad(ipStr, 20)}{Pad(cidr, 20)}{Pad(inside ? "✔ 是" : "✘ 否", 12)}{CidrHint(ipStr, cidr)}");
        }
        ShowCaptured(sb);
        ShowCaptured(sb, "  算法只有三步，但必须用**位运算**而不是字符串前缀：");
        ShowCaptured(sb, "    ① 取网络地址的网络部分（前 prefix 位），后面的位清 0；");
        ShowCaptured(sb, "    ② 对 IP 做同样的掩码；");
        ShowCaptured(sb, "    ③ 比掩码后的 32 位整数是否相等。");
        ShowCaptured(sb, "  ⚠ 反例：`\"192.168.1.100\".StartsWith(\"192.168.1\")` 看着能过，");
        ShowCaptured(sb, "    但 `192.168.10.5` 也 StartsWith(\"192.168.1\")——**字符串前缀不是网段**。");

        ShowCaptured(sb);
        ShowCaptured(sb, "  网段的五个成分，一次看全：");
        foreach (var cidr in new[] { "192.168.1.0/24", "10.0.0.0/8", "172.16.0.0/12", "0.0.0.0/0", "192.168.1.7/24" })
        {
            var (network, broadcast, first, last, total, prefix) = DescribeCidr(cidr);
            ShowCaptured(sb, $"    {Pad(cidr, 20)}网段 {Pad(network, 16)}广播 {Pad(broadcast, 16)}可用 {first}~{last}  共 {total:N0} 个（/{prefix}）");
        }
        ShowCaptured(sb, "  ⚠ 注意 `192.168.1.7/24` 这种**主机位不为零**的写法：它是合法的输入，");
        ShowCaptured(sb, "    但**网段**是 192.168.1.0。很多解析器直接拒了，其实应该归一化再算。");
        ShowCaptured(sb, "    另外 /31（点对点）和 /32（单主机）按 RFC 3021 没有「网络/广播」之分，");
        ShowCaptured(sb, "    「可用数 = 总数 - 2」的公式在这里会算出 -1 / 0，必须特判。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 内置 API 的能力边界 ──");
        ShowCaptured(sb, "  `IPAddress` 自带的成员其实**非常少**：");
        var apiProbe = new (string Name, Func<string> Probe)[]
        {
            ("IPAddress.IsLoopback(x)", () => IPAddress.IsLoopback(IPAddress.Loopback).ToString()),
            ("IsIPv6LinkLocal", () => IPAddress.IPv6Loopback.IsIPv6LinkLocal.ToString()),
            ("IsIPv6SiteLocal", () => IPAddress.IPv6Loopback.IsIPv6SiteLocal.ToString()),
            ("IsIPv4MappedToIPv6", () => IPAddress.Parse("::ffff:1.2.3.4").IsIPv4MappedToIPv6.ToString()),
            ("MapToIPv4()", () => IPAddress.Parse("::ffff:1.2.3.4").MapToIPv4().ToString()),
            ("GetAddressBytes().Length", () => IPAddress.Parse("::1").GetAddressBytes().Length.ToString()),
        };
        foreach (var (name, probe) in apiProbe)
        {
            string output;
            try { output = probe(); } catch (Exception ex) { output = $"[抛] {ex.GetType().Name}"; }
            ShowCaptured(sb, $"    {Pad(name, 28)}{output}");
        }
        ShowCaptured(sb, "  想找 `IsInSameNetwork` / `IsInSubnet` / `GetNetworkAddress`？——**没有**。");
        ShowCaptured(sb, "  `IsInSameNetwork` 是 .NET 8 才加入的方法，而且语义是「两个地址是否同一子网」，");
        ShowCaptured(sb, "  不是「这个地址是否属于某网段」。本机 SDK 上直接编译不过（CS1061）。");
        ShowCaptured(sb, "  结论：CIDR 相关的活，**标准库帮不上，自己写的那套（第 4 节）才是必需品**。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 端口与端点 ──");
        var endpoints = new[]
        {
            "127.0.0.1:8080", "[::1]:8080", "http://example.com:8080/api", "example.com:443",
        };
        ShowCaptured(sb, $"    {Pad("输入", 34)}{Pad("TryParse 结果", 24)}说明");
        foreach (var s in endpoints)
        {
            var parsed = TryParseEndpoint(s);
            ShowCaptured(sb, $"    {Pad(s, 34)}{Pad(parsed, 24)}{(parsed.StartsWith("[") ? "需要方括号" : parsed == "—" ? "不是纯端点" : "直接可解析")}");
        }
        ShowCaptured(sb, "  IPv6 带端口的**唯一**合法写法是 `[::1]:8080`——必须加方括号。");
        ShowCaptured(sb, "  原因是冒号已经是 IPv6 地址的分隔符，不加括号无法切分「地址」和「端口」。");
        ShowCaptured(sb, "  这也意味着：写日志、拼 URL、读配置文件时，IPv6 的方括号**不能省**。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 一个真实场景：判断客户端是否来自内网 ──");
        var visitors = new[]
        {
            "203.0.113.5", "10.0.0.1", "::ffff:172.16.0.9", "100.64.0.1",
            "::1", "192.168.99.99", "8.8.8.8",
        };
        var rules = new[]
        {
            "10.0.0.0/8", "172.16.0.0/12", "192.168.0.0/16",
            "127.0.0.0/8", "100.64.0.0/10", "169.254.0.0/16",
            "::1/128", "fc00::/7", "fe80::/10",
        };
        ShowCaptured(sb, $"    {Pad("来访 IP", 22)}{Pad("判定", 10)}命中规则");
        foreach (var visitor in visitors)
        {
            var hit = rules.FirstOrDefault(r => IsInCidr(visitor, r));
            ShowCaptured(sb, $"    {Pad(visitor, 22)}{Pad(hit is null ? "外网" : "内网", 10)}{hit ?? "—"}");
        }
        ShowCaptured(sb, "  注意 `::ffff:172.16.0.9` 被判为内网——因为我在判定前统一做了 `MapToIPv4()`。");
        ShowCaptured(sb, "  不做这一步它会漏掉，这正是第 2 节那个坑的实战后果。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 五个坑速查 ──");
        foreach (var (k, v) in new[]
                 {
                     ("IPAddress.Parse(\"1\") 成功", "宽松解析，不能当合法性校验"),
                     ("IPv6 地址字符串有多种写法", "要比较就比 GetAddressBytes()"),
                     ("::ffff:x.x.x.x 与 x.x.x.x 不等", "先 MapToIPv4() 再比"),
                     ("字符串前缀判网段", "192.168.1 前缀会误伤 192.168.10.x"),
                     ("IPv6 + 端口不加方括号", "解析失败或被切错，拼接时必须加 []"),
                 })
        {
            ShowCaptured(sb, $"    · {Pad(k, 36)}{v}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 一句话总结 ──");
        ShowCaptured(sb, "  IP 可以用字符串表示，但**绝不能用字符串思考**。");
        ShowCaptured(sb, "  解析要严、比较要比字节、网段要算位、IPv6 要记得映射——四件事各是一个独立的坑。");
    }

    // ────────────────────────── 实现 ──────────────────────────

        /// <summary>严格 IPv4 校验：四段、每段 0~255、不许前导零、不许空白。</summary>
        internal static bool IsStrictIPv4(string input, out string reason)
        {
            reason = "";
            if (input.Length == 0) { reason = "空字符串"; return false; }
            if (input.Trim() != input) { reason = "含首尾空白"; return false; }

            var parts = input.Split('.');
            if (parts.Length != 4) { reason = $"段数 {parts.Length} ≠ 4（IPAddress.Parse 会自动补全 0）"; return false; }

            foreach (var part in parts)
            {
                if (part.Length == 0) { reason = "存在空段"; return false; }
                if (part.Length > 1 && part[0] == '0') { reason = $"前导零「{part}」（旧实现视为八进制）"; return false; }
                if (!part.All(char.IsAsciiDigit)) { reason = $"非数字段「{part}」"; return false; }
                if (!int.TryParse(part, out var value) || value > 255) { reason = $"段值超界「{part}」"; return false; }
            }

            reason = "四段均在 0~255，无前导零";
            return true;
        }

    internal static bool LooksCanonical(string input, IPAddress ip) =>
            ip.AddressFamily == AddressFamily.InterNetwork
                ? input == ip.ToString()
                : true;

    internal static uint ToUInt32(IPAddress ip)
    {
        var bytes = ip.MapToIPv4().GetAddressBytes();
        return (uint)bytes[0] << 24 | (uint)bytes[1] << 16 | (uint)bytes[2] << 8 | bytes[3];
    }

    /// <summary>CIDR 包含判定。IPv6 走 128 位逐字节比较。</summary>
        internal static bool IsInCidr(string ipText, string cidr)
        {
            var slash = cidr.IndexOf('/');
            if (slash < 0) return IPAddress.TryParse(ipText, out var only) && IPAddress.TryParse(cidr, out var target) &&
                               only.MapToIPv4().Equals(target.MapToIPv4());

            if (!IPAddress.TryParse(cidr[..slash], out var network)) return false;
            if (!IPAddress.TryParse(ipText, out var ip)) return false;
            if (!int.TryParse(cidr[(slash + 1)..], out var prefix)) return false;

            // IPv4-mapped 统一降级
            if (ip.AddressFamily == AddressFamily.InterNetworkV6 && ip.IsIPv4MappedToIPv6)
                ip = ip.MapToIPv4();
            if (network.AddressFamily == AddressFamily.InterNetworkV6 && network.IsIPv4MappedToIPv6)
                network = network.MapToIPv4();

            if (ip.AddressFamily != network.AddressFamily) return false;

            var ipBytes = ip.GetAddressBytes();
            var netBytes = network.GetAddressBytes();
            var maxBits = ipBytes.Length * 8;
            if (prefix < 0 || prefix > maxBits) return false;

            var fullBytes = prefix / 8;
            var remainBits = prefix % 8;

            for (var i = 0; i < fullBytes; i++)
                if (ipBytes[i] != netBytes[i]) return false;

            if (remainBits > 0)
            {
                var mask = (byte)(0xFF << (8 - remainBits));
                if ((ipBytes[fullBytes] & mask) != (netBytes[fullBytes] & mask)) return false;
            }

            return true;
        }

    internal static (string Network, string Broadcast, string First, string Last, long Total, int Prefix) DescribeCidr(string cidr)
        {
            var slash = cidr.IndexOf('/');
            var prefix = int.Parse(cidr[(slash + 1)..]);
            var raw = ToUInt32(IPAddress.Parse(cidr[..slash]));

            var mask = prefix == 0 ? 0u : uint.MaxValue << (32 - prefix);
            var network = raw & mask;
            var broadcast = network | ~mask;
            var total = (long)(broadcast - network) + 1;

            // /31 与 /32 特判（RFC 3021）
            var first = total <= 2 ? network : network + 1;
            var last = total <= 2 ? broadcast : broadcast - 1;

            return (FromUInt32(network).ToString(), FromUInt32(broadcast).ToString(),
                FromUInt32(first).ToString(), FromUInt32(last).ToString(), total, prefix);
        }

    internal static IPAddress FromUInt32(uint value) =>
            new(new[] { (byte)(value >> 24), (byte)(value >> 16), (byte)(value >> 8), (byte)value }

    );

    internal static bool IsPrivate(IPAddress ip)
    {
        if (ip.AddressFamily == AddressFamily.InterNetworkV6)
            return ip.IsIPv6LinkLocal || ip.IsIPv6SiteLocal
                   || IsInCidr(ip.ToString(), "fc00::/7")
                   || ip.Equals(IPAddress.Loopback) || ip.Equals(IPAddress.IPv6Loopback);

        var v = ToUInt32(ip);
        return (v & 0xFF000000) == 0x0A000000          // 10/8
               || (v & 0xFFF00000) == 0xAC100000       // 172.16/12
               || (v & 0xFFFF0000) == 0xC0A80000       // 192.168/16
               || (v & 0xFFC00000) == 0x64400000       // 100.64/10 CGNAT
               || (v & 0xFF000000) == 0x7F000000;      // 127/8
    }

    internal static bool IsLinkLocal(IPAddress ip) =>
            ip.AddressFamily == AddressFamily.InterNetworkV6
                ? ip.IsIPv6LinkLocal
                : (ToUInt32(ip) & 0xFFFF0000) == 0xA9FE0000;

    internal static bool IsMulticastV4(IPAddress ip) =>
        ip.AddressFamily == AddressFamily.InterNetwork && (ToUInt32(ip) & 0xF0000000) == 0xE0000000;

    internal static string Describe(IPAddress ip)
    {
        if (ip.Equals(IPAddress.Any) || ip.Equals(IPAddress.IPv6Any)) return "「本机所有网卡」，常作监听地址";
        if (IPAddress.IsLoopback(ip)) return "回环，仅本机可达";
        if (ip.Equals(IPAddress.Broadcast)) return "受限广播";
        if (ip.AddressFamily == AddressFamily.InterNetworkV6)
        {
            if (ip.IsIPv6LinkLocal) return "IPv6 链路本地（自动配置）";
            if (IsInCidr(ip.ToString(), "fc00::/7")) return "IPv6 唯一本地（ULA，等价私有）";
            if (ip.IsIPv6Multicast) return "IPv6 组播";
            return "普通 IPv6";
        }
        if (IsMulticastV4(ip)) return "IPv4 组播";
        if (IsLinkLocal(ip)) return "链路本地（APIPA）";
        if ((ToUInt32(ip) & 0xFFC00000) == 0x64400000) return "CGNAT，公网不可路由";
        if (IsPrivate(ip)) return "RFC1918 私有";
        return "公网地址";
    }

    internal static string CidrHint(string ipStr, string cidr)
        {
            var slash = cidr.IndexOf('/');
            var prefix = int.Parse(cidr[(slash + 1)..]);
            var ip = ToUInt32(IPAddress.Parse(ipStr));
            var net = ToUInt32(IPAddress.Parse(cidr[..slash]));
            var mask = prefix == 0 ? 0u : uint.MaxValue << (32 - prefix);
            var ipNet = FromUInt32(ip & mask).ToString();
            var cidrNet = FromUInt32(net & mask).ToString();
            return ipNet == cidrNet ? $"掩码后同为 {ipNet}" : $"掩码后 {ipNet} ≠ {cidrNet}";
        }

    internal static string TryParseEndpoint(string input)
        {
            if (IPEndPoint.TryParse(input, out var ep)) return ep.ToString();
            return "—";
        }

    internal static string Pad(string text, int width, bool right = false)
        {
            var display = 0;
            foreach (var c in text) display += c >= 0x2E80 ? 2 : 1;
            var fill = Math.Max(0, width - display);
            return right ? new string(' ', fill) + text : text + new string(' ', fill);
        }
}
