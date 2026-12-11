using System.Runtime.CompilerServices;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 027 题 · 递归输出
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case027;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case027
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        var data = new[] { 1, 2, 3, 4, 5 };
        ShowCaptured(sb, "正序：");
        ShowCaptured(sb, "  " + string.Join(" → ", data));
        ShowCaptured(sb, "递归倒序：");
        ShowCaptured(sb, "  " + string.Join(" → ", ReverseRecursive(data, 0, new List<int>())));

        ShowCaptured(sb);
        ShowCaptured(sb, "递归深度探测（每 1000 层检查一次栈余量）：");
        var safeDepth = ProbeDepth(limit: 100_000);
        ShowCaptured(sb, $"  安全递到第 {safeDepth} 层停下（未触发 StackOverflow）");
        ShowCaptured(sb, "  说明：C# 的 StackOverflowException 无法 try/catch，进程会直接被杀；");
        ShowCaptured(sb, "        所以深递归前先调 EnsureSufficientExecutionStack，或直接改写成循环/显式栈。");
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
