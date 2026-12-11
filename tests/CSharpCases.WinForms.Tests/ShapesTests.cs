using System.Drawing;
using CSharpCases.WinForms.Drawing;
using Xunit;

namespace CSharpCases.WinForms.Tests;

/// <summary>
/// 图形题的几何断言：离屏画到 Bitmap 上，检查「关键位置该有/不该有像素」。
/// 不做整图逐像素比对 —— 抗锯齿与 GDI+ 版本会让像素数漂移，
/// 但「圆的四个极值点上有描边色、四角是背景色」这类结构断言跨机器稳定。
/// </summary>
public sealed class ShapesTests
{
    private const int W = 400;
    private const int H = 320;

    /// <summary>把某个绘制函数画进 Bitmap，返回位图（用完要 Dispose）。</summary>
    private static Bitmap Render(Action<Graphics, Size> draw, int w = W, int h = H)
    {
        var bmp = new Bitmap(w, h);
        using var g = Graphics.FromImage(bmp);
        draw(g, new Size(w, h));
        return bmp;
    }

    private static bool IsBackground(Color c) => c.ToArgb() == Palette.Background.ToArgb();

    private static bool IsInk(Color c) => !IsBackground(c);

    /// <summary>以 (x,y) 为中心、半径 tol 的方形区域内是否存在墨色像素。</summary>
    private static bool HasInkNear(Bitmap bmp, int x, int y, int tol = 4)
    {
        for (var dy = -tol; dy <= tol; dy++)
        for (var dx = -tol; dx <= tol; dx++)
        {
            var px = x + dx;
            var py = y + dy;
            if (px < 0 || py < 0 || px >= bmp.Width || py >= bmp.Height) continue;
            if (IsInk(bmp.GetPixel(px, py))) return true;
        }
        return false;
    }

    private static int CountInk(Bitmap bmp)
    {
        var count = 0;
        for (var y = 0; y < bmp.Height; y++)
        for (var x = 0; x < bmp.Width; x++)
            if (IsInk(bmp.GetPixel(x, y))) count++;
        return count;
    }

    [Fact]
    public void 画圈_四个极值点有描边_四角是背景()
    {
        using var bmp = Render(Shapes.Circle);
        var r = (int)(Math.Min(W, H) * 0.35);
        var cx = W / 2;
        var cy = H / 2;

        // 圆上四个极值点必须有墨
        Assert.True(HasInkNear(bmp, cx - r, cy), "左侧极值点缺描边");
        Assert.True(HasInkNear(bmp, cx + r, cy), "右侧极值点缺描边");
        Assert.True(HasInkNear(bmp, cx, cy - r), "上侧极值点缺描边");
        Assert.True(HasInkNear(bmp, cx, cy + r), "下侧极值点缺描边");

        // 四角应为背景（说明只画了一个圆，没铺满）
        Assert.True(IsBackground(bmp.GetPixel(2, 2)), "左上角不应有内容");
        Assert.True(IsBackground(bmp.GetPixel(bmp.Width - 3, bmp.Height - 3)), "右下角不应有内容");

        Assert.True(CountInk(bmp) > 500, "描边像素太少，可能没画出来");
    }

    [Fact]
    public void 画圈_圆心附近不应有圆形描边()
    {
        using var bmp = Render(Shapes.Circle);
        // 圆心处只应有虚线示意，允许中心一个小范围内有墨，但半径一半处必须空
        var cy = H / 2;
        var cx = W / 2;
        var r = (int)(Math.Min(W, H) * 0.35);
        var probeX = cx + r / 2;
        Assert.True(IsBackground(bmp.GetPixel(probeX, cy - r / 2)), "圆内部不应有描边");
    }

    [Fact]
    public void 画线_两端点有墨_一条对角线方向()
    {
        using var bmp = Render(Shapes.Line);
        Assert.True(HasInkNear(bmp, 30, H - 40), "起点缺墨");
        Assert.True(HasInkNear(bmp, W - 30, 40), "终点缺墨");
        Assert.True(CountInk(bmp) > 300, "线条像素太少");
    }

    [Fact]
    public void Bresenham_端点正确_连续无跳跃()
    {
        var points = Shapes.Bresenham(new Point(0, 0), new Point(10, 5)).ToList();
        Assert.Equal(new Point(0, 0), points[0]);
        Assert.Equal(new Point(10, 5), points[^1]);

        // 8-连通：相邻两点的 x/y 差都不超过 1
        for (var i = 1; i < points.Count; i++)
        {
            Assert.True(Math.Abs(points[i].X - points[i - 1].X) <= 1, "x 跳跃过大");
            Assert.True(Math.Abs(points[i].Y - points[i - 1].Y) <= 1, "y 跳跃过大");
        }
    }

    [Fact]
    public void Bresenham_水平垂直线点数正确()
    {
        Assert.Equal(11, Shapes.Bresenham(new Point(0, 0), new Point(10, 0)).Count());
        Assert.Equal(11, Shapes.Bresenham(new Point(0, 0), new Point(0, 10)).Count());
        // 反向也应等长
        Assert.Equal(11, Shapes.Bresenham(new Point(10, 0), new Point(0, 0)).Count());
    }

    [Fact]
    public void 画矩形_三个矩形都有内容()
    {
        using var bmp = Render(Shapes.RectangleShape);
        var w = W;
        var h = H;

        // 左上描边矩形边框有墨、内部是背景
        Assert.True(HasInkNear(bmp, w / 8, h / 8), "描边矩形左上角缺墨");
        Assert.True(IsBackground(bmp.GetPixel(w / 8 + w / 6, h / 8 + h / 6)), "描边矩形内部应为空");

        // 右上填充矩形中心应有填充色
        Assert.True(IsInk(bmp.GetPixel(w * 5 / 8 + w / 6, h / 8 + h / 6)), "填充矩形内部应有色");
    }

    [Fact]
    public void 画组合图形_多个图元各自有墨()
    {
        using var bmp = Render(Shapes.UglyCombo);

        // 顶部三角尖、中部椭圆、底部散点
        Assert.True(HasInkNear(bmp, W / 2, H / 8, 20), "三角形尖部缺墨");
        Assert.True(HasInkNear(bmp, W / 3, H / 3 + H / 6, 6), "椭圆左边界缺墨");
        Assert.True(HasInkNear(bmp, W / 2, H * 3 / 4, 8), "底部散点缺墨");

        Assert.True(CountInk(bmp) > 2000, "组合图形内容太少");
    }

    [Fact]
    public void 画椭圆_两个椭圆都可识别()
    {
        using var bmp = Render(Shapes.Ellipse);

        // 宽椭圆左右极值
        var ew = W * 3 / 4;
        var left = W / 8;
        var top = H / 6;
        var eh = H / 4;
        Assert.True(HasInkNear(bmp, left, top + eh / 2), "宽椭圆左极值缺墨");
        Assert.True(HasInkNear(bmp, left + ew, top + eh / 2), "宽椭圆右极值缺墨");

        Assert.True(CountInk(bmp) > 800, "椭圆线条太少");
    }

    [Fact]
    public void 所有图形题都能在离屏位图上绘制且不抛异常()
    {
        Action<Graphics, Size>[] drawers =
        [
            Shapes.Circle, Shapes.Line, Shapes.RectangleShape, Shapes.UglyCombo, Shapes.Ellipse,
        ];

        foreach (var draw in drawers)
        {
            using var bmp = Render(draw);
            Assert.True(CountInk(bmp) > 100, $"{draw.Method.Name} 几乎没画出内容");
        }
    }

    [Fact]
    public void 小画布不崩溃()
    {
        foreach (var size in new[] { 1, 10, 50 })
        {
            var bmp = new Bitmap(size, size);
            using var g = Graphics.FromImage(bmp);
            Shapes.Circle(g, new Size(size, size));
            Shapes.UglyCombo(g, new Size(size, size));
            bmp.Dispose();
        }
    }
}
