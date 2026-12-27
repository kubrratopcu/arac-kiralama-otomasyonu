using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AracKiralamaOtomasyonu
{
    public partial class KiralamalarimForm : Form
    {
        // Giriş yapan müşterinin numarasını saklıyoruz.
        private readonly int? kullaniciId;
        private readonly CancellationTokenSource listeIptali = new();
        private bool listeYukleniyor;

        // Formun tasarım ekranında açılmasını sağlar.
        public KiralamalarimForm() : this(null)
        {
        }

        // Giriş yapan müşterinin numarasını alır.
        public KiralamalarimForm(int? girisYapanKullaniciId)
        {
            InitializeComponent();
            ModulArayuzu.Kur(this, "Kiralamalarım", "Aktif kiralamalarınızı ve geçmiş kayıtlarınızı görüntüleyin.",
                null, ModulArayuzu.Islemler(btnKiralamalariListele, btnKiralamaIptal), dgvKiralamalarim);
            kullaniciId = girisYapanKullaniciId;
            Disposed += KaynaklariBirak;
            void KaynaklariBirak(object? sender, EventArgs e)
            {
                Disposed -= KaynaklariBirak;
                listeIptali.Cancel();
                listeIptali.Dispose();
                (dgvKiralamalarim.DataSource as DataTable)?.Dispose();
            }
            if (kullaniciId.HasValue)
                Shown += (sender, e) => btnKiralamalariListele_Click(sender!, e);
        }

        private async void btnKiralamalariListele_Click(object sender, EventArgs e)
        {
            if (listeYukleniyor) return;
            // Müşteri numarası gelmemişse listeleme yapmıyoruz.
            if (kullaniciId == null)
            {
                MessageBox.Show("Kiralamalarınızı görmek için giriş yapmalısınız.");
                return;
            }

            CancellationToken iptal = listeIptali.Token;
            listeYukleniyor = true;
            btnKiralamalariListele.Enabled = btnKiralamaIptal.Enabled = false;
            string dugmeMetni = btnKiralamalariListele.Text;
            btnKiralamalariListele.Text = "Yükleniyor…";
            try
            {
                // Yalnızca giriş yapan müşterinin kiralamalarını getiriyoruz.
                string sorgu = """
        SELECT k.kiralama_id,
               ma.marka_adi,
               mo.model_adi,
               a.plaka,
               k.alis_tarihi,
               k.teslim_tarihi,
               k.toplam_ucret,
               k.kiralama_durumu
        FROM kiralamalar k
        LEFT JOIN araclar a ON k.arac_id = a.arac_id
        LEFT JOIN modeller mo ON a.model_id = mo.model_id
        LEFT JOIN markalar ma ON mo.marka_id = ma.marka_id
        WHERE k.kullanici_id = @kullaniciId
        ORDER BY k.alis_tarihi DESC
        """;

                var veri = await DbHelper.GetDataTableAsync(sorgu, iptal, new Npgsql.NpgsqlParameter("kullaniciId", kullaniciId.Value));
                if (iptal.IsCancellationRequested || IsDisposed || Disposing)
                {
                    veri.Dispose();
                    return;
                }

                var onceki = dgvKiralamalarim.DataSource as DataTable;
                dgvKiralamalarim.DataSource = veri;
                onceki?.Dispose();
            }
            catch (OperationCanceledException) when (iptal.IsCancellationRequested) { }
            catch (Exception hata) when (hata is Npgsql.NpgsqlException or TypeInitializationException)
            {
                if (!iptal.IsCancellationRequested && !IsDisposed && !Disposing)
                    MessageBox.Show(this, "Kiralamalar yüklenemedi. Bağlantıyı kontrol edip listeyi yenileyin.");
            }
            finally
            {
                listeYukleniyor = false;
                if (!iptal.IsCancellationRequested && !IsDisposed && !Disposing)
                {
                    btnKiralamalariListele.Text = dugmeMetni;
                    btnKiralamalariListele.Enabled = btnKiralamaIptal.Enabled = true;
                }
            }
        }

        private void btnKiralamaIptal_Click(object sender, EventArgs e)
        {
            // Giriş yapan müşterinin numarası var mı kontrol ediyoruz.
            if (kullaniciId == null)
            {
                MessageBox.Show("Kiralama iptal etmek için giriş yapmalısınız.");
                return;
            }

            // Tabloda geçerli bir kiralama seçilip seçilmediğini kontrol ediyoruz.
            if (dgvKiralamalarim.CurrentRow == null ||
                dgvKiralamalarim.CurrentRow.IsNewRow ||
                dgvKiralamalarim.CurrentRow.Cells["kiralama_id"].Value == null ||
                dgvKiralamalarim.CurrentRow.Cells["kiralama_id"].Value == DBNull.Value)
            {
                MessageBox.Show("Lütfen iptal edilecek kiralamayı seçin.");
                return;
            }

            // Seçilen kiralamanın numarasını alıyoruz.
            int kiralamaId = Convert.ToInt32(
                dgvKiralamalarim.CurrentRow.Cells["kiralama_id"].Value
            );

            // İşlemden önce müşteriye soruyoruz.
            DialogResult onay = MessageBox.Show(
                "Seçtiğiniz kiralamayı iptal etmek istiyor musunuz?",
                "Kiralama İptali",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (onay != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // Sadece müşteriye ait ve onay bekleyen kiralamayı iptal ediyoruz.
                string sorgu = """
        UPDATE kiralamalar
        SET kiralama_durumu = 'IPTAL'
        WHERE kiralama_id = @kiralamaId
          AND kullanici_id = @kullaniciId
          AND kiralama_durumu = 'ONAY_BEKLIYOR'
        """;

                int etkilenenSatir = DbHelper.ExecuteNonQuery(
                    sorgu,
                    new Npgsql.NpgsqlParameter("kiralamaId", kiralamaId),
                    new Npgsql.NpgsqlParameter("kullaniciId", kullaniciId.Value)
                );

                if (etkilenenSatir == 0)
                {
                    MessageBox.Show(
                        "Kiralama bulunamadı veya iptal için uygun durumda değil."
                    );
                    return;
                }

                MessageBox.Show("Kiralama iptal edildi.");

                // Güncel kiralamaları yeniden listeliyoruz.
                btnKiralamalariListele_Click(sender, e);
            }
            catch (Exception hata)
            {
                MessageBox.Show("Kiralama iptal edilemedi: " + hata.Message);
            }
        }
    }
}
