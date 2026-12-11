#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
把 src/CSharpCases/Cases/CaseNNN.cs 拆成 Samples/CaseNNN/ 下的示例页工程。

转换是「纯机械搬砖」：正文里每一个教学段落、每一处注释、每一个输出字符串
都原样保留，只换掉下面这些「包装」：

    namespace CSharpCases.Cases;      -> namespace Local;
    public static string Number       -> 删掉
    public static string Title        -> 删掉（挪到 Program.cs 的头部注释）
    public static string Run()        -> public static void Run()
    var sb = new Xxx();               -> 删掉
    sb.AppendLine(X);                 -> Show(X);
    return sb.ToString().TrimEnd();   -> 删掉
    using CSharpCases.Core;           -> using static Local.Helpers;

Program.cs 里用 using static Local.Helpers / Local.CaseNNN，把 Show 和本题的
算法方法都当「本地函数」用，于是正文读起来就像一份 C# 脚本。
"""
import os
import re
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
CASES = os.path.join(ROOT, "src", "CSharpCases", "Cases")
SAMPLES = os.path.join(ROOT, "Samples")


# ── 词法扫描：跳过字符串 / 字符 / 注释 ─────────────────────────

def skip_line_comment(t, i):
    j = t.find("\n", i)
    return len(t) if j < 0 else j


def skip_block_comment(t, i):
    j = t.find("*/", i + 2)
    return len(t) if j < 0 else j + 2


def skip_plain(t, i):
    """i 指向开引号之后；返回结尾引号 + 1。"""
    while i < len(t):
        c = t[i]
        if c == "\\":
            i += 2
            continue
        if c == '"':
            return i + 1
        i += 1
    raise ValueError("普通串未闭合")


def skip_verbatim(t, i):
    """i 指向 @\" 之后；"" 视为转义引号。"""
    while i < len(t):
        if t[i] == '"':
            if i + 1 < len(t) and t[i + 1] == '"':
                i += 2
                continue
            return i + 1
        i += 1
    raise ValueError("逐字串未闭合")


def _skip_char(t, i):
    while i < len(t):
        if t[i] == "\\":
            i += 2
            continue
        if t[i] == "'":
            return i + 1
        i += 1
    raise ValueError("字符字面量未闭合")


def skip_interp(t, i):
    """i 指向 $\" 之后；返回插值串结尾引号 + 1。"""
    hole = 0
    brace = 0
    while i < len(t):
        c = t[i]
        if hole == 0:
            if c == "\\":
                i += 2
                continue
            if c == "{":
                if i + 1 < len(t) and t[i + 1] == "{":
                    i += 2
                    continue
                hole = 1
                brace = 0
                i += 1
                continue
            if c == "}":
                if i + 1 < len(t) and t[i + 1] == "}":
                    i += 2
                    continue
            if c == '"':
                return i + 1
            i += 1
            continue
        # 洞里：跳过嵌套字面量
        if c == '"':
            if i > 1 and t[i - 2] == "$" and t[i - 1] == "@":
                i = skip_interp(t, i + 1)
                continue
            if i > 0 and t[i - 1] == "$":
                i = skip_interp(t, i + 1)
                continue
            if i > 0 and t[i - 1] == "@":
                i = skip_verbatim(t, i + 1)
                continue
            i = skip_plain(t, i + 1)
            continue
        if c == "@" and i + 1 < len(t) and t[i + 1] == '"':
            i = skip_verbatim(t, i + 2)
            continue
        if c == "$" and i + 1 < len(t) and t[i + 1] == '"':
            i = skip_interp(t, i + 2)
            continue
        if c == "'":
            i = _skip_char(t, i + 1)
            continue
        if c == "{":
            brace += 1
        elif c == "}":
            if brace == 0:
                hole = 0
            else:
                brace -= 1
        i += 1
    raise ValueError("插值串未闭合")


def scan(t, i, stops):
    """从 i 开始扫描，返回第一个「不在字面量/注释里」且属于 stops 的字符下标。"""
    n = len(t)
    while i < n:
        c = t[i]
        if c == "/" and t.startswith("//", i):
            i = skip_line_comment(t, i)
            continue
        if c == "/" and t.startswith("/*", i):
            i = skip_block_comment(t, i)
            continue
        if c == '"':
            i = skip_plain(t, i + 1)
            continue
        if c == "'":
            i = _skip_char(t, i + 1)
            continue
        if c == "@" and t.startswith('@"', i):
            i = skip_verbatim(t, i + 2)
            continue
        if t.startswith('$@"', i):
            i = skip_interp(t, i + 3)
            continue
        if t.startswith('$"', i):
            i = skip_interp(t, i + 2)
            continue
        if c in stops:
            return i
        i += 1
    return n


def match_brace(t, open_idx):
    depth = 1
    i = open_idx + 1
    n = len(t)
    while i < n:
        c = t[i]
        if c == "/" and t.startswith("//", i):
            i = skip_line_comment(t, i)
            continue
        if c == "/" and t.startswith("/*", i):
            i = skip_block_comment(t, i)
            continue
        if c == '"':
            i = skip_plain(t, i + 1)
            continue
        if c == "'":
            i = _skip_char(t, i + 1)
            continue
        if c == "@" and t.startswith('@"', i):
            i = skip_verbatim(t, i + 2)
            continue
        if t.startswith('$@"', i):
            i = skip_interp(t, i + 3)
            continue
        if t.startswith('$"', i):
            i = skip_interp(t, i + 2)
            continue
        if c == "{":
            depth += 1
        elif c == "}":
            depth -= 1
            if depth == 0:
                return i
        i += 1
    raise ValueError("花括号不配对")


def find_close_paren(t, open_idx):
    depth = 1
    i = open_idx + 1
    n = len(t)
    while i < n:
        c = t[i]
        if c == '"':
            if i > 0 and t[i - 1] == "@":
                i = skip_verbatim(t, i + 1)
                continue
            if i > 0 and t[i - 1] == "$":
                i = skip_interp(t, i + 1)
                continue
            i = skip_plain(t, i + 1)
            continue
        if c == "'":
            i = _skip_char(t, i + 1)
            continue
        if c == "@" and t.startswith('@"', i):
            i = skip_verbatim(t, i + 2)
            continue
        if t.startswith('$"', i):
            i = skip_interp(t, i + 2)
            continue
        if c in "([{":
            depth += 1
        elif c in ")]}":
            depth -= 1
            if depth == 0:
                return i
        i += 1
    raise ValueError("圆括号不配对")


# ── 解析 ────────────────────────────────────────────────────

def read(p):
    with open(p, encoding="utf-8-sig") as f:
        return f.read()


def neutralize(text):
    """把插值串里的 {} 洞和 [] 索引里的大括号换成不会干扰配对的占位符。

    只为让「数括号、切成员」这一步不出错；产出的正文照样是合法 C#，
    因为这些地方只是字符串内容或下标常量，语义不变。
    """
    out = []
    i, n = 0, len(text)
    while i < n:
        c = text[i]
        if text.startswith('$"', i):
            j = skip_interp(text, i + 2)
            chunk = text[i:j]
            chunk = re.sub(r"\$\{(?:[^{}]|\{[^{}]*\})*\}",
                           lambda m: "<HOLE>", chunk)
            out.append(chunk)
            i = j
            continue
        if text.startswith('$@"', i):
            j = skip_interp(text, i + 3)
            out.append(text[i:j])
            i = j
            continue
        out.append(c)
        i += 1
    return "".join(out)


def split_members(body):
    """按顶层切成成员，返回 [(kind, name, text)]。"""
    members = []
    i, n = 0, len(body)
    while i < n:
        j = i
        while j < n:
            if body[j].isspace():
                j += 1
            elif body.startswith("//", j):
                j = skip_line_comment(body, j)
            elif body.startswith("/*", j):
                j = skip_block_comment(body, j)
            else:
                break
        if j >= n:
            break
        k = scan(body, j, "{;")
        if k >= n:
            members.append(_classify(body[i:]))
            break
        if body[k] == ";":
            k2 = body.find("\n", k)
            k2 = n if k2 < 0 else k2 + 1
            members.append(_classify(body[i:k2]))
            i = k2
            continue
        end = match_brace(body, k) + 1
        while end < n and body[end] in " \t\r\n":
            end += 1
        if end < n and body[end] == ";":
            end += 1
        members.append(_classify(body[i:end]))
        i = end
    return members


def _classify(text):
    b = text.find("{")
    head = text[:b] if b >= 0 else text
    m = re.search(r"\b(class|record|struct|enum|interface)\s+(\w+)", head)
    if m:
        return ("nested", m.group(2), text)
    m2 = re.search(r"\b(\w+)\s*\(", head)
    if m2:
        return ("method", m2.group(1), text)
    return ("other", "?", text)


def parse_case(path):
    text = read(path)
    num = re.search(r'public static string Number\s*=>\s*"(\d{3})"', text).group(1)
    title = re.search(r'public static string Title\s*=>\s*"([^"]*)"', text).group(1)
    m_cls = re.search(r'(?:\[[^\]]*\]\s*)*public static (partial )?class Case', text)
    cls_at = m_cls.start()
    is_partial = m_cls.group(1) is not None
    head = text[:text.index("namespace CSharpCases.Cases")]
    usings = []
    for mm in re.finditer(r"^using ([\w.]+)\s*;\s*$", head, flags=re.M):
        u = mm.group(1).strip()
        if u != "CSharpCases.Core":
            usings.append(u)

    core_files = []
    if "using CSharpCases.Core;" in head:
        shared_dir = os.path.join(SAMPLES, "_shared")
        for fn in sorted(os.listdir(shared_dir)):
            if fn.endswith(".cs") and fn != "Helpers.cs":
                core_files.append(os.path.join(shared_dir, fn))

    open_idx = text.index("{", text.index("class Case", cls_at))
    close_idx = match_brace(text, open_idx)
    body = text[open_idx + 1:close_idx]
    siblings = text[close_idx + 1:]
    return {
        "usings": usings,
        "core_files": core_files,
        "siblings": siblings,
        "num": num,
        "title": title,
        "partial": is_partial,
        "members": split_members(body),
        "raw": text,
    }


# ── 模板 ────────────────────────────────────────────────────

PROGRAM_HEAD = """// ── {num} {title} ─────────────────────────────────────────────
//
// 第 {num} 题 · 独立可运行的示例页
//   运行：dotnet run --project Samples/Case{num}
//
// Algorithms.cs 里是「算法 + 逐节讲解 + 实测输出」，本文件只做两件事：
// 把控制台设成 UTF-8，然后把 Run() 跑一遍——就像一份可以按 F5 的讲义。
//
// 两个 using static：
//   Local.Helpers   -> Show(...) / Write(...) 这些控制台小工具
//   Local.Case{num} -> 本题的算法方法，直接当本地函数调用

using System.Text;
using static Local.Helpers;
using static Local.Case{num};

Console.OutputEncoding = Encoding.UTF8;

Run();
"""

ALGO_HEAD = """using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 {num} 题 · {title}
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case{num};</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static{partial}class Case{num}
{{
"""

CSPROJ = """<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <RootNamespace>Local</RootNamespace>
    <AssemblyName>Sample{num}</AssemblyName>
    <NoWarn>$(NoWarn);CA1416;CS8321</NoWarn>
  </PropertyGroup>

  <!-- Program.cs 与 Algorithms.cs 由 SDK 默认包含；这里补一份共享的控制台小工具 -->
  <ItemGroup>
    <Compile Include="..{sep}_shared{sep}Helpers.cs" Link="Helpers.cs" />
  </ItemGroup>

</Project>
"""

HELPERS = r"""using System.Text;

namespace Local;

/// <summary>
/// 控制台输出小工具。用 <c>using static Local.Helpers;</c> 引入后，
/// 正文可以直接写 <c>Show("累计: " + total)</c>。
/// 刻意只提供「写一行 / 写一段」两个方法，不提供格式化重载——
/// 想控制格式就在调用处用插值串，别指望它替你补默认格式。
/// </summary>
public static class Helpers
{
    /// <summary>写一行；传 null 或空串就是空行。</summary>
    public static void Show(string? text = null) => Console.WriteLine(text);

    /// <summary>只写内容、不换行。</summary>
    public static void Write(string text) => Console.Write(text);

    /// <summary>写一行，同时把原文追加进一个 StringBuilder（给「边输出边攒字符串」的题目用）。</summary>
    public static void ShowCaptured(StringBuilder sb, string? text = null)
    {
        Console.WriteLine(text);
        sb.AppendLine(text);
    }

    /// <summary>写内容不换行，同时追加进 StringBuilder。</summary>
    public static void WriteCaptured(StringBuilder sb, string text)
    {
        Console.Write(text);
        sb.Append(text);
    }
}
"""


def dedent_block(block):
    lines = block.splitlines(keepends=True)
    while lines and not lines[0].strip():
        lines.pop(0)
    widths = [len(l) - len(l.lstrip(" ")) for l in lines if l.strip()]
    cut = min(widths) if widths else 0
    # keepends=True 已把行尾换行留在 l 里，不能再补一个，
    # 否则每行后面都会多出一个空行
    out = []
    for l in lines:
        if l.strip():
            out.append(l[cut:])
        else:
            out.append("\n" if l.endswith("\n") else "")
    return "".join(out)


def indent_of(line):
    return line[:len(line) - len(line.lstrip(" \t"))]


def to_literal(arg):
    a = arg.strip()
    if not a:
        return "Show();"
    if a.startswith("@"):
        return f"Show({a});"
    if a.startswith('"') and a.endswith('"') and a.count('"') == 2 and "\\" not in a[1:-1]:
        return 'Show(@"' + a[1:-1] + '");'
    return f"Show({a});"


def expand_appends(text, capture=False, var="sb"):
    """把 sb.AppendLine / sb.Append 换成输出调用（支持跨行串接）。

    capture=False：Show(...) / Write(...)，直接打控制台；
    capture=True ：ShowCaptured(sb, ...) / WriteCaptured(sb, ...)，同时写进 sb。
    """
    out = []
    pos = 0
    while True:
        i1 = text.find("sb.AppendLine(", pos)
        i2 = text.find("sb.Append(", pos)
        cand = [x for x in (i1, i2) if x >= 0]
        if not cand:
            out.append(text[pos:])
            break
        idx = min(cand)
        is_line = idx == i1
        line_start = text.rfind("\n", 0, idx) + 1
        out.append(text[pos:line_start])
        arg_start = idx + (len("sb.AppendLine(") if is_line else len("sb.Append("))
        close = find_close_paren(text, arg_start - 1)
        arg = text[arg_start:close]
        ws = indent_of(text[line_start:idx])
        head = text[line_start:idx].strip()
        if capture:
            if is_line:
                full = f"ShowCaptured({var}" + (", " + arg.strip() if arg.strip() else "") + ");"
            else:
                full = f"WriteCaptured({var}, " + arg.strip() + ");"
        elif is_line:
            full = to_literal(arg)
        else:
            full = "Write(" + arg.strip() + ");"
        stmt = ws + (head + "\n" + ws if head else "") + full
        if not out[-1].endswith("\n") and out[-1].strip():
            out.append("\n")
        out.append(stmt + "\n")
        pos = close + 1
        while pos < len(text) and text[pos] in " \t;":
            pos += 1
        # 语句自己已经补了行尾换行，原行的那个换行要一并吃掉，否则每句后面多一个空行
        if pos < len(text) and text[pos] == "\n":
            pos += 1
        consumed = text.count("\n", line_start, pos)
        extra = max(0, consumed - 1)
        while extra:
            nxt = text.find("\n", pos)
            if nxt < 0:
                pos = len(text)
                break
            if text[pos:nxt].strip():
                break
            pos = nxt + 1
            extra -= 1
    return "".join(out)


def rewrite_run(text):
    if "public static string Run()" not in text:
        return text
    t = text.replace("public static string Run()", "public static void Run()")
    t = re.sub(r"^[ \t]*return\s+sb\s*\.\s*ToString\(\)[^\n]*\n", "", t, flags=re.M)
    return expand_appends(t, capture="sb" in text)


def indent(block, spaces=4):
    pad = " " * spaces
    return "".join(pad + ln if ln.strip() else ln for ln in block.splitlines(keepends=True))


def squeeze(block):
    """压缩空白：连续空行最多保留一行，`{` 后 / `}` 前的空行删掉。

    转换把独占一行的 `sb.AppendLine(...)` 换成 `Show(...)` 时，游标会越过原行尾
    并吞掉后续空行，容易堆出双倍空行。这里只做「连续空行收成一行」这一件事，
    不动任何语句的相对位置——版式节奏和原文件保持一致。
    """
    out = []
    blank = False
    for ln in block.splitlines():
        ln = ln.rstrip()
        if ln.strip():
            out.append(ln)
            blank = False
            continue
        if blank:
            continue          # 已经有一个空行了，后面连续的都丢掉
        blank = True
        out.append("")
    while out and not out[-1].strip():
        out.pop()
    # `{` 后紧跟的空行、`}` 前的空行没有意义
    cleaned = []
    for i, ln in enumerate(out):
        if not ln.strip():
            prev = cleaned[-1].strip() if cleaned else ""
            nxt = next((x.strip() for x in out[i + 1:] if x.strip()), "")
            if prev.endswith("{") or nxt.startswith("}"):
                continue
        cleaned.append(ln)
    return "\n".join(cleaned)


def rename_members(text, names):
    """把与 Helpers.Show/Write 撞名的成员改个名（Format_<原名>）。

    方法组写法（Select(Show)、Where(Show)）没有括号，光替换 "Show(" 会漏掉，
    所以追加一条「出现在实参位置的裸标识符」规则。
    """
    for n in names:
        text = re.sub(rf"\b{re.escape(n)}\(", f"Format_{n}(", text)
        # 方法组：foo(Show) / foo(a, Show) / foo(Show, b)
        text = re.sub(rf"([(,]\s*){re.escape(n)}\s*([,)])", rf"\1Format_{n}\2", text)
    return text


def namespace_ize(body):
    """被提升到命名空间层的类型：内部成员一律改成 public。

    两条规则：
    1. 已有 private/internal/protected 前缀的，直接换掉；
    2. 没有任何访问修饰符的成员声明（C# 里默认 private），补上 public。
    第 2 条是 CS0737 的成因——接口成员被默认成 private，接口就"没实现"。
    """
    out = []
    for ln in body.split("\n"):
        s = ln.strip()
        if not s or s.startswith(("//", "///", "/*", "*", "#")):
            out.append(ln)
            continue
        if re.match(r"^(private|internal|protected)\b", s):
            out.append(re.sub(r"^([ \t]*)(?:private|internal|protected)\s+", r"\1public ", ln))
            continue
        # 无修饰符的成员声明：类型 / 方法 / 属性 / 字段
        if re.match(r"^(?:static\s+|sealed\s+|readonly\s+|abstract\s+|virtual\s+|override\s+|async\s+|extern\s+|partial\s+|unsafe\s+)*"
                    r"(?:class|record|struct|interface|enum|delegate|[A-Za-z_][\w.<>\[\]?,\s]*\s+[A-Z_]\w*\s*[\\(\\{\\=;])", s):
            out.append(re.sub(r"^([ \t]*)", r"\1public ", ln, count=1))
            continue
        out.append(ln)
    return "\n".join(out)


def build_algorithms(case):
    extra = "".join(f"using {u};\n" for u in case["usings"])
    parts = []
    if extra:
        parts.append(extra + "\n")
    parts.append(ALGO_HEAD.format(
        num=case["num"], title=case["title"],
        partial=" partial " if case["partial"] else " "))
    collide = {name for kind, name, _ in case["members"]
               if kind == "method" and name in ("Show", "Write")}
    tail_extra = []
    # 含扩展方法的嵌套类必须提到命名空间层（CS1109）。
    # 同时收集它签名里用到的类型（this Base b / 返回 T），这些类型若还是本类嵌套类型，
    # 也必须一并提上来，否则提升后外部看不见（CS0246）。
    promoted_targets = set()
    ext_classes = [name for kind, name, text in case["members"]
                   if kind == "nested" and "this " in text]
    promoted_targets.update(ext_classes)
    for kind, name, text in case["members"]:
        if kind == "nested" and name in ext_classes:
            # 参数类型：this Foo x / this Foo<T> x
            promoted_targets.update(re.findall(r"\bthis\s+(?:ref\s+|in\s+|out\s+)?([A-Z]\w*)", text))
            # 返回类型 / 泛型约束里的类型
            promoted_targets.update(re.findall(r"\)\s*=>?\s*([A-Z]\w*)", text))
    nested_names = {n for k, n, _ in case["members"] if k == "nested"}
    promoted_targets &= nested_names | set(ext_classes)
    # 被提升的类型若自己也引用了别的嵌套类型，递归补上
    changed = True
    while changed:
        changed = False
        for kind, name, text in case["members"]:
            if kind == "nested" and name in promoted_targets:
                for ref in re.findall(r"\b([A-Z][A-Za-z0-9_]*)\b", text):
                    if ref != name and ref in nested_names and ref not in promoted_targets:
                        promoted_targets.add(ref)
                        changed = True
    for kind, name, text in case["members"]:
        if kind == "other" and re.search(r"public static string (Number|Title)\b", text):
            continue
        body = text
        if collide:
            body = rename_members(body, collide)
        # 只去掉指向本类的限定前缀；像 Case132.Foo() 这种跨题引用必须原样保留
        body = re.sub(rf"\bCase{case['num']}\.(?!\d)", "", body)
        if kind == "method":
            body = rewrite_run(body)
        if kind == "nested" and name in promoted_targets:
            # 扩展方法必须待在顶级静态类里（CS1109），被它引用的类型也要一起搬到命名空间层
            body = re.sub(r"^[ \t]*(public|internal|private|protected)\s+", "", body, flags=re.M)
            body = namespace_ize(body)
            tail_extra.append(body.strip("\n") + "\n")
            continue
        parts.append(indent(dedent_block(body.strip("\n") + "\n")))
        parts.append("\n")
    parts.append("}\n")
    for extra_def in tail_extra:
        parts.append("\n" + extra_def)
    # 类外兄弟类型（扩展方法类等）：必须留在命名空间层，不能塞进类里
    sib = case.get("siblings", "")
    if sib.strip():
        sib = re.sub(rf"\bCase{case['num']}\.(?!\d)", "", sib)
        # 兄弟区里的扩展类如果签名用了本类的嵌套类型（this Base b），那些类型也得跟着搬上来，
        # 否则扩展类到了命名空间层，Base 还锁在 CaseNNN 内部，外部看不见（CS0246）。
        sib_promoted = set()
        for _k, _n, cls_body in split_members(sib):
            if re.search(r"\bthis\s+[A-Z]", cls_body):
                sib_promoted.update(re.findall(r"\bthis\s+(?:ref\s+|in\s+|out\s+)?([A-Z]\w*)", cls_body))
        sib_promoted &= nested_names
        sib_promoted -= promoted_targets
        # 被搬上来的类型若互相引用，闭包扩展
        grew = True
        while grew:
            grew = False
            for kind, name, text in case["members"]:
                if kind == "nested" and name in sib_promoted:
                    for ref in re.findall(r"\b([A-Z][A-Za-z0-9_]*)\b", text):
                        if ref in nested_names and ref not in promoted_targets and ref not in sib_promoted:
                            sib_promoted.add(ref)
                            grew = True
        for kind, name, text in case["members"]:
            if kind == "nested" and name in sib_promoted:
                body = re.sub(r"^[ \t]*(public|internal|private|protected)\s+", "", text, flags=re.M)
                parts.append("\n" + namespace_ize(body.strip("\n")) + "\n")
        parts.append("\n" + sib.strip("\n") + "\n")
    return squeeze("".join(parts)) + "\n"


def convert(num):
    src = os.path.join(CASES, f"Case{num}.cs")
    case = parse_case(src)
    assert case["num"] == num, (num, case["num"])

    dst = os.path.join(SAMPLES, f"Case{num}")
    os.makedirs(dst, exist_ok=True)
    with open(os.path.join(dst, "Program.cs"), "w", encoding="utf-8") as f:
        f.write(PROGRAM_HEAD.format(num=num, title=case["title"]))
    with open(os.path.join(dst, "Algorithms.cs"), "w", encoding="utf-8") as f:
        f.write(build_algorithms(case))
    with open(os.path.join(dst, f"Case{num}.csproj"), "w", encoding="utf-8") as f:
        txt = CSPROJ.format(num=num, sep=os.sep)
        if case["core_files"]:
            extra = "".join(f'    <Compile Include="..{os.sep}_shared{os.sep}{os.path.basename(c)}" '
                            f'Link="Shared{os.sep}{os.path.basename(c)}" />\n'
                            for c in case["core_files"])
            txt = txt.replace("  </ItemGroup>",
                              extra + "  </ItemGroup>")
        f.write(txt)
    return case


if __name__ == "__main__":
    os.makedirs(SAMPLES, exist_ok=True)
    hp = os.path.join(SAMPLES, "_shared", "Helpers.cs")
    os.makedirs(os.path.dirname(hp), exist_ok=True)
    with open(hp, "w", encoding="utf-8") as f:
        f.write(HELPERS)

    nums = sys.argv[1:] or sorted(
        os.path.splitext(n)[0][4:] for n in os.listdir(CASES) if n.startswith("Case"))
    for n in nums:
        c = convert(n)
        print(f"converted {n} {c['title']}")
