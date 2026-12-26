using System.Drawing.Drawing2D;

namespace AracKiralamaOtomasyonu;

// Kimlik ekranları, paneller ve listeler aynı renkleri ve düğme stillerini kullanır.
internal static class ArayuzTema
{
    internal static readonly Color Metin = Color.FromArgb(27, 37, 50);
    internal static readonly Color Soluk = Color.FromArgb(80, 94, 113);
    internal static readonly Color Zemin = Color.FromArgb(247, 246, 242);
    internal static readonly Color Cizgi = Color.FromArgb(199, 206, 200);
    internal static readonly Color Vurgu = Color.FromArgb(19, 101, 86);
    internal static readonly Color SecimZemini = Color.FromArgb(226, 242, 235);
    internal static readonly Color NotrYuzey = Color.FromArgb(238, 241, 237);
    internal static readonly Color VurguZemini = Color.FromArgb(244, 231, 209);
    internal static readonly Color VurguKoyu = Color.FromArgb(14, 78, 66);

    internal static readonly Color Grafit = Color.FromArgb(28, 42, 38);
    internal static readonly Color PanelZemini = Color.FromArgb(42, 59, 52);
    internal static readonly Color PanelVurgu = Color.FromArgb(66, 88, 79);
    internal static readonly Color KoyuPanelMetni = Color.FromArgb(218, 233, 226);

    internal static readonly Color AnaDugmeZemini = Color.FromArgb(18, 111, 91);

    internal static void Dugme(Button dugme, bool vurgu = false)
    {
        dugme.FlatStyle = FlatStyle.Flat;
        dugme.FlatAppearance.BorderSize = vurgu ? 0 : 1;
        dugme.FlatAppearance.BorderColor = Cizgi;
        dugme.FlatAppearance.MouseOverBackColor = vurgu ? Color.FromArgb(15, 92, 76) : SecimZemini;
        dugme.FlatAppearance.MouseDownBackColor = vurgu ? Color.FromArgb(13, 75, 63) : NotrYuzey;
        dugme.UseVisualStyleBackColor = false;
        dugme.BackColor = vurgu ? AnaDugmeZemini : Color.White;
        dugme.ForeColor = vurgu ? Color.White : Metin;
        dugme.Cursor = Cursors.Hand;
    }

    internal static void GorselBoyama(object? sender, PaintEventArgs e)
    {
        if (sender is Control yuzey)
            AracCiz(e.Graphics, yuzey.ClientRectangle, yuzey.BackColor.GetBrightness() < 0.4F);
    }

    private static void AracCiz(Graphics g, Rectangle alan, bool koyuZemin)
    {
        // Tek çizim farklı boyutlara ölçeklenir ve harici kaynağa ihtiyaç duymaz.
        var durum = g.Save();
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float olcek = Math.Min(alan.Width / 300f, alan.Height / 135f);
        g.TranslateTransform(alan.X + (alan.Width - 300 * olcek) / 2,
            alan.Y + (alan.Height - 135 * olcek) / 2);
        g.ScaleTransform(olcek, olcek);

        using var yol = new Pen(Color.FromArgb(111, 141, 183), 1);
        g.DrawLine(yol, 12, 112, 291, 112);
        g.DrawLine(yol, 42, 123, 128, 123);
        g.DrawLine(yol, 149, 123, 268, 123);
        g.DrawArc(yol, 178, 0, 104, 104, 191, 155);
        g.DrawArc(yol, 190, 12, 80, 80, 191, 153);

        using var siluet = new GraphicsPath();
        siluet.StartFigure();
        siluet.AddBezier(39, 93, 40, 79, 49, 75, 72, 70);
        siluet.AddBezier(72, 70, 90, 67, 104, 40, 129, 37);
        siluet.AddBezier(129, 37, 158, 34, 180, 33, 203, 50);
        siluet.AddBezier(203, 50, 218, 62, 237, 68, 253, 73);
        siluet.AddBezier(253, 73, 269, 78, 275, 87, 275, 100);
        siluet.AddLine(275, 100, 39, 100);
        siluet.CloseFigure();
        using var govde = new SolidBrush(koyuZemin ? PanelVurgu : SecimZemini);
        using var vurgu = new Pen(koyuZemin ? VurguZemini : Vurgu, 2) { LineJoin = LineJoin.Round };
        g.FillPath(govde, siluet);
        g.DrawPath(vurgu, siluet);
        g.DrawLines(vurgu, [new Point(101, 65), new Point(126, 45), new Point(169, 44), new Point(199, 66)]);
        g.DrawLine(vurgu, 156, 45, 156, 65);
        g.DrawLine(vurgu, 220, 77, 265, 83);
        using var koyu = new SolidBrush(koyuZemin ? Grafit : VurguKoyu);
        foreach (int x in new[] { 70, 221 })
        {
            g.FillEllipse(koyu, x, 84, 27, 27);
            g.DrawEllipse(vurgu, x, 84, 27, 27);
            g.DrawEllipse(yol, x + 7, 91, 13, 13);
        }
        g.Restore(durum);
    }
}

internal sealed class AracCizimi : Control
{
    internal AracCizimi()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        TabStop = false;
        AccessibleRole = AccessibleRole.Graphic;
        AccessibleName = "Araç çizimi";
        Paint += ArayuzTema.GorselBoyama;
    }
}
