namespace CSharpCases.Cases;

/// <summary>
/// 042 / 043 变量作用域（含原题 043「作用域、类的方法与变量」）。
/// 教学点：局部变量、块作用域、静态字段、实例字段、闭包捕获、ref/out 三种作用域穿透方式。
/// 注意：题目类是静态类（为了被反射发现），所以实例字段放在嵌套类 Demo 里演示。
/// </summary>
public static class Case042
{
    public static string Number => "042";
    public static string Title => "变量作用域（含 043）";

    private static int _staticField = 100;      // 静态字段：全类型共享

    private sealed class Demo
    {
        public int InstanceField = 200;          // 实例字段：每对象一份
    }

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        // 1. 局部变量
        var local = 1;
        sb.AppendLine($"1. 局部变量 local = {local}（只在 Run() 方法内可见）");

        // 2. 块作用域
        {
            var blockOnly = 2;
            sb.AppendLine($"2. 块内变量 blockOnly = {blockOnly}（出了这对花括号就消失，编译器直接禁止块外引用）");
        }

        // 3. 静态字段 vs 实例字段
        var obj = new Demo();
        var obj2 = new Demo();
        sb.AppendLine();
        sb.AppendLine($"3. 静态字段 _staticField = {_staticField}（所有实例/方法共享）");
        sb.AppendLine($"   实例字段 obj.InstanceField = {obj.InstanceField}、obj2 = {obj2.InstanceField}（各自独立）");

        _staticField += 100;
        obj.InstanceField += 100;

        var obj3 = new Demo();
        sb.AppendLine($"   改完后：_staticField = {_staticField}（obj3 也看到新值）");
        sb.AppendLine($"           obj.InstanceField = {obj.InstanceField}（改过的那个），obj3.InstanceField = {obj3.InstanceField}（仍是初值）");

        // 4. 闭包捕获
        var captured = 0;
        Action bump = () => captured++;
        bump();
        bump();
        sb.AppendLine();
        sb.AppendLine($"4. 闭包捕获 captured = {captured}（局部变量被 lambda 引用后，寿命延长到委托销毁）");

        // 5. foreach 循环变量每轮独立
        var closures = new List<Func<int>>();
        foreach (var i in new[] { 1, 2, 3 }) closures.Add(() => i);
        sb.AppendLine($"5. foreach 里捕获循环变量：{string.Join(",", closures.Select(f => f()))}（C# 5+ 起每轮独立，不是 3,3,3）");

        // 6. 值传递 vs ref/out
        var x = 10;
        PassByValue(x);
        sb.AppendLine();
        sb.AppendLine($"6. 值传递后 x = {x}（方法改的是副本）");

        PassByRef(ref x);
        sb.AppendLine($"   ref 传递后 x = {x}（指向调用方的变量）");

        Initialize(out var y);
        sb.AppendLine($"   out 传递后 y = {y}（方法必须负责赋值）");

        sb.AppendLine();
        sb.AppendLine("作用域总结：");
        sb.AppendLine("  局部变量 → 方法/块内；实例字段 → 对象生命周期；静态字段 → 进程生命周期");
        sb.AppendLine("  C# 默认按值传递，要让方法改调用方的变量必须用 ref/out");
        sb.AppendLine("  静态类不能有实例字段（编译错误 CS0708），本节的实例字段用嵌套类 Demo 演示");

        return sb.ToString().TrimEnd();
    }

    private static void PassByValue(int v) => v = 999;

    private static void PassByRef(ref int v) => v = 999;

    private static void Initialize(out int v) => v = 42;
}
