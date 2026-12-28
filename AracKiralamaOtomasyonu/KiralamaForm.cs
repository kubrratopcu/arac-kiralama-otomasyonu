using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AracKiralamaOtomasyonu
{
    public partial class KiralamaForm : Form
    {
        // Kiralama yapacak müşterinin kullanıcı numarasını tutuyoruz.
        private readonly int? kullaniciId;
        private readonly int? baslangicAracId;
        private readonly VitrinSecimi? vitrinSecimi;
        private readonly Label? seciliAracEtiketi;
        private readonly Panel ozetFotografi = new() { Height = 138, Margin = new Padding(0, 0, 0, 12) };
        private readonly Label ucretDokumu = FiloArayuzu.Etiket("");
        private readonly CancellationTokenSource yuklemeIptali = new();
        private DataTable? aracVerisi;
        private DataTable? subeVerisi;
        private int? ozetAracId;
        private bool yukleniyor = true;
        private bool kaydediliyor;
        // Tasarımcının formu açabilmesi için parametresiz kurucu kullanıyoruz.
        public KiralamaForm() : this(null)
        {
        }

        public KiralamaForm(int? girisYapanKullaniciId) : this(girisYapanKullaniciId, null) { }

        internal KiralamaForm(int? girisYapanKullaniciId, int? baslangicAracId, VitrinSecimi? secim = null)
        {
            this.baslangicAracId = baslangicAracId;
            vitrinSecimi = secim;
            InitializeComponent();
            dtpAlis.Format = dtpTeslim.Format = DateTimePickerFormat.Short;
            if (secim is not null) dtpAlis.Value = secim.Alis.ToDateTime(TimeOnly.MinValue);
            dtpTeslim.Value = secim?.Teslim.ToDateTime(TimeOnly.MinValue) ?? dtpAlis.Value.Date.AddDays(1);
            label1.Text = "Araç";
            label2.Text = "Alış şubesi";
            label3.Text = "Teslim şubesi";
            cmbArac.DropDownStyle = cmbAlisSubesi.DropDownStyle = cmbTeslimSubesi.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbArac.DropDownWidth = 330;
            cmbArac.MaxDropDownItems = 12;
            cmbArac.Enabled = cmbAlisSubesi.Enabled = cmbTeslimSubesi.Enabled = false;
            Disposed += KaynaklariBirak;
            void KaynaklariBirak(object? sender, EventArgs e)
            {
                Disposed -= KaynaklariBirak;
                yuklemeIptali.Cancel();
                yuklemeIptali.Dispose();
                aracVerisi?.Dispose();
                subeVerisi?.Dispose();
            }
            Control aracAlani = cmbArac;
            if (baslangicAracId.HasValue)
            {
                seciliAracEtiketi = FiloArayuzu.Etiket("Araç yükleniyor…");
                seciliAracEtiketi.Padding = new Padding(10, 7, 10, 7);
                seciliAracEtiketi.Margin = Padding.Empty;
                var sabitArac = new Panel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink };
                cmbArac.Visible = false;
                sabitArac.Controls.Add(cmbArac);
                seciliAracEtiketi.Dock = DockStyle.Top;
                sabitArac.Controls.Add(seciliAracEtiketi);
                aracAlani = sabitArac;
            }

            var alanlar = ModulArayuzu.Alanlar(true, (label1, aracAlani), (label2, cmbAlisSubesi),
                (label3, cmbTeslimSubesi), (label4, dtpAlis), (label5, dtpTeslim));
            lblToplamUcret.AutoSize = true;
            lblToplamUcret.ForeColor = ArayuzTema.VurguKoyu;
            lblToplamUcret.Margin = new Padding(0, 4, 0, 10);
            lblToplamUcret.Text = "Toplam ücret —";
            ucretDokumu.ForeColor = ArayuzTema.Soluk;
            ucretDokumu.Margin = new Padding(0, 0, 0, 4);
            ucretDokumu.Text = "Fiyatı görmek için araç ve tarih seçin.";
            ModulArayuzu.KiralamaKur(this, alanlar, ozetFotografi, ucretDokumu, lblToplamUcret,
                ModulArayuzu.Islemler(btnKiralamaOlustu));
            ozetFotografi.Controls.Add(new AracCizimi { Dock = DockStyle.Fill });

            // Giriş ekranından gelen müşteri numarasını saklıyoruz.
            kullaniciId = girisYapanKullaniciId;

            // Araç seçilince ücreti yeniden hesaplıyoruz.
            cmbArac.SelectedIndexChanged += (_, _) =>
            {
                if (yukleniyor) return;
                if (cmbArac.SelectedItem is DataRowView arac && arac["sube_id"] is int subeId)
                    cmbAlisSubesi.SelectedValue = subeId;
                UcretHesapla();
            };

            // Alış veya teslim tarihi değişince ücreti yeniden hesaplıyoruz.
            dtpAlis.ValueChanged += (sender, e) => UcretHesapla();
            dtpTeslim.ValueChanged += (sender, e) => UcretHesapla();
            cmbAlisSubesi.SelectedIndexChanged += (_, _) =>
            {
                if (!yukleniyor && cmbTeslimSubesi.SelectedIndex < 0 && cmbAlisSubesi.SelectedValue is int subeId)
                    cmbTeslimSubesi.SelectedValue = subeId;
                KiralamaHazirliginiGuncelle();
            };
            cmbTeslimSubesi.SelectedIndexChanged += (_, _) => KiralamaHazirliginiGuncelle();
            KiralamaHazirliginiGuncelle();
        }

        private async void KiralamaForm_Load(object sender, EventArgs e)
        {
            CancellationToken iptal = yuklemeIptali.Token;
            DataTable? araclar = null;
            DataTable? subeler = null;
            ucretDokumu.Text = "Araçlar ve şubeler yükleniyor…";
            try
            {
                const string aracSorgusu = """
                    SELECT a.arac_id, a.gunluk_ucret, a.sube_id, a.gorsel_url, a.plaka,
                           concat_ws(' ', b.marka_adi, m.model_adi) || ' - ' || a.plaka AS arac_bilgisi
                    FROM public.araclar a
                    LEFT JOIN public.modeller m USING (model_id)
                    LEFT JOIN public.markalar b USING (marka_id)
                    WHERE a.durum = 'MUSAIT' AND (@aracId IS NULL OR a.arac_id = @aracId)
                    ORDER BY arac_bilgisi
                    """;
                araclar = await DbHelper.GetDataTableAsync(aracSorgusu, iptal,
                    new Npgsql.NpgsqlParameter("aracId", NpgsqlTypes.NpgsqlDbType.Integer)
                    { Value = (object?)baslangicAracId ?? DBNull.Value });
                subeler = await FiloVeri.SubelerAsync(iptal);
                if (iptal.IsCancellationRequested || IsDisposed || Disposing) return;

                aracVerisi = araclar;
                subeVerisi = subeler;
                araclar = subeler = null;

                cmbArac.DisplayMember = "arac_bilgisi";
                cmbArac.ValueMember = "arac_id";
                cmbArac.DataSource = aracVerisi;
                cmbArac.SelectedIndex = baslangicAracId.HasValue && aracVerisi.Rows.Count == 1 ? 0 : -1;

                FiloArayuzu.Bagla(cmbAlisSubesi, subeVerisi);
                cmbTeslimSubesi.DisplayMember = "ad";
                cmbTeslimSubesi.ValueMember = "id";
                // Ayrı görünümler, iki kutunun seçimlerini birbirinden bağımsız tutar.
                cmbTeslimSubesi.DataSource = new DataView(subeVerisi);
                cmbAlisSubesi.SelectedIndex = cmbTeslimSubesi.SelectedIndex = -1;

                if (cmbArac.SelectedItem is DataRowView arac)
                {
                    seciliAracEtiketi!.Text = (string)arac["arac_bilgisi"];
                    if (arac["sube_id"] is int subeId)
                    {
                        cmbAlisSubesi.SelectedValue = subeId;
                        cmbTeslimSubesi.SelectedValue = subeId;
                    }
                    if (vitrinSecimi?.TeslimSubesi is int teslimId)
                    {
                        cmbTeslimSubesi.SelectedValue = teslimId;
                        if (cmbTeslimSubesi.SelectedIndex < 0 && cmbAlisSubesi.SelectedValue is int alisId)
                            cmbTeslimSubesi.SelectedValue = alisId;
                    }
                }
                else if (seciliAracEtiketi is not null)
                {
                    seciliAracEtiketi.Text = "Bu araç artık müsait değil.";
                }

                yukleniyor = false;
                cmbArac.Enabled = !baslangicAracId.HasValue && aracVerisi.Rows.Count > 0;
                cmbAlisSubesi.Enabled = cmbTeslimSubesi.Enabled = subeVerisi.Rows.Count > 0;
                UcretHesapla();
                if (aracVerisi.Rows.Count == 0)
                    ucretDokumu.Text = "Kiralanabilecek araç bulunamadı.";
            }
            catch (OperationCanceledException) when (iptal.IsCancellationRequested) { }
            catch (Exception hata) when (hata is Npgsql.NpgsqlException or TypeInitializationException)
            {
                if (iptal.IsCancellationRequested || IsDisposed || Disposing) return;
                ucretDokumu.Text = "Araçlar ve şubeler yüklenemedi. Bağlantıyı kontrol edip pencereyi yeniden açın.";
                if (seciliAracEtiketi is not null) seciliAracEtiketi.Text = "Araç yüklenemedi.";
            }
            finally
            {
                araclar?.Dispose();
                subeler?.Dispose();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (kaydediliyor && e.CloseReason == CloseReason.UserClosing) e.Cancel = true;
            base.OnFormClosing(e);
        }

        private async void btnKiralamaOlustu_Click(object sender, EventArgs e)
        {
            if (kaydediliyor || yukleniyor) return;
            // Kiralamanın hangi müşteri adına yapılacağını kontrol ediyoruz.
            if (kullaniciId == null)
            {
                MessageBox.Show("Kiralama yapmak için müşteri girişi gereklidir.");
                return;
            }

            // Araç ve şube seçimlerinin tamamlanmasını istiyoruz.
            if (cmbArac.SelectedValue == null || cmbAlisSubesi.SelectedValue == null ||
                cmbTeslimSubesi.SelectedValue == null)
            {
                MessageBox.Show("Lütfen araç ve şubeleri seçin.");
                return;
            }

            DateOnly alisTarihi = DateOnly.FromDateTime(dtpAlis.Value);
            DateOnly teslimTarihi = DateOnly.FromDateTime(dtpTeslim.Value);
            if (teslimTarihi <= alisTarihi)
            {
                MessageBox.Show("Teslim tarihi alış tarihinden sonra olmalıdır.");
                return;
            }

            kaydediliyor = true;
            KiralamaHazirliginiGuncelle();
            string dugmeMetni = btnKiralamaOlustu.Text;
            btnKiralamaOlustu.Text = "Kiralama oluşturuluyor…";
            bool tamamlandi = false;
            try
            {
                // Prosedür aracı kilitler, uygunluğu kontrol eder ve kiralamayı başlatır.
                string sorgu = """
                    CALL public.sp_kiralama_olustur(
                        @kullaniciId, @aracId, @alisSubesiId,
                        @teslimSubesiId, @alisTarihi, @teslimTarihi)
                    """;

                await DbHelper.ExecuteNonQueryAsync(sorgu,
                    new Npgsql.NpgsqlParameter("kullaniciId", kullaniciId.Value),
                    new Npgsql.NpgsqlParameter("aracId", Convert.ToInt32(cmbArac.SelectedValue)),
                    new Npgsql.NpgsqlParameter("alisSubesiId", Convert.ToInt32(cmbAlisSubesi.SelectedValue)),
                    new Npgsql.NpgsqlParameter("teslimSubesiId", Convert.ToInt32(cmbTeslimSubesi.SelectedValue)),
                    new Npgsql.NpgsqlParameter("alisTarihi", NpgsqlTypes.NpgsqlDbType.Date) { Value = alisTarihi },
                    new Npgsql.NpgsqlParameter("teslimTarihi", NpgsqlTypes.NpgsqlDbType.Date) { Value = teslimTarihi });

                tamamlandi = true;
            }
            catch (Npgsql.PostgresException hata)
            {
                if (!IsDisposed) MessageBox.Show(this, "Kiralama oluşturulamadı. " + hata.MessageText);
            }
            catch (Exception hata) when (hata is Npgsql.NpgsqlException or TypeInitializationException)
            {
                if (!IsDisposed) MessageBox.Show(this, "Kiralama kaydı doğrulanamadı. Tekrar denemeden önce Kiralamalarım ekranını kontrol edin.");
            }
            finally
            {
                kaydediliyor = false;
                if (!IsDisposed)
                {
                    btnKiralamaOlustu.Text = dugmeMetni;
                    KiralamaHazirliginiGuncelle();
                }
            }

            if (tamamlandi && !IsDisposed)
            {
                MessageBox.Show(this, "Kiralama kaydınız oluşturuldu. Araç, alış tarihinde yönetici tarafından teslim edilecektir.");
                DialogResult = DialogResult.OK;
            }
        }

        private void UcretHesapla()
        {
            if (yukleniyor) return;
            KiralamaHazirliginiGuncelle();
            lblToplamUcret.Text = "Toplam ücret —";
            ucretDokumu.Text = "Fiyatı görmek için araç ve tarih seçin.";
            if (cmbArac.SelectedItem is not DataRowView secilenArac)
            {
                OzetiGuncelle(null);
                return;
            }
            OzetiGuncelle(secilenArac.Row);

            // Teslim tarihi alış tarihinden sonra olmalı.
            DateTime alisTarihi = dtpAlis.Value.Date;
            DateTime teslimTarihi = dtpTeslim.Value.Date;

            if (teslimTarihi <= alisTarihi)
            {
                ucretDokumu.Text = "Teslim tarihi alış tarihinden sonra olmalı.";
                return;
            }

            // Seçilen aracın günlük ücretini alıyoruz.
            if (secilenArac["gunluk_ucret"] == DBNull.Value)
            {
                ucretDokumu.Text = "Bu aracın günlük ücreti bulunamadı.";
                return;
            }

            decimal gunlukUcret = Convert.ToDecimal(secilenArac["gunluk_ucret"]);

            // Tarihler arasındaki gün sayısıyla günlük ücreti çarpıyoruz.
            int gunSayisi = (teslimTarihi - alisTarihi).Days;
            decimal toplamUcret = gunSayisi * gunlukUcret;

            // Sonucu ekranda gösteriyoruz.
            ucretDokumu.Text = $"{gunSayisi} gün × {gunlukUcret:N2} ₺";
            lblToplamUcret.Text = $"Toplam ücret: {toplamUcret:N2} ₺";
        }

        private void KiralamaHazirliginiGuncelle()
        {
            btnKiralamaOlustu.Enabled = !yukleniyor && !kaydediliyor && kullaniciId.HasValue
                && cmbArac.SelectedValue is int aracId
                && (!baslangicAracId.HasValue || baslangicAracId == aracId)
                && cmbAlisSubesi.SelectedValue is int
                && cmbTeslimSubesi.SelectedValue is int
                && dtpTeslim.Value.Date > dtpAlis.Value.Date;
        }

        private void OzetiGuncelle(DataRow? arac)
        {
            int? aracId = arac?.Field<int>("arac_id");
            if (ozetAracId == aracId) return;
            ozetAracId = aracId;
            foreach (Control eski in ozetFotografi.Controls.Cast<Control>().ToArray())
                eski.Dispose();
            Control gorsel = arac is null ? new AracCizimi() : AracGorseli.Onizleme(AracKartlari.GorselAdresi(arac), (string)arac["arac_bilgisi"]);
            gorsel.Dock = DockStyle.Fill;
            ozetFotografi.Controls.Add(gorsel);
        }
    }
}
