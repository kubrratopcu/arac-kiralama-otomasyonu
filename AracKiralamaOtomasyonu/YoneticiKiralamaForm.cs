using System.Data;
using Npgsql;

namespace AracKiralamaOtomasyonu;

public partial class YoneticiKiralamaForm : Form
{
    private readonly ComboBox durumFiltresi = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 155, AccessibleName = "Kiralama durumu" };
    private readonly TextBox arama = new() { PlaceholderText = "Plaka veya müşteri ara", Width = 230, MaxLength = 80, AccessibleName = "Plaka veya müşteri ara" };
    private readonly Label[] sayilar = new Label[3];
    private readonly Label secim = FiloArayuzu.Etiket("Teslim almak için aktif bir kiralama seçin.");
    private readonly Label bildirim = FiloArayuzu.Etiket("");
    private readonly Button btnOnayla = new() { Text = "Kiralamayı onayla" };
    private readonly Button btnTeslimEt = new() { Text = "Aracı müşteriye teslim et" };
    private readonly CancellationTokenSource iptalKaynagi = new();
    private DataTable? kiralamalar;
    private bool mesgul;
    private bool teslimAliniyor;

    public YoneticiKiralamaForm()
    {
        InitializeComponent();
        Controls.Remove(dgvKiralamalar);
        Controls.Remove(btnListele);
        Controls.Remove(btnTeslimAl);
        foreach (Control kontrol in Controls.Cast<Control>().ToArray()) kontrol.Dispose();

        FiloArayuzu.Pencere(this, "Kiralama ve teslim", 1120, 700);
        Padding = new Padding(22);
        var sayfa = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4 };
        sayfa.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        sayfa.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        sayfa.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        sayfa.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        sayfa.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var ust = new YuzeyKarti { Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 1, Padding = new Padding(18, 12, 18, 12), Margin = new Padding(0, 0, 0, 12), BackColor = ArayuzTema.Grafit, Kapak = true };
        var baslik = FiloArayuzu.Etiket("Kiralama ve teslim", true);
        baslik.ForeColor = Color.White;
        baslik.BackColor = Color.Transparent;
        ust.Controls.Add(baslik);
        sayfa.Controls.Add(ust, 0, 0);

        var ozet = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 3, Margin = new Padding(0, 0, 0, 12) };
        string[] adlar = ["Aktif kiralamalar", "Tamamlanan", "İptal edilen"];
        Color[] zeminler = [Color.FromArgb(222, 237, 247), ArayuzTema.SecimZemini, Color.FromArgb(246, 232, 226)];
        for (int i = 0; i < adlar.Length; i++)
        {
            ozet.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / adlar.Length));
            var kart = new YuzeyKarti { Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 1, BackColor = zeminler[i], Padding = new Padding(12, 6, 12, 8) };
            kart.Controls.Add(FiloArayuzu.Etiket(adlar[i]));
            sayilar[i] = FiloArayuzu.Etiket("—", true);
            kart.Controls.Add(sayilar[i]);
            ozet.Controls.Add(kart, i, 0);
        }
        sayfa.Controls.Add(ozet, 0, 1);

        var listeKarti = new YuzeyKarti { Dock = DockStyle.Fill, BackColor = Color.White, ColumnCount = 1, RowCount = 3, Padding = new Padding(12), Margin = Padding.Empty };
        listeKarti.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        listeKarti.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        listeKarti.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        listeKarti.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        durumFiltresi.Items.AddRange(["Tüm durumlar", "Aktif", "Tamamlandı", "İptal", "Onay bekliyor"]);
        durumFiltresi.SelectedIndex = 0;
        var filtreler = ModulArayuzu.Islemler(btnListele);
        filtreler.Controls.Add(arama);
        filtreler.Controls.SetChildIndex(arama, 0);
        filtreler.Controls.Add(durumFiltresi);
        filtreler.Controls.SetChildIndex(durumFiltresi, 1);
        btnListele.Text = "Yenile";
        listeKarti.Controls.Add(filtreler, 0, 0);
        listeKarti.Controls.Add(ModulArayuzu.TabloKarti(dgvKiralamalar), 0, 1);
        dgvKiralamalar.RowTemplate.Height = 44;
        dgvKiralamalar.ShowCellToolTips = false;
        listeKarti.Controls.Add(bildirim, 0, 2);
        sayfa.Controls.Add(listeKarti, 0, 2);

        var eylemler = ModulArayuzu.Islemler(btnOnayla, btnTeslimEt, btnTeslimAl);
        btnOnayla.Click += btnOnayla_Click;
        btnTeslimEt.Click += btnTeslimEt_Click;
        btnTeslimAl.Text = "Aracı teslim al";
        eylemler.Controls.Add(secim);
        eylemler.Controls.SetChildIndex(secim, 0);
        eylemler.Margin = new Padding(0, 10, 0, 0);
        sayfa.Controls.Add(eylemler, 0, 3);
        Controls.Add(sayfa);

        dgvKiralamalar.SelectionChanged += (_, _) => SecimiGuncelle();
        dgvKiralamalar.DataBindingComplete += (_, e) =>
        {
            if (e.ListChangedType != System.ComponentModel.ListChangedType.Reset) return;
            dgvKiralamalar.ClearSelection();
            SecimiGuncelle();
        };
        arama.TextChanged += (_, _) => Filtrele();
        durumFiltresi.SelectedIndexChanged += (_, _) => Filtrele();
        Shown += async (_, _) => await YenileAsync();
        Disposed += KaynaklariBirak;
        SecimiGuncelle();
    }

    private void KaynaklariBirak(object? sender, EventArgs e)
    {
        Disposed -= KaynaklariBirak;
        iptalKaynagi.Cancel();
        iptalKaynagi.Dispose();
        kiralamalar?.Dispose();
    }

    private async void btnListele_Click(object sender, EventArgs e) => await YenileAsync();

    private async Task YenileAsync(string? mesaj = null)
    {
        if (mesgul || IsDisposed) return;
        mesgul = true;
        btnListele.Enabled = false;
        SecimiGuncelle();
        bildirim.Text = "Kiralamalar yükleniyor…";
        CancellationToken iptal = iptalKaynagi.Token;
        try
        {
            const string sorgu = """
                SELECT k.kiralama_id, u.ad_soyad, concat_ws(' ', ma.marka_adi, mo.model_adi) AS arac,
                       a.plaka, k.alis_tarihi, k.teslim_tarihi, k.toplam_ucret, k.kiralama_durumu, k.arac_teslim_edildi
                FROM public.kiralamalar k
                LEFT JOIN public.kullanicilar u ON k.kullanici_id = u.kullanici_id
                LEFT JOIN public.araclar a ON k.arac_id = a.arac_id
                LEFT JOIN public.modeller mo ON a.model_id = mo.model_id
                LEFT JOIN public.markalar ma ON mo.marka_id = ma.marka_id
                WHERE k.kiralama_durumu IN ('ONAY_BEKLIYOR', 'AKTIF', 'TAMAMLANDI', 'IPTAL')
                ORDER BY CASE WHEN k.kiralama_durumu = 'ONAY_BEKLIYOR' THEN 0 WHEN k.kiralama_durumu = 'AKTIF' THEN 1 ELSE 2 END,
                         k.alis_tarihi DESC, k.kiralama_id DESC
                """;
            var veri = await DbHelper.GetDataTableAsync(sorgu, iptal);
            if (iptal.IsCancellationRequested || IsDisposed || Disposing) { veri.Dispose(); return; }
            var eski = kiralamalar;
            kiralamalar = veri;
            var sayim = veri.AsEnumerable().ToLookup(s => s.Field<string>("kiralama_durumu"));
            sayilar[0].Text = $"{sayim["AKTIF"].Count():N0}";
            sayilar[1].Text = $"{sayim["TAMAMLANDI"].Count():N0}";
            sayilar[2].Text = $"{sayim["IPTAL"].Count():N0}";
            Filtrele();
            dgvKiralamalar.DataSource = veri.DefaultView;
            eski?.Dispose();
            if (dgvKiralamalar.Columns["kiralama_id"] is { } id) id.Visible = false;
            if (dgvKiralamalar.Columns["arac_teslim_edildi"] is { } teslim) teslim.HeaderText = "Müşteriye teslim edildi";
            if (mesaj is not null) bildirim.Text = mesaj;
        }
        catch (OperationCanceledException) when (iptal.IsCancellationRequested) { }
        catch (Exception hata) when (hata is NpgsqlException or TypeInitializationException)
        {
            if (!iptal.IsCancellationRequested && !IsDisposed)
                bildirim.Text = mesaj is null ? "Kiralamalar yüklenemedi. Yeniden deneyin."
                    : $"{mesaj} Liste yenilenemedi.";
        }
        finally
        {
            mesgul = false;
            if (!iptal.IsCancellationRequested && !IsDisposed)
            {
                btnListele.Enabled = true;
                SecimiGuncelle();
            }
        }
    }

    private void Filtrele()
    {
        if (kiralamalar is null) return;
        string? durum = durumFiltresi.SelectedIndex switch { 1 => "AKTIF", 2 => "TAMAMLANDI", 3 => "IPTAL", 4 => "ONAY_BEKLIYOR", _ => null };
        string metin = string.Concat(arama.Text.Trim().Select(c => c switch
        {
            '\'' => "''", '[' => "[[]", ']' => "[]]", '%' => "[%]", '*' => "[*]", _ => c.ToString()
        }));
        var filtreler = new List<string>();
        if (durum is not null) filtreler.Add($"kiralama_durumu = '{durum}'");
        if (metin.Length > 0) filtreler.Add($"(plaka LIKE '%{metin}%' OR ad_soyad LIKE '%{metin}%')");
        kiralamalar.DefaultView.RowFilter = string.Join(" AND ", filtreler);
        bildirim.Text = $"{kiralamalar.DefaultView.Count:N0} kayıt";
    }

    private DataRowView? SeciliKiralama => dgvKiralamalar.SelectedRows.Count == 1
        ? dgvKiralamalar.SelectedRows[0].DataBoundItem as DataRowView : null;

    private void SecimiGuncelle()
    {
        var satir = SeciliKiralama;
        bool aktif = satir?.Row.Field<string>("kiralama_durumu") == "AKTIF";
        bool bekliyor = satir?.Row.Field<string>("kiralama_durumu") == "ONAY_BEKLIYOR";
        bool teslimEdildi = satir?.Row.Field<bool>("arac_teslim_edildi") == true;
        btnOnayla.Enabled = bekliyor && !mesgul;
        btnTeslimEt.Enabled = aktif && !teslimEdildi && !mesgul;
        btnTeslimAl.Enabled = aktif && teslimEdildi && !mesgul;
        secim.Text = aktif || bekliyor ? $"{satir!["plaka"]} · {satir["ad_soyad"]}" : "Onaylamak veya teslim almak için bir kiralama seçin.";
    }

    private async void btnOnayla_Click(object? sender, EventArgs e)
    {
        // Yalnızca onay bekleyen bir kayıt seçildiğinde işleme devam et.
        if (mesgul || SeciliKiralama is not { } satir || satir.Row.Field<string>("kiralama_durumu") != "ONAY_BEKLIYOR") return;
        int id = satir.Row.Field<int>("kiralama_id");
        if (MessageBox.Show(this, $"{satir["plaka"]} plakalı aracın kiralaması onaylansın mı?",
            "Kiralamayı onayla", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

        mesgul = teslimAliniyor = true;
        btnListele.Enabled = false;
        SecimiGuncelle();
        string mesaj;
        try
        {
            // Araç satırını kilitleyerek aynı araç için işlemleri sıraya al.
            await using var baglanti = DbHelper.GetConnection();
            await baglanti.OpenAsync();
            await using var islem = await baglanti.BeginTransactionAsync();
            await using var kilit = new NpgsqlCommand("""
                SELECT a.arac_id FROM public.araclar a
                JOIN public.kiralamalar k ON k.arac_id = a.arac_id
                WHERE k.kiralama_id = @id FOR NO KEY UPDATE OF a
                """, baglanti, islem);
            kilit.Parameters.AddWithValue("id", id);
            await kilit.ExecuteScalarAsync();

            // Araç hâlâ müsaitse kaydı aktif yap; tetikleyici araç durumunu günceller.
            await using var komut = new NpgsqlCommand("""
                UPDATE public.kiralamalar k SET kiralama_durumu = 'AKTIF'
                WHERE k.kiralama_id = @id AND k.kiralama_durumu = 'ONAY_BEKLIYOR'
                  AND EXISTS (SELECT 1 FROM public.araclar a WHERE a.arac_id = k.arac_id AND a.durum = 'MUSAIT')
                  AND NOT EXISTS (SELECT 1 FROM public.kiralamalar diger WHERE diger.arac_id = k.arac_id AND diger.kiralama_id <> k.kiralama_id
                      AND diger.kiralama_durumu = 'AKTIF' AND k.alis_tarihi <= diger.teslim_tarihi AND k.teslim_tarihi >= diger.alis_tarihi)
                """, baglanti, islem);
            komut.Parameters.AddWithValue("id", id);
            int etkilenen = await komut.ExecuteNonQueryAsync();
            await islem.CommitAsync();
            mesaj = etkilenen == 1 ? "Kiralama onaylandı ve aktif hale getirildi." : "Kiralama onaylanamadı: kayıt değişmiş veya araç müsait değil.";
        }
        catch (Exception hata) when (hata is NpgsqlException or TypeInitializationException)
        {
            mesaj = "Onay işlemi tamamlanamadı. Güncel durumu kontrol edin.";
        }
        finally
        {
            mesgul = teslimAliniyor = false;
        }
        await YenileAsync(mesaj);
    }

    private async void btnTeslimEt_Click(object? sender, EventArgs e)
    {
        // Yalnızca teslim edilmemiş aktif kiralama için işlem başlatılır.
        if (mesgul || SeciliKiralama is not { } satir || satir.Row.Field<string>("kiralama_durumu") != "AKTIF"
            || satir.Row.Field<bool>("arac_teslim_edildi")) return;
        DateTime alisTarihi = satir.Row.Field<DateTime>("alis_tarihi").Date;
        if (alisTarihi > DateTime.Today)
        {
            MessageBox.Show(this, $"Araç {alisTarihi:dd.MM.yyyy} tarihinden önce teslim edilemez.", "Müşteriye teslim", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (MessageBox.Show(this, $"{satir["plaka"]} plakalı araç müşteriye teslim edilsin mi?", "Müşteriye teslim",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

        int id = satir.Row.Field<int>("kiralama_id");
        mesgul = teslimAliniyor = true;
        btnListele.Enabled = false;
        SecimiGuncelle();
        string mesaj;
        try
        {
            // Veritabanı tetikleyicisi tarihi ve aracın müsaitliğini tekrar kontrol eder.
            int etkilenen = await DbHelper.ExecuteNonQueryAsync("""
                UPDATE public.kiralamalar SET arac_teslim_edildi = true
                WHERE kiralama_id = @id AND kiralama_durumu = 'AKTIF' AND NOT arac_teslim_edildi
                """, new NpgsqlParameter("id", id));
            mesaj = etkilenen == 1 ? "Araç müşteriye teslim edildi; araç durumu kirada olarak güncellendi." : "Kiralama değişmiş; listeyi kontrol edin.";
        }
        catch (PostgresException hata) { mesaj = "Araç teslim edilemedi: " + hata.MessageText; }
        catch (Exception hata) when (hata is NpgsqlException or TypeInitializationException) { mesaj = "Teslim işlemi doğrulanamadı. Güncel durumu kontrol edin."; }
        finally { mesgul = teslimAliniyor = false; }
        await YenileAsync(mesaj);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (teslimAliniyor && e.CloseReason == CloseReason.UserClosing) e.Cancel = true;
        base.OnFormClosing(e);
    }

    private async void btnTeslimAl_Click(object sender, EventArgs e)
    {
        if (mesgul || SeciliKiralama is not { } satir || satir.Row.Field<string>("kiralama_durumu") != "AKTIF"
            || !satir.Row.Field<bool>("arac_teslim_edildi")) return;
        int id = satir.Row.Field<int>("kiralama_id");
        // Araç henüz müşteriye verilmemişse teslim alma işlemini başlatma.
        DateTime alisTarihi = satir.Row.Field<DateTime>("alis_tarihi").Date;
        if (alisTarihi > DateTime.Today)
        {
            MessageBox.Show(this, $"Kiralama {alisTarihi:dd.MM.yyyy} tarihinde başlayacak. Alış tarihi gelmeden araç teslim alınamaz.",
                "Teslim alma", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (MessageBox.Show(this, $"{satir["plaka"]} plakalı araç teslim alınıp kiralama tamamlansın mı?",
            "Aracı teslim al", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            return;

        mesgul = teslimAliniyor = true;
        btnListele.Enabled = false;
        SecimiGuncelle();
        string mesaj;
        try
        {
            int etkilenen = await DbHelper.ExecuteNonQueryAsync("""
                UPDATE public.kiralamalar SET kiralama_durumu = 'TAMAMLANDI'
                WHERE kiralama_id = @id AND kiralama_durumu = 'AKTIF' AND arac_teslim_edildi
                """, new NpgsqlParameter("id", id));
            mesaj = etkilenen == 1 ? "Araç teslim alındı ve kiralama tamamlandı." : "Kiralama artık aktif değil.";
        }
        catch (PostgresException hata) when (hata.ConstraintName == "kiralama_alis_tarihi_kontrolu")
        {
            // Veritabanındaki tetikleyici de aynı kuralı kontrol eder.
            mesaj = "Alış tarihi gelmeden araç teslim alınamaz.";
        }
        catch (Exception hata) when (hata is NpgsqlException or TypeInitializationException)
        {
            mesaj = "Teslim işlemi doğrulanamadı. Güncel durumu kontrol edin.";
        }
        finally
        {
            mesgul = teslimAliniyor = false;
        }
        await YenileAsync(mesaj);
    }
}
