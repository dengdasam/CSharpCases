using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 104 题 · 解包与元组
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case104;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case104
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        ShowCaptured(sb, "── 1. 声明与解构 ──");
        var (name, age) = ("张三", 28);
        ShowCaptured(sb, $"var (name, age) = (\"张三\", 28) → {name}, {age}");

        var point = (X: 3, Y: 5);
        ShowCaptured(sb, $"(X: 3, Y: 5).X = {point.X}, .Y = {point.Y}（具名元素只是编译期别名，运行时字段叫 Item1/Item2）");
        ShowCaptured(sb, $"typeof 打印出来是 {point.GetType().Name}，字段：{string.Join(", ", point.GetType().GetFields().Select(f => f.Name))}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 不用临时变量交换 ──");
        var a = 1;
        var b = 2;
        ShowCaptured(sb, $"交换前：a={a}, b={b}");
        (a, b) = (b, a);
        ShowCaptured(sb, $"交换后：a={a}, b={b}  ← 编译器会先建临时元组，所以不会互相覆盖");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 弃元 _ ：只取需要的部分 ──");
        var (_, onlyY) = point;
        ShowCaptured(sb, $"var (_, onlyY) = (3, 5) → onlyY = {onlyY}");
        ShowCaptured(sb, $"（_ 是真正的弃元，不分配变量；多次使用 _ 也不会报重复定义）");
        var (_, _, third) = (1, 2, 3);
        ShowCaptured(sb, $"var (_, _, third) = (1,2,3) → third = {third}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 自定义类型的解构 ──");
        var p = new Point3D(1.5, -2.5, 7);
        var (px, py, pz) = p;
        ShowCaptured(sb, $"var (px, py, pz) = new Point3D(1.5, -2.5, 7) → {px}, {py}, {pz}");
        ShowCaptured(sb, "实现方式：在类里写 public void Deconstruct(out double x, out double y, out double z)");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 解构扩展方法：给别人的类型加解构 ──");
        var (y, m, d) = new DateTime(2026, 3, 7);
        ShowCaptured(sb, $"var (y, m, d) = new DateTime(2026,3,7) → {y}, {m}, {d}（是我们自己写的扩展方法）");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 元组作为返回值：替代 out 的现代写法 ──");
        ShowCaptured(sb, $"TryDivide(10, 3) → {Format(TryDivide(10, 3))}");
        ShowCaptured(sb, $"TryDivide(10, 0) → {Format(TryDivide(10, 0))}");
        ShowCaptured(sb, "对比 Case103 的 out 版本，调用方不用先声明变量，可读性高一大截。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 元组的相等性与哈希 ──");
        ShowCaptured(sb, $"(1, \"a\") == (1, \"a\") → {(1, "a") == (1, "a")}（ValueTuple 重写了 ==，按值比较）");
        ShowCaptured(sb, $"new {{ X = 1 }}.Equals(new {{ X = 1 }}) → {new { X = 1 }.Equals(new { X = 1 })}（匿名类型同样按值比）");
        ShowCaptured(sb, $"字典键可用元组：{DictDemo()}");
        ShowCaptured(sb, "注意：ValueTuple 超过 7 个元素会用嵌套的 TRest 包装，此时 == 不比较 TRest，是个知名坑。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 元组 vs record：怎么选 ──");
        ShowCaptured(sb, $"{"场景",-26}{"推荐",-16}理由");
        ShowCaptured(sb, $"{"方法内临时返回两个值",-26}{"ValueTuple",-16}不定义类型，用完即弃");
        ShowCaptured(sb, $"{"对外 API 的返回类型",-26}{"record",-16}有名字、能加文档、能加方法");
        ShowCaptured(sb, $"{"需要序列化",-26}{"record",-16}ValueTuple 的字段名是 Item1/Item2，JSON 很难看");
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
