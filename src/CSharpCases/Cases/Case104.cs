namespace CSharpCases.Cases;

/// <summary>
/// 104 解包与元组：<c>ValueTuple</c> 解构、<c>Deconstruct</c> 方法、<c>_</c> 弃元。
/// 对比 Python 的 <c>a, b = b, a</c>：C# 的元组交换靠的是编译器生成的临时变量 + 解构赋值，
/// 语义等价但底层是 <see cref="ValueTuple{T1,T2}"/> 这个结构体（值类型，栈上，零 GC 压力）。
/// </summary>
public static class Case104
{
    public static string Number => "104";
    public static string Title => "解包与元组";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        sb.AppendLine("── 1. 声明与解构 ──");
        var (name, age) = ("张三", 28);
        sb.AppendLine($"var (name, age) = (\"张三\", 28) → {name}, {age}");

        var point = (X: 3, Y: 5);
        sb.AppendLine($"(X: 3, Y: 5).X = {point.X}, .Y = {point.Y}（具名元素只是编译期别名，运行时字段叫 Item1/Item2）");
        sb.AppendLine($"typeof 打印出来是 {point.GetType().Name}，字段：{string.Join(", ", point.GetType().GetFields().Select(f => f.Name))}");

        sb.AppendLine();
        sb.AppendLine("── 2. 不用临时变量交换 ──");
        var a = 1;
        var b = 2;
        sb.AppendLine($"交换前：a={a}, b={b}");
        (a, b) = (b, a);
        sb.AppendLine($"交换后：a={a}, b={b}  ← 编译器会先建临时元组，所以不会互相覆盖");

        sb.AppendLine();
        sb.AppendLine("── 3. 弃元 _ ：只取需要的部分 ──");
        var (_, onlyY) = point;
        sb.AppendLine($"var (_, onlyY) = (3, 5) → onlyY = {onlyY}");
        sb.AppendLine($"（_ 是真正的弃元，不分配变量；多次使用 _ 也不会报重复定义）");
        var (_, _, third) = (1, 2, 3);
        sb.AppendLine($"var (_, _, third) = (1,2,3) → third = {third}");

        sb.AppendLine();
        sb.AppendLine("── 4. 自定义类型的解构 ──");
        var p = new Point3D(1.5, -2.5, 7);
        var (px, py, pz) = p;
        sb.AppendLine($"var (px, py, pz) = new Point3D(1.5, -2.5, 7) → {px}, {py}, {pz}");
        sb.AppendLine("实现方式：在类里写 public void Deconstruct(out double x, out double y, out double z)");

        sb.AppendLine();
        sb.AppendLine("── 5. 解构扩展方法：给别人的类型加解构 ──");
        var (y, m, d) = new DateTime(2026, 3, 7);
        sb.AppendLine($"var (y, m, d) = new DateTime(2026,3,7) → {y}, {m}, {d}（是我们自己写的扩展方法）");

        sb.AppendLine();
        sb.AppendLine("── 6. 元组作为返回值：替代 out 的现代写法 ──");
        sb.AppendLine($"TryDivide(10, 3) → {Format(TryDivide(10, 3))}");
        sb.AppendLine($"TryDivide(10, 0) → {Format(TryDivide(10, 0))}");
        sb.AppendLine("对比 Case103 的 out 版本，调用方不用先声明变量，可读性高一大截。");

        sb.AppendLine();
        sb.AppendLine("── 7. 元组的相等性与哈希 ──");
        sb.AppendLine($"(1, \"a\") == (1, \"a\") → {(1, "a") == (1, "a")}（ValueTuple 重写了 ==，按值比较）");
        sb.AppendLine($"new {{ X = 1 }}.Equals(new {{ X = 1 }}) → {new { X = 1 }.Equals(new { X = 1 })}（匿名类型同样按值比）");
        sb.AppendLine($"字典键可用元组：{DictDemo()}");
        sb.AppendLine("注意：ValueTuple 超过 7 个元素会用嵌套的 TRest 包装，此时 == 不比较 TRest，是个知名坑。");

        sb.AppendLine();
        sb.AppendLine("── 8. 元组 vs record：怎么选 ──");
        sb.AppendLine($"{"场景",-26}{"推荐",-16}理由");
        sb.AppendLine($"{"方法内临时返回两个值",-26}{"ValueTuple",-16}不定义类型，用完即弃");
        sb.AppendLine($"{"对外 API 的返回类型",-26}{"record",-16}有名字、能加文档、能加方法");
        sb.AppendLine($"{"需要序列化",-26}{"record",-16}ValueTuple 的字段名是 Item1/Item2，JSON 很难看");

        return sb.ToString().TrimEnd();
    }

    private static string Format((bool Ok, int Result) t) => t.Ok ? $"成功，商 = {t.Result}" : "失败（除数为 0）";

    internal static (bool Ok, int Result) TryDivide(int a, int b) => b == 0 ? (false, 0) : (true, a / b);

    private static string DictDemo()
    {
        var map = new Dictionary<(int Row, int Col), string> { [(0, 1)] = "第一行第二列" };
        return map.TryGetValue((0, 1), out var v) ? v : "(未命中)";
    }

    internal sealed class Point3D(double x, double y, double z)
    {
        public double X { get; } = x;
        public double Y { get; } = y;
        public double Z { get; } = z;

        /// <summary>解构方法名必须叫 Deconstruct，且参数全是 out。</summary>
        public void Deconstruct(out double dx, out double dy, out double dz)
        {
            dx = X;
            dy = Y;
            dz = Z;
        }
    }
}

internal static class Case104Extensions
{
    /// <summary>给 DateTime 加解构能力——扩展方法也能参与解构语法。</summary>
    public static void Deconstruct(this DateTime dt, out int year, out int month, out int day)
    {
        year = dt.Year;
        month = dt.Month;
        day = dt.Day;
    }
}
