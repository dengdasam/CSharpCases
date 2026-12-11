namespace CSharpCases.Cases;

/// <summary>
/// 037 排序：对十个整数排序。
/// 教学点：手写冒泡 / Array.Sort（内省排序）/ 自定义 IComparer（反序）/ LINQ 三种；
/// 稳定性差异：Array.Sort 不稳定，LINQ OrderBy 稳定。
/// </summary>
public static class Case037
{
    public static string Number => "037";
    public static string Title => "排序";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();
        int[] source = [64, 34, 25, 12, 22, 11, 90, 5, 77, 43];
        sb.AppendLine($"原始：{string.Join(", ", source)}");
        sb.AppendLine();

        sb.AppendLine($"冒泡排序：  {string.Join(", ", Bubble(source))}");
        var builtin = (int[])source.Clone();
        Array.Sort(builtin);
        sb.AppendLine($"Array.Sort：{string.Join(", ", builtin)}");

        var descending = (int[])source.Clone();
        Array.Sort(descending, Comparer<int>.Create((x, y) => y.CompareTo(x)));
        sb.AppendLine($"降序（自定义 IComparer）：{string.Join(", ", descending)}");

        sb.AppendLine($"LINQ 升序：{string.Join(", ", source.OrderBy(x => x))}");
        sb.AppendLine($"LINQ 降序：{string.Join(", ", source.OrderByDescending(x => x))}");
        sb.AppendLine();

        sb.AppendLine($"一致性：冒泡 == Array.Sort → {Bubble(source).SequenceEqual(builtin)}");
        sb.AppendLine($"降序是升序的逆序 → {descending.SequenceEqual(builtin.Reverse())}");
        sb.AppendLine($"原数组是否被改：{string.Join(", ", source)}  ← 三处都用 Clone，原数组没被碰");

        sb.AppendLine();
        sb.AppendLine("稳定性演示（按首字母排序，同首字母保持原顺序）：");
        string[] words = ["banana", "Apple", "blueberry", "apricot"];
        var stable = words.OrderBy(w => w[0]).ToArray();
        sb.AppendLine($"  OrderBy（稳定）：{string.Join(", ", stable)}");

        // 复杂对象：稳定 vs 不稳定
        var people = new[]
        {
            new Person("张三", 30), new Person("李四", 25), new Person("王五", 30), new Person("赵六", 25),
        };
        var byAgeStable = people.OrderBy(p => p.Age).ToList();
        sb.AppendLine($"  按年龄稳定排序：{string.Join(", ", byAgeStable.Select(p => $"{p.Name}({p.Age})"))}");
        sb.AppendLine("  → 同龄者保持输入顺序，这是 OrderBy 的稳定性保证；Array.Sort 不保证。");

        return sb.ToString().TrimEnd();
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
