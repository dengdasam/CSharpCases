using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 110 题 · 模式匹配解构
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case110;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case110
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        ShowCaptured(sb, "── 1. 位置模式：依赖 Deconstruct ──");
        var p = new Point(3, -4);
        ShowCaptured(sb, $"new Point(3, -4) → {Quadrant(p)}");
        ShowCaptured(sb, $"再试 (0, 0) → {Quadrant(new Point(0, 0))}，(-1, 2) → {Quadrant(new Point(-1, 2))}");
        ShowCaptured(sb, "原理：类里写 Deconstruct(out int x, out int y)，模式里就能写 (var x, var y) 或 (0, 0)");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. record / ValueTuple 天生带位置模式 ──");
        var r = new Size(1920, 1080);
        ShowCaptured(sb, $"var (w, h) = new Size(1920, 1080) 之后，w={r.Width}, h={r.Height}");
        ShowCaptured(sb, $"ScreenSize(new Size(1920, 1080)) → {ScreenSize(r)}");
        ShowCaptured(sb, $"ScreenSize(new Size(2560, 1440)) → {ScreenSize(new Size(2560, 1440))}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. 属性模式嵌套：一路往下钻 ──");
        var orders = new[]
        {
            new Order110("A1", new Customer110("张三", new Address110("浙江", "宁波市")), 200m),
            new Order110("A2", new Customer110("李四", new Address110("广东", "广州市")), 800m),
            new Order110("A3", new Customer110("王五", null), 50m),
        };
        foreach (var o in orders)
            ShowCaptured(sb, $"  {o.Id} {o.Customer.Name}（{o.Customer.Address?.City ?? "地址缺失"}）¥{o.Amount} → {RegionPolicy(o)}");
        ShowCaptured(sb, "注意 Address 是 null 时，模式 { Address.City: \"宁波市\" } 只是匹配失败，不会抛异常——");
        ShowCaptured(sb, "这是属性模式和直接 man.Address.City 最大的区别。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 列表模式：直接对序列做形状匹配 ──");
        int[][] samples = [[], [1], [1, 2], [1, 2, 3], [5, 6, 7, 8, 9]];
        foreach (var s in samples)
            ShowCaptured(sb, $"  [{string.Join(",", s)}] → {DescribeArray(s)}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 列表模式 + 切片：[] 与 .. ──");
        ShowCaptured(sb, "  []              → 空序列");
        ShowCaptured(sb, "  [var only]      → 恰好一个元素，取出来");
        ShowCaptured(sb, "  [var first, .., var last] → 首尾两个，中间任意多");
        ShowCaptured(sb, "  [1, 2, ..]      → 以 1、2 开头");
        ShowCaptured(sb, "  [.., 9, 10]     → 以 9、10 结尾");

        ShowCaptured(sb);
        ShowCaptured(sb, "切片匹配实战：");
        foreach (var arr in new[] { new[] { 7 }, new[] { 1, 2, 3, 4 }, new[] { 9, 9, 10 } })
            ShowCaptured(sb, $"  [{string.Join(",", arr)}] → {FirstAndLast(arr)}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 字符串也能用列表模式（char 序列）──");
        foreach (var s in new[] { "", "a", "abc", "http://x", "https://y" })
            ShowCaptured(sb, $"  \"{s}\" → {UrlHint(s)}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. Span / ReadOnlySpan 同样支持 ──");
        ReadOnlySpan<char> span = "2026-03-07";
        ShowCaptured(sb, $"\"2026-03-07\" is [var y1, var y2, var y3, var y4, '-', ..] → {span is [var y1, var y2, var y3, var y4, '-', ..]}");
        ShowCaptured(sb, $"分支内才敢用 y1..y4：年份位 = {YearOf(span)}（不分配字符串，纯栈操作）");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 常见组合：递归下降的文件名解析 ──");
        foreach (var name in new[] { "a.txt", ".gitignore", "archive.tar.gz", "noext" })
            ShowCaptured(sb, $"  {name,-20} → {ParseName(name)}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 什么时候别用列表模式 ──");
        ShowCaptured(sb, "· 序列很长且只关心某一位 → 直接用索引更快，模式会先检查长度");
        ShowCaptured(sb, "· 需要多次访问同一元素 → 模式里取出的变量作用域受限，不如显式解构可读");
        ShowCaptured(sb, "· 性能敏感的热路径 → 每个模式都有 Length 检查和边界判断开销，先量再优化");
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
