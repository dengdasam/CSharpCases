namespace CSharpCases.Core;

/// <summary>
/// 题目契约。C# 不允许静态类实现接口，所以这里用「约定」而非接口：
/// 每个题目文件写一个 <c>public static class CaseNNN</c>，包含
/// <list type="bullet">
///   <item><c>public static string Number =&gt; "NNN"</c></item>
///   <item><c>public static string Title =&gt; "中文标题"</c></item>
///   <item><c>public static string Run()</c> 返回演示输出</item>
/// </list>
/// <see cref="CaseRunner"/> 用反射按形状发现它们，新增题目零注册。
/// </summary>
public static class CaseContract
{
    /// <summary>实现类的类名必须以此前缀开头。</summary>
    public const string TypePrefix = "Case";

    /// <summary>题目编号（string，如 "001"）。</summary>
    public const string NumberMember = "Number";

    /// <summary>题目标题（string）。</summary>
    public const string TitleMember = "Title";

    /// <summary>执行方法（public static string Run()）。</summary>
    public const string RunMember = "Run";
}

/// <summary>只包含元数据的题目快照，供列表/分发/测试使用。</summary>
public sealed record CaseInfo(string Number, string Title, Func<string> Invoke);
