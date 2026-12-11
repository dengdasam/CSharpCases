namespace CSharpCases.Cases;

/// <summary>
/// 085 整除：整数除法与取模的规则，尤其是负数。
/// 教学点：C# 除法向零取整（不是向下取整！），余数符号与被除数一致；
/// 这与 Python 的 // 和 % 完全不同，是跨语言移植时最容易踩的坑。
/// </summary>
public static class Case085
{
    public static string Number => "085";
    public static string Title => "整除";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("  a    b    a/b    a%b   Math.DivRem   向下取整(a/b)   Python a//b  Python a%b");
        sb.AppendLine("--------------------------------------------------------------------------------");

        (int A, int B)[] samples = [(7, 3), (-7, 3), (7, -3), (-7, -3), (10, 5), (-10, 5)];

        foreach (var (a, b) in samples)
        {
            var div = a / b;
            var mod = a % b;
            var (q, r) = Math.DivRem(a, b);
            var floor = (int)Math.Floor((double)a / b);
            var pyDiv = (int)Math.Floor((double)a / b);                 // Python 的 //
            var pyMod = a - pyDiv * b;                                  // Python 的 %

            sb.AppendLine($"{a,4} {b,4} {div,5} {mod,6} {q,10}/{r,-3} {floor,14} {pyDiv,12} {pyMod,11}");
        }

        sb.AppendLine();
        sb.AppendLine("关键差异：");
        sb.AppendLine("  C#  -7 / 3   = -2（向零取整）   -7 % 3   = -1（余数跟随被除数符号）");
        sb.AppendLine("  Py  -7 // 3  = -3（向下取整）   -7 % 3   =  2（余数跟随除数符号）");
        sb.AppendLine("  → 移植 Python 取模逻辑到 C# 必须显式改写成 ((a % b) + b) % b");

        sb.AppendLine();
        sb.AppendLine("安全的「非负取模」辅助方法：");
        var values = new[] { -7, -1, 0, 1, 7 };
        foreach (var v in values)
            sb.AppendLine($"  Mod({v}, 3) = {Mod(v, 3)}   （与 Python 的 {v} % 3 一致）");

        sb.AppendLine();
        sb.AppendLine("整除判断的写法：");
        foreach (var v in new[] { 9, 10, 11, -12 })
            sb.AppendLine($"  {v,3} 能被 3 整除：{v % 3 == 0}   （{v} % 3 = {v % 3}）");

        sb.AppendLine();
        sb.AppendLine("除以 0：");
        try
        {
            var x = 1;
            var zero = 0;
            _ = x / zero;
        }
        catch (DivideByZeroException)
        {
            sb.AppendLine("  int 除 0 → DivideByZeroException");
        }
        sb.AppendLine($"  double 除 0 → {1.0 / 0.0}（IEEE 754 的 Infinity，不抛异常）");
        sb.AppendLine($"  0.0 / 0.0   → {0.0 / 0.0}");

        return sb.ToString().TrimEnd();
    }

    /// <summary>非负取模：结果恒在 [0, b)，与 Python 的 % 语义一致。</summary>
    internal static int Mod(int a, int b) => ((a % b) + b) % b;
}
