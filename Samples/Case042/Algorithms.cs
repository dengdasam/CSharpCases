using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 042 题 · 变量作用域（含 043）
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case042;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case042
{
    private static int _staticField = 100;      // 静态字段：全类型共享

    private sealed class Demo
    {
        public int InstanceField = 200;          // 实例字段：每对象一份
    }

    public static void Run()
        {
            var sb = new System.Text.StringBuilder();

            // 1. 局部变量
            var local = 1;
            ShowCaptured(sb, $"1. 局部变量 local = {local}（只在 Run() 方法内可见）");

            // 2. 块作用域
            {
                var blockOnly = 2;
                ShowCaptured(sb, $"2. 块内变量 blockOnly = {blockOnly}（出了这对花括号就消失，编译器直接禁止块外引用）");
            }

            // 3. 静态字段 vs 实例字段
            var obj = new Demo();
            var obj2 = new Demo();
            ShowCaptured(sb);
            ShowCaptured(sb, $"3. 静态字段 _staticField = {_staticField}（所有实例/方法共享）");
            ShowCaptured(sb, $"   实例字段 obj.InstanceField = {obj.InstanceField}、obj2 = {obj2.InstanceField}（各自独立）");

            _staticField += 100;
            obj.InstanceField += 100;

            var obj3 = new Demo();
            ShowCaptured(sb, $"   改完后：_staticField = {_staticField}（obj3 也看到新值）");
            ShowCaptured(sb, $"           obj.InstanceField = {obj.InstanceField}（改过的那个），obj3.InstanceField = {obj3.InstanceField}（仍是初值）");

            // 4. 闭包捕获
            var captured = 0;
            Action bump = () => captured++;
            bump();
            bump();
            ShowCaptured(sb);
            ShowCaptured(sb, $"4. 闭包捕获 captured = {captured}（局部变量被 lambda 引用后，寿命延长到委托销毁）");

            // 5. foreach 循环变量每轮独立
            var closures = new List<Func<int>>();
            foreach (var i in new[] { 1, 2, 3 }) closures.Add(() => i);
            ShowCaptured(sb, $"5. foreach 里捕获循环变量：{string.Join(",", closures.Select(f => f()))}（C# 5+ 起每轮独立，不是 3,3,3）");

            // 6. 值传递 vs ref/out
            var x = 10;
            PassByValue(x);
            ShowCaptured(sb);
            ShowCaptured(sb, $"6. 值传递后 x = {x}（方法改的是副本）");

            PassByRef(ref x);
            ShowCaptured(sb, $"   ref 传递后 x = {x}（指向调用方的变量）");

            Initialize(out var y);
            ShowCaptured(sb, $"   out 传递后 y = {y}（方法必须负责赋值）");

            ShowCaptured(sb);
            ShowCaptured(sb, "作用域总结：");
            ShowCaptured(sb, "  局部变量 → 方法/块内；实例字段 → 对象生命周期；静态字段 → 进程生命周期");
            ShowCaptured(sb, "  C# 默认按值传递，要让方法改调用方的变量必须用 ref/out");
            ShowCaptured(sb, "  静态类不能有实例字段（编译错误 CS0708），本节的实例字段用嵌套类 Demo 演示");
        }

    private static void PassByValue(int v) => v = 999;

    private static void PassByRef(ref int v) => v = 999;

    private static void Initialize(out int v) => v = 42;
}
