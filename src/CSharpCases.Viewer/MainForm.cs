using System.ComponentModel;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CSharpCases.Viewer;

/// <summary>
/// 主窗口：左树选题目，右边上下分代码和输出。
///
/// 布局全部手写（不用设计器），因为这里只有四个控件，手写比 .Designer.cs 更好读。
/// 控件树：
///   SplitContainer(纵向)
///   ├─ 左：Panel[搜索框 + TreeView]
///   └─ 右：SplitContainer(横向)
///        ├─ 上：Panel[标题栏 + TabControl(Program.cs / Algorithms.cs)]
///        └─ 下：Panel[输出工具条 + RichTextBox]
/// </summary>
public sealed class MainForm : Form
{
    /// <summary>仓库根（含 Samples/ 的那一层）。LoadCatalog 之后才有效。</summary>
    private static string Root => CaseCatalog.RepoRoot;

    /// <summary>
    /// 设计值直通。AutoScaleMode=Dpi 已经帮我们缩放，这里保持一个同名函数，
    /// 只是让「哪些数字是设计值」在代码里看得出来；真需要手动换算时改这一处即可。
    /// </summary>
    private static int S(int px) => px;

    private readonly TextBox _search = new();
    private readonly TreeView _tree = new();
    private readonly Label _titleLabel = new();
    private readonly Label _metaLabel = new();
    private readonly Button _runButton = new();
    private readonly Button _stopButton = new();
    private readonly Button _openButton = new();
    private readonly TabControl _tabs = new();
    private readonly RichTextBox _algorithms = new();
    private readonly RichTextBox _program = new();
    private readonly RichTextBox _output = new();
    private readonly Label _status = new();

    private CaseEntry? _current;
    private CancellationTokenSource? _running;

    public MainForm(string? startNumber = null, bool autoRun = false)
    {
        Text = "C# 版 200 题 · 示例查看器";
        StartPosition = FormStartPosition.CenterScreen;

        // Dpi 模式下 WinForms 按当前 DPI 自动缩放控件尺寸、字体和 RowStyle 的 Absolute 值，
        // 所以下面所有尺寸都写 96dpi 下的「设计值」，不要自己乘系数。
        AutoScaleMode = AutoScaleMode.Dpi;

        MinimumSize = new Size(900, 600);
        Size = new Size(1280, 820);
        Font = new Font("Microsoft YaHei UI", 9F);
        BackColor = Color.FromArgb(0xF7, 0xF9, 0xFA);

        BuildLayout();
        LoadCatalog();

        if (startNumber is not null)
        {
            Shown += async (_, _) =>
            {
                if (SelectByNumber(startNumber) && autoRun)
                    await RunCurrentAsync();
            };
        }
    }

    /// <summary>
    /// 自检：把关键控件的实际尺寸和文字倒进字符串。用 <c>--dump-layout</c> 触发。
    ///
    /// 为什么需要它：UI 问题（按钮被裁、搜索框压扁）用截图判断不可靠——
    /// 截屏受 DPI 和窗口遮挡影响，看到的不一定是真的。直接读控件的 Size
    /// 才是硬证据。这个模式也是改布局时的回归检查手段。
    /// </summary>
    public string DumpLayout()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"DPI缩放={DeviceDpi}  ClientSize={ClientSize.Width}x{ClientSize.Height}");
        sb.AppendLine();

        void Row(string name, Control c)
        {
            var text = c.Text.Replace("\r", " ").Replace("\n", " ");
            if (text.Length > 24) text = text[..24] + "…";
            sb.AppendLine($"{name,-12} Size={c.Width,4}x{c.Height,-4} " +
                          $"Visible={c.Visible} Text=\"{text}\"");
        }

        Row("搜索框", _search);
        Row("树", _tree);
        Row("运行按钮", _runButton);
        Row("停止按钮", _stopButton);
        Row("打开按钮", _openButton);
        Row("状态", _status);
        Row("代码区", _algorithms);
        Row("输出区", _output);

        return sb.ToString();
    }

    /// <summary>按编号选中题目（"188" / "0188" 都行）。</summary>
    public bool SelectByNumber(string number)
    {
        var key = number.TrimStart('0');
        if (key.Length == 0) key = "0";
        var wanted = key.PadLeft(3, '0');

        foreach (TreeNode group in _tree.Nodes)
        {
            foreach (TreeNode child in group.Nodes)
            {
                if (child.Tag is not CaseEntry e || e.Number != wanted) continue;
                _tree.SelectedNode = child;
                child.EnsureVisible();
                return true;
            }
        }
        return false;
    }

    /// <summary>供外部（命令行 --run）触发一次运行。</summary>
    public Task RunSelectedAsync() => RunCurrentAsync();

    // ── 布局 ──────────────────────────────────────────────────
    private void BuildLayout()
    {
        // 左侧：搜索 + 树。搜索框单独放一个定高容器，不参与表格的行高计算——
        // 175% DPI 下 TableLayoutPanel 的 Absolute 行高会被二次缩放，把 TextBox 压成一条线。
        var searchHost = new Panel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            Padding = new Padding(0),
        };

        var leftPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(S(10), S(10), S(8), S(10)),
            BackColor = Color.FromArgb(0xF7, 0xF9, 0xFA),
            Margin = new Padding(0),
        };
        leftPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        // 搜索框这一行用 AutoSize：让 searchHost 和 TextBox 自己决定高度，
        // 写死 Absolute 在高 DPI 下会被字体撑破或者压扁。
        leftPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        leftPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, S(8)));
        leftPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        _search.Dock = DockStyle.Top;
        _search.PlaceholderText = "搜索编号 / 标题 / 分类…";
        _search.Margin = new Padding(0);
        _search.TextChanged += (_, _) => FilterTree();
        searchHost.AutoSize = true;
        searchHost.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        searchHost.Dock = DockStyle.Fill;
        searchHost.MinimumSize = new Size(0, S(26));
        searchHost.Controls.Add(_search);

        _tree.Dock = DockStyle.Fill;
        _tree.BorderStyle = BorderStyle.FixedSingle;
        _tree.HideSelection = false;
        _tree.FullRowSelect = true;
        _tree.ShowLines = false;
        _tree.ItemHeight = S(22);
        _tree.BackColor = Color.White;
        _tree.Margin = new Padding(0);
        _tree.AfterSelect += (_, e) => OnTreeSelect(e.Node);

        leftPanel.Controls.Add(searchHost, 0, 0);
        leftPanel.Controls.Add(_tree, 0, 2);

        // 右侧上方：标题条 + 代码页
        // 用 TableLayoutPanel 分两行（标题条定高 66、代码页占满），
        // 比两个 Dock 控件叠加更可靠——Dock 的叠放顺序很容易把标题压住。
        var rightTop = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Margin = new Padding(0),
            Padding = new Padding(0),
        };
        rightTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        rightTop.RowStyles.Add(new RowStyle(SizeType.Absolute, S(76)));
        rightTop.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var header = new Panel { Dock = DockStyle.Fill, Padding = new Padding(S(12), S(8), S(12), S(8)) };
        header.Paint += (_, e) => e.Graphics.DrawLine(
            Pens.Gainsboro, 0, header.Height - 1, header.Width, header.Height - 1);

        // 用 TableLayoutPanel 再分两行放标题和副标题，避免 Dock=Top 的高度累加算错
        var headText = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Margin = new Padding(0),
        };
        headText.RowStyles.Add(new RowStyle(SizeType.Absolute, S(32)));
        headText.RowStyles.Add(new RowStyle(SizeType.Absolute, S(24)));

        _titleLabel.Dock = DockStyle.Fill;
        _titleLabel.AutoSize = false;
        _titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        _titleLabel.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
        _titleLabel.ForeColor = Color.FromArgb(0x22, 0x27, 0x2B);
        _titleLabel.Text = "从左侧选一道题";
        _titleLabel.Margin = new Padding(0);

        _metaLabel.Dock = DockStyle.Fill;
        _metaLabel.AutoSize = false;
        _metaLabel.TextAlign = ContentAlignment.MiddleLeft;
        _metaLabel.ForeColor = Color.FromArgb(0x6A, 0x73, 0x7D);
        _metaLabel.Text = "";
        _metaLabel.Margin = new Padding(0);

        headText.Controls.Add(_titleLabel, 0, 0);
        headText.Controls.Add(_metaLabel, 0, 1);
        header.Controls.Add(headText);

        rightTop.Controls.Add(header, 0, 0);

        _tabs.Dock = DockStyle.Fill;
        _tabs.Margin = new Padding(0);
        ConfigureCodeBox(_algorithms);
        ConfigureCodeBox(_program);

        var page1 = new TabPage("Algorithms.cs（讲解 + 算法）") { BackColor = Color.White, Padding = new Padding(2) };
        page1.Controls.Add(_algorithms);
        var page2 = new TabPage("Program.cs（入口）") { BackColor = Color.White, Padding = new Padding(2) };
        page2.Controls.Add(_program);
        _tabs.TabPages.Add(page1);
        _tabs.TabPages.Add(page2);
        rightTop.Controls.Add(_tabs, 0, 1);

        // 右侧下方：输出
        var rightBottom = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Margin = new Padding(0),
            Padding = new Padding(0),
        };
        rightBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        // 工具条行用 AutoSize：按钮高度是 AutoSize 算出来的，行高必须跟着长，
        // 否则 175% DPI 下按钮会被行高截断（这正是按钮只露一条边的原因）
        rightBottom.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rightBottom.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var toolbar = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(0xF2, 0xF5, 0xF7) };
        toolbar.Paint += (_, e) => e.Graphics.DrawLine(
            Pens.Gainsboro, 0, toolbar.Height - 1, toolbar.Width, toolbar.Height - 1);

        // 按钮一律 AutoSize + Padding 撑开，让「文字多宽按钮就多宽」自己算。
        // 之前写死 Width=106/76/140，在 175% DPI 下字体放大而宽度没变，文字全被裁掉。
        void StyleButton(Button b, bool primary)
        {
            b.AutoSize = true;
            b.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            b.Padding = new Padding(S(14), S(4), S(14), S(4));
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = primary ? 0 : 1;
            b.FlatAppearance.BorderColor = Color.FromArgb(0xC8, 0xD2, 0xDA);
            b.Cursor = Cursors.Hand;
            b.Margin = new Padding(0, 0, S(8), 0);
            b.UseVisualStyleBackColor = false;
        }

        _runButton.Text = "▶  运行 (F5)";
        _runButton.Enabled = false;
        _runButton.BackColor = Color.FromArgb(0x3B, 0x5A, 0x6A);
        _runButton.ForeColor = Color.White;
        StyleButton(_runButton, primary: true);
        _runButton.Click += async (_, _) => await RunCurrentAsync();

        _stopButton.Text = "■  停止";
        _stopButton.Enabled = false;
        _stopButton.BackColor = Color.FromArgb(0xEC, 0xF0, 0xF3);
        _stopButton.ForeColor = Color.FromArgb(0x33, 0x3B, 0x42);
        StyleButton(_stopButton, primary: false);
        _stopButton.Click += (_, _) => _running?.Cancel();

        _openButton.Text = "在编辑器中打开  →";
        _openButton.Enabled = false;
        _openButton.BackColor = Color.FromArgb(0xEC, 0xF0, 0xF3);
        _openButton.ForeColor = Color.FromArgb(0x33, 0x3B, 0x42);
        StyleButton(_openButton, primary: false);
        _openButton.Margin = new Padding(0);
        _openButton.Anchor = AnchorStyles.Right;
        _openButton.Click += (_, _) => OpenInEditor();

        _status.Dock = DockStyle.Fill;
        _status.AutoSize = false;
        _status.TextAlign = ContentAlignment.MiddleLeft;
        _status.ForeColor = Color.FromArgb(0x6A, 0x73, 0x7D);
        _status.Margin = new Padding(0);
        _status.Text = "";

        // 三列：按钮组（AutoSize）/ 状态文字（吃掉剩余）/ 右侧按钮（AutoSize）。
        // 注意 bar 自己**不能** AutoSize：Dock=Fill 加 AutoSize 会按内容撑开、
        // 超出父容器直接被裁掉，右侧那个「在编辑器中打开」就是这么消失的。
        var bar = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            Margin = new Padding(0),
            Padding = new Padding(S(12), S(6), S(12), S(6)),
            AutoSize = false,
        };
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        bar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var btnGroup = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(0),
            WrapContents = false,
            Anchor = AnchorStyles.Left | AnchorStyles.Top,
        };
        btnGroup.Controls.Add(_runButton);
        btnGroup.Controls.Add(_stopButton);

        bar.Controls.Add(btnGroup, 0, 0);
        bar.Controls.Add(_status, 1, 0);
        bar.Controls.Add(_openButton, 2, 0);
        toolbar.Controls.Add(bar);

        _output.Dock = DockStyle.Fill;
        _output.ReadOnly = true;
        _output.BorderStyle = BorderStyle.None;
        _output.BackColor = Color.FromArgb(0x1E, 0x25, 0x28);
        _output.ForeColor = Color.FromArgb(0xE6, 0xED, 0xF3);
        _output.Font = new Font("Consolas", 10F);
        _output.WordWrap = false;
        _output.DetectUrls = false;
        _output.ScrollBars = RichTextBoxScrollBars.Both;
        _output.Text = "选一道题，然后按「运行」或 F5。\r\n首次运行要先编译，约 3~6 秒；之后再跑就快了。";

        rightBottom.Controls.Add(toolbar, 0, 0);
        rightBottom.Controls.Add(_output, 0, 1);

        // 右侧上下分割
        var rightSplit = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Horizontal,
            SplitterWidth = S(6),
            BackColor = Color.FromArgb(0xE2, 0xE7, 0xEB),
        };
        rightSplit.Panel1.Controls.Add(rightTop);
        rightSplit.Panel2.Controls.Add(rightBottom);

        // 整体左右分割
        var mainSplit = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Vertical,
            SplitterWidth = S(6),
            BackColor = Color.FromArgb(0xE2, 0xE7, 0xEB),
        };
        mainSplit.Panel1.Controls.Add(leftPanel);
        mainSplit.Panel2.Controls.Add(rightSplit);
        mainSplit.Panel1MinSize = 220;

        Controls.Add(mainSplit);

        // 分割条位置等窗口显示后按比例设：写死像素在 175% DPI 下会挤掉左侧搜索框
        Shown += (_, _) =>
        {
            mainSplit.SplitterDistance = Math.Max(S(240), (int)(mainSplit.Width * 0.22));
            rightSplit.SplitterDistance = (int)(rightSplit.Height * 0.50);
            _search.Focus();
        };

        KeyPreview = true;
        KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.F5 && _runButton.Enabled) { await RunCurrentAsync(); e.Handled = true; }
        };
    }

    private static void ConfigureCodeBox(RichTextBox box)
    {
        box.Dock = DockStyle.Fill;
        box.ReadOnly = true;
        box.BorderStyle = BorderStyle.None;
        box.BackColor = Color.White;
        box.ForeColor = Color.FromArgb(0x22, 0x27, 0x2B);
        box.Font = new Font("Consolas", 10.5F);
        box.WordWrap = false;
        box.DetectUrls = false;
        box.ScrollBars = RichTextBoxScrollBars.Both;
        box.HideSelection = false;
    }

    // ── 数据 ──────────────────────────────────────────────────
    private void LoadCatalog()
    {
        var groups = CaseCatalog.Load();
        _tree.BeginUpdate();
        _tree.Nodes.Clear();
        foreach (var (category, items) in groups)
        {
            var node = new TreeNode($"{category}  ({items.Count})")
            {
                Tag = null,
                NodeFont = new Font(Font, FontStyle.Bold),
            };
            foreach (var item in items)
            {
                node.Nodes.Add(new TreeNode($"{item.Number}  {item.Title}") { Tag = item });
            }
            _tree.Nodes.Add(node);
        }
        _tree.ExpandAll();
        _tree.EndUpdate();

        var total = groups.Sum(g => g.Items.Count);
        Text = $"C# 版 200 题 · 示例查看器  —  {total} 个可运行示例";
    }

    private void FilterTree()
    {
        var keyword = _search.Text;
        _tree.BeginUpdate();
        foreach (TreeNode group in _tree.Nodes)
        {
            var visible = 0;
            foreach (TreeNode child in group.Nodes)
            {
                var hit = child.Tag is CaseEntry e && e.Matches(keyword);
                child.ForeColor = hit ? Color.FromArgb(0x22, 0x27, 0x2B) : Color.FromArgb(0xB0, 0xB8, 0xBF);
                if (hit) visible++;
            }
            // 分组本身命中关键词（如「算法」）就整组亮起来
            var groupHit = group.Text.Contains(keyword, StringComparison.OrdinalIgnoreCase);
            if (groupHit && !string.IsNullOrWhiteSpace(keyword))
            {
                foreach (TreeNode child in group.Nodes) child.ForeColor = Color.FromArgb(0x22, 0x27, 0x2B);
                visible = group.Nodes.Count;
            }
            group.Expand();
        }
        _tree.EndUpdate();
    }

    private void OnTreeSelect(TreeNode? node)
    {
        if (node?.Tag is not CaseEntry entry) return;
        _current = entry;

        _titleLabel.Text = $"{entry.Number}  {entry.Title}";
        _metaLabel.Text = $"{entry.Category}    ·    {Path.GetRelativePath(Root, entry.Folder)}";

        LoadCode(_algorithms, entry.CodePath);
        LoadCode(_program, entry.ProgramPath);

        _runButton.Enabled = true;
        _openButton.Enabled = true;
        _status.Text = "点「运行」看输出（F5）";
        _output.Text = "";

        Text = $"{entry.Number} {entry.Title}  —  C# 版 200 题 · 示例查看器";
    }

    private void LoadCode(RichTextBox box, string path)
    {
        if (!File.Exists(path))
        {
            box.Text = $"(找不到文件：{path})";
            return;
        }

        var code = File.ReadAllText(path, Encoding.UTF8);
        code = code.Replace("\r\n", "\n").Replace("\n", "\r\n");   // RichTextBox 认 \r\n
        SyntaxHighlighter.Apply(box, code);
        box.Select(0, 0);
        box.ScrollToCaret();
    }

    // ── 运行 ──────────────────────────────────────────────────
    private async Task RunCurrentAsync()
    {
        if (_current is null || _running is not null) return;

        var entry = _current;
        _running = new CancellationTokenSource();

        _runButton.Enabled = false;
        _stopButton.Enabled = true;
        _status.ForeColor = Color.FromArgb(0x6A, 0x73, 0x7D);
        _status.Text = "编译并运行中…";
        _output.Text = "";
        _output.SelectionColor = _output.ForeColor;

        var started = DateTime.Now;
        var pending = new Queue<string>();

        // 输出是逐行回调的，但回调在后台线程；用 Invoke 塞到 UI 线程会拖慢每一行。
        // 折中：每行只入队，再靠一个 60ms 的 Timer 批量刷进 RichTextBox。
        void OnLine(string line)
        {
            lock (pending) pending.Enqueue(line);
        }

        using var timer = new System.Windows.Forms.Timer { Interval = 60 };
        timer.Tick += (_, _) =>
        {
            string[] batch;
            lock (pending)
            {
                if (pending.Count == 0) return;
                batch = pending.ToArray();
                pending.Clear();
            }
            AppendOutput(string.Join("\r\n", batch) + "\r\n");
        };
        timer.Start();

        RunResult result;
        try
        {
            result = await CaseRunner.RunAsync(entry, OnLine, _running.Token);
        }
        catch (Exception ex)
        {
            timer.Stop();
            _running.Dispose();
            _running = null;
            _runButton.Enabled = true;
            _stopButton.Enabled = false;
            _status.ForeColor = Color.Firebrick;
            _status.Text = "启动失败";
            AppendOutput($"[查看器] 启动 dotnet 失败：{ex.Message}\r\n");
            return;
        }

        timer.Stop();

        // 把 timer 还没来得及刷的尾巴补上
        lock (pending)
        {
            if (pending.Count > 0)
                AppendOutput(string.Join("\r\n", pending.ToArray()) + "\r\n");
            pending.Clear();
        }

        _running.Dispose();
        _running = null;
        _runButton.Enabled = true;
        _stopButton.Enabled = false;

        var ms = (int)result.Elapsed.TotalMilliseconds;
        if (result.TimedOut)
        {
            _status.ForeColor = Color.DarkOrange;
            _status.Text = $"超时（{ms} ms），已终止";
            AppendOutput($"\r\n── 超过 2 分钟未结束，已强制终止 ──\r\n");
        }
        else if (result.Ok)
        {
            _status.ForeColor = Color.FromArgb(0x1F, 0x7A, 0x4D);
            _status.Text = $"完成 · 退出码 0 · 耗时 {ms} ms";
            AppendOutput($"\r\n── 完成，耗时 {ms} ms ──\r\n");
        }
        else
        {
            _status.ForeColor = Color.Firebrick;
            _status.Text = $"失败 · 退出码 {result.ExitCode} · 耗时 {ms} ms";
            AppendOutput($"\r\n── 失败，退出码 {result.ExitCode} ──\r\n");
        }

        // 跑完滚回顶部：结果是给人从头读的，不是盯着尾巴猜
        _output.SelectionStart = 0;
        _output.ScrollToCaret();
    }

    private void AppendOutput(string text)
    {
        _output.AppendText(text);
        _output.SelectionStart = _output.TextLength;
        _output.ScrollToCaret();
    }

    private void OpenInEditor()
    {
        if (_current is null || !File.Exists(_current.CodePath)) return;
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = _current.CodePath,
                UseShellExecute = true,
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"打不开文件：{ex.Message}", "提示",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
