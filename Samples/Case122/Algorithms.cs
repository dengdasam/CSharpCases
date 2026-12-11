using System.Globalization;
using System.Text;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 122 题 · 字符串方法进阶
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case122;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case122
{
    public static void Run()
    {
        var sb = new StringBuilder();

        ShowCaptured(sb, "── 1. StringComparison 四种：选错就是 bug ──");
        var cmp = new (string Name, string Meaning, string Use)[]
        {
            ("Ordinal", "逐码元比较", "协议字段、ID、哈希键——最安全也最快"),
            ("OrdinalIgnoreCase", "逐码元 + 忽略大小写（ASCII）", "HTTP 头、文件扩展名"),
            ("CurrentCulture", "按当前区域的语言规则", "给用户看的排序、搜索"),
            ("InvariantCulture", "区域无关但按语言规则", "持久化排序键、日志"),
        };
        ShowCaptured(sb, string.Format("{0,-22}{1,-32}{2}", "枚举值", "语义", "典型场景"));
        foreach (var (n, m, u) in cmp)
        ShowCaptured(sb, string.Format("{0,-22}{1,-32}{2}", n, m, u));
        ShowCaptured(sb);
        ShowCaptured(sb, $"string.Compare(\"straße\", \"strasse\", CurrentCulture)        = {string.Compare("straße", "strasse", StringComparison.CurrentCulture),-3}（文化比较：ß 与 ss 视为等价，仅比较「s」之后的部分）");
        ShowCaptured(sb, $"string.Compare(\"straße\", \"strasse\", InvariantCulture)      = {string.Compare("straße", "strasse", StringComparison.InvariantCulture),-3}");
        ShowCaptured(sb, $"string.Compare(\"straße\", \"strasse\", Ordinal)               = {string.Compare("straße", "strasse", StringComparison.Ordinal),-3}（逐码元：ß(U+00DF) 与 s(U+0073) 差 108，完全不相等）");
        ShowCaptured(sb, $"string.Compare(\"A\", \"a\", OrdinalIgnoreCase)               = {string.Compare("A", "a", StringComparison.OrdinalIgnoreCase),-3}");
        ShowCaptured(sb, $"string.Compare(\"A\", \"a\", Ordinal)                        = {string.Compare("A", "a", StringComparison.Ordinal),-3}（A(U+0041) 比 a(U+0061) 小 32）");
        ShowCaptured(sb, "这就是「比较规则」的实质：同一对字符串，不同 StringComparison 给出不同结论。");
        ShowCaptured(sb, "注意 Contains 只返回布尔，看不出「为什么不等」，用 Compare 才看得到差异。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 一定要显式传 StringComparison 的 API ──");
        var apis = new[]
        {
            "s.IndexOf(x, StringComparison.Ordinal)",
            "s.Contains(x, StringComparison.OrdinalIgnoreCase)",
            "s.StartsWith(x, StringComparison.Ordinal)",
            "s.EndsWith(x, StringComparison.Ordinal)",
            "string.Equals(a, b, StringComparison.Ordinal)",
            "s.Replace(x, y, StringComparison.Ordinal)",
            "s.CompareTo / string.Compare(a, b, StringComparison.Ordinal)",
        };
        foreach (var a in apis)
        ShowCaptured(sb, $"  · {a}");
        ShowCaptured(sb, "代码分析器 CA1307/CA1310 就是专门盯这件事的，建议在项目里开起来。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. Span<char>：不分配字符串的切片 ──");
        ReadOnlySpan<char> span = "2026-03-07T14:05:09";
        var datePart = span[..10];
        var timePart = span[11..];
        ShowCaptured(sb, $"原始 \"{span}\"");
        ShowCaptured(sb, $"span[..10] = \"{datePart}\"，span[11..] = \"{timePart}\"（没有 new string，只是指针 + 长度）");
        var year = int.Parse(span[..4]);
        ShowCaptured(sb, $"直接 int.Parse(span[..4]) = {year}（有专门的重载，不产生中间字符串）");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 用 Span 手写解析，零分配 ──");
        ShowCaptured(sb, $"ParseCsvLine(\"a,bb,,ccc\") → [{string.Join("|", ParseCsvParts("a,bb,,ccc"))}]");
        ShowCaptured(sb, "实现上按逗号切 ReadOnlySpan，用 string[] 收集时必然要分配——");
        ShowCaptured(sb, "如果想彻底零分配，就用回调：SplitInto(span, ',', (part, idx) => { ... })。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. ReplaceLineEndings：统一换行符 ──");
        var mixed = "第一行\r\n第二行\n第三行\r第四行";
        ShowCaptured(sb, $"原始字节：{DescribeLineEndings(mixed)}");
        ShowCaptured(sb, $"ReplaceLineEndings()      → {DescribeLineEndings(mixed.ReplaceLineEndings())}");
        ShowCaptured(sb, $"ReplaceLineEndings(\"\\n\") → {DescribeLineEndings(mixed.ReplaceLineEndings("\n"))}");
        ShowCaptured(sb, "这是 .NET 6 新增的，比手写 Replace(\"\\r\\n\", \"\\n\").Replace(\"\\r\", \"\\n\") 快且不会漏掉 \\r\\n 被拆两次的问题。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. StringBuilder 什么时候真有用 ──");
        const int N = 20_000;
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var concat = "";
        for (var i = 0; i < N; i++) concat += "x";
        var tConcat = sw.Elapsed.TotalMilliseconds;

        sw.Restart();
        var builder = new StringBuilder();
        for (var i = 0; i < N; i++) builder.Append('x');
        var s = builder.ToString();
        var tBuilder = sw.Elapsed.TotalMilliseconds;

        sw.Restart();
        var joined = string.Concat(Enumerable.Repeat("x", N));
        var tConcatEnum = sw.Elapsed.TotalMilliseconds;

        ShowCaptured(sb, $"循环 += {N:N0} 次        {tConcat,8:F2} ms");
        ShowCaptured(sb, $"StringBuilder {N:N0} 次    {tBuilder,8:F2} ms");
        ShowCaptured(sb, $"string.Concat(Repeat)    {tConcatEnum,8:F2} ms");
        ShowCaptured(sb, $"长度都一致：{concat.Length == s.Length && s.Length == joined.Length}");
        ShowCaptured(sb, "+= 是 O(n²)——每次都新建字符串并拷贝。但小规模（<10 次）时 += 反而更快，别过度优化。");
        ShowCaptured(sb, "最好的做法是：已知规模用 string.Concat/Join，未知规模用 StringBuilder。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 排版与裁剪 ──");
        ShowCaptured(sb, $"PadLeft(8,'0') → {"42".PadLeft(8, '0')}");
        ShowCaptured(sb, $"PadRight(6) → [{"ab".PadRight(6)}]");
        ShowCaptured(sb, $"Trim / TrimStart / TrimEnd → [{"  hi  ".Trim()}]");
        ShowCaptured(sb, $"TrimStart('0') → {"000123".TrimStart('0')}（只裁指定字符）");
        ShowCaptured(sb, $"Substring(1,3) vs span[1..4] → {"abcdef".Substring(1, 3)} / {"abcdef".AsSpan()[1..4]}");
        ShowCaptured(sb, "Substring 会分配新字符串，AsSpan 切片不会——热路径改用 span。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 大小写：ToUpper 还是 ToUpperInvariant ──");
        ShowCaptured(sb, "文化敏感的大小写转换会随区域变化。经典事件：土耳其语下 \"file\".ToUpper() 得到 \"FİLE\"（带点大写 i），");
        ShowCaptured(sb, "导致 SQL 关键字比对、HTTP 头解析失败。所有「非展示用途」的转换都必须用 Invariant 版本：");
        ShowCaptured(sb, $"  \"i\".ToUpper()            → {"i".ToUpper()}（当前区域）");
        ShowCaptured(sb, $"  \"i\".ToUpperInvariant()   → {"i".ToUpperInvariant()}");
        ShowCaptured(sb, $"  作为对比，德语 'ß'.ToUpperInvariant() → {"ß".ToUpperInvariant()}（长度从 1 变 2）");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 不可变性的代价与收益 ──");
        ShowCaptured(sb, "string 不可变带来三个好处：可安全当字典键、可跨线程共享、可缓存哈希。");
        ShowCaptured(sb, "代价是每次「修改」都分配新对象。批量操作要么用 StringBuilder，");
        ShowCaptured(sb, "要么用 CollectionsMarshal 配合 Span 改写（危险但极快），要么设计成不拼接。");
    }

    internal static string DescribeLineEndings(string text)
        {
            var crlf = 0;
            var lf = 0;
            var cr = 0;
            for (var i = 0; i < text.Length; i++)
            {
                if (text[i] == '\r')
                {
                    if (i + 1 < text.Length && text[i + 1] == '\n') { crlf++; i++; }
                    else cr++;
                }
                else if (text[i] == '\n') lf++;
            }
            var total = text.Length;
            return $"CRLF={crlf} LF={lf} CR={cr}（共 {total} 字符）";
        }

    internal static string[] ParseCsvParts(ReadOnlySpan<char> line)
        {
            var parts = new List<string>();
            var start = 0;
            for (var i = 0; i <= line.Length; i++)
            {
                if (i == line.Length || line[i] == ',')
                {
                    parts.Add(line[start..i].ToString());
                    start = i + 1;
                }
            }
            return [.. parts];
        }

    /// <summary>彻底零分配版本：不产出 string[]，直接把每个切片交给回调。</summary>
        internal static void SplitInto(ReadOnlySpan<char> line, char separator, Action<ReadOnlySpan<char>, int> onPart)
        {
            var start = 0;
            var index = 0;
            for (var i = 0; i <= line.Length; i++)
            {
                if (i == line.Length || line[i] == separator)
                {
                    onPart(line[start..i], index++);
                    start = i + 1;
                }
            }
        }

    internal static string FormatInvariant(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);
}
