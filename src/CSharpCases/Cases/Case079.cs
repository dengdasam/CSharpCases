using System.Globalization;

namespace CSharpCases.Cases;

/// <summary>
/// 079 字符串排序：对字符串数组排序。
/// 教学点：默认 string.CompareTo 是文化敏感排序，结果依赖系统区域设置；
/// Ordinal 是逐码位比较（稳定、可预测）；InvariantCulture 是「西文规则但不看地区」。
/// 三种排序结果在含大小写、重音、中文时完全不同。
/// </summary>
public static class Case079
{
    public static string Number => "079";
    public static string Title => "字符串排序";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();
        string[] words = ["banana", "Apple", "apple", "Zebra", "cherry", "Ápple", "中文", "123"];

        sb.AppendLine($"原数组：[{string.Join(", ", words)}]");
        sb.AppendLine();

        sb.AppendLine("按 Ordinal（逐码位比较，'A'(65) < 'a'(97)）排序：");
        var ordinal = (string[])words.Clone();
        Array.Sort(ordinal, StringComparer.Ordinal);
        sb.AppendLine($"  [{string.Join(", ", ordinal)}]");

        sb.AppendLine();
        sb.AppendLine("按 OrdinalIgnoreCase（忽略大小写）排序：");
        var ignoreCase = (string[])words.Clone();
        Array.Sort(ignoreCase, StringComparer.OrdinalIgnoreCase);
        sb.AppendLine($"  [{string.Join(", ", ignoreCase)}]");

        sb.AppendLine();
        sb.AppendLine("按 InvariantCulture（西文文化规则，'a' 与 'A' 视为相邻）排序：");
        var invariant = (string[])words.Clone();
        Array.Sort(invariant, StringComparer.InvariantCulture);
        sb.AppendLine($"  [{string.Join(", ", invariant)}]");

        sb.AppendLine();
        sb.AppendLine("按中文拼音排序（需要显式指定 zh-CN 且必须在 Windows 上才有完整 ICU 数据）：");
        try
        {
            var pinyin = new[] { "张三", "李四", "王五", "赵六", "阿七" };
            Array.Sort(pinyin, StringComparer.Create(new CultureInfo("zh-CN"), false));
            sb.AppendLine($"  [{string.Join(", ", pinyin)}]");
        }
        catch (CultureNotFoundException)
        {
            sb.AppendLine("  当前环境缺少 zh-CN 文化数据（ICU 未安装）");
        }

        sb.AppendLine();
        sb.AppendLine("默认 Array.Sort(string[]) 用的是 Comparer<string>.Default = CurrentCulture 比较，");
        sb.AppendLine("结果随机器区域设置变化 —— 这就是「本机测通过、服务器排序不同」的元凶。");
        sb.AppendLine();
        sb.AppendLine("选型：");
        sb.AppendLine("  · 排序要稳定可复现（协议字段、日志、测试断言）→ Ordinal / OrdinalIgnoreCase");
        sb.AppendLine("  · 面向用户展示的名单 → CurrentCulture 或 zh-CN");
        sb.AppendLine("  · 文件路径、键值、标识符 → 一定是 Ordinal，别用文化比较");

        return sb.ToString().TrimEnd();
    }
}
