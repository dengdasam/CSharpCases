namespace CSharpCases.Cases;

/// <summary>
/// 041 类的方法与变量：定义一个类，包含成员变量和方法。
/// 教学点：字段 vs 属性、实例成员 vs 静态成员、构造函数、
/// 以及 `this` 与方法签名重载。
/// </summary>
public static class Case041
{
    public static string Number => "041";
    public static string Title => "类的方法与变量";

    private sealed class Counter
    {
        // 静态字段：所有实例共享
        private static int _created;

        // 实例字段：每个对象一份
        private int _value;

        public Counter()
        {
            _created++;
        }

        public int Value => _value;                 // 只读计算属性
        public int Step { get; init; } = 1;         // init：创建后不可改
        public static int CreatedCount => _created;

        public void Increment() => _value += Step;
        public void Increment(int times)            // 方法重载
        {
            for (var i = 0; i < times; i++) Increment();
        }

        public override string ToString() => $"Counter(Value={_value}, Step={Step})";
    }

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        var a = new Counter();
        var b = new Counter { Step = 10 };

        sb.AppendLine($"新建两个实例后：CreatedCount = {Counter.CreatedCount}（静态字段，所有实例共享）");
        sb.AppendLine($"a = {a}，b = {b}");

        a.Increment();
        a.Increment(4);          // 重载：加 4 次
        b.Increment(3);

        sb.AppendLine();
        sb.AppendLine($"a.Increment(); a.Increment(4);  → a = {a}");
        sb.AppendLine($"b.Increment(3);                 → b = {b}");
        sb.AppendLine($"实例字段互不影响：a.Value={a.Value}, b.Value={b.Value}");

        sb.AppendLine();
        sb.AppendLine($"静态成员通过类型访问：Counter.CreatedCount = {Counter.CreatedCount}");
        sb.AppendLine("静态成员不能通过实例访问（编译器直接报错，比 Java 的警告更严格）。");

        return sb.ToString().TrimEnd();
    }
}
