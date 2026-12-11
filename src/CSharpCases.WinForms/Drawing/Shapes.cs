using System.Drawing.Drawing2D;

namespace CSharpCases.WinForms.Drawing;

/// <summary>
/// 所有图形题的实际绘制逻辑。
/// 设计要点：每个方法签名统一 `(Graphics g, Size canvas)`，不依赖窗体，
/// 因此可以直接用 <c>Bitmap + Graphics.FromImage</c> 在单元测试里做像素断言。
/// 窗体只负责调这些方法，是薄壳。
/// </summary>
public static class Shapes
{
    /// <summary>056 画圈：正圆，用 DrawEllipse 的外接矩形表达圆心与半径。</summary>
    public static void Circle(Graphics g, Size canvas)
    {
        Prepare(g, canvas);
        var r = (int)(Math.Min(canvas.Width, canvas.Height) * 0.35);
        var cx = canvas.Width / 2;
        var cy = canvas.Height / 2;

        using var pen = new Pen(Palette.Primary, 3f);
        g.DrawEllipse(pen, cx - r, cy - r, r * 2, r * 2);

        // 半径示意线，让「圆心 + 半径」这个知识点在画面里可见
        using var guide = new Pen(Palette.Guide, 1f) { DashStyle = DashStyle.Dot };
        g.DrawLine(guide, cx, cy, cx + r, cy);
    }

    /// <summary>057 画线：DrawLine 版 + 手写 Bresenham 版对照。</summary>
    public static void Line(Graphics g, Size canvas)
    {
        Prepare(g, canvas);

        var from = new Point(30, canvas.Height - 40);
        var to = new Point(canvas.Width - 30, 40);

        using var pen = new Pen(Palette.Primary, 3f);
        g.DrawLine(pen, from, to);

        // 用 Bresenham 在右侧再画一条对照线（红点连线，看得出逐像素阶梯）
        using var dotBrush = new SolidBrush(Palette.Secondary);
        var offset = new Point(canvas.Width - 30, canvas.Height - 40);
        var target = new Point(30, 40);
        foreach (var p in Bresenham(target, offset))
            g.FillRectangle(dotBrush, p.X, p.Y, 2, 2);

        using var caption = new Font("Consolas", 9f);
        using var textBrush = new SolidBrush(Palette.Guide);
        g.DrawString("DrawLine（上）  vs  Bresenham 手写（下）", caption, textBrush, 10, 10);
    }

    /// <summary>058 画矩形：描边 vs 填充 vs 虚线边框。</summary>
    public static void RectangleShape(Graphics g, Size canvas)
    {
        Prepare(g, canvas);

        var w = canvas.Width;
        var h = canvas.Height;
        var box = new Rectangle(w / 8, h / 8, w / 3, h / 3);

        using var pen = new Pen(Palette.Primary, 3f);
        g.DrawRectangle(pen, box);

        var filled = new Rectangle(w / 8 * 5, h / 8, w / 3, h / 3);
        using var brush = new SolidBrush(Palette.Fill);
        g.FillRectangle(brush, filled);

        var dashed = new Rectangle(w / 8, h / 8 * 5, w / 3, h / 3);
        using var dashPen = new Pen(Palette.Secondary, 2f) { DashStyle = DashStyle.Dash };
        g.DrawRectangle(dashPen, dashed);

        const string label = "DrawRectangle   FillRectangle   DashStyle";
        using var font = new Font("Consolas", 9f);
        using var textBrush = new SolidBrush(Palette.Guide);
        g.DrawString(label, font, textBrush, 10, h - 24);
    }

    /// <summary>059 / 065 画图（丑）+ 组合图形：多个图元叠出一个"丑图"。</summary>
    public static void UglyCombo(Graphics g, Size canvas)
    {
        Prepare(g, canvas);

        var w = canvas.Width;
        var h = canvas.Height;

        // 底盘：椭圆
        using (var fill = new SolidBrush(Palette.Fill))
            g.FillEllipse(fill, w / 6, h / 3, w * 2 / 3, h / 3);

        // 边框：矩形
        using (var pen = new Pen(Palette.Primary, 3f))
            g.DrawRectangle(pen, w / 6, h / 3, w * 2 / 3, h / 3);

        // 三角：多边形
        using (var pen = new Pen(Palette.Secondary, 3f))
        {
            Point[] triangle =
            [
                new(w / 2, h / 8),
                new(w / 3, h / 2),
                new(w * 2 / 3, h / 2),
            ];
            g.DrawPolygon(pen, triangle);
        }

        // 弧线：一段圆弧（画布极小时宽高会退化为 0，GDI+ 会抛 ArgumentException，需守卫）
        var arcW = w / 2;
        var arcH = h / 4;
        if (arcW > 0 && arcH > 0)
        {
            using var arcPen = new Pen(Palette.Accent, 3f);
            g.DrawArc(arcPen, w / 4, (int)(h * 0.55), arcW, arcH, 200, 140);
        }

        // 散点：模拟"丑"里的随性
        using (var dot = new SolidBrush(Palette.Accent))
        {
            g.FillEllipse(dot, w / 5, h / 4, 8, 8);
            g.FillEllipse(dot, w * 3 / 4, h / 2, 8, 8);
            g.FillEllipse(dot, w / 2, h * 3 / 4, 8, 8);
        }

        using var font = new Font("Consolas", 9f);
        using var textBrush = new SolidBrush(Palette.Guide);
        g.DrawString("059 组合图形：椭圆填充 + 矩形描边 + 多边形 + 圆弧 + 散点", font, textBrush, 10, 10);
    }

    /// <summary>063 / 064 画椭圆 + 矩形组合。</summary>
    public static void Ellipse(Graphics g, Size canvas)
    {
        Prepare(g, canvas);

        var w = canvas.Width;
        var h = canvas.Height;

        // 宽椭圆
        using (var pen = new Pen(Palette.Primary, 3f))
            g.DrawEllipse(pen, w / 8, h / 6, w * 3 / 4, h / 4);

        // 高椭圆（非正圆，用不同宽高比）
        using (var pen = new Pen(Palette.Secondary, 3f))
            g.DrawEllipse(pen, (int)(w * 0.35), (int)(h * 0.45), w / 4, h / 3);

        // 与椭圆同外接矩形的方框，直观显示"椭圆内切于它的外接矩形"
        using (var pen = new Pen(Palette.Guide, 1f) { DashStyle = DashStyle.Dash })
            g.DrawRectangle(pen, w / 8, h / 6, w * 3 / 4, h / 4);

        using var font = new Font("Consolas", 9f);
        using var textBrush = new SolidBrush(Palette.Guide);
        g.DrawString("063 椭圆：虚线是外接矩形（DrawEllipse 与该矩形内切）", font, textBrush, 10, 10);
        g.DrawString("064：椭圆 + 矩形的组合演示", font, textBrush, 10, h - 24);
    }

    /// <summary>统一初始化画布：清底色 + 抗锯齿。</summary>
    private static void Prepare(Graphics g, Size canvas)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Palette.Background);
        _ = canvas;
    }

    /// <summary>Bresenham 整数直线算法：只做加减与比较，无浮点，GPU 之前的标准画线法。</summary>
    public static IEnumerable<Point> Bresenham(Point from, Point to)
    {
        int x = from.X, y = from.Y;
        var dx = Math.Abs(to.X - from.X);
        var dy = Math.Abs(to.Y - from.Y);
        var sx = from.X < to.X ? 1 : -1;
        var sy = from.Y < to.Y ? 1 : -1;
        var err = dx - dy;

        while (true)
        {
            yield return new Point(x, y);
            if (x == to.X && y == to.Y) break;
            var e2 = 2 * err;
            if (e2 > -dy) { err -= dy; x += sx; }
            if (e2 < dx) { err += dx; y += sy; }
        }
    }
}

/// <summary>统一配色，避免每个图形各写一遍颜色。</summary>
public static class Palette
{
    public static readonly Color Background = Color.FromArgb(0xF7, 0xF9, 0xFA);
    public static readonly Color Primary = Color.FromArgb(0x3B, 0x5A, 0x6A);
    public static readonly Color Secondary = Color.FromArgb(0xC0, 0x6A, 0x4A);
    public static readonly Color Accent = Color.FromArgb(0x5B, 0x8B, 0x6A);
    public static readonly Color Guide = Color.FromArgb(0x8A, 0x94, 0x9C);
    public static readonly Color Fill = Color.FromArgb(0xD8, 0xE2, 0xE8);
}
