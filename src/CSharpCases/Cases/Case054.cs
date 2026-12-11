namespace CSharpCases.Cases;

/// <summary>
/// 054 / 055 位取反与位移（含原题 055「按位取反」）。
/// 教学点：~ 是按位取反（结果含符号位，不等于 -n）；&lt;&lt; &gt;&gt; 是有符号位移（算术右移，负数补 1）；
/// C# 11 新增 &gt;&gt;&gt; 无符号右移（逻辑右移，高位补 0），处理哈希/CRC 时必需。
/// </summary>
public static class Case054
{
    public static string Number => "054";
    public static string Title => "位取反、位移动（含 055）";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        // ~ 按位取反
        sb.AppendLine("1. ~ 按位取反（对 int 来说 ~n == -n - 1）：");
        foreach (var n in new[] { 0, 1, 5, 10 })
            sb.AppendLine($"   ~{n,2} = {~n,4}   （{n,2} 二进制 {Bin(n)} → {Bin(~n)}）");
        sb.AppendLine("   常见误解：以为 ~5 是 -5，实际是 -6。补码下取反 = 加负号再减 1。");

        // 左移 = 乘 2^n
        sb.AppendLine();
        sb.AppendLine("2. << 左移（相当于乘 2^n，可能溢出）：");
        foreach (var (n, s) in new[] { (1, 4), (3, 3), (5, 2), (1, 31) })
            sb.AppendLine($"   {n,2} << {s,2} = {n << s,12}   与 {n} × 2^{s} = {(long)n << s,12} 一致={n << s == (long)n << s}");

        // 有符号右移（负数补 1）
        sb.AppendLine();
        sb.AppendLine("3. >> 有符号右移（算术右移，负数高位补 1，相当于向下取整除 2）：");
        foreach (var (n, s) in new[] { (16, 2), (7, 1), (-16, 2), (-7, 1) })
            sb.AppendLine($"   {n,4} >> {s} = {n >> s,5}   （{n} / 2^{s} = {(int)Math.Floor(n / Math.Pow(2, s))}）");
        sb.AppendLine("   注意 -7 >> 1 = -4，而 -7 / 2 = -3（C# 整数除法向零取整，位移向下取整）");

        // 无符号右移（C# 11+）
        sb.AppendLine();
        sb.AppendLine("4. >>> 无符号右移（C# 11 新增，高位补 0，把值当无符号看待）：");
        foreach (var (n, s) in new[] { (256, 4), (-1, 1), (-16, 2) })
            sb.AppendLine($"   {n,4} >>> {s} = {n >>> s,12}   对比 >> 得 {n >> s}");

        sb.AppendLine();
        sb.AppendLine("   为什么需要 >>>：哈希表、CRC32、Base64 编码这类算法要求把 int 当 uint 用，");
        sb.AppendLine("   旧代码得写 (int)((uint)x >> n)，C# 11 之后一句 x >>> n 就行。");

        sb.AppendLine();
        sb.AppendLine("5. 组合技：从 32 位整数里取某 4 位（先右移再掩码）");
        var value = 0b_1011_0110_1001_0000;
        var nibble = (value >> 8) & 0xF;
        sb.AppendLine($"   value = {Bin(value)}，bit8~11 = ((value >> 8) & 0xF) = {nibble} ({nibble:X})");

        sb.AppendLine();
        sb.AppendLine("6. 循环位移（左旋 1 位）演示（C# 无内置 rotate，.NET 8+ 有 BitOperations.RotateLeft）：");
        var rot = System.Numerics.BitOperations.RotateLeft(0b_0001_0000u, 4);
        sb.AppendLine($"   RotateLeft(0x10, 4) = 0x{rot:X}");

        return sb.ToString().TrimEnd();
    }

    internal static string Bin(int n)
    {
        var bits = Convert.ToString(n & 0xFF, 2).PadLeft(8, '0');
        return n < 0 ? $"…{bits}" : bits;
    }
}
