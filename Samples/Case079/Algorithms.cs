using System.Globalization;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 079 题 · 字符串排序
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case079;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case079
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();
        string[] words = ["banana", "Apple", "apple", "Zebra", "cherry", "Ápple", "中文", "123"];

        ShowCaptured(sb, $"原数组：[{string.Join(", ", words)}]");
        ShowCaptured(sb);

        ShowCaptured(sb, "按 Ordinal（逐码位比较，'A'(65) < 'a'(97)）排序：");
        var ordinal = (string[])words.Clone();
        Array.Sort(ordinal, StringComparer.Ordinal);
        ShowCaptured(sb, $"  [{string.Join(", ", ordinal)}]");

        ShowCaptured(sb);
        ShowCaptured(sb, "按 OrdinalIgnoreCase（忽略大小写）排序：");
        var ignoreCase = (string[])words.Clone();
        Array.Sort(ignoreCase, StringComparer.OrdinalIgnoreCase);
        ShowCaptured(sb, $"  [{string.Join(", ", ignoreCase)}]");

        ShowCaptured(sb);
        ShowCaptured(sb, "按 InvariantCulture（西文文化规则，'a' 与 'A' 视为相邻）排序：");
        var invariant = (string[])words.Clone();
        Array.Sort(invariant, StringComparer.InvariantCulture);
        ShowCaptured(sb, $"  [{string.Join(", ", invariant)}]");

        ShowCaptured(sb);
        ShowCaptured(sb, "按中文拼音排序（需要显式指定 zh-CN 且必须在 Windows 上才有完整 ICU 数据）：");
        try
        {
            var pinyin = new[] { "张三", "李四", "王五", "赵六", "阿七" };
            Array.Sort(pinyin, StringComparer.Create(new CultureInfo("zh-CN"), false));
            ShowCaptured(sb, $"  [{string.Join(", ", pinyin)}]");
        }
        catch (CultureNotFoundException)
        {
            ShowCaptured(sb, "  当前环境缺少 zh-CN 文化数据（ICU 未安装）");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "默认 Array.Sort(string[]) 用的是 Comparer<string>.Default = CurrentCulture 比较，");
        ShowCaptured(sb, "结果随机器区域设置变化 —— 这就是「本机测通过、服务器排序不同」的元凶。");
        ShowCaptured(sb);
        ShowCaptured(sb, "选型：");
        ShowCaptured(sb, "  · 排序要稳定可复现（协议字段、日志、测试断言）→ Ordinal / OrdinalIgnoreCase");
        ShowCaptured(sb, "  · 面向用户展示的名单 → CurrentCulture 或 zh-CN");
        ShowCaptured(sb, "  · 文件路径、键值、标识符 → 一定是 Ordinal，别用文化比较");
    }
}
