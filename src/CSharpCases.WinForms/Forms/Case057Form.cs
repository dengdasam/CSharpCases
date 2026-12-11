using CSharpCases.WinForms.Drawing;

namespace CSharpCases.WinForms.Forms;

/// <summary>
/// 057 画线（原 tkinter 题）。
/// 窗体是薄壳：真正的绘制逻辑在 Shapes 里，可被单元测试做像素断言。
/// </summary>
public sealed class Case057Form : Form
{
    public Case057Form()
    {
        Text = "057 画线";
        ClientSize = new Size(480, 380);
        StartPosition = FormStartPosition.CenterScreen;
        DoubleBuffered = true;
        BackColor = Palette.Background;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Shapes.Line(e.Graphics, ClientSize);
        base.OnPaint(e);
    }
}
