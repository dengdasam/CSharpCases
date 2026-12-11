using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 035 题 · 设置输出颜色
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case035;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case035
{
        public static void Run()
        {
            var sb = new System.Text.StringBuilder();

            ShowCaptured(sb, "可用的 ConsoleColor 枚举值：");
            ShowCaptured(sb, "  " + string.Join(", ", Enum.GetNames<ConsoleColor>()));

            ShowCaptured(sb);
            ShowCaptured(sb, "原题写法是 ANSI 转义：\\u001b[31m 红色 \\u001b[0m 复位");
            ShowCaptured(sb, "C# 首选：Console.ForegroundColor = ConsoleColor.Red; ... 然后还原。");
            ShowCaptured(sb);

            // 只在交互终端上真染色；重定向/测试环境下输出纯文本，避免污染断言
            var canColor = !Console.IsOutputRedirected;

            void Colored(string text, ConsoleColor color)
            {
                if (!canColor) {
                ShowCaptured(sb, $"  [冷色演示] {text}");
    return; }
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
                ShowCaptured(sb);
                ShowCaptured(sb, "（控制台直接运行时上面几行带真实颜色；测试/重定向环境下自动降级为文本。）");
            }
            else
            {
                ShowCaptured(sb, "当前输出被重定向（管道/文件/测试宿主），颜色 API 无效果，此处只演示调用顺序：");
                ShowCaptured(sb, "  var old = Console.ForegroundColor;");
                ShowCaptured(sb, "  Console.ForegroundColor = ConsoleColor.Red;");
                ShowCaptured(sb, "  Console.WriteLine(\"红色文本\");");
                ShowCaptured(sb, "  Console.ForegroundColor = old;   // 必须还原");
            }

            ShowCaptured(sb);
            ShowCaptured(sb, "陷阱：");
            ShowCaptured(sb, "  1. 改色后不还原，后面所有输出都变色；用 try/finally 或 using 作用域。");
            ShowCaptured(sb, "  2. Console.ResetColor() 一起复位前景/背景色，比手动存旧值简单。");
            ShowCaptured(sb, "  3. Windows Terminal 支持 ANSI，老式 cmd 需要先开虚拟终端序列；ForegroundColor 没这问题。");
            ShowCaptured(sb, "  4. 颜色信息不进管道：`dotnet run -- 35 > out.txt` 得到的是纯文本。");
        }
}
