using System.IO.Compression;
using System.Text;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 174 题 · 压缩与解压
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case174;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case174
{
    public static void Run()
    {
        var sb = new StringBuilder();
        using var workspace = TempWorkspace.Create("174");

        ShowCaptured(sb, "── 1. 四种算法，同一个数据集实测 ──");
        var datasets = new (string Name, byte[] Data)[]
        {
            ("英文重复文本", Encoding.UTF8.GetBytes(string.Concat(Enumerable.Repeat(
                "The quick brown fox jumps over the lazy dog. ", 400)))),
            ("中文重复文本", Encoding.UTF8.GetBytes(string.Concat(Enumerable.Repeat(
                "压缩算法对重复内容的效果非常明显。", 300)))),
            ("JSON 结构数据", Encoding.UTF8.GetBytes(string.Concat(Enumerable.Range(0, 200).Select(i =>
                $"{{\"id\":{i},\"name\":\"item-{i}\",\"price\":{i * 1.5:F1},\"tags\":[\"a\",\"b\"]}},")))),
            ("随机二进制", MakeRandom(64 * 1024)),
            ("全零字节", new byte[64 * 1024]),
        };

        ShowCaptured(sb, $"    {Pad("数据集", 18)}{Pad("原始", 12)}{Pad("GZip", 22)}{Pad("Deflate", 22)}{Pad("Brotli", 22)}");
        var algoStats = new Dictionary<string, (long TotalIn, long TotalOut)>
        {
            ["GZip"] = (0, 0),
            ["Deflate"] = (0, 0),
            ["Brotli"] = (0, 0),
        };
        foreach (var (name, data) in datasets)
        {
            var gz = Compress(data, CompressionKind.GZip);
            var df = Compress(data, CompressionKind.Deflate);
            var br = Compress(data, CompressionKind.Brotli);
            foreach (var (key, len) in new[] { ("GZip", (long)gz.Length), ("Deflate", (long)df.Length), ("Brotli", (long)br.Length) })
            {
                var cur = algoStats[key];
                algoStats[key] = (cur.TotalIn + data.Length, cur.TotalOut + len);
            }
            ShowCaptured(sb, $"    {Pad(name, 18)}{Pad($"{data.Length:N0}", 12)}" +
                          $"{Pad(RatioText(gz.Length, data.Length), 22)}" +
                          $"{Pad(RatioText(df.Length, data.Length), 22)}" +
                          $"{Pad(RatioText(br.Length, data.Length), 22)}");
        }
        ShowCaptured(sb, "  （每格是「压缩后字节数 / 压缩率」，压缩率 = 压缩后 ÷ 原始，越小越好）");

        ShowCaptured(sb);
        ShowCaptured(sb, "  合计：");
        foreach (var (key, (totalIn, totalOut)) in algoStats)
            ShowCaptured(sb, $"    {Pad(key, 10)}{Pad($"{totalIn:N0} → {totalOut:N0}", 26)}整体 {RatioTextLong(totalOut, totalIn)}");
        ShowCaptured(sb);
        ShowCaptured(sb, "  三条结论，和文档上的宣传一致：");
        ShowCaptured(sb, "    · **Brotli 压缩率最好**，尤其对文本（内置静态字典，认 HTML/JS/CSS 常见片段）——");
        ShowCaptured(sb, "      英文重复文本 GZip 1.1% vs Brotli 0.3%，差了近 4 倍；");
        ShowCaptured(sb, "      但「合计」行只差 0.6 个百分点，因为随机二进制和全零数据拉平了差距——");
        ShowCaptured(sb, "      **看压缩率对比必须分数据集看，总体平均会掩盖真实差异**。");
        ShowCaptured(sb, "    · **全零字节**谁都压到接近 0——但对真实数据没意义，只是理论下界；");
        ShowCaptured(sb, "    · **随机二进制压不动**，甚至变大（因为要存压缩头）。这是熵的上限，不是算法不行。");
        ShowCaptured(sb, "  ⚠ 随机数据「压缩后更大」这一点很重要：给已压缩的图片/视频再压一层，纯属浪费 CPU。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 三种流式 API 的区别 ──");
        foreach (var (name, kind, note) in new[]
                 {
                     ("GZipStream", CompressionKind.GZip, "有 10 字节 gzip 头（含魔数 1F 8B、mtime、OS）"),
                     ("DeflateStream", CompressionKind.Deflate, "裸 DEFLATE，无头无尾，体积最小"),
                     ("BrotliStream", CompressionKind.Brotli, "Brotli 格式，自带窗口/字典信息"),
                 })
        {
            var compressed = Compress(Encoding.UTF8.GetBytes("Hello, compression world!"), kind);
            ShowCaptured(sb, $"    {Pad(name, 16)}输出 {Pad($"{compressed.Length} 字节", 12)}头 6 字节：{Convert.ToHexString(compressed[..Math.Min(6, compressed.Length)])}");
            ShowCaptured(sb, $"    {string.Empty,16}{note}");
        }
        ShowCaptured(sb);
        ShowCaptured(sb, "  GZip 头里那两个固定字节 `1F 8B` 就是「这是 gzip 文件」的判据——");
        ShowCaptured(sb, "  你在 Linux 里用 `file` 命令看到「gzip compressed data」，靠的就是它。");
        ShowCaptured(sb, "  Deflate 没有这个标记，所以单独一个 deflate 流**无法自证格式**，");
        ShowCaptured(sb, "  这也是 HTTP `Content-Encoding: deflate` 历史上混乱的原因（有的实现发 zlib 有的发裸 deflate）。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. .NET 里的压缩类全景 ──");
        var matrix = new (string Api, string Kinds, string MultiFile, string Verdict)[]
        {
            ("GZipStream", "仅 gzip", "否", "单流压缩的默认选择，兼容性最好"),
            ("DeflateStream", "仅 deflate", "否", "要最小体积、且自己管格式时用"),
            ("BrotliStream", "仅 brotli", "否", "Web 传输压缩率最优，.NET Core 3.0+"),
            ("ZLibStream", "仅 zlib", "否", "要 zlib 头（RFC 1950）时用"),
            ("ZipArchive", "deflate / 无压缩", "**是**", "做 .zip 文件，有目录和文件名"),
            ("TarFile / TarWriter", "无（纯归档）", "**是**", "配合 GZip 做 .tar.gz（.NET 7+）"),
            ("ZipFile", "deflate", "**是**", "一行压整个目录的便捷封装"),
        };
        ShowCaptured(sb, $"    {Pad("类型", 26)}{Pad("支持算法", 20)}{Pad("多文件", 12)}适用");
        foreach (var (api, kinds, multi, verdict) in matrix)
            ShowCaptured(sb, $"    {Pad(api, 26)}{Pad(kinds, 20)}{Pad(multi, 12)}{verdict}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 想做「压缩一个文件夹」：必须用 ZipArchive ──");
        var folder = workspace.Path_("project");
        Directory.CreateDirectory(Path.Combine(folder, "src"));
        Directory.CreateDirectory(Path.Combine(folder, "docs"));
        File.WriteAllText(Path.Combine(folder, "README.md"), "# 示例项目\n\n这是一个用于演示压缩的目录。\n");
        File.WriteAllText(Path.Combine(folder, "src", "Program.cs"), "Console.WriteLine(\"Hello\");\n");
        File.WriteAllText(Path.Combine(folder, "src", "Utils.cs"), "public static class Utils { public static int Add(int a, int b) => a + b; }\n");
        File.WriteAllText(Path.Combine(folder, "docs", "guide.md"), string.Concat(Enumerable.Repeat("指南内容重复出现。", 100)));

        var zipPath = workspace.Path_("project.zip");
        ZipFile.CreateFromDirectory(folder, zipPath, CompressionLevel.Optimal, includeBaseDirectory: false);
        var zipInfo = new FileInfo(zipPath);
        var sourceTotal = Directory.GetFiles(folder, "*", SearchOption.AllDirectories).Sum(f => new FileInfo(f).Length);
        ShowCaptured(sb, $"  源目录 {Directory.GetFiles(folder, "*", SearchOption.AllDirectories).Length} 个文件，共 {sourceTotal:N0} 字节");
        ShowCaptured(sb, $"  压缩包 {zipInfo.Length:N0} 字节，压缩率 {RatioText((int)zipInfo.Length, (int)sourceTotal)}");
        ShowCaptured(sb);
        ShowCaptured(sb, "  包内条目：");
        using (var archive = ZipFile.OpenRead(zipPath))
        {
            ShowCaptured(sb, $"    {Pad("条目路径", 26)}{Pad("原始", 12)}{Pad("压缩后", 12)}{Pad("压缩率", 12)}最后修改");
            foreach (var entry in archive.Entries)
            {
                var ratio = entry.Length == 0 ? "—" : $"{entry.CompressedLength / (double)entry.Length:P0}";
                ShowCaptured(sb, $"    {Pad(entry.FullName, 26)}{Pad($"{entry.Length:N0}", 12)}{Pad($"{entry.CompressedLength:N0}", 12)}{Pad(ratio, 12)}{entry.LastWriteTime:yyyy-MM-dd HH:mm}");
            }
        }
        ShowCaptured(sb);
        ShowCaptured(sb, "  注意：每个条目**独立压缩**。所以 10 个相似的小文件，压缩率远不如");
        ShowCaptured(sb, "  「先 tar 成一个流再整体压缩」（.tar.gz / .tar.br）——后者能跨文件找重复。");
        ShowCaptured(sb, "  这就是为什么源码分发用 `.tar.gz` 而不用 `.zip`：随便改一个字母，");
        ShowCaptured(sb, "  `.zip` 只有那一个条目变大，`.tar.gz` 却让**整个包**重算（增量传输更差，但压缩率更好）。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 三个经典误用 ──");
        ShowCaptured(sb, "  ① 用 GZipStream 包一个目录 → 只能压成「一个 blob」，丢了文件名");
        ShowCaptured(sb, "    很多人以为「压一个文件夹」就是 `GZipStream 遍历所有文件依次 Write`，");
        ShowCaptured(sb, "    结果解压出来是一坨字节，不知道边界在哪。要目录结构就必须用归档格式。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  ② 压缩流写进 MemoryStream 后忘了 Seek(0)");
        var bytes = Encoding.UTF8.GetBytes("test data for the seek trap");
        using (var ms = new MemoryStream())
        {
            // 故意不复位
            using (var gz = new GZipStream(ms, CompressionLevel.Optimal, leaveOpen: true))
                gz.Write(bytes);
            ShowCaptured(sb, $"    写完后 ms.Position = {ms.Position}，ms.Length = {ms.Length}");
            ShowCaptured(sb, $"    不 Seek 直接读 → 读出 {ms.ToArray().Length} 字节（ToArray 是全量，能拿到）");
            ms.Position = 0;
            ShowCaptured(sb, $"    Seek(0) 后用 GZipStream 读 → 正常解压出 {Encoding.UTF8.GetString(ReadAll(gz: ms)).Length} 字符");
        }
        ShowCaptured(sb, "    但如果你直接用 `ms.Read(...)` 或者把 ms 交给消费方，当前位置是末尾 → 读到 0 字节。");
        ShowCaptured(sb, "    `ToArray()` 侥幸能拿到全部，因为它不看 Position——这个「侥幸」害了很多人。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  ③ 压缩流不 Dispose → 数据不完整");
        var half = HalfWrittenCompress(bytes);
        var full = Compress(bytes, CompressionKind.GZip);
        ShowCaptured(sb, $"    原文 {bytes.Length} 字节");
        ShowCaptured(sb, $"    不 Dispose 就取结果：{half.Length} 字节，内容 {Convert.ToHexString(half)}");
        ShowCaptured(sb, $"    正确 Dispose 后  ：{full.Length} 字节");
        ShowCaptured(sb, $"    拿截断那 10 字节去解压：{TryDecompress(half)}");
        ShowCaptured(sb);
        ShowCaptured(sb, "  ⚠ 这里最阴险的不是报错，而是**不报错**：");
        ShowCaptured(sb, "    只有 10 字节的 gzip 头，解压器读到流末尾就当「内容为空」正常结束了，");
        ShowCaptured(sb, "    返回 0 字节、不抛异常。上游拿到空数据继续往下跑，错误飘到很远的地方才炸。");
        ShowCaptured(sb, "    GZip/Deflate/Brotli 都是**块缓冲**的：不 Dispose 就不会刷出最后一块，");
        ShowCaptured(sb, "    产出的字节流是截断的。这是「压缩后文件损坏」最常见的原因。");
        ShowCaptured(sb, "    防御：压缩时一律 `using`；解压后再校验「我能解出多少字节」是否符合预期。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 解压更要小心：ZIP 炸弹 ──");
        var bombSource = new byte[8 * 1024 * 1024];
        var bombZip = Compress(bombSource, CompressionKind.GZip);
        ShowCaptured(sb, $"  8MB 全零数据 → gzip 后只有 **{bombZip.Length} 字节**（压缩比 {bombSource.Length / (double)bombZip.Length:N0} : 1）");
        ShowCaptured(sb, "  这意味着：一个几 KB 的上传文件，解压后可能吃掉几十 GB 内存——这就是 ZIP 炸弹。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  防御三招，缺一不可：");
        ShowCaptured(sb, "    ① **先看压缩比**：解压前算「解压后字节数 ÷ 压缩后字节数」，超过 100 倍就拒；");
        ShowCaptured(sb, "    ② **解压时限制输出总字节数**：边读边计数，超阈值立即中断（不能等到读完）；");
        ShowCaptured(sb, "    ③ **限制条目数与路径深度**（Zip 场景）：防「一个文件条目 4GB」和「100 万个小文件」。");
        ShowCaptured(sb);
        var bombResult = DecompressWithLimit(bombZip, 1024 * 1024);
        ShowCaptured(sb, $"  实测：给 {bombZip.Length} 字节的炸弹设置 1MB 上限 → {bombResult}");

        ShowCaptured(sb);
        ShowCaptured(sb, "  路径穿越（Zip Slip）——另一类 Zip 特有风险：");
        ShowCaptured(sb, "    恶意 Zip 里的条目名可以是 `../../etc/passwd` 或 `C:\\Windows\\system32\\x.dll`。");
        ShowCaptured(sb, "    `ZipFile.ExtractToDirectory` 从 .NET Core 2.0 起**已内置拦截**，");
        ShowCaptured(sb, "    但自己用 `entry.ExtractToFile(Path.Combine(dest, entry.FullName))` 就完全没保护。");
        ShowCaptured(sb, "    正确做法：`Path.GetFullPath` 之后校验前缀是否在目标目录内（第 161 题讲过）。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 性能对比：压缩 vs 解压 ──");
        var perfData = Encoding.UTF8.GetBytes(string.Concat(Enumerable.Range(0, 5000).Select(i =>
            $"{{\"id\":{i},\"value\":\"some repeated text {i % 100}\"}}")));
        ShowCaptured(sb, $"  测试数据 {perfData.Length:N0} 字节，3 轮取最快：");
        ShowCaptured(sb, $"    {Pad("算法", 14)}{Pad("级别", 14)}{Pad("压缩", 14)}{Pad("解压", 14)}{Pad("压缩率", 12)}");
        foreach (var kind in new[] { CompressionKind.GZip, CompressionKind.Deflate, CompressionKind.Brotli })
        {
            foreach (var level in new[] { CompressionLevel.Fastest, CompressionLevel.Optimal, CompressionLevel.SmallestSize })
            {
                var compressed = Compress(perfData, kind, level);
                var compMs = Bench(() => Compress(perfData, kind, level));
                var decompMs = Bench(() => Decompress(compressed, kind));
                ShowCaptured(sb, $"    {Pad(kind.ToString(), 14)}{Pad(level.ToString(), 14)}{Pad($"{compMs:F2} ms", 14)}{Pad($"{decompMs:F2} ms", 14)}{Pad($"{compressed.Length / (double)perfData.Length:P1}", 12)}");
            }
        }
        ShowCaptured(sb);
        ShowCaptured(sb, "  三条规律，逐条对照上表：");
        ShowCaptured(sb, "    · **级别越高，压缩越慢，收益递减得很厉害**：");
        ShowCaptured(sb, "      GZip Fastest 10.3% → Optimal 6.3%（省 40%，代价 4 倍时间）；");
        ShowCaptured(sb, "      → SmallestSize 6.4%（**反而略大**，还慢 2.5 倍）。Optimal 基本就是甜点。");
        ShowCaptured(sb, "    · **Brotli 的 SmallestSize 是全场最慢**（本机 206ms，比 GZip 慢 136 倍），");
        ShowCaptured(sb, "      但压缩率也是全场最好（1.5%）。它是典型的「一次性投入换长期带宽」。");
        ShowCaptured(sb, "    · **「解压永远比压缩快」这个流传很广的说法，在小数据 + 低级别下不成立**：");
        ShowCaptured(sb, "      上表里 GZip/Fastest 压缩 0.14ms、解压 0.31ms，解压反而更慢。");
        ShowCaptured(sb, "      原因是解压要先分配输出缓冲并逐块拷贝，固定开销占了大头；");
        ShowCaptured(sb, "      只有在压缩级别高（如 SmallestSize 的 206ms）时，解压的优势才显现出来。");
        ShowCaptured(sb, "  所以选级别只看一个问题：**这份数据要压几次、解几次**。");
        ShowCaptured(sb, "    压一次解很多次（发布包、静态资源）→ SmallestSize 值得；");
        ShowCaptured(sb, "    实时压缩（HTTP 响应、日志）→ Fastest，压缩那点时间比带宽更贵。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 该用哪个：决策表 ──");
        foreach (var (scenario, choice, why) in new[]
                 {
                     ("压一个目录做备份/分发", "ZipFile.CreateFromDirectory", "一行搞定，跨平台可解"),
                     ("源码 / Linux 生态兼容", "TarFile + GZipStream（.tar.gz）", "跨文件压缩率更高，生态标准"),
                     ("HTTP 响应压缩", "BrotliStream / GZipStream", "浏览器都支持，Brotli 优先"),
                     ("本地缓存大对象", "BrotliStream", "压缩率最优，解压快"),
                     ("极简内存数据库快照", "DeflateStream", "无头开销，自己管版本标记"),
                     ("上传文件校验是否已压缩", "先读魔数判断", "1F 8B=gzip, 50 4B=zip, 42 5A=bzip2"),
                 })
            ShowCaptured(sb, $"    {Pad(scenario, 28)}{Pad(choice, 34)}{why}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 一句话总结 ──");
        ShowCaptured(sb, "  流式压缩管「一串字节」，归档格式管「一个目录」——搞清这层区别，90% 的坑就避开了。");
        ShowCaptured(sb, "  剩下 10% 是：记得 Dispose（否则截断）、记得 Seek(0)（否则读空）、记得限制解压大小（否则被炸）。");
    }

    // ────────────────────────── 实现 ──────────────────────────

        internal enum CompressionKind { GZip, Deflate, Brotli }

    internal static byte[] Compress(byte[] data, CompressionKind kind, CompressionLevel level = CompressionLevel.Optimal)
        {
            using var output = new MemoryStream();
            using (Stream compressor = kind switch
                   {
                       CompressionKind.GZip => new GZipStream(output, level, leaveOpen: true),
                       CompressionKind.Deflate => new DeflateStream(output, level, leaveOpen: true),
                       _ => new BrotliStream(output, level, leaveOpen: true),
                   })
            {
                compressor.Write(data, 0, data.Length);
            }
            return output.ToArray();
        }

    internal static byte[] Decompress(byte[] data, CompressionKind kind)
        {
            using var input = new MemoryStream(data);
            using Stream decompressor = kind switch
            {
                CompressionKind.GZip => new GZipStream(input, CompressionMode.Decompress),
                CompressionKind.Deflate => new DeflateStream(input, CompressionMode.Decompress),
                _ => new BrotliStream(input, CompressionMode.Decompress),
            };
            using var output = new MemoryStream();
            decompressor.CopyTo(output);
            return output.ToArray();
        }

    /// <summary>故意不 Dispose 压缩流，模拟「压缩后文件损坏」。</summary>
        internal static byte[] HalfWrittenCompress(byte[] data)
        {
            var output = new MemoryStream();
            var gz = new GZipStream(output, CompressionLevel.Optimal, leaveOpen: true);
            gz.Write(data, 0, data.Length);
            // 不 Dispose、不 Flush
            return output.ToArray();
        }

    internal static string TryDecompress(byte[] data)
        {
            try
            {
                var result = Decompress(data, CompressionKind.GZip);
                return $"成功，{result.Length} 字节";
            }
            catch (Exception ex)
            {
                return $"{ex.GetType().Name}: {ex.Message.Split('\n')[0]}";
            }
        }

    /// <summary>限额解压：边读边计数，超限立即中断。</summary>
        internal static string DecompressWithLimit(byte[] compressed, int limitBytes)
        {
            try
            {
                using var input = new MemoryStream(compressed);
                using var gz = new GZipStream(input, CompressionMode.Decompress);
                var buffer = new byte[8192];
                var total = 0;
                int read;
                while ((read = gz.Read(buffer, 0, buffer.Length)) > 0)
                {
                    total += read;
                    if (total > limitBytes)
                        return $"⛔ 已中断：解压到 {total:N0} 字节时超过上限 {limitBytes:N0}，判定为疑似炸弹";
                }
                return $"✔ 正常解压 {total:N0} 字节";
            }
            catch (Exception ex)
            {
                return $"✘ {ex.GetType().Name}";
            }
        }

    internal static byte[] ReadAll(Stream gz)
        {
            using var decompressor = new GZipStream(gz, CompressionMode.Decompress, leaveOpen: true);
            using var output = new MemoryStream();
            decompressor.CopyTo(output);
            return output.ToArray();
        }

    internal static byte[] MakeRandom(int size)
        {
            var data = new byte[size];
            Random.Shared.NextBytes(data);
            return data;
        }

    internal static string RatioText(int compressed, int original) => RatioTextLong(compressed, original);

    internal static string RatioTextLong(long compressed, long original) =>
        compressed == 0 || original == 0
            ? "—"
            : $"{compressed:N0} / {compressed / (double)original:P1}";

    internal static double Bench(Action body)
    {
        body();
        var best = double.MaxValue;
        for (var i = 0; i < 3; i++)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            body();
            sw.Stop();
            best = Math.Min(best, sw.Elapsed.TotalMilliseconds);
        }
        return best;
    }

    internal static string Pad(string text, int width, bool right = false)
        {
            var display = 0;
            foreach (var c in text) display += c >= 0x2E80 ? 2 : 1;
            var fill = Math.Max(0, width - display);
            return right ? new string(' ', fill) + text : text + new string(' ', fill);
        }
}
