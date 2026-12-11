using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 071 题 · 输入和输出
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case071;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case071
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        ShowCaptured(sb, "模拟用户输入的几组数据（真实运行时来自 Console.ReadLine）：");
        string?[] inputs = ["42", "  17  ", "abc", "", "9999999999999", "-5", null];

        foreach (var raw in inputs)
        {
            var shown = raw is null ? "(null/EOF)" : $"\"{raw}\"";
            ShowCaptured(sb);
            ShowCaptured(sb, $"输入 {shown}");

            // 1. Parse：直接抛异常
            try
            {
                var parsed = int.Parse(raw ?? "");
                ShowCaptured(sb, $"  int.Parse       → {parsed}");
            }
            catch (ArgumentNullException)
            {
                ShowCaptured(sb, "  int.Parse       → ArgumentNullException（null 输入）");
            }
            catch (FormatException)
            {
                ShowCaptured(sb, "  int.Parse       → FormatException（格式不对）");
            }
            catch (OverflowException)
            {
                ShowCaptured(sb, "  int.Parse       → OverflowException（超出 int 范围）");
            }

            // 2. TryParse：不抛异常，返回 bool
            if (int.TryParse(raw, out var value))
                ShowCaptured(sb, $"  int.TryParse    → true, {value}");

            // 3. TryParse 带样式：允许前后空格
            if (int.TryParse(raw, System.Globalization.NumberStyles.Integer,
                             System.Globalization.CultureInfo.InvariantCulture, out var styled))
                ShowCaptured(sb, $"  TryParse(样式) → true, {styled}");

            // 4. 需要更长整数就 long.TryParse
            if (long.TryParse(raw, out var l))
                ShowCaptured(sb, $"  long.TryParse  → true, {l}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "健壮读取的推荐写法：");
        ShowCaptured(sb, "  int ReadInt()");
        ShowCaptured(sb, "  {");
        ShowCaptured(sb, "      while (true)");
        ShowCaptured(sb, "      {");
        ShowCaptured(sb, "          var line = Console.ReadLine();");
        ShowCaptured(sb, "          if (line is null) throw new EndOfStreamException();  // EOF");
        ShowCaptured(sb, "          if (int.TryParse(line, out var v)) return v;");
        ShowCaptured(sb, "          Console.Write(\"请输入整数：\");");
        ShowCaptured(sb, "      }");
        ShowCaptured(sb, "  }");
    }
}
