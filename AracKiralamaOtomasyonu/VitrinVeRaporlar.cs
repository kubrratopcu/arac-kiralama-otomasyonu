using System.Data;
using System.Diagnostics;
using System.Drawing.Drawing2D;

namespace AracKiralamaOtomasyonu;

internal sealed class AracVitrini : Form
{
    private readonly ComboBox marka = new() { Width = 124, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox sube = new() { Width = 144, DropDownWidth = 210, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox durum = new() { Width = 116, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox arama = new() { Width = 155, PlaceholderText = "Marka, model veya plaka", MaxLength = 100, AccessibleName = "Ara" };
    private readonly FlowLayoutPanel kartlar = new() { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(18) };
    private readonly Label sonuc = FiloArayuzu.Etiket("");
    private readonly int? musteriId;

    internal AracVitrini(int? baslangicSubesi = null) : this(baslangicSubesi, null) { }

    internal AracVitrini(int? baslangicSubesi, int? musteriId)
    {
        this.musteriId = musteriId;
        FiloArayuzu.Pencere(this, "Araç vitrini", 1080, 650);
        int birim = Math.Max(16, Font.Height);
        marka.Width = birim * 6;
        sube.Width = birim * 8;
        sube.DropDownWidth = birim * 12;
        durum.Width = birim * 5;
        arama.Width = birim * 9;
        kartlar.Padding = new Padding(birim, birim / 2, birim, birim);
        var filtre = FiloArayuzu.Akis();
        filtre.Dock = DockStyle.Top;
        filtre.BackColor = Color.White;
        filtre.Padding = new Padding(birim, 8, birim, 12);
        var filtrele = FiloArayuzu.Dugme("Filtrele", Yenile, true);
        var temizle = FiloArayuzu.Dugme("Temizle", Temizle);
        filtrele.Margin = temizle.Margin = new Padding(3, birim, 3, 2);
        filtre.Controls.AddRange([FiltreAlani("Marka", marka), FiltreAlani("Şube", sube),
            FiltreAlani("Durum", durum), FiltreAlani("Ara", arama), filtrele, temizle]);
        durum.Items.AddRange(["Tümü", "Müsait", "Kirada", "Bakımda"]);
        durum.SelectedIndex = 0;
        AcceptButton = filtrele;
        var ust = FiloArayuzu.Akis();
        ust.Dock = DockStyle.Top;
        ust.Padding = new Padding(birim, 12, birim, 10);
        ust.BackColor = ArayuzTema.SecimZemini;
        var vitrinBasligi = FiloArayuzu.Etiket("Araç vitrini", true);
        vitrinBasligi.ForeColor = ArayuzTema.Metin;
        ust.Controls.Add(vitrinBasligi);
        sonuc.Margin = new Padding(8, 17, 0, 0);
        sonuc.ForeColor = ArayuzTema.Metin;
        sonuc.BackColor = ArayuzTema.VurguZemini;
        sonuc.Padding = new Padding(8, 2, 8, 2);
        ust.Controls.Add(sonuc);
        kartlar.ClientSizeChanged += (_, _) => AracKartlari.Boyutlandir(kartlar);
        Controls.Add(kartlar);
        Controls.Add(filtre);
        Controls.Add(ust);
        Shown += (_, _) => FiloArayuzu.Islem(this, () =>
        {
            FiloArayuzu.Bagla(marka, TumunuEkle(FiloVeri.Markalar()));
            FiloArayuzu.Bagla(sube, TumunuEkle(FiloVeri.Subeler()));
            if (baslangicSubesi is int id)
            {
                sube.SelectedValue = id;
                if (sube.SelectedIndex < 0) sube.SelectedIndex = 0;
            }
            Yenile();
        });
    }

    private static Control FiltreAlani(string ad, Control alan)
    {
        alan.AccessibleName = ad;
        alan.Margin = Padding.Empty;
        var etiket = FiloArayuzu.Etiket(ad);
        etiket.Margin = new Padding(0, 0, 0, 4);
        var grup = new FlowLayoutPanel
        {
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.TopDown, WrapContents = false,
            Margin = new Padding(3, 0, 10, 6)
        };
        grup.Controls.AddRange([etiket, alan]);
        return grup;
    }

    private static DataTable TumunuEkle(DataTable tablo)
    {
        var satir = tablo.NewRow();
        satir["id"] = 0;
        satir["ad"] = "Tümü";
        tablo.Rows.InsertAt(satir, 0);
        return tablo;
    }

    private void Temizle()
    {
        if (marka.Items.Count > 0) marka.SelectedIndex = 0;
        if (sube.Items.Count > 0) sube.SelectedIndex = 0;
        durum.SelectedIndex = 0;
        arama.Clear();
        Yenile();
    }

    private void Yenile() => FiloArayuzu.Islem(this, () =>
    {
        string? kod = durum.SelectedIndex switch { 1 => "MUSAIT", 2 => "KIRADA", 3 => "BAKIMDA", _ => null };
        var veri = FiloVeri.Araclar(marka.SelectedValue is int m && m != 0 ? m : null,
            sube.SelectedValue is int s && s != 0 ? s : null, kod, arama.Text.Trim());

        AracKartlari.Doldur(kartlar, veri, this, "Filtrelere uyan araç bulunamadı.", musteriId);
        sonuc.Text = $"{veri.Rows.Count} araç";
    });
}

internal static class AracKartlari
{
    internal static void Doldur(FlowLayoutPanel alan, DataTable veri, Form pencere, string bosMesaj, int? musteriId = null)
    {
        alan.SuspendLayout();
        try
        {
            foreach (Control eskiKart in alan.Controls.Cast<Control>().ToArray())
                eskiKart.Dispose();

            // Önce her modelden bir araç göster, aynı modelin diğer araçlarını sonraki sıralara al.
            var siraliAraclar = veri.Rows.Cast<DataRow>()
                .GroupBy(satir => (satir.Field<string>("marka_adi"), satir.Field<string>("model_adi")))
                .SelectMany(grup => grup.Select((satir, sira) => (Satir: satir, Sira: sira)))
                .OrderBy(oge => oge.Sira);
            foreach (var oge in siraliAraclar)
                alan.Controls.Add(Kart(oge.Satir, pencere, musteriId));

            if (veri.Rows.Count == 0)
                alan.Controls.Add(FiloArayuzu.Etiket(bosMesaj));

            Boyutlandir(alan);
        }
        finally { alan.ResumeLayout(); }
    }

    internal static void Boyutlandir(FlowLayoutPanel alan)
    {
        int genislik = alan.ClientSize.Width - alan.Padding.Horizontal;
        var fotograflar = alan.Controls.OfType<AracGorseli>().ToArray();
        if (genislik < 1 || fotograflar.Length == 0) return;

        int aralik = Math.Max(12, alan.Font.Height / 2);
        int enDar = Math.Max(220, alan.Font.Height * 11);
        int sutun = Math.Clamp((genislik + aralik) / (enDar + aralik), 1, Math.Min(4, fotograflar.Length));
        int kutu = Math.Min(enDar * 2, (genislik + aralik) / sutun - aralik);
        var boyut = new Size(kutu, Math.Max(1, (int)Math.Round(kutu * 0.625)));
        alan.SuspendLayout();
        try
        {
            for (int i = 0; i < fotograflar.Length; i++)
            {
                var foto = fotograflar[i];
                foto.Margin = new Padding(0, 0, (i + 1) % sutun == 0 ? 0 : aralik, aralik);
                foto.Size = boyut;
            }
        }
        finally { alan.ResumeLayout(); }
    }

    internal static AracGorseli Kart(DataRow satir, Form pencere, int? musteriId = null)
    {
        string ad = AracAdi(satir);
        var foto = new AracGorseli(GorselAdresi(satir), $"{ad}, {satir["plaka"]} – araç detayları");
        foto.Click += (_, _) =>
        {
            using var detay = new Form();
            DetayiKur(detay, satir, ad, musteriId);
            detay.ShowDialog(pencere);
        };
        return foto;
    }

    private static void DetayiKur(Form detay, DataRow satir, string ad, int? musteriId)
    {
        FiloArayuzu.Pencere(detay, "Araç detayları", 810, 625);
        var kaydirma = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(16) };
        var govde = new TableLayoutPanel
        {
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Dock = DockStyle.Top,
            BackColor = Color.White, Padding = new Padding(14), ColumnCount = 2
        };
        govde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 37F));
        govde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 63F));

        var kapak = new TableLayoutPanel
        {
            AutoSize = true, Dock = DockStyle.Top, ColumnCount = 2,
            BackColor = ArayuzTema.Zemin, Padding = new Padding(14), Margin = new Padding(0, 0, 0, 12)
        };
        kapak.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 57));
        kapak.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43));
        var gorsel = new AracGorseli(GorselAdresi(satir), kapla: true)
        {
            MinimumSize = new Size(0, 215), Dock = DockStyle.Fill, Margin = new Padding(0, 0, 16, 0)
        };
        kapak.Controls.Add(gorsel, 0, 0);

        var ozet = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 1, Padding = new Padding(0, 4, 0, 4)
        };
        ozet.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        var baslik = FiloArayuzu.Etiket(ad, true);
        var fiyat = FiloArayuzu.Etiket(Fiyat(satir), true);
        fiyat.ForeColor = ArayuzTema.Vurgu;
        string? durumKodu = satir.Field<string>("durum");
        var durum = FiloArayuzu.Etiket(DurumAdi(durumKodu));
        durum.BackColor = durumKodu == "MUSAIT" ? Color.FromArgb(224, 246, 234) : ArayuzTema.NotrYuzey;
        durum.ForeColor = durumKodu == "MUSAIT" ? Color.FromArgb(32, 104, 65) : ArayuzTema.Metin;
        durum.Padding = new Padding(8, 4, 8, 4);
        ozet.Controls.Add(baslik);
        ozet.Controls.Add(durum);
        ozet.Controls.Add(fiyat);

        if (musteriId is int kullaniciId && durumKodu == "MUSAIT")
        {
            var kirala = FiloArayuzu.Dugme("Bu aracı kirala", () =>
            {
                using var form = new KiralamaForm(kullaniciId, satir.Field<int>("arac_id"));
                form.ShowDialog(detay);
            }, true);
            ozet.Controls.Add(kirala);
        }
        kapak.Controls.Add(ozet, 1, 0);
        TamSatir(kapak);

        Ozellik("Plaka", Alan(satir, "plaka"));
        Ozellik("Şube", Alan(satir, "sube_adi"));
        Ozellik("Kilometre", satir.Field<int?>("kilometre") is int km ? $"{km:N0} km" : "Belirtilmemiş");
        Ozellik("Kasa tipi", Alan(satir, "kasa_tipi"));
        Ozellik("Yakıt tipi", Alan(satir, "yakit_tipi"));
        Ozellik("Vites tipi", Alan(satir, "vites_tipi"));

        var alt = FiloArayuzu.Akis();
        alt.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        alt.Margin = Padding.Empty;
        alt.Padding = new Padding(0, 8, 0, 0);
        if (GorselAdresi(satir) is Uri adres)
        {
            alt.Controls.Add(FiloArayuzu.Dugme("Görseli aç", () =>
            {
                try { Process.Start(new ProcessStartInfo(AracGorseli.YerelFotografYolu(adres) ?? adres.AbsoluteUri) { UseShellExecute = true }); }
                catch (System.ComponentModel.Win32Exception) { FiloArayuzu.Bilgi(detay, "Görsel açılamadı."); }
            }));
        }
        var kapat = FiloArayuzu.Dugme("Kapat", detay.Close);
        kapat.DialogResult = DialogResult.Cancel;
        detay.CancelButton = kapat;
        alt.Controls.Add(kapat);
        TamSatir(alt);
        kaydirma.Controls.Add(govde);
        detay.Controls.Add(kaydirma);

        void TamSatir(Control kontrol)
        {
            int satirNo = govde.RowCount++;
            govde.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            govde.Controls.Add(kontrol, 0, satirNo);
            govde.SetColumnSpan(kontrol, 2);
        }

        void Ozellik(string etiket, string deger)
        {
            int satirNo = govde.RowCount++;
            govde.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            var alan = FiloArayuzu.Etiket(etiket);
            alan.ForeColor = ArayuzTema.Soluk;
            govde.Controls.Add(alan, 0, satirNo);
            var bilgi = FiloArayuzu.Etiket(deger);
            bilgi.Font = new Font("Segoe UI Semibold", 10F);
            govde.Controls.Add(bilgi, 1, satirNo);
        }
    }

    private static string AracAdi(DataRow satir)
    {
        string[] parcalar = [satir.Field<string>("marka_adi") ?? "", satir.Field<string>("model_adi") ?? ""];
        string ad = string.Join(" ", parcalar.Where(parca => !string.IsNullOrWhiteSpace(parca)));
        return ad.Length > 0 ? ad : "Model bilgisi yok";
    }

    private static string Alan(DataRow satir, string sutun) =>
        satir.Field<string>(sutun) is { Length: > 0 } deger ? deger : "Belirtilmemiş";

    private static string Fiyat(DataRow satir) => $"{satir.Field<decimal>("gunluk_ucret"):N2} ₺ / gün";

    internal static Uri? GorselAdresi(DataRow satir) =>
        Uri.TryCreate(satir.Field<string>("gorsel_url"), UriKind.Absolute, out var adres)
        && adres.Scheme == Uri.UriSchemeHttps && adres.UserInfo.Length == 0 ? adres : null;

    private static string DurumAdi(string? kod) => kod switch
    {
        "MUSAIT" => "Müsait", "KIRADA" => "Kirada", "BAKIMDA" => "Bakımda", _ => "Belirtilmemiş"
    };
}

internal sealed class AracGorseli : Button
{
    private static readonly HttpClient Istemci = new(new HttpClientHandler
    {
        AllowAutoRedirect = false, UseCookies = false
    })
    {
        Timeout = TimeSpan.FromSeconds(8),
        MaxResponseContentBufferSize = 3 * 1024 * 1024
    };

    private readonly CancellationTokenSource iptal = new();
    private readonly Uri? adres;
    private readonly System.Windows.Forms.Timer? animasyon;
    private Bitmap? fotograf;
    private bool uzerinde;
    private bool basili;
    private bool aciliyor;
    private float vurgu;

    private readonly bool kapla;

    internal AracGorseli(Uri? adres, string? detayAdi = null, bool kapla = false)
    {
        this.adres = adres;
        this.kapla = kapla;
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        TabStop = detayAdi is not null;
        AccessibleRole = detayAdi is null ? AccessibleRole.Graphic : AccessibleRole.PushButton;
        AccessibleName = detayAdi ?? "Araç görseli";
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        if (detayAdi is null)
        {
            SetStyle(ControlStyles.Selectable, false);
            return;
        }

        Cursor = Cursors.Hand;
        animasyon = new System.Windows.Forms.Timer { Interval = 15 };
        animasyon.Tick += (_, _) =>
        {
            float hedef = uzerinde ? 1F : 0F;
            vurgu += (hedef - vurgu) * 0.28F;
            if (Math.Abs(hedef - vurgu) < 0.02F)
            {
                vurgu = hedef;
                animasyon.Stop();
            }
            Invalidate();
        };
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        uzerinde = true;
        animasyon?.Start();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        uzerinde = false;
        animasyon?.Start();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        basili = animasyon is not null && e.Button == MouseButtons.Left;
        Invalidate();
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        basili = false;
        Invalidate();
    }

    protected override void OnMouseCaptureChanged(EventArgs e)
    {
        base.OnMouseCaptureChanged(e);
        if (Capture || !basili) return;
        basili = false;
        Invalidate();
    }

    protected override async void OnClick(EventArgs e)
    {
        if (animasyon is null || aciliyor) return;
        aciliyor = true;
        Invalidate();
        try
        {
            // Detay açılmadan önce basma efektinin çizilmesine zaman ver.
            await Task.Delay(95);
            if (!IsDisposed && Enabled) base.OnClick(e);
        }
        finally
        {
            aciliyor = false;
            if (!IsDisposed) Invalidate();
        }
    }

    internal static string? YerelFotografYolu(Uri adres)
    {
        if (adres.Host is not ("upload.wikimedia.org" or "thumb.wikimedia.org")) return null;

        // Örnek filo fotoğrafları internet bağlantısı olmadan da açılır.
        string? dosya = Uri.UnescapeDataString(Path.GetFileName(adres.AbsolutePath)) switch
        {
            "2021_Dacia_Duster_(facelift)-_front_angle_view.jpg" => "dacia-duster.jpg",
            "2019-2021HondaCivicSedan.jpg" => "honda-civic.jpg",
            "2020_Peugeot_208_GT_Line_Front.jpg" or "960px-2020_Peugeot_208_GT_Line_Front.jpg" => "peugeot-208.jpg",
            "2021_Skoda_Octavia_-_silver_grey.jpg" => "skoda-octavia.jpg",
            "2021_Volkswagen_Golf_R_(46643).jpg" => "volkswagen-golf-r.jpg",
            "2022_Dacia_Duster_Extreme_SE_TC2_4X2_Auto.jpg" => "dacia-duster-2.jpg",
            "2019_Honda_Civic_Sedan,_Cleveland_Auto_Show.jpg" => "honda-civic-2.jpg",
            "2020_Peugeot_208_GT_Line_PureTech_1.2_Front.jpg" or "960px-2020_Peugeot_208_GT_Line_PureTech_1.2_Front.jpg" => "peugeot-208-2.jpg",
            "Skoda_Octavia_IV_liftback.jpg" => "skoda-octavia-2.jpg",
            "2021_Volkswagen_Golf_R.jpg" => "volkswagen-golf-r-2.jpg",
            "960px-2022_BMW_X3_xDrive30i_(facelift),_front_12.15.21.jpg" => "bmw-x3.jpg",
            "2020_Toyota_Yaris_Hybrid_E-Four_(Red).jpg" => "toyota-yaris.jpg",
            "960px-2020_Honda_Jazz_SE_i-MMD_CVT_1.5_Front.jpg" => "honda-jazz.jpg",
            "960px-2021_Dacia_Sandero_Stepway_Prestige_TCE_1.0_Front.jpg" => "dacia-sandero-stepway.jpg",
            "960px-VW_Tiguan_II_Facelift_front.jpg" => "volkswagen-tiguan.jpg",
            "2022_Dacia_Duster_Prestige_TCe_-_1333cc_1.3_(130PS)_Petrol_-_Arizona_Orange_-_05-2024,_Front.jpg" or "960px-2022_Dacia_Duster_Prestige_TCe_-_1333cc_1.3_(130PS)_Petrol_-_Arizona_Orange_-_05-2024,_Front.jpg" => "dacia-duster-2.jpg",
            "960px-2019_Honda_Civic_LX_sedan,_front_left.jpg" => "honda-civic-2.jpg",
            "960px-Skoda_Octavia_IV_IMG_3120.jpg" => "skoda-octavia.jpg",
            "960px-2022_Volkswagen_Golf_R_in_Pure_White,_front_left,_2025-04-24.jpg" => "volkswagen-golf-r-2.jpg",
            _ => null
        };
        // Yeni örnek fotoğrafların dosya adı kaynak adresinin yolundan üretilir.
        dosya ??= Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
            System.Text.Encoding.UTF8.GetBytes(Uri.UnescapeDataString(adres.AbsolutePath)))) + ".jpg";

        string yol = Path.Combine(AppContext.BaseDirectory, "AracFotograflari", dosya);
        return File.Exists(yol) ? yol : null;
    }

    protected override async void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        if (adres is null || fotograf is not null) return;

        try
        {
            if (YerelFotografYolu(adres) is string yol)
            {
                using var yerel = File.OpenRead(yol);
                FotografiYukle(yerel);
                return;
            }

            using var yanit = await Istemci.GetAsync(adres, iptal.Token);
            if (!yanit.IsSuccessStatusCode || IsDisposed || Disposing) return;
            using var akis = await yanit.Content.ReadAsStreamAsync(iptal.Token);
            if (IsDisposed || Disposing || fotograf is not null) return;

            FotografiYukle(akis);
        }
        catch (Exception hata) when (hata is HttpRequestException or OperationCanceledException
            or ArgumentException or OutOfMemoryException or IOException)
        {
            // Görsel indirilemezse araç çizimi gösterilmeye devam eder.
        }
    }

    private void FotografiYukle(Stream akis)
    {
        using var kaynak = System.Drawing.Image.FromStream(akis);
        if (kaynak.Width > 4096 || kaynak.Height > 4096) return;
        fotograf = new Bitmap(kaynak);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Parent?.BackColor ?? ArayuzTema.Zemin);
        if (Width < 4 || Height < 4) return;

        bool etkilesimli = animasyon is not null;
        bool basmaEfekti = basili || aciliyor;
        float kenar = etkilesimli ? 3F : 1F;
        var alan = new RectangleF(kenar, kenar, Width - 2 * kenar, Height - 2 * kenar);
        if (basmaEfekti) alan.Inflate(-3F, -3F);
        if (alan.Width <= 0 || alan.Height <= 0) return;

        float cap = Math.Min(Math.Min(alan.Width, alan.Height), Math.Max(18F, Font.Height * 0.9F));
        using var koseler = new GraphicsPath();
        koseler.AddArc(alan.Left, alan.Top, cap, cap, 180, 90);
        koseler.AddArc(alan.Right - cap, alan.Top, cap, cap, 270, 90);
        koseler.AddArc(alan.Right - cap, alan.Bottom - cap, cap, cap, 0, 90);
        koseler.AddArc(alan.Left, alan.Bottom - cap, cap, cap, 90, 90);
        koseler.CloseFigure();

        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var zemin = new SolidBrush(ArayuzTema.NotrYuzey);
        g.FillPath(zemin, koseler);
        var onceki = g.Save();
        g.SetClip(koseler, CombineMode.Intersect);
        if (fotograf is null)
        {
            ArayuzTema.GorselBoyama(this, e);
        }
        else
        {
            float x = alan.Width / fotograf.Width;
            float y = alan.Height / fotograf.Height;
            float olcek = etkilesimli || kapla ? Math.Max(x, y) * (1F + vurgu * 0.045F) : Math.Min(x, y);
            float genislik = fotograf.Width * olcek;
            float yukseklik = fotograf.Height * olcek;
            var hedef = new RectangleF(alan.X + (alan.Width - genislik) / 2,
                alan.Y + (alan.Height - yukseklik) / 2, genislik, yukseklik);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawImage(fotograf, hedef);
        }

        if (basmaEfekti || vurgu > 0)
        {
            using var perde = new SolidBrush(Color.FromArgb(basmaEfekti ? 82 : (int)(28 * vurgu), ArayuzTema.Metin));
            g.FillRectangle(perde, alan);
        }
        if (etkilesimli && (vurgu > 0 || Focused))
            AcmaIsareti(g, alan);
        g.Restore(onceki);

        if (etkilesimli)
        {
            using var kalem = new Pen(Focused || vurgu > 0.5 ? ArayuzTema.Vurgu
                : Color.FromArgb((int)(80 + 130 * vurgu), ArayuzTema.Cizgi), Focused ? 3F : 1.5F);
            g.DrawPath(kalem, koseler);
        }
    }

    private void AcmaIsareti(Graphics g, RectangleF alan)
    {
        float boy = Math.Min(Font.Height * 1.45F, Math.Min(alan.Width, alan.Height) / 3F);
        float sag = alan.Right - boy * 0.3F;
        float alt = alan.Bottom - boy * 0.3F;
        int opaklik = Focused ? 255 : (int)(255 * vurgu);
        using var disk = new SolidBrush(Color.FromArgb((int)(230 * (opaklik / 255F)), ArayuzTema.VurguKoyu));
        using var ok = new Pen(Color.FromArgb(opaklik, Color.White), Math.Max(1.5F, boy / 17F))
        {
            StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round
        };
        g.FillEllipse(disk, sag - boy, alt - boy, boy, boy);
        float ortaX = sag - boy / 2F;
        float ortaY = alt - boy / 2F;
        float uc = boy * 0.16F;
        g.DrawLine(ok, ortaX - uc, ortaY + uc, ortaX + uc, ortaY - uc);
        g.DrawLines(ok, [new PointF(ortaX - uc, ortaY - uc),
            new PointF(ortaX + uc, ortaY - uc), new PointF(ortaX + uc, ortaY + uc)]);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && !IsDisposed)
        {
            animasyon?.Dispose();
            iptal.Cancel();
            iptal.Dispose();
            fotograf?.Dispose();
            fotograf = null;
        }
        base.Dispose(disposing);
    }
}

internal sealed class FiloRaporlari : Form
{
    // Raporlar yalnızca filo verilerini okur. JOIN ve GROUP BY dağılımı çıkarır.
    internal const string OzetSql = """
        SELECT COUNT(*) AS "Toplam araç",
               COUNT(*) FILTER (WHERE durum='MUSAIT') AS "Müsait",
               COUNT(*) FILTER (WHERE durum='KIRADA') AS "Kirada",
               COUNT(*) FILTER (WHERE durum='BAKIMDA') AS "Bakımda"
        FROM public.araclar;
        """;

    internal const string SubeSql = """
        SELECT COALESCE(s.sube_adi, 'Şubesi yok') AS "Şube", COUNT(a.arac_id) AS "Araç sayısı"
        FROM public.subeler s FULL JOIN public.araclar a USING (sube_id)
        GROUP BY s.sube_id, s.sube_adi ORDER BY COUNT(a.arac_id) DESC, s.sube_adi;
        """;

    internal const string MarkaSql = """
        SELECT COALESCE(b.marka_adi, 'Markası yok') AS "Marka", COUNT(a.arac_id) AS "Araç sayısı"
        FROM public.araclar a LEFT JOIN public.modeller m USING (model_id)
        FULL JOIN public.markalar b ON b.marka_id=m.marka_id
        GROUP BY b.marka_id, b.marka_adi ORDER BY COUNT(a.arac_id) DESC, b.marka_adi;
        """;

    private readonly DataGridView ozet = FiloArayuzu.Tablo();
    private readonly DataGridView subeler = FiloArayuzu.Tablo();
    private readonly DataGridView markalar = FiloArayuzu.Tablo();

    internal FiloRaporlari()
    {
        FiloArayuzu.Pencere(this, "Filo raporları", 850, 560);
        var sekmeler = new TabControl { Dock = DockStyle.Fill };
        Ekle("Filo özeti", ozet);
        Ekle("Şubelere göre", subeler);
        Ekle("Markalara göre", markalar);
        var ust = FiloArayuzu.Akis();
        ust.Dock = DockStyle.Top;
        ust.Controls.Add(FiloArayuzu.Etiket("Filo raporları", true));
        ust.Controls.Add(FiloArayuzu.Dugme("Yenile", Yenile));
        Controls.Add(sekmeler);
        Controls.Add(ust);
        Shown += (_, _) => Yenile();

        void Ekle(string ad, Control tablo)
        {
            var sayfa = new TabPage(ad);
            sayfa.Controls.Add(tablo);
            sekmeler.TabPages.Add(sayfa);
        }
    }

    private void Yenile() => FiloArayuzu.Islem(this, () =>
    {
        ozet.DataSource = DbHelper.GetDataTable(OzetSql);
        subeler.DataSource = DbHelper.GetDataTable(SubeSql);
        markalar.DataSource = DbHelper.GetDataTable(MarkaSql);
    });
}
