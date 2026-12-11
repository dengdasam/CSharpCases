namespace CSharpCases.Cases;

/// <summary>
/// 109 模式匹配：<c>switch</c> 表达式 + 类型 / 属性 / 关系模式（对应 Python 的 <c>match-case</c>）。
/// 教学点：C# 的模式匹配比 Python 的 <c>match</c> 更「编译期化」——编译器会检查模式是否穷尽、
/// 是否互相遮蔽，所以写错了当场报错而不是运行时才知道。代价是语法更碎、括号更多。
/// </summary>
public static class Case109
{
    public static string Number => "109";
    public static string Title => "模式匹配";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        sb.AppendLine("── 1. switch 表达式：比语句更紧凑 ──");
        sb.AppendLine($"GradeOf(95) → {GradeOf(95)}");
        sb.AppendLine($"GradeOf(85) → {GradeOf(85)}");
        sb.AppendLine($"GradeOf(59) → {GradeOf(59)}");
        sb.AppendLine("写法：x switch { 模式 => 结果, ... , _ => 兜底 } —— 每个分支返回值而不是 break");

        sb.AppendLine();
        sb.AppendLine("── 2. 关系模式：>= <= > < 直接写 ──");
        foreach (var score in new[] { 100, 90, 60, 0 })
            sb.AppendLine($"  GradeOf({score,3}) → {GradeOf(score)}");

        sb.AppendLine();
        sb.AppendLine("── 3. 类型模式：代替 is + 强转 ──");
        object[] samples = [42, "hello", 3.14, new Person109("张三", 28), new[] { 1, 2 }, null];
        foreach (var s in samples)
            sb.AppendLine($"  Describe({Show(s),-26}) → {Describe(s)}");

        sb.AppendLine();
        sb.AppendLine("对比老写法：");
        sb.AppendLine("  if (obj is Person109 p) { use p }                  ← C# 7 的 is 模式");
        sb.AppendLine("  var p = obj as Person109; if (p != null) { ... }   ← C# 5 时代的写法");
        sb.AppendLine("  if (obj.GetType() == typeof(Person109)) { ... }    ← 精确匹配，含子类会失败");

        sb.AppendLine();
        sb.AppendLine("── 4. 属性模式：按字段/属性解构 ──");
        var people = new[]
        {
            new Person109("张三", 28),
            new Person109("李四", 65),
            new Person109("王五", 0),
        };
        foreach (var p in people)
            sb.AppendLine($"  {p} → {AgeGroup(p)}");

        sb.AppendLine();
        sb.AppendLine("嵌套属性模式：");
        var orders = new[]
        {
            new Order109("A1", new Person109("张三", 28), 199m),
            new Order109("A2", new Person109("李四", 17), 599m),
            new Order109("A3", new Person109("王五", 70), 50m),
        };
        foreach (var o in orders)
            sb.AppendLine($"  {o.Id} 客户 {o.Customer.Name}({o.Customer.Age}) 金额 {o.Amount} → {Discount(o)}");

        sb.AppendLine();
        sb.AppendLine("── 5. when 守卫：模式不够用时补条件 ──");
        foreach (var n in new[] { 3, 7, 0, -5 })
            sb.AppendLine($"  ClassifyNumber({n,3}) → {ClassifyNumber(n)}");

        sb.AppendLine();
        sb.AppendLine("── 6. 组合模式：and / or / not ──");
        foreach (var c in new[] { 'a', 'Z', '5', ' ' })
            sb.AppendLine($"  ClassifyChar('{c}') → {ClassifyChar(c)}");

        sb.AppendLine();
        sb.AppendLine("── 7. 元组模式：多值同时匹配（最有 Python match 味道的一块）──");
        sb.AppendLine($"  RockPaperScissors(\"石头\", \"剪刀\") → {RockPaperScissors("石头", "剪刀")}");
        sb.AppendLine($"  RockPaperScissors(\"石头\", \"布\")   → {RockPaperScissors("石头", "布")}");
        sb.AppendLine($"  RockPaperScissors(\"布\", \"布\")     → {RockPaperScissors("布", "布")}");

        sb.AppendLine();
        sb.AppendLine("车道朝向的例子（坐标 + 方向 → 走势）：");
        foreach (var (x, y) in new[] { (1, 0), (0, 1), (-1, 0), (0, -1), (0, 0) })
            sb.AppendLine($"  ({x,2},{y,2}) → {Direction(x, y)}");

        sb.AppendLine();
        sb.AppendLine("── 8. switch 表达式是「表达式」，可以放在任何地方 ──");
        var price = 100m;
        var final = price * (DiscoutRate(price));
        sb.AppendLine($"100 × DiscoutRate(100m) → {final}（switch 表达式直接参与算术）");

        sb.AppendLine();
        sb.AppendLine("── 9. 穷尽性：C# 比 Python 严格 ──");
        sb.AppendLine("对 enum 做 switch 时，如果漏了成员，编译器给 CS8509「switch 表达式未处理全部可能值」。");
        sb.AppendLine("不加 _ 兜底还能编译通过的唯一情况是「所有成员都被覆盖」，这正是想要的安全网。");

        return sb.ToString().TrimEnd();
    }

    private static string Show(object? o) => o switch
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
