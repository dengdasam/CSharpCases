// ── 示例查看器入口 ─────────────────────────────────────────────────────
//
// 189 个示例都是独立 Exe，逐个 dotnet run 太麻烦。这个窗口把「选题目 →
// 看代码 → 点跑 → 看输出」全放在一屏里，双击 exe 就能用。
//
// 启动方式：
//   dotnet run --project src/CSharpCases.Viewer
//   dotnet run --project src/CSharpCases.Viewer -- 188          直接打开第 188 题
//   dotnet run --project src/CSharpCases.Viewer -- 188 --run    打开并立即运行
//   或者双击 src/CSharpCases.Viewer/bin/Release/net10.0-windows/CSharpCases.Viewer.exe

using CSharpCases.Viewer;

ApplicationConfiguration.Initialize();

var number = args.FirstOrDefault(a => !a.StartsWith('-'));
var autoRun = args.Any(a => a is "--run" or "-r");
var dump = args.Any(a => a == "--dump-layout");

try
{
    var form = new MainForm(number, autoRun);

    if (dump)
    {
        // 自检模式：布局排完就把控件尺寸写文件然后退出，不开窗口。
        // 用文件而不是 stdout，因为 WinExe 没有控制台。
        form.Shown += (_, _) =>
        {
            var path = Path.Combine(AppContext.BaseDirectory, "layout.txt");
            File.WriteAllText(path, form.DumpLayout(), System.Text.Encoding.UTF8);
            form.Close();
        };
    }

    Application.Run(form);
}
catch (Exception ex)
{
    // 找不到 Samples/ 之类的启动期错误，用弹窗说清楚，别让窗口一闪就没了
    MessageBox.Show($"{ex.Message}", "查看器启动失败",
        MessageBoxButtons.OK, MessageBoxIcon.Error);
}
