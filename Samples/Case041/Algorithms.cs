using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 041 题 · 类的方法与变量
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case041;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case041
{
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

    public static void Run()
        {
            var sb = new System.Text.StringBuilder();

            var a = new Counter();
            var b = new Counter { Step = 10 };

            ShowCaptured(sb, $"新建两个实例后：CreatedCount = {Counter.CreatedCount}（静态字段，所有实例共享）");
            ShowCaptured(sb, $"a = {a}，b = {b}");

            a.Increment();
            a.Increment(4);          // 重载：加 4 次
            b.Increment(3);

            ShowCaptured(sb);
            ShowCaptured(sb, $"a.Increment(); a.Increment(4);  → a = {a}");
            ShowCaptured(sb, $"b.Increment(3);                 → b = {b}");
            ShowCaptured(sb, $"实例字段互不影响：a.Value={a.Value}, b.Value={b.Value}");

            ShowCaptured(sb);
            ShowCaptured(sb, $"静态成员通过类型访问：Counter.CreatedCount = {Counter.CreatedCount}");
            ShowCaptured(sb, "静态成员不能通过实例访问（编译器直接报错，比 Java 的警告更严格）。");
        }
}
