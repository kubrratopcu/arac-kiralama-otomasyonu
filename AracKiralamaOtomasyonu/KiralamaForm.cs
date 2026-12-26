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
        private readonly Label? seciliAracEtiketi;
        private readonly Panel ozetFotografi = new() { Height = 138, Margin = new Padding(0, 0, 0, 12) };
        private readonly Label ucretDokumu = FiloArayuzu.Etiket("");
        private int? ozetAracId;
        // Tasarımcının formu açabilmesi için parametresiz kurucu kullanıyoruz.
        public KiralamaForm() : this(null)
        {
        }

        public KiralamaForm(int? girisYapanKullaniciId) : this(girisYapanKullaniciId, null) { }

        internal KiralamaForm(int? girisYapanKullaniciId, int? baslangicAracId)
        {
            this.baslangicAracId = baslangicAracId;
            InitializeComponent();
            dtpAlis.Format = dtpTeslim.Format = DateTimePickerFormat.Short;
            dtpTeslim.Value = dtpAlis.Value.Date.AddDays(1);
            label1.Text = "Araç";
            label2.Text = "Alış şubesi";
            label3.Text = "Teslim şubesi";
            cmbArac.DropDownStyle = cmbAlisSubesi.DropDownStyle = cmbTeslimSubesi.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbArac.DropDownWidth = 330;
            Control aracAlani = cmbArac;
            if (baslangicAracId.HasValue)
            {
                seciliAracEtiketi = FiloArayuzu.Etiket("Araç yükleniyor…");
                seciliAracEtiketi.Padding = new Padding(10, 7, 10, 7);
                seciliAracEtiketi.Margin = Padding.Empty;
                var sabitArac = new Panel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink };
                cmbArac.Enabled = false;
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
            cmbArac.SelectedIndexChanged += (sender, e) => UcretHesapla();

            // Alış veya teslim tarihi değişince ücreti yeniden hesaplıyoruz.
            dtpAlis.ValueChanged += (sender, e) => UcretHesapla();
            dtpTeslim.ValueChanged += (sender, e) => UcretHesapla();
            cmbAlisSubesi.SelectedIndexChanged += (_, _) =>
            {
                if (cmbTeslimSubesi.SelectedIndex < 0 && cmbAlisSubesi.SelectedValue is int subeId)
                    cmbTeslimSubesi.SelectedValue = subeId;
            };
        }

        private void KiralamaForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Araçları marka, model ve plakalarıyla birlikte getiriyoruz.
                string aracSorgusu = """
        SELECT araclar.arac_id,
               araclar.gunluk_ucret,
               araclar.sube_id,
               araclar.gorsel_url,
               markalar.marka_adi || ' ' ||
               modeller.model_adi || ' - ' ||
               araclar.plaka AS arac_bilgisi
        FROM araclar
        LEFT JOIN modeller ON araclar.model_id = modeller.model_id
        LEFT JOIN markalar ON modeller.marka_id = markalar.marka_id
        WHERE araclar.durum = 'MUSAIT'
        ORDER BY arac_bilgisi
        """;

                cmbArac.DataSource = DbHelper.GetDataTable(aracSorgusu);
                cmbArac.DisplayMember = "arac_bilgisi";
                cmbArac.ValueMember = "arac_id";
                cmbArac.SelectedIndex = -1;

                // Şubeleri alış ve teslim kutuları için ayrı ayrı getiriyoruz.
                string subeSorgusu = """
        SELECT sube_id, sube_adi
        FROM subeler
        ORDER BY sube_adi
        """;

                cmbAlisSubesi.DataSource = DbHelper.GetDataTable(subeSorgusu);
                cmbAlisSubesi.DisplayMember = "sube_adi";
                cmbAlisSubesi.ValueMember = "sube_id";
                cmbAlisSubesi.SelectedIndex = -1;

                cmbTeslimSubesi.DataSource = DbHelper.GetDataTable(subeSorgusu);
                cmbTeslimSubesi.DisplayMember = "sube_adi";
                cmbTeslimSubesi.ValueMember = "sube_id";
                cmbTeslimSubesi.SelectedIndex = -1;

                if (baslangicAracId is int aracId)
                {
                    cmbArac.SelectedValue = aracId;
                    if (cmbArac.SelectedValue is int seciliId && seciliId == aracId
                        && cmbArac.SelectedItem is DataRowView arac)
                    {
                        seciliAracEtiketi!.Text = (string)arac["arac_bilgisi"];
                        if (arac["sube_id"] is int subeId)
                            cmbAlisSubesi.SelectedValue = subeId;
                        UcretHesapla();
                    }
                    else
                    {
                        btnKiralamaOlustu.Enabled = false;
                        seciliAracEtiketi!.Text = "Bu araç artık müsait değil.";
                        lblToplamUcret.Text = "Toplam ücret —";
                    }
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Araçlar veya şubeler yüklenemedi: " + hata.Message);
            }
       
        }
        private void btnKiralamaOlustu_Click(object sender, EventArgs e)
        {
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

            try
            {
                // Prosedür tarih çakışmasını ve ücreti hesaplayarak kaydı oluşturur.
                string sorgu = """
                    CALL sp_kiralama_olustur(
                        @kullaniciId, @aracId, @alisSubesiId,
                        @teslimSubesiId, @alisTarihi, @teslimTarihi)
                    """;

                int seciliAracId = Convert.ToInt32(cmbArac.SelectedValue);
                using var baglanti = DbHelper.GetConnection();
                baglanti.Open();
                using var islem = baglanti.BeginTransaction();
                using (var musaitlik = new Npgsql.NpgsqlCommand(
                    "SELECT 1 FROM public.araclar WHERE arac_id = @id AND durum = 'MUSAIT' FOR NO KEY UPDATE",
                    baglanti, islem))
                {
                    musaitlik.Parameters.AddWithValue("id", seciliAracId);
                    if (musaitlik.ExecuteScalar() is null)
                    {
                        btnKiralamaOlustu.Enabled = !baslangicAracId.HasValue;
                        MessageBox.Show(this, "Bu araç artık müsait değil.");
                        return;
                    }
                }

                using var komut = new Npgsql.NpgsqlCommand(sorgu, baglanti, islem);
                komut.Parameters.AddWithValue("kullaniciId", kullaniciId.Value);
                komut.Parameters.AddWithValue("aracId", seciliAracId);
                komut.Parameters.AddWithValue("alisSubesiId", Convert.ToInt32(cmbAlisSubesi.SelectedValue));
                komut.Parameters.AddWithValue("teslimSubesiId", Convert.ToInt32(cmbTeslimSubesi.SelectedValue));
                komut.Parameters.AddWithValue("alisTarihi", NpgsqlTypes.NpgsqlDbType.Date, alisTarihi);
                komut.Parameters.AddWithValue("teslimTarihi", NpgsqlTypes.NpgsqlDbType.Date, teslimTarihi);
                komut.ExecuteNonQuery();
                islem.Commit();

                MessageBox.Show(this, "Kiralama oluşturuldu ve onay bekliyor.");
                if (baslangicAracId.HasValue)
                    DialogResult = DialogResult.OK;
            }
            catch (Exception hata)
            {
                MessageBox.Show("Kiralama oluşturulamadı: " + hata.Message);
            }
        }

        private void UcretHesapla()
        {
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

        private void OzetiGuncelle(DataRow? arac)
        {
            int? aracId = arac?.Field<int>("arac_id");
            if (ozetAracId == aracId) return;
            ozetAracId = aracId;
            foreach (Control eski in ozetFotografi.Controls.Cast<Control>().ToArray())
                eski.Dispose();
            Control gorsel = arac is null ? new AracCizimi() : new AracGorseli(AracKartlari.GorselAdresi(arac), kapla: true);
            gorsel.Dock = DockStyle.Fill;
            ozetFotografi.Controls.Add(gorsel);
        }
    }
}
