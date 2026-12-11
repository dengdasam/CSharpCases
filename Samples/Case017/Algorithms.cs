using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 017 题 · 字符串构成
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case017;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case017
{
    public static void Run()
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
            ShowCaptured(sb, $"输入：\"{text}\"");
            ShowCaptured(sb, $"  字母 {letters}  数字 {digits}  空格 {spaces}  其他 {others}   合计 {letters + digits + spaces + others} / 长度 {text.Length}");
            ShowCaptured(sb);
        }

        ShowCaptured(sb, "要点：char.IsLetter 对汉字返回 true —— \"中文\" 计为 2 个字母，不是 2 个其他。");
        ShowCaptured(sb, "下面验证：");
        foreach (var ch in "中A1 @")
            ShowCaptured(sb, $"  '{ch}'  IsLetter={char.IsLetter(ch)}  IsDigit={char.IsDigit(ch)}  IsWhiteSpace={char.IsWhiteSpace(ch)}");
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
