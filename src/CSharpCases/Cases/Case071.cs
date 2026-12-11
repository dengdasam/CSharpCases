namespace CSharpCases.Cases;

/// <summary>
/// 071 输入和输出：从标准输入读取数据并输出。
/// 教学点：Console.ReadLine 返回 string?（可能为 null，EOF），
/// int.TryParse 才是健壮解析，别用 int.Parse 去赌用户输入；
/// 本题为了能被测试自动跑，改用内置样例代替真读键盘。
/// </summary>
public static class Case071
{
    public static string Number => "071";
    public static string Title => "输入和输出";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        sb.AppendLine("模拟用户输入的几组数据（真实运行时来自 Console.ReadLine）：");
        string?[] inputs = ["42", "  17  ", "abc", "", "9999999999999", "-5", null];

        foreach (var raw in inputs)
        {
            var shown = raw is null ? "(null/EOF)" : $"\"{raw}\"";
            sb.AppendLine();
            sb.AppendLine($"输入 {shown}");

            // 1. Parse：直接抛异常
            try
            {
                var parsed = int.Parse(raw ?? "");
                sb.AppendLine($"  int.Parse       → {parsed}");
            }
            catch (ArgumentNullException)
            {
                sb.AppendLine("  int.Parse       → ArgumentNullException（null 输入）");
            }
            catch (FormatException)
            {
                sb.AppendLine("  int.Parse       → FormatException（格式不对）");
            }
            catch (OverflowException)
            {
                sb.AppendLine("  int.Parse       → OverflowException（超出 int 范围）");
            }

            // 2. TryParse：不抛异常，返回 bool
            if (int.TryParse(raw, out var value))
                sb.AppendLine($"  int.TryParse    → true, {value}");

            // 3. TryParse 带样式：允许前后空格
            if (int.TryParse(raw, System.Globalization.NumberStyles.Integer,
                             System.Globalization.CultureInfo.InvariantCulture, out var styled))
                sb.AppendLine($"  TryParse(样式) → true, {styled}");

            // 4. 需要更长整数就 long.TryParse
            if (long.TryParse(raw, out var l))
                sb.AppendLine($"  long.TryParse  → true, {l}");
        }

        sb.AppendLine();
        sb.AppendLine("健壮读取的推荐写法：");
        sb.AppendLine("  int ReadInt()");
        sb.AppendLine("  {");
        sb.AppendLine("      while (true)");
        sb.AppendLine("      {");
        sb.AppendLine("          var line = Console.ReadLine();");
        sb.AppendLine("          if (line is null) throw new EndOfStreamException();  // EOF");
        sb.AppendLine("          if (int.TryParse(line, out var v)) return v;");
        sb.AppendLine("          Console.Write(\"请输入整数：\");");
        sb.AppendLine("      }");
        sb.AppendLine("  }");

        return sb.ToString().TrimEnd();
    }
}
