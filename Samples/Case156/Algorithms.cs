using System.Text;
using System.Text.RegularExpressions;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 156 题 · 正则提取
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case156;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static partial class Case156
{
    [GeneratedRegex(@"^(?<year>\d{4})-(?<month>\d{2})-(?<day>\d{2})$")]
    private static partial Regex DateRegex();

    public static void Run()
    {
        var sb = new StringBuilder();

        ShowCaptured(sb, "── 1. 命名捕获组：读日志行 ──");
        const string logLine = "2024-03-15 08:23:41 [ERROR] order-service: 支付回调超时 orderId=88231 cost=3012ms";
        ShowCaptured(sb, $"  原文：{logLine}");
        var logPattern = @"^(?<ts>\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2})\s+\[(?<level>\w+)\]\s+(?<svc>[\w\-]+):\s+(?<msg>.+)$";
        var m = Regex.Match(logLine, logPattern);
        if (m.Success)
        {
            foreach (var name in new[] { "ts", "level", "svc", "msg" })
                ShowCaptured(sb, $"    {name,-6}= {m.Groups[name].Value}");
        }
        ShowCaptured(sb, "  用 Groups[\"名字\"] 而不是 Groups[1]——半年后回来看代码，前者不用数括号。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 数字组 vs 命名组：同一段正则两种写法 ──");
        const string phone = "联系电话：138-0013-8000，备用：139 0013 9000";
        var numbered = Regex.Match(phone, @"(\d{3})[-\s](\d{4})[-\s](\d{4})");
        var named = Regex.Match(phone, @"(?<head>\d{3})[-\s](?<mid>\d{4})[-\s](?<tail>\d{4})");
        ShowCaptured(sb, $"  数字组：Groups[1]={numbered.Groups[1].Value} Groups[2]={numbered.Groups[2].Value} Groups[3]={numbered.Groups[3].Value}");
        ShowCaptured(sb, $"  命名组：head={named.Groups["head"].Value} mid={named.Groups["mid"].Value} tail={named.Groups["tail"].Value}");
        ShowCaptured(sb, "  功能完全一样，可读性差一个量级。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 匹配集合：一次抓出所有手机号 ──");
        const string text = "客服 13800138000，备用 13900139000 / 微信同号 13700137000，座机 0571-88886666 不算";
        var mobiles = Regex.Matches(text, @"1[3-9]\d{9}").Select(x => x.Value).ToList();
        ShowCaptured(sb, $"  找到 {mobiles.Count} 个手机号：{string.Join("、", mobiles)}");
        ShowCaptured(sb, "  `Matches` 返回 MatchCollection，用 `foreach (Match m in ...)` 或 `.Select(x => x.Value)`。");
        ShowCaptured(sb, "  注意它捕获的是子串——`0571-88886666` 里 `88886666` 不会误命中，因为要求以 1 开头。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 贪婪 vs 懒惰：最高频的 bug ──");
        const string html = "<b>加粗</b> 和 <i>斜体</i>";
        var greedy = Regex.Match(html, @"<.+>").Value;
        var lazy = Regex.Match(html, @"<.+?>").Value;
        ShowCaptured(sb, $"  原文：{html}");
        ShowCaptured(sb, $"  `<.+>`   贪婪 → {greedy}");
        ShowCaptured(sb, $"  `<.+?>`  懒惰 → {lazy}");
        ShowCaptured(sb, "  贪婪会尽量吃满整行，懒惰吃到第一个能闭合的位置就停。");
        ShowCaptured(sb, "  但真正的答案是：**不要用正则解析 HTML**，用 AngleSharp / HtmlAgilityPack。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 分组取值实战：解析 Key=Value 串 ──");
        const string query = "name=张三&age=28&city=%E6%9D%AD%E5%B7%9E&tags=a,b,c";
        var pairs = Regex.Matches(query, @"(?<k>[^&=]+)=(?<v>[^&]*)")
                         .Select(x => (Key: x.Groups["k"].Value, Value: x.Groups["v"].Value))
                         .ToList();
        foreach (var (k, v) in pairs)
            ShowCaptured(sb, $"    {k,-6}= {Uri.UnescapeDataString(v)}");
        ShowCaptured(sb, "  注意 URL 解码要自己做——正则只负责切分，不解码。");
        ShowCaptured(sb, "  （生产里这个需求直接用 `System.Web.HttpUtility.ParseQueryString` 或 ASP.NET Core 的 QueryHelpers）");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. RegexOptions 必知四个 ──");
        var upper = "ABC";
        var lower = "abc";
        var withoutIgnore = Regex.IsMatch(upper, lower);
        var withIgnore = Regex.IsMatch(upper, lower, RegexOptions.IgnoreCase);
        ShowCaptured(sb, $"  IgnoreCase        忽略大小写 —— {upper} vs {lower} 默认 {withoutIgnore} ，加选项后 {withIgnore}");
        ShowCaptured(sb, "  Multiline         ^ $ 变成「行首行尾」而非「串首串尾」");
        ShowCaptured(sb, "  Singleline        . 能匹配换行（默认不能）");
        ShowCaptured(sb, "  NonBacktracking   .NET 7+ 自动机实现，根治 ReDoS，代价是不支持反向引用/环视");
        var ml = Regex.Matches("第一行\n第二行\n第三行", @"^第.+行$", RegexOptions.Multiline).Count;
        var mlOff = Regex.Matches("第一行\n第二行\n第三行", @"^第.+行$").Count;
        ShowCaptured(sb, $"    实测：不加 Multiline 匹配 {mlOff} 处，加了匹配 {ml} 处");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 灾难性回溯：ReDoS 的原理 ──");
        ShowCaptured(sb, "  危险模式：`(a+)+b` —— 嵌套量词会让匹配失败时指数级回溯。");
        ShowCaptured(sb, "  实验：对 `^(a+)+b$` 输入 n 个 'a' 后面跟 'c'（注定匹配失败，必须穷举所有切分）");
        ShowCaptured(sb, $"    {"n",4}{"耗时",14}");
        var curve = new List<(int N, double Ms)>();
        foreach (var n in new[] { 14, 16, 18, 20, 22 })
        {
            var evil = new string('a', n) + "c";
            _ = Regex.IsMatch(new string('a', n) + "b", @"^(a+)+b$");   // 预热，避免 JIT 干扰
            var sw = System.Diagnostics.Stopwatch.StartNew();
            _ = Regex.IsMatch(evil, @"^(a+)+b$");
            sw.Stop();
            curve.Add((n, sw.Elapsed.TotalMilliseconds));
            ShowCaptured(sb, $"    {n,4}{sw.Elapsed.TotalMilliseconds,12:F2} ms");
        }
        if (curve.Count >= 2)
        {
            var first = curve[0];
            var last = curve[^1];
            var factor = last.Ms / Math.Max(0.001, first.Ms);
            ShowCaptured(sb, $"  n 从 {first.N} 涨到 {last.N}（+{last.N - first.N} 个字符），耗时涨了 {factor:N0} 倍 —— 指数增长，每 +1 个 a 就翻一倍");
        }
        ShowCaptured(sb, "  这不是「慢」，是 30 个 a 就能让一个 CPU 核满载几分钟。攻击者只需 POST 一个 30 字节的字符串。");
        ShowCaptured(sb);
        var evilForAuto = new string('a', 22) + "c";
        _ = Regex.IsMatch(evilForAuto, @"^(a+)+b$", RegexOptions.NonBacktracking);   // 预热
        var swAuto = System.Diagnostics.Stopwatch.StartNew();
        _ = Regex.IsMatch(evilForAuto, @"^(a+)+b$", RegexOptions.NonBacktracking);
        swAuto.Stop();
        ShowCaptured(sb, $"  同样 22 个 a 加 NonBacktracking：{swAuto.Elapsed.TotalMilliseconds:F3} ms —— 线性时间，攻击失效");
        ShowCaptured(sb, "  代价：NonBacktracking 不支持反向引用 \\1 和环视 (?=) (?<=)，复杂正则用不了。");
        ShowCaptured(sb, "  通用防御：① 限制输入长度 ② 用 Regex 超时 `new Regex(pattern, options, TimeSpan.FromMilliseconds(100))`");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 日期校验：把正则当校验器 ──");
        foreach (var candidate in new[] { "2024-03-15", "2024-13-01", "24-3-5", "2024-03-15T08:00" })
        {
            var hit = DateRegex().Match(candidate);
            var verdict = hit.Success ? "通过 ← 只看格式" : "不通过";
            ShowCaptured(sb, $"    {candidate,-22}{verdict}");
        }
        ShowCaptured(sb, "  注意第二行：2024-13-01 也「通过」了 —— 两位数字当然能匹配 13。正则只管形状，不管语义。");
        ShowCaptured(sb, "  同理 2024-02-31 格式完全合法，但它不是真实存在的日期。");
        ShowCaptured(sb, "  语义校验必须交给 `DateTime.TryParseExact`：");
        ShowCaptured(sb, $"    DateTime.TryParseExact(\"2024-02-31\", \"yyyy-MM-dd\", null, DateTimeStyles.None, out _) = {DateTime.TryParseExact("2024-02-31", "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out _)}");
        ShowCaptured(sb, $"    DateTime.TryParseExact(\"2024-02-29\", \"yyyy-MM-dd\", null, DateTimeStyles.None, out _) = {DateTime.TryParseExact("2024-02-29", "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out _)}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 一句话总结 ──");
        ShowCaptured(sb, "  能不用正则就不用——解析结构化数据（JSON/XML/CSV/HTML）永远优先用专用解析器。");
        ShowCaptured(sb, "  必须用正则时：命名捕获组 + 限制输入长度 + 设超时，三件套。");
    }
}
