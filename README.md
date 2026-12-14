# C# 版 200 题示例（对齐 Python100Cases）

[![CI](https://github.com/dengdasam/CSharpCases/actions/workflows/ci.yml/badge.svg)](https://github.com/dengdasam/CSharpCases/actions/workflows/ci.yml)

参考 [Python100Cases](https://github.com/dengdasam/Python100Cases) 重写的 C# 版本。
目标不是逐行直译，而是**用 C# 的方式重新讲一遍同样的知识点**，并补上 C# 特有的坑。

> 当前进度：**已完成 189 题**（001~200 编号区间内，实际覆盖 189 个可运行示例）。
> 每道题都是一个**能独立 `dotnet run` 起来的小项目**，跑起来就有真实输出。
> clone 后 `dotnet test` 一条命令即可全量验证（自动编译，见「测试覆盖」）。

> **只想看看效果、不想装 SDK？**
> 去 [Releases](https://github.com/dengdasam/CSharpCases/releases/latest) 下载 `CSharpCases.Viewer-win-x64.zip`，
> 解压双击就是**自包含单文件**的查看器，不需要预装 .NET 运行时。

## 环境要求

| 项目 | 要求 |
|:--|:--|
| 操作系统 | **仅 Windows**（含 6 道 WinForms 图形题，全仓统一 Windows 专属） |
| SDK | **.NET 10 SDK 或更高**（`global.json` 下限 10.0.100，`rollForward: latestMajor` 允许用 11/12 等新版本编译） |
| 目标框架 | `net10.0-windows` |

> **SDK 版本说明**：`global.json` 写的是 `10.0.100` + `latestMajor`，意思是最低要装了
> **.NET 10 SDK**，装了更新的（如 .NET 11）也照常工作、不会报错。目标框架固定为
> `net10.0-windows`，所以**产物始终是 .NET 10 程序**，跟用哪个 SDK 编译无关。

Linux / macOS 无法编译本项目：`TargetFramework=net10.0-windows` + `UseWindowsForms=true`
在非 Windows 上会直接报 `NETSDK1100`。这是有意取舍——见文末「设计决策」。

> 查看器本身可以下载自包含版本直接跑；但**运行示例**仍然需要本机有 .NET 10 SDK，
> 因为查看器是起 `dotnet run` 子进程来执行的（原因见「设计决策 4」）。

## 快速开始

### 方式一：图形界面（推荐）

双击仓库里的 **`run-viewer.cmd`**，或者：

```bash
dotnet run --project src/CSharpCases.Viewer
```

打开后左边是分类树，选中题目即可看代码，按 **F5** 或点「运行」就编译并跑，输出显示在下半屏。

```
run-viewer.cmd            打开查看器
run-viewer.cmd 188        直接定位到第 188 题
run-viewer.cmd 188 --run  定位并立即运行
```

改界面时可以用 `--dump-layout` 做回归检查（不开窗口，把各控件的实际尺寸写到
`bin/Release/net10.0-windows/layout.txt`）：

```bash
dotnet run --project src/CSharpCases.Viewer -- 188 --dump-layout
```

**为什么要这个开关**：UI 问题用截图判断很不可靠——截屏受 DPI 缩放和窗口遮挡影响，
看到的现象可能根本不存在（我调这个界面时就白折腾了两轮）。直接读 `Control.Size`
才是硬证据，而且换台机器、换个缩放比例都能复测。

查看器里能看到：语法高亮的 `Algorithms.cs`、`Program.cs` 入口、实时运行输出、退出码与耗时，
还有「在编辑器中打开」按钮跳去改代码。

### 方式二：命令行

```bash
# 跑任意一题
dotnet run --project Samples/Case001

# 换一题试试
dotnet run --project Samples/Case188   # 有理数与分数
dotnet run --project Samples/Case200   # 线程与异步

# 打开图形题窗体（056~059 / 063~065）
dotnet run --project src/CSharpCases.WinForms -- list
dotnet run --project src/CSharpCases.WinForms -- 056

# 跑测试（会自动先编译 189 个示例，首次约 3~5 分钟）
dotnet test
```

> **`dotnet test` 会自动编译示例**，不需要先手动 build。
> 这些示例项目刻意不放进解决方案（理由见「设计决策 2」），所以 `dotnet test`
> 本身不会顺带编译它们；测试用集合夹具在开始前统一并发编一遍，编过就跳过。
>
> 想先手动编、只想跑测试不想等，可以：
>
> ```bash
> python scripts/build_samples.py      # 4 路并发编译，约 2 分钟
> dotnet test                          # 此时构建步骤全部命中缓存，即刻开跑
> ```

> **cmd 用户注意**：切目录要用 `cd /d D:\...\CSharpCases`（`/d` 是 cmd 的参数，
> 后面必须跟 Windows 路径 `D:\`，不能写 `/d/workbuddy/...`）。

## 项目结构

```
CSharpCases/
├── CSharpCases.slnx
├── Directory.Build.props          # 统一 TargetFramework / Nullable / LangVersion
├── global.json                    # 锁定 SDK 版本
├── Samples/                       # ★ 189 个可独立运行的示例项目
│   ├── Case001/
│   │   ├── Program.cs             # 顶级语句入口：设 UTF-8，然后 Run()
│   │   ├── Algorithms.cs          # 算法 + 逐节讲解 + 实测输出
│   │   └── Case001.csproj         # OutputType=Exe
│   ├── Case002/ … Case200/
│   └── _shared/
│       ├── Helpers.cs             # Show / Write / ShowCaptured / WriteCaptured
│       └── TempWorkspace.cs       # 临时目录沙箱
├── src/
│   ├── CSharpCases/               # 176 题的原始集合 + 命令行分发器
│   │   ├── Program.cs             # list / all / check / 编号
│   │   ├── Cases/Case001.cs … CaseNNN.cs
│   │   └── Core/
│   │       ├── CaseContract.cs    # 题目「约定」：静态 Number/Title/Run
│   │       └── CaseRunner.cs      # 反射自动发现 + 分发
│   ├── CSharpCases.WinForms/      # 图形题（5 个窗体覆盖 6 个编号）
│   │   ├── Program.cs             # 顶级语句：-- list / -- 056
│   │   ├── Drawing/Shapes.cs      # 纯绘制逻辑，可被测试直接调用
│   │   └── Forms/Case056Form.cs …
│   └── CSharpCases.Viewer/        # ★ 图形界面查看器（双击 run-viewer.cmd 启动）
│       ├── Program.cs             # WinExe 入口，支持 [编号] [--run]
│       ├── MainForm.cs            # 左树 / 代码页 / 输出区 / 运行按钮
│       ├── CaseCatalog.cs         # 合并 Samples/ 目录与移植大纲的分类标题
│       ├── CaseRunner.cs          # 起子进程跑 dotnet run，流式回传输出
│       └── SyntaxHighlighter.cs   # 轻量 C# 词法着色
├── run-viewer.cmd                 # 双击启动查看器（纯 ASCII，cmd 编码安全）
├── scripts/                       # 生成与批量校验工具（Python）
│   ├── split_samples.py           # Cases/*.cs → Samples/CaseNNN/ 三件套
│   ├── build_samples.py           # 并发编译全部示例
│   └── run_samples.py             # 并发运行全部示例，输出落到 out/
└── tests/
    ├── CSharpCases.Tests/         # 410 个测试（含 189 题冒烟）
    └── CSharpCases.WinForms.Tests/
```

## 每道题长什么样

`Program.cs` 只做两件事——把控制台切成 UTF-8，然后把 `Run()` 跑一遍：

```csharp
// ── 188 有理数与分数 ─────────────
// 运行：dotnet run --project Samples/Case188
using System.Text;
using static Local.Helpers;
using static Local.Case188;

Console.OutputEncoding = Encoding.UTF8;
Run();
```

`Algorithms.cs` 里是「算法 + 逐节讲解 + 实测输出」，用 `Show()` 打印：

```csharp
public static void Run()
{
    Show("── 1. 创建：自动约分，符号归到分子 ──");
    var half = new Fraction(1, 2);
    // ...
}
```

`using static Local.Case188;` 把这些方法当成「本地函数」直接调用，
所以 `Algorithms.cs` 读起来就像一份可以按 F5 的讲义，而不是一个类库。

## 编号 → 文件 映射说明

编号区间是 001~200，实际落地 **189 个示例**，差额来自「合并题」：

| 编号 | 处理方式 |
|:--|:--|
| 042 | 含原题 043「作用域、类的方法与变量」 |
| 054 | 含原题 055「按位取反」 |
| 060 | 含原题 070「字符串长度II」 |
| 084 | 含原题 086「连接字符串II」 |
| 005 | 含原题 066「三数排序」（另设 Case066 讲比较交换法） |
| 059 | WinForms 窗体同时演示原题 065「画组合图形」 |
| 063 | WinForms 窗体同时演示原题 064「画椭圆、矩形」 |

## 设计决策

### 1. 为什么全仓 Windows 专属

原 Python 版的 056~059/063~065 是 tkinter 图形题。可选方案有两个：

- **字符画替代**（Bresenham 手写画线画圆）：保持跨平台，但丢掉「真 GUI」的教学价值
- **WinForms 真窗体**：保留图形绘制教学点，代价是全仓不能跨平台

选了后者。理由：这 6 道题的原始目的就是让学生看到「窗口里画出来的东西」，
用字符画替代等于换了一道题。Windows 在 C# 学习场景里占绝对多数，门槛可以接受。

### 2. 为什么每道题是独立 Exe，而不是一个大项目

原来的写法是「一个 `dotnet run -- 128` 跑所有题」。现在改成 189 个独立项目，原因有三：

- **能按 F5**：打开 `Samples/Case188` 就是一个完整程序，不需要记命令行参数
- **能只编译一题**：`dotnet build Samples/Case003` 只花一秒，不用等全仓
- **不互相污染**：每题的 `using`、命名空间、临时目录、静态计数都是独立的

代价是仓库体积和编译总时间变长——用 `scripts/build_samples.py` 四线程并发压到可接受。

### 3. 为什么用 `using static` 而不是局部函数

顶层语句里定义的局部函数**不能带 `public`**，而算法需要被测试调用。
反过来，如果全部塞进 `Program.cs`，一个文件会超过两千行。

折中方案是把算法放进 `Algorithms.cs` 的 `public static class CaseNNN`，
在 `Program.cs` 里 `using static Local.CaseNNN;` 导入。
这样调用点和局部函数毫无区别，但代码可以分文件、可被测试引用。

> 试过更"巧"的写法 `<Using Include="Local" Alias="Global" />`，会报 `CS0103`，已放弃。

### 4. 查看器为什么起子进程跑，而不是反射调用

189 个示例是独立 Exe，`Run()` 只是把内容打到控制台。查看器有两种跑法：

- **反射调 `Run()`**：进程内直接调，快，但会**绕过 `Program.cs` 里的
  `Console.OutputEncoding = Encoding.UTF8`**，中文输出变问号
- **起子进程 `dotnet run`**：慢 3~6 秒（首次还要编译），但输出和用户手跑完全一致

选了后者。理由：这个工具存在的意义就是「看到真实的运行结果」，
为了快几秒把中文搞成乱码，等于把主要功能弄坏了。子进程还有个好处：
某道题死循环或栈溢出，杀掉进程就行，查看器不受影响（所以「停止」按钮才有意义）。

输出是逐行异步到达的，回调在后台线程。如果每行都 `Invoke` 到 UI 线程，
200 行的题会卡顿；所以改成「每行入队 + 一个 60ms 的 Timer 批量刷进控件」。

### 5. 语法高亮为什么不用现成库

只有 2000 行以内的 C# 文件、只要五种颜色（注释/字符串/关键字/数字/类型名），
引一个 Roslyn 或 AvalonEdit 太重。手写一个正则扫描器 60 行搞定，零依赖。

代价是它不认识嵌套插值、预处理指令这些边界情况——但这是**阅读器**，
不是编辑器，够用。

### 6. 界面为什么不能写死像素尺寸

第一版把按钮写成 `Width=106 / Height=28`，在 100% 缩放下没问题，
到了 175%（DPI 168）就全塌了：字体被放大、宽度没变，文字被裁掉，
右侧那个按钮干脆被挤出可视区。

修法有三条约束：

1. **`AutoScaleMode = AutoScaleMode.Dpi`**，让 WinForms 统一处理缩放
2. **按钮一律 `AutoSize` + `Padding`**，宽度由文字决定，不猜
3. **不要手动乘缩放系数**——`AutoScaleMode` 已经在缩放了，
   再乘一遍就是双重缩放（我曾把搜索框压成一条线，就是这么来的）

`RowStyle` 的 `Absolute` 值可以直接写设计值（96dpi 下的数字），
WinForms 会自己换算；只有极少数场景才需要手动缩放。

### 7. 为什么图形逻辑放在 Shapes 而不是窗体里
```csharp
// Drawing/Shapes.cs —— 纯函数，只依赖 Graphics
public static void Circle(Graphics g, Size canvas) { … }

// Forms/Case056Form.cs —— 薄壳，一行转发
protected override void OnPaint(PaintEventArgs e) => Shapes.Circle(e.Graphics, ClientSize);
```

这样测试可以 `new Bitmap(400, 320)` → `Graphics.FromImage` → 调 `Shapes.Circle` → 逐像素断言，
**不需要真的开窗口**。窗体本身只做 `DrawToBitmap` 冒烟测试（不比对像素，字体和 DPI 会漂）。

### 8. 测试为什么不断言像素总数

抗锯齿算法与 GDI+ 版本会让「非白像素个数」在同一份代码上漂移。
所以 `ShapesTests` 用的是**结构性断言**：

- 画圆：四个极值点必有墨、四角必是背景色、圆内某点必是背景
- 画线：两端点命中、相邻点 8-连通（Bresenham 正确性）
- 画矩形：描边矩形内部为空、填充矩形内部有色

这类断言跨机器稳定，`-c Release` / Debug 都一样。

## 与 Python 版的差异

| 维度 | Python 版 | C# 版 |
|:--|:--|:--|
| 测试方式 | 输出文本快照 + 三层归一化（掩码/白名单/正则） | **直接断言具体值**（`Assert.Equal(1534, …)`），不用快照 |
| GUI 题 | tkinter 窗口 | WinForms 窗体 + 像素断言 |
| 平台 | 跨平台 | Windows 专属 |
| 金额 | float | `decimal`（并说明原因） |
| 随机/耗时类题 | 掩码处理输出 | 断言不变量（区间、去重后相等），不比具体值 |

## 测试覆盖

```
dotnet test
# CSharpCases.Tests:           410 passed
# CSharpCases.WinForms.Tests:   10 passed
```

**一条命令从零跑通**：clone 后直接 `dotnet test`，不用先 build。
测试会在开始前用集合夹具（`SamplesBuiltFixture`）把 189 个示例并发编译一遍
（4 路并发，约 2 分钟），编过就跳过。

这个设计解决了两个具体的坑：

- **示例不在解决方案里**，`dotnet test` 不会顺带编译它们，所以必须显式构建
- **并发构建与并发跑测试冲突**：如果让 189 个测试各自触发构建，多个 `dotnet build`
  会互抢 `obj/` 目录、读到半成品产物。所以全部 403 个依赖示例产物的测试
  都归属同一个 `[Collection]`，等夹具编完才开始跑

`CSharpCases.Tests` 分三层：

- **`SmokeTests`**：扫描 `Samples/` 下每个目录，起子进程跑一遍，验证
  「退出码 0、stderr 为空、stdout 非空」——顺便把「能不能 `dotnet run`」也测了
- **`CaseAssertions`**（001~100）：对确定性题目断言业务结果（如 `Case021_十天猴子共1534个桃`）
- **`CaseAssertions2`**（188~200）：.NET 基础库专题，走 `SampleRunner` 断言输出关键句

对于纯算法题，测试优先**直接调用算法方法**而不是比对打印文本，
这样改输出措辞不会让测试误红。

## 已知取舍

- **耗时类题的数字会变**：`Case077`、`Case084`、`Case189`、`Case194`、`Case200` 打印实测耗时，
  不同机器读数不同。这些题不做具体值断言，只断言结构性文案与不变量。
- **区域相关题**：`Case079`（字符串排序）会打印 `StringComparer.InvariantCulture` 的结果，
  在 ICU 数据不完整的系统上可能与预期不同，但不影响测试通过。
- **`Case191` 的历史时区数据依赖平台 tzdata**：Windows 的时区数据可能不包含中国 1986~1991
  的夏令时记录，所以那道题如实报告「以本机实测为准」，而不是硬写一个结论。

## 继续往下写

新增一道题：

```bash
# 1. 准备 src/CSharpCases/Cases/CaseNNN.cs（原始形态：Number / Title / Run 返回 string）
# 2. 转换成独立示例项目
python scripts/split_samples.py NNN
# 3. 编译并运行
python scripts/build_samples.py
python scripts/run_samples.py
```

或者直接手写三件套（`Program.cs` + `Algorithms.cs` + `CaseNNN.csproj`），
然后 `dotnet run --project Samples/CaseNNN` 验证一遍即可，测试会自动纳入体检。
