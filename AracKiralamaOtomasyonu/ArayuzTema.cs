using System.Drawing.Drawing2D;

namespace AracKiralamaOtomasyonu;

// Kimlik ekranları, paneller ve listeler aynı renkleri ve düğme stillerini kullanır.
internal static class ArayuzTema
{
    internal static readonly Color Metin = Color.FromArgb(34, 26, 52);
    internal static readonly Color Soluk = Color.FromArgb(94, 83, 111);
    internal static readonly Color Zemin = Color.FromArgb(247, 245, 252);
    internal static readonly Color Cizgi = Color.FromArgb(226, 219, 239);
    internal static readonly Color Vurgu = Color.FromArgb(98, 52, 200);
    internal static readonly Color SecimZemini = Color.FromArgb(238, 229, 255);
    internal static readonly Color NotrYuzey = Color.FromArgb(244, 238, 252);
    internal static readonly Color VurguZemini = Color.FromArgb(255, 209, 126);
    internal static readonly Color VurguKoyu = Color.FromArgb(80, 40, 160);

    internal static readonly Color Grafit = Color.FromArgb(31, 22, 49);
    internal static readonly Color PanelZemini = Color.FromArgb(48, 34, 76);
    internal static readonly Color PanelVurgu = Color.FromArgb(79, 54, 122);
    internal static readonly Color KoyuPanelMetni = Color.FromArgb(231, 221, 249);

    internal static readonly Color AnaDugmeZemini = Color.FromArgb(107, 57, 212);

    internal static void Dugme(Button dugme, bool vurgu = false)
    {
        dugme.FlatStyle = FlatStyle.Flat;
        dugme.FlatAppearance.BorderSize = vurgu ? 0 : 1;
        dugme.FlatAppearance.BorderColor = Cizgi;
        dugme.FlatAppearance.MouseOverBackColor = vurgu ? Color.FromArgb(90, 44, 191) : SecimZemini;
        dugme.FlatAppearance.MouseDownBackColor = vurgu ? Color.FromArgb(72, 34, 153) : NotrYuzey;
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

// Kart sınırı ve köşeleri farklı ekran ölçeklerinde aynı oranda kalır.
internal sealed class YuzeyKarti : TableLayoutPanel
{
    [System.ComponentModel.DefaultValue(false)]
    internal bool Kapak { get; set; }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        if (!Kapak || ClientSize.Width < 2 || ClientSize.Height < 2)
        {
            base.OnPaintBackground(e);
            return;
        }

        using var zemin = new LinearGradientBrush(ClientRectangle, ArayuzTema.Grafit, ArayuzTema.PanelVurgu, 18f);
        e.Graphics.FillRectangle(zemin, ClientRectangle);
    }

    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        KoseBolgesiniGuncelle();
    }

    protected override void OnDpiChangedAfterParent(EventArgs e)
    {
        base.OnDpiChangedAfterParent(e);
        KoseBolgesiniGuncelle();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (ClientSize.Width < 3 || ClientSize.Height < 3) return;
        var durum = e.Graphics.Save();
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var kenar = new Pen(ArayuzTema.Cizgi);
        using var yol = KoseYolu(new RectangleF(0.5F, 0.5F, Width - 1, Height - 1));
        e.Graphics.DrawPath(kenar, yol);
        e.Graphics.Restore(durum);
    }

    private void KoseBolgesiniGuncelle()
    {
        if (ClientSize.Width < 3 || ClientSize.Height < 3) return;
        using var yol = KoseYolu(ClientRectangle);
        var onceki = Region;
        Region = new Region(yol);
        onceki?.Dispose();
        Invalidate();
    }

    private GraphicsPath KoseYolu(RectangleF alan)
    {
        float cap = Math.Min(28F * DeviceDpi / 96, Math.Min(alan.Width, alan.Height));
        var yol = new GraphicsPath();
        yol.AddArc(alan.Left, alan.Top, cap, cap, 180, 90);
        yol.AddArc(alan.Right - cap, alan.Top, cap, cap, 270, 90);
        yol.AddArc(alan.Right - cap, alan.Bottom - cap, cap, cap, 0, 90);
        yol.AddArc(alan.Left, alan.Bottom - cap, cap, cap, 90, 90);
        yol.CloseFigure();
        return yol;
    }
}
