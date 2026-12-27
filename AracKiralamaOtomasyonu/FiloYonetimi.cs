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
    private readonly TextBox arama = new() { PlaceholderText = "Plaka, marka veya model ara", Width = 250, MaxLength = 80 };
    private readonly Label sonuc = FiloArayuzu.Etiket("");
    private readonly Button duzenle;
    private readonly Button sil;
    private DataTable? araclar;
    private bool listeYukleniyor;

    internal AracYonetimi()
    {
        FiloArayuzu.Pencere(this, "Araç yönetimi", 1060, 640);
        Padding = new Padding(18);
        liste.AutoGenerateColumns = false;
        Sutun("plaka", "Plaka", 90);
        Sutun("marka_adi", "Marka", 85);
        Sutun("model_adi", "Model", 105);
        Sutun("sube_adi", "Şube", 160);
        Sutun("gunluk_ucret", "Günlük ücret", 100, "N2");
        Sutun("kilometre", "Kilometre", 85, "N0");
        Sutun("durum", "Durum", 75);
        liste.CellFormatting += (_, e) =>
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == liste.Columns["durum"]!.Index && e.Value is string kod)
            {
                e.Value = AracDuzenleyici.DurumAdi(kod);
                e.FormattingApplied = true;
            }
        };
        liste.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0) DuzenleyiciyiAc(liste.Rows[e.RowIndex].DataBoundItem as DataRowView);
        };

        var ust = FiloArayuzu.Akis();
        ust.Dock = DockStyle.Top;
        ust.Padding = new Padding(0, 0, 0, 8);
        ust.Controls.AddRange([FiloArayuzu.Dugme("＋ Araç ekle", () => DuzenleyiciyiAc(null), true),
            arama, FiloArayuzu.Dugme("Yenile", Yenile), sonuc]);
        duzenle = FiloArayuzu.Dugme("Seçili aracı düzenle", () =>
        {
            if (SeciliArac is { } secili) DuzenleyiciyiAc(secili);
        });
        sil = FiloArayuzu.Dugme("Seçili aracı sil", Sil);
        var alt = FiloArayuzu.Akis();
        alt.Dock = DockStyle.Bottom;
        alt.Padding = new Padding(0, 8, 0, 0);
        alt.Controls.AddRange([duzenle, sil]);
        Controls.Add(liste);
        Controls.Add(alt);
        Controls.Add(ust);

        arama.TextChanged += (_, _) => Filtrele();
        liste.SelectionChanged += (_, _) => SecimiGuncelle();
        Shown += (_, _) => Yenile();
        Disposed += (_, _) => araclar?.Dispose();
        SecimiGuncelle();
    }

    private DataRowView? SeciliArac => liste.SelectedRows.Count == 1
        ? liste.SelectedRows[0].DataBoundItem as DataRowView : null;

    private void Sutun(string alan, string baslik, float pay, string? bicim = null)
    {
        var sutun = new DataGridViewTextBoxColumn
        {
            Name = alan, DataPropertyName = alan, HeaderText = baslik, FillWeight = pay,
            MinimumWidth = 58, SortMode = DataGridViewColumnSortMode.Automatic
        };
        if (bicim is not null) sutun.DefaultCellStyle.Format = bicim;
        liste.Columns.Add(sutun);
    }

    private async void Yenile()
    {
        if (listeYukleniyor || IsDisposed || Disposing) return;
        listeYukleniyor = true;
        sonuc.Text = "Araçlar yükleniyor…";
        try
        {
            using var veri = await FiloVeri.AraclarAsync(CancellationToken.None);
            if (IsDisposed || Disposing) return;
            await this.InvokeAsync(() =>
            {
                if (IsDisposed || Disposing) return;
                var onceki = araclar;
                araclar = veri.Copy();
                liste.DataSource = araclar.DefaultView;
                onceki?.Dispose();
                Filtrele();
            });
        }
        catch (InvalidOperationException) when (IsDisposed || Disposing) { }
        catch (Exception hata) when (hata is Npgsql.NpgsqlException or TypeInitializationException)
        {
            if (!IsDisposed && !Disposing)
                await this.InvokeAsync(() => sonuc.Text = "Araç listesi yüklenemedi. Yenile ile tekrar deneyin.");
        }
        finally { listeYukleniyor = false; }
    }

    private void Filtrele()
    {
        if (araclar is null) return;
        string metin = string.Concat(arama.Text.Trim().Select(c => c switch
        {
            '\'' => "''", '[' => "[[]", ']' => "[]]", '%' => "[%]", '*' => "[*]", _ => c.ToString()
        }));
        araclar.DefaultView.RowFilter = metin.Length == 0 ? "" :
            $"plaka LIKE '%{metin}%' OR marka_adi + ' ' + model_adi LIKE '%{metin}%'";
        sonuc.Text = $"{araclar.DefaultView.Count} araç";
        liste.ClearSelection();
        SecimiGuncelle();
    }

    private void SecimiGuncelle() => duzenle.Enabled = sil.Enabled = SeciliArac is not null;

    private void DuzenleyiciyiAc(DataRowView? secili)
    {
        using var pencere = new AracDuzenleyici(secili?.Row);
        if (pencere.ShowDialog(this) != DialogResult.OK) return;
        arama.Clear();
        Yenile();
    }

    private void Sil()
    {
        if (SeciliArac is not { } arac) return;
        int id = arac.Row.Field<int>("arac_id");
        string plaka = arac.Row.Field<string>("plaka")!;
        if (MessageBox.Show(this, $"{plaka} plakalı araç silinsin mi?", Text,
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        FiloArayuzu.Islem(this, () =>
        {
            if (!FiloVeri.AracSil(id))
                FiloArayuzu.Bilgi(this, "Araç bulunamadı veya araca ait kiralama geçmişi var.");
            Yenile();
        });
    }
}

internal sealed class AracDuzenleyici : Form
{
    private readonly ComboBox model = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox sube = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox durum = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox plaka = new() { MaxLength = 20, CharacterCasing = CharacterCasing.Upper, PlaceholderText = "Örn. 06 ABC 123" };
    private readonly NumericUpDown ucret = new() { Maximum = 99999999.99m, DecimalPlaces = 2, ThousandsSeparator = true };
    private readonly NumericUpDown km = new() { Maximum = int.MaxValue, ThousandsSeparator = true };
    private readonly TextBox gorsel = new() { MaxLength = 255, PlaceholderText = "https://" };
    private readonly Label hata = FiloArayuzu.Etiket("");
    private readonly int? aracId;
    private readonly string? mevcutDurum;

    internal AracDuzenleyici(DataRow? arac = null)
    {
        aracId = arac?.Field<int>("arac_id");
        mevcutDurum = arac?.Field<string>("durum");
        string baslik = arac is null ? "Yeni araç ekle" : "Aracı düzenle";
        FiloArayuzu.Pencere(this, baslik, 1080, 680);
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = true;
        MinimizeBox = false;
        Padding = new Padding(18);
        model.MaxDropDownItems = sube.MaxDropDownItems = 12;
        model.IntegralHeight = sube.IntegralHeight = false;
        model.DropDownHeight = sube.DropDownHeight = 240;

        var kaydirma = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
        var sayfa = new TableLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 1 };
        sayfa.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        var ust = Kart(1);
        ust.BackColor = ArayuzTema.Grafit;
        ust.Kapak = true;
        ust.Margin = new Padding(0, 0, 0, 16);
        var baslikEtiketi = FiloArayuzu.Etiket(baslik, true);
        baslikEtiketi.ForeColor = Color.White;
        baslikEtiketi.BackColor = Color.Transparent;
        ust.Controls.Add(baslikEtiketi, 0, 0);
        sayfa.Controls.Add(ust, 0, 0);

        var kolonlar = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2, Margin = Padding.Empty };
        kolonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
        kolonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
        sayfa.Controls.Add(kolonlar, 0, 1);

        var bilgiler = Kart(2);
        bilgiler.Margin = new Padding(0, 0, 12, 0);
        var bilgiBasligi = FiloArayuzu.Etiket("Araç bilgileri", true);
        bilgiler.Controls.Add(bilgiBasligi, 0, 0);
        bilgiler.SetColumnSpan(bilgiBasligi, 2);
        Alan(bilgiler, model, "Marka ve model *", 0, 1, 2);
        Alan(bilgiler, plaka, "Plaka *", 0, 2);
        Alan(bilgiler, sube, "Şube *", 1, 2);
        Alan(bilgiler, ucret, "Günlük ücret (₺) *", 0, 3);
        Alan(bilgiler, km, "Kilometre", 1, 3);
        Alan(bilgiler, durum, "Durum", 0, 4, 2);
        kolonlar.Controls.Add(bilgiler, 0, 0);

        var fotografKarti = Kart(1);
        fotografKarti.Controls.Add(FiloArayuzu.Etiket("Araç fotoğrafı", true), 0, 0);
        var onizleme = new Panel { Dock = DockStyle.Top, Height = 150, BackColor = ArayuzTema.NotrYuzey, Margin = new Padding(0, 8, 0, 6), TabStop = false };
        fotografKarti.Controls.Add(onizleme, 0, 1);
        Alan(fotografKarti, gorsel, "Fotoğraf bağlantısı (isteğe bağlı)", 0, 2);
        void ResmiGoster(Uri? adres)
        {
            foreach (Control eski in onizleme.Controls.Cast<Control>().ToArray()) eski.Dispose();
            onizleme.Controls.Add(adres is null ? new AracCizimi { Dock = DockStyle.Fill }
                : AracGorseli.Onizleme(adres, model.Text.Length > 0 ? model.Text : "Araç"));
        }
        var onizle = FiloArayuzu.Dugme("Fotoğrafı önizle", () =>
        {
            if (GorselAdresi(gorsel.Text) is not Uri adres)
            {
                hata.Text = "Önizleme için geçerli bir HTTPS fotoğraf bağlantısı girin.";
                gorsel.Focus();
                return;
            }
            hata.Text = "";
            ResmiGoster(adres);
        });
        fotografKarti.Controls.Add(onizle, 0, 3);
        kolonlar.Controls.Add(fotografKarti, 1, 0);

        var kaydet = FiloArayuzu.Dugme(arac is null ? "Aracı ekle" : "Değişiklikleri kaydet", Kaydet, true);
        kaydet.Enabled = false;
        var vazgec = FiloArayuzu.Dugme("Vazgeç", Close);
        vazgec.DialogResult = DialogResult.Cancel;
        CancelButton = vazgec;
        AcceptButton = kaydet;
        var eylemler = FiloArayuzu.Akis();
        eylemler.FlowDirection = FlowDirection.RightToLeft;
        eylemler.Dock = DockStyle.Fill;
        eylemler.Padding = Padding.Empty;
        eylemler.Controls.AddRange([kaydet, vazgec]);
        var alt = Kart(1);
        alt.Dock = DockStyle.Bottom;
        alt.Margin = Padding.Empty;
        alt.Padding = new Padding(12, 6, 12, 6);
        hata.ForeColor = Color.Firebrick;
        hata.Visible = false;
        hata.TextChanged += (_, _) => hata.Visible = hata.Text.Length > 0;
        alt.Controls.Add(hata, 0, 0);
        alt.Controls.Add(eylemler, 0, 1);

        sayfa.Anchor = AnchorStyles.Top;
        kaydirma.Controls.Add(sayfa);
        Controls.Add(kaydirma);
        Controls.Add(alt);
        void Boyutlandir()
        {
            int aralik = LogicalToDeviceUnits(10);
            int genislik = Math.Max(1, kaydirma.ClientSize.Width - SystemInformation.VerticalScrollBarWidth);
            sayfa.Width = Math.Min(LogicalToDeviceUnits(1080), genislik);
            sayfa.Location = new Point(Math.Max(0, (kaydirma.ClientSize.Width - sayfa.Width) / 2),
                aralik + kaydirma.AutoScrollPosition.Y);
        }
        kaydirma.ClientSizeChanged += (_, _) => Boyutlandir();
        DpiChanged += (_, _) => Boyutlandir();
        Load += (_, _) =>
        {
            var calismaAlani = Screen.FromControl(this).WorkingArea;
            MinimumSize = new Size(Math.Min(LogicalToDeviceUnits(700), calismaAlani.Width),
                Math.Min(LogicalToDeviceUnits(470), calismaAlani.Height));
            Size = new Size(Math.Min(LogicalToDeviceUnits(1110), calismaAlani.Width),
                Math.Min(LogicalToDeviceUnits(690), calismaAlani.Height));
            CenterToParent();
            onizleme.Height = LogicalToDeviceUnits(150);
            Boyutlandir();
        };
        durum.Items.AddRange([DurumAdi("MUSAIT"), DurumAdi("BAKIMDA")]);
        if (mevcutDurum == "KIRADA") durum.Items.Add(DurumAdi("KIRADA"));
        durum.SelectedItem = DurumAdi(mevcutDurum ?? "MUSAIT");
        durum.Enabled = mevcutDurum != "KIRADA";
        plaka.Text = arac?.Field<string>("plaka") ?? "";
        ucret.Value = Math.Clamp(arac?.Field<decimal>("gunluk_ucret") ?? 0, ucret.Minimum, ucret.Maximum);
        km.Value = Math.Clamp(arac?.Field<int?>("kilometre") ?? 0, km.Minimum, km.Maximum);
        gorsel.Text = arac?.Field<string>("gorsel_url") ?? "";
        ResmiGoster(GorselAdresi(gorsel.Text));
        gorsel.TextChanged += (_, _) => ResmiGoster(null);

        Shown += async (_, _) =>
        {
            kaydet.Text = "Model ve şubeler yükleniyor…";
            try
            {
                using var modeller = await FiloVeri.ModellerAsync(CancellationToken.None);
                using var subeler = await FiloVeri.SubelerAsync(CancellationToken.None);
                if (IsDisposed || Disposing) return;

                await this.InvokeAsync(() =>
                {
                    if (IsDisposed || Disposing) return;
                    FiloArayuzu.Bagla(model, modeller.Copy());
                    FiloArayuzu.Bagla(sube, subeler.Copy());
                    model.SelectedIndex = model.Items.Count == 1 ? 0 : -1;
                    sube.SelectedIndex = sube.Items.Count == 1 ? 0 : -1;
                    if (arac?.Field<int?>("model_id") is int modelId) model.SelectedValue = modelId;
                    if (arac?.Field<int?>("sube_id") is int subeId) sube.SelectedValue = subeId;
                    kaydet.Text = arac is null ? "Aracı ekle" : "Değişiklikleri kaydet";
                    kaydet.Enabled = model.Items.Count > 0 && sube.Items.Count > 0;
                    if (!kaydet.Enabled)
                        hata.Text = "Önce Model yönetimi ve Şube yönetiminden eksik kaydı ekleyin.";
                });
            }
            catch (InvalidOperationException) when (IsDisposed || Disposing) { }
            catch (Exception e) when (e is Npgsql.NpgsqlException or TypeInitializationException)
            {
                if (!IsDisposed && !Disposing)
                    await this.InvokeAsync(() =>
                    {
                        if (IsDisposed || Disposing) return;
                        kaydet.Text = arac is null ? "Aracı ekle" : "Değişiklikleri kaydet";
                        hata.Text = "Model ve şubeler yüklenemedi. Bağlantıyı kontrol edin.";
                    });
            }
        };
        ActiveControl = plaka;
    }

    private static YuzeyKarti Kart(int sutunSayisi)
    {
        var kart = new YuzeyKarti
        {
            Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = sutunSayisi, BackColor = Color.White, Padding = new Padding(16), Margin = Padding.Empty
        };
        for (int i = 0; i < sutunSayisi; i++)
            kart.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / sutunSayisi));
        return kart;
    }

    private static void Alan(TableLayoutPanel kart, Control kontrol, string etiket, int sutun, int satir, int genislik = 1)
    {
        var alan = new TableLayoutPanel
        {
            Dock = DockStyle.Top, AutoSize = true, ColumnCount = 1, Margin = new Padding(4, 0, 4, 9)
        };
        alan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        kontrol.AccessibleName = etiket;
        kontrol.Dock = DockStyle.Top;
        kontrol.BackColor = ArayuzTema.Zemin;
        alan.Controls.Add(FiloArayuzu.Etiket(etiket), 0, 0);
        alan.Controls.Add(kontrol, 0, 1);
        kart.Controls.Add(alan, sutun, satir);
        kart.SetColumnSpan(alan, genislik);
    }

    private static Uri? GorselAdresi(string deger) =>
        Uri.TryCreate(deger.Trim(), UriKind.Absolute, out var adres)
        && adres.Scheme == Uri.UriSchemeHttps && adres.UserInfo.Length == 0 ? adres : null;

    internal static string DurumAdi(string kod) => kod switch
    {
        "MUSAIT" => "Müsait", "BAKIMDA" => "Bakımda", "KIRADA" => "Kirada", _ => kod
    };

    private void Kaydet()
    {
        string plakaDegeri = plaka.Text.Trim().ToUpperInvariant();
        string url = gorsel.Text.Trim();
        void Uyar(string mesaj, Control alan)
        {
            hata.Text = mesaj;
            alan.Focus();
        }

        if (plakaDegeri.Length == 0) { Uyar("Plakayı girin.", plaka); return; }
        if (ucret.Value <= 0) { Uyar("Günlük ücret sıfırdan büyük olmalı.", ucret); return; }
        if (model.SelectedValue is not int modelId) { Uyar("Marka ve model seçin.", model); return; }
        if (sube.SelectedValue is not int subeId) { Uyar("Şube seçin.", sube); return; }
        if (url.Length > 0 && GorselAdresi(url) is null)
        { Uyar("Fotoğraf bağlantısı https:// ile başlamalı.", gorsel); return; }

        string durumDegeri = mevcutDurum == "KIRADA" ? "KIRADA" : durum.SelectedIndex == 1 ? "BAKIMDA" : "MUSAIT";
        try
        {
            if (FiloVeri.AracKaydet(aracId, modelId, subeId, plakaDegeri, ucret.Value,
                (int)km.Value, url.Length == 0 ? null : url, durumDegeri) == 0)
            {
                hata.Text = "Bu araç artık listede yok.";
                return;
            }
            DialogResult = DialogResult.OK;
        }
        catch (Npgsql.PostgresException e) when (e.SqlState == Npgsql.PostgresErrorCodes.UniqueViolation)
        {
            Uyar("Bu plaka zaten kayıtlı.", plaka);
        }
        catch (Exception e) when (e is Npgsql.NpgsqlException or TypeInitializationException)
        {
            hata.Text = "Araç kaydedilemedi. Bilgileri ve bağlantıyı kontrol edin.";
        }
    }
}
