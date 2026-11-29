using System.Data;

namespace AracKiralamaOtomasyonu;

internal sealed class MarkaYonetimi : Form
{
    private readonly DataGridView liste = FiloArayuzu.Tablo();
    private readonly TextBox ad = new() { MaxLength = 50, Width = 230 };
    private int? seciliId;

    internal MarkaYonetimi()
    {
        FiloArayuzu.Pencere(this, "Marka yönetimi", 760, 480);
        var ust = FiloArayuzu.Akis();
        ust.Dock = DockStyle.Top;
        ust.Controls.AddRange([FiloArayuzu.Etiket("Marka adı"), ad,
            FiloArayuzu.Dugme("Yeni marka", Temizle),
            FiloArayuzu.Dugme("Kaydet", Kaydet, true),
            FiloArayuzu.Dugme("Sil", Sil),
            FiloArayuzu.Dugme("Yenile", Yenile)]);
        liste.CellClick += (_, e) =>
        {
            if (e.RowIndex >= 0 && liste.Rows[e.RowIndex].DataBoundItem is DataRowView satir)
            {
                seciliId = (int)satir["id"];
                ad.Text = (string)satir["ad"];
            }
        };
        Controls.Add(liste);
        Controls.Add(ust);
        Shown += (_, _) => Yenile();
    }

    private void Yenile() => FiloArayuzu.Islem(this, () =>
    {
        liste.DataSource = FiloVeri.Markalar();
        liste.Columns["id"]!.Visible = false;
        liste.Columns["ad"]!.HeaderText = "Marka adı";
        Temizle();
    });

    private void Temizle()
    {
        seciliId = null;
        ad.Clear();
        liste.ClearSelection();
    }

    private void Kaydet()
    {
        string yeniAd = ad.Text.Trim();
        if (yeniAd.Length == 0) { FiloArayuzu.Bilgi(this, "Marka adını gir."); return; }
        FiloArayuzu.Islem(this, () =>
        {
            if (FiloVeri.MarkaKaydet(seciliId, yeniAd) == 0)
                FiloArayuzu.Bilgi(this, "Marka artık listede yok.");
            Yenile();
        });
    }

    private void Sil()
    {
        if (seciliId is not int id) { FiloArayuzu.Bilgi(this, "Listeden bir marka seç."); return; }
        if (MessageBox.Show(this, $"“{ad.Text}” markası silinsin mi?", Text,
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        FiloArayuzu.Islem(this, () =>
        {
            if (!FiloVeri.MarkaSil(id))
                FiloArayuzu.Bilgi(this, "Marka bulunamadı veya markaya bağlı model var.");
            Yenile();
        });
    }
}

internal sealed class AracYonetimi : Form
{
    private readonly DataGridView liste = FiloArayuzu.Tablo();
    private readonly ComboBox model = new() { Width = 195, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox sube = new() { Width = 195, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox durum = new() { Width = 115, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox plaka = new() { Width = 135, MaxLength = 20 };
    private readonly NumericUpDown ucret = new() { Width = 135, Maximum = 99999999.99m, DecimalPlaces = 2, ThousandsSeparator = true };
    private readonly NumericUpDown km = new() { Width = 135, Maximum = int.MaxValue, ThousandsSeparator = true };
    private readonly TextBox gorsel = new() { Width = 240, MaxLength = 255 };
    private int? seciliId;

    internal AracYonetimi()
    {
        FiloArayuzu.Pencere(this, "Araç yönetimi", 1080, 680);
        durum.Items.AddRange(["MUSAIT", "BAKIMDA", "KIRADA"]);

        var alanlar = FiloArayuzu.Akis();
        alanlar.Dock = DockStyle.Top;
        Alan(alanlar, "Plaka", plaka);
        Alan(alanlar, "Marka ve model", model);
        Alan(alanlar, "Şube", sube);
        Alan(alanlar, "Günlük ücret (₺)", ucret);
        Alan(alanlar, "Kilometre", km);
        Alan(alanlar, "Durum", durum);
        Alan(alanlar, "Görsel bağlantısı (isteğe bağlı)", gorsel);

        var eylemler = FiloArayuzu.Akis();
        eylemler.Dock = DockStyle.Bottom;
        eylemler.Controls.AddRange([FiloArayuzu.Dugme("Yeni araç", Temizle),
            FiloArayuzu.Dugme("Kaydet", Kaydet, true), FiloArayuzu.Dugme("Sil", Sil),
            FiloArayuzu.Dugme("Yenile", Yenile)]);

        liste.CellClick += (_, e) =>
        {
            if (e.RowIndex >= 0 && liste.Rows[e.RowIndex].DataBoundItem is DataRowView satir)
                Sec(satir.Row);
        };
        Controls.Add(liste);
        Controls.Add(alanlar);
        Controls.Add(eylemler);
        Shown += (_, _) => Yenile();
        Temizle();
    }

    private static void Alan(FlowLayoutPanel ust, string baslik, Control kontrol)
    {
        var grup = new FlowLayoutPanel { AutoSize = true, WrapContents = false, FlowDirection = FlowDirection.TopDown };
        grup.Controls.Add(FiloArayuzu.Etiket(baslik));
        grup.Controls.Add(kontrol);
        ust.Controls.Add(grup);
    }

    private void Yenile() => FiloArayuzu.Islem(this, () =>
    {
        FiloArayuzu.Bagla(model, FiloVeri.Modeller());
        FiloArayuzu.Bagla(sube, FiloVeri.Subeler());
        liste.DataSource = FiloVeri.Araclar();
        string[] sutunlar = ["plaka", "marka_adi", "model_adi", "sube_adi", "gunluk_ucret", "kilometre", "durum"];
        string[] basliklar = ["Plaka", "Marka", "Model", "Şube", "Günlük ücret", "Kilometre", "Durum"];
        foreach (DataGridViewColumn sutun in liste.Columns)
            sutun.Visible = sutunlar.Contains(sutun.Name);
        for (int i = 0; i < sutunlar.Length; i++)
            liste.Columns[sutunlar[i]]!.HeaderText = basliklar[i];
        liste.Columns["gunluk_ucret"]!.DefaultCellStyle.Format = "N2";
        Temizle();
    });

    private void Sec(DataRow satir)
    {
        seciliId = satir.Field<int>("arac_id");
        model.SelectedIndex = -1;
        sube.SelectedIndex = -1;
        if (satir.Field<int?>("model_id") is int modelId) model.SelectedValue = modelId;
        if (satir.Field<int?>("sube_id") is int subeId) sube.SelectedValue = subeId;
        plaka.Text = satir.Field<string>("plaka");
        ucret.Value = Math.Clamp(satir.Field<decimal>("gunluk_ucret"), ucret.Minimum, ucret.Maximum);
        km.Value = Math.Clamp(satir.Field<int?>("kilometre") ?? 0, km.Minimum, km.Maximum);
        gorsel.Text = satir.Field<string>("gorsel_url") ?? "";
        durum.SelectedItem = satir.Field<string>("durum") ?? "MUSAIT";
        durum.Enabled = !Equals(durum.SelectedItem, "KIRADA");
    }

    private void Temizle()
    {
        seciliId = null;
        liste.ClearSelection();
        model.SelectedIndex = -1;
        sube.SelectedIndex = -1;
        plaka.Clear();
        ucret.Value = 0;
        km.Value = 0;
        gorsel.Clear();
        durum.Enabled = true;
        durum.SelectedItem = "MUSAIT";
    }

    private void Kaydet()
    {
        string plakaDegeri = plaka.Text.Trim().ToUpperInvariant();
        string url = gorsel.Text.Trim();
        if (model.SelectedValue is not int modelId || sube.SelectedValue is not int subeId
            || plakaDegeri.Length == 0 || ucret.Value <= 0 || durum.SelectedItem is not string durumDegeri)
        {
            FiloArayuzu.Bilgi(this, "Model, şube, plaka ve pozitif bir günlük ücret gerekli.");
            return;
        }
        if (durumDegeri == "KIRADA" && durum.Enabled)
        {
            FiloArayuzu.Bilgi(this, "Kirada durumu aktif kiralama ile otomatik belirlenir.");
            return;
        }
        if (url.Length > 0 && (!Uri.TryCreate(url, UriKind.Absolute, out var adres) || adres.Scheme != Uri.UriSchemeHttps))
        {
            FiloArayuzu.Bilgi(this, "Görsel bağlantısı HTTPS adresi olmalı.");
            return;
        }

        FiloArayuzu.Islem(this, () =>
        {
            if (FiloVeri.AracKaydet(seciliId, modelId, subeId, plakaDegeri, ucret.Value,
                (int)km.Value, url.Length == 0 ? null : url, durumDegeri) == 0)
                FiloArayuzu.Bilgi(this, "Araç artık listede yok.");
            Yenile();
        });
    }

    private void Sil()
    {
        if (seciliId is not int id) { FiloArayuzu.Bilgi(this, "Listeden bir araç seç."); return; }
        if (MessageBox.Show(this, "Seçili araç silinsin mi?", Text,
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        FiloArayuzu.Islem(this, () =>
        {
            if (!FiloVeri.AracSil(id))
                FiloArayuzu.Bilgi(this, "Araç bulunamadı veya araca ait kiralama geçmişi var.");
            Yenile();
        });
    }
}
