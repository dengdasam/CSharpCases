using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 085 题 · 整除
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case085;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case085
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();
        ShowCaptured(sb, "  a    b    a/b    a%b   Math.DivRem   向下取整(a/b)   Python a//b  Python a%b");
        ShowCaptured(sb, "--------------------------------------------------------------------------------");

        (int A, int B)[] samples = [(7, 3), (-7, 3), (7, -3), (-7, -3), (10, 5), (-10, 5)];

        foreach (var (a, b) in samples)
        {
            var div = a / b;
            var mod = a % b;
            var (q, r) = Math.DivRem(a, b);
            var floor = (int)Math.Floor((double)a / b);
            var pyDiv = (int)Math.Floor((double)a / b);                 // Python 的 //
            var pyMod = a - pyDiv * b;                                  // Python 的 %

            ShowCaptured(sb, $"{a,4} {b,4} {div,5} {mod,6} {q,10}/{r,-3} {floor,14} {pyDiv,12} {pyMod,11}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "关键差异：");
        ShowCaptured(sb, "  C#  -7 / 3   = -2（向零取整）   -7 % 3   = -1（余数跟随被除数符号）");
        ShowCaptured(sb, "  Py  -7 // 3  = -3（向下取整）   -7 % 3   =  2（余数跟随除数符号）");
        ShowCaptured(sb, "  → 移植 Python 取模逻辑到 C# 必须显式改写成 ((a % b) + b) % b");

        ShowCaptured(sb);
        ShowCaptured(sb, "安全的「非负取模」辅助方法：");
        var values = new[] { -7, -1, 0, 1, 7 };
        foreach (var v in values)
            ShowCaptured(sb, $"  Mod({v}, 3) = {Mod(v, 3)}   （与 Python 的 {v} % 3 一致）");

        ShowCaptured(sb);
        ShowCaptured(sb, "整除判断的写法：");
        foreach (var v in new[] { 9, 10, 11, -12 })
            ShowCaptured(sb, $"  {v,3} 能被 3 整除：{v % 3 == 0}   （{v} % 3 = {v % 3}）");

        ShowCaptured(sb);
        ShowCaptured(sb, "除以 0：");
        try
        {
            var x = 1;
            var zero = 0;
            _ = x / zero;
        }
        catch (DivideByZeroException)
        {
            ShowCaptured(sb, "  int 除 0 → DivideByZeroException");
        }
        ShowCaptured(sb, $"  double 除 0 → {1.0 / 0.0}（IEEE 754 的 Infinity，不抛异常）");
        ShowCaptured(sb, $"  0.0 / 0.0   → {0.0 / 0.0}");
    }

    /// <summary>非负取模：结果恒在 [0, b)，与 Python 的 % 语义一致。</summary>
        internal static int Mod(int a, int b) => ((a % b) + b) % b;
}
