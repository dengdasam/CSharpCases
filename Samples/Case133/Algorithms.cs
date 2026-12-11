using System.Diagnostics;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 133 题 · 堆排序与优先队列
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case133;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case133
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        ShowCaptured(sb, "── 1. 堆的数组表示：父子下标关系 ──");
        ShowCaptured(sb, "完全二叉树可以用数组存，不需要指针：");
        ShowCaptured(sb, "  parent(i) = (i - 1) / 2");
        ShowCaptured(sb, "  left(i)   = 2 * i + 1");
        ShowCaptured(sb, "  right(i)  = 2 * i + 2");
        var demo = new[] { 1, 3, 5, 7, 9, 11, 13 };
        ShowCaptured(sb, $"  数组 [{string.Join(", ", demo)}]");
        for (var i = 0; i < 3; i++)
        {
            var l = 2 * i + 1;
            var r = 2 * i + 2;
            ShowCaptured(sb, $"    i={i}(值 {demo[i]}) 的左子 = {demo[l]}，右子 = {demo[r]}");
        }
        ShowCaptured(sb, "树形结构：");
        ShowCaptured(sb, "          1");
        ShowCaptured(sb, "        /   \\");
        ShowCaptured(sb, "       3     5");
        ShowCaptured(sb, "      / \\   / \\");
        ShowCaptured(sb, "     7   9 11  13");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 建堆：从最后一个非叶节点往前 sift-down ──");
        var input = new[] { 4, 10, 3, 5, 1, 8, 7 };
        var heap = (int[])input.Clone();
        var trace = new List<string>();
        BuildHeap(heap, trace, ascending: true);
        ShowCaptured(sb, $"原始：[{string.Join(", ", input)}]");
        foreach (var t in trace)
        ShowCaptured(sb, $"  {t}");
        ShowCaptured(sb, $"建成最大堆：[{string.Join(", ", heap)}]（下标 0 是最大值 {heap[0]}）");
        ShowCaptured(sb, "建堆的整体复杂度是 O(n)，不是 O(n log n)——因为大部分节点都在底层，下沉距离很短。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 堆排序：反复「取堆顶 ↔ 换到末尾」 ──");
        var toSort = (int[])input.Clone();
        HeapSort(toSort);
        ShowCaptured(sb, $"堆排序后：[{string.Join(", ", toSort)}]");
        ShowCaptured(sb, "流程：建堆 → 堆顶换到末尾 → 堆长度减 1 → 对新堆顶 sift-down → 重复。");
        ShowCaptured(sb, "每轮 O(log n)，共 n 轮 → O(n log n)，且**原地**、不需要额外数组。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 手写最小堆 + PriorityQueue 对照 ──");
        var minHeap = new MinHeap();
        foreach (var x in new[] { 5, 3, 8, 1, 9, 2 }) minHeap.Push(x);
        var popped = new List<int>();
        while (minHeap.Count > 0) popped.Add(minHeap.Pop());
        ShowCaptured(sb, $"手写最小堆依次弹出：[{string.Join(", ", popped)}]");

        var pq = new PriorityQueue<string, int>();
        pq.Enqueue("低优先级任务", 10);
        pq.Enqueue("紧急任务", 1);
        pq.Enqueue("普通任务", 5);
        var order = new List<string>();
        while (pq.TryDequeue(out var task, out var priority)) order.Add($"{task}(p={priority})");
        ShowCaptured(sb, $"PriorityQueue 出队顺序：{string.Join(" → ", order)}");
        ShowCaptured(sb, "PriorityQueue 是最小堆语义（priority 小的先出）；要最大堆就传负值或自定义 IComparer。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 经典应用一：TopK（取最大的 K 个）──");
        const int N = 200_000;
        const int K = 10;
        var rnd = new Random(9);
        var big = Enumerable.Range(0, N).Select(_ => rnd.Next(1_000_000)).ToArray();

        var sw = Stopwatch.StartNew();
        var bySort = big.OrderByDescending(x => x).Take(K).ToArray();
        var tSort = sw.Elapsed.TotalMilliseconds;

        sw.Restart();
        var byHeap = TopKByHeap(big, K);
        var tHeap = sw.Elapsed.TotalMilliseconds;

        ShowCaptured(sb, $"  {N:N0} 个元素里取 Top {K}：");
        ShowCaptured(sb, $"    全排序再取前 K  {tSort,7:F1} ms");
        ShowCaptured(sb, $"    维护大小为 K 的堆 {tHeap,7:F1} ms");
        ShowCaptured(sb, $"    结果一致：{bySort.SequenceEqual(byHeap)}");
        ShowCaptured(sb, $"    Top K = [{string.Join(", ", byHeap)}]");
        ShowCaptured(sb, "堆解法只占 O(K) 内存、O(n log K) 时间——数据量大到装不下时，这是唯一可行的办法。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 经典应用二：多路归并（外部排序的核心）──");
        var lists = new[]
        {
            new[] { 1, 4, 9, 16 },
            new[] { 2, 3, 10, 11 },
            new[] { 5, 6, 7, 20 },
        };
        ShowCaptured(sb, $"  三路有序序列：{string.Join(" | ", lists.Select(l => $"[{string.Join(",", l)}]"))}");
        ShowCaptured(sb, $"  多路归并结果：[{string.Join(", ", KMerge(lists))}]");
        ShowCaptured(sb, "用一个大小为 K 的小顶堆，每次取出最小元素并补入该序列的下一个——这就是外部排序合并阶段的算法。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 三种排序的性能对照 ──");
        const int M = 200_000;
        var data = Enumerable.Range(0, M).Select(_ => rnd.Next(1_000_000)).ToArray();

        var h1 = (int[])data.Clone();
        sw.Restart();
        HeapSort(h1);
        var tHeapSort = sw.Elapsed.TotalMilliseconds;

        var h2 = (int[])data.Clone();
        sw.Restart();
        QuickSortMedianOfThree(h2);
        var tQuick = sw.Elapsed.TotalMilliseconds;

        var h3 = (int[])data.Clone();
        sw.Restart();
        MergeSortReuseBuffer(h3);
        var tMerge = sw.Elapsed.TotalMilliseconds;

        var h4 = (int[])data.Clone();
        sw.Restart();
        Array.Sort(h4);
        var tBuiltIn = sw.Elapsed.TotalMilliseconds;

        ShowCaptured(sb, $"  {M:N0} 个随机数（Debug 编译）：");
        ShowCaptured(sb, $"    堆排序      {tHeapSort,8:F1} ms");
        ShowCaptured(sb, $"    快排        {tQuick,8:F1} ms");
        ShowCaptured(sb, $"    归并        {tMerge,8:F1} ms");
        ShowCaptured(sb, $"    Array.Sort  {tBuiltIn,8:F1} ms");
        ShowCaptured(sb, $"    全部一致：{h1.SequenceEqual(h4) && h2.SequenceEqual(h4) && h3.SequenceEqual(h4)}");
        ShowCaptured(sb, "堆排序常数大（跳跃访问，缓存不友好），实战很少用它排序；但它的 O(n log n) 是**确定性上界**，");
        ShowCaptured(sb, "无最坏退化，所以内省排序在递归过深时会切到堆排兜底。");
    }

    private static void SiftDown(int[] heap, int i, int size, bool maxHeap)
        {
            while (true)
            {
                var target = i;
                var l = 2 * i + 1;
                var r = 2 * i + 2;
                if (l < size && (maxHeap ? heap[l] > heap[target] : heap[l] < heap[target])) target = l;
                if (r < size && (maxHeap ? heap[r] > heap[target] : heap[r] < heap[target])) target = r;
                if (target == i) return;
                (heap[i], heap[target]) = (heap[target], heap[i]);
                i = target;
            }
        }

    internal static void BuildHeap(int[] heap, List<string>? trace, bool ascending)
        {
            for (var i = heap.Length / 2 - 1; i >= 0; i--)
            {
                SiftDown(heap, i, heap.Length, maxHeap: ascending);
                trace?.Add($"从下标 {i} 下沉 → [{string.Join(", ", heap)}]");
            }
        }

    /// <summary>升序排序：先建最大堆，再反复把堆顶换到末尾。</summary>
        internal static void HeapSort(int[] a)
        {
            for (var i = a.Length / 2 - 1; i >= 0; i--) SiftDown(a, i, a.Length, maxHeap: true);
            for (var end = a.Length - 1; end > 0; end--)
            {
                (a[0], a[end]) = (a[end], a[0]);
                SiftDown(a, 0, end, maxHeap: true);
            }
        }

    internal static int[] TopKByHeap(int[] data, int k)
        {
            var heap = new PriorityQueue<int, int>();      // 最小堆，堆顶是当前 K 个里最小的
            foreach (var x in data)
            {
                if (heap.Count < k)
                {
                    heap.Enqueue(x, x);
                }
                else if (x > heap.Peek())
                {
                    heap.Dequeue();
                    heap.Enqueue(x, x);
                }
            }
            var result = new List<int>(k);
            while (heap.Count > 0) result.Add(heap.Dequeue());
            return [.. result.OrderByDescending(v => v)];
        }

    internal static List<int> KMerge(int[][] lists)
        {
            var pq = new PriorityQueue<(int Value, int ListIndex, int ItemIndex), int>();
            for (var i = 0; i < lists.Length; i++)
                if (lists[i].Length > 0) pq.Enqueue((lists[i][0], i, 0), lists[i][0]);

            var result = new List<int>();
            while (pq.TryDequeue(out var item, out _))
            {
                result.Add(item.Value);
                var next = item.ItemIndex + 1;
                if (next < lists[item.ListIndex].Length)
                {
                    var v = lists[item.ListIndex][next];
                    pq.Enqueue((v, item.ListIndex, next), v);
                }
            }
            return result;
        }

    /// <summary>手写最小堆：演示 push 的 sift-up 与 pop 的 sift-down。</summary>
        internal sealed class MinHeap
        {
            private readonly List<int> _items = [];

            public int Count => _items.Count;

            public void Push(int value)
            {
                _items.Add(value);
                var i = _items.Count - 1;
                while (i > 0)
                {
                    var parent = (i - 1) / 2;
                    if (_items[parent] <= _items[i]) break;
                    (_items[parent], _items[i]) = (_items[i], _items[parent]);
                    i = parent;
                }
            }

            public int Pop()
            {
                if (_items.Count == 0) throw new InvalidOperationException("堆为空");
                var top = _items[0];
                _items[0] = _items[^1];
                _items.RemoveAt(_items.Count - 1);

                var i = 0;
                while (true)
                {
                    var smallest = i;
                    var l = 2 * i + 1;
                    var r = 2 * i + 2;
                    if (l < _items.Count && _items[l] < _items[smallest]) smallest = l;
                    if (r < _items.Count && _items[r] < _items[smallest]) smallest = r;
                    if (smallest == i) break;
                    (_items[i], _items[smallest]) = (_items[smallest], _items[i]);
                    i = smallest;
                }
                return top;
            }
        }

    // ── 以下两个算法原本在 Case131 / Case132 里，这里内联一份，
        //    让本题的「三种排序性能对照」示例能独立跑起来，不依赖别的题。

        /// <summary>快速排序（三数取中 + 尾递归消除，只递归较短一侧）。返回比较次数。</summary>
        internal static int QuickSortMedianOfThree(int[] a)
        {
            var compares = 0;
            Sort(a, 0, a.Length - 1);
            return compares;

            void Sort(int[] arr, int lo, int hi)
            {
                while (lo < hi)
                {
                    var p = Partition(arr, lo, hi);
                    if (p - lo < hi - p) { Sort(arr, lo, p - 1); lo = p + 1; }
                    else { Sort(arr, p + 1, hi); hi = p - 1; }
                }
            }

            int Partition(int[] arr, int lo, int hi)
            {
                var mid = lo + (hi - lo) / 2;
                compares += 2;
                if (arr[mid] < arr[lo]) (arr[mid], arr[lo]) = (arr[lo], arr[mid]);
                if (arr[hi] < arr[lo]) (arr[hi], arr[lo]) = (arr[lo], arr[hi]);
                if (arr[hi] < arr[mid]) (arr[hi], arr[mid]) = (arr[mid], arr[hi]);
                (arr[lo], arr[mid]) = (arr[mid], arr[lo]);

                var pivot = arr[lo];
                var i = lo;
                for (var j = lo + 1; j <= hi; j++)
                {
                    compares++;
                    if (arr[j] >= pivot) continue;
                    i++;
                    (arr[i], arr[j]) = (arr[j], arr[i]);
                }
                (arr[lo], arr[i]) = (arr[i], arr[lo]);
                return i;
            }
        }

    /// <summary>归并排序（整块缓冲区反复复用，避免每层 new）。</summary>
        internal static void MergeSortReuseBuffer(int[] a)
        {
            var buffer = new int[a.Length];
            SortRange(a, buffer, 0, a.Length - 1);
        }

    private static void SortRange(int[] a, int[] buffer, int lo, int hi)
        {
            if (lo >= hi) return;
            var mid = lo + (hi - lo) / 2;
            SortRange(a, buffer, lo, mid);
            SortRange(a, buffer, mid + 1, hi);
            if (a[mid] <= a[mid + 1]) return;

            var i = lo;
            var j = mid + 1;
            var k = lo;
            while (i <= mid && j <= hi)
                buffer[k++] = a[i] <= a[j] ? a[i++] : a[j++];
            while (i <= mid) buffer[k++] = a[i++];
            while (j <= hi) buffer[k++] = a[j++];
            Array.Copy(buffer, lo, a, lo, hi - lo + 1);
        }
}
