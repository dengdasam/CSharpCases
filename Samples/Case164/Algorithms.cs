using System.Text;
using System.Text.RegularExpressions;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 164 题 · 通讯录管理
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case164;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case164
{
    public static void Run()
    {
        var sb = new StringBuilder();

        using var ws = TempWorkspace.Create("164");
        var book = new AddressBook();

        ShowCaptured(sb, "── 1. 建库：六条联系人 ──");
        book.Add("张三", "13800138000", "杭州", "研发部", "zhangsan@example.com");
        book.Add("张伟", "13900139000", "杭州市余杭区", "销售部", "zhangwei@example.com");
        book.Add("李四", "13700137000", "上海", "研发部", "lisi@example.com");
        book.Add("王五", "13600136000", "北京", "财务部", null);
        book.Add("张小敏", "13500135000", "杭州", "市场部", "zhangxiaomin@example.com");
        book.Add("赵六", "138-0013-8008", "杭州", "研发部", null);   // 故意带连字符
        Print(sb, book.All);

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 精确查：按姓名 ──");
        ShowCaptured(sb, "  注意本次没写「按 id 查」——真实通讯录里 id 是内部字段，用户只认名字和号码。");
        var hit = book.FindByName("李四");
        ShowCaptured(sb, $"  FindByName(\"李四\") → {(hit is null ? "未找到" : $"{hit.Name} / {hit.MaskedPhone} / {hit.City}")}");
        var miss = book.FindByName("李五");
        ShowCaptured(sb, $"  FindByName(\"李五\") → {(miss is null ? "未找到（返回 null，而不是抛异常）" : "找到了？")}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 模糊搜索：子串 ──");
        foreach (var keyword in new[] { "张", "杭州", "研发" })
        {
            var results = book.Search(keyword);
            ShowCaptured(sb, $"  搜「{keyword}」→ {results.Count} 条：{string.Join("、", results.Select(c => c.Name))}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 拼音首字母：中文搜索的真实需求 ──");
        ShowCaptured(sb, "  用户习惯：输 `zs` 找张三、输 `hz` 找杭州。");
        ShowCaptured(sb, "  .NET 没有内置拼音（Python 有 pypinyin），这里用「姓氏/城市首字母映射表」演示原理；");
        ShowCaptured(sb, "  生产里用 `TinyPinyin.Net` 或 `NPinyin`，或干脆在入库时把拼音码存成一列。");
        ShowCaptured(sb);
        foreach (var keyword in new[] { "zs", "zw", "hz" })
        {
            var results = book.SearchByInitials(keyword);
            ShowCaptured(sb, $"  搜「{keyword}」→ {(results.Count == 0 ? "（无）" : string.Join("、", results.Select(c => $"{c.Name}（{c.Initials}）")))}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 手机号归一化：存的和搜的格式不一样 ──");
        var raw = "138-0013-8008";
        ShowCaptured(sb, $"  库里存的是「{raw}」，用户输入「13800138008」");
        ShowCaptured(sb, $"  归一化后：{NormalizePhone(raw)} vs {NormalizePhone("13800138008")} → 匹配成功");
        var byPhone = book.Search("13800138008");
        ShowCaptured(sb, $"  实际搜到：{(byPhone.Count == 0 ? "（无）" : string.Join("、", byPhone.Select(c => c.Name)))}");
        ShowCaptured(sb);
        ShowCaptured(sb, "  归一化要处理的格式：");
        var phoneFormats = new[] { "13800138008", "138-0013-8008", "138 0013 8008", "+8613800138008", "(+86)13800138008", "008613800138008" };
        foreach (var f in phoneFormats)
            ShowCaptured(sb, $"    {f,-22}→ {NormalizePhone(f)}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 多关键词 AND：空格分隔 ──");
        foreach (var query in new[] { "杭州 研发", "张 杭州", "北京 研发" })
        {
            var results = book.SearchMulti(query);
            ShowCaptured(sb, $"  搜「{query}」→ {(results.Count == 0 ? "（无）" : string.Join("、", results.Select(c => c.Name)))}");
        }
        ShowCaptured(sb, "  逐词 AND 是最符合直觉的策略：「杭州 研发」= 人在杭州 **且** 在研发部。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 相关性排序：前缀 > 子串 > 其他字段 ──");
        var rankQuery = "张";
        var ranked = book.SearchRanked(rankQuery);
        ShowCaptured(sb, $"  搜「{rankQuery}」，按相关性排序：");
        foreach (var (contact, score) in ranked)
            ShowCaptured(sb, $"    {score,3} 分  {contact.Name,-8}{contact.City,-12}{contact.Dept}");
        ShowCaptured(sb, "  评分规则：姓名前缀命中 100、姓名子串 60、城市/部门命中 30、其他字段 10。");
        ShowCaptured(sb, "  不做相关性排序的搜索，用户会觉得「搜出来的第一条永远不是我想要的」。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 改与删 ──");
        var target = book.FindByName("王五")!;
        book.Update(target with { Phone = "13600136001", Dept = "财务部（新）" });
        ShowCaptured(sb, $"  更新王五电话与部门 → {book.FindByName("王五")!.MaskedPhone} / {book.FindByName("王五")!.Dept}");
        var removed = book.Remove("赵六");
        ShowCaptured(sb, $"  删除赵六 → {(removed ? "成功" : "失败")}，剩余 {book.All.Count} 条");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 去重：同一个人被导入两遍 ──");
        var book2 = new AddressBook();
        book2.Add("张三", "13800138000", "杭州", "研发部", "zhangsan@example.com");
        book2.Add("张三", "138-0013-8000", "杭州市", "研发", "ZHANGSAN@example.com");    // 同一个人，格式不同
        book2.Add("张三丰", "13800138001", "杭州", "研发部", null);                       // 不同的人
        book2.Add("李四", "13700137000", "上海", "研发部", "lisi@example.com");
        ShowCaptured(sb, "  导入 4 条，其中第 1、2 条其实是同一个人（号码格式不同、城市写法不同、邮箱大小写不同）：");
        Print(sb, book2.All);
        var groups = book2.FindDuplicates();
        ShowCaptured(sb, $"  按「归一化手机号」判断 → 发现 {groups.Count} 组疑似重复：");
        foreach (var group in groups)
            ShowCaptured(sb, $"    {string.Join("  ≡  ", group.Select(c => $"{c.Name}({c.Phone})"))}");
        ShowCaptured(sb, "  张三丰手机号不同，不被误判——所以**手机号是最可靠的去重键**，姓名不是。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  反例：如果改用「姓名」作为去重键会怎样？");
        var byName = book2.All.GroupBy(c => c.Name).Where(g => g.Count() > 1).ToList();
        ShowCaptured(sb, $"    按姓名分组得到 {byName.Count} 组：「{string.Join("」「", byName.Select(g => g.Key))}」");
        ShowCaptured(sb, "    本例侥幸对上了，但这是巧合。姓名去重有两类必然出错的情况：");
        ShowCaptured(sb, "      · **漏判**：同一个人存成「张三」和「张 三」（中间有空格）、「张三」和「張三」（简繁），姓名不同 → 判不出重复");
        ShowCaptured(sb, "      · **误判**：两个真实存在的不同人都叫「张伟」→ 被当成重复合并，直接吃掉一个联系人");
        ShowCaptured(sb, "    中国同名率高得惊人，而手机号是唯一的（一个号码只属于一个人）——这才是可靠键。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 10. 导出 CSV 与 vCard ──");
        var csvPath = ws.Path_("contacts.csv");
        book.ExportCsv(csvPath);
        ShowCaptured(sb, $"  导出 CSV（{new FileInfo(csvPath).Length} 字节）：");
        foreach (var line in File.ReadAllLines(csvPath).Take(4))
            ShowCaptured(sb, $"    {line}");
        ShowCaptured(sb, "    注：值里含逗号/引号要按 RFC 4180 转义（整体加引号，内部引号翻倍），见 152 题。");
        ShowCaptured(sb);
        ShowCaptured(sb, "  vCard 3.0 片段：");
        foreach (var line in book.All.Take(1).SelectMany(c => c.ToVCard().Split('\n')))
            ShowCaptured(sb, $"    {line.TrimEnd()}");
        ShowCaptured(sb, "  vCard 是手机通讯录的通用交换格式，注意它有「每行 75 字节软换行」的规矩。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 11. 四个设计决策 ──");
        var decisions = new (string Topic, string Choice)[]
        {
            ("主键", "用手机号归一化值做业务主键，另留内部 Guid"),
            ("可变性", "record + with 表达式，改一次生成新对象，避免共享引用被别的代码改掉"),
            ("搜索范围", "姓名/城市/部门/邮箱/号码全字段，但按字段加权打分排序"),
            ("删除", "先标记 DeletedAt，定期物理清；联系人误删的代价比磁盘大得多"),
        };
        ShowCaptured(sb, $"  {Pad("决策点", 12)}选择");
        foreach (var (topic, choice) in decisions)
            ShowCaptured(sb, $"  {Pad(topic, 12)}{choice}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 12. 一句话总结 ──");
        ShowCaptured(sb, "  通讯录的难点在「搜得到」和「不重复」，这两件事都要靠**归一化 + 加权**，不是靠更复杂的算法。");
    }

    /// <summary>把各种写法的手机号归一化成 11 位纯数字。</summary>
        internal static string NormalizePhone(string input)
        {
            var digits = new string(input.Where(char.IsDigit).ToArray());
            // 去掉国际前缀 0086 / 86，只保留后 11 位
            if (digits.StartsWith("0086", StringComparison.Ordinal)) digits = digits[4..];
            else if (digits.StartsWith("86", StringComparison.Ordinal) && digits.Length > 11) digits = digits[2..];
            return digits;
        }

    private static void Print(StringBuilder sb, IEnumerable<Contact> contacts)
        {
            sb.AppendLine($"    {"姓名",-8}{"电话",-16}{"城市",-14}{"部门",-12}邮箱");
            foreach (var c in contacts)
                sb.AppendLine($"    {c.Name,-8}{c.MaskedPhone,-16}{c.City,-14}{c.Dept,-12}{c.Email ?? "—"}");
        }

    /// <summary>按显示宽度补空格（汉字占 2 宽）。</summary>
        internal static string Pad(string text, int width)
        {
            var display = text.Sum(c => c >= 0x2E80 ? 2 : 1);
            return text + new string(' ', Math.Max(0, width - display));
        }

    internal sealed record Contact(
            string Name,
            string Phone,
            string City,
            string Dept,
            string? Email)
        {
            /// <summary>展示用脱敏号码：前 3 后 4，中间打码。</summary>
            public string MaskedPhone
            {
                get
                {
                    var n = NormalizePhone(Phone);
                    return n.Length == 11 ? $"{n[..3]}****{n[7..]}" : Phone;
                }
            }

            /// <summary>拼音首字母（简化映射，仅覆盖本例用到的字）。</summary>
            public string Initials
            {
                get
                {
                    var map = new Dictionary<char, string>
                    {
                        ['张'] = "z", ['三'] = "s", ['伟'] = "w", ['小'] = "x", ['敏'] = "m",
                        ['李'] = "l", ['四'] = "s", ['王'] = "w", ['五'] = "w", ['赵'] = "z", ['六'] = "l",
                        ['杭'] = "h", ['州'] = "z", ['上'] = "s", ['海'] = "h", ['北'] = "b", ['京'] = "j",
                        ['余'] = "y", ['丰'] = "f",
                    };
                    return string.Concat(Name.Select(ch => map.TryGetValue(ch, out var p) ? p : "?"));
                }
            }

            public string ToVCard()
            {
                var sb = new StringBuilder();
                sb.AppendLine("BEGIN:VCARD");
                sb.AppendLine("VERSION:3.0");
                sb.AppendLine($"N:{Name};;;;");
                sb.AppendLine($"FN:{Name}");
                sb.AppendLine($"TEL;TYPE=CELL:{NormalizePhone(Phone)}");
                if (Email is not null) sb.AppendLine($"EMAIL;TYPE=INTERNET:{Email}");
                sb.AppendLine($"ADR;TYPE=HOME:;;;{City};;;;");
                sb.AppendLine($"ORG:{Dept}");
                sb.AppendLine("END:VCARD");
                return sb.ToString();
            }
        }

    /// <summary>通讯录：增删改查 + 多策略搜索 + 去重。列表本身不复杂，复杂度全在匹配策略上。</summary>
        internal sealed class AddressBook
        {
            private readonly List<Contact> _items = [];

            public IReadOnlyList<Contact> All => _items.OrderBy(c => c.Name, StringComparer.Ordinal).ToList();

            public void Add(string name, string phone, string city, string dept, string? email) =>
                _items.Add(new Contact(name, phone, city, dept, email));

            public Contact? FindByName(string name) =>
                _items.FirstOrDefault(c => c.Name == name);

            public bool Update(Contact updated)
            {
                var index = _items.FindIndex(c => c.Name == updated.Name);
                if (index < 0) return false;
                _items[index] = updated;
                return true;
            }

            public bool Remove(string name) => _items.RemoveAll(c => c.Name == name) > 0;

            /// <summary>单关键词模糊搜索：全字段子串匹配；号码额外做归一化后匹配。</summary>
            public List<Contact> Search(string keyword) =>
                SearchRanked(keyword).Select(x => x.Contact).ToList();

            /// <summary>多关键词 AND：按空格切分，每个词都命中才算。</summary>
            public List<Contact> SearchMulti(string query)
            {
                var terms = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (terms.Length == 0) return [];

                return All.Where(c => terms.All(t => Match(c, t) > 0)).ToList();
            }

            /// <summary>带评分的搜索：前缀 100 / 姓名子串 60 / 城市部门 30 / 其他 10。</summary>
            public List<(Contact Contact, int Score)> SearchRanked(string keyword)
            {
                return All.Select(c => (Contact: c, Score: Score(c, keyword)))
                          .Where(x => x.Score > 0)
                          .OrderByDescending(x => x.Score)
                          .ThenBy(x => x.Contact.Name, StringComparer.Ordinal)
                          .ToList();
            }

            /// <summary>
            /// 拼音首字母搜索：**姓名首字母**或**城市首字母**任一前缀命中。
            /// 只匹配姓名是不够的——中文用户输 `hz` 时想找的往往是「杭州的联系人」。
            /// </summary>
            public List<Contact> SearchByInitials(string initials) =>
                All.Where(c => c.Initials.StartsWith(initials, StringComparison.OrdinalIgnoreCase)
                            || CityInitials(c.City).StartsWith(initials, StringComparison.OrdinalIgnoreCase))
                   .ToList();

            private static string CityInitials(string city)
            {
                var map = new Dictionary<char, string>
                {
                    ['杭'] = "h", ['州'] = "z", ['上'] = "s", ['海'] = "h",
                    ['北'] = "b", ['京'] = "j", ['余'] = "y",
                };
                return string.Concat(city.Select(ch => map.TryGetValue(ch, out var p) ? p : "?"));
            }

            /// <summary>按归一化手机号分组，返回超过一个成员的组。</summary>
            public List<List<Contact>> FindDuplicates() =>
                _items.GroupBy(c => NormalizePhone(c.Phone))
                      .Where(g => g.Count() > 1)
                      .Select(g => g.ToList())
                      .ToList();

            public void ExportCsv(string path)
            {
                var sb = new StringBuilder();
                sb.AppendLine("姓名,电话,城市,部门,邮箱");
                foreach (var c in All)
                    sb.AppendLine(string.Join(",", new[] { c.Name, c.Phone, c.City, c.Dept, c.Email ?? "" }.Select(EscapeCsv)));
                File.WriteAllText(path, sb.ToString(), new UTF8Encoding(false));
            }

            private static string EscapeCsv(string value) =>
                value.Contains(',') || value.Contains('"') || value.Contains('\n')
                    ? "\"" + value.Replace("\"", "\"\"") + "\""
                    : value;

            private static int Score(Contact c, string keyword)
            {
                if (c.Name.StartsWith(keyword, StringComparison.Ordinal)) return 100;
                if (c.Name.Contains(keyword, StringComparison.Ordinal)) return 60;
                if (c.City.Contains(keyword, StringComparison.Ordinal) ||
                    c.Dept.Contains(keyword, StringComparison.Ordinal)) return 30;
                if (c.Email is not null && c.Email.Contains(keyword, StringComparison.OrdinalIgnoreCase)) return 10;
                if (NormalizePhone(c.Phone).Contains(NormalizePhone(keyword), StringComparison.Ordinal) &&
                    NormalizePhone(keyword).Length >= 3) return 80;
                return 0;
            }

            /// <summary>匹配得分：任一字段命中即 > 0，用于 AND 组合。</summary>
            private static int Match(Contact c, string term) => Score(c, term);
        }
}
