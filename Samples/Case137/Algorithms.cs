using System.Text;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 137 题 · 单调栈
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case137;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case137
{
    public static void Run()
    {
        var sb = new StringBuilder();

        ShowCaptured(sb, "── 1. 下一个更大元素（Next Greater Element）──");
        int[] data = [2, 1, 2, 4, 3];
        var nge = NextGreater(data);
        ShowCaptured(sb, $"数组：{string.Join(", ", data)}");
        ShowCaptured(sb, "对每个位置，找它右边第一个比它大的数：");
        for (var i = 0; i < data.Length; i++)
        {
            var label = nge[i] < 0 ? "无" : nge[i].ToString();
            ShowCaptured(sb, $"  data[{i}]={data[i],2} → {label}");
        }
        ShowCaptured(sb, "没有更大元素的位置填 -1。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 栈里到底发生了什么（逐步追踪）──");
        int[] trace = [2, 1, 2, 4, 3];
        foreach (var line in NextGreaterTrace(trace))
        ShowCaptured(sb, "  " + line);
        ShowCaptured(sb, "规律：栈内下标对应的值始终单调递减（从栈底到栈顶）。");
        ShowCaptured(sb, "所以栈顶永远是「最近一个还在等答案、且值最小」的元素——新元素只要能吃掉栈顶，就一路吃下去。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 为什么是 O(n)：每个元素只进出栈一次 ──");
        var (pushes, pops) = NextGreaterStats(trace);
        ShowCaptured(sb, $"  数组长度 n={trace.Length}，Push 次数 = {pushes}，Pop 次数 = {pops}");
        ShowCaptured(sb, $"  总操作 = {pushes + pops} = 2n，所以是严格 O(n)，不是 O(n²)。");
        ShowCaptured(sb, "这是摊还分析的经典案例：虽然不是每次操作都 O(1)，但整体次数被 n 卡死。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 变体：下一个更小元素 ──");
        int[] data2 = [4, 2, 5, 1, 3];
        var nse = NextSmaller(data2);
        ShowCaptured(sb, $"数组：{string.Join(", ", data2)}");
        ShowCaptured(sb, $"下一个更小：[{string.Join(", ", nse.Select(x => x < 0 ? "无" : x.ToString()))}]");
        ShowCaptured(sb, "只需把比较符号从 `<` 换成 `>`，其余完全一样。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 实战：每日温度（等几天才升温）──");
        int[] temps = [73, 74, 75, 71, 69, 72, 76, 73];
        var waits = DailyTemperatures(temps);
        ShowCaptured(sb, $"温度：{string.Join(", ", temps)}");
        ShowCaptured(sb, $"等待：{string.Join(", ", waits)}");
        ShowCaptured(sb, "这是 LeetCode 739，面试高频。答案数组初始全 0，出栈时算出下标差就直接写进去。");
        ShowCaptured(sb, $"第 0 天 73°，第 {waits[0]} 天后到 74°；第 6 天 76° 之后再没更高 → 0。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 实战：柱状图最大矩形 ──");
        int[] heights = [2, 1, 5, 6, 2, 3];
        var maxArea = LargestRectangle(heights);
        ShowCaptured(sb, $"柱高：{string.Join(", ", heights)}");
        ShowCaptured(sb, $"最大矩形面积 = {maxArea}（用第 2、3 根柱子高 5、6，宽 2，面积 10）");
        ShowCaptured(sb, "这题的关键技巧：**在数组首尾各补一个 0**——补 0 让所有柱子都能被弹出，省掉收尾的 while。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 性能：单调栈 O(n) vs 朴素 O(n²) ──");
        const int N = 100_000;
        // 严格递减数组是朴素版的**最坏情况**：每个位置都要往后扫到底才发现没有更大值
        var worst = Enumerable.Range(0, N).Select(i => N - i).ToArray();

        var sw = System.Diagnostics.Stopwatch.StartNew();
        var fast = NextGreater(worst);
        var tFast = sw.Elapsed.TotalMilliseconds;

        sw.Restart();
        var slow = NextGreaterNaive(worst);
        var tSlow = sw.Elapsed.TotalMilliseconds;

        ShowCaptured(sb, $"  输入：严格递减数组（长度 {N:N0}），这是朴素版的最坏情况");
        ShowCaptured(sb, $"    单调栈    {tFast,8:F2} ms   ← 与数据形态无关，恒定 O(n)");
        ShowCaptured(sb, $"    朴素双层   {tSlow,8:F1} ms   ← 每个位置都扫到底，退化成 O(n²)");
        ShowCaptured(sb, $"    加速比 {tSlow / Math.Max(tFast, 0.001):F0}×，结果一致：{fast.SequenceEqual(slow)}");

        ShowCaptured(sb);
        var random = Enumerable.Range(0, N).Select(_ => Random.Shared.Next(0, 1_000_000)).ToArray();
        sw.Restart();
        var f2 = NextGreater(random);
        var tF2 = sw.Elapsed.TotalMilliseconds;
        sw.Restart();
        var s2 = NextGreaterNaive(random);
        var tS2 = sw.Elapsed.TotalMilliseconds;
        ShowCaptured(sb, $"  对照：随机数组同样 {N:N0} 个元素");
        ShowCaptured(sb, $"    单调栈    {tF2,8:F2} ms");
        ShowCaptured(sb, $"    朴素双层   {tS2,8:F1} ms   ← 随机数据下平均只需看一两个就 break，所以没那么惨");
        ShowCaptured(sb, $"    加速比 {tS2 / Math.Max(tF2, 0.001):F0}×，结果一致：{f2.SequenceEqual(s2)}");
        ShowCaptured(sb, "性能对比一定要用**最坏情况**测——随机数据会掩盖 O(n²) 的真实代价。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 单调栈能解决的四类问题 ──");
        var rows = new (string Problem, string StackKind, string Key)[]
        {
            ("下一个更大元素", "单调递减栈", "遇大出栈，出栈时确定答案"),
            ("下一个更小元素", "单调递增栈", "把大小比较反过来"),
            ("接雨水", "递减栈存下标", "出栈时用左右边界算宽度"),
            ("柱状图最大矩形", "递增栈存下标", "出栈时算面积，首尾补 0"),
        };
        ShowCaptured(sb, string.Format("{0,-20}{1,-18}{2}", "问题", "栈的类型", "关键动作"));
        foreach (var (p, k, key) in rows)
        ShowCaptured(sb, string.Format("{0,-20}{1,-18}{2}", p, k, key));

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 一句话总结 ──");
        ShowCaptured(sb, "单调栈 = 「还没找到答案的人排队」，队伍按值排好序，新人进来就把不如自己的全挤走。");
        ShowCaptured(sb, "写的时候记住三件事：栈里存**下标**不存值、出栈时**立刻**写答案、");
        ShowCaptured(sb, "不确定收尾逻辑就在数组头尾补哨兵（0 或 ±∞）。");
    }

    /// <summary>下一个更大元素：返回每个位置右边第一个更大值的下标，无则 -1。</summary>
        internal static int[] NextGreater(int[] data)
        {
            var result = new int[data.Length];
            Array.Fill(result, -1);
            var stack = new Stack<int>();                  // 存下标，对应值单调递减
            for (var i = 0; i < data.Length; i++)
            {
                while (stack.Count > 0 && data[stack.Peek()] < data[i])
                    result[stack.Pop()] = i;
                stack.Push(i);
            }
            return result;
        }

    /// <summary>下一个更小元素：返回每个位置右边第一个更小值的下标，无则 -1。</summary>
        internal static int[] NextSmaller(int[] data)
        {
            var result = new int[data.Length];
            Array.Fill(result, -1);
            var stack = new Stack<int>();
            for (var i = 0; i < data.Length; i++)
            {
                while (stack.Count > 0 && data[stack.Peek()] > data[i])
                    result[stack.Pop()] = i;
                stack.Push(i);
            }
            return result;
        }

    /// <summary>每日温度：返回每天需要等待多少天才会升温，不会升温填 0。</summary>
        internal static int[] DailyTemperatures(int[] temps)
        {
            var result = new int[temps.Length];
            var stack = new Stack<int>();
            for (var i = 0; i < temps.Length; i++)
            {
                while (stack.Count > 0 && temps[stack.Peek()] < temps[i])
                {
                    var prev = stack.Pop();
                    result[prev] = i - prev;
                }
                stack.Push(i);
            }
            return result;
        }

    /// <summary>柱状图中最大的矩形面积，单调递增栈 + 首尾补 0 哨兵。</summary>
        internal static long LargestRectangle(int[] heights)
        {
            var padded = new int[heights.Length + 2];
            Array.Copy(heights, 0, padded, 1, heights.Length);
            var stack = new Stack<int>();
            long best = 0;
            for (var i = 0; i < padded.Length; i++)
            {
                while (stack.Count > 0 && padded[stack.Peek()] > padded[i])
                {
                    var h = padded[stack.Pop()];
                    var width = i - stack.Peek() - 1;
                    best = Math.Max(best, (long)h * width);
                }
                stack.Push(i);
            }
            return best;
        }

    /// <summary>朴素 O(n²) 版本，仅用于性能对照。</summary>
        internal static int[] NextGreaterNaive(int[] data)
        {
            var result = new int[data.Length];
            for (var i = 0; i < data.Length; i++)
            {
                result[i] = -1;
                for (var j = i + 1; j < data.Length; j++)
                {
                    if (data[j] <= data[i]) continue;
                    result[i] = j;
                    break;
                }
            }
            return result;
        }

    /// <summary>返回逐步追踪日志，用于教学展示。</summary>
        internal static List<string> NextGreaterTrace(int[] data)
        {
            var lines = new List<string>();
            var stack = new Stack<int>();
            for (var i = 0; i < data.Length; i++)
            {
                var popped = new List<string>();
                while (stack.Count > 0 && data[stack.Peek()] < data[i])
                {
                    var idx = stack.Pop();
                    popped.Add($"data[{idx}]={data[idx]}");
                }
                var popText = popped.Count == 0 ? "" : $"  弹出 {string.Join(", ", popped)} 并写入答案 {i}";
                stack.Push(i);
                var stackText = string.Join(" ", stack.Reverse().Select(x => $"{data[x]}"));
                lines.Add($"i={i} 值={data[i],2} 栈内=[{stackText}]{popText}");
            }
            if (stack.Count > 0)
                lines.Add($"扫描结束，栈里还剩 [{string.Join(" ", stack.Reverse().Select(x => data[x]))}] → 这些位置没有更大元素");
            return lines;
        }

    /// <summary>统计 Push / Pop 次数，验证 O(n)。</summary>
        internal static (int Pushes, int Pops) NextGreaterStats(int[] data)
        {
            var pushes = 0;
            var pops = 0;
            var stack = new Stack<int>();
            for (var i = 0; i < data.Length; i++)
            {
                while (stack.Count > 0 && data[stack.Peek()] < data[i])
                {
                    stack.Pop();
                    pops++;
                }
                stack.Push(i);
                pushes++;
            }
            return (pushes, pops);
        }
}
