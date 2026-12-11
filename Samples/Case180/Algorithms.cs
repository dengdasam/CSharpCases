using System.Text;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 180 题 · 排列组合
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case180;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case180
{
    public static void Run()
    {
        var sb = new StringBuilder();

        ShowCaptured(sb, "── 1. 四个概念，别混 ──");
        ShowCaptured(sb, "    排列（有序）      组合（无序）     是否放回");
        ShowCaptured(sb, "    P(n,k) = n!/(n-k)!   C(n,k) = n!/(k!(n-k)!)   不放回");
        ShowCaptured(sb, "    笛卡尔积 n^k        多重组合                放回");
        ShowCaptured(sb);
        ShowCaptured(sb, $"  以 n=5, k=3 为例：P(5,3)={PermutationCount(5, 3)}, C(5,3)={CombinationCount(5, 3)}, 5^3={Math.Pow(5, 3)}");
        ShowCaptured(sb, "  差别巨大：同一个 n 和 k，排列数是组合数的 k! 倍。");
        ShowCaptured(sb, "  **实际生成长度决定你用哪种，先算数再写代码**——见第 6 节的规模表。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 排列：三种实现，输出一致 ──");
        var items = new[] { "A", "B", "C", "D" };
        var byRecursion = PermuteRecursive(items);
        var byLexicographic = PermuteLexicographic(items);
        var byHeap = PermuteHeap(items);
        ShowCaptured(sb, $"  输入 {string.Join("", items)}，生成 {byRecursion.Count} 个排列（4! = {Factorial(4)}）");
        ShowCaptured(sb, $"    递归+复制    前 6 个：{string.Join(" ", byRecursion.Take(6).Select(p => string.Concat(p)))}");
        ShowCaptured(sb, $"    字典序       前 6 个：{string.Join(" ", byLexicographic.Take(6).Select(p => string.Concat(p)))}");
        ShowCaptured(sb, $"    Heap 算法    前 6 个：{string.Join(" ", byHeap.Take(6).Select(p => string.Concat(p)))}");
        var sameSet = byRecursion.Select(p => string.Concat(p)).OrderBy(x => x, StringComparer.Ordinal)
            .SequenceEqual(byLexicographic.Select(p => string.Concat(p)).OrderBy(x => x, StringComparer.Ordinal));
        var sameSet2 = byRecursion.Select(p => string.Concat(p)).OrderBy(x => x, StringComparer.Ordinal)
            .SequenceEqual(byHeap.Select(p => string.Concat(p)).OrderBy(x => x, StringComparer.Ordinal));
        ShowCaptured(sb, $"    三者结果集合完全一致：{sameSet} / {sameSet2}");
        ShowCaptured(sb, "  注意顺序不同是正常的：字典序从 `ABCD` 开始升序，Heap 算法的顺序与输入排列相关。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 三种实现的真实差别：交换次数 ──");
        ShowCaptured(sb, "  教科书只说复杂度，这里直接数「元素读写次数」——这才是实际成本：");
        ShowCaptured(sb, $"    {Pad("n", 6)}{Pad("排列数", 14)}{Pad("递归+复制", 16)}{Pad("字典序", 14)}{Pad("Heap", 12)}递归/Heap");
        foreach (var n in new[] { 4, 5, 6, 7, 8 })
        {
            var data = Enumerable.Range(0, n).ToArray();
            var recCost = CountWrites(() => PermuteRecursiveAt(data), data.Length);
            var lexCost = LexicographicWrites(data);
            var heapCost = HeapWrites(data);
            var ratio = (double)recCost / Math.Max(heapCost, 1);
            ShowCaptured(sb, $"    {Pad(n.ToString(), 6)}{Pad($"{Factorial(n):N0}", 14)}{Pad($"{recCost:N0}", 16)}{Pad($"{lexCost:N0}", 14)}{Pad($"{heapCost:N0}", 12)}{ratio,8:F1}×");
        }
        ShowCaptured(sb);
        ShowCaptured(sb, "  Heap 算法的理论值：生成 n! 个排列只需 **n!-1 次交换**。");
        ShowCaptured(sb, "  上表实测的 Heap 写入次数 = 交换次数 × 2，恰好等于 (n!-1)×2——逐行都对得上：");
        ShowCaptured(sb, "  n=4 → 23×2=46、n=8 → 40319×2=80638。**这是理论最优，没有更少的可能**。");
        ShowCaptured(sb, "  而「递归+复制」要为每个结果完整写出 n 个元素，总写入 ≈ n × n!；");
        ShowCaptured(sb, "  两个成本都随 n! 增长，但常数差 n 倍——所以上表倍数从 2.1× 一路涨到 4.0×，");
        ShowCaptured(sb, "  注意它**不是恒定值，而是 ≈ n/2**：真正的差距藏在分配上，见下。");
        ShowCaptured(sb, "  更狠的是分配：递归版每个结果都 `new` 一个数组，**分配量是 Heap 的 n 倍**。");
        ShowCaptured(sb, "  字典序法介于两者之间——它也是原地推进，但每步要「找 i、找 j、反转后缀」，");
        ShowCaptured(sb, "  平均写入约为 Heap 的 2 倍（实测 n=8 时 149911 vs 80638，1.86×）。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 组合：递归 vs 位掩码 ──");
        var comboItems = new[] { "A", "B", "C", "D", "E" };
        var comboRecursion = CombineRecursive(comboItems, 3);
        var comboBitmask = CombineBitmask(comboItems, 3);
        ShowCaptured(sb, $"  从 {string.Join("", comboItems)} 中取 3 个，共 {comboRecursion.Count} 组（C(5,3)={CombinationCount(5, 3)}）：");
        ShowCaptured(sb, $"    递归：{string.Join(" ", comboRecursion.Select(c => string.Concat(c)))}");
        ShowCaptured(sb, $"    位掩码：{string.Join(" ", comboBitmask.Select(c => string.Concat(c)))}");
        ShowCaptured(sb, $"    顺序一致：{comboRecursion.Select(c => string.Concat(c)).SequenceEqual(comboBitmask.Select(c => string.Concat(c)))}");
        ShowCaptured(sb, $"    集合一致：{comboRecursion.Select(c => string.Concat(c)).OrderBy(x => x, StringComparer.Ordinal).SequenceEqual(comboBitmask.Select(c => string.Concat(c)).OrderBy(x => x, StringComparer.Ordinal))}");
        ShowCaptured(sb);
        ShowCaptured(sb, "  ⚠ 注意这里「顺序一致」是 **False**——不是我写错了，而是两种方法的排序口径本来就不同：");
        ShowCaptured(sb, "    递归法按「第一个被选中的位置」分组：ABC ABD ABE ACD ... 先穷尽含 A 的，再穷尽含 B 的；");
        ShowCaptured(sb, "    位掩码法按**掩码数值**升序：0111(ABC) 1011(ABD) 1101(ACD) 1110(BCD) 然后才轮到 4 位掩码；");
        ShowCaptured(sb, "    掩码越大越靠后，于是 `ABE`（掩码 10011）被推到了 `BCD`（01110）之后。");
        ShowCaptured(sb, "  **「组合的字典序」本身没有统一定义**，选哪种只看下游要不要稳定顺序。");
        ShowCaptured(sb, "  要严格字典序（按元素内容比较），两者都得再排一次；要「按选中位置」则用递归法。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  位掩码法的思路很漂亮：**用 n 位的二进制数表示子集**，");
        ShowCaptured(sb, "  数 1 的个数等于 k 就取出来。5 选 3 只需枚举 0b00000 ~ 0b11111 共 32 个。");
        ShowCaptured(sb, "  优点：不用递归、无栈溢出风险、易于并行（按掩码区间切分）、天然可按位缓存。");
        ShowCaptured(sb, "  缺点：**复杂度是 2^n 而不是 C(n,k)**——n=30、k=2 时枚举 10 亿个掩码只为取 435 个，");
        ShowCaptured(sb, "  必须回退到递归；且掩码类型是 `ulong`，n ≤ 62 就到顶了（第 64 位是符号位）。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 去重：有重复元素时怎么办 ──");
        var dupItems = new[] { "A", "A", "B" };
        var withDup = PermuteRecursive(dupItems);
        var withoutDup = PermuteLexicographic(dupItems);
        ShowCaptured(sb, $"  输入 {string.Join("", dupItems)}：");
        ShowCaptured(sb, $"    朴素递归产出 {withDup.Count} 个（含重复）：{string.Join(" ", withDup.Select(p => string.Concat(p)).Distinct().Count())} 个不同");
        ShowCaptured(sb, $"    字典序产出   {withoutDup.Count} 个：{string.Join(" ", withoutDup.Select(p => string.Concat(p)))}");
        ShowCaptured(sb);
        ShowCaptured(sb, "  正确数量是 3!/2! = 3 个。字典序法**天然去重**，因为它只在「升序」时推进；");
        ShowCaptured(sb, "  朴素递归会产生 6 个（ABA 出现两次），要去重只能 `HashSet` 兜底——");
        ShowCaptured(sb, "  或用 `next_permutation` 的判据：**先排序，然后只生成更大的下一个排列**。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 规模表：先算数，再决定写不写 ──");
        ShowCaptured(sb, $"    {Pad("n", 6)}{Pad("n!（排列）", 28)}{Pad("C(n,n/2)（组合）", 22)}现实判断");
        foreach (var n in new[] { 5, 8, 10, 12, 15, 20, 25 })
        {
            var perm = Factorial(n);
            var comb = CombinationCount(n, n / 2);
            var verdict = perm < 1_000_000 ? "✔ 随便跑"
                : perm < 1_000_000_000 ? "△ 注意内存"
                : "✘ 不可能穷举";
            ShowCaptured(sb, $"    {Pad(n.ToString(), 6)}{Pad($"{perm:N0}", 28)}{Pad($"{comb:N0}", 22)}{verdict}");
        }
        ShowCaptured(sb);
        ShowCaptured(sb, "  ⚠ 20! 是 2.4×10^18——即使每秒生成 10 亿个，也要 77 年。");
        ShowCaptured(sb, "  所以「排列」在实际工程里几乎从不全量生成，只做三件事之一：");
        ShowCaptured(sb, "    ① **随机采样**（`Random.Shuffle` 一次，取前 k 个）；");
        ShowCaptured(sb, "    ② **按需迭代**（用 `IEnumerable` 惰性产出，找到就 `break`）；");
        ShowCaptured(sb, "    ③ **剪枝搜索**（回溯 + 上界估计，如 TSP 的分支定界）。");
        ShowCaptured(sb, "  本题的实现全部用 `IEnumerable` 惰性返回，就是为了能配合 ②；");
        ShowCaptured(sb, "  但为了计数我在演示时都 `ToList()` 了——真实使用别这么写。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 惰性生成实测：找到就停 ──");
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
            ShowCaptured(sb, $"    找「前两位是 {target.First},{target.Second}」→ 访问 {visited,7:N0} 个（{visited / (double)Factorial(9):P2}）得到 {found}");
        }
        ShowCaptured(sb, $"  9 个元素共 9! = {Factorial(9):N0} 个排列。上表三行说明一件要紧的事：");
        ShowCaptured(sb, "  **惰性的收益完全取决于目标在第几个**——目标在最前面，省掉 99.99%；");
        ShowCaptured(sb, "  目标在最后面（9,8 是最末一段），省下的那 1.4% 根本不值得庆祝。");
        ShowCaptured(sb, "  如果先 `ToList()` 再 `First(...)`，无论目标在哪都要白算 36 万个并占住几十 MB——");
        ShowCaptured(sb, "  这才是「返回 `IEnumerable` 而不是 `List`」的价值：**把「要不要算完」的决定权交给调用方**。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. .NET 里能用现成的吗 ──");
        foreach (var (name, note) in new[]
                 {
                     ("MoreLINQ（NuGet）", "提供 Permutations / Combinations / Cartesian，最省事"),
                     ("System.Linq 内置", "**没有**任何排列组合 API，只有 Cartesian 可用 SelectMany 模拟"),
                     ("MathNet.Numerics", "有 Combinatorics 类，但偏数学统计场景"),
                     ("自己写", "20 行以内能写对，且能控制惰性与去重——通常最合适"),
                 })
            ShowCaptured(sb, $"    {Pad(name, 24)}{note}");
        ShowCaptured(sb);
        ShowCaptured(sb, "  用 `SelectMany` 模拟笛卡尔积（这个 LINQ 确实能做）：");
        var colors = new[] { "红", "蓝" };
        var sizes = new[] { "S", "M", "L" };
        var cartesian = colors.SelectMany(c => sizes.Select(s => (Color: c, Size: s))).ToList();
        ShowCaptured(sb, $"      colors.SelectMany(c => sizes.Select(s => (c, s))) → {cartesian.Count} 个：");
        ShowCaptured(sb, $"      {string.Join(" ", cartesian.Select(x => x.Color + x.Size))}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 一句话总结 ──");
        ShowCaptured(sb, "  排列组合不是「算法题」，而是「你打算处理多大的 n」这个问题。");
        ShowCaptured(sb, "  n ≤ 10 随便写；n ≤ 15 要注意内存；n > 20 就别想全量了，只能采样或剪枝。");
        ShowCaptured(sb, "  实现上：排列用 Heap 算法（交换最少），组合用位掩码（n ≤ 62），去重靠字典序。");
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
