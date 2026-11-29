using System.Data;
using System.Diagnostics;

namespace AracKiralamaOtomasyonu;

internal sealed class AracVitrini : Form
{
    private readonly ComboBox marka = new() { Width = 124, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox sube = new() { Width = 144, DropDownWidth = 210, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox durum = new() { Width = 116, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox arama = new() { Width = 155, PlaceholderText = "Marka, model veya plaka", MaxLength = 100, AccessibleName = "Ara" };
    private readonly FlowLayoutPanel kartlar = new() { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(18) };
    private readonly Label sonuc = FiloArayuzu.Etiket("");

    internal AracVitrini()
    {
        FiloArayuzu.Pencere(this, "Araç vitrini", 1080, 650);
        var filtre = FiloArayuzu.Akis();
        filtre.Dock = DockStyle.Top;
        filtre.BackColor = Color.White;
        filtre.Padding = new Padding(18, 10, 18, 10);
        filtre.Controls.AddRange([FiloArayuzu.Etiket("Marka"), marka, FiloArayuzu.Etiket("Şube"), sube,
            FiloArayuzu.Etiket("Durum"), durum, FiloArayuzu.Etiket("Ara"), arama,
            FiloArayuzu.Dugme("Filtrele", Yenile, true), FiloArayuzu.Dugme("Temizle", Temizle)]);
        durum.Items.AddRange(["Tümü", "Müsait", "Kirada", "Bakımda"]);
        durum.SelectedIndex = 0;
        AcceptButton = filtre.Controls.OfType<Button>().First();
        var ust = FiloArayuzu.Akis();
        ust.Dock = DockStyle.Top;
        ust.Padding = new Padding(18, 9, 18, 8);
        ust.Controls.Add(FiloArayuzu.Etiket("Araç vitrini", true));
        sonuc.Margin = new Padding(8, 17, 0, 0);
        sonuc.ForeColor = ArayuzTema.Soluk;
        ust.Controls.Add(sonuc);
        Controls.Add(kartlar);
        Controls.Add(filtre);
        Controls.Add(ust);
        Shown += (_, _) => FiloArayuzu.Islem(this, () =>
        {
            FiloArayuzu.Bagla(marka, TumunuEkle(FiloVeri.Markalar()));
            FiloArayuzu.Bagla(sube, TumunuEkle(FiloVeri.Subeler()));
            Yenile();
        });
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

        // Filtre değişince önceki kartları ve kaynaklarını serbest bırak.
        kartlar.SuspendLayout();
        try
        {
            foreach (Control eskiKart in kartlar.Controls.Cast<Control>().ToArray()) eskiKart.Dispose();
            foreach (DataRow satir in veri.Rows) kartlar.Controls.Add(Kart(satir));
            if (veri.Rows.Count == 0)
                kartlar.Controls.Add(FiloArayuzu.Etiket("Filtrelere uyan araç bulunamadı."));
            sonuc.Text = $"{veri.Rows.Count} araç";
        }
        finally { kartlar.ResumeLayout(); }
    });

    private FlowLayoutPanel Kart(DataRow satir)
    {
        var kart = new FlowLayoutPanel
        {
            Width = 302, Height = 313, Padding = new Padding(12), Margin = new Padding(8),
            BackColor = Color.White, FlowDirection = FlowDirection.TopDown, WrapContents = false
        };
        kart.Controls.Add(new AracCizimi
        {
            Size = new Size(272, 101), BackColor = ArayuzTema.Lacivert, Margin = new Padding(3, 3, 3, 6)
        });
        string baslik = string.Join(" ", new[] { satir.Field<string>("marka_adi"), satir.Field<string>("model_adi") }
            .Where(deger => !string.IsNullOrWhiteSpace(deger)));
        var ad = FiloArayuzu.Etiket(baslik.Length == 0 ? "Model bilgisi yok" : baslik, true);
        ad.Font = new Font("Segoe UI Semibold", 14F);
        ad.AutoSize = false;
        ad.AutoEllipsis = true;
        ad.Size = new Size(272, 27);
        ad.Margin = new Padding(3, 6, 3, 0);
        kart.Controls.Add(ad);
        string? durumKodu = satir.Field<string>("durum");
        var durumEtiketi = KartSatiri($"{satir["plaka"]}  |  {DurumAdi(durumKodu)}");
        durumEtiketi.ForeColor = durumKodu == "MUSAIT" ? ArayuzTema.Yesil : ArayuzTema.Soluk;
        kart.Controls.Add(durumEtiketi);
        kart.Controls.Add(KartSatiri(satir.Field<string>("sube_adi") ?? "Şube belirtilmemiş"));
        string ozellikler = $"{satir["kasa_tipi"]}  {satir["yakit_tipi"]}  {satir["vites_tipi"]}".Trim();
        if (ozellikler.Length > 0) kart.Controls.Add(KartSatiri(ozellikler));
        var fiyat = KartSatiri($"{satir.Field<decimal>("gunluk_ucret"):N2} ₺ / gün");
        fiyat.Font = new Font("Segoe UI Semibold", 12F);
        fiyat.Height = 27;
        fiyat.ForeColor = ArayuzTema.Lacivert;
        kart.Controls.Add(fiyat);
        if (Uri.TryCreate(satir.Field<string>("gorsel_url"), UriKind.Absolute, out var adres)
            && adres.Scheme == Uri.UriSchemeHttps && adres.UserInfo.Length == 0)
        {
            kart.Controls.Add(FiloArayuzu.Dugme("Görseli aç", () =>
            {
                try { Process.Start(new ProcessStartInfo(adres.AbsoluteUri) { UseShellExecute = true }); }
                catch (System.ComponentModel.Win32Exception) { FiloArayuzu.Bilgi(this, "Görsel açılamadı."); }
            }));
        }
        return kart;
    }

    private static Label KartSatiri(string metin) => new()
    {
        Text = metin, AutoEllipsis = true, Size = new Size(272, 21), Margin = new Padding(3, 2, 3, 0),
        ForeColor = ArayuzTema.Soluk
    };

    private static string DurumAdi(string? kod) => kod switch
    {
        "MUSAIT" => "Müsait", "KIRADA" => "Kirada", "BAKIMDA" => "Bakımda", _ => "Belirtilmemiş"
    };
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
