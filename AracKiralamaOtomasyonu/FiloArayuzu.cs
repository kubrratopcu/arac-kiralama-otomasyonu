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
        form.ForeColor = ArayuzTema.Metin;
    }

    internal static Button Dugme(string yazi, Action islem, bool vurgu = false)
    {
        var dugme = new Button { Text = yazi, AutoSize = true, MinimumSize = new Size(104, 40), Padding = new Padding(8, 0, 8, 0) };
        ArayuzTema.Dugme(dugme, vurgu);
        dugme.Click += (_, _) => islem();
        return dugme;
    }

    internal static Label Etiket(string yazi, bool baslik = false) => new()
    {
        AutoSize = true, Text = yazi, Margin = new Padding(3, 8, 8, 4),
        Font = new Font("Segoe UI", baslik ? 18 : 10, baslik ? FontStyle.Bold : FontStyle.Regular),
        ForeColor = ArayuzTema.Metin
    };

    internal static FlowLayoutPanel Akis() => new()
    {
        AutoSize = true, Padding = new Padding(12), WrapContents = true
    };

    internal static DataGridView Tablo()
    {
        var tablo = new DataGridView();
        TabloyuBicimlendir(tablo);
        return tablo;
    }

    internal static void TabloyuBicimlendir(DataGridView tablo)
    {
        tablo.Dock = DockStyle.Fill;
        tablo.ReadOnly = true;
        tablo.MultiSelect = false;
        tablo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        tablo.AllowUserToAddRows = false;
        tablo.AllowUserToDeleteRows = false;
        tablo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        tablo.BackgroundColor = Color.White;
        tablo.RowHeadersVisible = false;
        tablo.BorderStyle = BorderStyle.None;
        tablo.GridColor = ArayuzTema.Cizgi;
        tablo.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        tablo.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        tablo.EnableHeadersVisualStyles = false;
        tablo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        tablo.ColumnHeadersHeight = 46;
        tablo.RowTemplate.Height = 42;
        tablo.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = ArayuzTema.NotrYuzey, ForeColor = ArayuzTema.VurguKoyu, Padding = new Padding(10, 0, 4, 0),
            SelectionBackColor = ArayuzTema.NotrYuzey, SelectionForeColor = ArayuzTema.Metin
        };
        tablo.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.White, ForeColor = ArayuzTema.Metin, Padding = new Padding(10, 0, 4, 0),
            SelectionBackColor = ArayuzTema.SecimZemini, SelectionForeColor = ArayuzTema.Metin
        };
        tablo.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = ArayuzTema.Zemin };
    }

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
    private bool ozetYukleniyor;
    private bool ozetYenilemeBekliyor;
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

        var ust = new YuzeyKarti
        {
            Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 1, BackColor = Color.White,
            Padding = new Padding(18, 8, 18, 12), Margin = new Padding(0, 0, 0, 14)
        };
        ust.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        var baslik = FiloArayuzu.Etiket(admin ? "Filo genel bakış" : "Araç kiralama", true);
        baslik.Font = new Font("Segoe UI Semibold", 27);
        ust.Controls.Add(baslik);
        var karsilama = FiloArayuzu.Etiket($"Hoş geldin, {oturum.AdSoyad}");
        karsilama.ForeColor = ArayuzTema.Soluk;
        karsilama.MaximumSize = new Size(500, 0);
        ust.Controls.Add(karsilama);
        govde.Controls.Add(ust, 0, 0);
        govde.Controls.Add(admin ? AdminIcerigi() : MusteriIcerigi(oturum.KullaniciId), 0, 1);

        var kenar = new Panel { Dock = DockStyle.Left, Width = 224, BackColor = ArayuzTema.Grafit, Padding = new Padding(16) };
        var menu = new TableLayoutPanel
        {
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Dock = DockStyle.Top, ColumnCount = 1, Padding = new Padding(4, 7, 4, 0)
        };
        var marka = FiloArayuzu.Etiket("Araç Kiralama", true);
        marka.ForeColor = Color.White;
        marka.Font = new Font("Segoe UI Semibold", 15);
        menu.Controls.Add(new Panel
        {
            BackColor = ArayuzTema.VurguZemini, Size = new Size(LogicalToDeviceUnits(38), LogicalToDeviceUnits(4)),
            Margin = new Padding(3, 6, 0, 5)
        });
        menu.Controls.Add(marka);
        var rol = FiloArayuzu.Etiket(admin ? "Yönetim paneli" : "Müşteri paneli");
        rol.ForeColor = ArayuzTema.KoyuPanelMetni;
        rol.Margin = new Padding(3, 0, 0, 24);
        menu.Controls.Add(rol);
        if (admin)
        {
            menu.Controls.Add(MenuDugmesi("Araç yönetimi", AracListesiniAc, true));
            menu.Controls.Add(MenuDugmesi("Kiralama ve teslim", () => Ac(new YoneticiKiralamaForm())));
            menu.Controls.Add(MenuDugmesi("Şube yönetimi", () => Ac(new SubeForm())));
            menu.Controls.Add(MenuDugmesi("Marka yönetimi", () => Ac(new MarkaYonetimi())));
            menu.Controls.Add(MenuDugmesi("Model yönetimi", () => Ac(new ModelForm())));
            menu.Controls.Add(MenuDugmesi("Filo raporları", () => Ac(new FiloRaporlari())));
            Shown += (_, _) => OzetYenile();
        }
        else
        {
            menu.Controls.Add(MenuDugmesi("Araç vitrini", () => Ac(new AracVitrini(null, oturum.KullaniciId)), true));
            menu.Controls.Add(MenuDugmesi("Araç kirala", () => Ac(new KiralamaForm(oturum.KullaniciId))));
            menu.Controls.Add(MenuDugmesi("Kiralamalarım", () => Ac(new KiralamalarimForm(oturum.KullaniciId))));
        }
        var cikis = MenuDugmesi("Oturumu kapat", Close);
        cikis.Dock = DockStyle.Bottom;
        var kaydirilabilirMenu = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = ArayuzTema.Grafit };
        kaydirilabilirMenu.Controls.Add(menu);
        kenar.Controls.Add(kaydirilabilirMenu);
        kenar.Controls.Add(cikis);
        void KenariBoyutlandir()
        {
            int menuGenisligi = menu.Controls.Cast<Control>()
                .Max(oge => oge.GetPreferredSize(Size.Empty).Width + oge.Margin.Horizontal);
            int cikisGenisligi = cikis.GetPreferredSize(Size.Empty).Width;
            int icerikGenisligi = Math.Max(menuGenisligi + menu.Padding.Horizontal, cikisGenisligi);
            kenar.Width = Math.Max(LogicalToDeviceUnits(200), icerikGenisligi + kenar.Padding.Horizontal + SystemInformation.VerticalScrollBarWidth);
        }

        KenariBoyutlandir();
        Shown += (_, _) => KenariBoyutlandir();
        DpiChanged += (_, _) => KenariBoyutlandir();
        Controls.Add(govde);
        Controls.Add(kenar);
    }

    private Control AdminIcerigi()
    {
        var kaydirma = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Margin = Padding.Empty };
        var icerik = new TableLayoutPanel
        {
            Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1, Padding = new Padding(0, 10, 0, 0)
        };
        icerik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        var kartlar = new TableLayoutPanel
        {
            Dock = DockStyle.Top, AutoSize = true, ColumnCount = 4, RowCount = 1,
            Margin = new Padding(0, 0, 0, 12)
        };
        kartlar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        string[] adlar = ["Toplam araç", "Müsait", "Kirada", "Bakımda"];
        Color[] renkler = [ArayuzTema.Vurgu, Color.FromArgb(51, 105, 49), Color.FromArgb(38, 83, 112), Color.FromArgb(118, 76, 12)];
        Color[] zeminler = [ArayuzTema.SecimZemini, Color.FromArgb(233, 244, 231), Color.FromArgb(230, 239, 246), Color.FromArgb(250, 237, 213)];
        for (int i = 0; i < adlar.Length; i++)
        {
            kartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            var kart = new YuzeyKarti
            {
                AutoSize = true, Dock = DockStyle.Fill, BackColor = Color.White,
                ColumnCount = 1, Padding = new Padding(16, 12, 16, 14), Margin = new Padding(0, 0, 10, 0)
            };
            var ad = FiloArayuzu.Etiket(adlar[i]);
            ad.ForeColor = ArayuzTema.Soluk;
            var sayi = FiloArayuzu.Etiket("—", true);
            sayi.Font = new Font("Segoe UI Semibold", 24F);
            sayi.Margin = new Padding(3, 0, 3, 3);
            sayi.ForeColor = renkler[i];
            var isaret = new Panel
            {
                BackColor = zeminler[i], Size = new Size(LogicalToDeviceUnits(40), LogicalToDeviceUnits(6)),
                Margin = new Padding(3, 2, 0, 3)
            };
            kart.Controls.Add(isaret, 0, 0);
            kart.Controls.Add(ad, 0, 1);
            kart.Controls.Add(sayi, 0, 2);
            kartlar.Controls.Add(kart, i, 0);
            sayilar[i] = sayi;
        }

        var eylemler = FiloArayuzu.Akis();
        eylemler.Dock = DockStyle.Top;
        eylemler.BackColor = Color.White;
        eylemler.Padding = new Padding(10, 8, 10, 8);
        eylemler.Controls.Add(FiloArayuzu.Dugme("＋ Araç ekle", () => Ac(new AracDuzenleyici()), true));
        eylemler.Controls.Add(FiloArayuzu.Dugme("Araç listesi", AracListesiniAc));
        eylemler.Controls.Add(FiloArayuzu.Dugme("Özeti yenile", OzetYenile));
        ozetDurumu.ForeColor = ArayuzTema.Soluk;
        eylemler.Controls.Add(ozetDurumu);

        var dagilim = new TableLayoutPanel
        {
            Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2, RowCount = 1,
            Padding = new Padding(0, 12, 0, 6)
        };
        dagilim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        dagilim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        dagilim.Controls.Add(DagilimKarti("Öne çıkan şubeler", subeSatirlari), 0, 0);
        dagilim.Controls.Add(DagilimKarti("Öne çıkan markalar", markaSatirlari), 1, 0);
        icerik.Controls.Add(kartlar, 0, 0);
        icerik.Controls.Add(eylemler, 0, 1);
        icerik.Controls.Add(dagilim, 0, 2);
        kaydirma.Controls.Add(icerik);
        return kaydirma;
    }
    private Control MusteriIcerigi(int musteriId)
    {
        var kaydirma = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Margin = Padding.Empty };
        var icerik = new TableLayoutPanel
        {
            Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1, Padding = new Padding(0, 4, 0, 12)
        };
        icerik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        var kapak = new YuzeyKarti
        {
            Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 2, BackColor = ArayuzTema.Grafit, Kapak = true,
            Padding = new Padding(20), Margin = new Padding(0, 0, 0, 18)
        };
        kapak.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
        kapak.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
        var yazi = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 1,
            Padding = new Padding(6, 12, 10, 8)
        };
        var baslik = FiloArayuzu.Etiket("Bir sonraki yolculuğun için araç bul", true);
        baslik.Font = new Font("Segoe UI Semibold", 23F);
        baslik.ForeColor = Color.White;
        var ozet = FiloArayuzu.Etiket("Araçlar yükleniyor…");
        ozet.ForeColor = ArayuzTema.KoyuPanelMetni;
        var vitrin = FiloArayuzu.Dugme("Araç ara", () => Ac(new AracVitrini(null, musteriId)), true);
        vitrin.Margin = new Padding(3, 10, 3, 4);
        yazi.Controls.Add(baslik);
        yazi.Controls.Add(ozet);
        yazi.Controls.Add(vitrin);
        var kapakFotografi = new Panel { Dock = DockStyle.Fill, MinimumSize = new Size(0, 228) };
        kapak.Controls.Add(yazi, 0, 0);
        kapak.Controls.Add(kapakFotografi, 1, 0);
        icerik.Controls.Add(kapak);

        var fotograflar = FiloArayuzu.Akis();
        fotograflar.Dock = DockStyle.Top;
        fotograflar.Padding = Padding.Empty;
        fotograflar.Margin = new Padding(0, 0, 0, 12);

        var subeler = FiloArayuzu.Akis();
        subeler.Dock = DockStyle.Top;
        subeler.BackColor = Color.White;
        subeler.Margin = Padding.Empty;
        subeler.Padding = new Padding(8);
        icerik.Controls.Add(FiloArayuzu.Etiket("Şubeye göre araç bul", true));
        icerik.Controls.Add(subeler);
        icerik.Controls.Add(FiloArayuzu.Etiket("Müsait araçlardan seç", true));
        icerik.Controls.Add(fotograflar);
        kaydirma.Controls.Add(icerik);

        void Boyutlandir()
        {
            int genislik = Math.Max(1, kaydirma.ClientSize.Width - SystemInformation.VerticalScrollBarWidth);
            fotograflar.MaximumSize = new Size(genislik, 0);
            subeler.MaximumSize = new Size(genislik, 0);
            int metinGenisligi = Math.Max(1, (int)((genislik - kapak.Padding.Horizontal) * 0.58F) - yazi.Padding.Horizontal - 20);
            baslik.MaximumSize = new Size(metinGenisligi, 0);
            ozet.MaximumSize = new Size(metinGenisligi, 0);
            AracKartlari.Boyutlandir(fotograflar);
        }

        kaydirma.ClientSizeChanged += (_, _) => Boyutlandir();
        fotograflar.ClientSizeChanged += (_, _) => AracKartlari.Boyutlandir(fotograflar);
        var iptalKaynagi = new CancellationTokenSource();
        Disposed += KaynaklariBirak;
        void KaynaklariBirak(object? sender, EventArgs e)
        {
            Disposed -= KaynaklariBirak;
            iptalKaynagi.Cancel();
            iptalKaynagi.Dispose();
        }
        Shown += async (_, _) =>
        {
            CancellationToken iptal = iptalKaynagi.Token;
            try
            {
                using var araclar = await FiloVeri.AraclarAsync(iptal, "MUSAIT");
                using var subeVerisi = await FiloVeri.SubelerAsync(iptal);
                if (iptal.IsCancellationRequested || IsDisposed || Disposing) return;
                var musaitler = araclar.AsEnumerable().ToArray();
                ozet.Text = $"{musaitler.Length} müsait araç · {subeVerisi.Rows.Count} şube";

                var secilenler = musaitler
                    .OrderByDescending(a => AracKartlari.GorselAdresi(a) is Uri adres && AracGorseli.YerelFotografYolu(adres) is not null)
                    .GroupBy(a => (a.Field<string>("marka_adi"), a.Field<string>("model_adi")))
                    .Select(grup => grup.First()).Take(4).ToArray();
                if (secilenler.Length > 0)
                {
                    var foto = AracKartlari.Kart(secilenler[0], this, musteriId);
                    foto.Dock = DockStyle.Fill;
                    kapakFotografi.Controls.Add(foto);
                }

                var onizleme = araclar.Clone();
                foreach (var arac in secilenler.Skip(secilenler.Length > 1 ? 1 : 0))
                    onizleme.ImportRow(arac);
                AracKartlari.Doldur(fotograflar, onizleme, this, "Şu anda müsait araç bulunmuyor.", musteriId);

                var sayilar = musaitler.ToLookup(a => a.Field<int?>("sube_id"));
                foreach (DataRow sube in subeVerisi.Rows)
                {
                    int id = sube.Field<int>("id");
                    subeler.Controls.Add(FiloArayuzu.Dugme(
                        $"{sube.Field<string>("ad")} · {sayilar[id].Count()} müsait", () => Ac(new AracVitrini(id, musteriId))));
                }
                if (subeVerisi.Rows.Count == 0)
                    subeler.Controls.Add(FiloArayuzu.Etiket("Henüz şube eklenmemiş."));
                Boyutlandir();
            }
            catch (OperationCanceledException) when (iptal.IsCancellationRequested) { }
            catch (Exception hata) when (hata is NpgsqlException or TypeInitializationException)
            {
                if (!iptal.IsCancellationRequested && !IsDisposed && !Disposing)
                    ozet.Text = "Araçlar yüklenemedi. Bağlantıyı kontrol et.";
            }
        };
        return kaydirma;
    }

    private async void OzetYenile()
    {
        if (IsDisposed || Disposing) return;
        if (ozetYukleniyor)
        {
            ozetYenilemeBekliyor = true;
            return;
        }
        ozetYukleniyor = true;
        ozetDurumu.Text = "Özet yükleniyor…";
        try
        {
            using var ozet = await DbHelper.GetDataTableAsync(FiloRaporlari.OzetSql, CancellationToken.None);
            using var subeler = await DbHelper.GetDataTableAsync(FiloRaporlari.SubeSql, CancellationToken.None);
            using var markalar = await DbHelper.GetDataTableAsync(FiloRaporlari.MarkaSql, CancellationToken.None);
            if (IsDisposed || Disposing) return;

            var satir = ozet.Rows[0];
            for (int i = 0; i < sayilar.Length; i++) sayilar[i].Text = $"{satir[i]:N0}";
            DagilimDoldur(subeSatirlari, subeler);
            DagilimDoldur(markaSatirlari, markalar);
            ozetDurumu.Text = $"Son güncelleme {DateTime.Now:HH:mm}";
        }
        catch (Exception hata) when (hata is NpgsqlException or TypeInitializationException)
        {
            if (!IsDisposed && !Disposing) ozetDurumu.Text = "Özet alınamadı. Tekrar deneyin.";
        }
        finally
        {
            ozetYukleniyor = false;
            if (ozetYenilemeBekliyor)
            {
                ozetYenilemeBekliyor = false;
                OzetYenile();
            }
        }
    }

    private static FlowLayoutPanel DikeyAkis() => new()
    {
        FlowDirection = FlowDirection.TopDown, WrapContents = false
    };

    private static Control DagilimKarti(string baslik, (Label Ad, Label Adet)[] satirlar)
    {
        var kart = new YuzeyKarti
        {
            Dock = DockStyle.Fill, AutoSize = true, BackColor = Color.White,
            Padding = new Padding(11, 7, 11, 6), Margin = new Padding(3, 2, 8, 4),
            ColumnCount = 2, RowCount = 4
        };
        kart.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        kart.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60));
        kart.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var etiket = FiloArayuzu.Etiket(baslik, true);
        etiket.Font = new Font("Segoe UI Semibold", 13F);
        kart.Controls.Add(etiket, 0, 0);
        kart.SetColumnSpan(etiket, 2);
        for (int i = 0; i < satirlar.Length; i++)
        {
            kart.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            var ad = new Label { Dock = DockStyle.Fill, AutoSize = true, AutoEllipsis = true, TextAlign = ContentAlignment.MiddleLeft, ForeColor = ArayuzTema.Soluk };
            var adet = new Label { Dock = DockStyle.Fill, AutoSize = true, TextAlign = ContentAlignment.MiddleRight, ForeColor = ArayuzTema.Vurgu };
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

    private static Button MenuDugmesi(string metin, Action eylem, bool vurgu = false)
    {
        var dugme = FiloArayuzu.Dugme(metin, eylem, vurgu);
        dugme.AutoSize = true;
        dugme.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        dugme.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        dugme.Padding = new Padding(12, 8, 12, 8);
        dugme.FlatAppearance.BorderSize = 0;
        if (!vurgu)
        {
            dugme.FlatAppearance.MouseOverBackColor = ArayuzTema.PanelZemini;
            dugme.FlatAppearance.MouseDownBackColor = ArayuzTema.PanelVurgu;
            dugme.BackColor = ArayuzTema.Grafit;
            dugme.ForeColor = ArayuzTema.KoyuPanelMetni;
        }
        dugme.TextAlign = ContentAlignment.MiddleLeft;
        return dugme;
    }

    private void AracListesiniAc() => Ac(new AracYonetimi());

    private void Ac(Form form)
    {
        using (form)
        {
            var sonuc = form.ShowDialog(this);
            if (form is AracYonetimi or MarkaYonetimi or ModelForm or SubeForm or YoneticiKiralamaForm
                || (form is AracDuzenleyici && sonuc == DialogResult.OK))
                OzetYenile();
        }
    }
}
