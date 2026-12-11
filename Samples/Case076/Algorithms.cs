using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 076 题 · 做函数
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case076;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case076
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        ShowCaptured(sb, "定义：Greet(string name, string greeting = \"你好\", bool excited = false)");
        ShowCaptured(sb);
        ShowCaptured(sb, $"Greet(\"张三\")                          → {Greet("张三")}");
        ShowCaptured(sb, $"Greet(\"李四\", \"Hello\")                → {Greet("李四", "Hello")}");
        ShowCaptured(sb, $"Greet(\"王五\", excited: true)           → {Greet("王五", excited: true)}");
        ShowCaptured(sb, $"Greet(excited: true, name: \"赵六\")      → {Greet(excited: true, name: "赵六")}");
        ShowCaptured(sb, $"Greet(\"钱七\", \"嗨\", true)             → {Greet("钱七", "嗨", true)}");

        ShowCaptured(sb);
        ShowCaptured(sb, "params 变长参数：");
        ShowCaptured(sb, $"   Sum()                → {Sum()}");
        ShowCaptured(sb, $"   Sum(1)               → {Sum(1)}");
        ShowCaptured(sb, $"   Sum(1, 2, 3, 4, 5)   → {Sum(1, 2, 3, 4, 5)}");
        ShowCaptured(sb, $"   Sum([.. Enumerable.Range(1, 100)]) → {Sum([.. Enumerable.Range(1, 100)])}（直接把数组摊开传）");

        ShowCaptured(sb);
        ShowCaptured(sb, "返回多个值：元组比 out 参数清爽");
        var (min, max, avg) = Stats(3, 1, 4, 1, 5, 9);
        ShowCaptured(sb, $"   Stats(3,1,4,1,5,9) → min={min}, max={max}, avg={avg:F2}");

        ShowCaptured(sb);
        ShowCaptured(sb, "局部函数：只在本方法内可见，可捕获外层局部变量");
        var factor = 3;
        int Times(int x) => x * factor;
        ShowCaptured(sb, $"   factor=3 时 Times(7) = {Times(7)}");

        ShowCaptured(sb);
        ShowCaptured(sb, "注意：可选参数值在编译时被写死进调用方 IL。");
        ShowCaptured(sb, "  改了库里的默认值，引用方不重新编译就还是旧值 —— 这是 DLL Hell 的经典坑。");
    }

    internal static string Greet(string name, string greeting = "你好", bool excited = false) =>
            $"{greeting}，{name}{(excited ? "！" : "。")}";

    internal static int Sum(params int[] values) => values.Sum();

    internal static (int Min, int Max, double Avg) Stats(params int[] values) =>
        (values.Min(), values.Max(), values.Average());
}
