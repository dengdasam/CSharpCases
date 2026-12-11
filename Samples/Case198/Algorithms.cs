using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 198 题 · 二进制打包
///
/// 「把数字/字符串写进字节数组，再读回来」是最基础也最容易出错的事。
/// 三个必须明确的点：
///
///   1. 字节序（Endianness）：x86/ARM 是小端，网络协议是大端。搞反了数值就是乱的。
///   2. 对齐/填充：struct 直接 memcpy 到字节流，会带上编译器插入的 padding，
///      跨语言（C/Java/Go）读就错位。
///   3. 长度前缀：变长数据（字符串、数组）必须自己约定长度，否则无法反序列化。
///
/// .NET 有三套 API：BitConverter（简单）、BinaryReader/Writer（方便）、
/// BinaryPrimitives + Span（现代、明确字节序、零分配）。本题逐层对比。
/// </summary>
public static class Case198
{
    /// <summary>手动按协议打包：魔数 + 版本 + 长度 + 变长字符串 + 若干 int。</summary>
    public static byte[] PackMessage(string name, int[] values)
    {
        var nameBytes = Encoding.UTF8.GetBytes(name);
        // 布局：magic(4) version(1) nameLen(2) name(n) count(4) values(4*count)
        var total = 4 + 1 + 2 + nameBytes.Length + 4 + values.Length * 4;
        var buffer = new byte[total];
        var span = buffer.AsSpan();
        var pos = 0;

        BinaryPrimitives.WriteUInt32BigEndian(span[pos..], 0x43415345);   // "CASE"
        pos += 4;
        span[pos++] = 2;                                                   // version
        BinaryPrimitives.WriteUInt16BigEndian(span[pos..], (ushort)nameBytes.Length);
        pos += 2;
        nameBytes.CopyTo(span[pos..]);
        pos += nameBytes.Length;
        BinaryPrimitives.WriteInt32BigEndian(span[pos..], values.Length);
        pos += 4;
        foreach (var v in values)
        {
            BinaryPrimitives.WriteInt32BigEndian(span[pos..], v);
            pos += 4;
        }
        return buffer;
    }

    /// <summary>按同一协议解包，返回解析出的字段。</summary>
    public static (string Name, int[] Values, int Version) UnpackMessage(byte[] data)
    {
        var span = data.AsSpan();
        var pos = 0;

        var magic = BinaryPrimitives.ReadUInt32BigEndian(span[pos..]);
        if (magic != 0x43415345) throw new InvalidDataException($"魔数不对：0x{magic:X8}");
        pos += 4;

        var version = span[pos++];
        var nameLen = BinaryPrimitives.ReadUInt16BigEndian(span[pos..]);
        pos += 2;
        var name = Encoding.UTF8.GetString(span.Slice(pos, nameLen));
        pos += nameLen;

        var count = BinaryPrimitives.ReadInt32BigEndian(span[pos..]);
        pos += 4;
        var values = new int[count];
        for (var i = 0; i < count; i++)
        {
            values[i] = BinaryPrimitives.ReadInt32BigEndian(span[pos..]);
            pos += 4;
        }
        return (name, values, version);
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct PackedHeader
    {
        public byte Version;
        public short Kind;
        public int Length;
    }

    [StructLayout(LayoutKind.Sequential)]   // 默认对齐
    public struct PaddedHeader
    {
        public byte Version;
        public short Kind;
        public int Length;
    }

    public static void Run()
    {
        Show("── 1. 字节序：先搞清楚谁是小端 ──");
        var v = 0x01020304;
        var bytes = BitConverter.GetBytes(v);
        Show($"  值 0x{v:X8} 在内存/字节数组里的顺序：{string.Join(" ", bytes.Select(b => $"{b:X2}"))}");
        Show($"  BitConverter.IsLittleEndian = {BitConverter.IsLittleEndian}");
        Show($"  → 本机是{(BitConverter.IsLittleEndian ? "小端（低位字节在前）" : "大端（高位字节在前）")}");
        Show();
        Show("  同一个值的两种写法：");
        Span<byte> le = stackalloc byte[4];
        Span<byte> be = stackalloc byte[4];
        BinaryPrimitives.WriteInt32LittleEndian(le, v);
        BinaryPrimitives.WriteInt32BigEndian(be, v);
        Show($"    小端 WriteInt32LittleEndian → {string.Join(" ", le.ToArray().Select(b => $"{b:X2}"))}");
        Show($"    大端 WriteInt32BigEndian    → {string.Join(" ", be.ToArray().Select(b => $"{b:X2}"))}");
        Show("  网络协议（HTTP/2、DNS、TCP 头）一律大端，叫「网络字节序」。");
        Show("  BitConverter 用本机字节序 → **不要用它写网络协议或跨平台文件格式**。");
        Show();

        Show("── 2. 三套 API 对比：同写一个 int ──");
        const int value = 123456789;
        // A: BitConverter
        var a = BitConverter.GetBytes(value);
        Show($"  A. BitConverter.GetBytes      → {string.Join(" ", a.Select(b => $"{b:X2}"))}（本机字节序，会分配数组）");
        // B: BinaryWriter
        using var msB = new MemoryStream();
        using (var bw = new BinaryWriter(msB, Encoding.UTF8, leaveOpen: true)) bw.Write(value);
        Show($"  B. BinaryWriter.Write         → {string.Join(" ", msB.ToArray().Select(b => $"{b:X2}"))}（小端，方便但需 using）");
        // C: BinaryPrimitives
        Span<byte> c = stackalloc byte[4];
        BinaryPrimitives.WriteInt32BigEndian(c, value);
        Show($"  C. BinaryPrimitives(大端)     → {string.Join(" ", c.ToArray().Select(b => $"{b:X2}"))}（零分配、字节序明确）");
        Show();
        Show("  选型建议：");
        Show("    · 现代代码一律 BinaryPrimitives + Span<byte>：无分配、字节序写死在方法名里");
        Show("    · 读文件/流式解析用 BinaryReader/Writer：省事");
        Show("    · BitConverter 只适合「本机内部临时用」，跨平台必炸");
        Show();

        Show("── 3. 各数值类型占几个字节 ──");
        (string Name, int Size)[] sizes =
        [
            ("byte / sbyte", 1), ("short / ushort", 2), ("int / uint / float", 4),
            ("long / ulong / double", 8), ("decimal", 16), ("Guid", 16),
            ("char（UTF-16）", 2), ("bool", 1),
        ];
        foreach (var (name, size) in sizes)
            Show($"  {name,-24} {size,2} 字节");
        Show("  decimal 是 16 字节（96 位尾数 + 符号 + 指数），不是 8——用 BitConverter 转要小心。");
        Show();

        Show("── 4. 按协议打包/解包：一个完整的例子 ──");
        var payload = PackMessage("宁波港", [10, 20, 30, -40]);
        Show($"  PackMessage(\"宁波港\", [10,20,30,-40])");
        Show($"  共 {payload.Length} 字节：");
        Show($"    {string.Join(" ", payload.Select(b => $"{b:X2}"))}");
        Show();
        Show("  逐字段拆开看：");
        Show($"    偏移 0..3   magic    = {string.Join(" ", payload[..4].Select(b => $"{b:X2}"))}（0x43415345 = \"CASE\"）");
        Show($"    偏移 4      version  = {payload[4]}");
        var nameLen = BinaryPrimitives.ReadUInt16BigEndian(payload.AsSpan(5));
        Show($"    偏移 5..6   nameLen  = {nameLen} 字节（「宁波港」UTF-8 是 3×3=9 字节）");
        Show($"    偏移 7..15  name     = {Encoding.UTF8.GetString(payload.AsSpan(7, nameLen))}");
        Show($"    偏移 16..19 count    = {BinaryPrimitives.ReadInt32BigEndian(payload.AsSpan(16))}");
        Show($"    偏移 20..  values    = {string.Join(", ", Enumerable.Range(0, 4).Select(i => BinaryPrimitives.ReadInt32BigEndian(payload.AsSpan(20 + i * 4))))}");
        Show();
        var unpacked0 = UnpackMessage(payload);
        Show($"  解包结果：name=\"{unpacked0.Name}\", version={unpacked0.Version}, values=[{string.Join(", ", unpacked0.Values)}]");
        Show();

        Show("── 5. 长度前缀为什么必须有 ──");
        Show("  变长数据（字符串、数组）不写长度，就无法知道在哪里结束。三种约定：");
        Show("    A. 长度前缀（本题用法）：[len][data][len][data]...  —— 最通用");
        Show("    B. 分隔符：[data]\\0[data]\\0...                —— 数据里不能含分隔符，脆弱");
        Show("    C. 定长：所有字段固定宽度                          —— 浪费空间，字符串受限");
        Show("  实际协议基本都是 A（Protobuf、MessagePack、Kafka 消息头…）。");
        Show();

        Show("── 6. struct 直接 memcpy 的陷阱：padding ──");
        Show($"  PaddedHeader（默认对齐）：{Unsafe.SizeOf<PaddedHeader>()} 字节");
        Show($"    byte(1) + short(2) + int(4) = 7 字节，但实际占 8 ——编译器插了 1 字节 padding");
        Show($"  PackedHeader（Pack=1）：  {Unsafe.SizeOf<PackedHeader>()} 字节  ← 无填充");
        Show();
        var padded = new PaddedHeader { Version = 1, Kind = 2, Length = 3 };
        var packed = new PackedHeader { Version = 1, Kind = 2, Length = 3 };
        var paddedBytes = MemoryMarshal.AsBytes(MemoryMarshal.CreateReadOnlySpan(ref padded, 1)).ToArray();
        var packedBytes = MemoryMarshal.AsBytes(MemoryMarshal.CreateReadOnlySpan(ref packed, 1)).ToArray();
        Show($"  PaddedHeader 字节：{string.Join(" ", paddedBytes.Select(b => $"{b:X2}"))}");
        Show($"  PackedHeader 字节：{string.Join(" ", packedBytes.Select(b => $"{b:X2}"))}");
        Show("  Padding 的字节是**未定义的垃圾值**（可能是上次内存残留，甚至泄露敏感数据）。");
        Show("  所以：");
        Show("    · 要按字节协议写盘/发网络 → 字段逐个 BinaryPrimitives 写，或加 [StructLayout(Pack=1)]");
        Show("    · 只在 C# 内部进程内传 → 无所谓，怎么快怎么来");
        Show("  ⚠ Pack=1 会让 CPU 访问未对齐内存，某些架构上更慢，甚至不支持。");
        Show();

        Show("── 7. 字符串编码：UTF-8 vs UTF-16，长度不是字符数 ──");
        var zh = "中";
        var emoji = "👍";
        var ascii = "A";
        Show($"  \"{zh}\"  UTF-8 {Encoding.UTF8.GetByteCount(zh)} 字节，UTF-16 {Encoding.Unicode.GetByteCount(zh)} 字节，char 数 {zh.Length}");
        Show($"  \"{emoji}\"  UTF-8 {Encoding.UTF8.GetByteCount(emoji)} 字节，UTF-16 {Encoding.Unicode.GetByteCount(emoji)} 字节，char 数 {emoji.Length}");
        Show($"  \"{ascii}\"  UTF-8 {Encoding.UTF8.GetByteCount(ascii)} 字节，UTF-16 {Encoding.Unicode.GetByteCount(ascii)} 字节，char 数 {ascii.Length}");
        Show($"  emoji 的 UTF-16 长度是 2（代理对），但它是**一个**字符：Rune 数 = {emoji.EnumerateRunes().Count()}");
        Show("  所以「字符串长度」有三种口径：字节数、char 数（UTF-16 码元）、文本元素数（人眼看到的字）。");
        Show("  协议里写长度，一定是**字节数**。");
        Show();

        Show("── 8. BinaryReader/Writer 的便利与坑 ──");
        using (var ms = new MemoryStream())
        {
            using (var bw = new BinaryWriter(ms, Encoding.UTF8, leaveOpen: true))
            {
                bw.Write(42);
                bw.Write("宁波");
                bw.Write(3.14);
                bw.Write(true);
            }
            var raw = ms.ToArray();
            Show($"  BinaryWriter 写 int+string+double+bool → {raw.Length} 字节");
            Show($"    {string.Join(" ", raw.Select(b => $"{b:X2}"))}");
            Show("  注意：BinaryWriter.Write(string) 用的是 **7-bit 变长长度前缀**，不是固定的 4 字节；");
            Show("  而且它写的是 UTF-8，长度按字节算。自己解析时必须用同一套规则。");
            ms.Position = 0;
            using var br = new BinaryReader(ms, Encoding.UTF8, leaveOpen: true);
            Show($"  读回：{br.ReadInt32()}, {br.ReadString()}, {br.ReadDouble()}, {br.ReadBoolean()}");
        }
        Show("  BinaryReader/Writer 只能跟自己配对——不是通用交换格式。");
        Show();

        Show("── 9. 端序安全的读法：先判再读 ──");
        Show($"  从网络收到 4 字节 {string.Join(" ", be.ToArray().Select(b => $"{b:X2}"))}（约定大端）");
        Show($"    BinaryPrimitives.ReadInt32BigEndian → {BinaryPrimitives.ReadInt32BigEndian(be)}  ✓ 对");
        Show($"    BitConverter.ToInt32（本机序）      → {BitConverter.ToInt32(be)}  ✗ 错");
        Show("  这就是「本机测试没问题，上线对接第三方就全乱」的根源。");
        Show();

        Show("── 10. Span / MemoryMarshal：零拷贝切片 ──");
        var big = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 };
        var slice = big.AsSpan(2, 4);
        Show($"  原始 {big.Length} 字节，AsSpan(2,4) → {string.Join(" ", slice.ToArray())}");
        Show($"  切片不复制数据，只是「指针 + 长度」的视图（{Unsafe.SizeOf<Span<byte>>()} 字节）");
        var asInts = MemoryMarshal.Cast<byte, int>(big.AsSpan());
        Show($"  MemoryMarshal.Cast<byte,int> → {asInts.Length} 个 int：{string.Join(", ", asInts.ToArray())}");
        Show("  这是处理大缓冲区（解码图片、解析二进制文件）的性能关键：全程不复制，只切视图。");
        Show();

        Show("── 11. 常用的位操作打包 ──");
        // 把 4 个 4-bit 值塞进一个 ushort
        int[] nibbles = [0xA, 0xB, 0xC, 0xD];
        ushort packedBits = 0;
        for (var i = 0; i < 4; i++)
            packedBits |= (ushort)(nibbles[i] << (i * 4));
        Show($"  4 个 4-bit 值 {string.Join(",", nibbles.Select(x => $"{x:X}"))} 打包进 1 个 ushort");
        Show($"    packed = 0x{packedBits:X4}");
        var unpacked = Enumerable.Range(0, 4).Select(i => (packedBits >> (i * 4)) & 0xF).ToArray();
        Show($"    解出 = {string.Join(",", unpacked.Select(x => $"{x:X}"))}  ← 完全还原");
        Show("  位打包能把存储压缩数倍，代价是代码可读性——协议设计时权衡。");
        Show();

        Show("── 12. 什么时候别用二进制 ──");
        Show("  二进制优势：体积小、解析快、天然支持流式。");
        Show("  二进制劣势：不可读、调试难、协议一变就要重写、跨语言容易踩对齐/端序。");
        Show("  经验：");
        Show("    · 进程内/同语言之间 → 直接对象，不用序列化");
        Show("    · 服务间通信 → JSON/Protobuf，别手搓二进制");
        Show("    · 高频大流量（游戏、行情、传感器）→ 手搓二进制才值得");
        Show("    · 文件格式（图片、音视频、自定义存档）→ 必须二进制");
        Show();

        Show("本题要点：");
        Show("  1. 跨平台/跨语言一律显式指定字节序，用 BinaryPrimitives 而不是 BitConverter。");
        Show("  2. 变长数据必须有长度前缀，长度按**字节数**算，不是字符数。");
        Show("  3. struct 直接内存转字节会带 padding（含未定义数据），要么 Pack=1 要么逐字段写。");
        Show("  4. Span + MemoryMarshal 是零拷贝处理大缓冲区的标准手段。");
        Show("  5. 调试二进制先写个十六进制 dump 工具，比盯着断点强。");
    }
}
