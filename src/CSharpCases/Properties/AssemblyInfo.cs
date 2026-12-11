using System.Runtime.CompilerServices;

// 让测试项目能直接调用各题目的 internal 辅助方法，从而断言具体值，
// 而不只是检查控制台输出字符串。
[assembly: InternalsVisibleTo("CSharpCases.Tests")]
[assembly: InternalsVisibleTo("CSharpCases.WinForms.Tests")]
