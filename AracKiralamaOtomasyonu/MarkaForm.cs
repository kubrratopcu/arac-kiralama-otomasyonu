using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AracKiralamaOtomasyonu
{
    public partial class MarkaForm : Form
    {
        public MarkaForm()
        {
            InitializeComponent();
            var alanlar = ModulArayuzu.Alanlar((lblMarkaAdi, txtMarkaAdi));
            ModulArayuzu.Kur(this, "Marka yönetimi", "Marka ekleyin veya tablodan bir kayıt seçip düzenleyin.",
                alanlar, ModulArayuzu.Islemler(btnMarkaEkle, btnMarkaListele, btnMarkaGuncelle, btnMarkaSil), dgvMarkalar);
        }

        private void btnMarkaListele_Click(object sender, EventArgs e)
        {// Markaları veritabanından adına göre sıralayarak getiriyoruz.
            string sorgu = """
    SELECT marka_id, marka_adi
    FROM markalar
    ORDER BY marka_adi
    """;

            // Gelen markaları ekrandaki tabloya aktarıyoruz.
            dgvMarkalar.DataSource = DbHelper.GetDataTable(sorgu);
        }

        private void btnMarkaEkle_Click(object sender, EventArgs e)
        {
            // Marka adı kutusundaki metni alıyoruz.
            string markaAdi = txtMarkaAdi.Text.Trim();

            // Boş bir marka adı kaydedilmesini engelliyoruz.
            if (string.IsNullOrWhiteSpace(markaAdi))
            {
                MessageBox.Show("Lütfen marka adını yazın.");
                return;
            }

            try
            {
                // Marka adını veritabanına ekliyoruz.
                string sorgu = "INSERT INTO markalar (marka_adi) VALUES (@markaAdi)";

                DbHelper.ExecuteNonQuery(
                    sorgu,
                    new Npgsql.NpgsqlParameter("markaAdi", markaAdi)
                );

                MessageBox.Show("Marka başarıyla eklendi.");

                // Yeni giriş için kutuyu temizliyoruz.
                txtMarkaAdi.Clear();
            }
            catch (Npgsql.PostgresException hata) when (hata.SqlState == "23505")
            {
                MessageBox.Show("Bu marka adı zaten kayıtlı.");
            }
            catch (Exception hata)
            {
                MessageBox.Show("Marka eklenemedi: " + hata.Message);
            }
        }

        private void dgvMarkalar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Başlığa veya boş yeni kayıt satırına tıklanırsa işlem yapmıyoruz.
            if (e.RowIndex < 0 || dgvMarkalar.Rows[e.RowIndex].IsNewRow)
            {
                return;
            }

            // Seçilen markanın adını metin kutusuna aktarıyoruz.
            DataGridViewRow satir = dgvMarkalar.Rows[e.RowIndex];
            txtMarkaAdi.Text = satir.Cells["marka_adi"].Value?.ToString() ?? "";
        }

        private void btnMarkaGuncelle_Click(object sender, EventArgs e)
        {
            // Tabloda geçerli bir marka seçilip seçilmediğini kontrol ediyoruz.
            if (dgvMarkalar.CurrentRow == null ||
                dgvMarkalar.CurrentRow.IsNewRow ||
                dgvMarkalar.CurrentRow.Cells["marka_id"].Value == null ||
                dgvMarkalar.CurrentRow.Cells["marka_id"].Value == DBNull.Value)
            {
                MessageBox.Show("Lütfen tablodan bir marka seçin.");
                return;
            }

            // Seçilen markanın numarasını ve yeni adını alıyoruz.
            int markaId = Convert.ToInt32(
                dgvMarkalar.CurrentRow.Cells["marka_id"].Value);

            string markaAdi = txtMarkaAdi.Text.Trim();

            if (string.IsNullOrWhiteSpace(markaAdi))
            {
                MessageBox.Show("Lütfen marka adını yazın.");
                return;
            }

            try
            {
                // Sadece seçilen markanın adını güncelliyoruz.
                string sorgu = """
        UPDATE markalar
        SET marka_adi = @markaAdi
        WHERE marka_id = @markaId
        """;

                int etkilenenSatir = DbHelper.ExecuteNonQuery(
                    sorgu,
                    new Npgsql.NpgsqlParameter("markaAdi", markaAdi),
                    new Npgsql.NpgsqlParameter("markaId", markaId)
                );

                if (etkilenenSatir == 0)
                {
                    MessageBox.Show("Güncellenecek marka bulunamadı.");
                    return;
                }

                MessageBox.Show("Marka güncellendi.");
            }
            catch (Npgsql.PostgresException hata) when (hata.SqlState == "23505")
            {
                MessageBox.Show("Bu marka adı zaten kayıtlı.");
            }
            catch (Exception hata)
            {
                MessageBox.Show("Marka güncellenemedi: " + hata.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Geçerli bir marka seçilip seçilmediğini kontrol ediyoruz.
            if (dgvMarkalar.CurrentRow == null ||
                dgvMarkalar.CurrentRow.IsNewRow ||
                dgvMarkalar.CurrentRow.Cells["marka_id"].Value == null ||
                dgvMarkalar.CurrentRow.Cells["marka_id"].Value == DBNull.Value)
            {
                MessageBox.Show("Lütfen tablodan silinecek markayı seçin.");
                return;
            }

            // Seçilen markanın numarasını ve adını alıyoruz.
            int markaId = Convert.ToInt32(
                dgvMarkalar.CurrentRow.Cells["marka_id"].Value);

            string markaAdi = dgvMarkalar.CurrentRow.Cells["marka_adi"]
                .Value?.ToString() ?? "";

            // Silmeden önce kullanıcıdan onay istiyoruz.
            DialogResult onay = MessageBox.Show(
                $"{markaAdi} markasını silmek istiyor musunuz?",
                "Marka Sil",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (onay != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // Markaya bağlı model yoksa markayı siliyoruz.
                string sorgu = """
        DELETE FROM markalar
        WHERE marka_id = @markaId
          AND NOT EXISTS (
              SELECT 1
              FROM modeller
              WHERE modeller.marka_id = markalar.marka_id
          )
        """;

                int etkilenenSatir = DbHelper.ExecuteNonQuery(
                    sorgu,
                    new Npgsql.NpgsqlParameter("markaId", markaId)
                );

                if (etkilenenSatir == 0)
                {
                    MessageBox.Show(
                        "Marka bulunamadı veya markaya bağlı model olduğu için silinemedi."
                    );
                    return;
                }

                MessageBox.Show("Marka silindi.");
            }
            catch (Exception hata)
            {
                MessageBox.Show("Marka silinemedi: " + hata.Message);
            }
        }
    }
}
