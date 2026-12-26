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
        // Tasarımcının formu açabilmesi için parametresiz kurucu kullanıyoruz.
        public KiralamaForm() : this(null)
        {
        }

        public KiralamaForm(int? girisYapanKullaniciId)
        {
            InitializeComponent();

            // Giriş ekranından gelen müşteri numarasını saklıyoruz.
            kullaniciId = girisYapanKullaniciId;

            // Araç seçilince ücreti yeniden hesaplıyoruz.
            cmbArac.SelectedIndexChanged += (sender, e) => UcretHesapla();

            // Alış veya teslim tarihi değişince ücreti yeniden hesaplıyoruz.
            dtpAlis.ValueChanged += (sender, e) => UcretHesapla();
            dtpTeslim.ValueChanged += (sender, e) => UcretHesapla();
        }

        private void KiralamaForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Araçları marka, model ve plakalarıyla birlikte getiriyoruz.
                string aracSorgusu = """
        SELECT araclar.arac_id,
               araclar.gunluk_ucret,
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

                DbHelper.ExecuteNonQuery(
                    sorgu,
                    new Npgsql.NpgsqlParameter("kullaniciId", kullaniciId.Value),
                    new Npgsql.NpgsqlParameter("aracId", Convert.ToInt32(cmbArac.SelectedValue)),
                    new Npgsql.NpgsqlParameter("alisSubesiId", Convert.ToInt32(cmbAlisSubesi.SelectedValue)),
                    new Npgsql.NpgsqlParameter("teslimSubesiId", Convert.ToInt32(cmbTeslimSubesi.SelectedValue)),
                    new Npgsql.NpgsqlParameter("alisTarihi", NpgsqlTypes.NpgsqlDbType.Date) { Value = alisTarihi },
                    new Npgsql.NpgsqlParameter("teslimTarihi", NpgsqlTypes.NpgsqlDbType.Date) { Value = teslimTarihi }
                );

                MessageBox.Show("Kiralama oluşturuldu ve onay bekliyor.");
            }
            catch (Exception hata)
            {
                MessageBox.Show("Kiralama oluşturulamadı: " + hata.Message);
            }
        }

        private void UcretHesapla()
        {
            // Önce başlangıç metnini gösteriyoruz.
            lblToplamUcret.Text = "Toplam ücret: 0 TL";

            // Bir araç seçilmemişse hesaplama yapmıyoruz.
            if (cmbArac.SelectedItem is not System.Data.DataRowView secilenArac)
            {
                return;
            }

            // Teslim tarihi alış tarihinden sonra olmalı.
            DateTime alisTarihi = dtpAlis.Value.Date;
            DateTime teslimTarihi = dtpTeslim.Value.Date;

            if (teslimTarihi <= alisTarihi)
            {
                lblToplamUcret.Text = "Teslim tarihi alış tarihinden sonra olmalı.";
                return;
            }

            // Seçilen aracın günlük ücretini alıyoruz.
            if (secilenArac["gunluk_ucret"] == DBNull.Value)
            {
                lblToplamUcret.Text = "Bu aracın günlük ücreti bulunamadı.";
                return;
            }

            decimal gunlukUcret = Convert.ToDecimal(secilenArac["gunluk_ucret"]);

            // Tarihler arasındaki gün sayısıyla günlük ücreti çarpıyoruz.
            int gunSayisi = (teslimTarihi - alisTarihi).Days;
            decimal toplamUcret = gunSayisi * gunlukUcret;

            // Sonucu ekranda gösteriyoruz.
            lblToplamUcret.Text = $"Toplam ücret: {toplamUcret:N2} TL";
        }
    }
}
