namespace CSharpCases.Cases;

/// <summary>
/// 076 做函数：定义一个带默认参数和命名参数的函数。
/// 教学点：可选参数必须在参数表末尾、可选值必须是编译期常量、
/// 调用时用命名参数可以跳过前序可选参数（Python 只支持关键字参数，C# 靠命名实参）。
/// </summary>
public static class Case076
{
    public static string Number => "076";
    public static string Title => "做函数";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        sb.AppendLine("定义：Greet(string name, string greeting = \"你好\", bool excited = false)");
        sb.AppendLine();
        sb.AppendLine($"Greet(\"张三\")                          → {Greet("张三")}");
        sb.AppendLine($"Greet(\"李四\", \"Hello\")                → {Greet("李四", "Hello")}");
        sb.AppendLine($"Greet(\"王五\", excited: true)           → {Greet("王五", excited: true)}");
        sb.AppendLine($"Greet(excited: true, name: \"赵六\")      → {Greet(excited: true, name: "赵六")}");
        sb.AppendLine($"Greet(\"钱七\", \"嗨\", true)             → {Greet("钱七", "嗨", true)}");

        sb.AppendLine();
        sb.AppendLine("params 变长参数：");
        sb.AppendLine($"   Sum()                → {Sum()}");
        sb.AppendLine($"   Sum(1)               → {Sum(1)}");
        sb.AppendLine($"   Sum(1, 2, 3, 4, 5)   → {Sum(1, 2, 3, 4, 5)}");
        sb.AppendLine($"   Sum([.. Enumerable.Range(1, 100)]) → {Sum([.. Enumerable.Range(1, 100)])}（直接把数组摊开传）");

        sb.AppendLine();
        sb.AppendLine("返回多个值：元组比 out 参数清爽");
        var (min, max, avg) = Stats(3, 1, 4, 1, 5, 9);
        sb.AppendLine($"   Stats(3,1,4,1,5,9) → min={min}, max={max}, avg={avg:F2}");

        sb.AppendLine();
        sb.AppendLine("局部函数：只在本方法内可见，可捕获外层局部变量");
        var factor = 3;
        int Times(int x) => x * factor;
        sb.AppendLine($"   factor=3 时 Times(7) = {Times(7)}");

        sb.AppendLine();
        sb.AppendLine("注意：可选参数值在编译时被写死进调用方 IL。");
        sb.AppendLine("  改了库里的默认值，引用方不重新编译就还是旧值 —— 这是 DLL Hell 的经典坑。");

        return sb.ToString().TrimEnd();
    }

    internal static string Greet(string name, string greeting = "你好", bool excited = false) =>
        $"{greeting}，{name}{(excited ? "！" : "。")}";

    internal static int Sum(params int[] values) => values.Sum();

    internal static (int Min, int Max, double Avg) Stats(params int[] values) =>
        (values.Min(), values.Max(), values.Average());
}
