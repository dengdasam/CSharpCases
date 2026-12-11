namespace CSharpCases.Cases;

/// <summary>
/// 046 打破循环：跳出循环的几种方式。
/// 教学点：break / continue / return / goto（以及为什么不该用 goto）、
/// 嵌套循环只 break 内层、用标志变量或局部函数从两层一起跳出。
/// </summary>
public static class Case046
{
    public static string Number => "046";
    public static string Title => "打破循环";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        sb.AppendLine("1. break：找到 7 就停");
        var trace = new List<int>();
        for (var i = 1; i <= 10; i++)
        {
            trace.Add(i);
            if (i == 7) break;
        }
        sb.AppendLine($"   走过 {string.Join(",", trace)}，在第 7 次停下");

        sb.AppendLine();
        sb.AppendLine("2. continue：跳过 3 的倍数");
        var kept = new List<int>();
        for (var i = 1; i <= 10; i++)
        {
            if (i % 3 == 0) continue;
            kept.Add(i);
        }
        sb.AppendLine($"   留下 {string.Join(",", kept)}");

        sb.AppendLine();
        sb.AppendLine("3. 嵌套循环里的 break 只跳内层 —— 找 3×4 乘积等于 12 的第一组");
        var found = new List<string>();
        for (var i = 1; i <= 5; i++)
        {
            for (var j = 1; j <= 5; j++)
            {
                if (i * j == 12)
                {
                    found.Add($"{i}×{j}");
                    break;      // 只跳出内层
                }
            }
        }
        sb.AppendLine($"   找到 {string.Join(", ", found)}（外层没有一起跳，所以 4×3 也会被找到）");

        sb.AppendLine();
        sb.AppendLine("4. 想两层一起跳：抽成方法用 return（推荐做法）");
        sb.AppendLine($"   {FindPair(12)}");

        sb.AppendLine();
        sb.AppendLine("5. goto：能跳，但不推荐");
        var count = 0;
        for (var i = 1; i <= 10; i++)
        {
            if (i == 5) goto AfterLoop;
            count++;
        }
        AfterLoop:
        sb.AppendLine($"   goto 跳出时 count = {count}（等价于 break，但可读性差、易被滥用成意大利面）");

        sb.AppendLine();
        sb.AppendLine("6. 用 LINQ 代替手写循环：");
        sb.AppendLine($"   First(满足条件) = {Enumerable.Range(1, 10).First(x => x > 6)}（找到即停，天然 break）");
        sb.AppendLine($"   Where(条件).Take(2) = [{string.Join(",", Enumerable.Range(1, 10).Where(x => x % 2 == 1).Take(2))}]（只取够用）");

        return sb.ToString().TrimEnd();
    }

    private static string FindPair(int target)
    {
        for (var i = 1; i <= 5; i++)
        for (var j = 1; j <= 5; j++)
            if (i * j == target)
                return $"   return 直接返回第一组：{i}×{j}";
        return "   没找到";
    }
}
