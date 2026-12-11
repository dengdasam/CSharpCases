namespace CSharpCases.Cases;

/// <summary>
/// 087 访问类成员：public / private / internal / protected / private protected 的区别。
/// 教学点：C# 的可见性修饰符比 Java 细，internal 是「程序集级」，
/// 同名程序集里到处可见但对外不可见 —— 这是类库设计的核心工具。
/// </summary>
public static class Case087
{
    public static string Number => "087";
    public static string Title => "访问类成员";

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

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();
        var b = new Base();
        var d = new Derived();

        sb.AppendLine("同一程序集内、非子类代码能访问：");
        sb.AppendLine($"  b.Public              = {b.Public}  ✓");
        sb.AppendLine($"  b.Internal            = {b.Internal}  ✓（internal 见程序集，不看继承）");
        sb.AppendLine($"  b.ProtectedInternal   = {b.ProtectedInternal}  ✓（protected OR internal，满足其一即可）");
        sb.AppendLine("  b.Protected            ✗ 编译错误：非子类不可见");
        sb.AppendLine("  b.PrivateProtected     ✗ 编译错误：必须同时是子类 + 同程序集");
        sb.AppendLine("  b.Private              ✗ 编译错误：仅本类可见");

        sb.AppendLine();
        sb.AppendLine("子类 Derived 内可访问的成员总和（Protected + ProtectedInternal + PrivateProtected）：");
        sb.AppendLine($"  d.ReachableInSubclass() = {d.ReachableInSubclass()}");

        sb.AppendLine();
        sb.AppendLine("Base 内部能看见全部（含 private）：");
        sb.AppendLine($"  b.SumAllAccessible()    = {b.SumAllAccessible()}");

        sb.AppendLine();
        sb.AppendLine("修饰符对比表：");
        sb.AppendLine("  修饰符                本类  子类  同程序集  其他程序集");
        sb.AppendLine("  public                 ✓     ✓      ✓         ✓");
        sb.AppendLine("  protected              ✓     ✓      ✗         ✗");
        sb.AppendLine("  internal               ✓     ✗*     ✓         ✗");
        sb.AppendLine("  protected internal     ✓     ✓      ✓         ✗");
        sb.AppendLine("  private protected      ✓     ✓(限同程序集)  ✗  ✗");
        sb.AppendLine("  private                ✓     ✗      ✗         ✗");
        sb.AppendLine("  * internal 对「不同程序集里的子类」不可见");

        sb.AppendLine();
        sb.AppendLine("默认可见性（不写修饰符）：");
        sb.AppendLine("  顶层类型 → internal；类成员 → private；接口成员 → public");
        sb.AppendLine("  这和 Java 的「包级私有」「成员默认包可见」都不一样，别凭直觉写。");

        return sb.ToString().TrimEnd();
    }
}
