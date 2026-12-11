namespace CSharpCases.Cases;

/// <summary>
/// 110 模式匹配解构：位置模式、<c>{ }</c> 属性模式、列表模式（C# 11）。
/// 教学点：109 讲的是「怎么分支」，110 讲的是「模式能拆多深」。
/// 列表模式是 C# 11 才补上的一块，它对数组/span/string 都能用，
/// 直接把「首元素 + 长度」这类判断从三行 if 压成一个 pattern。
/// </summary>
public static class Case110
{
    public static string Number => "110";
    public static string Title => "模式匹配解构";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        sb.AppendLine("── 1. 位置模式：依赖 Deconstruct ──");
        var p = new Point(3, -4);
        sb.AppendLine($"new Point(3, -4) → {Quadrant(p)}");
        sb.AppendLine($"再试 (0, 0) → {Quadrant(new Point(0, 0))}，(-1, 2) → {Quadrant(new Point(-1, 2))}");
        sb.AppendLine("原理：类里写 Deconstruct(out int x, out int y)，模式里就能写 (var x, var y) 或 (0, 0)");

        sb.AppendLine();
        sb.AppendLine("── 2. record / ValueTuple 天生带位置模式 ──");
        var r = new Size(1920, 1080);
        sb.AppendLine($"var (w, h) = new Size(1920, 1080) 之后，w={r.Width}, h={r.Height}");
        sb.AppendLine($"ScreenSize(new Size(1920, 1080)) → {ScreenSize(r)}");
        sb.AppendLine($"ScreenSize(new Size(2560, 1440)) → {ScreenSize(new Size(2560, 1440))}");

        sb.AppendLine();
        sb.AppendLine("── 3. 属性模式嵌套：一路往下钻 ──");
        var orders = new[]
        {
            new Order110("A1", new Customer110("张三", new Address110("浙江", "宁波市")), 200m),
            new Order110("A2", new Customer110("李四", new Address110("广东", "广州市")), 800m),
            new Order110("A3", new Customer110("王五", null), 50m),
        };
        foreach (var o in orders)
            sb.AppendLine($"  {o.Id} {o.Customer.Name}（{o.Customer.Address?.City ?? "地址缺失"}）¥{o.Amount} → {RegionPolicy(o)}");
        sb.AppendLine("注意 Address 是 null 时，模式 { Address.City: \"宁波市\" } 只是匹配失败，不会抛异常——");
        sb.AppendLine("这是属性模式和直接 man.Address.City 最大的区别。");

        sb.AppendLine();
        sb.AppendLine("── 4. 列表模式：直接对序列做形状匹配 ──");
        int[][] samples = [[], [1], [1, 2], [1, 2, 3], [5, 6, 7, 8, 9]];
        foreach (var s in samples)
            sb.AppendLine($"  [{string.Join(",", s)}] → {DescribeArray(s)}");

        sb.AppendLine();
        sb.AppendLine("── 5. 列表模式 + 切片：[] 与 .. ──");
        sb.AppendLine("  []              → 空序列");
        sb.AppendLine("  [var only]      → 恰好一个元素，取出来");
        sb.AppendLine("  [var first, .., var last] → 首尾两个，中间任意多");
        sb.AppendLine("  [1, 2, ..]      → 以 1、2 开头");
        sb.AppendLine("  [.., 9, 10]     → 以 9、10 结尾");

        sb.AppendLine();
        sb.AppendLine("切片匹配实战：");
        foreach (var arr in new[] { new[] { 7 }, new[] { 1, 2, 3, 4 }, new[] { 9, 9, 10 } })
            sb.AppendLine($"  [{string.Join(",", arr)}] → {FirstAndLast(arr)}");

        sb.AppendLine();
        sb.AppendLine("── 6. 字符串也能用列表模式（char 序列）──");
        foreach (var s in new[] { "", "a", "abc", "http://x", "https://y" })
            sb.AppendLine($"  \"{s}\" → {UrlHint(s)}");

        sb.AppendLine();
        sb.AppendLine("── 7. Span / ReadOnlySpan 同样支持 ──");
        ReadOnlySpan<char> span = "2026-03-07";
        sb.AppendLine($"\"2026-03-07\" is [var y1, var y2, var y3, var y4, '-', ..] → {span is [var y1, var y2, var y3, var y4, '-', ..]}");
        sb.AppendLine($"分支内才敢用 y1..y4：年份位 = {YearOf(span)}（不分配字符串，纯栈操作）");

        sb.AppendLine();
        sb.AppendLine("── 8. 常见组合：递归下降的文件名解析 ──");
        foreach (var name in new[] { "a.txt", ".gitignore", "archive.tar.gz", "noext" })
            sb.AppendLine($"  {name,-20} → {ParseName(name)}");

        sb.AppendLine();
        sb.AppendLine("── 9. 什么时候别用列表模式 ──");
        sb.AppendLine("· 序列很长且只关心某一位 → 直接用索引更快，模式会先检查长度");
        sb.AppendLine("· 需要多次访问同一元素 → 模式里取出的变量作用域受限，不如显式解构可读");
        sb.AppendLine("· 性能敏感的热路径 → 每个模式都有 Length 检查和边界判断开销，先量再优化");

        return sb.ToString().TrimEnd();
    }

    internal static string YearOf(ReadOnlySpan<char> span) =>
        span is [var y1, var y2, var y3, var y4, '-', ..]
            ? $"{y1}{y2}{y3}{y4}"
            : "(格式不符)";

    internal static string Quadrant(Point p) => p switch
    {
        (0, 0) => "原点",
        (> 0, > 0) => "第一象限",
        (< 0, > 0) => "第二象限",
        (< 0, < 0) => "第三象限",
        (> 0, < 0) => "第四象限",
        (_, 0) => "在 X 轴上",
        _ => "在 Y 轴上",
    };

    internal static string ScreenSize(Size s) => s switch
    {
        (1920, 1080) => "全高清 FHD",
        (2560, 1440) => "2K QHD",
        (3840, 2160) => "4K UHD",
        (var w, var h) when w == h => $"正方形 {w}×{h}",
        var (w, h) => $"自定义 {w}×{h}",
    };

    internal static string RegionPolicy(Order110 o) => o switch
    {
        { Customer.Address.City: "宁波市", Amount: > 500 } => "宁波大客户，包邮 + 满减",
        { Customer.Address.City: "宁波市" } => "宁波本地，包邮",
        { Customer.Address: null } => "地址缺失，需人工联系",
        { Amount: > 500 } => "大额订单，走重点客户流程",
        _ => "常规处理",
    };

    internal static string DescribeArray(int[] a) => a switch
    {
        [] => "空数组",
        [var only] => $"单个元素 {only}",
        [var x, var y] => $"两个元素 {x}+{y}={x + y}",
        [1, 2, 3] => "恰好是 1,2,3（字面量模式）",
        [var first, .., var last] => $"首 {first} 尾 {last}，共 {a.Length} 个",
        _ => "其他",
    };

    internal static string FirstAndLast(int[] a) => a switch
    {
        [var only] => $"唯一元素 {only}",
        [var first, .., var last] => $"首 {first}、尾 {last}",
        [] => "空",
    };

    internal static string UrlHint(string s) => s switch
    {
        [] => "空串",
        ['h', 't', 't', 'p', 's', ..] => "HTTPS 链接",
        ['h', 't', 't', 'p', ..] => "HTTP 链接",
        [var c] => $"单个字符 '{c}'",
        _ => "普通文本",
    };

    internal static string ParseName(string fileName) => fileName switch
    {
        ['.', .. var rest] => $"隐藏文件，名 {new string(rest)}",
        [.., '.', 'g', 'z'] => "压缩包（.gz）",
        [.., '.', 't', 'x', 't'] => "文本文件（.txt）",
        [.., '.'] => "以点结尾（非法）",
        _ => "无扩展名",
    };

    internal readonly record struct Point(int X, int Y);

    internal readonly record struct Size(int Width, int Height);

    internal sealed record Address110(string Province, string City);

    internal sealed record Customer110(string Name, Address110? Address);

    internal sealed record Order110(string Id, Customer110 Customer, decimal Amount);
}
