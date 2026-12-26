using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AracKiralamaOtomasyonu
{
    public partial class YoneticiKiralamaForm : Form
    {
        public YoneticiKiralamaForm()
        {
            InitializeComponent();
            ModulArayuzu.Kur(this, "Kiralama ve teslim", "Bir kayıt seçerek aracı teslim edin veya geri alın.",
                null, ModulArayuzu.Islemler(btnTeslimEt, btnTeslimAl, btnListele), dgvKiralamalar);
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiralamaları müşteri ve araç bilgileriyle birlikte getiriyoruz.
                string sorgu = """
        SELECT k.kiralama_id,
               u.ad_soyad,
               ma.marka_adi,
               mo.model_adi,
               a.plaka,
               k.alis_tarihi,
               k.teslim_tarihi,
               k.toplam_ucret,
               k.kiralama_durumu
        FROM kiralamalar k
        LEFT JOIN kullanicilar u ON k.kullanici_id = u.kullanici_id
        LEFT JOIN araclar a ON k.arac_id = a.arac_id
        LEFT JOIN modeller mo ON a.model_id = mo.model_id
        LEFT JOIN markalar ma ON mo.marka_id = ma.marka_id
        ORDER BY k.alis_tarihi DESC, k.kiralama_id DESC
        """;

                // Gelen kayıtları ekrandaki tabloya aktarıyoruz.
                dgvKiralamalar.DataSource = DbHelper.GetDataTable(sorgu);
            }
            catch (Exception hata)
            {
                MessageBox.Show("Kiralamalar yüklenemedi: " + hata.Message);
            }
        }

        private void btnTeslimEt_Click(object sender, EventArgs e)
        {
            // Tabloda geçerli bir kiralama seçilip seçilmediğini kontrol ediyoruz.
            if (dgvKiralamalar.CurrentRow == null ||
                dgvKiralamalar.CurrentRow.IsNewRow ||
                dgvKiralamalar.CurrentRow.Cells["kiralama_id"].Value == null ||
                dgvKiralamalar.CurrentRow.Cells["kiralama_id"].Value == DBNull.Value)
            {
                MessageBox.Show("Lütfen tablodan bir kiralama seçin.");
                return;
            }

            // Seçilen kiralamanın numarasını alıyoruz.
            int kiralamaId = Convert.ToInt32(
                dgvKiralamalar.CurrentRow.Cells["kiralama_id"].Value
            );

            // İşlemden önce yöneticiye soruyoruz.
            DialogResult onay = MessageBox.Show(
                "Kiralamayı onaylayıp aracı teslim etmek istiyor musunuz?",
                "Araç Teslimi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (onay != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // Sadece onay bekleyen kiralamayı aktif duruma getiriyoruz.
                string sorgu = """
        UPDATE kiralamalar
        SET kiralama_durumu = 'AKTIF'
        WHERE kiralama_id = @kiralamaId
          AND kiralama_durumu = 'ONAY_BEKLIYOR'
        """;

                int etkilenenSatir = DbHelper.ExecuteNonQuery(
                    sorgu,
                    new Npgsql.NpgsqlParameter("kiralamaId", kiralamaId)
                );

                if (etkilenenSatir == 0)
                {
                    MessageBox.Show(
                        "Kiralama bulunamadı veya onay bekleyen durumda değil."
                    );
                    return;
                }

                MessageBox.Show("Kiralama onaylandı ve araç teslim edildi.");

                // Güncel durumu tabloda görmek için listeyi yeniliyoruz.
                btnListele_Click(sender, e);
            }
            catch (Exception hata)
            {
                MessageBox.Show("Araç teslim işlemi yapılamadı: " + hata.Message);
            }
        }

        private void btnTeslimAl_Click(object sender, EventArgs e)
        {
            // Tabloda geçerli bir kiralama seçilip seçilmediğini kontrol ediyoruz.
            if (dgvKiralamalar.CurrentRow == null ||
                dgvKiralamalar.CurrentRow.IsNewRow ||
                dgvKiralamalar.CurrentRow.Cells["kiralama_id"].Value == null ||
                dgvKiralamalar.CurrentRow.Cells["kiralama_id"].Value == DBNull.Value)
            {
                MessageBox.Show("Lütfen tablodan bir kiralama seçin.");
                return;
            }

            // Seçilen kiralamanın numarasını alıyoruz.
            int kiralamaId = Convert.ToInt32(
                dgvKiralamalar.CurrentRow.Cells["kiralama_id"].Value
            );

            // İşlemden önce yöneticiye soruyoruz.
            DialogResult onay = MessageBox.Show(
                "Aracı teslim alıp kiralamayı tamamlamak istiyor musunuz?",
                "Araç Teslim Alma",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (onay != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // Sadece aktif durumdaki kiralamayı tamamlıyoruz.
                string sorgu = """
        UPDATE kiralamalar
        SET kiralama_durumu = 'TAMAMLANDI'
        WHERE kiralama_id = @kiralamaId
          AND kiralama_durumu = 'AKTIF'
        """;

                int etkilenenSatir = DbHelper.ExecuteNonQuery(
                    sorgu,
                    new Npgsql.NpgsqlParameter("kiralamaId", kiralamaId)
                );

                if (etkilenenSatir == 0)
                {
                    MessageBox.Show(
                        "Kiralama bulunamadı veya aktif durumda değil."
                    );
                    return;
                }

                MessageBox.Show("Araç teslim alındı ve kiralama tamamlandı.");

                // Güncel durumu görmek için listeyi yeniliyoruz.
                btnListele_Click(sender, e);
            }
            catch (Exception hata)
            {
                MessageBox.Show("Araç teslim alınamadı: " + hata.Message);
            }
        }
    }
}
