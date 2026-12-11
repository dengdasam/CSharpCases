using System.Runtime.CompilerServices;

namespace CSharpCases.Cases;

/// <summary>
/// 027 递归输出：用递归倒序输出一组数据，并演示递归深度上限。
/// 教学点：RuntimeHelpers.EnsureSufficientExecutionStack() 可安全探测栈余量，
/// 比裸递归撞 StackOverflow（进程直接终止、无异常可捕获）安全得多。
/// </summary>
public static class Case027
{
    public static string Number => "027";
    public static string Title => "递归输出";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        var data = new[] { 1, 2, 3, 4, 5 };
        sb.AppendLine("正序：");
        sb.AppendLine("  " + string.Join(" → ", data));
        sb.AppendLine("递归倒序：");
        sb.AppendLine("  " + string.Join(" → ", ReverseRecursive(data, 0, new List<int>())));

        sb.AppendLine();
        sb.AppendLine("递归深度探测（每 1000 层检查一次栈余量）：");
        var safeDepth = ProbeDepth(limit: 100_000);
        sb.AppendLine($"  安全递到第 {safeDepth} 层停下（未触发 StackOverflow）");
        sb.AppendLine("  说明：C# 的 StackOverflowException 无法 try/catch，进程会直接被杀；");
        sb.AppendLine("        所以深递归前先调 EnsureSufficientExecutionStack，或直接改写成循环/显式栈。");

        return sb.ToString().TrimEnd();
    }

    internal static List<int> ReverseRecursive(int[] data, int index, List<int> acc)
    {
        if (index < data.Length) ReverseRecursive(data, index + 1, acc);
        if (index < data.Length) acc.Add(data[index]);
        return acc;
    }

    /// <summary>逐层下潜，栈余量不足时优雅返回当前深度。</summary>
    internal static int ProbeDepth(int limit)
    {
        var depth = 0;

        void Descend()
        {
            depth++;
            if (depth >= limit) return;
            if (depth % 1000 == 0)
            {
                try
                {
                    RuntimeHelpers.EnsureSufficientExecutionStack();
                }
                catch (InsufficientExecutionStackException)
                {
                    return;   // 栈快满了，别再往下
                }
            }
            Descend();
        }

        Descend();
        return depth;
    }
}
