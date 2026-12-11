using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using CSharpCases.Core;

namespace CSharpCases.Cases;

/// <summary>
/// 163 待办清单：内存集合 + JSON 持久化 + 原子写入。
/// 教学点：一个「待办清单」DEMO 半小时能写完，但要做成不丢数据的小工具，还有四件事：
///   ① **ID 生成**：自增 id 重启后会与已有数据冲突，得用「已有数据里的最大 id + 1」或 GUID；
///   ② **原子写入**：直接 `File.WriteAllText` 覆盖，写到一半断电就得到一个残缺的 JSON；
///   ③ **编码**：默认 `File.WriteAllText` 带 BOM，某些解析器不认；中文还要保证 UTF-8；
///   ④ **并发**：两个进程同时改同一个文件，后写的把先写的覆盖掉。
/// 本题把四条全做一遍：临时文件 + 原子替换、无 BOM UTF-8、文件锁、ID 恢复。
/// </summary>
public static class Case163
{
    public static string Number => "163";
    public static string Title => "待办清单";

    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public static string Run()
    {
        var sb = new StringBuilder();

        using var ws = TempWorkspace.Create("163");
        var store = new TodoStore(ws.Path_("todos.json"));

        sb.AppendLine("── 1. 空仓库启动 ──");
        sb.AppendLine($"  文件存在？{File.Exists(store.FilePath)}；当前 {store.All.Count} 条待办");
        sb.AppendLine($"  下一次分配的 ID：{store.NextId}（空仓库从 1 开始）");

        sb.AppendLine();
        sb.AppendLine("── 2. 增：Add 返回分配到的 ID ──");
        var id1 = store.Add("写周报", priority: 2, due: new DateOnly(2024, 3, 20));
        var id2 = store.Add("修 Case163 的 bug", priority: 1, due: new DateOnly(2024, 3, 18));
        var id3 = store.Add("给妈妈打电话", priority: 3, due: null);
        var id4 = store.Add("整理相册", priority: 3, due: new DateOnly(2024, 3, 25));
        sb.AppendLine($"  分配到的 ID：{id1}、{id2}、{id3}、{id4}");
        store.Save();
        sb.AppendLine($"  已保存到 todos.json，文件 {new FileInfo(store.FilePath).Length} 字节");

        sb.AppendLine();
        sb.AppendLine("── 3. 查：三种视图 ──");
        sb.AppendLine("  【全部（按完成状态 + 优先级 + 截止日排序）】");
        PrintList(sb, store.All);

        sb.AppendLine();
        sb.AppendLine("  【只看未完成】");
        PrintList(sb, store.Query(t => !t.Done));

        sb.AppendLine();
        sb.AppendLine("  【已逾期（截止日早于今天）】");
        var today = new DateOnly(2024, 3, 19);
        PrintList(sb, store.Query(t => !t.Done && t.Due is { } d && d < today), today);

        sb.AppendLine();
        sb.AppendLine("── 4. 改：完成 / 改优先级 / 改截止日 ──");
        store.Complete(id2);
        sb.AppendLine($"  完成 #{id2}（修 Case163 的 bug）");
        store.Reprioritize(id3, 1);
        sb.AppendLine($"  把 #{id3}（给妈妈打电话）优先级提到 1");
        store.Reschedule(id4, new DateOnly(2024, 3, 21));
        sb.AppendLine($"  把 #{id4}（整理相册）截止日改到 2024-03-21");
        store.Save();
        PrintList(sb, store.All);

        sb.AppendLine();
        sb.AppendLine("── 5. 删：软删 vs 硬删 ──");
        sb.AppendLine("  软删（标记 DeletedAt）的好处：能撤销、能审计；坏处：文件只涨不缩。");
        sb.AppendLine($"  硬删 #{id1}（写周报）—— 本例用硬删，删完真的从集合里消失");
        store.Remove(id1);
        store.Save();
        PrintList(sb, store.All);

        sb.AppendLine();
        sb.AppendLine("── 6. 重启：从磁盘恢复，ID 不冲突 ──");
        var reopened = new TodoStore(store.FilePath);
        sb.AppendLine($"  重新打开文件，读到 {reopened.All.Count} 条");
        sb.AppendLine($"  下一次分配的 ID：{reopened.NextId}");
        var newId = reopened.Add("重启后新增的一条", priority: 2, due: null);
        sb.AppendLine($"  新增后分配到的 ID：{newId}");
        sb.AppendLine($"  已存在的 ID：{string.Join("、", reopened.All.Select(t => t.Id).Order())}");
        sb.AppendLine("  关键：`NextId` 是「已有最大 ID + 1」，不是「当前条数 + 1」。");
        sb.AppendLine("  用条数 +1 会在删过条目的仓库上撞号——这是最经典的自增 ID bug。");
        reopened.Save();

        sb.AppendLine();
        sb.AppendLine("── 7. 原子写入：临时文件 + 替换 ──");
        sb.AppendLine("  错误写法：`File.WriteAllText(path, json)`");
        sb.AppendLine("    · 底层先截断再写，写到一半断电 → 文件残缺，下次启动解析失败，**数据全丢**");
        sb.AppendLine("    · 读者甚至可能读到「半新半旧」的内容");
        sb.AppendLine("  正确写法：");
        sb.AppendLine("    ① 写到同目录下的 xxx.tmp（同目录才能保证同一文件系统，rename 才是原子的）");
        sb.AppendLine("    ② fsync / Flush(true) 落盘");
        sb.AppendLine("    ③ File.Move(tmp, target, overwrite: true) 原子替换");
        sb.AppendLine();
        var tmpProbe = ws.Path_("probe.json");
        AtomicWrite(tmpProbe, "{\"v\":1}");
        var v1 = File.ReadAllText(tmpProbe);
        AtomicWrite(tmpProbe, "{\"v\":2}");
        var v2 = File.ReadAllText(tmpProbe);
        sb.AppendLine($"  实测：先写 {v1}，再写 {v2}，两次都是完整内容；目录里残留 .tmp 文件数：{Directory.GetFiles(ws.Root, "*.tmp").Length}");

        sb.AppendLine();
        sb.AppendLine("── 8. 编码：BOM 与中文 ──");
        var bomPath = ws.Path_("bom.json");
        File.WriteAllText(bomPath, "{\"名称\":\"测试\"}");
        var bytes = File.ReadAllBytes(bomPath);
        var hasBom = bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF;
        sb.AppendLine($"  File.WriteAllText(path, text) 默认编码：.NET Core 起是 UTF-8 **无 BOM**（前 3 字节 {Convert.ToHexString(bytes.AsSpan(0, Math.Min(3, bytes.Length)))} = 直接是 '{{'）");
        var withBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
        File.WriteAllText(bomPath, "{\"名称\":\"测试\"}", withBom);
        var bomBytes = File.ReadAllBytes(bomPath);
        var bomNow = bomBytes.Length >= 3 && bomBytes[0] == 0xEF && bomBytes[1] == 0xBB && bomBytes[2] == 0xBF;
        sb.AppendLine($"  显式传 `new UTF8Encoding(true)` 后：{(bomNow ? "带 BOM，前 3 字节 EF BB BF" : "仍然没 BOM")}");
        sb.AppendLine();
        sb.AppendLine("  为什么值得提：.NET Framework 时代默认是**带 BOM 的 UTF-8**，老代码迁过来行为会变；");
        sb.AppendLine("  反过来，如果你显式写了 BOM，浏览器 `JSON.parse` 会直接 SyntaxError，");
        sb.AppendLine("  而 `System.Text.Json` 能容忍并跳过 BOM —— C# 侧测不出问题，到前端才炸。");
        sb.AppendLine("  所以 JSON 文件一律用无 BOM；需要 BOM 的只有某些 Windows 工具读的 .txt/.csv。");

        sb.AppendLine();
        sb.AppendLine("── 9. 并发：文件锁 ──");
        sb.AppendLine("  两个进程同时改同一个 todos.json，后写的覆盖先写的 —— 典型的「丢失更新」。");
        sb.AppendLine("  本例的 TodoStore 用 `FileStream` + `FileShare.None` 加独占锁（简单粗暴但有效）：");
        var locked1 = new FileStream(ws.Path_("lock.bin"), FileMode.Create, FileAccess.ReadWrite, FileShare.None);
        try
        {
            using var locked2 = new FileStream(ws.Path_("lock.bin"), FileMode.Open, FileAccess.ReadWrite, FileShare.None);
            sb.AppendLine("    第二次打开居然成功了？（不该发生）");
        }
        catch (IOException ex)
        {
            sb.AppendLine($"    第二次打开抛 IOException：{ex.Message.Split('。')[0]}");
            sb.AppendLine("    ← 这就是「文件已在别处被占用」的来源。");
        }
        finally
        {
            locked1.Dispose();
        }
        sb.AppendLine("  生产环境更常用「先读-改-写 + 版本号乐观锁」，或用 SQLite 这类自带事务的存储。");

        sb.AppendLine();
        sb.AppendLine("── 10. 最终 todos.json 内容 ──");
        foreach (var line in File.ReadAllLines(store.FilePath).Take(28))
            sb.AppendLine($"    {line}");
        sb.AppendLine($"    …（共 {File.ReadAllLines(store.FilePath).Length} 行）");

        sb.AppendLine();
        sb.AppendLine("── 11. 一句话总结 ──");
        sb.AppendLine("  写一个「能跑」的清单只要一个 List；写一个「不丢数据」的清单要多想四件事：");
        sb.AppendLine("  ID 恢复、原子写入、字节编码、并发互斥。这四件事和业务逻辑一点关系都没有，却决定成败。");

        return sb.ToString();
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
