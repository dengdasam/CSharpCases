namespace CSharpCases.Cases;

/// <summary>
/// 068 旋转数列：把数组循环右移 k 位。
/// 教学点：三次反转法（O(1) 空间，最优雅）、临时数组法（好懂）、
/// 以及 k 要先对 n 取模（k 比 n 大时容易写错）。
/// </summary>
public static class Case068
{
    public static string Number => "068";
    public static string Title => "旋转数列";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();
        int[] origin = [1, 2, 3, 4, 5, 6, 7];
        sb.AppendLine($"原数组：[{string.Join(", ", origin)}]");
        sb.AppendLine();

        sb.AppendLine("k   三次反转法              临时数组法              一致");
        foreach (var k in new[] { 0, 1, 3, 7, 10, -2 })
        {
            var byReverse = ReverseRotate(origin, k);
            var byBuffer = BufferRotate(origin, k);
            var same = byReverse.SequenceEqual(byBuffer);
            sb.AppendLine($"{k,2}  [{string.Join(",", byReverse),-19}] [{string.Join(",", byBuffer),-19}] {(same ? "✓" : "✗")}");
        }

        sb.AppendLine();
        sb.AppendLine("三次反转法（k=3，右移 3 位）：");
        var demo = (int[])origin.Clone();
        sb.AppendLine($"  原文        [{string.Join(", ", demo)}]");
        Array.Reverse(demo);
        sb.AppendLine($"  整体反转    [{string.Join(", ", demo)}]");
        Array.Reverse(demo, 0, 3);
        sb.AppendLine($"  前 3 个反转 [{string.Join(", ", demo)}]");
        Array.Reverse(demo, 3, demo.Length - 3);
        sb.AppendLine($"  后 4 个反转 [{string.Join(", ", demo)}]  ← 完成右移 3 位");

        sb.AppendLine();
        sb.AppendLine("为什么三次反转可行：");
        sb.AppendLine("  右移 k 等价于把末尾 k 个搬到开头。先整体反转，末尾 k 个就到了开头，");
        sb.AppendLine("  但两段内部顺序都是反的，各自再反转一次就正了。");
        sb.AppendLine();
        sb.AppendLine("坑：k 大于 n 时要先取模（k % n）；k 为负表示左移，用 (k%n + n)%n 归一化到非负。");

        return sb.ToString().TrimEnd();
    }

    internal static int[] ReverseRotate(int[] nums, int k)
    {
        var a = (int[])nums.Clone();
        var n = a.Length;
        if (n == 0) return a;
        k = ((k % n) + n) % n;          // 归一化到 [0, n)
        if (k == 0) return a;
        Array.Reverse(a);
        Array.Reverse(a, 0, k);
        Array.Reverse(a, k, n - k);
        return a;
    }

    internal static int[] BufferRotate(int[] nums, int k)
    {
        var n = nums.Length;
        if (n == 0) return [];
        k = ((k % n) + n) % n;
        var result = new int[n];
        for (var i = 0; i < n; i++) result[(i + k) % n] = nums[i];
        return result;
    }
}
