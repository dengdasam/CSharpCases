namespace CSharpCases.Cases;

/// <summary>
/// 103 参数修饰符：<c>ref</c> / <c>out</c> / <c>in</c> / <c>params</c> 四种。
/// 对比 Python：Python 的参数传递是「传对象引用」，但**不能重新绑定调用方的变量**；
/// C# 的 <c>ref</c> 才能做到「把调用方的变量本身交出去」，这是语言层面的一等公民能力，
/// 也是 <c>int.TryParse</c> 这类 API 能把结果「吐回来」的原理。
/// </summary>
public static class Case103
{
    public static string Number => "103";
    public static string Title => "参数修饰符";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        sb.AppendLine("── 1. 默认（按值传参）：引用类型传的是「引用的副本」 ──");
        var arr = new[] { 1, 2, 3 };
        sb.AppendLine($"调用前：{string.Join(",", arr)}");
        MutateElements(arr);
        sb.AppendLine($"MutateElements 后：{string.Join(",", arr)}  ← 改元素生效，因为副本指向同一个数组");
        Rebind(arr);
        sb.AppendLine($"Rebind 后：{string.Join(",", arr)}  ← 重新赋值不生效，改的是副本");

        sb.AppendLine();
        sb.AppendLine("── 2. ref：把变量本身交出去 ──");
        var x = 10;
        sb.AppendLine($"调用前 x = {x}");
        Double(ref x);
        sb.AppendLine($"Double(ref x) 后 x = {x}");

        var swappable = new[] { 1, 2 };
        Swap(ref swappable[0], ref swappable[1]);
        sb.AppendLine($"Swap(ref a[0], ref a[1]) 后：{string.Join(",", swappable)}  ← ref 可以指向数组元素");

        sb.AppendLine();
        sb.AppendLine("── 3. out：只出不进，方法内部必须赋值 ──");
        sb.AppendLine($"int.TryParse(\"123\", out var n) → {int.TryParse("123", out var n)}, n = {n}");
        sb.AppendLine($"int.TryParse(\"abc\", out var m) → {int.TryParse("abc", out var m)}, m = {m}（失败时 out 被写成 default）");
        sb.AppendLine("为什么用 out 而不是返回值？因为它要同时返回「成功与否」和「结果」两个值。");
        sb.AppendLine($"（C# 7 之后更推荐返回值元组：{Divide(10, 3)}）");

        sb.AppendLine();
        sb.AppendLine("── 4. in：只读引用，避免大结构体拷贝 ──");
        var big = new BigStruct(1, 2, 3, 4, 5, 6, 7, 8);
        sb.AppendLine($"BigStruct 大小 {System.Runtime.InteropServices.Marshal.SizeOf<BigStruct>()} 字节");
        sb.AppendLine($"SumByValue(big) = {SumByValue(big)}  ← 按值传，整个结构体被拷贝一份");
        sb.AppendLine($"SumByIn(big)    = {SumByIn(in big)}  ← 只传地址，但方法内不能改它");
        sb.AppendLine("注意：in 参数在方法内是只读的——尽管叫「建议」，实际写 big.A = 1 会编译报错 CS8332。");

        sb.AppendLine();
        sb.AppendLine("── 5. params：可变参数 ──");
        sb.AppendLine($"Sum()            = {Sum()}（零个也行）");
        sb.AppendLine($"Sum(1, 2, 3)     = {Sum(1, 2, 3)}");
        sb.AppendLine($"Sum(new[]{{4,5}}) = {Sum(new[] { 4, 5 })}（数组可直接传入，不额外分配）");
        sb.AppendLine("坑：params 每次调用都新建数组，热路径上别用；.NET 9 起有 params ReadOnlySpan<T> 可免分配。");

        sb.AppendLine();
        sb.AppendLine("── 6. 三者的语义对比 ──");
        sb.AppendLine($"{"修饰符",-8}{"方向",-10}{"调用前需赋值",-14}{"方法内必须赋值",-14}典型用途");
        sb.AppendLine($"{"（无）",-8}{"入",-10}{"否",-14}{"否",-14}普通参数");
        sb.AppendLine($"{"ref",-8}{"双向",-10}{"是",-14}{"否",-14}原地修改调用方变量");
        sb.AppendLine($"{"out",-8}{"只出",-10}{"否",-14}{"是",-14}TryParse 模式");
        sb.AppendLine($"{"in",-8}{"只入",-10}{"是",-14}{"否（只读）",-14}大结构体免拷贝");

        sb.AppendLine();
        sb.AppendLine("── 7. 重载决议会因 ref/out/in 而不同 ──");
        sb.AppendLine("void F(int x) / void F(ref int x) / void F(in int x) 可以同时存在，");
        sb.AppendLine("但 void F(ref int x) 与 void F(out int x) **不能**共存——CLR 层面它们是同一个签名。");

        return sb.ToString().TrimEnd();
    }

    private static void MutateElements(int[] data) => data[0] = 999;

    private static void Rebind(int[] data) => data = new[] { 7, 7, 7 };

    private static void Double(ref int value) => value *= 2;

    private static void Swap(ref int a, ref int b) => (a, b) = (b, a);

    /// <summary>返回元组比 out 参数更现代，测试也更好写。</summary>
    internal static (bool Ok, int Quotient, int Remainder) Divide(int a, int b)
        => b == 0 ? (false, 0, 0) : (true, a / b, a % b);

    private static int SumByValue(BigStruct s) => s.A + s.B + s.C + s.D + s.E + s.F + s.G + s.H;

    private static int SumByIn(in BigStruct s) => s.A + s.B + s.C + s.D + s.E + s.F + s.G + s.H;

    private static int Sum(params int[] values) => values.Sum();

    internal readonly struct BigStruct(int a, int b, int c, int d, int e, int f, int g, int h)
    {
        public readonly int A = a, B = b, C = c, D = d, E = e, F = f, G = g, H = h;
    }
}
