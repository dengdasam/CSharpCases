namespace CSharpCases.Cases;

/// <summary>
/// 034 调用函数：定义一个函数并调用它。
/// 教学点：静态方法、实例方法、委托（Action/Func）、局部函数四种「函数」形态；
/// C# 里方法不是一等公民，想传递行为就用委托或表达式树。
/// </summary>
public static class Case034
{
    public static string Number => "034";
    public static string Title => "调用函数";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        // 1. 静态方法
        sb.AppendLine($"1. 静态方法 SayHello(\"C#\")      → {SayHello("C#")}");

        // 2. 实例方法
        var calc = new Calculator(10);
        sb.AppendLine($"2. 实例方法 calc.Add(5)          → {calc.Add(5)}");

        // 3. 委托：Action（无返回值）/ Func（有返回值）
        Action<string> logger = Console.WriteLine;
        Func<int, int, int> add = (a, b) => a + b;
        sb.AppendLine($"3. Func 委托 add(3, 4)           → {add(3, 4)}");
        sb.AppendLine($"   Action 委托可指向已有方法      → {logger.Method.Name}");

        // 4. 局部函数
        int Twice(int x) => x * 2;
        sb.AppendLine($"4. 局部函数 Twice(21)            → {Twice(21)}");

        // 5. 方法组转换 + 委托链
        Func<int, int> pipeline = Twice;
        pipeline += x => x + 1;
        sb.AppendLine($"5. 委托链 Twice 再 +1 作用于 10   → {pipeline(10)}   （先 ×2 再 +1）");
        var result = pipeline(10);
        sb.AppendLine($"   pipeline.GetInvocationList().Length = {pipeline.GetInvocationList().Length}（只有最后一个的返回值有效）");

        sb.AppendLine();
        sb.AppendLine("要点：方法和委托的区别在于「谁持有状态」。委托可序列化组合，方法只能直接调。");
        return sb.ToString().TrimEnd();
    }

    internal static string SayHello(string name) => $"Hello, {name}!";

    private sealed class Calculator(int seed)
    {
        public int Add(int x) => seed + x;
    }
}
