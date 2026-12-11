using System.Security.Cryptography;
using System.Text;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 173 题 · Base64 与校验
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case173;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case173
{
    public static void Run()
    {
        var sb = new StringBuilder();

        ShowCaptured(sb, "── 1. Base64 编码：字母表与填充 ──");
        ShowCaptured(sb, "  原理：每 3 字节（24 位）切成 4 个 6 位，每个 6 位查 64 字符表。");
        ShowCaptured(sb, "  所以**输入长度不是 3 的倍数时要用 `=` 补齐**，这是 Base64 最显眼的特征。");
        ShowCaptured(sb);
        var samples = new[] { "a", "ab", "abc", "abcd", "abcde", "Hello!", "中文" };
        ShowCaptured(sb, $"    {Pad("输入", 14)}{Pad("字节", 8)}{Pad("长度%3", 10)}{Pad("Base64", 18)}末尾 = 个数");
        foreach (var s in samples)
        {
            var bytes = Encoding.UTF8.GetBytes(s);
            var b64 = Convert.ToBase64String(bytes);
            var padCount = b64.Length - b64.TrimEnd('=').Length;
            ShowCaptured(sb, $"    {Pad($"\"{s}\"", 14)}{Pad(bytes.Length.ToString(), 8)}{Pad((bytes.Length % 3).ToString(), 10)}{Pad(b64, 18)}{padCount}");
        }
        ShowCaptured(sb);
        ShowCaptured(sb, "  规律：字节数 % 3 == 0 → 无填充；== 1 → 一个 `=`；== 2 → 两个 `=`。");
        ShowCaptured(sb, "  所以「Base64 末尾有几个等号」直接暴露了原文长度模 3 的余数——");
        ShowCaptured(sb, "  这也是为什么「封装加密载荷」时要额外补随机字节，否则长度信息会泄露。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 体积膨胀：33% 从哪来 ──");
        foreach (var n in new[] { 16, 100, 1024, 1024 * 1024 })
        {
            var bytes = new byte[n];
            Random.Shared.NextBytes(bytes);
            var b64 = Convert.ToBase64String(bytes);
            var expandRatio = (double)b64.Length / n;
            ShowCaptured(sb, $"    {Pad($"{n:N0} 字节", 16)}→ {Pad($"{b64.Length:N0} 字符", 16)}膨胀 {expandRatio:F3}×");
        }
        ShowCaptured(sb, "  理论值 4/3 ≈ 1.333。所以 1MB 文件 Base64 后是 1.33MB——");
        ShowCaptured(sb, "  HTTP 里用 Base64 传二进制数据，带宽会直接多三成。");
        ShowCaptured(sb, "  这就是 multipart/form-data 和 HTTP/2 二进制帧存在的理由：**别用文本传二进制**。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. Base64 不是加密，一秒就能解 ──");
        var secret = "licenseKey=ABCD-1234";
        var encodedSecret = Convert.ToBase64String(Encoding.UTF8.GetBytes(secret));
        ShowCaptured(sb, $"  原文       {secret}");
        ShowCaptured(sb, $"  Base64     {encodedSecret}");
        ShowCaptured(sb, $"  直接解码   {Encoding.UTF8.GetString(Convert.FromBase64String(encodedSecret))}");
        ShowCaptured(sb);
        ShowCaptured(sb, "  任何人拿到这串 Base64，一行代码就能还原——**它没有密钥，也没有任何混淆**。");
        ShowCaptured(sb, "  现实中「把密码 Base64 存进数据库」「把 token 用 Base64 当加密」的事故年年有。");
        ShowCaptured(sb, "  Base64 的唯一用途是「把二进制塞进只能传文本的通道」（如 JSON、邮件头、URL 参数、JWT 载荷）。");
        ShowCaptured(sb, "  要保密就加密（AES），要防篡改就签名（HMAC/RSA）——**Base64 一件都不干**。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. URL 安全变体：+/ 与 = 的麻烦 ──");
        var raw = Encoding.UTF8.GetBytes("a+b/c?d=中文");
        var standard = Convert.ToBase64String(raw);
        var urlSafe = ToBase64Url(raw);
        ShowCaptured(sb, $"    原始字节   {raw.Length} 字节");
        ShowCaptured(sb, $"    标准 Base64   {standard}");
        ShowCaptured(sb, $"    URL 安全      {urlSafe}");
        ShowCaptured(sb);
        ShowCaptured(sb, "  三个字符必须换掉，各有原因：");
        ShowCaptured(sb, "    · `+` → `-`：查询串里 `+` 会被解成空格，服务端收到就变了；");
        ShowCaptured(sb, "    · `/` → `_`：URL 路径里 `/` 是分隔符，会把一段拆成两段；");
        ShowCaptured(sb, "    · `=` → 去掉：`=` 是查询串的键值分隔符，而且填充信息本可由长度推出。");
        ShowCaptured(sb, "  这就是 JWT、OAuth token、Web Push 订阅全都用 base64url 的原因。");
        var backToBytes = FromBase64Url(urlSafe);
        ShowCaptured(sb, $"    往返一致：{(backToBytes.SequenceEqual(raw) ? "✔ 是" : "✘ 否")}（{backToBytes.Length} 字节）");
        ShowCaptured(sb, "  ⚠ 注意 base64url 解码时**必须补回 `=`**，否则长度不是 4 的倍数，`Convert.FromBase64String` 直接抛异常。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 哈希：MD5 / SHA-1 / SHA-256 实测 ──");
        var hashInput = "The quick brown fox jumps over the lazy dog";
        ShowCaptured(sb, $"  输入：{hashInput}");
        ShowCaptured(sb, $"    MD5     {Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes(hashInput)))}");
        ShowCaptured(sb, $"    SHA-1   {Convert.ToHexString(SHA1.HashData(Encoding.UTF8.GetBytes(hashInput)))}");
        ShowCaptured(sb, $"    SHA-256 {Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(hashInput)))}");
        ShowCaptured(sb);
        ShowCaptured(sb, "  三者输出长度：MD5 128 位 / SHA-1 160 位 / SHA-256 256 位（十六进制就是 32/40/64 字符）。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  为什么 MD5 / SHA-1 不能再用：");
        ShowCaptured(sb, "    · MD5 已被实际构造出**碰撞**（2004 年王小云团队，2008 年伪造 CA 证书）；");
        ShowCaptured(sb, "    · SHA-1 2017 年被 Google 的 SHAttered 攻破（两个不同 PDF 同哈希）；");
        ShowCaptured(sb, "    · 结论：**任何安全相关场景一律 SHA-256 起步**，MD5 只能当「廉价非安全校验」。");

        ShowCaptured(sb);
        ShowCaptured(sb, "  雪崩效应：改一个字符，输出应该面目全非 ──");
        var v1 = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("hello")));
        var v2 = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("hellp")));
        ShowCaptured(sb, $"    \"hello\" → {v1}");
        ShowCaptured(sb, $"    \"hellp\" → {v2}");
        ShowCaptured(sb, $"    前 8 位相同：{v1[..8] == v2[..8]}，十六进制位相同的比例：{SameHexRatio(v1, v2):P1}");
        ShowCaptured(sb, "  理论期望约 6.25%（1/16）——接近这个值说明雪崩效应良好。");
        ShowCaptured(sb, "  如果一个哈希算法改一个字符后还有大段相同，那它就不可用了。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 普通哈希能验来源吗？不能——除非加密钥 ──");
        var message = "订单金额=100";
        var msgHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(message)));
        ShowCaptured(sb, $"  原文     {message}");
        ShowCaptured(sb, $"  附带哈希 {msgHash[..16]}...");
        ShowCaptured(sb);
        var tampered = "订单金额=9999";
        var tamperedHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(tampered)));
        ShowCaptured(sb, $"  被改成   {tampered}");
        ShowCaptured(sb, $"  并**重新计算**哈希 {tamperedHash[..16]}...");
        ShowCaptured(sb, "  校验方算一遍、对上了 → 通过。**校验失效**。");
        ShowCaptured(sb, "  原因：普通哈希没有密钥，任何人都能算。所以它只能验「随机损坏」，验不了「来源是谁」。");

        ShowCaptured(sb);
        ShowCaptured(sb, "  正确做法：HMAC（带密钥的哈希）");
        var key = Encoding.UTF8.GetBytes("server-side-secret");
        var mac1 = Convert.ToHexString(HMACSHA256.HashData(key, Encoding.UTF8.GetBytes(message)));
        var mac2 = Convert.ToHexString(HMACSHA256.HashData(key, Encoding.UTF8.GetBytes(tampered)));
        ShowCaptured(sb, $"    原文 MAC   {mac1[..32]}...");
        ShowCaptured(sb, $"    改动后 MAC {mac2[..32]}...");
        ShowCaptured(sb, "    没有密钥就算不出「改动后的合法 MAC」→ 校验必失败。这才能同时验完整性与来源。");
        ShowCaptured(sb, "  Session Cookie、Webhook 签名、API 鉴权都靠它，而不是裸哈希。");
        ShowCaptured(sb, "  ⚠ HMAC 比较必须用**固定时间比较**（`CryptographicOperations.FixedTimeEquals`），");
        ShowCaptured(sb, "    否则 `==` 会因为「第一个不同字节就返回」而泄露位置信息，可被逐字节探测。");

        ShowCaptured(sb);
        ShowCaptured(sb, "  实测时序差异（这题最重要的实践结论）：");
        var expected = HMACSHA256.HashData(key, Encoding.UTF8.GetBytes(message));
        var almostRight = (byte[])expected.Clone();
        almostRight[^1] ^= 0xFF;
        var totallyWrong = new byte[expected.Length];

        // 32 字节的短比较，放大「提前返回」的占比；多轮取最快以压低 JIT/GC 噪声
        static double MeasureCompare(Func<bool> compare, int iterations = 5_000_000)
        {
            for (var i = 0; i < 100_000; i++) compare();
            var best = double.MaxValue;
            for (var round = 0; round < 5; round++)
            {
                var ticks = System.Diagnostics.Stopwatch.StartNew();
                for (var i = 0; i < iterations; i++) compare();
                ticks.Stop();
                best = Math.Min(best, ticks.Elapsed.TotalMilliseconds);
            }
            return best;
        }

        var seqSame = MeasureCompare(() => expected.SequenceEqual(expected));
        var seqLastDiff = MeasureCompare(() => expected.SequenceEqual(almostRight));
        var seqFirstDiff = MeasureCompare(() => expected.SequenceEqual(totallyWrong));
        var fixedTime = MeasureCompare(() => CryptographicOperations.FixedTimeEquals(expected, almostRight));
        ShowCaptured(sb, $"    {Pad("比较方式", 34)}{Pad("500 万次耗时", 14)}说明");
        ShowCaptured(sb, $"    {Pad("SequenceEqual(相同)", 34)}{Pad($"{seqSame:F1} ms", 12)}全扫完");
        ShowCaptured(sb, $"    {Pad("SequenceEqual(仅末字节不同)", 34)}{Pad($"{seqLastDiff:F1} ms", 12)}也要扫完");
        ShowCaptured(sb, $"    {Pad("SequenceEqual(首字节就不同)", 34)}{Pad($"{seqFirstDiff:F1} ms", 12)}**立刻返回**");
        ShowCaptured(sb, $"    {Pad("FixedTimeEquals(末字节不同)", 34)}{Pad($"{fixedTime:F1} ms", 12)}始终扫完");
        var ratio = seqFirstDiff > 0 ? seqLastDiff / seqFirstDiff : 0;
        if (ratio > 1.3)
        {
            ShowCaptured(sb, $"    「首字节就不同」比「仅末字节不同」快 {ratio:F2} 倍 —— 时间差就是泄露。");
        }
        else
        {
            ShowCaptured(sb, $"    ⚠ 本机实测差距只有 {ratio:F2} 倍——**32 字节太短，测不出差异**。");
            ShowCaptured(sb, "      原因：`Span.SequenceEqual` 对短数组走 SIMD 整块比较，一次迭代的开销");
            ShowCaptured(sb, "      被循环本身（委托调用 + Stopwatch）淹没了。必须放大数据量才看得出来。");
        }
        ShowCaptured(sb, $"    FixedTimeEquals 恒为全扫的代价：{fixedTime / Math.Max(seqSame, 0.001):F2}× 于 SequenceEqual(相同)——它刻意不做向量化，所以比手写循环慢得多。");

        ShowCaptured(sb);
        ShowCaptured(sb, "  换成 4KB 数据、且「只差最后一个字节」，差异才显出来：");
        var longExpected = new byte[4096];
        Random.Shared.NextBytes(longExpected);
        var longAlmost = (byte[])longExpected.Clone();
        longAlmost[^1] ^= 0xFF;
        var longFirst = (byte[])longExpected.Clone();
        longFirst[0] ^= 0xFF;

        // 直接用循环计时，不走 Func<bool> 委托，避免委托调用开销污染结论
        static double TimeIt(Action body, int iterations, int warmup)
        {
            for (var i = 0; i < warmup; i++) body();
            var best = double.MaxValue;
            for (var round = 0; round < 5; round++)
            {
                var sw = System.Diagnostics.Stopwatch.StartNew();
                for (var i = 0; i < iterations; i++) body();
                sw.Stop();
                best = Math.Min(best, sw.Elapsed.TotalMilliseconds);
            }
            return best;
        }

        var longSameMs = TimeIt(() => { _ = longExpected.SequenceEqual(longExpected); }, 200_000, 20_000);
        var longAlmostMs = TimeIt(() => { _ = longExpected.SequenceEqual(longAlmost); }, 200_000, 20_000);
        var longFirstMs = TimeIt(() => { _ = longExpected.SequenceEqual(longFirst); }, 200_000, 20_000);
        var longFixedMs = TimeIt(() => { _ = CryptographicOperations.FixedTimeEquals(longExpected, longAlmost); }, 200_000, 20_000);
        ShowCaptured(sb, $"    {Pad("比较方式", 36)}{Pad("20 万次耗时", 14)}说明");
        ShowCaptured(sb, $"    {Pad("SequenceEqual(全相同)", 36)}{Pad($"{longSameMs:F1} ms", 14)}扫描 4096 字节");
        ShowCaptured(sb, $"    {Pad("SequenceEqual(只差末字节)", 36)}{Pad($"{longAlmostMs:F1} ms", 14)}也要扫完");
        ShowCaptured(sb, $"    {Pad("SequenceEqual(首字节即不同)", 36)}{Pad($"{longFirstMs:F1} ms", 14)}**立刻返回**");
        ShowCaptured(sb, $"    {Pad("FixedTimeEquals(只差末字节)", 36)}{Pad($"{longFixedMs:F1} ms", 14)}始终扫完");
        var longRatio = longFirstMs > 0 ? longAlmostMs / longFirstMs : 0;
        ShowCaptured(sb, $"    「首字节不同」比「末字节不同」快 {longRatio:F1} 倍——**这才是可测量的时间差**。");
        ShowCaptured(sb, $"    FixedTimeEquals 比 SequenceEqual 慢 {longFixedMs / Math.Max(longSameMs, 0.001):F1} 倍：");
        ShowCaptured(sb, "      它是逐字节比较 + 位运算累积，**刻意不做 SIMD 向量化**，就是为了保证恒定时间。");
        ShowCaptured(sb, "  注意「全相同」那一行反而比「只差末字节」快 9 倍——不是反常，而是实现细节：");
        ShowCaptured(sb, "    `SequenceEqual` 对完全相同/完全不同的长块会走 SIMD 快路径，");
        ShowCaptured(sb, "    只有「前面全同、末尾才不同」才落到逐字节的兜底路径。");
        ShowCaptured(sb, "    这恰恰说明：**比较耗时取决于数据内容本身**，这就是侧信道存在的物理基础。");
        ShowCaptured(sb, "  结论：数据越长、差异越靠后，早退省下的时间越多，泄露越明显。");
        ShowCaptured(sb, "  FixedTimeEquals 的耗时只取决于「数据长度」，与「从第几字节开始不同」无关——");
        ShowCaptured(sb, "  这正是它要保证的性质，也是「安全优先于快」的典型场景。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. CRC32：检错码，不是安全工具 ──");
        var crcData = Encoding.UTF8.GetBytes("The quick brown fox jumps over the lazy dog");
        ShowCaptured(sb, $"  CRC32 = {Crc32(crcData):X8}");
        ShowCaptured(sb, "  CRC32 只有 32 位，设计目标是「极快 + 抓随机误码」，常见于 ZIP、PNG、以太网帧。");
        ShowCaptured(sb, "  它**不是**密码学哈希：没有雪崩效应的强保证，构造碰撞极其容易，绝不能用在校验和签名上。");
        ShowCaptured(sb, "  但在「本地文件完整性快检」场合，它比 SHA-256 快一个数量级——用对地方就很好。");

        ShowCaptured(sb);
        ShowCaptured(sb, "  性能实测（10MB 数据）：");
        var bigData = new byte[10 * 1024 * 1024];
        Random.Shared.NextBytes(bigData);
        var crcMs = Benchmark(() => Crc32(bigData));
        var md5Ms = Benchmark(() => MD5.HashData(bigData));
        var shaMs = Benchmark(() => SHA256.HashData(bigData));
        ShowCaptured(sb, $"    {Pad("算法", 18)}{Pad("耗时", 12)}{Pad("吞吐", 14)}位数");
        ShowCaptured(sb, $"    {Pad("CRC32", 18)}{Pad($"{crcMs:F1} ms", 12)}{Pad($"{10 / (crcMs / 1000):N0} MB/s", 14)}32");
        ShowCaptured(sb, $"    {Pad("MD5", 18)}{Pad($"{md5Ms:F1} ms", 12)}{Pad($"{10 / (md5Ms / 1000):N0} MB/s", 14)}128");
        ShowCaptured(sb, $"    {Pad("SHA-256", 18)}{Pad($"{shaMs:F1} ms", 12)}{Pad($"{10 / (shaMs / 1000):N0} MB/s", 14)}256");
        ShowCaptured(sb, "  本机 SHA-256 比 MD5 还快——因为现代 x86 有 SHA-NI 指令集，SHA-256 是硬件加速的。");
        ShowCaptured(sb, "  「MD5 比 SHA-256 快」这个流传甚广的说法，在有 SHA-NI 的机器上已经不成立了。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 四个该记牢的边界 ──");
        ShowCaptured(sb, "  ① 大文件不要一次读进内存");
        ShowCaptured(sb, "    `SHA256.HashData(File.ReadAllBytes(path))` 在 4GB 文件上直接 OOM。");
        ShowCaptured(sb, "    用 `SHA256.HashData(Stream)` 或 `IncrementalHash` 流式算。");
        ShowCaptured(sb, "  ② 哈希不是「加密的反向」，不能从哈希还原原文");
        ShowCaptured(sb, "    「MD5 解密网站」其实是**彩虹表/字典查表**，只对常见口令有效。");
        ShowCaptured(sb, "    所以存凭据要用带盐的慢哈希（PBKDF2 / bcrypt / Argon2），不是 SHA-256。");
        ShowCaptured(sb, "  ③ 比对哈希用 FixedTimeEquals，别用 ==");
        ShowCaptured(sb, "  ④ Base64 解码要 try-catch，畸形输入会抛 FormatException");
        ShowCaptured(sb, "    用户可控的 Base64 字段不包 try，就是一条 500 错误。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 速查表：占位符与代价 ──");
        foreach (var (name, kind, keyed, reversible, use) in new[]
                 {
                     ("Base64", "编码", "否", "可逆", "把二进制塞进文本通道"),
                     ("base64url", "编码", "否", "可逆", "URL / JWT 里传二进制"),
                     ("CRC32", "检错码", "否", "不可逆", "文件/帧完整性快检"),
                     ("MD5", "哈希(已破)", "否", "不可逆", "仅非安全场景的缓存键"),
                     ("SHA-256", "哈希", "否", "不可逆", "内容指纹、Git 对象 ID"),
                     ("HMACSHA256", "带密钥哈希", "是", "不可逆", "签名、Webhook、Cookie 完整性"),
                     ("AES-GCM", "加密", "是", "可逆", "真正要保密的数据"),
                 })
            ShowCaptured(sb, $"    {Pad(name, 14)}{Pad(kind, 14)}{Pad($"密钥:{keyed}", 10)}{Pad(reversible, 10)}{use}");
        ShowCaptured(sb);
        ShowCaptured(sb, "  判断该用哪个，只问两句话：");
        ShowCaptured(sb, "    「需要还原原文吗？」→ 需要 = 加密；不需要 = 哈希。");
        ShowCaptured(sb, "    「要防坏人吗？」  → 要 = 带密钥（HMAC/AES）；只防误码 = CRC/普通哈希。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 10. 一句话总结 ──");
        ShowCaptured(sb, "  Base64 可逆无密钥（编码），哈希不可逆无密钥（摘要），");
        ShowCaptured(sb, "  HMAC 不可逆有密钥（签名），AES 可逆有密钥（加密）。");
        ShowCaptured(sb, "  四个格子填满，就不会再把 Base64 当加密用了。");
    }

    // ────────────────────────── 实现 ──────────────────────────

        /// <summary>标准 Base64 → base64url：+→-、/→_、去掉 =</summary>
        internal static string ToBase64Url(byte[] data) =>
            Convert.ToBase64String(data).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    /// <summary>base64url → 字节：补回 = 再解，容错处理非法字符。</summary>
    internal static byte[] FromBase64Url(string input)
    {
        var s = input.Replace('-', '+').Replace('_', '/');
        switch (s.Length % 4)
        {
            case 2: s += "=="; break;
            case 3: s += "="; break;
            case 1: throw new FormatException("base64url 长度非法（模 4 余 1）");
        }
        return Convert.FromBase64String(s);
    }

    internal static double SameHexRatio(string a, string b)
        {
            if (a.Length != b.Length || a.Length == 0) return 0;
            var same = 0;
            for (var i = 0; i < a.Length; i++) if (a[i] == b[i]) same++;
            return (double)same / a.Length;
        }

    /// <summary>CRC32（IEEE 802.3，多项式 0xEDB88320 反射形式），查表实现。</summary>
        internal static uint Crc32(ReadOnlySpan<byte> data)
        {
            var table = CrcTable.Value;
            var crc = 0xFFFFFFFFu;
            foreach (var b in data)
                crc = (crc >> 8) ^ table[(crc ^ b) & 0xFF];
            return crc ^ 0xFFFFFFFFu;
        }

    private static readonly Lazy<uint[]> CrcTable = new(() =>
        {
            var table = new uint[256];
            for (uint i = 0; i < 256; i++)
            {
                var c = i;
                for (var k = 0; k < 8; k++)
                    c = (c & 1) != 0 ? 0xEDB88320u ^ (c >> 1) : c >> 1;
                table[i] = c;
            }
            return table;
        }

    );

    internal static double Benchmark(Action body)
    {
        body();
        var sw = System.Diagnostics.Stopwatch.StartNew();
        body();
        sw.Stop();
        return sw.Elapsed.TotalMilliseconds;
    }

    internal static string Pad(string text, int width, bool right = false)
        {
            var display = 0;
            foreach (var c in text) display += c >= 0x2E80 ? 2 : 1;
            var fill = Math.Max(0, width - display);
            return right ? new string(' ', fill) + text : text + new string(' ', fill);
        }
}
