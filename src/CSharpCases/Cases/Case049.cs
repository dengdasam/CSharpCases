using System.Linq.Expressions;

namespace CSharpCases.Cases;

/// <summary>
/// 049 lambda：创建匿名函数并调用。
/// 教学点：委托 lambda（编译成 IL，最快）vs 表达式树（编译成数据结构，可翻译成 SQL）；
/// 演示把 lambda 当成数据来读取——这正是 EF Core / Dapper 能生成 SQL 的原理。
/// </summary>
public static class Case049
{
    public static string Number => "049";
    public static string Title => "lambda";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        // 1. 委托 lambda
        Func<int, int, int> add = (a, b) => a + b;
        Func<int, bool> isEven = x => x % 2 == 0;
        Action<string> print = s => sb.AppendLine($"   输出：{s}");

        sb.AppendLine($"1. 委托 lambda：add(3, 4) = {add(3, 4)}");
        sb.AppendLine($"   isEven(7) = {isEven(7)}，isEven(8) = {isEven(8)}");
        print("lambda 可以直接传给 Action");

        // 2. 表达式树：同一段代码被解析成数据结构
        Expression<Func<int, int, int>> expr = (a, b) => a + b;
        sb.AppendLine();
        sb.AppendLine("2. 表达式树：");
        sb.AppendLine($"   ToString() = {expr}");
        sb.AppendLine($"   根节点类型 = {expr.Body.NodeType}");
        if (expr.Body is BinaryExpression be)
        {
            sb.AppendLine($"   左操作数 = {be.Left}（{be.Left.NodeType}）");
            sb.AppendLine($"   右操作数 = {be.Right}（{be.Right.NodeType}）");
            sb.AppendLine($"   运算符   = {be.Method?.Name}");
        }
        var compiled = expr.Compile();
        sb.AppendLine($"   编译后执行 expr.Compile()(3, 4) = {compiled(3, 4)}");

        // 3. 实际价值：表达式树可遍历、可翻译
        Expression<Func<int, bool>> predicate = x => x > 10 && x % 2 == 0;
        sb.AppendLine();
        sb.AppendLine($"3. 复杂谓词：{predicate}");
        sb.AppendLine("   EF Core 就是遍历这棵树生成 WHERE x > 10 AND x % 2 = 0。");
        sb.AppendLine("   如果把 lambda 直接写成 Func<int,bool>（委托），就变成黑盒 IL，无法翻译。");

        var numbers = Enumerable.Range(1, 20).ToList();
        sb.AppendLine($"   在内存里跑同一条件：{string.Join(",", numbers.Where(predicate.Compile()))}");

        sb.AppendLine();
        sb.AppendLine("4. 闭包：lambda 捕获外部变量");
        var factor = 3;
        Func<int, int> times = x => x * factor;
        factor = 10;   // 捕获的是变量本身，不是快照
        sb.AppendLine($"   factor 改成 10 后 times(2) = {times(2)}（捕获引用，不是值）");

        return sb.ToString().TrimEnd();
    }
}
