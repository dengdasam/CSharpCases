using CSharpCases.WinForms.Drawing;

namespace CSharpCases.WinForms.Forms;

/// <summary>
/// 059 画图（丑）+065 组合图形（原 tkinter 题）。
/// 窗体是薄壳：真正的绘制逻辑在 Shapes 里，可被单元测试做像素断言。
/// </summary>
public sealed class Case059Form : Form
{
    public Case059Form()
    {
        Text = "059 画图（丑）+065 组合图形";
        ClientSize = new Size(520, 420);
        StartPosition = FormStartPosition.CenterScreen;
        DoubleBuffered = true;
        BackColor = Palette.Background;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Shapes.UglyCombo(e.Graphics, ClientSize);
        base.OnPaint(e);
    }
}
