using System.Runtime.InteropServices;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 047 题 · 函数交换变量
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case047;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case047
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        // 错误示范：按值传递，外面看不到变化
        var (x1, y1) = (1, 2);
        SwapByValue(x1, y1);
        ShowCaptured(sb, $"✗ 按值传递 SwapByValue(1,2) 后 x={x1}, y={y1}  ← 没用，改的是副本");

        // 正解 1：ref
        var (x2, y2) = (1, 2);
        SwapByRef(ref x2, ref y2);
        ShowCaptured(sb, $"✓ ref 传递 SwapByRef       后 x={x2}, y={y2}");

        // 正解 2：返回元组（最推荐，函数式风格）
        var (x3, y3) = (1, 2);
        (x3, y3) = SwapByTuple(x3, y3);
        ShowCaptured(sb, $"✓ 返回元组 SwapByTuple     后 x={x3}, y={y3}");

        // 正解 3：元组解构原地交换（不需要函数）
        var (x4, y4) = (1, 2);
        (x4, y4) = (y4, x4);
        ShowCaptured(sb, $"✓ 元组解构 (a,b)=(b,a)     后 x={x4}, y={y4}");

        // 正解 4：并发场景的原子交换
        var slot = 1;
        var old = Interlocked.Exchange(ref slot, 2);
        ShowCaptured(sb, $"✓ Interlocked.Exchange     槽位 1↔2，旧值 {old}，新值 {slot}（原子操作，多线程安全）");

        // 对象字段版：直接互相赋值
        var p = new Point(3, 4);
        SwapMembers(p);
        ShowCaptured(sb, $"✓ 交换对象字段             Point(3,4) → ({p.X},{p.Y})");

        // 异或法（经典技巧，但要注意 a==b 时归零的坑）
        int a = 5, b = 9;
        a ^= b;
        b ^= a;
        a ^= b;
        ShowCaptured(sb, $"✓ 异或法                   5,9 → {a},{b}（不推荐：可读性差，且 int 溢出/引用类型无用）");

        ShowCaptured(sb);
        ShowCaptured(sb, "推荐顺序：元组解构 > 返回元组 > ref > 异或技巧。");
    }

    private sealed class Point(int x, int y)
        {
            public int X { get; private set; } = x;
            public int Y { get; private set; } = y;
            public void Set(int x, int y) { X = x; Y = y; }
        }

    private static void SwapByValue(int a, int b) => (a, b) = (b, a);

    private static void SwapByRef(ref int a, ref int b) => (a, b) = (b, a);

    private static (int, int) SwapByTuple(int a, int b) => (b, a);

    private static void SwapMembers(Point p) => p.Set(p.Y, p.X);
}
