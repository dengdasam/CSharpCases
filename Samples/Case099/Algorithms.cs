using System.Text;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 099 题 · 磁盘读写
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case099;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case099
{
    public static void Run()
    {
        var sb = new StringBuilder();
        var dir = Path.Combine(Path.GetTempPath(), "csharpcases099_" + Guid.NewGuid().ToString("N")[..8]);
        Directory.CreateDirectory(dir);

        try
        {
            var f1 = Path.Combine(dir, "list1.txt");
            var f2 = Path.Combine(dir, "list2.txt");
            var merged = Path.Combine(dir, "merged.txt");

            File.WriteAllLines(f1, ["50", "30", "70", "10"], Encoding.UTF8);
            File.WriteAllLines(f2, ["60", "20", "80", "30"], Encoding.UTF8);

            ShowCaptured(sb, $"文件 1：[{string.Join(", ", File.ReadAllLines(f1))}]");
            ShowCaptured(sb, $"文件 2：[{string.Join(", ", File.ReadAllLines(f2))}]");

            // 读 → 合并 → 排序 → 写
            var nums = File.ReadAllLines(f1).Concat(File.ReadAllLines(f2))
                .Select(int.Parse)
                .ToList();

            var sorted = nums.OrderBy(n => n).ToList();
            File.WriteAllLines(merged, sorted.Select(n => n.ToString()), Encoding.UTF8);

            ShowCaptured(sb);
            ShowCaptured(sb, $"合并（保留重复）后排序：[{string.Join(", ", sorted)}]");
            ShowCaptured(sb, $"写出到 merged.txt：{File.ReadAllLines(merged).Length} 行");

            var distinct = sorted.Distinct().ToList();
            ShowCaptured(sb, $"去重后：[{string.Join(", ", distinct)}]");

            ShowCaptured(sb);
            ShowCaptured(sb, "官方答案（保留重复）：10 20 30 30 50 60 70 80");
            ShowCaptured(sb, $"本结果匹配：{string.Join(",", sorted) == "10,20,30,30,50,60,70,80"}");

            ShowCaptured(sb);
            ShowCaptured(sb, "实现要点：");
            ShowCaptured(sb, "  1. File.ReadAllLines 返回 string[]，必须 Select(int.Parse) 转成数字再排序");
            ShowCaptured(sb, "     直接对字符串排序会得到字典序：\"10\" < \"30\" < \"70\" ... 碰上 \"9\" 就错");
            ShowCaptured(sb, "     反例：[\"10\",\"9\",\"100\"] 字典序 → 10, 100, 9（错）");
            var wrong = new[] { "10", "9", "100" };
            Array.Sort(wrong);
            ShowCaptured(sb, $"     实测字典序：[{string.Join(", ", wrong)}]  按数值：[{string.Join(", ", wrong.Select(int.Parse).OrderBy(x => x))}]");

            ShowCaptured(sb);
            ShowCaptured(sb, "  2. 大文件用 k 路归并（两个文件都已有序时可 O(n) 合并，不必全读入内存）");
            ShowCaptured(sb, "  3. 写入前确认目录存在；用 Path.Combine 拼路径（不要手写反斜杠+斜杠混用）");
            ShowCaptured(sb, "  4. 测试用临时目录 + finally 删除，避免污染下一次运行（这是 Python 版踩过的坑）");
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }
}
