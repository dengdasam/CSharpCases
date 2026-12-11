using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 075 题 · 不知所云（运算符优先级）
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case075;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case075
{
    private sealed class Person
    {
        public string? Name { get; init; }
        public Person? Manager { get; init; }
        public List<int> Scores { get; init; } = [];
    }

    public static void Run()
        {
            var sb = new System.Text.StringBuilder();

            ShowCaptured(sb, "1. ?? 与 ?: 的优先级：");
            string? a = null;
            var result1 = a ?? "默认";
            ShowCaptured(sb, $"   a ?? \"默认\"            = {result1}");
            var result2 = a ?? (false ? "真" : "假");
            ShowCaptured(sb, $"   a ?? (false ? 真 : 假) = {result2}（括号必加，否则解析差异会坑人）");
            ShowCaptured(sb, "   C# 里 ?? 的优先级低于 ?:，所以 a ?? b ? c : d 会被解析成 a ?? (b ? c : d)。");

            ShowCaptured(sb);
            ShowCaptured(sb, "2. ?. 与 ?? 组合成「安全取值 + 兜底」：");
            var p = new Person { Name = "张三", Manager = new Person { Name = "李四" } };
            var nobody = new Person();
            ShowCaptured(sb, $"   p.Manager?.Manager?.Name ?? \"(无上级)\"      = {p.Manager?.Manager?.Name ?? "(无上级)"}");
            ShowCaptured(sb, $"   nobody.Manager?.Manager?.Name ?? \"(无上级)\"   = {nobody.Manager?.Manager?.Name ?? "(无上级)"}");

            ShowCaptured(sb);
            ShowCaptured(sb, "3. ?. 与下标、方法调用的连续链：");
            ShowCaptured(sb, $"   p.Scores?.Count ?? 0        = {p.Scores?.Count ?? 0}");
            ShowCaptured(sb, $"   nobody.Scores?.FirstOrDefault() = {nobody.Scores?.FirstOrDefault()}（?.  短路，不会抛异常）");

            ShowCaptured(sb);
            ShowCaptured(sb, "4. 位运算与逻辑运算的优先级：");
            var t = true; var f = false;
            ShowCaptured(sb, $"   t | f & f   = {t | f & f}   （& 高于 |，等价于 t | (f & f)）");
            ShowCaptured(sb, $"   (t | f) & f = {(t | f) & f}");
            ShowCaptured(sb, "   ⚠ & / | 是位运算不短路，&& / || 才短路。写权限判断务必分清。");

            ShowCaptured(sb);
            ShowCaptured(sb, "5. 三元的结合性（右结合）：");
            var n = 7;
            var grade = n > 5 ? "大" : n > 0 ? "小正" : "非正";
            ShowCaptured(sb, $"   n=7 时 n>5 ? 大 : n>0 ? 小正 : 非正   = {grade}");
            ShowCaptured(sb, "   等价于 n>5 ? 大 : (n>0 ? 小正 : 非正)，右结合让链式三元能写，但可读性差。");

            ShowCaptured(sb);
            ShowCaptured(sb, "6. 复合赋值与自增（面试高频）：");
            int i = 5;
            var v1 = i++ + i++;
            ShowCaptured(sb, $"   int i=5; var v1 = i++ + i++;  → v1={v1}, i={i}（先取 5 再取 6，和为 11）");

            ShowCaptured(sb);
            ShowCaptured(sb, "结论：优先级表不用背，凡是连着 3 个以上运算符就加括号。");
        }
}
