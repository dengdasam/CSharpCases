using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 037 题 · 排序
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case037;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case037
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();
        int[] source = [64, 34, 25, 12, 22, 11, 90, 5, 77, 43];
        ShowCaptured(sb, $"原始：{string.Join(", ", source)}");
        ShowCaptured(sb);

        ShowCaptured(sb, $"冒泡排序：  {string.Join(", ", Bubble(source))}");
        var builtin = (int[])source.Clone();
        Array.Sort(builtin);
        ShowCaptured(sb, $"Array.Sort：{string.Join(", ", builtin)}");

        var descending = (int[])source.Clone();
        Array.Sort(descending, Comparer<int>.Create((x, y) => y.CompareTo(x)));
        ShowCaptured(sb, $"降序（自定义 IComparer）：{string.Join(", ", descending)}");

        ShowCaptured(sb, $"LINQ 升序：{string.Join(", ", source.OrderBy(x => x))}");
        ShowCaptured(sb, $"LINQ 降序：{string.Join(", ", source.OrderByDescending(x => x))}");
        ShowCaptured(sb);

        ShowCaptured(sb, $"一致性：冒泡 == Array.Sort → {Bubble(source).SequenceEqual(builtin)}");
        ShowCaptured(sb, $"降序是升序的逆序 → {descending.SequenceEqual(builtin.Reverse())}");
        ShowCaptured(sb, $"原数组是否被改：{string.Join(", ", source)}  ← 三处都用 Clone，原数组没被碰");

        ShowCaptured(sb);
        ShowCaptured(sb, "稳定性演示（按首字母排序，同首字母保持原顺序）：");
        string[] words = ["banana", "Apple", "blueberry", "apricot"];
        var stable = words.OrderBy(w => w[0]).ToArray();
        ShowCaptured(sb, $"  OrderBy（稳定）：{string.Join(", ", stable)}");

        // 复杂对象：稳定 vs 不稳定
        var people = new[]
        {
            new Person("张三", 30), new Person("李四", 25), new Person("王五", 30), new Person("赵六", 25),
        };
        var byAgeStable = people.OrderBy(p => p.Age).ToList();
        ShowCaptured(sb, $"  按年龄稳定排序：{string.Join(", ", byAgeStable.Select(p => $"{p.Name}({p.Age})"))}");
        ShowCaptured(sb, "  → 同龄者保持输入顺序，这是 OrderBy 的稳定性保证；Array.Sort 不保证。");
    }

    internal static int[] Bubble(int[] src)
        {
            var a = (int[])src.Clone();
            for (var i = 0; i < a.Length - 1; i++)
            {
                var swapped = false;
                for (var j = 0; j < a.Length - 1 - i; j++)
                    if (a[j] > a[j + 1])
                    {
                        (a[j], a[j + 1]) = (a[j + 1], a[j]);
                        swapped = true;
                    }
                if (!swapped) break;   // 提前退出
            }
            return a;
        }

    private sealed record Person(string Name, int Age);
}
