using System.Data;
using Npgsql;

namespace AracKiralamaOtomasyonu;

internal static class FiloArayuzu
{
    internal static void Pencere(Form form, string baslik, int genislik, int yukseklik)
    {
        form.Text = baslik;
        form.AutoScaleDimensions = new SizeF(96, 96);
        form.AutoScaleMode = AutoScaleMode.Dpi;
        form.ClientSize = new Size(genislik, yukseklik);
        form.MinimumSize = new Size(Math.Min(genislik, 690), Math.Min(yukseklik, 480));
        form.StartPosition = FormStartPosition.CenterParent;
        form.Font = new Font("Segoe UI", 10);
        form.BackColor = ArayuzTema.Zemin;
        form.ForeColor = ArayuzTema.Lacivert;
    }

    internal static Button Dugme(string yazi, Action islem, bool vurgu = false)
    {
        var dugme = new Button { Text = yazi, AutoSize = true, MinimumSize = new Size(104, 36), Padding = new Padding(8, 0, 8, 0) };
        ArayuzTema.Dugme(dugme, vurgu);
        dugme.Click += (_, _) => islem();
        return dugme;
    }

    internal static Label Etiket(string yazi, bool baslik = false) => new()
    {
        AutoSize = true, Text = yazi, Margin = new Padding(3, 8, 8, 4),
        Font = new Font("Segoe UI", baslik ? 18 : 10, baslik ? FontStyle.Bold : FontStyle.Regular),
        ForeColor = ArayuzTema.Lacivert
    };

    internal static FlowLayoutPanel Akis() => new()
    {
        AutoSize = true, Padding = new Padding(12), WrapContents = true
    };

    internal static DataGridView Tablo() => new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, MultiSelect = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AllowUserToAddRows = false, AllowUserToDeleteRows = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        BackgroundColor = Color.White, RowHeadersVisible = false,
        BorderStyle = BorderStyle.None, GridColor = ArayuzTema.Cizgi,
        CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
        ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
        EnableHeadersVisualStyles = false, ColumnHeadersHeight = 42, RowTemplate = { Height = 34 },
        ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = ArayuzTema.Lacivert, ForeColor = Color.White, Padding = new Padding(8, 0, 4, 0),
            SelectionBackColor = ArayuzTema.Lacivert, SelectionForeColor = Color.White
        },
        DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.White, ForeColor = ArayuzTema.Lacivert, Padding = new Padding(8, 0, 4, 0),
            SelectionBackColor = ArayuzTema.Nane, SelectionForeColor = ArayuzTema.Lacivert
        },
        AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = ArayuzTema.Zemin }
    };

    internal static void Islem(Form form, Action eylem)
    {
        try { eylem(); }
        catch (PostgresException hata) when (hata.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            Bilgi(form, "Bu değer zaten kullanılıyor.");
        }
        catch (PostgresException hata) when (hata.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            Bilgi(form, "İlişkili kayıt değişmiş olabilir. Listeyi yenileyip tekrar dene.");
        }
        catch (Exception hata) when (hata is NpgsqlException or TypeInitializationException)
        {
            Bilgi(form, "Veritabanı işlemi tamamlanamadı. Bağlantıyı kontrol et.");
        }
    }

    internal static void Bilgi(Form form, string yazi) => MessageBox.Show(form, yazi, form.Text);

    internal static void Bagla(ComboBox kutu, DataTable veri)
    {
        kutu.DisplayMember = "ad";
        kutu.ValueMember = "id";
        kutu.DataSource = veri;
    }
}

internal sealed class AnaPanel : Form
{
    private readonly Label[] sayilar = new Label[4];
    private readonly Label ozetDurumu = FiloArayuzu.Etiket("");
    private readonly (Label Ad, Label Adet)[] subeSatirlari = new (Label, Label)[3];
    private readonly (Label Ad, Label Adet)[] markaSatirlari = new (Label, Label)[3];

    internal AnaPanel(OturumBilgisi oturum)
    {
        bool admin = oturum.Rol == "ADMIN";
        FiloArayuzu.Pencere(this, admin ? "Araç Kiralama | Yönetim" : "Araç Kiralama | Müşteri", 1060, 610);
        MinimumSize = new Size(840, 540);
        var govde = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(24), ColumnCount = 1, RowCount = 2 };
        govde.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        govde.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var ust = DikeyAkis();
        ust.AutoSize = true;
        ust.Dock = DockStyle.Fill;
        var baslik = FiloArayuzu.Etiket(admin ? "Filo genel bakış" : "Araç kiralama", true);
        baslik.Font = new Font("Segoe UI Semibold", 27);
        ust.Controls.Add(baslik);
        var karsilama = FiloArayuzu.Etiket($"Hoş geldin, {oturum.AdSoyad}");
        karsilama.ForeColor = ArayuzTema.Soluk;
        karsilama.MaximumSize = new Size(500, 0);
        ust.Controls.Add(karsilama);
        govde.Controls.Add(ust, 0, 0);
        govde.Controls.Add(admin ? AdminIcerigi() : MusteriIcerigi(), 0, 1);

        var kenar = new Panel { Dock = DockStyle.Left, Width = 204, BackColor = ArayuzTema.Lacivert, Padding = new Padding(16) };
        var menu = DikeyAkis();
        menu.Dock = DockStyle.Fill;
        menu.Padding = new Padding(4, 7, 4, 0);
        var marka = FiloArayuzu.Etiket("Araç Kiralama", true);
        marka.ForeColor = Color.White;
        marka.Font = new Font("Segoe UI Semibold", 15);
        menu.Controls.Add(marka);
        var rol = FiloArayuzu.Etiket(admin ? "Yönetim paneli" : "Müşteri paneli");
        rol.ForeColor = ArayuzTema.Nane;
        rol.Margin = new Padding(3, 0, 0, 24);
        menu.Controls.Add(rol);
        if (admin)
        {
            menu.Controls.Add(MenuDugmesi("Marka yönetimi", () => Ac(new MarkaYonetimi())));
            menu.Controls.Add(MenuDugmesi("Araç yönetimi", () => Ac(new AracYonetimi())));
            menu.Controls.Add(MenuDugmesi("Filo raporları", () => Ac(new FiloRaporlari())));
            Shown += (_, _) => OzetYenile();
        }
        else
        {
            menu.Controls.Add(MenuDugmesi("Araç vitrini", () => Ac(new AracVitrini())));
        }
        var cikis = MenuDugmesi("Oturumu kapat", Close);
        cikis.Dock = DockStyle.Bottom;
        kenar.Controls.Add(menu);
        kenar.Controls.Add(cikis);
        Controls.Add(govde);
        Controls.Add(kenar);
    }

    private Control AdminIcerigi()
    {
        var icerik = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(0, 12, 0, 0) };
        icerik.RowStyles.Add(new RowStyle(SizeType.Absolute, 145));
        icerik.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        icerik.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var kartlar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1 };
        string[] adlar = ["Toplam araç", "Müsait", "Kirada", "Bakımda"];
        for (int i = 0; i < adlar.Length; i++)
        {
            kartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            var kart = DikeyAkis();
            kart.Dock = DockStyle.Fill;
            kart.BackColor = Color.White;
            kart.Padding = new Padding(11, 12, 6, 7);
            kart.Margin = new Padding(3, 5, 8, 10);
            var ad = FiloArayuzu.Etiket(adlar[i]);
            ad.ForeColor = ArayuzTema.Soluk;
            var sayi = FiloArayuzu.Etiket("—", true);
            sayi.Font = new Font("Segoe UI Semibold", 25F);
            sayi.ForeColor = i == 1 ? ArayuzTema.Yesil : ArayuzTema.Lacivert;
            kart.Controls.Add(ad);
            kart.Controls.Add(sayi);
            kartlar.Controls.Add(kart, i, 0);
            sayilar[i] = sayi;
        }

        var alt = FiloArayuzu.Akis();
        alt.Dock = DockStyle.Top;
        alt.Padding = new Padding(0);
        alt.Controls.Add(FiloArayuzu.Dugme("Özeti yenile", OzetYenile));
        ozetDurumu.ForeColor = ArayuzTema.Soluk;
        alt.Controls.Add(ozetDurumu);
        var dagilim = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(0, 14, 0, 6) };
        dagilim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        dagilim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        dagilim.Controls.Add(DagilimKarti("Öne çıkan şubeler", subeSatirlari), 0, 0);
        dagilim.Controls.Add(DagilimKarti("Öne çıkan markalar", markaSatirlari), 1, 0);
        icerik.Controls.Add(kartlar, 0, 0);
        icerik.Controls.Add(alt, 0, 1);
        icerik.Controls.Add(dagilim, 0, 2);
        return icerik;
    }

    private Control MusteriIcerigi()
    {
        var kutu = new TableLayoutPanel
        {
            Dock = DockStyle.Top, Height = 270, ColumnCount = 2, RowCount = 1,
            BackColor = ArayuzTema.Lacivert, Padding = new Padding(22), Margin = new Padding(3, 16, 3, 0)
        };
        kutu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
        kutu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        var yazi = DikeyAkis();
        yazi.Dock = DockStyle.Fill;
        var baslik = FiloArayuzu.Etiket("Sana uygun aracı bul", true);
        baslik.MaximumSize = new Size(280, 0);
        baslik.ForeColor = Color.White;
        var aciklama = FiloArayuzu.Etiket("Araçları şube, marka ve müsaitlik durumuna göre karşılaştır.");
        aciklama.MaximumSize = new Size(270, 0);
        aciklama.ForeColor = ArayuzTema.Nane;
        yazi.Controls.Add(baslik);
        yazi.Controls.Add(aciklama);
        yazi.Controls.Add(FiloArayuzu.Dugme("Araçları incele", () => Ac(new AracVitrini()), true));
        kutu.Controls.Add(yazi, 0, 0);
        kutu.Controls.Add(new AracCizimi { Dock = DockStyle.Fill, BackColor = ArayuzTema.Lacivert }, 1, 0);
        return kutu;
    }

    private void OzetYenile()
    {
        ozetDurumu.Text = "Özet alınamadı.";
        FiloArayuzu.Islem(this, () =>
        {
            var satir = DbHelper.GetDataTable(FiloRaporlari.OzetSql).Rows[0];
            for (int i = 0; i < sayilar.Length; i++) sayilar[i].Text = $"{satir[i]:N0}";
            DagilimDoldur(subeSatirlari, DbHelper.GetDataTable(FiloRaporlari.SubeSql));
            DagilimDoldur(markaSatirlari, DbHelper.GetDataTable(FiloRaporlari.MarkaSql));
            ozetDurumu.Text = $"Son güncelleme {DateTime.Now:HH:mm}";
        });
    }

    private static FlowLayoutPanel DikeyAkis() => new()
    {
        FlowDirection = FlowDirection.TopDown, WrapContents = false
    };

    private static Control DagilimKarti(string baslik, (Label Ad, Label Adet)[] satirlar)
    {
        var kart = new TableLayoutPanel
        {
            Dock = DockStyle.Top, Height = 166, BackColor = Color.White,
            Padding = new Padding(11, 7, 11, 6), Margin = new Padding(3, 2, 8, 4),
            ColumnCount = 2, RowCount = 4
        };
        kart.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        kart.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60));
        kart.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        var etiket = FiloArayuzu.Etiket(baslik, true);
        etiket.Font = new Font("Segoe UI Semibold", 13F);
        kart.Controls.Add(etiket, 0, 0);
        kart.SetColumnSpan(etiket, 2);
        for (int i = 0; i < satirlar.Length; i++)
        {
            kart.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / satirlar.Length));
            var ad = new Label { Dock = DockStyle.Fill, AutoEllipsis = true, TextAlign = ContentAlignment.MiddleLeft, ForeColor = ArayuzTema.Soluk };
            var adet = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, ForeColor = ArayuzTema.Yesil };
            kart.Controls.Add(ad, 0, i + 1);
            kart.Controls.Add(adet, 1, i + 1);
            satirlar[i] = (ad, adet);
        }
        return kart;
    }

    private static void DagilimDoldur((Label Ad, Label Adet)[] hedef, DataTable veri)
    {
        for (int i = 0; i < hedef.Length; i++)
        {
            hedef[i].Ad.Text = i < veri.Rows.Count ? (string)veri.Rows[i][0] : "";
            hedef[i].Adet.Text = i < veri.Rows.Count ? $"{veri.Rows[i][1]:N0}" : "";
        }
    }

    private static Button MenuDugmesi(string metin, Action eylem)
    {
        var dugme = FiloArayuzu.Dugme(metin, eylem);
        dugme.AutoSize = false;
        dugme.Size = new Size(162, 41);
        dugme.FlatAppearance.BorderSize = 0;
        dugme.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 66, 81);
        dugme.BackColor = Color.FromArgb(26, 49, 64);
        dugme.ForeColor = Color.White;
        dugme.TextAlign = ContentAlignment.MiddleLeft;
        return dugme;
    }

    private void Ac(Form form)
    {
        using (form) form.ShowDialog(this);
    }
}
