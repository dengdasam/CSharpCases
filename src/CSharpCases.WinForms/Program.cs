// ── WinForms 入口 ───────────────────────────────────────────────────────
//
// 图形题（056~059 / 063~065）没法用控制台输出，只能开窗体。
// 这里统一改成顶级语句，跟 Samples/ 下那些示例一个写法：
// 全部是一个顺次执行的 .cs 文件，不再包 class Program / Main。
//
//   dotnet run --project src/CSharpCases.WinForms -- list    列出全部图形题
//   dotnet run --project src/CSharpCases.WinForms -- 056     打开第 056 题
//   dotnet run --project src/CSharpCases.WinForms             显示帮助

using CSharpCases.WinForms.Forms;

// 第 1 步：初始化 WinForms（高 DPI、默认字体、视觉样式）
ApplicationConfiguration.Initialize();

// 第 2 步：可选题号 → 窗体工厂的对照表
(string Number, string Title, Func<Form> Factory)[] forms =
[
    ("056", "画圈",           () => new Case056Form()),
    ("057", "画线",           () => new Case057Form()),
    ("058", "画矩形",         () => new Case058Form()),
    ("059", "画图（丑）/065", () => new Case059Form()),
    ("063", "画椭圆 /064",    () => new Case063Form()),
];

// 第 3 步：解析命令行。没给参数、或者给了 -h，就把用法打出来收工。
var raw = args.Length > 0 ? args[0] : null;

if (raw is null or "-h" or "--help")
{
    Console.WriteLine("C# 版图形题（WinForms）");
    Console.WriteLine();
    Console.WriteLine("  dotnet run --project src/CSharpCases.WinForms -- list    列出全部图形题");
    Console.WriteLine("  dotnet run --project src/CSharpCases.WinForms -- 056     打开第 056 题");
    Console.WriteLine();
    Console.WriteLine("注意：需要 Windows + .NET 10 SDK。");
    return;
}

if (raw == "list")
{
    foreach (var (number, title, _) in forms) Console.WriteLine($"{number}  {title}");
    return;
}

// 第 4 步：`56` / `056` / `0056` 都当作 056 处理
var key = raw.TrimStart('0').PadLeft(3, '0');
var match = forms.FirstOrDefault(f => f.Number == key);

if (match.Factory is null)
{
    Console.Error.WriteLine($"找不到第 {raw} 题的窗体。用 -- list 查看编号。");
    return;
}

// 第 5 步：把窗体跑起来，关掉窗就退出
Application.Run(match.Factory());
