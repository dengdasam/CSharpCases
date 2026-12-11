using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 109 题 · 模式匹配
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case109;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case109
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        ShowCaptured(sb, "── 1. switch 表达式：比语句更紧凑 ──");
        ShowCaptured(sb, $"GradeOf(95) → {GradeOf(95)}");
        ShowCaptured(sb, $"GradeOf(85) → {GradeOf(85)}");
        ShowCaptured(sb, $"GradeOf(59) → {GradeOf(59)}");
        ShowCaptured(sb, "写法：x switch { 模式 => 结果, ... , _ => 兜底 } —— 每个分支返回值而不是 break");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 关系模式：>= <= > < 直接写 ──");
        foreach (var score in new[] { 100, 90, 60, 0 })
            ShowCaptured(sb, $"  GradeOf({score,3}) → {GradeOf(score)}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 类型模式：代替 is + 强转 ──");
        object[] samples = [42, "hello", 3.14, new Person109("张三", 28), new[] { 1, 2 }, null];
        foreach (var s in samples)
            ShowCaptured(sb, $"  Describe({Format_Show(s),-26}) → {Describe(s)}");

        ShowCaptured(sb);
        ShowCaptured(sb, "对比老写法：");
        ShowCaptured(sb, "  if (obj is Person109 p) { use p }                  ← C# 7 的 is 模式");
        ShowCaptured(sb, "  var p = obj as Person109; if (p != null) { ... }   ← C# 5 时代的写法");
        ShowCaptured(sb, "  if (obj.GetType() == typeof(Person109)) { ... }    ← 精确匹配，含子类会失败");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 属性模式：按字段/属性解构 ──");
        var people = new[]
        {
            new Person109("张三", 28),
            new Person109("李四", 65),
            new Person109("王五", 0),
        };
        foreach (var p in people)
            ShowCaptured(sb, $"  {p} → {AgeGroup(p)}");

        ShowCaptured(sb);
        ShowCaptured(sb, "嵌套属性模式：");
        var orders = new[]
        {
            new Order109("A1", new Person109("张三", 28), 199m),
            new Order109("A2", new Person109("李四", 17), 599m),
            new Order109("A3", new Person109("王五", 70), 50m),
        };
        foreach (var o in orders)
            ShowCaptured(sb, $"  {o.Id} 客户 {o.Customer.Name}({o.Customer.Age}) 金额 {o.Amount} → {Discount(o)}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. when 守卫：模式不够用时补条件 ──");
        foreach (var n in new[] { 3, 7, 0, -5 })
            ShowCaptured(sb, $"  ClassifyNumber({n,3}) → {ClassifyNumber(n)}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 组合模式：and / or / not ──");
        foreach (var c in new[] { 'a', 'Z', '5', ' ' })
            ShowCaptured(sb, $"  ClassifyChar('{c}') → {ClassifyChar(c)}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 元组模式：多值同时匹配（最有 Python match 味道的一块）──");
        ShowCaptured(sb, $"  RockPaperScissors(\"石头\", \"剪刀\") → {RockPaperScissors("石头", "剪刀")}");
        ShowCaptured(sb, $"  RockPaperScissors(\"石头\", \"布\")   → {RockPaperScissors("石头", "布")}");
        ShowCaptured(sb, $"  RockPaperScissors(\"布\", \"布\")     → {RockPaperScissors("布", "布")}");

        ShowCaptured(sb);
        ShowCaptured(sb, "车道朝向的例子（坐标 + 方向 → 走势）：");
        foreach (var (x, y) in new[] { (1, 0), (0, 1), (-1, 0), (0, -1), (0, 0) })
            ShowCaptured(sb, $"  ({x,2},{y,2}) → {Direction(x, y)}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. switch 表达式是「表达式」，可以放在任何地方 ──");
        var price = 100m;
        var final = price * (DiscoutRate(price));
        ShowCaptured(sb, $"100 × DiscoutRate(100m) → {final}（switch 表达式直接参与算术）");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 穷尽性：C# 比 Python 严格 ──");
        ShowCaptured(sb, "对 enum 做 switch 时，如果漏了成员，编译器给 CS8509「switch 表达式未处理全部可能值」。");
        ShowCaptured(sb, "不加 _ 兜底还能编译通过的唯一情况是「所有成员都被覆盖」，这正是想要的安全网。");
    }

    private static string Format_Show(object? o) => o switch
        {
            null => "null",
            string s => $"\"{s}\"",
            Array a => $"[{a.Length} 项数组]",
            Person109 p => $"[{p.Name}]",
            _ => o.ToString() ?? "?",
        };

    internal static string GradeOf(int score) => score switch
    {
        >= 90 => "优秀",
        >= 80 => "良好",
        >= 70 => "中等",
        >= 60 => "及格",
        _ => "不及格",
    };

    internal static string Describe(object? obj) => obj switch
    {
        null => "null 值",
        int n when n < 0 => $"负整数 {n}",
        int n => $"整数 {n}",
        string { Length: 0 } => "空字符串",
        string s => $"字符串 \"{s}\"（{s.Length} 个字符）",
        double d => $"浮点数 {d:F2}",
        Person109 { Age: >= 60 } p => $"老年人 {p.Name}",
        Person109 p => $"人 {p.Name}，{p.Age} 岁",
        System.Collections.IEnumerable e => $"可枚举序列，{e.Cast<object>().Count()} 项",
        _ => "未知类型",
    };

    internal static string AgeGroup(Person109 p) => p switch
    {
        { Age: 0 } => "婴儿",
        { Age: < 18 } => "未成年",
        { Age: < 60 } => "成年",
        _ => "老年",
    };

    internal static string Discount(Order109 o) => o switch
    {
        { Amount: > 500, Customer.Age: < 18 } => "大额未成年，需监护人确认",
        { Amount: > 500 } => "大额订单，9 折",
        { Customer.Age: >= 65 } => "老年优惠，95 折",
        _ => "无优惠",
    };

    internal static string ClassifyNumber(int n) => n switch
    {
        0 => "零",
        < 0 and >= -10 => "小负数",
        < 0 => "大负数",
        > 0 and <= 5 when n % 2 == 1 => "小奇数",
        > 0 and <= 5 => "小偶数",
        _ => "大正数",
    };

    internal static string ClassifyChar(char c) => c switch
    {
        >= 'a' and <= 'z' => "小写字母",
        >= 'A' and <= 'Z' => "大写字母",
        >= '0' and <= '9' => "数字",
        ' ' or '\t' or '\n' => "空白",
        _ => "其他",
    };

    internal static string RockPaperScissors(string a, string b) => (a, b) switch
    {
        ("石头", "剪刀") or ("剪刀", "布") or ("布", "石头") => "A 赢",
        ("石头", "布") or ("剪刀", "石头") or ("布", "剪刀") => "B 赢",
        _ when a == b => "平局",
        _ => "非法输入",
    };

    internal static string Direction(int x, int y) => (x, y) switch
    {
        (1, 0) => "向右",
        (-1, 0) => "向左",
        (0, 1) => "向下",
        (0, -1) => "向上",
        (0, 0) => "原地",
        _ => "斜向",
    };

    internal static decimal DiscoutRate(decimal amount) => amount switch
    {
        >= 1000 => 0.8m,
        >= 500 => 0.9m,
        >= 100 => 0.95m,
        _ => 1m,
    };

    internal sealed record Person109(string Name, int Age);

    internal sealed record Order109(string Id, Person109 Customer, decimal Amount);
}
