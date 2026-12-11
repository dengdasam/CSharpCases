using System.Security.Cryptography;
using System.Text;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 162 题 · 文件去重
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case162;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case162
{
    public static void Run()
    {
        var sb = new StringBuilder();

        using var ws = TempWorkspace.Create("162");

        ShowCaptured(sb, "── 1. 造一批「看起来不一样」的文件 ──");
        var bigContent = new string('A', 8000) + "尾部A";
        var bigContentDup = new string('A', 8000) + "尾部A";       // 内容完全相同
        var bigContentDiff = new string('A', 8000) + "尾部B";      // 只差最后 1 个字符

        var files = new (string Name, string Content, string Tag)[]
        {
            ("photo_2023.jpg", "JPEG-PAYLOAD-" + new string('X', 500), "相册原图"),
            ("photo_copy.jpg", "JPEG-PAYLOAD-" + new string('X', 500), "另存为副本"),
            ("photo_edited.jpg", "JPEG-EDITED-" + new string('Z', 501), "编辑过，大小相同"),
            ("notes.txt", "会议记录：讨论三个方案。", "笔记"),
            ("notes_bak.txt", "会议记录：讨论三个方案。", "备份"),
            ("empty1.txt", "", "空文件1"),
            ("empty2.txt", "", "空文件2"),
            ("big_a.dat", bigContent, "大文件A"),
            ("big_a_copy.dat", bigContentDup, "大文件A的副本"),
            ("big_b.dat", bigContentDiff, "大文件B，末尾不同"),
        };
        foreach (var (name, content, _) in files)
            File.WriteAllText(ws.Path_(name), content);

        ShowCaptured(sb, $"  {"文件名",-24}{"大小",-8}说明");
        foreach (var (name, _, tag) in files)
            ShowCaptured(sb, $"  {name,-24}{new FileInfo(ws.Path_(name)).Length,-8}{tag}");
        ShowCaptured(sb, "  注意 photo_edited.jpg 与 photo_2023.jpg **大小完全相同**，但内容不同；");
        ShowCaptured(sb, "  big_a 与 big_b 也只差最后 1 个字符，大小一模一样。这两组是去重算法的真正考验。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 第一步：按大小分组（零 IO）──");
        var all = Directory.EnumerateFiles(ws.Root)
                           .Select(p => new FileInfo(p))
                           .OrderBy(f => f.Name, StringComparer.Ordinal)
                           .ToList();
        var sizeGroups = all.GroupBy(f => f.Length)
                            .Where(g => g.Count() > 1)
                            .OrderBy(g => g.Key)
                            .ToList();
        ShowCaptured(sb, $"  共 {all.Count} 个文件，去掉「大小唯一」的之后剩 {sizeGroups.Count} 组需要进一步比对：");
        foreach (var g in sizeGroups)
            ShowCaptured(sb, $"    {g.Key,6} 字节：{string.Join("、", g.Select(f => f.Name))}");
        ShowCaptured(sb);
        ShowCaptured(sb, "  这一步完全不读文件内容——`FileInfo.Length` 直接来自目录项元数据。");
        ShowCaptured(sb, "  真实场景里 90% 的文件在这一步就被排除了，这是去重能跑得快的关键。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 第二步：同大小组内算哈希 ──");
        ShowCaptured(sb, $"  {"文件",-24}{"SHA-256（前 16 位）",-22}{"读了多少"}");
        foreach (var g in sizeGroups.OrderBy(g => g.Key))
        {
            foreach (var f in g)
            {
                var hash = Sha256OfFile(f.FullName);
                ShowCaptured(sb, $"  {f.Name,-24}{Convert.ToHexString(hash)[..16],-22}{f.Length:N0} 字节");
            }
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 第三步：算出重复组 ──");
        var duplicates = FindDuplicates(all);
        ShowCaptured(sb, $"  发现 {duplicates.Count} 组重复：");
        foreach (var group in duplicates)
        {
            var keep = group[0];
            ShowCaptured(sb, $"    保留 {keep}");
            foreach (var dup in group.Skip(1))
                ShowCaptured(sb, $"      ← 重复 {dup}（可删除，省 {new FileInfo(Path.Combine(ws.Root, dup)).Length:N0} 字节）");
        }
        ShowCaptured(sb);
        var totalWaste = duplicates.Sum(g => g.Skip(1).Sum(n => new FileInfo(Path.Combine(ws.Root, n)).Length));
        ShowCaptured(sb, $"  合计可回收 {totalWaste:N0} 字节");
        ShowCaptured(sb, "  空文件 empty1/empty2 大小 0、哈希相同，被正确识别为重复——但业务上通常要排除空文件。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 优化：只读前几 KB 就能筛掉 99% ──");
        ShowCaptured(sb, "  真实去重工具（fdupes / rdfind）不会一上来就整文件哈希：");
        ShowCaptured(sb, "    第 1 轮：比较**前 4KB 的 CRC32**（读 4KB 就够，速度极快）");
        ShowCaptured(sb, "    第 2 轮：整文件 SHA-256（只对第 1 轮相同的做）");
        ShowCaptured(sb, "    第 3 轮：逐字节比对（只对第 2 轮相同的做，防哈希碰撞）");
        ShowCaptured(sb);
        foreach (var name in new[] { "big_a.dat", "big_b.dat" })
        {
            var path = ws.Path_(name);
            var head = HeadHash(path, 64);
            ShowCaptured(sb, $"    {name,-14} 前 64 字节 CRC32 = {head:X8}  （文件总长 {new FileInfo(path).Length:N0}）");
        }
        ShowCaptured(sb, "    两者前 64 字节完全一样 → 第 1 轮无法区分，必须进入第 2 轮。");
        ShowCaptured(sb, "    这就是「尾部差异」文件的典型情况——前缀哈希只能粗筛，不能定案。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 哈希碰撞：为什么还要逐字节确认 ──");
        ShowCaptured(sb, "  SHA-256 碰撞概率：随机两份内容给出相同哈希的概率约 2^-256，比地球原子总数还小。");
        ShowCaptured(sb, "  但**工程上仍然要比对**，原因有三个：");
        ShowCaptured(sb, "    ① 算法实现可能有 bug（历史上有过 getFileChecksum 用错缓冲区的例子）；");
        ShowCaptured(sb, "    ② 有人在用 MD5/SHA-1 做去重——这两种**已被构造出碰撞**，可以人为伪造；");
        ShowCaptured(sb, "    ③ 比对成本很低：只有哈希相同的才比，通常只有几组。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  实测 SHA-256 vs MD5 速度（同一批数据，多轮取最快）：");
        var benchPath = ws.Path_("bench.bin");
        File.WriteAllBytes(benchPath, RandomNumberGenerator.GetBytes(32 * 1024 * 1024));
        _ = Sha256OfFile(benchPath);
        _ = Md5OfFile(benchPath);
        var tSha = BestOf(5, () => _ = Sha256OfFile(benchPath));
        var tMd5 = BestOf(5, () => _ = Md5OfFile(benchPath));
        ShowCaptured(sb, $"    32 MB 单文件 SHA-256：{tSha:F1} ms");
        ShowCaptured(sb, $"    32 MB 单文件 MD5    ：{tMd5:F1} ms");
        ShowCaptured(sb, $"    比值 SHA/MD5 = {tSha / Math.Max(0.001, tMd5):F2}");
        ShowCaptured(sb, "    · 现代 CPU 有 SHA 指令集扩展（Intel SHA-NI / ARMv8 Crypto），SHA-256 常常比 MD5 **更快**；");
        ShowCaptured(sb, "    · 就算慢一点，量级也在 1~2 倍内——而 MD5 的碰撞可被主动伪造，去重场景绝不值得冒这个险。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 去重的三个业务陷阱 ──");
        var traps = new (string Trap, string Detail)[]
        {
            ("硬链接与软链接", "同一 inode 的两个硬链接不是「重复」，删一个另一个还在；软链接更不能当重复删"),
            ("稀疏/压缩文件", "大小相同但磁盘占用不同，某些工具会按「已分配大小」判断，导致误判"),
            ("删除策略", "别直接删！先 move 到 quarantine 目录，观察一周再清。用户永远会来找回"),
        };
        ShowCaptured(sb, $"  {Pad("陷阱", 18)}说明");
        foreach (var (trap, detail) in traps)
            ShowCaptured(sb, $"  {Pad(trap, 18)}{detail}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 一个安全检查：删除前确认「真的是同一份」 ──");
        var pairA = ws.Path_("big_a.dat");
        var pairB = ws.Path_("big_a_copy.dat");
        var pairC = ws.Path_("big_b.dat");
        ShowCaptured(sb, $"  {Pad("对比", 34)}大小相同  哈希相同  逐字节相同");
        foreach (var (left, right, label) in new[]
        {
            (pairA, pairB, "big_a.dat vs big_a_copy.dat"),
            (pairA, pairC, "big_a.dat vs big_b.dat"),
        })
        {
            var sameSize = new FileInfo(left).Length == new FileInfo(right).Length;
            var sameHash = Sha256OfFile(left).SequenceEqual(Sha256OfFile(right));
            var sameBytes = BytesEqual(left, right);
            ShowCaptured(sb, $"  {Pad(label, 34)}{(sameSize ? "是" : "否"),-10}{(sameHash ? "是" : "否"),-10}{sameBytes}");
        }
        ShowCaptured(sb);
        ShowCaptured(sb, "  big_a 与 big_b：大小相同、**哈希不同** → 在第 2 轮就被正确排除了。");
        ShowCaptured(sb, "  这就是为什么「只比大小」的去重工具是危险的——它会删掉只是大小碰巧相同的不同文件。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 与其他语言对照 ──");
        var compare = new (string Topic, string Python, string CSharp)[]
        {
            ("哈希", "hashlib.sha256(open(f,'rb').read())", "SHA256.HashData(File.OpenRead(path))"),
            ("流式哈希", "分块 update", "IncrementalHash 或 CryptoStream"),
            ("遍历", "os.walk", "Directory.EnumerateFiles + Options"),
            ("去重库", "fdupes（外部命令）", "无内置，需自己写或用第三方"),
        };
        ShowCaptured(sb, $"  {Pad("关注点", 12)}{Pad("Python", 40)}C#");
        foreach (var (topic, py, cs) in compare)
            ShowCaptured(sb, $"  {Pad(topic, 12)}{Pad(py, 40)}{cs}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 10. 一句话总结 ──");
        ShowCaptured(sb, "  去重 = 大小分组（免费）→ 哈希（要读）→ 逐字节（要读但只读少量）。");
        ShowCaptured(sb, "  顺序不能乱，乱一步就是从 O(n) 变成 O(n × 文件大小)。");
    }

    /// <summary>三段式去重：按大小分组，组内按哈希分组。返回「有多于一个成员」的组。</summary>
        internal static List<List<string>> FindDuplicates(IEnumerable<FileInfo> files)
        {
            var result = new List<List<string>>();

            foreach (var sizeGroup in files.GroupBy(f => f.Length).Where(g => g.Count() > 1))
            {
                foreach (var hashGroup in sizeGroup.GroupBy(f => Convert.ToHexString(Sha256OfFile(f.FullName)))
                                                   .Where(g => g.Count() > 1))
                {
                    // 第三段：哈希相同再逐字节确认，防碰撞
                    var confirmed = new List<List<string>>();
                    foreach (var candidate in hashGroup)
                    {
                        var placed = false;
                        foreach (var bucket in confirmed)
                        {
                            if (BytesEqual(
                                    Path.Combine(Path.GetDirectoryName(candidate.FullName)!, bucket[0]),
                                    candidate.FullName))
                            {
                                bucket.Add(candidate.Name);
                                placed = true;
                                break;
                            }
                        }
                        if (!placed) confirmed.Add([candidate.Name]);
                    }
                    result.AddRange(confirmed.Where(b => b.Count > 1));
                }
            }
            return result;
        }

    internal static byte[] Sha256OfFile(string path)
        {
            using var stream = File.OpenRead(path);
            return SHA256.HashData(stream);
        }

    internal static byte[] Md5OfFile(string path)
        {
            using var stream = File.OpenRead(path);
            return MD5.HashData(stream);
        }

    /// <summary>只读文件头部的 CRC32，用于第一轮粗筛。</summary>
        internal static uint HeadHash(string path, int bytes)
        {
            Span<byte> buffer = stackalloc byte[bytes];
            using var stream = File.OpenRead(path);
            var read = stream.Read(buffer);
            return Crc32(buffer[..read]);
        }

    /// <summary>标准 CRC-32（IEEE 802.3）查表实现。</summary>
        internal static uint Crc32(ReadOnlySpan<byte> data)
        {
            var crc = 0xFFFFFFFFu;
            foreach (var b in data)
            {
                crc ^= b;
                for (var i = 0; i < 8; i++)
                    crc = (crc & 1) != 0 ? (crc >> 1) ^ 0xEDB88320u : crc >> 1;
            }
            return ~crc;
        }

    /// <summary>逐字节比对两个文件。分块读，不把整个文件载入内存。</summary>
        internal static bool BytesEqual(string left, string right)
        {
            if (new FileInfo(left).Length != new FileInfo(right).Length) return false;

            using var a = File.OpenRead(left);
            using var b = File.OpenRead(right);
            var bufA = new byte[8192];
            var bufB = new byte[8192];

            while (true)
            {
                var n = a.Read(bufA, 0, bufA.Length);
                var m = b.Read(bufB, 0, bufB.Length);
                if (n != m) return false;
                if (n == 0) return true;
                if (!bufA.AsSpan(0, n).SequenceEqual(bufB.AsSpan(0, m))) return false;
            }
        }

    private static double BestOf(int rounds, Action body)
        {
            var best = double.MaxValue;
            for (var r = 0; r < rounds; r++)
            {
                var sw = System.Diagnostics.Stopwatch.StartNew();
                body();
                sw.Stop();
                best = Math.Min(best, sw.Elapsed.TotalMilliseconds);
            }
            return best;
        }

    /// <summary>按显示宽度补空格（汉字占 2 宽）。</summary>
        internal static string Pad(string text, int width)
        {
            var display = text.Sum(c => c >= 0x2E80 ? 2 : 1);
            return text + new string(' ', Math.Max(0, width - display));
        }
}
