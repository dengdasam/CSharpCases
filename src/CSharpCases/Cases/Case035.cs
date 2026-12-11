namespace CSharpCases.Cases;

/// <summary>
/// 035 设置输出颜色：让控制台文字带颜色。
/// 原题用 ANSI 转义序列；C# 首选 Console.ForegroundColor，跨 Windows/macOS/Linux 一致。
/// 教学点：Console 颜色与 ANSI 的关系、必须还原默认色（否则后续输出全变色）、
/// 重定向时颜色无效（写入文件时别指望有颜色）。
/// </summary>
public static class Case035
{
    public static string Number => "035";
    public static string Title => "设置输出颜色";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        sb.AppendLine("可用的 ConsoleColor 枚举值：");
        sb.AppendLine("  " + string.Join(", ", Enum.GetNames<ConsoleColor>()));

        sb.AppendLine();
        sb.AppendLine("原题写法是 ANSI 转义：\\u001b[31m 红色 \\u001b[0m 复位");
        sb.AppendLine("C# 首选：Console.ForegroundColor = ConsoleColor.Red; ... 然后还原。");
        sb.AppendLine();

        // 只在交互终端上真染色；重定向/测试环境下输出纯文本，避免污染断言
        var canColor = !Console.IsOutputRedirected;

        void Colored(string text, ConsoleColor color)
        {
            if (!canColor) { sb.AppendLine($"  [冷色演示] {text}"); return; }
            var old = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.WriteLine($"  {text}");
            Console.ForegroundColor = old;
        }

        if (canColor)
        {
            Colored("这是红色 —— 错误", ConsoleColor.Red);
            Colored("这是黄色 —— 警告", ConsoleColor.Yellow);
            Colored("这是绿色 —— 成功", ConsoleColor.Green);
            Colored("这是青色 —— 信息", ConsoleColor.Cyan);
            Colored("这是默认色 —— 普通", ConsoleColor.Gray);
            sb.AppendLine();
            sb.AppendLine("（控制台直接运行时上面几行带真实颜色；测试/重定向环境下自动降级为文本。）");
        }
        else
        {
            sb.AppendLine("当前输出被重定向（管道/文件/测试宿主），颜色 API 无效果，此处只演示调用顺序：");
            sb.AppendLine("  var old = Console.ForegroundColor;");
            sb.AppendLine("  Console.ForegroundColor = ConsoleColor.Red;");
            sb.AppendLine("  Console.WriteLine(\"红色文本\");");
            sb.AppendLine("  Console.ForegroundColor = old;   // 必须还原");
        }

        sb.AppendLine();
        sb.AppendLine("陷阱：");
        sb.AppendLine("  1. 改色后不还原，后面所有输出都变色；用 try/finally 或 using 作用域。");
        sb.AppendLine("  2. Console.ResetColor() 一起复位前景/背景色，比手动存旧值简单。");
        sb.AppendLine("  3. Windows Terminal 支持 ANSI，老式 cmd 需要先开虚拟终端序列；ForegroundColor 没这问题。");
        sb.AppendLine("  4. 颜色信息不进管道：`dotnet run -- 35 > out.txt` 得到的是纯文本。");

        return sb.ToString().TrimEnd();
    }
}
