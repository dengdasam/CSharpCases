using System.Text;

namespace CSharpCases.Cases;

/// <summary>
/// 099 磁盘读写：读两个文件，合并排序后写入第三个文件。
/// 教学点：多文件合并（LINQ 或 k 路归并）、去重口径、
/// 以及「临时目录 + finally 清理」保证测试不互相污染。
/// </summary>
public static class Case099
{
    public static string Number => "099";
    public static string Title => "磁盘读写";

    public static string Run()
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

            sb.AppendLine($"文件 1：[{string.Join(", ", File.ReadAllLines(f1))}]");
            sb.AppendLine($"文件 2：[{string.Join(", ", File.ReadAllLines(f2))}]");

            // 读 → 合并 → 排序 → 写
            var nums = File.ReadAllLines(f1).Concat(File.ReadAllLines(f2))
                .Select(int.Parse)
                .ToList();

            var sorted = nums.OrderBy(n => n).ToList();
            File.WriteAllLines(merged, sorted.Select(n => n.ToString()), Encoding.UTF8);

            sb.AppendLine();
            sb.AppendLine($"合并（保留重复）后排序：[{string.Join(", ", sorted)}]");
            sb.AppendLine($"写出到 merged.txt：{File.ReadAllLines(merged).Length} 行");

            var distinct = sorted.Distinct().ToList();
            sb.AppendLine($"去重后：[{string.Join(", ", distinct)}]");

            sb.AppendLine();
            sb.AppendLine("官方答案（保留重复）：10 20 30 30 50 60 70 80");
            sb.AppendLine($"本结果匹配：{string.Join(",", sorted) == "10,20,30,30,50,60,70,80"}");

            sb.AppendLine();
            sb.AppendLine("实现要点：");
            sb.AppendLine("  1. File.ReadAllLines 返回 string[]，必须 Select(int.Parse) 转成数字再排序");
            sb.AppendLine("     直接对字符串排序会得到字典序：\"10\" < \"30\" < \"70\" ... 碰上 \"9\" 就错");
            sb.AppendLine("     反例：[\"10\",\"9\",\"100\"] 字典序 → 10, 100, 9（错）");
            var wrong = new[] { "10", "9", "100" };
            Array.Sort(wrong);
            sb.AppendLine($"     实测字典序：[{string.Join(", ", wrong)}]  按数值：[{string.Join(", ", wrong.Select(int.Parse).OrderBy(x => x))}]");

            sb.AppendLine();
            sb.AppendLine("  2. 大文件用 k 路归并（两个文件都已有序时可 O(n) 合并，不必全读入内存）");
            sb.AppendLine("  3. 写入前确认目录存在；用 Path.Combine 拼路径（不要手写反斜杠+斜杠混用）");
            sb.AppendLine("  4. 测试用临时目录 + finally 删除，避免污染下一次运行（这是 Python 版踩过的坑）");
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }

        return sb.ToString().TrimEnd();
    }
}
