using System.Linq.Expressions;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 049 题 · lambda
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case049;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case049
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        // 1. 委托 lambda
        Func<int, int, int> add = (a, b) => a + b;
        Func<int, bool> isEven = x => x % 2 == 0;
        Action<string> print = s =>
        ShowCaptured(sb, $"   输出：{s}");

        ShowCaptured(sb, $"1. 委托 lambda：add(3, 4) = {add(3, 4)}");
        ShowCaptured(sb, $"   isEven(7) = {isEven(7)}，isEven(8) = {isEven(8)}");
        print("lambda 可以直接传给 Action");

        // 2. 表达式树：同一段代码被解析成数据结构
        Expression<Func<int, int, int>> expr = (a, b) => a + b;
        ShowCaptured(sb);
        ShowCaptured(sb, "2. 表达式树：");
        ShowCaptured(sb, $"   ToString() = {expr}");
        ShowCaptured(sb, $"   根节点类型 = {expr.Body.NodeType}");
        if (expr.Body is BinaryExpression be)
        {
            ShowCaptured(sb, $"   左操作数 = {be.Left}（{be.Left.NodeType}）");
            ShowCaptured(sb, $"   右操作数 = {be.Right}（{be.Right.NodeType}）");
            ShowCaptured(sb, $"   运算符   = {be.Method?.Name}");
        }
        var compiled = expr.Compile();
        ShowCaptured(sb, $"   编译后执行 expr.Compile()(3, 4) = {compiled(3, 4)}");

        // 3. 实际价值：表达式树可遍历、可翻译
        Expression<Func<int, bool>> predicate = x => x > 10 && x % 2 == 0;
        ShowCaptured(sb);
        ShowCaptured(sb, $"3. 复杂谓词：{predicate}");
        ShowCaptured(sb, "   EF Core 就是遍历这棵树生成 WHERE x > 10 AND x % 2 = 0。");
        ShowCaptured(sb, "   如果把 lambda 直接写成 Func<int,bool>（委托），就变成黑盒 IL，无法翻译。");

        var numbers = Enumerable.Range(1, 20).ToList();
        ShowCaptured(sb, $"   在内存里跑同一条件：{string.Join(",", numbers.Where(predicate.Compile()))}");

        ShowCaptured(sb);
        ShowCaptured(sb, "4. 闭包：lambda 捕获外部变量");
        var factor = 3;
        Func<int, int> times = x => x * factor;
        factor = 10;   // 捕获的是变量本身，不是快照
        ShowCaptured(sb, $"   factor 改成 10 后 times(2) = {times(2)}（捕获引用，不是值）");
    }
}
