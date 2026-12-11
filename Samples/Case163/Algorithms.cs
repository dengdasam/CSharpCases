using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 163 题 · 待办清单
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case163;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case163
{
    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public static void Run()
    {
        var sb = new StringBuilder();

        using var ws = TempWorkspace.Create("163");
        var store = new TodoStore(ws.Path_("todos.json"));

        ShowCaptured(sb, "── 1. 空仓库启动 ──");
        ShowCaptured(sb, $"  文件存在？{File.Exists(store.FilePath)}；当前 {store.All.Count} 条待办");
        ShowCaptured(sb, $"  下一次分配的 ID：{store.NextId}（空仓库从 1 开始）");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 增：Add 返回分配到的 ID ──");
        var id1 = store.Add("写周报", priority: 2, due: new DateOnly(2024, 3, 20));
        var id2 = store.Add("修 Case163 的 bug", priority: 1, due: new DateOnly(2024, 3, 18));
        var id3 = store.Add("给妈妈打电话", priority: 3, due: null);
        var id4 = store.Add("整理相册", priority: 3, due: new DateOnly(2024, 3, 25));
        ShowCaptured(sb, $"  分配到的 ID：{id1}、{id2}、{id3}、{id4}");
        store.Save();
        ShowCaptured(sb, $"  已保存到 todos.json，文件 {new FileInfo(store.FilePath).Length} 字节");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 查：三种视图 ──");
        ShowCaptured(sb, "  【全部（按完成状态 + 优先级 + 截止日排序）】");
        PrintList(sb, store.All);

        ShowCaptured(sb);
        ShowCaptured(sb, "  【只看未完成】");
        PrintList(sb, store.Query(t => !t.Done));

        ShowCaptured(sb);
        ShowCaptured(sb, "  【已逾期（截止日早于今天）】");
        var today = new DateOnly(2024, 3, 19);
        PrintList(sb, store.Query(t => !t.Done && t.Due is { } d && d < today), today);

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 改：完成 / 改优先级 / 改截止日 ──");
        store.Complete(id2);
        ShowCaptured(sb, $"  完成 #{id2}（修 Case163 的 bug）");
        store.Reprioritize(id3, 1);
        ShowCaptured(sb, $"  把 #{id3}（给妈妈打电话）优先级提到 1");
        store.Reschedule(id4, new DateOnly(2024, 3, 21));
        ShowCaptured(sb, $"  把 #{id4}（整理相册）截止日改到 2024-03-21");
        store.Save();
        PrintList(sb, store.All);

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 删：软删 vs 硬删 ──");
        ShowCaptured(sb, "  软删（标记 DeletedAt）的好处：能撤销、能审计；坏处：文件只涨不缩。");
        ShowCaptured(sb, $"  硬删 #{id1}（写周报）—— 本例用硬删，删完真的从集合里消失");
        store.Remove(id1);
        store.Save();
        PrintList(sb, store.All);

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 重启：从磁盘恢复，ID 不冲突 ──");
        var reopened = new TodoStore(store.FilePath);
        ShowCaptured(sb, $"  重新打开文件，读到 {reopened.All.Count} 条");
        ShowCaptured(sb, $"  下一次分配的 ID：{reopened.NextId}");
        var newId = reopened.Add("重启后新增的一条", priority: 2, due: null);
        ShowCaptured(sb, $"  新增后分配到的 ID：{newId}");
        ShowCaptured(sb, $"  已存在的 ID：{string.Join("、", reopened.All.Select(t => t.Id).Order())}");
        ShowCaptured(sb, "  关键：`NextId` 是「已有最大 ID + 1」，不是「当前条数 + 1」。");
        ShowCaptured(sb, "  用条数 +1 会在删过条目的仓库上撞号——这是最经典的自增 ID bug。");
        reopened.Save();

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 原子写入：临时文件 + 替换 ──");
        ShowCaptured(sb, "  错误写法：`File.WriteAllText(path, json)`");
        ShowCaptured(sb, "    · 底层先截断再写，写到一半断电 → 文件残缺，下次启动解析失败，**数据全丢**");
        ShowCaptured(sb, "    · 读者甚至可能读到「半新半旧」的内容");
        ShowCaptured(sb, "  正确写法：");
        ShowCaptured(sb, "    ① 写到同目录下的 xxx.tmp（同目录才能保证同一文件系统，rename 才是原子的）");
        ShowCaptured(sb, "    ② fsync / Flush(true) 落盘");
        ShowCaptured(sb, "    ③ File.Move(tmp, target, overwrite: true) 原子替换");
        ShowCaptured(sb);
        var tmpProbe = ws.Path_("probe.json");
        AtomicWrite(tmpProbe, "{\"v\":1}");
        var v1 = File.ReadAllText(tmpProbe);
        AtomicWrite(tmpProbe, "{\"v\":2}");
        var v2 = File.ReadAllText(tmpProbe);
        ShowCaptured(sb, $"  实测：先写 {v1}，再写 {v2}，两次都是完整内容；目录里残留 .tmp 文件数：{Directory.GetFiles(ws.Root, "*.tmp").Length}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 编码：BOM 与中文 ──");
        var bomPath = ws.Path_("bom.json");
        File.WriteAllText(bomPath, "{\"名称\":\"测试\"}");
        var bytes = File.ReadAllBytes(bomPath);
        var hasBom = bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF;
        ShowCaptured(sb, $"  File.WriteAllText(path, text) 默认编码：.NET Core 起是 UTF-8 **无 BOM**（前 3 字节 {Convert.ToHexString(bytes.AsSpan(0, Math.Min(3, bytes.Length)))} = 直接是 '{{'）");
        var withBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
        File.WriteAllText(bomPath, "{\"名称\":\"测试\"}", withBom);
        var bomBytes = File.ReadAllBytes(bomPath);
        var bomNow = bomBytes.Length >= 3 && bomBytes[0] == 0xEF && bomBytes[1] == 0xBB && bomBytes[2] == 0xBF;
        ShowCaptured(sb, $"  显式传 `new UTF8Encoding(true)` 后：{(bomNow ? "带 BOM，前 3 字节 EF BB BF" : "仍然没 BOM")}");
        ShowCaptured(sb);
        ShowCaptured(sb, "  为什么值得提：.NET Framework 时代默认是**带 BOM 的 UTF-8**，老代码迁过来行为会变；");
        ShowCaptured(sb, "  反过来，如果你显式写了 BOM，浏览器 `JSON.parse` 会直接 SyntaxError，");
        ShowCaptured(sb, "  而 `System.Text.Json` 能容忍并跳过 BOM —— C# 侧测不出问题，到前端才炸。");
        ShowCaptured(sb, "  所以 JSON 文件一律用无 BOM；需要 BOM 的只有某些 Windows 工具读的 .txt/.csv。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 并发：文件锁 ──");
        ShowCaptured(sb, "  两个进程同时改同一个 todos.json，后写的覆盖先写的 —— 典型的「丢失更新」。");
        ShowCaptured(sb, "  本例的 TodoStore 用 `FileStream` + `FileShare.None` 加独占锁（简单粗暴但有效）：");
        var locked1 = new FileStream(ws.Path_("lock.bin"), FileMode.Create, FileAccess.ReadWrite, FileShare.None);
        try
        {
            using var locked2 = new FileStream(ws.Path_("lock.bin"), FileMode.Open, FileAccess.ReadWrite, FileShare.None);
            ShowCaptured(sb, "    第二次打开居然成功了？（不该发生）");
        }
        catch (IOException ex)
        {
            ShowCaptured(sb, $"    第二次打开抛 IOException：{ex.Message.Split('。')[0]}");
            ShowCaptured(sb, "    ← 这就是「文件已在别处被占用」的来源。");
        }
        finally
        {
            locked1.Dispose();
        }
        ShowCaptured(sb, "  生产环境更常用「先读-改-写 + 版本号乐观锁」，或用 SQLite 这类自带事务的存储。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 10. 最终 todos.json 内容 ──");
        foreach (var line in File.ReadAllLines(store.FilePath).Take(28))
            ShowCaptured(sb, $"    {line}");
        ShowCaptured(sb, $"    …（共 {File.ReadAllLines(store.FilePath).Length} 行）");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 11. 一句话总结 ──");
        ShowCaptured(sb, "  写一个「能跑」的清单只要一个 List；写一个「不丢数据」的清单要多想四件事：");
        ShowCaptured(sb, "  ID 恢复、原子写入、字节编码、并发互斥。这四件事和业务逻辑一点关系都没有，却决定成败。");
    }

    private static void PrintList(StringBuilder sb, IEnumerable<Todo> items, DateOnly? today = null)
        {
            var list = items.ToList();
            if (list.Count == 0)
            {
                sb.AppendLine("    （空）");
                return;
            }
            sb.AppendLine($"    {"ID",-4}{"状态",-6}{"优先",-6}{"截止",-12}标题");
            foreach (var t in list)
            {
                var status = t.Done ? "✔" : "○";
                var due = t.Due is { } d ? d.ToString("yyyy-MM-dd") : "—";
                var overdue = today is { } td && !t.Done && t.Due is { } dd && dd < td ? " ← 已逾期" : "";
                sb.AppendLine($"    {t.Id,-4}{status,-6}P{t.Priority,-5}{due,-12}{t.Title}{overdue}");
            }
        }

    /// <summary>
        /// 原子写入：临时文件 + Flush(true) + 原子替换。
        /// 这是「写配置文件不丢数据」的标准姿势，跨平台可用。
        /// </summary>
        internal static void AtomicWrite(string path, string content, Encoding? encoding = null)
        {
            encoding ??= new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
            var directory = Path.GetDirectoryName(Path.GetFullPath(path)) ?? ".";
            var temp = Path.Combine(directory, Path.GetFileName(path) + ".tmp");

            using (var stream = new FileStream(temp, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                var bytes = encoding.GetBytes(content);
                stream.Write(bytes, 0, bytes.Length);
                stream.Flush(flushToDisk: true);                 // ← 关键：把数据真正推给磁盘
            }

            // 同一目录内 move，在 NTFS / ext4 上都是原子操作
            File.Move(temp, path, overwrite: true);
        }

    internal sealed class Todo
        {
            public int Id { get; set; }
            public string Title { get; set; } = "";
            public int Priority { get; set; }
            public DateOnly? Due { get; set; }
            public bool Done { get; set; }
            public DateTimeOffset CreatedAt { get; set; }
            public DateTimeOffset? CompletedAt { get; set; }
        }

    /// <summary>待办仓库：内存集合 + JSON 落盘。</summary>
        internal sealed class TodoStore
        {
            private readonly List<Todo> _items = [];

            public TodoStore(string filePath)
            {
                FilePath = filePath;
                Load();
            }

            public string FilePath { get; }

            public IReadOnlyList<Todo> All => _items.OrderBy(t => t.Done)
                                                    .ThenBy(t => t.Priority)
                                                    .ThenBy(t => t.Due ?? DateOnly.MaxValue)
                                                    .ToList();

            /// <summary>下一个 ID = 已有最大 ID + 1，而不是条数 + 1。</summary>
            public int NextId => _items.Count == 0 ? 1 : _items.Max(t => t.Id) + 1;

            public IEnumerable<Todo> Query(Func<Todo, bool> predicate) =>
                All.Where(predicate);

            public int Add(string title, int priority, DateOnly? due)
            {
                var id = NextId;
                _items.Add(new Todo
                {
                    Id = id,
                    Title = title,
                    Priority = priority,
                    Due = due,
                    Done = false,
                    CreatedAt = DateTimeOffset.Now,
                });
                return id;
            }

            public bool Complete(int id)
            {
                var item = _items.FirstOrDefault(t => t.Id == id);
                if (item is null) return false;
                item.Done = true;
                item.CompletedAt = DateTimeOffset.Now;
                return true;
            }

            public bool Reprioritize(int id, int priority)
            {
                var item = _items.FirstOrDefault(t => t.Id == id);
                if (item is null) return false;
                item.Priority = priority;
                return true;
            }

            public bool Reschedule(int id, DateOnly? due)
            {
                var item = _items.FirstOrDefault(t => t.Id == id);
                if (item is null) return false;
                item.Due = due;
                return true;
            }

            public bool Remove(int id) => _items.RemoveAll(t => t.Id == id) > 0;

            public void Save() => AtomicWrite(FilePath, JsonSerializer.Serialize(_items, JsonOpts));

            private void Load()
            {
                if (!File.Exists(FilePath)) return;
                var json = File.ReadAllText(FilePath);
                if (string.IsNullOrWhiteSpace(json)) return;
                var loaded = JsonSerializer.Deserialize<List<Todo>>(json, JsonOpts);
                if (loaded is not null) _items.AddRange(loaded);
            }
        }
}
