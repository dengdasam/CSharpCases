using System.Text;
using System.Text.RegularExpressions;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 153 题 · 文本词频统计
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case153;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case153
{
    public static void Run()
    {
        var sb = new StringBuilder();

        const string english = """
            The quick brown fox jumps over the lazy dog.
            The dog barks, and the fox runs away.
            A quick fox is not a lazy dog, but the dog is still lazy.
            """;

        ShowCaptured(sb, "── 1. 英文分词：正则提取单词 ──");
        ShowCaptured(sb, "原文（3 行）：");
        foreach (var line in english.Split('\n').Where(l => l.Trim().Length > 0))
            ShowCaptured(sb, $"  {line.Trim()}");
        var words = TokenizeEnglish(english);
        ShowCaptured(sb, $"  提取出 {words.Count} 个单词（全部小写化）");
        ShowCaptured(sb, "正则 `[a-zA-Z']+` 只匹配字母——这样标点、数字自动被过滤，不用额外清理。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 词频 Top 10 ──");
        var top = words.GroupBy(w => w)
                        .Select(g => (Word: g.Key, Count: g.Count()))
                        .OrderByDescending(x => x.Count)
                        .ThenBy(x => x.Word, StringComparer.Ordinal)
                        .Take(10)
                        .ToList();
        ShowCaptured(sb, string.Format("  {0,-4}{1,-12}{2,-6}{3}", "排名", "单词", "次数", "占比"));
        foreach (var (index, item) in top.Select((x, i) => (i + 1, x)))
        {
            var pct = (double)item.Count / words.Count * 100;
            ShowCaptured(sb, string.Format("  {0,-4}{1,-12}{2,-6}{3:F1}%", index, item.Word, item.Count, pct));
        }
        ShowCaptured(sb, "注意 `ThenBy(x => x.Word)`——次数相同时按字母序排，结果才是**确定性**的。");
        ShowCaptured(sb, "OrderByDescending 是不稳定排序，不加 ThenBy 时同分词的顺序每次运行可能不同。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 中文分词：真正的问题 ──");
        const string chinese = "今天天气真好，我们一起去西湖散步吧。西湖的风景很美，天气也很好。";
        ShowCaptured(sb, $"原文：{chinese}");
        ShowCaptured(sb, "中文没有空格，直接 Split(' ') 得到一整个句子——完全无效。");
        ShowCaptured(sb, "所以中文词频必须解决**分词**，这是中文 NLP 的第一个门槛。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 二元组（Bigram）：不依赖词典的最小方案 ──");
        var bigrams = ChineseBigrams(chinese);
        var topBigrams = bigrams.GroupBy(b => b)
                                .Select(g => (Text: g.Key, Count: g.Count()))
                                .OrderByDescending(x => x.Count)
                                .ThenBy(x => x.Text, StringComparer.Ordinal)
                                .Take(6)
                                .ToList();
        ShowCaptured(sb, $"  二元组总数 {bigrams.Count}，Top 6：");
        foreach (var (text, count) in topBigrams)
            ShowCaptured(sb, $"    「{text}」 × {count}");
        ShowCaptured(sb, "二元组把「相邻两个字」当一个词，能自动发现「天气」「西湖」这类高频搭配。");
        ShowCaptured(sb, "局限很明显：「今天」和「天天」会同时出现，没法区分哪个是真词——");
        ShowCaptured(sb, "这就是为什么真实中文分词需要词典 + 统计模型（HMM/CRF/BERT），不是几行代码能替代的。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 停用词表：去掉没信息量的词 ──");
        var withStopwords = TokenizeEnglish(english);
        var stopwords = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        { "the", "a", "an", "is", "are", "and", "but", "not", "over", "of", "to", "in", "on", "it", "this" };
        var filtered = withStopwords.Where(w => !stopwords.Contains(w)).ToList();
        ShowCaptured(sb, $"  过滤前 {withStopwords.Count} 词，过滤后 {filtered.Count} 词，去掉 {withStopwords.Count - filtered.Count} 个停用词");
        ShowCaptured(sb, $"  Top 5（过滤后）：{string.Join("、", filtered.GroupBy(w => w).OrderByDescending(g => g.Count()).Take(5).Select(g => $"{g.Key}({g.Count()})"))}");
        ShowCaptured(sb, "停用词表要用 HashSet——`List.Contains` 是 O(n)，十万个词会慢到无法接受。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 并行统计：大文本时值不值得 ──");
        var bigText = BuildBigText(200_000);
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var seqCount = CountWordsSequential(bigText);
        var tSeq = sw.Elapsed.TotalMilliseconds;

        sw.Restart();
        var parCount = CountWordsParallel(bigText);
        var tPar = sw.Elapsed.TotalMilliseconds;

        ShowCaptured(sb, $"  {bigText.Length:N0} 字符，约 {seqCount.Values.Sum():N0} 个词、{seqCount.Count:N0} 个不同词：");
        ShowCaptured(sb, $"    串行   {tSeq,8:F1} ms");
        ShowCaptured(sb, $"    并行   {tPar,8:F1} ms   （{Environment.ProcessorCount} 核）");
        ShowCaptured(sb, $"    结果一致：{seqCount.Count == parCount.Count && seqCount.All(kv => parCount.GetValueOrDefault(kv.Key) == kv.Value)}");
        ShowCaptured(sb, "并行版用 `AsParallel().GroupBy()` 或分块统计后再合并——后者更可控，避免 LINQ 并行分区不均。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 格式化输出：对齐 + 百分比 + 条形图 ──");
        var top5 = words.GroupBy(w => w)
                        .Select(g => (Word: g.Key, Count: g.Count()))
                        .OrderByDescending(x => x.Count)
                        .Take(5);
        var maxCount = top5.First().Count;
        foreach (var (word, count) in top5)
        {
            var bar = new string('█', (int)Math.Round(count * 20.0 / maxCount));
            ShowCaptured(sb, $"  {word,-8}{count,3}  {bar}");
        }
        ShowCaptured(sb, "用字符画条形图比纯数字更直观——`new string('█', n)` 是 C# 里做进度条/直方图的常用写法。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 完整词频管道的顺序 ──");
        var pipeline = new (string Step, string Api)[]
        {
            ("① 归一化", "ToLowerInvariant() —— 不要用 ToLower（受区域影响）"),
            ("② 分词", "正则 [\\p{L}]+ 或专用分词器"),
            ("③ 过滤停用词", "HashSet<string> 判断"),
            ("④ 词干化", "英文可用 Porter Stemmer（需第三方库）"),
            ("⑤ 分组计数", "GroupBy + Count()"),
            ("⑥ 排序", "OrderByDescending + ThenBy 保证确定性"),
            ("⑦ 截断", "Take(n)"),
        };
        ShowCaptured(sb, string.Format("{0,-16}{1}", "步骤", "做法"));
        foreach (var (step, api) in pipeline)
        ShowCaptured(sb, string.Format("{0,-16}{1}", step, api));

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 与 Python 的 Counter 对比 ──");
        ShowCaptured(sb, "  Python: Counter(words).most_common(10)     —— 一行");
        ShowCaptured(sb, "  C#:     words.GroupBy(w => w)");
        ShowCaptured(sb, "               .OrderByDescending(g => g.Count())");
        ShowCaptured(sb, "               .Take(10)");
        ShowCaptured(sb, "               .ToDictionary(g => g.Key, g => g.Count())");
        ShowCaptured(sb, "C# 没有 Counter 这样的专门类型，但 LINQ 的组合能力足够——只是多打几行。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 10. 一句话总结 ──");
        ShowCaptured(sb, "英文词频是个 GroupBy 题目；中文词频是个 NLP 工程问题。");
        ShowCaptured(sb, "别用「自己写几行正则」去糊弄中文分词——该引库就引库，这是专业判断，不是偷懒。");
    }

    /// <summary>英文分词：正则提取字母序列并小写化。</summary>
        internal static List<string> TokenizeEnglish(string text) =>
            [.. Regex.Matches(text.ToLowerInvariant(), @"[a-z']+")
                    .Select(m => m.Value)
                    .Where(w => w.Length > 0)];

    /// <summary>中文二元组：去掉标点后取相邻两字。</summary>
    internal static List<string> ChineseBigrams(string text)
    {
        var han = new string([.. text.Where(c => c >= 0x4E00 && c <= 0x9FFF)]);
        var result = new List<string>();
        for (var i = 0; i + 1 < han.Length; i++) result.Add(han.Substring(i, 2));
        return result;
    }

    internal static Dictionary<string, int> CountWordsSequential(string text)
        {
            var dict = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (Match m in Regex.Matches(text.ToLowerInvariant(), @"[a-z]+"))
            {
                dict[m.Value] = dict.GetValueOrDefault(m.Value) + 1;
            }
            return dict;
        }

    internal static Dictionary<string, int> CountWordsParallel(string text)
        {
            // 先切块，每块独立统计，最后合并——比 AsParallel 直接 GroupBy 更可控
            const int chunkCount = 8;
            var chunkSize = Math.Max(1, text.Length / chunkCount);
            var chunks = new List<string>();
            for (var i = 0; i < text.Length; i += chunkSize)
                chunks.Add(text.Substring(i, Math.Min(chunkSize, text.Length - i)));

            var partials = chunks.AsParallel()
                .Select(CountWordsSequential)
                .ToList();

            var merged = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (var part in partials)
                foreach (var (k, v) in part)
                    merged[k] = merged.GetValueOrDefault(k) + v;
            return merged;
        }

    internal static string BuildBigText(int wordCount)
        {
            const string vocab = "the quick brown fox jumps over lazy dog and runs away a is not but still";
            var pool = vocab.Split(' ');
            var rnd = new Random(153);
            var sb = new StringBuilder(wordCount * 6);
            for (var i = 0; i < wordCount; i++)
            {
                sb.Append(pool[rnd.Next(pool.Length)]);
                sb.Append(i % 12 == 11 ? ".\n" : " ");
            }
            return sb.ToString();
        }
}
