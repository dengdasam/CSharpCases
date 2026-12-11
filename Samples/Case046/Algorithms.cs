using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 046 题 · 打破循环
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case046;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case046
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        ShowCaptured(sb, "1. break：找到 7 就停");
        var trace = new List<int>();
        for (var i = 1; i <= 10; i++)
        {
            trace.Add(i);
            if (i == 7) break;
        }
        ShowCaptured(sb, $"   走过 {string.Join(",", trace)}，在第 7 次停下");

        ShowCaptured(sb);
        ShowCaptured(sb, "2. continue：跳过 3 的倍数");
        var kept = new List<int>();
        for (var i = 1; i <= 10; i++)
        {
            if (i % 3 == 0) continue;
            kept.Add(i);
        }
        ShowCaptured(sb, $"   留下 {string.Join(",", kept)}");

        ShowCaptured(sb);
        ShowCaptured(sb, "3. 嵌套循环里的 break 只跳内层 —— 找 3×4 乘积等于 12 的第一组");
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
        ShowCaptured(sb, $"   找到 {string.Join(", ", found)}（外层没有一起跳，所以 4×3 也会被找到）");

        ShowCaptured(sb);
        ShowCaptured(sb, "4. 想两层一起跳：抽成方法用 return（推荐做法）");
        ShowCaptured(sb, $"   {FindPair(12)}");

        ShowCaptured(sb);
        ShowCaptured(sb, "5. goto：能跳，但不推荐");
        var count = 0;
        for (var i = 1; i <= 10; i++)
        {
            if (i == 5) goto AfterLoop;
            count++;
        }
        AfterLoop:
        ShowCaptured(sb, $"   goto 跳出时 count = {count}（等价于 break，但可读性差、易被滥用成意大利面）");

        ShowCaptured(sb);
        ShowCaptured(sb, "6. 用 LINQ 代替手写循环：");
        ShowCaptured(sb, $"   First(满足条件) = {Enumerable.Range(1, 10).First(x => x > 6)}（找到即停，天然 break）");
        ShowCaptured(sb, $"   Where(条件).Take(2) = [{string.Join(",", Enumerable.Range(1, 10).Where(x => x % 2 == 1).Take(2))}]（只取够用）");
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
