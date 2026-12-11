using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 034 题 · 调用函数
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case034;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case034
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        // 1. 静态方法
        ShowCaptured(sb, $"1. 静态方法 SayHello(\"C#\")      → {SayHello("C#")}");

        // 2. 实例方法
        var calc = new Calculator(10);
        ShowCaptured(sb, $"2. 实例方法 calc.Add(5)          → {calc.Add(5)}");

        // 3. 委托：Action（无返回值）/ Func（有返回值）
        Action<string> logger = Console.WriteLine;
        Func<int, int, int> add = (a, b) => a + b;
        ShowCaptured(sb, $"3. Func 委托 add(3, 4)           → {add(3, 4)}");
        ShowCaptured(sb, $"   Action 委托可指向已有方法      → {logger.Method.Name}");

        // 4. 局部函数
        int Twice(int x) => x * 2;
        ShowCaptured(sb, $"4. 局部函数 Twice(21)            → {Twice(21)}");

        // 5. 方法组转换 + 委托链
        Func<int, int> pipeline = Twice;
        pipeline += x => x + 1;
        ShowCaptured(sb, $"5. 委托链 Twice 再 +1 作用于 10   → {pipeline(10)}   （先 ×2 再 +1）");
        var result = pipeline(10);
        ShowCaptured(sb, $"   pipeline.GetInvocationList().Length = {pipeline.GetInvocationList().Length}（只有最后一个的返回值有效）");

        ShowCaptured(sb);
        ShowCaptured(sb, "要点：方法和委托的区别在于「谁持有状态」。委托可序列化组合，方法只能直接调。");
    }

    internal static string SayHello(string name) => $"Hello, {name}!";

    private sealed class Calculator(int seed)
    {
        public int Add(int x) => seed + x;
    }
}
