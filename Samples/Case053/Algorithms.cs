using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 053 题 · 按位异或
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case053;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case053
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        var a = 0b_1100_1010;
        var b = 0b_1010_1100;
        ShowCaptured(sb, $"a = {a} = {Bin(a)}");
        ShowCaptured(sb, $"b = {b} = {Bin(b)}");
        ShowCaptured(sb, $"a ^ b = {a ^ b} = {Bin(a ^ b)}   （不同为 1）");

        ShowCaptured(sb);
        ShowCaptured(sb, "基本恒等式：");
        foreach (var x in new[] { 0, 1, 42, 255 })
            ShowCaptured(sb, $"  {x,3} ^ 0 = {x ^ 0,3}   {x,3} ^ {x,3} = {x ^ x}");

        ShowCaptured(sb);
        ShowCaptured(sb, "应用 1：不借助临时变量交换（不推荐用在生产，可读性差）");
        int p = 5, q = 9;
        p ^= q; q ^= p; p ^= q;
        ShowCaptured(sb, $"  5, 9 → {p}, {q}");

        ShowCaptured(sb);
        ShowCaptured(sb, "应用 2：找出唯一出现奇数次的数（其余都出现偶数次）");
        int[] data = { 3, 5, 3, 7, 5, 3, 7, 11, 3 };
        var odd = data.Aggregate(0, (acc, x) => acc ^ x);
        ShowCaptured(sb, $"  数据 [{string.Join(", ", data)}]");
        ShowCaptured(sb, $"  XOR 全体 = {odd}（其余两两抵消，只剩出现奇数次的）");

        ShowCaptured(sb);
        ShowCaptured(sb, "应用 3：找出两个只出现一次的数（分组异或）");
        int[] data2 = { 2, 4, 6, 8, 2, 4 };
        var (x1, x2) = FindTwoOdd(data2);
        ShowCaptured(sb, $"  数据 [{string.Join(", ", data2)}] → 只出现一次的是 {x1} 和 {x2}");

        ShowCaptured(sb);
        ShowCaptured(sb, "应用 4：简易单字节加解密（生产必须用 AES 等标准算法！）");
        const byte key = 0x5A;
        string secret = "Hello";
        var encrypted = string.Concat(secret.Select(c => (char)(c ^ key)).Select(c => c.ToString()));
        var decrypted = string.Concat(encrypted.Select(c => (char)(c ^ key)).Select(c => c.ToString()));
        ShowCaptured(sb, $"  \"{secret}\" ^ 0x5A → 解密回 \"{decrypted}\"（XOR 自反：加密解密同一操作）");
    }

    /// <summary>两个只出现一次的数：全体异或得到 x^y，用最低位 1 分组再异或。</summary>
        internal static (int, int) FindTwoOdd(int[] data)
        {
            var all = data.Aggregate(0, (acc, x) => acc ^ x);   // = x ^ y
            var lowBit = all & -all;                            // 取最低的 1 位，用于分组
            int x = 0, y = 0;
            foreach (var n in data)
            {
                if ((n & lowBit) != 0) x ^= n;
                else y ^= n;
            }
            return (x, y);
        }

    internal static string Bin(int n) => Convert.ToString(n, 2).PadLeft(8, '0');
}
