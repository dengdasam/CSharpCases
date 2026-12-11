using System.Text;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 152 题 · CSV 读写
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case152;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case152
{
    public static void Run()
    {
        var sb = new StringBuilder();

        ShowCaptured(sb, "── 1. 最简单的 CSV：逗号分隔一行一条记录 ──");
        var simple = "姓名,年龄,城市\n张三,28,杭州\n李四,32,上海";
        ShowCaptured(sb, "原始文本：");
        foreach (var line in simple.Split('\n'))
        ShowCaptured(sb, $"  {line}");
        var rows = ParseCsv(simple);
        ShowCaptured(sb, "解析结果：");
        foreach (var row in rows)
        ShowCaptured(sb, $"  [{string.Join(" | ", row)}]");
        ShowCaptured(sb, "这一步用 `Split(',')` 就能做——但只要有引号，`Split` 立刻失效。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 引号陷阱：Split(',') 会切错 ──");
        const string tricky = "姓名,备注\n张三,\"喜欢 C#, Python\"\n李四,\"他说\"\"你好\"\"\"";
        ShowCaptured(sb, "原始文本（备注里含逗号和转义引号）：");
        foreach (var line in tricky.Split('\n'))
        ShowCaptured(sb, $"  {line}");
        ShowCaptured(sb);
        ShowCaptured(sb, "错误做法（Split(',')）：");
        foreach (var line in tricky.Split('\n').Skip(1))
            ShowCaptured(sb, $"  [{string.Join(" | ", line.Split(','))}]   ← 列被切碎了");
        ShowCaptured(sb);
        ShowCaptured(sb, "正确解析：");
        foreach (var row in ParseCsv(tricky))
            ShowCaptured(sb, $"  [{string.Join(" | ", row)}]");
        ShowCaptured(sb, "引号规则：① 字段含逗号/引号/换行时必须整体加双引号；");
        ShowCaptured(sb, "          ② 字段内的双引号用**两个双引号**表示（\"\" → \"）。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 引号内的换行：按行 split 也会错 ──");
        const string multiLine = "id,content\n1,\"第一行\n第二行\"\n2,单行";
        ShowCaptured(sb, "原始文本（第 1 条记录跨了两行）：");
        foreach (var line in multiLine.Split('\n'))
        ShowCaptured(sb, $"  「{line}」");
        var multiRows = ParseCsv(multiLine);
        ShowCaptured(sb, $"解析出 {multiRows.Count - 1} 条数据行（不是 3 条）：");
        foreach (var row in multiRows.Skip(1))
            ShowCaptured(sb, $"  id={row[0]}，content={row[1].Replace("\n", "⏎")}");
        ShowCaptured(sb, "这就是为什么必须写**状态机**而不能按行 split——引号状态会跨行延续。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 状态机：三个状态走天下 ──");
        ShowCaptured(sb, "  inQuotes = false, field 累积中");
        ShowCaptured(sb, "  遇 '\"'：如果是字段第一个字符 → 进入引号模式");
        ShowCaptured(sb, "           如果已在引号模式且下一个也是 '\"' → 追加一个 '\"'，跳过下一个");
        ShowCaptured(sb, "           否则 → 退出引号模式");
        ShowCaptured(sb, "  遇 ','：引号外 → 字段结束，开始新字段");
        ShowCaptured(sb, "  遇 CR/LF：引号外 → 行结束，开始新行");
        ShowCaptured(sb, "  其他：追加到当前字段");
        ShowCaptured(sb, "整个解析器不到 40 行，但能正确处理所有合法 CSV。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 写 CSV：什么时候必须加引号 ──");
        ShowCaptured(sb, "规则：字段含 逗号、双引号、换行 时，必须加引号并把内部引号双写。");
        var sample = new[]
        {
            new[] { "正常字段", "含,逗号", "含\"引号\"", "含\n换行" },
        };
        foreach (var row in sample)
        {
            var escaped = row.Select(EscapeCsvField).ToArray();
            ShowCaptured(sb, $"  原始：{string.Join(" | ", row.Select(f => f.Replace("\n", "⏎")))}");
            ShowCaptured(sb, $"  输出：{string.Join(",", escaped)}");
        }
        ShowCaptured(sb, "把所有字段**无条件**加引号也是合法 CSV（很多库这么做），代价是文件更大、可读性差。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 真实读写文件（临时沙箱）──");
        using var work = TempWorkspace.Create("152");
        var csvPath = work.Path_("employees.csv");

        var employees = new List<Employee152>
        {
            new(1, "张三", "研发部", 18000m, "负责后端, 兼部分运维"),
            new(2, "李四", "产品部", 22000m, "主导 \"S级\" 项目"),
            new(3, "王五", "设计部", 16000m, "跨部门协作"),
        };

        var content = new StringBuilder();
        content.AppendLine("Id,Name,Dept,Salary,Remark");
        foreach (var e in employees)
            content.AppendLine(string.Join(",", EscapeCsvField(e.Id.ToString()), EscapeCsvField(e.Name),
                EscapeCsvField(e.Dept), EscapeCsvField(e.Salary.ToString("F2")), EscapeCsvField(e.Remark)));
        File.WriteAllText(csvPath, content.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));

        ShowCaptured(sb, $"写入 {work.Relative(csvPath)}，{new FileInfo(csvPath).Length} 字节（带 BOM）");
        ShowCaptured(sb, "文件内容：");
        foreach (var line in File.ReadAllLines(csvPath))
        ShowCaptured(sb, $"  {line.Replace("\t", " ")}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. BOM 陷阱：Excel 与 BOM 的纠缠 ──");
        var bytes = File.ReadAllBytes(csvPath);
        var hasBom = bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF;
        ShowCaptured(sb, $"文件前 3 字节：{bytes[0]:X2} {bytes[1]:X2} {bytes[2]:X2}，是否 BOM：{hasBom}");
        ShowCaptured(sb, "带 BOM：Excel 双击打开中文不乱码，但某些程序（如 Unix 工具）会把 BOM 当数据。");
        ShowCaptured(sb, "不带 BOM：跨平台工具友好，但 Excel 打开中文会乱码。");
        ShowCaptured(sb, "惯例：**给人看的导出文件加 BOM，给程序读的文件不加 BOM**。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 读回来并做类型转换 ──");
        var parsed = ParseCsv(File.ReadAllText(csvPath, Encoding.UTF8));
        var header = parsed[0];
        ShowCaptured(sb, $"表头：{string.Join(" | ", header)}");
        var total = 0m;
        foreach (var row in parsed.Skip(1))
        {
            var salary = decimal.Parse(row[3]);
            total += salary;
            ShowCaptured(sb, $"  {row[1],-4} {row[2],-6} {salary,10:N0}  备注：{row[4]}");
        }
        ShowCaptured(sb, $"共 {parsed.Count - 1} 人，薪资合计 {total:N0}");
        ShowCaptured(sb, "注意 `decimal.Parse` 依赖当前区域设置——在德语环境下 \"1,234.56\" 会解析失败。");
        ShowCaptured(sb, "跨区域场景一律用 `decimal.Parse(s, CultureInfo.InvariantCulture)`。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. CSV 的其它坑 ──");
        var rows2 = new (string Pitfall, string Example, string Fix)[]
        {
            ("前导零丢失", "手机号 013800138000 → Excel 变成 13800138000", "写成 =\"013800138000\" 或改用 xlsx"),
            ("超长数字精度", "18 位订单号被 Excel 转成科学计数法", "同上，或加单引号前缀"),
            ("分隔符不一定是逗号", "欧洲常用分号（小数点也是逗号）", "检测首个非引号分隔符"),
            ("换行符混用", "Windows CRLF vs Unix LF", "解析时同时处理 \\r\\n 和 \\n"),
            ("编码", "GBK/GB18030 的 CSV 在 UTF-8 下乱码", "读时尝试探测，或用 StreamReader 指定编码"),
        };
        ShowCaptured(sb, string.Format("{0,-16}{1,-34}{2}", "坑", "现象", "应对"));
        foreach (var (p, e, f) in rows2)
        ShowCaptured(sb, string.Format("{0,-16}{1,-34}{2}", p, e, f));

        ShowCaptured(sb);
        ShowCaptured(sb, "── 10. 一句话总结 ──");
        ShowCaptured(sb, "自己写 CSV 解析只需要 40 行状态机，但一定要覆盖「引号内逗号/引号内换行/引号双写」这三种情况。");
        ShowCaptured(sb, "生产代码优先用 CsvHelper ——它把这些坑都处理好了，还支持类型映射和特性配置。");
    }

    /// <summary>CSV 状态机解析：支持引号内逗号、引号内换行、双写引号转义。</summary>
        internal static List<List<string>> ParseCsv(string text)
        {
            var rows = new List<List<string>>();
            var row = new List<string>();
            var field = new StringBuilder();
            var inQuotes = false;
            var i = 0;

            while (i < text.Length)
            {
                var ch = text[i];

                if (inQuotes)
                {
                    if (ch == '"')
                    {
                        // 双写引号 → 转义成一个引号
                        if (i + 1 < text.Length && text[i + 1] == '"')
                        {
                            field.Append('"');
                            i += 2;
                            continue;
                        }
                        inQuotes = false;
                        i++;
                        continue;
                    }
                    field.Append(ch);
                    i++;
                    continue;
                }

                switch (ch)
                {
                    case '"':
                        inQuotes = true;
                        i++;
                        break;
                    case ',':
                        row.Add(field.ToString());
                        field.Clear();
                        i++;
                        break;
                    case '\r':
                        i++;                                        // 吃掉 CR，等 LF 也有处理
                        break;
                    case '\n':
                        row.Add(field.ToString());
                        field.Clear();
                        rows.Add(row);
                        row = [];
                        i++;
                        break;
                    default:
                        field.Append(ch);
                        i++;
                        break;
                }
            }

            // 收尾：最后一行没有换行符时也要提交
            if (field.Length > 0 || row.Count > 0)
            {
                row.Add(field.ToString());
                rows.Add(row);
            }
            return rows;
        }

    /// <summary>按 CSV 规则转义单个字段。</summary>
        internal static string EscapeCsvField(string field)
        {
            if (string.IsNullOrEmpty(field)) return "";
            var needQuote = field.Contains(',') || field.Contains('"') || field.Contains('\n') || field.Contains('\r');
            if (!needQuote) return field;
            return "\"" + field.Replace("\"", "\"\"") + "\"";
        }

    internal sealed record Employee152(int Id, string Name, string Dept, decimal Salary, string Remark);
}
