using System.Globalization;

namespace AracKiralamaOtomasyonu;

internal static class ModulArayuzu
{
    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    internal static void Kur(Form form, string baslik, string aciklama, Control? alanlar,
        FlowLayoutPanel islemler, DataGridView? tablo = null)
    {
        // Tasarımcıdaki girişleri ve düğmeleri taşı. Veri bağlantıları ve olayları korunur.
        tablo?.Parent?.Controls.Remove(tablo);
        foreach (var kontrol in form.Controls.Cast<Control>().ToArray())
            kontrol.Dispose();

        FiloArayuzu.Pencere(form, baslik, tablo == null ? 770 : 1000, tablo == null ? 550 : 660);
        var sayfa = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, Margin = Padding.Empty };
        sayfa.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        sayfa.Padding = new Padding(16, 14, 16, 12);

        var ust = (YuzeyKarti)Bolum(kart: true);
        ust.BackColor = ArayuzTema.Grafit;
        ust.Kapak = true;
        ust.Padding = new Padding(24, 14, 24, 16);
        var baslikEtiketi = FiloArayuzu.Etiket(baslik, true);
        baslikEtiketi.ForeColor = Color.White;
        baslikEtiketi.BackColor = Color.Transparent;
        baslikEtiketi.Margin = new Padding(0, 0, 0, 6);
        Satir(ust, baslikEtiketi);
        var yonerge = FiloArayuzu.Etiket(aciklama);
        yonerge.ForeColor = ArayuzTema.KoyuPanelMetni;
        yonerge.BackColor = Color.Transparent;
        yonerge.Margin = Padding.Empty;
        Satir(ust, yonerge);
        ust.ClientSizeChanged += (_, _) =>
            yonerge.MaximumSize = new Size(Math.Max(1, ust.ClientSize.Width - ust.Padding.Horizontal), 0);
        Satir(sayfa, ust);

        var kart = Bolum(kart: true);
        kart.BackColor = Color.White;
        kart.Padding = new Padding(16);
        if (alanlar != null) Satir(kart, alanlar);
        Satir(kart, islemler);

        var icerik = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 14, 0, 0), Margin = Padding.Empty };
        kart.Dock = DockStyle.Top;
        if (tablo == null)
        {
            icerik.AutoScroll = true;
        }
        else
        {
            var listeAlani = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 12, 0, 0) };
            listeAlani.Controls.Add(TabloKarti(tablo));
            icerik.Controls.Add(listeAlani);
        }
        icerik.Controls.Add(kart);
        Satir(sayfa, icerik, true);

        form.Controls.Add(sayfa);
    }

    internal static void KiralamaKur(Form form, Control alanlar, Control fotograf,
        Label ucretDokumu, Label toplam, FlowLayoutPanel islemler)
    {
        toplam.Parent?.Controls.Remove(toplam);
        foreach (var kontrol in form.Controls.Cast<Control>().ToArray())
            kontrol.Dispose();

        FiloArayuzu.Pencere(form, "Araç kirala", 940, 550);
        var zemin = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
        var sayfa = Bolum();
        sayfa.Dock = DockStyle.None;
        sayfa.Anchor = AnchorStyles.Top;

        var ust = (YuzeyKarti)Bolum(kart: true);
        ust.BackColor = ArayuzTema.Grafit;
        ust.Kapak = true;
        ust.Margin = new Padding(0, 0, 0, 16);
        ust.Padding = new Padding(20, 12, 20, 14);
        var baslik = FiloArayuzu.Etiket("Araç kirala", true);
        baslik.Margin = new Padding(0, 0, 0, 4);
        baslik.ForeColor = Color.White;
        baslik.BackColor = Color.Transparent;
        var aciklama = FiloArayuzu.Etiket("Alış ve teslim bilgilerinizi seçin.");
        aciklama.ForeColor = ArayuzTema.KoyuPanelMetni;
        aciklama.BackColor = Color.Transparent;
        aciklama.Margin = Padding.Empty;
        Satir(ust, baslik);
        Satir(ust, aciklama);
        Satir(sayfa, ust);

        var kolonlar = Bolum();
        kolonlar.ColumnCount = 2;
        kolonlar.ColumnStyles[0].Width = 63;
        kolonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 37));
        kolonlar.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var sol = Bolum(kart: true);
        sol.BackColor = Color.White;
        sol.Margin = new Padding(0, 0, 14, 0);
        sol.Padding = new Padding(18);
        var alanBasligi = FiloArayuzu.Etiket("Kiralama bilgileri", true);
        alanBasligi.Margin = new Padding(0, 0, 0, 12);
        Satir(sol, alanBasligi);
        Satir(sol, alanlar);
        Satir(sol, islemler);
        kolonlar.Controls.Add(sol, 0, 0);

        var sag = Bolum(kart: true);
        sag.BackColor = ArayuzTema.SecimZemini;
        sag.Padding = new Padding(18);
        var ozetBasligi = FiloArayuzu.Etiket("Ücret özeti", true);
        ozetBasligi.Margin = new Padding(0, 0, 0, 10);
        Satir(sag, ozetBasligi);
        Satir(sag, fotograf);
        Satir(sag, ucretDokumu);
        Satir(sag, toplam);
        sag.ClientSizeChanged += (_, _) =>
        {
            int genislik = Math.Max(1, sag.ClientSize.Width - sag.Padding.Horizontal);
            ucretDokumu.MaximumSize = new Size(genislik, 0);
            toplam.MaximumSize = new Size(genislik, 0);
        };
        kolonlar.Controls.Add(sag, 1, 0);
        Satir(sayfa, kolonlar);

        zemin.Controls.Add(sayfa);
        form.Controls.Add(zemin);
        void Boyutlandir()
        {
            int kenar = 20 * form.DeviceDpi / 96;
            int genislik = Math.Max(1, zemin.ClientSize.Width - 2 * kenar - SystemInformation.VerticalScrollBarWidth);
            sayfa.Width = Math.Min(1000 * form.DeviceDpi / 96, genislik);
            sayfa.Location = new Point(Math.Max(kenar, (zemin.ClientSize.Width - sayfa.Width) / 2), kenar);
        }
        zemin.ClientSizeChanged += (_, _) => Boyutlandir();
        form.DpiChanged += (_, _) => Boyutlandir();
        Boyutlandir();
    }

    internal static TableLayoutPanel Alanlar(params (Label Etiket, Control Alan)[] alanlar) =>
        Alanlar(false, alanlar);

    internal static TableLayoutPanel Alanlar(bool ilkAlanTamSatir, params (Label Etiket, Control Alan)[] alanlar)
    {
        var duzen = Bolum();
        duzen.ColumnCount = 2;
        duzen.ColumnStyles[0].Width = 50;
        duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        for (int i = 0; i < alanlar.Length; i++)
        {
            var (etiket, alan) = alanlar[i];
            var kutu = Bolum();
            kutu.Margin = new Padding(0, 0, 14, 10);
            etiket.ForeColor = ArayuzTema.Metin;
            etiket.Margin = new Padding(0, 0, 0, 5);
            alan.AccessibleName = etiket.Text;
            alan.Margin = Padding.Empty;
            alan.ForeColor = ArayuzTema.Metin;
            alan.BackColor = ArayuzTema.Zemin;
            if (alan is TextBox metin) metin.BorderStyle = BorderStyle.FixedSingle;
            Satir(kutu, etiket);
            Satir(kutu, alan);
            int konum = i + (ilkAlanTamSatir ? 1 : 0);
            bool tamSatir = ilkAlanTamSatir && i == 0;
            if (tamSatir || konum % 2 == 0) duzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            duzen.Controls.Add(kutu, tamSatir ? 0 : konum % 2, konum / 2);
            if (tamSatir) duzen.SetColumnSpan(kutu, 2);
        }
        return duzen;
    }

    internal static FlowLayoutPanel Islemler(Button anaDugme, params Button[] digerleri)
    {
        var satir = FiloArayuzu.Akis();
        satir.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        satir.Dock = DockStyle.Fill;
        satir.Padding = Padding.Empty;
        satir.Margin = Padding.Empty;
        foreach (Button dugme in new[] { anaDugme }.Concat(digerleri))
        {
            ArayuzTema.Dugme(dugme, dugme == anaDugme);
            dugme.AutoSize = true;
            dugme.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            dugme.MinimumSize = new Size(96, 36);
            dugme.Padding = new Padding(10, 0, 10, 0);
            dugme.Margin = new Padding(0, 0, 8, 4);
            satir.Controls.Add(dugme);
        }
        return satir;
    }

    internal static Panel TabloKarti(DataGridView tablo)
    {
        FiloArayuzu.TabloyuBicimlendir(tablo);
        var bos = FiloArayuzu.Etiket("Henüz gösterilecek kayıt yok.");
        bos.ForeColor = ArayuzTema.Soluk;
        bos.Dock = DockStyle.Top;
        bos.Padding = new Padding(12, 8, 12, 8);

        var kart = new Panel { BackColor = Color.White, Padding = new Padding(1), Dock = DockStyle.Fill };
        kart.Controls.Add(tablo);
        kart.Controls.Add(bos);
        tablo.DataBindingComplete += (_, _) =>
        {
            bos.Visible = tablo.Rows.Count == 0;
            foreach (DataGridViewColumn sutun in tablo.Columns)
            {
                sutun.HeaderText = sutun.Name switch
                {
                    "kiralama_id" => "Kiralama no",
                    "model_id" => "Model no",
                    "marka_id" => "Marka no",
                    "sube_id" => "Şube no",
                    "kullanici_id" => "Müşteri no",
                    "ad_soyad" => "Müşteri",
                    "marka_adi" => "Marka",
                    "model_adi" => "Model",
                    "sube_adi" => "Şube",
                    "kasa_tipi" => "Kasa tipi",
                    "yakit_tipi" => "Yakıt",
                    "vites_tipi" => "Vites",
                    "alis_tarihi" => "Alış tarihi",
                    "teslim_tarihi" => "Teslim tarihi",
                    "toplam_ucret" => "Toplam ücret",
                    "toplam_gelir" => "Toplam gelir",
                    "kiralama_durumu" => "Durum",
                    "kiralama_sayisi" or "toplam_kiralama" => "Kiralama sayısı",
                    _ => Turkce.TextInfo.ToTitleCase(sutun.Name.Replace('_', ' '))
                };
                if (sutun.Name is "toplam_ucret" or "toplam_gelir")
                {
                    sutun.DefaultCellStyle.FormatProvider = Turkce;
                    sutun.DefaultCellStyle.Format = "C2";
                    sutun.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (sutun.Name is "alis_tarihi" or "teslim_tarihi")
                    sutun.DefaultCellStyle.Format = "dd.MM.yyyy";
                int tercih = sutun.GetPreferredWidth(DataGridViewAutoSizeColumnMode.DisplayedCells, true);
                int olcekliUstSinir = 144 * tablo.DeviceDpi / 96;
                sutun.MinimumWidth = Math.Clamp(tercih, 56, olcekliUstSinir);
                sutun.FillWeight = sutun.MinimumWidth;
            }
        };
        tablo.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 ||
                tablo.Columns[e.ColumnIndex].Name != "kiralama_durumu" || e.Value is not string kod)
                return;

            (string ad, Color zemin, Color metin) durum = kod switch
            {
                "ONAY_BEKLIYOR" => ("Onay bekliyor", ArayuzTema.SecimZemini, ArayuzTema.VurguKoyu),
                "AKTIF" => ("Aktif", Color.FromArgb(223, 237, 247), Color.FromArgb(38, 83, 112)),
                "TAMAMLANDI" => ("Tamamlandı", Color.FromArgb(230, 242, 229), Color.FromArgb(43, 86, 53)),
                "IPTAL" => ("İptal", Color.FromArgb(247, 232, 230), Color.FromArgb(128, 52, 47)),
                _ => (kod, ArayuzTema.Zemin, ArayuzTema.Metin)
            };
            e.Value = durum.ad;
            e.CellStyle!.BackColor = durum.zemin;
            e.CellStyle.ForeColor = durum.metin;
            e.FormattingApplied = true;
        };
        return kart;
    }

    private static TableLayoutPanel Bolum(bool kart = false)
    {
        TableLayoutPanel bolum = kart ? new YuzeyKarti() : new TableLayoutPanel();
        bolum.AutoSize = true;
        bolum.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        bolum.Dock = DockStyle.Fill;
        bolum.Margin = Padding.Empty;
        bolum.ColumnCount = 1;
        bolum.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        return bolum;
    }

    private static void Satir(TableLayoutPanel alan, Control kontrol, bool doldur = false)
    {
        kontrol.Dock = DockStyle.Fill;
        int satir = alan.RowCount++;
        kontrol.TabIndex = satir;
        alan.RowStyles.Add(doldur ? new RowStyle(SizeType.Percent, 100) : new RowStyle(SizeType.AutoSize));
        alan.Controls.Add(kontrol, 0, satir);
    }
}
