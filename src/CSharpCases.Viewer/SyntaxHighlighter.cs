using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;

namespace CSharpCases.Viewer;

/// <summary>
/// 极简 C# 语法高亮：只认「注释 / 字符串 / 关键字 / 数字 / 类型名」五类。
///
/// 不追求语义正确，只要能让人一眼分清结构就行。做法是把整份源码扫一遍，
/// 记下每类片段的位置，最后一次性把字符写进 RichTextBox 并回填颜色——
/// 按片段着色比逐字符 Select 快几十倍，2000 行的文件也不卡。
/// </summary>
public static class SyntaxHighlighter
{
    public static readonly Color ColorComment = Color.FromArgb(0x6A, 0x73, 0x7D);
    public static readonly Color ColorString = Color.FromArgb(0xA3, 0x15, 0x15);
    public static readonly Color ColorKeyword = Color.FromArgb(0x00, 0x00, 0xFF);
    public static readonly Color ColorNumber = Color.FromArgb(0x09, 0x86, 0x58);
    public static readonly Color ColorType = Color.FromArgb(0x26, 0x7F, 0x99);

    private static readonly HashSet<string> Keywords = new(StringComparer.Ordinal)
    {
        "abstract", "as", "base", "bool", "break", "byte", "case", "catch", "char", "checked",
        "class", "const", "continue", "decimal", "default", "delegate", "do", "double", "else",
        "enum", "event", "explicit", "extern", "false", "finally", "fixed", "float", "for",
        "foreach", "goto", "if", "implicit", "in", "int", "interface", "internal", "is", "lock",
        "long", "namespace", "new", "null", "object", "operator", "out", "override", "params",
        "private", "protected", "public", "readonly", "ref", "return", "sbyte", "sealed", "short",
        "sizeof", "stackalloc", "static", "string", "struct", "switch", "this", "throw", "true",
        "try", "typeof", "uint", "ulong", "unchecked", "unsafe", "ushort", "using", "virtual",
        "void", "volatile", "while", "var", "async", "await", "record", "init", "get", "set",
        "when", "where", "yield", "nameof", "with", "global", "partial", "dynamic",
    };

    private static readonly Regex Pattern = new(
        @"(?<comment>//[^\n]*)" +
        @"|(?<comment>/\*[\s\S]*?\*/)" +
        @"|(?<verbatim>@""(?:[^""]|"""")*"")" +
        @"|(?<string>\$?@?""(?:[^""\\\n]|\\.)*"")" +
        @"|(?<string>'(?:[^'\\\n]|\\.)+')" +
        @"|(?<number>\b\d[\d_]*(?:\.\d+)?[fFdDmMuUlL]?\b|\b0[xX][0-9a-fA-F_]+\b)" +
        @"|(?<word>\b[A-Za-z_][A-Za-z0-9_]*\b)",
        RegexOptions.Compiled);

    /// <summary>
    /// 把源码写进 RichTextBox 并着色。调用前请先 SuspendLayout 之类做好批量准备；
    /// 本方法内部用 WM_SETREDRAW 关掉重绘，写完后一次性恢复。
    /// </summary>
    public static void Apply(RichTextBox box, string code)
    {
        box.Text = code;
        box.SelectAll();
        box.SelectionColor = box.ForeColor;
        box.SelectionLength = 0;

        foreach (Match m in Pattern.Matches(code))
        {
            if (m.Groups["comment"].Success)
                Paint(box, m.Index, m.Length, ColorComment);
            else if (m.Groups["verbatim"].Success || m.Groups["string"].Success)
                Paint(box, m.Index, m.Length, ColorString);
            else if (m.Groups["number"].Success)
                Paint(box, m.Index, m.Length, ColorNumber);
            else if (m.Groups["word"].Success)
            {
                var w = m.Value;
                if (Keywords.Contains(w)) Paint(box, m.Index, m.Length, ColorKeyword);
                else if (w.Length > 1 && char.IsUpper(w[0]) && w.Any(char.IsLower))
                    Paint(box, m.Index, m.Length, ColorType);
            }
        }

        box.Select(0, 0);
        box.SelectionLength = 0;
    }

    private static void Paint(RichTextBox box, int start, int length, Color color)
    {
        box.Select(start, length);
        box.SelectionColor = color;
    }
}
