using System.Text;

namespace CSharpCases.Cases;

/// <summary>
/// 137 单调栈：下一个更大元素。
/// 教学点：单调栈不是一种新的数据结构，而是「用栈维护一个单调序列」的技巧。
/// 核心洞察：从左往右扫描时，被压入栈的元素是**尚未找到答案**的元素；
/// 一旦遇到比自己大的数，就出栈并确定答案。每个元素进出栈各一次 → O(n)。
/// 朴素双层循环是 O(n²)，这个差距在 10 万元素上会非常明显。
/// </summary>
public static class Case137
{
    public static string Number => "137";
    public static string Title => "单调栈";

    public static string Run()
    {
        var sb = new StringBuilder();

        sb.AppendLine("── 1. 下一个更大元素（Next Greater Element）──");
        int[] data = [2, 1, 2, 4, 3];
        var nge = NextGreater(data);
        sb.AppendLine($"数组：{string.Join(", ", data)}");
        sb.AppendLine("对每个位置，找它右边第一个比它大的数：");
        for (var i = 0; i < data.Length; i++)
        {
            var label = nge[i] < 0 ? "无" : nge[i].ToString();
            sb.AppendLine($"  data[{i}]={data[i],2} → {label}");
        }
        sb.AppendLine("没有更大元素的位置填 -1。");

        sb.AppendLine();
        sb.AppendLine("── 2. 栈里到底发生了什么（逐步追踪）──");
        int[] trace = [2, 1, 2, 4, 3];
        foreach (var line in NextGreaterTrace(trace)) sb.AppendLine("  " + line);
        sb.AppendLine("规律：栈内下标对应的值始终单调递减（从栈底到栈顶）。");
        sb.AppendLine("所以栈顶永远是「最近一个还在等答案、且值最小」的元素——新元素只要能吃掉栈顶，就一路吃下去。");

        sb.AppendLine();
        sb.AppendLine("── 3. 为什么是 O(n)：每个元素只进出栈一次 ──");
        var (pushes, pops) = NextGreaterStats(trace);
        sb.AppendLine($"  数组长度 n={trace.Length}，Push 次数 = {pushes}，Pop 次数 = {pops}");
        sb.AppendLine($"  总操作 = {pushes + pops} = 2n，所以是严格 O(n)，不是 O(n²)。");
        sb.AppendLine("这是摊还分析的经典案例：虽然不是每次操作都 O(1)，但整体次数被 n 卡死。");

        sb.AppendLine();
        sb.AppendLine("── 4. 变体：下一个更小元素 ──");
        int[] data2 = [4, 2, 5, 1, 3];
        var nse = NextSmaller(data2);
        sb.AppendLine($"数组：{string.Join(", ", data2)}");
        sb.AppendLine($"下一个更小：[{string.Join(", ", nse.Select(x => x < 0 ? "无" : x.ToString()))}]");
        sb.AppendLine("只需把比较符号从 `<` 换成 `>`，其余完全一样。");

        sb.AppendLine();
        sb.AppendLine("── 5. 实战：每日温度（等几天才升温）──");
        int[] temps = [73, 74, 75, 71, 69, 72, 76, 73];
        var waits = DailyTemperatures(temps);
        sb.AppendLine($"温度：{string.Join(", ", temps)}");
        sb.AppendLine($"等待：{string.Join(", ", waits)}");
        sb.AppendLine("这是 LeetCode 739，面试高频。答案数组初始全 0，出栈时算出下标差就直接写进去。");
        sb.AppendLine($"第 0 天 73°，第 {waits[0]} 天后到 74°；第 6 天 76° 之后再没更高 → 0。");

        sb.AppendLine();
        sb.AppendLine("── 6. 实战：柱状图最大矩形 ──");
        int[] heights = [2, 1, 5, 6, 2, 3];
        var maxArea = LargestRectangle(heights);
        sb.AppendLine($"柱高：{string.Join(", ", heights)}");
        sb.AppendLine($"最大矩形面积 = {maxArea}（用第 2、3 根柱子高 5、6，宽 2，面积 10）");
        sb.AppendLine("这题的关键技巧：**在数组首尾各补一个 0**——补 0 让所有柱子都能被弹出，省掉收尾的 while。");

        sb.AppendLine();
        sb.AppendLine("── 7. 性能：单调栈 O(n) vs 朴素 O(n²) ──");
        const int N = 100_000;
        // 严格递减数组是朴素版的**最坏情况**：每个位置都要往后扫到底才发现没有更大值
        var worst = Enumerable.Range(0, N).Select(i => N - i).ToArray();

        var sw = System.Diagnostics.Stopwatch.StartNew();
        var fast = NextGreater(worst);
        var tFast = sw.Elapsed.TotalMilliseconds;

        sw.Restart();
        var slow = NextGreaterNaive(worst);
        var tSlow = sw.Elapsed.TotalMilliseconds;

        sb.AppendLine($"  输入：严格递减数组（长度 {N:N0}），这是朴素版的最坏情况");
        sb.AppendLine($"    单调栈    {tFast,8:F2} ms   ← 与数据形态无关，恒定 O(n)");
        sb.AppendLine($"    朴素双层   {tSlow,8:F1} ms   ← 每个位置都扫到底，退化成 O(n²)");
        sb.AppendLine($"    加速比 {tSlow / Math.Max(tFast, 0.001):F0}×，结果一致：{fast.SequenceEqual(slow)}");

        sb.AppendLine();
        var random = Enumerable.Range(0, N).Select(_ => Random.Shared.Next(0, 1_000_000)).ToArray();
        sw.Restart();
        var f2 = NextGreater(random);
        var tF2 = sw.Elapsed.TotalMilliseconds;
        sw.Restart();
        var s2 = NextGreaterNaive(random);
        var tS2 = sw.Elapsed.TotalMilliseconds;
        sb.AppendLine($"  对照：随机数组同样 {N:N0} 个元素");
        sb.AppendLine($"    单调栈    {tF2,8:F2} ms");
        sb.AppendLine($"    朴素双层   {tS2,8:F1} ms   ← 随机数据下平均只需看一两个就 break，所以没那么惨");
        sb.AppendLine($"    加速比 {tS2 / Math.Max(tF2, 0.001):F0}×，结果一致：{f2.SequenceEqual(s2)}");
        sb.AppendLine("性能对比一定要用**最坏情况**测——随机数据会掩盖 O(n²) 的真实代价。");

        sb.AppendLine();
        sb.AppendLine("── 8. 单调栈能解决的四类问题 ──");
        var rows = new (string Problem, string StackKind, string Key)[]
        {
            ("下一个更大元素", "单调递减栈", "遇大出栈，出栈时确定答案"),
            ("下一个更小元素", "单调递增栈", "把大小比较反过来"),
            ("接雨水", "递减栈存下标", "出栈时用左右边界算宽度"),
            ("柱状图最大矩形", "递增栈存下标", "出栈时算面积，首尾补 0"),
        };
        sb.AppendLine(string.Format("{0,-20}{1,-18}{2}", "问题", "栈的类型", "关键动作"));
        foreach (var (p, k, key) in rows) sb.AppendLine(string.Format("{0,-20}{1,-18}{2}", p, k, key));

        sb.AppendLine();
        sb.AppendLine("── 9. 一句话总结 ──");
        sb.AppendLine("单调栈 = 「还没找到答案的人排队」，队伍按值排好序，新人进来就把不如自己的全挤走。");
        sb.AppendLine("写的时候记住三件事：栈里存**下标**不存值、出栈时**立刻**写答案、");
        sb.AppendLine("不确定收尾逻辑就在数组头尾补哨兵（0 或 ±∞）。");

        return sb.ToString().TrimEnd();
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
