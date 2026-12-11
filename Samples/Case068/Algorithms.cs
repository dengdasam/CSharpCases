using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 068 题 · 旋转数列
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case068;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case068
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();
        int[] origin = [1, 2, 3, 4, 5, 6, 7];
        ShowCaptured(sb, $"原数组：[{string.Join(", ", origin)}]");
        ShowCaptured(sb);

        ShowCaptured(sb, "k   三次反转法              临时数组法              一致");
        foreach (var k in new[] { 0, 1, 3, 7, 10, -2 })
        {
            var byReverse = ReverseRotate(origin, k);
            var byBuffer = BufferRotate(origin, k);
            var same = byReverse.SequenceEqual(byBuffer);
            ShowCaptured(sb, $"{k,2}  [{string.Join(",", byReverse),-19}] [{string.Join(",", byBuffer),-19}] {(same ? "✓" : "✗")}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "三次反转法（k=3，右移 3 位）：");
        var demo = (int[])origin.Clone();
        ShowCaptured(sb, $"  原文        [{string.Join(", ", demo)}]");
        Array.Reverse(demo);
        ShowCaptured(sb, $"  整体反转    [{string.Join(", ", demo)}]");
        Array.Reverse(demo, 0, 3);
        ShowCaptured(sb, $"  前 3 个反转 [{string.Join(", ", demo)}]");
        Array.Reverse(demo, 3, demo.Length - 3);
        ShowCaptured(sb, $"  后 4 个反转 [{string.Join(", ", demo)}]  ← 完成右移 3 位");

        ShowCaptured(sb);
        ShowCaptured(sb, "为什么三次反转可行：");
        ShowCaptured(sb, "  右移 k 等价于把末尾 k 个搬到开头。先整体反转，末尾 k 个就到了开头，");
        ShowCaptured(sb, "  但两段内部顺序都是反的，各自再反转一次就正了。");
        ShowCaptured(sb);
        ShowCaptured(sb, "坑：k 大于 n 时要先取模（k % n）；k 为负表示左移，用 (k%n + n)%n 归一化到非负。");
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
