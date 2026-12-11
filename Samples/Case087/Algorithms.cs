using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 087 题 · 访问类成员
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case087;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case087
{
    private class Base
    {
        public int Public { get; } = 1;
        protected int Protected { get; } = 2;
        internal int Internal { get; } = 3;
        protected internal int ProtectedInternal { get; } = 4;
        private protected int PrivateProtected { get; } = 5;
        private int Private { get; } = 6;

        public int SumAllAccessible() => Protected + Internal + ProtectedInternal + PrivateProtected + Private;
    }

    private sealed class Derived : Base
        {
            // 子类只能访问 protected / protected internal / private protected
            public int ReachableInSubclass() => Protected + ProtectedInternal + PrivateProtected;
        }

    public static void Run()
        {
            var sb = new System.Text.StringBuilder();
            var b = new Base();
            var d = new Derived();

            ShowCaptured(sb, "同一程序集内、非子类代码能访问：");
            ShowCaptured(sb, $"  b.Public              = {b.Public}  ✓");
            ShowCaptured(sb, $"  b.Internal            = {b.Internal}  ✓（internal 见程序集，不看继承）");
            ShowCaptured(sb, $"  b.ProtectedInternal   = {b.ProtectedInternal}  ✓（protected OR internal，满足其一即可）");
            ShowCaptured(sb, "  b.Protected            ✗ 编译错误：非子类不可见");
            ShowCaptured(sb, "  b.PrivateProtected     ✗ 编译错误：必须同时是子类 + 同程序集");
            ShowCaptured(sb, "  b.Private              ✗ 编译错误：仅本类可见");

            ShowCaptured(sb);
            ShowCaptured(sb, "子类 Derived 内可访问的成员总和（Protected + ProtectedInternal + PrivateProtected）：");
            ShowCaptured(sb, $"  d.ReachableInSubclass() = {d.ReachableInSubclass()}");

            ShowCaptured(sb);
            ShowCaptured(sb, "Base 内部能看见全部（含 private）：");
            ShowCaptured(sb, $"  b.SumAllAccessible()    = {b.SumAllAccessible()}");

            ShowCaptured(sb);
            ShowCaptured(sb, "修饰符对比表：");
            ShowCaptured(sb, "  修饰符                本类  子类  同程序集  其他程序集");
            ShowCaptured(sb, "  public                 ✓     ✓      ✓         ✓");
            ShowCaptured(sb, "  protected              ✓     ✓      ✗         ✗");
            ShowCaptured(sb, "  internal               ✓     ✗*     ✓         ✗");
            ShowCaptured(sb, "  protected internal     ✓     ✓      ✓         ✗");
            ShowCaptured(sb, "  private protected      ✓     ✓(限同程序集)  ✗  ✗");
            ShowCaptured(sb, "  private                ✓     ✗      ✗         ✗");
            ShowCaptured(sb, "  * internal 对「不同程序集里的子类」不可见");

            ShowCaptured(sb);
            ShowCaptured(sb, "默认可见性（不写修饰符）：");
            ShowCaptured(sb, "  顶层类型 → internal；类成员 → private；接口成员 → public");
            ShowCaptured(sb, "  这和 Java 的「包级私有」「成员默认包可见」都不一样，别凭直觉写。");
        }
}
