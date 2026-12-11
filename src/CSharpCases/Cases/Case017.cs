namespace CSharpCases.Cases;

/// <summary>
/// 017 字符串构成：统计一段文本里字母、数字、空格、其他的数量。
/// 教学点：char.IsLetter/IsDigit/IsWhiteSpace 按 Unicode 分类，中文汉字也算 Letter（这点和 Python 的 isalpha 一致）。
/// </summary>
public static class Case017
{
    public static string Number => "017";
    public static string Title => "字符串构成";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        string[] samples =
        [
            "runoob 123 abc",
            "Hello, World! 2026",
            "中文 mixed 数字 42 与符号 @#",
            "   ",
        ];

        foreach (var text in samples)
        {
            var (letters, digits, spaces, others) = Count(text);
            sb.AppendLine($"输入：\"{text}\"");
            sb.AppendLine($"  字母 {letters}  数字 {digits}  空格 {spaces}  其他 {others}   合计 {letters + digits + spaces + others} / 长度 {text.Length}");
            sb.AppendLine();
        }

        sb.AppendLine("要点：char.IsLetter 对汉字返回 true —— \"中文\" 计为 2 个字母，不是 2 个其他。");
        sb.AppendLine("下面验证：");
        foreach (var ch in "中A1 @")
            sb.AppendLine($"  '{ch}'  IsLetter={char.IsLetter(ch)}  IsDigit={char.IsDigit(ch)}  IsWhiteSpace={char.IsWhiteSpace(ch)}");
        return sb.ToString().TrimEnd();
    }

    internal static (int Letters, int Digits, int Spaces, int Others) Count(string text)
    {
        int l = 0, d = 0, s = 0, o = 0;
        foreach (var ch in text)
        {
            if (char.IsLetter(ch)) l++;
            else if (char.IsDigit(ch)) d++;
            else if (char.IsWhiteSpace(ch)) s++;
            else o++;
        }
        return (l, d, s, o);
    }
}
