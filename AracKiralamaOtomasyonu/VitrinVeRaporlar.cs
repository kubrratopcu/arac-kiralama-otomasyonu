using System.Data;
using System.Drawing.Drawing2D;

namespace AracKiralamaOtomasyonu;

internal sealed record VitrinSecimi(DateOnly Alis, DateOnly Teslim, int? TeslimSubesi);

internal sealed class AracVitrini : Form
{
    private readonly ComboBox alisSubesi = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox teslimSubesi = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly DateTimePicker alisTarihi = new() { Format = DateTimePickerFormat.Short };
    private readonly DateTimePicker teslimTarihi = new() { Format = DateTimePickerFormat.Short };
    private readonly ComboBox marka = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox vites = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox kasa = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox durum = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox arama = new() { PlaceholderText = "Marka, model veya plaka", MaxLength = 100 };
    private readonly Label sonuc = FiloArayuzu.Etiket("Araçlar yükleniyor…", true);
    private readonly TableLayoutPanel kartlar = Yatay(50, 50);
    private readonly Panel kaydirma = new() { AutoScroll = true, Dock = DockStyle.Fill };
    private bool gorselKontroluBekliyor;
    private const int SayfaBoyutu = 8;
    private readonly int? musteriId;
    private readonly Button dahaFazla;
    private readonly CancellationTokenSource pencereIptali = new();
    private CancellationTokenSource? aramaIptali;
    private DataTable? sonucVerisi;
    private VitrinSecimi? sonSecim;
    private int gosterilen;
    private bool filtrelerHazir;

    internal AracVitrini(int? baslangicSubesi = null) : this(baslangicSubesi, null) { }

    internal AracVitrini(int? baslangicSubesi, int? musteriId)
    {
        this.musteriId = musteriId;
        Disposed += KaynaklariBirak;
        void KaynaklariBirak(object? sender, EventArgs e)
        {
            Disposed -= KaynaklariBirak;
            var devamEden = aramaIptali;
            aramaIptali = null;
            devamEden?.Cancel();
            pencereIptali.Cancel();
            pencereIptali.Dispose();
            sonucVerisi?.Dispose();
        }
        FiloArayuzu.Pencere(this, "Araç vitrini", 1170, 760);
        MinimumSize = new Size(790, 520);
        alisTarihi.MinDate = teslimTarihi.MinDate = DateTime.Today;
        alisTarihi.Value = DateTime.Today;
        teslimTarihi.Value = DateTime.Today.AddDays(1);
        alisTarihi.ValueChanged += (_, _) =>
        {
            if (teslimTarihi.Value.Date <= alisTarihi.Value.Date)
                teslimTarihi.Value = alisTarihi.Value.Date.AddDays(1);
        };

        var sayfa = Dikey();
        sayfa.Dock = DockStyle.None;
        sayfa.Anchor = AnchorStyles.Top;

        var baslik = (YuzeyKarti)Yatay(true, 100);
        baslik.BackColor = ArayuzTema.Grafit;
        baslik.Kapak = true;
        baslik.Padding = new Padding(24, 20, 24, 18);
        baslik.Margin = new Padding(0, 0, 0, 10);
        var vitrinBasligi = FiloArayuzu.Etiket("Ankara araç kiralama", true);
        vitrinBasligi.ForeColor = Color.White;
        vitrinBasligi.BackColor = Color.Transparent;
        vitrinBasligi.Font = new Font("Segoe UI Semibold", 24F);
        Satir(baslik, vitrinBasligi);
        var yonerge = FiloArayuzu.Etiket("Alış şubeni ve tarihleri seçerek filodaki araçları karşılaştır.");
        yonerge.ForeColor = ArayuzTema.KoyuPanelMetni;
        yonerge.BackColor = Color.Transparent;
        Satir(baslik, yonerge);
        Satir(sayfa, baslik);

        var plan = Yatay(true, 23, 23, 17, 17, 20);
        plan.BackColor = Color.White;
        plan.Padding = new Padding(14, 12, 8, 12);
        plan.Margin = new Padding(0, 0, 0, 18);
        plan.Controls.Add(Alan("Alış şubesi", alisSubesi), 0, 0);
        plan.Controls.Add(Alan("Teslim şubesi", teslimSubesi), 1, 0);
        plan.Controls.Add(Alan("Alış tarihi", alisTarihi), 2, 0);
        plan.Controls.Add(Alan("Teslim tarihi", teslimTarihi), 3, 0);
        var ara = FiloArayuzu.Dugme("Araç ara", Yenile, true);
        ara.Dock = DockStyle.Bottom;
        ara.Margin = new Padding(4, 0, 6, 8);
        plan.Controls.Add(ara, 4, 0);
        AcceptButton = ara;
        Satir(sayfa, plan);

        var icerik = Yatay(22, 78);
        var filtreler = Yatay(true, 100);
        filtreler.BackColor = Color.White;
        filtreler.Padding = new Padding(14, 10, 12, 14);
        filtreler.Margin = new Padding(0, 0, 14, 0);
        filtreler.Dock = DockStyle.Top;
        Satir(filtreler, FiloArayuzu.Etiket("Filtreler", true));
        Satir(filtreler, Alan("Araç adı veya plaka", arama));
        Satir(filtreler, Alan("Marka", marka));
        Satir(filtreler, Alan("Vites tipi", vites));
        Satir(filtreler, Alan("Kasa tipi", kasa));
        Satir(filtreler, Alan("Araç durumu", durum));
        var sifirla = FiloArayuzu.Dugme("Filtreleri temizle", Temizle);
        sifirla.Margin = new Padding(0, 6, 0, 0);
        Satir(filtreler, sifirla);
        icerik.Controls.Add(filtreler, 0, 0);

        var liste = Dikey();
        sonuc.Margin = new Padding(0, 0, 0, 10);
        Satir(liste, sonuc);
        Satir(liste, kartlar);
        kartlar.ClientSizeChanged += (_, _) => KartSutunlariniAyarla();
        dahaFazla = FiloArayuzu.Dugme("Daha fazla araç göster", SonrakiAraclariGoster);
        dahaFazla.Visible = false;
        Satir(liste, dahaFazla);
        icerik.Controls.Add(liste, 1, 0);
        Satir(sayfa, icerik);
        kaydirma.Controls.Add(sayfa);
        Controls.Add(kaydirma);
        void Boyutlandir()
        {
            int pay = 18 * DeviceDpi / 96;
            int genislik = Math.Max(1, kaydirma.ClientSize.Width - 2 * pay - SystemInformation.VerticalScrollBarWidth);
            int sayfaGenisligi = Math.Min(1210 * DeviceDpi / 96, genislik);
            sayfa.MaximumSize = new Size(sayfaGenisligi, 0);
            sayfa.Width = sayfaGenisligi;
            int x = Math.Max(pay, (kaydirma.ClientSize.Width - sayfa.Width) / 2);
            sayfa.Location = new Point(x, pay + kaydirma.AutoScrollPosition.Y);
        }
        kaydirma.ClientSizeChanged += (_, _) =>
        {
            Boyutlandir();
            GorselKontrolunuPlanla();
        };
        kaydirma.Scroll += (_, _) => GorselKontrolunuPlanla();
        sayfa.LocationChanged += (_, _) => GorselKontrolunuPlanla();
        DpiChanged += (_, _) => Boyutlandir();
        Boyutlandir();

        durum.Items.AddRange(["Müsait", "Tüm durumlar", "Kirada", "Bakımda"]);
        durum.SelectedIndex = 0;
        Shown += async (_, _) =>
        {
            CancellationToken iptal = pencereIptali.Token;
            plan.Enabled = filtreler.Enabled = false;
            AraclariYukle(baslangicSubesi);
            try
            {
                using var secenekler = await FiloVeri.VitrinFiltreleriAsync(iptal);
                if (iptal.IsCancellationRequested || IsDisposed || Disposing) return;

                FiloArayuzu.Bagla(marka, FiltreTablosu(secenekler, "marka", "Tümü"));
                FiloArayuzu.Bagla(alisSubesi, FiltreTablosu(secenekler, "sube", "Tüm şubeler"));
                FiloArayuzu.Bagla(teslimSubesi, FiltreTablosu(secenekler, "sube", "Alış şubesiyle aynı"));
                SecenekleriDoldur(vites, secenekler, "vites");
                SecenekleriDoldur(kasa, secenekler, "kasa");
                if (baslangicSubesi is int id)
                {
                    alisSubesi.SelectedValue = id;
                    if (alisSubesi.SelectedIndex < 0) alisSubesi.SelectedIndex = 0;
                }
                foreach (ComboBox filtre in new[] { marka, vites, kasa, durum })
                    filtre.SelectionChangeCommitted += (_, _) => Yenile();
                filtrelerHazir = true;
                plan.Enabled = filtreler.Enabled = true;
                if (baslangicSubesi.HasValue && SeciliId(alisSubesi) is null) Yenile();
            }
            catch (OperationCanceledException) when (iptal.IsCancellationRequested) { }
            catch (Exception hata) when (hata is Npgsql.NpgsqlException or TypeInitializationException)
            {
                if (!iptal.IsCancellationRequested && !IsDisposed && !Disposing)
                    sonuc.Text = "Filtreler yüklenemedi. Bağlantıyı kontrol edip vitrini yeniden açın.";
            }
        };
    }

    private static TableLayoutPanel Dikey() => Yatay(100);

    private static TableLayoutPanel Yatay(params int[] oranlar) => Yatay(false, oranlar);

    private static TableLayoutPanel Yatay(bool kart, params int[] oranlar)
    {
        TableLayoutPanel duzen = kart ? new YuzeyKarti() : new TableLayoutPanel();
        duzen.AutoSize = true;
        duzen.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        duzen.Dock = DockStyle.Top;
        duzen.ColumnCount = oranlar.Length;
        duzen.RowCount = 0;
        duzen.Margin = Padding.Empty;
        foreach (int oran in oranlar) duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, oran));
        return duzen;
    }

    private static void Satir(TableLayoutPanel duzen, Control kontrol)
    {
        kontrol.Dock = DockStyle.Top;
        int satir = duzen.RowCount++;
        duzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        duzen.Controls.Add(kontrol, 0, satir);
    }

    private static TableLayoutPanel Alan(string ad, Control kontrol)
    {
        var kutu = Dikey();
        kutu.Margin = new Padding(0, 0, 8, 8);
        var etiket = FiloArayuzu.Etiket(ad);
        etiket.ForeColor = ArayuzTema.Soluk;
        etiket.Margin = new Padding(0, 0, 0, 5);
        kontrol.AccessibleName = ad;
        kontrol.Margin = Padding.Empty;
        Satir(kutu, etiket);
        Satir(kutu, kontrol);
        return kutu;
    }

    private static DataTable FiltreTablosu(DataTable kaynak, string tur, string ilkSecenek)
    {
        var tablo = new DataTable();
        tablo.Columns.Add("id", typeof(int));
        tablo.Columns.Add("ad", typeof(string));
        tablo.Rows.Add(0, ilkSecenek);
        foreach (DataRow satir in kaynak.Rows)
            if (satir.Field<string>("tur") == tur) tablo.Rows.Add(satir["id"], satir["ad"]);
        return tablo;
    }

    private static void SecenekleriDoldur(ComboBox kutu, DataTable veri, string tur)
    {
        kutu.Items.Add("Tümü");
        kutu.Items.AddRange(veri.AsEnumerable().Where(satir => satir.Field<string>("tur") == tur)
            .Select(satir => satir.Field<string>("ad")).OfType<string>()
            .Where(deger => deger.Length > 0).Order().ToArray());
        kutu.SelectedIndex = 0;
    }

    private void Temizle()
    {
        foreach (ComboBox filtre in new[] { marka, vites, kasa, durum })
            filtre.SelectedIndex = 0;
        arama.Clear();
        Yenile();
    }

    private static int? SeciliId(ComboBox kutu) => kutu.SelectedValue is int id && id > 0 ? id : null;
    private static string? SeciliMetin(ComboBox kutu) => kutu.SelectedIndex > 0 ? kutu.SelectedItem as string : null;

    private void Yenile()
    {
        if (filtrelerHazir) AraclariYukle(SeciliId(alisSubesi));
    }

    private async void AraclariYukle(int? alisSubeId)
    {
        if (IsDisposed || Disposing) return;
        if (teslimTarihi.Value.Date <= alisTarihi.Value.Date)
        {
            FiloArayuzu.Bilgi(this, "Teslim tarihi alış tarihinden sonra olmalı.");
            return;
        }

        var oncekiArama = aramaIptali;
        using var aramaIslemi = new CancellationTokenSource();
        aramaIptali = aramaIslemi;
        oncekiArama?.Cancel();
        CancellationToken iptal = aramaIslemi.Token;
        sonuc.Text = "Araçlar yükleniyor…";
        kartlar.Enabled = dahaFazla.Enabled = false;
        DataTable? veri = null;
        try
        {
            var secim = new VitrinSecimi(DateOnly.FromDateTime(alisTarihi.Value),
                DateOnly.FromDateTime(teslimTarihi.Value), SeciliId(teslimSubesi));
            string? kod = durum.SelectedIndex switch { 0 => "MUSAIT", 2 => "KIRADA", 3 => "BAKIMDA", _ => null };
            veri = await FiloVeri.VitrinAraclariAsync(SeciliId(marka), alisSubeId, kod,
                arama.Text.Trim(), SeciliMetin(vites), SeciliMetin(kasa), secim, iptal);
            await this.InvokeAsync(() =>
            {
                if (iptal.IsCancellationRequested || IsDisposed || Disposing) return;
                var yeniVeri = veri!;
                veri = null;
                SonuclariGoster(yeniVeri, secim);
            }, iptal);
        }
        catch (OperationCanceledException) when (iptal.IsCancellationRequested) { }
        catch (InvalidOperationException) when (iptal.IsCancellationRequested || IsDisposed || Disposing) { }
        catch (Exception hata) when (hata is Npgsql.NpgsqlException or TypeInitializationException)
        {
            await AramaArayuzunuGuncelleAsync(() =>
            {
                if (!iptal.IsCancellationRequested)
                    sonuc.Text = sonucVerisi is null ? "Araçlar yüklenemedi. Tekrar araç arayın."
                        : "Liste yenilenemedi. Önceki sonuçlar gösteriliyor.";
            });
        }
        finally
        {
            veri?.Dispose();
            await AramaArayuzunuGuncelleAsync(() =>
            {
                if (aramaIptali != aramaIslemi) return;
                aramaIptali = null;
                kartlar.Enabled = dahaFazla.Enabled = true;
            });
        }
    }

    private async Task AramaArayuzunuGuncelleAsync(Action eylem)
    {
        if (IsDisposed || Disposing || !IsHandleCreated) return;
        try { await this.InvokeAsync(eylem); }
        catch (InvalidOperationException) when (IsDisposed || Disposing || !IsHandleCreated) { }
    }

    private void SonuclariGoster(DataTable veri, VitrinSecimi secim)
    {
        kartlar.SuspendLayout();
        try
        {
            foreach (Control eski in kartlar.Controls.Cast<Control>().ToArray()) eski.Dispose();
            sonucVerisi?.Dispose();
            sonucVerisi = veri;
            sonSecim = secim;
            gosterilen = 0;
            kartlar.RowStyles.Clear();
            kartlar.RowCount = 0;
            if (veri.Rows.Count == 0)
            {
                var bos = FiloArayuzu.Etiket("Bu şube, tarih veya filtrelere uyan araç bulunamadı.");
                Satir(kartlar, bos);
                kartlar.SetColumnSpan(bos, kartlar.ColumnCount);
            }
            SonrakiAraclariGoster();
        }
        finally { kartlar.ResumeLayout(); }
    }

    private void SonrakiAraclariGoster()
    {
        if (sonucVerisi is null || sonSecim is null) return;

        int toplam = sonucVerisi.Rows.Count;
        int bitis = Math.Min(gosterilen + SayfaBoyutu, toplam);
        kartlar.SuspendLayout();
        try
        {
            while (gosterilen < bitis)
            {
                int sutun = gosterilen % kartlar.ColumnCount;
                int satir = gosterilen / kartlar.ColumnCount;
                if (sutun == 0)
                {
                    kartlar.RowCount++;
                    kartlar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                }
                kartlar.Controls.Add(SonucKarti(sonucVerisi.Rows[gosterilen], sonSecim), sutun, satir);
                gosterilen++;
            }
        }
        finally { kartlar.ResumeLayout(); }

        GorselKontrolunuPlanla();
        dahaFazla.Visible = gosterilen < toplam;
        sonuc.Text = gosterilen < toplam
            ? $"{toplam} araç bulundu · {gosterilen} gösteriliyor"
            : $"{toplam} araç bulundu";
    }

    private void GorselKontrolunuPlanla()
    {
        if (gorselKontroluBekliyor || !IsHandleCreated || IsDisposed || Disposing) return;
        gorselKontroluBekliyor = true;
        BeginInvoke(() =>
        {
            gorselKontroluBekliyor = false;
            if (IsDisposed || Disposing) return;

            Rectangle gorunen = kaydirma.RectangleToScreen(kaydirma.ClientRectangle);
            gorunen.Inflate(0, LogicalToDeviceUnits(160));
            foreach (Control kart in kartlar.Controls)
                foreach (var fotograf in kart.Controls.OfType<AracGorseli>())
                    if (gorunen.IntersectsWith(fotograf.RectangleToScreen(fotograf.ClientRectangle)))
                        fotograf.YuklemeyiBaslat();
        });
    }

    private void KartSutunlariniAyarla()
    {
        if (kartlar.ClientSize.Width <= 0) return;
        int hedef = kartlar.ClientSize.Width >= LogicalToDeviceUnits(930) ? 3
            : kartlar.ClientSize.Width >= LogicalToDeviceUnits(540) ? 2 : 1;
        if (kartlar.ColumnCount == hedef) return;

        kartlar.SuspendLayout();
        try
        {
            kartlar.ColumnCount = hedef;
            kartlar.ColumnStyles.Clear();
            for (int i = 0; i < hedef; i++)
                kartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / hedef));

            if (sonucVerisi?.Rows.Count == 0 && kartlar.Controls.Count == 1)
            {
                kartlar.SetColumnSpan(kartlar.Controls[0], hedef);
                return;
            }

            for (int i = 0; i < kartlar.Controls.Count; i++)
                kartlar.SetCellPosition(kartlar.Controls[i], new TableLayoutPanelCellPosition(i % hedef, i / hedef));
            kartlar.RowCount = (kartlar.Controls.Count + hedef - 1) / hedef;
            kartlar.RowStyles.Clear();
            for (int i = 0; i < kartlar.RowCount; i++)
                kartlar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        }
        finally { kartlar.ResumeLayout(); }
        GorselKontrolunuPlanla();
    }

    private Control SonucKarti(DataRow satir, VitrinSecimi secim)
    {
        var kart = Yatay(true, 100);
        kart.Dock = DockStyle.Fill;
        kart.BackColor = Color.White;
        kart.Padding = new Padding(12);
        kart.Margin = new Padding(0, 0, 10, 12);
        var resim = AracKartlari.Kart(satir, this, musteriId, secim, Yenile, gorunurkenYukle: true);
        resim.Height = LogicalToDeviceUnits(154);
        resim.Margin = new Padding(0, 0, 0, 4);
        Satir(kart, resim);

        var ust = Yatay(66, 34);
        var ad = FiloArayuzu.Etiket(AracKartlari.AracAdi(satir), true);
        ad.Font = new Font("Segoe UI Semibold", 14F);
        ad.Dock = DockStyle.Top;
        ust.Controls.Add(ad, 0, 0);
        string? kod = satir.Field<string>("durum");
        var durumEtiketi = FiloArayuzu.Etiket(AracKartlari.DurumAdi(kod));
        durumEtiketi.ForeColor = kod == "MUSAIT" ? Color.FromArgb(31, 99, 64) : ArayuzTema.Soluk;
        durumEtiketi.BackColor = kod == "MUSAIT" ? Color.FromArgb(228, 246, 235) : ArayuzTema.NotrYuzey;
        durumEtiketi.Padding = new Padding(4, 2, 4, 2);
        durumEtiketi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        ust.Controls.Add(durumEtiketi, 1, 0);
        Satir(kart, ust);

        var ozellikler = FiloArayuzu.Etiket(string.Join(" · ", new[] { "yakit_tipi", "vites_tipi", "kasa_tipi" }
            .Select(sutun => satir.Field<string>(sutun)).Where(metin => !string.IsNullOrWhiteSpace(metin))));
        Satir(kart, ozellikler);
        var sube = FiloArayuzu.Etiket(satir.Field<string>("sube_adi") ?? "Şube belirtilmemiş");
        sube.ForeColor = ArayuzTema.Soluk;
        Satir(kart, sube);

        var fiyat = Dikey();
        fiyat.BackColor = ArayuzTema.NotrYuzey;
        fiyat.Padding = new Padding(6, 0, 6, 4);
        int gun = secim.Teslim.DayNumber - secim.Alis.DayNumber;
        var tutar = FiloArayuzu.Etiket($"{satir.Field<decimal>("gunluk_ucret") * gun:N2} ₺", true);
        tutar.ForeColor = ArayuzTema.VurguKoyu;
        tutar.Font = new Font("Segoe UI Semibold", 16F);
        Satir(fiyat, tutar);
        var donem = FiloArayuzu.Etiket($"{gun} gün · {satir.Field<decimal>("gunluk_ucret"):N2} ₺ / gün");
        donem.ForeColor = ArayuzTema.Soluk;
        Satir(fiyat, donem);
        Satir(kart, fiyat);
        var incele = FiloArayuzu.Dugme("Aracı incele", () => AracKartlari.DetayiAc(this, satir, musteriId, secim, Yenile, resim), true);
        incele.Margin = new Padding(0, 8, 0, 0);
        Satir(kart, incele);
        return kart;
    }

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

    internal static AracGorseli Kart(DataRow satir, Form pencere, int? musteriId = null, VitrinSecimi? secim = null, Action? kiralandi = null,
        bool gorunurkenYukle = false)
    {
        var foto = new AracGorseli(GorselAdresi(satir), $"{AracAdi(satir)}, {satir["plaka"]} – araç detayları")
        {
            GorunurkenYukle = gorunurkenYukle
        };
        foto.Click += (_, _) => DetayiAc(pencere, satir, musteriId, secim, kiralandi, foto);
        return foto;
    }

    internal static void DetayiAc(Form pencere, DataRow satir, int? musteriId, VitrinSecimi? secim, Action? kiralandi = null,
        AracGorseli? kaynak = null)
    {
        using var detay = new Form();
        var gorsel = DetayiKur(detay, satir, AracAdi(satir), musteriId, secim);
        if (kaynak is not null) gorsel.FotografiDevral(kaynak);
        if (detay.ShowDialog(pencere) == DialogResult.OK) kiralandi?.Invoke();
    }

    private static AracGorseli DetayiKur(Form detay, DataRow satir, string ad, int? musteriId, VitrinSecimi? secim)
    {
        FiloArayuzu.Pencere(detay, "Araç detayları", 940, 700);
        detay.Load += (_, _) =>
        {
            var alan = Screen.FromControl(detay).WorkingArea;
            detay.MinimumSize = new Size(Math.Min(detay.LogicalToDeviceUnits(640), alan.Width),
                Math.Min(detay.LogicalToDeviceUnits(470), alan.Height));
            detay.Size = new Size(Math.Min(detay.LogicalToDeviceUnits(940), alan.Width),
                Math.Min(detay.LogicalToDeviceUnits(700), alan.Height));
        };
        var kaydirma = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(16) };
        var govde = new YuzeyKarti
        {
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Dock = DockStyle.Top,
            BackColor = Color.White, Padding = new Padding(16), ColumnCount = 2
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
        var adres = GorselAdresi(satir);
        var gorsel = AracGorseli.Onizleme(adres, ad);
        gorsel.MinimumSize = new Size(0, 250);
        gorsel.Margin = new Padding(0, 0, 16, 0);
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
        if (secim is not null)
        {
            int gun = secim.Teslim.DayNumber - secim.Alis.DayNumber;
            var toplam = FiloArayuzu.Etiket($"{gun} gün için {satir.Field<decimal>("gunluk_ucret") * gun:N2} ₺");
            toplam.ForeColor = ArayuzTema.Soluk;
            ozet.Controls.Add(toplam);
        }

        if (musteriId is int kullaniciId && durumKodu == "MUSAIT")
        {
            var kirala = FiloArayuzu.Dugme("Bu aracı kirala", () =>
            {
                using var form = new KiralamaForm(kullaniciId, satir.Field<int>("arac_id"), secim);
                if (form.ShowDialog(detay) == DialogResult.OK)
                    detay.DialogResult = DialogResult.OK;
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
        if (adres is not null)
            alt.Controls.Add(FiloArayuzu.Dugme("Fotoğrafı büyüt", () => gorsel.Buyut(ad)));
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

        return gorsel;
    }

    internal static string AracAdi(DataRow satir)
    {
        string[] parcalar = [satir.Field<string>("marka_adi") ?? "", satir.Field<string>("model_adi") ?? ""];
        string ad = string.Join(" ", parcalar.Where(parca => !string.IsNullOrWhiteSpace(parca)));
        return ad.Length > 0 ? ad : "Model bilgisi yok";
    }

    private static string Alan(DataRow satir, string sutun) =>
        satir.Field<string>(sutun) is { Length: > 0 } deger ? deger : "Belirtilmemiş";

    private static string Fiyat(DataRow satir) => $"{satir.Field<decimal>("gunluk_ucret"):N2} ₺ / gün";

    internal static Uri? GorselAdresi(DataRow satir)
    {
        // Eski kurulumlarda iki örnek araç yanlış fotoğrafla kaydedilmişti.
        string? gorsel = (satir.Field<string>("plaka"), satir.Field<string>("gorsel_url")) switch
        {
            ("06 ABC 101", "https://images.unsplash.com/photo-1621007947382-bb3c3994e3fb?w=500") =>
                "https://upload.wikimedia.org/wikipedia/commons/8/88/Renault_Clio_V_%2848049695191%29.jpg",
            ("06 XYZ 202", "https://images.unsplash.com/photo-1549317661-bd32c8ce0db2?w=500") =>
                "https://upload.wikimedia.org/wikipedia/commons/e/e6/Fiat_Tipo_Sedan_F.jpg",
            (_, var url) => url
        };
        return Uri.TryCreate(gorsel, UriKind.Absolute, out var adres)
            && adres.Scheme == Uri.UriSchemeHttps && adres.UserInfo.Length == 0 ? adres : null;
    }

    internal static string DurumAdi(string? kod) => kod switch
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
    private readonly bool etkilesimli;
    private Bitmap? fotograf;
    private Bitmap? cizimFotografi;
    private bool fotografYuklemeBasladi;
    [System.ComponentModel.DefaultValue(false)]
    internal bool GorunurkenYukle { get; init; }
    private bool uzerinde;
    private bool basili;
    private bool aciliyor;

    private readonly bool kapla;

    internal AracGorseli(Uri? adres, string? detayAdi = null, bool kapla = false)
    {
        this.adres = adres;
        this.kapla = kapla;
        etkilesimli = detayAdi is not null;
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
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        uzerinde = true;
        if (etkilesimli) Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        uzerinde = false;
        if (etkilesimli) Invalidate();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        basili = etkilesimli && e.Button == MouseButtons.Left;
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

    protected override void OnClick(EventArgs e)
    {
        if (!etkilesimli || aciliyor) return;
        aciliyor = true;
        Invalidate();
        try
        {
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
            "Renault_Clio_V_(48049695191).jpg" => "renault-clio.jpg",
            "Fiat_Tipo_Sedan_F.jpg" => "fiat-egea.jpg",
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

    private bool TamFotograf { get; init; }
    private event EventHandler? FotografYuklemeTamamlandi;
    private Form? fotografPenceresi;

    internal static AracGorseli Onizleme(Uri? adres, string baslik)
    {
        var sonuc = new AracGorseli(adres, adres is null ? null : "Fotoğrafı büyüt")
        {
            Dock = DockStyle.Fill, TamFotograf = true
        };
        if (adres is not null) sonuc.Click += (_, _) => sonuc.Buyut(baslik);
        return sonuc;
    }

    internal void Buyut(string baslik)
    {
        if (adres is null || FindForm() is not Form sahibi) return;

        if (fotografPenceresi is { IsDisposed: false } acik)
        {
            acik.Activate();
            return;
        }

        var pencere = new Form { ShowInTaskbar = false };
        fotografPenceresi = pencere;
        pencere.FormClosed += (_, _) => fotografPenceresi = null;
        FiloArayuzu.Pencere(pencere, $"{baslik} — Fotoğraf", 960, 680);
        pencere.BackColor = ArayuzTema.Grafit;
        pencere.Padding = new Padding(14);
        var fotografAlani = new AracGorseli(adres) { Dock = DockStyle.Fill };
        fotografAlani.FotografiDevral(this);
        var durum = FiloArayuzu.Etiket(fotografAlani.fotograf is null ? "Fotoğraf yükleniyor…" : "");
        durum.ForeColor = Color.White;
        fotografAlani.FotografYuklemeTamamlandi += (_, _) =>
            durum.Text = fotografAlani.fotograf is null ? "Fotoğraf yüklenemedi." : "";

        var kapat = FiloArayuzu.Dugme("Kapat", pencere.Close);
        kapat.DialogResult = DialogResult.Cancel;
        pencere.CancelButton = kapat;
        var alt = FiloArayuzu.Akis();
        alt.Dock = DockStyle.Bottom;
        alt.Padding = new Padding(0, 8, 0, 0);
        alt.Controls.AddRange([kapat, durum]);
        pencere.Controls.Add(fotografAlani);
        pencere.Controls.Add(alt);
        pencere.Load += (_, _) =>
        {
            Rectangle alan = Screen.FromControl(sahibi).WorkingArea;
            pencere.Size = new Size(Math.Min(pencere.LogicalToDeviceUnits(1050), alan.Width),
                Math.Min(pencere.LogicalToDeviceUnits(740), alan.Height));
        };
        pencere.Show(sahibi);
    }

    internal void FotografiDevral(AracGorseli kaynak)
    {
        if (fotografYuklemeBasladi || adres != kaynak.adres || kaynak.fotograf is not { } mevcut) return;
        fotograf = (Bitmap)mevcut.Clone();
        fotografYuklemeBasladi = true;
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        if (!GorunurkenYukle) YuklemeyiBaslat();
    }

    internal async void YuklemeyiBaslat()
    {
        if (adres is null || fotografYuklemeBasladi || IsDisposed || Disposing) return;

        fotografYuklemeBasladi = true;
        CancellationToken token = iptal.Token;
        try
        {
            Bitmap? yuklenen = await FotografiYukleAsync(adres, token);
            if (yuklenen is null) return;
            if (token.IsCancellationRequested || IsDisposed || Disposing)
            {
                yuklenen.Dispose();
                return;
            }

            fotograf = yuklenen;
            Invalidate();
        }
        catch (Exception hata) when (hata is HttpRequestException or OperationCanceledException
            or ArgumentException or OutOfMemoryException or IOException or UnauthorizedAccessException
            or System.Runtime.InteropServices.ExternalException)
        {
            // Görsel indirilemezse araç çizimi gösterilmeye devam eder.
        }
        finally
        {
            if (!token.IsCancellationRequested && !IsDisposed && !Disposing)
                FotografYuklemeTamamlandi?.Invoke(this, EventArgs.Empty);
        }
    }

    private static Task<Bitmap?> FotografiYukleAsync(Uri adres, CancellationToken token) =>
        Task.Run(async () =>
        {
            if (YerelFotografYolu(adres) is string yol)
            {
                using var yerel = File.OpenRead(yol);
                return FotografiCoz(yerel);
            }

            using var yanit = await Istemci.GetAsync(adres, token).ConfigureAwait(false);
            if (!yanit.IsSuccessStatusCode) return null;
            using var akis = await yanit.Content.ReadAsStreamAsync(token).ConfigureAwait(false);
            token.ThrowIfCancellationRequested();
            return FotografiCoz(akis);
        }, token);

    private static Bitmap? FotografiCoz(Stream akis)
    {
        using var kaynak = System.Drawing.Image.FromStream(akis);
        return kaynak.Width > 4096 || kaynak.Height > 4096 ? null : new Bitmap(kaynak);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Parent?.BackColor ?? ArayuzTema.Zemin);
        if (Width < 4 || Height < 4) return;

        bool basmaEfekti = basili || aciliyor;
        float kenar = etkilesimli ? 3F : 1F;
        var alan = new RectangleF(kenar, kenar, Width - 2 * kenar, Height - 2 * kenar);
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
            var hedef = Rectangle.Round(alan);
            if (cizimFotografi?.Size != hedef.Size)
                CizimBoyutunuHazirla(hedef.Size);
            g.DrawImageUnscaled(cizimFotografi!, hedef.Location);
        }

        if (etkilesimli && (basmaEfekti || uzerinde))
        {
            using var perde = new SolidBrush(Color.FromArgb(basmaEfekti ? 82 : 24, ArayuzTema.Metin));
            g.FillRectangle(perde, alan);
        }
        if (etkilesimli && (uzerinde || Focused)) AcmaIsareti(g, alan);
        g.Restore(onceki);

        if (etkilesimli)
        {
            using var kalem = new Pen(Focused || uzerinde ? ArayuzTema.Vurgu : Color.FromArgb(100, ArayuzTema.Cizgi), Focused ? 3F : 1.5F);
            g.DrawPath(kalem, koseler);
        }
    }

    private void CizimBoyutunuHazirla(Size boyut)
    {
        var kaynak = fotograf!;
        var yeni = new Bitmap(boyut.Width, boyut.Height);
        using (var g = Graphics.FromImage(yeni))
        {
            g.Clear(ArayuzTema.NotrYuzey);
            g.InterpolationMode = InterpolationMode.HighQualityBilinear;
            float x = (float)boyut.Width / kaynak.Width;
            float y = (float)boyut.Height / kaynak.Height;
            float olcek = !TamFotograf && (etkilesimli || kapla) ? Math.Max(x, y) : Math.Min(x, y);
            float genislik = kaynak.Width * olcek;
            float yukseklik = kaynak.Height * olcek;
            g.DrawImage(kaynak, new RectangleF((boyut.Width - genislik) / 2, (boyut.Height - yukseklik) / 2,
                genislik, yukseklik));
        }

        cizimFotografi?.Dispose();
        cizimFotografi = yeni;
    }

    private void AcmaIsareti(Graphics g, RectangleF alan)
    {
        float boy = Math.Min(Font.Height * 1.45F, Math.Min(alan.Width, alan.Height) / 3F);
        float sag = alan.Right - boy * 0.3F;
        float alt = alan.Bottom - boy * 0.3F;
        const int opaklik = 255;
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
            cizimFotografi?.Dispose();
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
