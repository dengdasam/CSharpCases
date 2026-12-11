namespace CSharpCases.Cases;

/// <summary>
/// 075 不知所云（运算符优先级）：原 Python 题用一串嵌套表达式让人猜结果。
/// C# 侧重点是 `??`、`?.`、`?:`、`!=`、`&amp;&amp;` 的优先级与结合性；
/// 结论一律「加括号」——可读性比省两个字符重要得多。
/// </summary>
public static class Case075
{
    public static string Number => "075";
    public static string Title => "不知所云（运算符优先级）";

    private sealed class Person
    {
        public string? Name { get; init; }
        public Person? Manager { get; init; }
        public List<int> Scores { get; init; } = [];
    }

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        sb.AppendLine("1. ?? 与 ?: 的优先级：");
        string? a = null;
        var result1 = a ?? "默认";
        sb.AppendLine($"   a ?? \"默认\"            = {result1}");
        var result2 = a ?? (false ? "真" : "假");
        sb.AppendLine($"   a ?? (false ? 真 : 假) = {result2}（括号必加，否则解析差异会坑人）");
        sb.AppendLine("   C# 里 ?? 的优先级低于 ?:，所以 a ?? b ? c : d 会被解析成 a ?? (b ? c : d)。");

        sb.AppendLine();
        sb.AppendLine("2. ?. 与 ?? 组合成「安全取值 + 兜底」：");
        var p = new Person { Name = "张三", Manager = new Person { Name = "李四" } };
        var nobody = new Person();
        sb.AppendLine($"   p.Manager?.Manager?.Name ?? \"(无上级)\"      = {p.Manager?.Manager?.Name ?? "(无上级)"}");
        sb.AppendLine($"   nobody.Manager?.Manager?.Name ?? \"(无上级)\"   = {nobody.Manager?.Manager?.Name ?? "(无上级)"}");

        sb.AppendLine();
        sb.AppendLine("3. ?. 与下标、方法调用的连续链：");
        sb.AppendLine($"   p.Scores?.Count ?? 0        = {p.Scores?.Count ?? 0}");
        sb.AppendLine($"   nobody.Scores?.FirstOrDefault() = {nobody.Scores?.FirstOrDefault()}（?.  短路，不会抛异常）");

        sb.AppendLine();
        sb.AppendLine("4. 位运算与逻辑运算的优先级：");
        var t = true; var f = false;
        sb.AppendLine($"   t | f & f   = {t | f & f}   （& 高于 |，等价于 t | (f & f)）");
        sb.AppendLine($"   (t | f) & f = {(t | f) & f}");
        sb.AppendLine("   ⚠ & / | 是位运算不短路，&& / || 才短路。写权限判断务必分清。");

        sb.AppendLine();
        sb.AppendLine("5. 三元的结合性（右结合）：");
        var n = 7;
        var grade = n > 5 ? "大" : n > 0 ? "小正" : "非正";
        sb.AppendLine($"   n=7 时 n>5 ? 大 : n>0 ? 小正 : 非正   = {grade}");
        sb.AppendLine("   等价于 n>5 ? 大 : (n>0 ? 小正 : 非正)，右结合让链式三元能写，但可读性差。");

        sb.AppendLine();
        sb.AppendLine("6. 复合赋值与自增（面试高频）：");
        int i = 5;
        var v1 = i++ + i++;
        sb.AppendLine($"   int i=5; var v1 = i++ + i++;  → v1={v1}, i={i}（先取 5 再取 6，和为 11）");

        sb.AppendLine();
        sb.AppendLine("结论：优先级表不用背，凡是连着 3 个以上运算符就加括号。");
        return sb.ToString().TrimEnd();
    }
}
