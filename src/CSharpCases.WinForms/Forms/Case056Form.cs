using CSharpCases.WinForms.Drawing;

namespace CSharpCases.WinForms.Forms;

/// <summary>
/// 056 画圈（原 tkinter 题）。
/// 窗体只做三件事：设尺寸、开双缓冲、在 OnPaint 里转发给 Shapes。
/// </summary>
public sealed class Case056Form : Form
{
    public Case056Form()
    {
        Text = "056 画圈";
        ClientSize = new Size(480, 380);
        StartPosition = FormStartPosition.CenterScreen;
        DoubleBuffered = true;
        BackColor = Palette.Background;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Shapes.Circle(e.Graphics, ClientSize);
        base.OnPaint(e);
    }
}
