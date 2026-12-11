using CSharpCases.WinForms.Drawing;

namespace CSharpCases.WinForms.Forms;

/// <summary>
/// 058 画矩形（原 tkinter 题）。
/// 窗体是薄壳：真正的绘制逻辑在 Shapes 里，可被单元测试做像素断言。
/// </summary>
public sealed class Case058Form : Form
{
    public Case058Form()
    {
        Text = "058 画矩形";
        ClientSize = new Size(520, 420);
        StartPosition = FormStartPosition.CenterScreen;
        DoubleBuffered = true;
        BackColor = Palette.Background;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Shapes.RectangleShape(e.Graphics, ClientSize);
        base.OnPaint(e);
    }
}
