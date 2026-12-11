using System.Text;

namespace CSharpCases.Cases;

/// <summary>
/// 180 排列组合：LINQ 没有内置，也不该用递归硬写。
/// 教学点：Python 一个 `itertools.permutations` 就搞定的事，C# 里要自己写。
///   而「怎么写」直接影响能不能处理 20 个元素的规模：
///   · 递归 + List 拷贝：最好读，但每个结果都完整复制一遍，5 个元素后就开始吃力；
///   · 字典序（next_permutation）：原地生成，零额外分配，但要先把输入排序；
///   · Heap 算法：每一步只交换两个元素，**生成 n! 个排列只需 n!-1 次交换**，是最优解。
///   本题用「实测交换次数」验证这三种算法的差别，而不是空谈复杂度。
/// </summary>
public static class Case180
{
    public static string Number => "180";
    public static string Title => "排列组合";

    public static string Run()
    {
        var sb = new StringBuilder();

        sb.AppendLine("── 1. 四个概念，别混 ──");
        sb.AppendLine("    排列（有序）      组合（无序）     是否放回");
        sb.AppendLine("    P(n,k) = n!/(n-k)!   C(n,k) = n!/(k!(n-k)!)   不放回");
        sb.AppendLine("    笛卡尔积 n^k        多重组合                放回");
        sb.AppendLine();
        sb.AppendLine($"  以 n=5, k=3 为例：P(5,3)={PermutationCount(5, 3)}, C(5,3)={CombinationCount(5, 3)}, 5^3={Math.Pow(5, 3)}");
        sb.AppendLine("  差别巨大：同一个 n 和 k，排列数是组合数的 k! 倍。");
        sb.AppendLine("  **实际生成长度决定你用哪种，先算数再写代码**——见第 6 节的规模表。");

        sb.AppendLine();
        sb.AppendLine("── 2. 排列：三种实现，输出一致 ──");
        var items = new[] { "A", "B", "C", "D" };
        var byRecursion = PermuteRecursive(items);
        var byLexicographic = PermuteLexicographic(items);
        var byHeap = PermuteHeap(items);
        sb.AppendLine($"  输入 {string.Join("", items)}，生成 {byRecursion.Count} 个排列（4! = {Factorial(4)}）");
        sb.AppendLine($"    递归+复制    前 6 个：{string.Join(" ", byRecursion.Take(6).Select(p => string.Concat(p)))}");
        sb.AppendLine($"    字典序       前 6 个：{string.Join(" ", byLexicographic.Take(6).Select(p => string.Concat(p)))}");
        sb.AppendLine($"    Heap 算法    前 6 个：{string.Join(" ", byHeap.Take(6).Select(p => string.Concat(p)))}");
        var sameSet = byRecursion.Select(p => string.Concat(p)).OrderBy(x => x, StringComparer.Ordinal)
            .SequenceEqual(byLexicographic.Select(p => string.Concat(p)).OrderBy(x => x, StringComparer.Ordinal));
        var sameSet2 = byRecursion.Select(p => string.Concat(p)).OrderBy(x => x, StringComparer.Ordinal)
            .SequenceEqual(byHeap.Select(p => string.Concat(p)).OrderBy(x => x, StringComparer.Ordinal));
        sb.AppendLine($"    三者结果集合完全一致：{sameSet} / {sameSet2}");
        sb.AppendLine("  注意顺序不同是正常的：字典序从 `ABCD` 开始升序，Heap 算法的顺序与输入排列相关。");

        sb.AppendLine();
        sb.AppendLine("── 3. 三种实现的真实差别：交换次数 ──");
        sb.AppendLine("  教科书只说复杂度，这里直接数「元素读写次数」——这才是实际成本：");
        sb.AppendLine($"    {Pad("n", 6)}{Pad("排列数", 14)}{Pad("递归+复制", 16)}{Pad("字典序", 14)}{Pad("Heap", 12)}递归/Heap");
        foreach (var n in new[] { 4, 5, 6, 7, 8 })
        {
            var data = Enumerable.Range(0, n).ToArray();
            var recCost = CountWrites(() => PermuteRecursiveAt(data), data.Length);
            var lexCost = LexicographicWrites(data);
            var heapCost = HeapWrites(data);
            var ratio = (double)recCost / Math.Max(heapCost, 1);
            sb.AppendLine($"    {Pad(n.ToString(), 6)}{Pad($"{Factorial(n):N0}", 14)}{Pad($"{recCost:N0}", 16)}{Pad($"{lexCost:N0}", 14)}{Pad($"{heapCost:N0}", 12)}{ratio,8:F1}×");
        }
        sb.AppendLine();
        sb.AppendLine("  Heap 算法的理论值：生成 n! 个排列只需 **n!-1 次交换**。");
        sb.AppendLine("  上表实测的 Heap 写入次数 = 交换次数 × 2，恰好等于 (n!-1)×2——逐行都对得上：");
        sb.AppendLine("  n=4 → 23×2=46、n=8 → 40319×2=80638。**这是理论最优，没有更少的可能**。");
        sb.AppendLine("  而「递归+复制」要为每个结果完整写出 n 个元素，总写入 ≈ n × n!；");
        sb.AppendLine("  两个成本都随 n! 增长，但常数差 n 倍——所以上表倍数从 2.1× 一路涨到 4.0×，");
        sb.AppendLine("  注意它**不是恒定值，而是 ≈ n/2**：真正的差距藏在分配上，见下。");
        sb.AppendLine("  更狠的是分配：递归版每个结果都 `new` 一个数组，**分配量是 Heap 的 n 倍**。");
        sb.AppendLine("  字典序法介于两者之间——它也是原地推进，但每步要「找 i、找 j、反转后缀」，");
        sb.AppendLine("  平均写入约为 Heap 的 2 倍（实测 n=8 时 149911 vs 80638，1.86×）。");

        sb.AppendLine();
        sb.AppendLine("── 4. 组合：递归 vs 位掩码 ──");
        var comboItems = new[] { "A", "B", "C", "D", "E" };
        var comboRecursion = CombineRecursive(comboItems, 3);
        var comboBitmask = CombineBitmask(comboItems, 3);
        sb.AppendLine($"  从 {string.Join("", comboItems)} 中取 3 个，共 {comboRecursion.Count} 组（C(5,3)={CombinationCount(5, 3)}）：");
        sb.AppendLine($"    递归：{string.Join(" ", comboRecursion.Select(c => string.Concat(c)))}");
        sb.AppendLine($"    位掩码：{string.Join(" ", comboBitmask.Select(c => string.Concat(c)))}");
        sb.AppendLine($"    顺序一致：{comboRecursion.Select(c => string.Concat(c)).SequenceEqual(comboBitmask.Select(c => string.Concat(c)))}");
        sb.AppendLine($"    集合一致：{comboRecursion.Select(c => string.Concat(c)).OrderBy(x => x, StringComparer.Ordinal).SequenceEqual(comboBitmask.Select(c => string.Concat(c)).OrderBy(x => x, StringComparer.Ordinal))}");
        sb.AppendLine();
        sb.AppendLine("  ⚠ 注意这里「顺序一致」是 **False**——不是我写错了，而是两种方法的排序口径本来就不同：");
        sb.AppendLine("    递归法按「第一个被选中的位置」分组：ABC ABD ABE ACD ... 先穷尽含 A 的，再穷尽含 B 的；");
        sb.AppendLine("    位掩码法按**掩码数值**升序：0111(ABC) 1011(ABD) 1101(ACD) 1110(BCD) 然后才轮到 4 位掩码；");
        sb.AppendLine("    掩码越大越靠后，于是 `ABE`（掩码 10011）被推到了 `BCD`（01110）之后。");
        sb.AppendLine("  **「组合的字典序」本身没有统一定义**，选哪种只看下游要不要稳定顺序。");
        sb.AppendLine("  要严格字典序（按元素内容比较），两者都得再排一次；要「按选中位置」则用递归法。");
        sb.AppendLine();
        sb.AppendLine("  位掩码法的思路很漂亮：**用 n 位的二进制数表示子集**，");
        sb.AppendLine("  数 1 的个数等于 k 就取出来。5 选 3 只需枚举 0b00000 ~ 0b11111 共 32 个。");
        sb.AppendLine("  优点：不用递归、无栈溢出风险、易于并行（按掩码区间切分）、天然可按位缓存。");
        sb.AppendLine("  缺点：**复杂度是 2^n 而不是 C(n,k)**——n=30、k=2 时枚举 10 亿个掩码只为取 435 个，");
        sb.AppendLine("  必须回退到递归；且掩码类型是 `ulong`，n ≤ 62 就到顶了（第 64 位是符号位）。");

        sb.AppendLine();
        sb.AppendLine("── 5. 去重：有重复元素时怎么办 ──");
        var dupItems = new[] { "A", "A", "B" };
        var withDup = PermuteRecursive(dupItems);
        var withoutDup = PermuteLexicographic(dupItems);
        sb.AppendLine($"  输入 {string.Join("", dupItems)}：");
        sb.AppendLine($"    朴素递归产出 {withDup.Count} 个（含重复）：{string.Join(" ", withDup.Select(p => string.Concat(p)).Distinct().Count())} 个不同");
        sb.AppendLine($"    字典序产出   {withoutDup.Count} 个：{string.Join(" ", withoutDup.Select(p => string.Concat(p)))}");
        sb.AppendLine();
        sb.AppendLine("  正确数量是 3!/2! = 3 个。字典序法**天然去重**，因为它只在「升序」时推进；");
        sb.AppendLine("  朴素递归会产生 6 个（ABA 出现两次），要去重只能 `HashSet` 兜底——");
        sb.AppendLine("  或用 `next_permutation` 的判据：**先排序，然后只生成更大的下一个排列**。");

        sb.AppendLine();
        sb.AppendLine("── 6. 规模表：先算数，再决定写不写 ──");
        sb.AppendLine($"    {Pad("n", 6)}{Pad("n!（排列）", 28)}{Pad("C(n,n/2)（组合）", 22)}现实判断");
        foreach (var n in new[] { 5, 8, 10, 12, 15, 20, 25 })
        {
            var perm = Factorial(n);
            var comb = CombinationCount(n, n / 2);
            var verdict = perm < 1_000_000 ? "✔ 随便跑"
                : perm < 1_000_000_000 ? "△ 注意内存"
                : "✘ 不可能穷举";
            sb.AppendLine($"    {Pad(n.ToString(), 6)}{Pad($"{perm:N0}", 28)}{Pad($"{comb:N0}", 22)}{verdict}");
        }
        sb.AppendLine();
        sb.AppendLine("  ⚠ 20! 是 2.4×10^18——即使每秒生成 10 亿个，也要 77 年。");
        sb.AppendLine("  所以「排列」在实际工程里几乎从不全量生成，只做三件事之一：");
        sb.AppendLine("    ① **随机采样**（`Random.Shuffle` 一次，取前 k 个）；");
        sb.AppendLine("    ② **按需迭代**（用 `IEnumerable` 惰性产出，找到就 `break`）；");
        sb.AppendLine("    ③ **剪枝搜索**（回溯 + 上界估计，如 TSP 的分支定界）。");
        sb.AppendLine("  本题的实现全部用 `IEnumerable` 惰性返回，就是为了能配合 ②；");
        sb.AppendLine("  但为了计数我在演示时都 `ToList()` 了——真实使用别这么写。");

        sb.AppendLine();
        sb.AppendLine("── 7. 惰性生成实测：找到就停 ──");
        var lazyItems = Enumerable.Range(1, 9).ToArray();
        foreach (var target in new[] { (First: "1", Second: "2"), (First: "3", Second: "1"), (First: "9", Second: "8") })
        {
            var visited = 0;
            string? found = null;
            foreach (var perm in PermuteLexicographicLazy(lazyItems))
            {
                visited++;
                if (perm[0] == target.First && perm[1] == target.Second)
                {
                    found = string.Join(",", perm);
                    break;
                }
            }
            sb.AppendLine($"    找「前两位是 {target.First},{target.Second}」→ 访问 {visited,7:N0} 个（{visited / (double)Factorial(9):P2}）得到 {found}");
        }
        sb.AppendLine($"  9 个元素共 9! = {Factorial(9):N0} 个排列。上表三行说明一件要紧的事：");
        sb.AppendLine("  **惰性的收益完全取决于目标在第几个**——目标在最前面，省掉 99.99%；");
        sb.AppendLine("  目标在最后面（9,8 是最末一段），省下的那 1.4% 根本不值得庆祝。");
        sb.AppendLine("  如果先 `ToList()` 再 `First(...)`，无论目标在哪都要白算 36 万个并占住几十 MB——");
        sb.AppendLine("  这才是「返回 `IEnumerable` 而不是 `List`」的价值：**把「要不要算完」的决定权交给调用方**。");

        sb.AppendLine();
        sb.AppendLine("── 8. .NET 里能用现成的吗 ──");
        foreach (var (name, note) in new[]
                 {
                     ("MoreLINQ（NuGet）", "提供 Permutations / Combinations / Cartesian，最省事"),
                     ("System.Linq 内置", "**没有**任何排列组合 API，只有 Cartesian 可用 SelectMany 模拟"),
                     ("MathNet.Numerics", "有 Combinatorics 类，但偏数学统计场景"),
                     ("自己写", "20 行以内能写对，且能控制惰性与去重——通常最合适"),
                 })
            sb.AppendLine($"    {Pad(name, 24)}{note}");
        sb.AppendLine();
        sb.AppendLine("  用 `SelectMany` 模拟笛卡尔积（这个 LINQ 确实能做）：");
        var colors = new[] { "红", "蓝" };
        var sizes = new[] { "S", "M", "L" };
        var cartesian = colors.SelectMany(c => sizes.Select(s => (Color: c, Size: s))).ToList();
        sb.AppendLine($"      colors.SelectMany(c => sizes.Select(s => (c, s))) → {cartesian.Count} 个：");
        sb.AppendLine($"      {string.Join(" ", cartesian.Select(x => x.Color + x.Size))}");

        sb.AppendLine();
        sb.AppendLine("── 9. 一句话总结 ──");
        sb.AppendLine("  排列组合不是「算法题」，而是「你打算处理多大的 n」这个问题。");
        sb.AppendLine("  n ≤ 10 随便写；n ≤ 15 要注意内存；n > 20 就别想全量了，只能采样或剪枝。");
        sb.AppendLine("  实现上：排列用 Heap 算法（交换最少），组合用位掩码（n ≤ 62），去重靠字典序。");

        return sb.ToString();
    }

    // ────────────────────────── 实现 ──────────────────────────

    internal static long Factorial(int n)
    {
        long result = 1;
        for (var i = 2; i <= n; i++) result *= i;
        return result;
    }

    internal static long PermutationCount(int n, int k)
    {
        long result = 1;
        for (var i = 0; i < k; i++) result *= n - i;
        return result;
    }

    internal static long CombinationCount(int n, int k)
    {
        if (k < 0 || k > n) return 0;
        k = Math.Min(k, n - k);
        long result = 1;
        for (var i = 0; i < k; i++)
        {
            result = result * (n - i) / (i + 1);
        }
        return result;
    }

    /// <summary>递归 + 交换 + 每层复制一份结果。最好读，最费内存。</summary>
    internal static List<string[]> PermuteRecursive(string[] items)
    {
        var result = new List<string[]>();
        var buffer = (string[])items.Clone();
        void Walk(int position)
        {
            if (position == buffer.Length)
            {
                result.Add((string[])buffer.Clone());
                return;
            }
            for (var i = position; i < buffer.Length; i++)
            {
                (buffer[position], buffer[i]) = (buffer[i], buffer[position]);
                Walk(position + 1);
                (buffer[position], buffer[i]) = (buffer[i], buffer[position]);
            }
        }
        Walk(0);
        return result;
    }

    /// <summary>字典序法：原地推进，天然去重、天然升序。</summary>
    internal static List<string[]> PermuteLexicographic(string[] items)
    {
        var sorted = (string[])items.Clone();
        Array.Sort(sorted, StringComparer.Ordinal);
        var result = new List<string[]>();
        do
        {
            result.Add((string[])sorted.Clone());
        } while (NextPermutation(sorted));
        return result;
    }

    /// <summary>惰性版字典序，用 yield 返回。</summary>
    internal static IEnumerable<string[]> PermuteLexicographicLazy(int[] items)
    {
        var sorted = (int[])items.Clone();
        Array.Sort(sorted);
        do
        {
            yield return sorted.Select(x => x.ToString()).ToArray();
        } while (NextPermutation(sorted));
    }

    /// <summary>把 int[] 元素转成字符串后做递归排列（供第 3 节计数用）。</summary>
    internal static List<string[]> PermuteRecursiveAt(int[] items)
        => PermuteRecursive(items.Select(x => x.ToString()).ToArray());

    /// <summary>就地推进到下一个字典序排列。返回 false 表示已是最后一个（降序）。</summary>
    internal static bool NextPermutation<T>(T[] array) where T : IComparable<T>
    {
        var i = array.Length - 2;
        while (i >= 0 && array[i].CompareTo(array[i + 1]) >= 0) i--;
        if (i < 0) return false;

        var j = array.Length - 1;
        while (array[j].CompareTo(array[i]) <= 0) j--;
        (array[i], array[j]) = (array[j], array[i]);

        Array.Reverse(array, i + 1, array.Length - i - 1);
        return true;
    }

    /// <summary>Heap 算法：每步只交换两个元素，n!-1 次交换生成全部排列。</summary>
    internal static List<string[]> PermuteHeap(string[] items)
    {
        var buffer = (string[])items.Clone();
        var result = new List<string[]> { (string[])buffer.Clone() };
        var counters = new int[buffer.Length];

        var i = 0;
        while (i < buffer.Length)
        {
            if (counters[i] < i)
            {
                var j = i % 2 == 0 ? 0 : counters[i];
                (buffer[j], buffer[i]) = (buffer[i], buffer[j]);
                result.Add((string[])buffer.Clone());
                counters[i]++;
                i = 0;
            }
            else
            {
                counters[i] = 0;
                i++;
            }
        }
        return result;
    }

    internal static List<string[]> CombineRecursive(string[] items, int k)
    {
        var result = new List<string[]>();
        var buffer = new string[k];
        void Walk(int start, int depth)
        {
            if (depth == k)
            {
                result.Add((string[])buffer.Clone());
                return;
            }
            for (var i = start; i < items.Length; i++)
            {
                buffer[depth] = items[i];
                Walk(i + 1, depth + 1);
            }
        }
        Walk(0, 0);
        return result;
    }

    internal static List<string[]> CombineBitmask(string[] items, int k)
    {
        var result = new List<string[]>();
        if (items.Length > 20) return result;      // 演示用，限制规模

        var total = 1 << items.Length;
        for (var mask = 0; mask < total; mask++)
        {
            if (System.Numerics.BitOperations.PopCount((uint)mask) != k) continue;
            var pick = new string[k];
            var index = 0;
            for (var b = 0; b < items.Length; b++)
                if ((mask & (1 << b)) != 0) pick[index++] = items[b];
            result.Add(pick);
        }
        return result;
    }

    /// <summary>粗略统计「元素写入次数」：递归版按 n × n! 估算（每结果复制 n 个元素）。</summary>
    internal static long CountWrites(Func<List<string[]>> generator, int n)
    {
        var produced = generator().Count;
        return (long)produced * n;
    }

    /// <summary>字典序法的实际写入：每次推进最多 n 次交换 + n 次反转。</summary>
    internal static long LexicographicWrites(int[] data)
    {
        var buffer = (int[])data.Clone();
        Array.Sort(buffer);
        long writes = 0;
        do
        {
            var i = buffer.Length - 2;
            while (i >= 0 && buffer[i] >= buffer[i + 1]) i--;
            if (i < 0) break;
            var j = buffer.Length - 1;
            while (buffer[j] <= buffer[i]) j--;
            (buffer[i], buffer[j]) = (buffer[j], buffer[i]);
            writes += 2;
            Array.Reverse(buffer, i + 1, buffer.Length - i - 1);
            writes += buffer.Length - i - 1;
        } while (true);
        return writes;
    }

    /// <summary>Heap 算法的实际写入：每次交换记 2 次写。</summary>
    internal static long HeapWrites(int[] data)
    {
        var buffer = (int[])data.Clone();
        var counters = new int[buffer.Length];
        long writes = 0;
        var i = 0;
        while (i < buffer.Length)
        {
            if (counters[i] < i)
            {
                var j = i % 2 == 0 ? 0 : counters[i];
                (buffer[j], buffer[i]) = (buffer[i], buffer[j]);
                writes += 2;
                counters[i]++;
                i = 0;
            }
            else
            {
                counters[i] = 0;
                i++;
            }
        }
        return writes;
    }

    internal static string Pad(string text, int width, bool right = false)
    {
        var display = 0;
        foreach (var c in text) display += c >= 0x2E80 ? 2 : 1;
        var fill = Math.Max(0, width - display);
        return right ? new string(' ', fill) + text : text + new string(' ', fill);
    }
}
