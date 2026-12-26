using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Npgsql;

namespace AracKiralamaOtomasyonu
{
    public partial class ModelForm : Form
    {
        public ModelForm()
        {
            InitializeComponent();
            var alanlar = ModulArayuzu.Alanlar((label1, cmbMarka), (label2, txtModelAdi),
                (label3, cmbKasaTipi), (label4, cmbYakitTipi), (label5, cmbVitesTipi));
            ModulArayuzu.Kur(this, "Model yönetimi", "Filo modellerini ve teknik özelliklerini düzenleyin.",
                alanlar, ModulArayuzu.Islemler(btnModelEkle, btnModelListele, btnModelGuncelle, btnModelSil), dgvModeller);
        }

        private void btnModelListele_Click(object sender, EventArgs e)
        {
            // Modelleri bağlı oldukları markaların adlarıyla birlikte getiriyoruz.
            string sorgu = """
    SELECT modeller.model_id,
           markalar.marka_adi,
           modeller.model_adi,
           modeller.kasa_tipi,
           modeller.yakit_tipi,
           modeller.vites_tipi
    FROM modeller
    LEFT JOIN markalar ON modeller.marka_id = markalar.marka_id
    ORDER BY markalar.marka_adi, modeller.model_adi
    """;

            // Gelen kayıtları ekrandaki tabloya aktarıyoruz.
            dgvModeller.DataSource = DbHelper.GetDataTable(sorgu);
        }

        private void ModelForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Markaları veritabanından getiriyoruz.
                cmbMarka.DataSource = DbHelper.GetDataTable(
                    "SELECT marka_id, marka_adi FROM markalar ORDER BY marka_adi"
                );

                // Kullanıcı marka adını görür, program marka numarasını kullanır.
                cmbMarka.DisplayMember = "marka_adi";
                cmbMarka.ValueMember = "marka_id";

                // Başlangıçta kullanıcıdan marka seçmesini istiyoruz.
                cmbMarka.SelectedIndex = -1;

                // Kasa tipi seçeneklerini ekliyoruz.
                cmbKasaTipi.Items.AddRange(new object[]
                {
        "SUV", "Sedan", "Hatchback"
                });

                // Yakıt tipi seçeneklerini ekliyoruz.
                cmbYakitTipi.Items.AddRange(new object[]
                {
        "Benzin", "Dizel", "Hibrit", "Elektrik"
                });

                // Vites tipi seçeneklerini ekliyoruz.
                cmbVitesTipi.Items.AddRange(new object[]
                {
        "Otomatik", "Manuel"
                });
            }
            catch (Exception hata)
            {
                MessageBox.Show("Markalar yüklenemedi: " + hata.Message);
            }
        }

        private void btnModelEkle_Click(object sender, EventArgs e)
        {
            // Model adı ve bütün seçimler doldurulmuş mu kontrol ediyoruz.
            if (cmbMarka.SelectedValue == null ||
                string.IsNullOrWhiteSpace(txtModelAdi.Text) ||
                cmbKasaTipi.SelectedItem == null ||
                cmbYakitTipi.SelectedItem == null ||
                cmbVitesTipi.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bütün model bilgilerini doldurun.");
                return;
            }

            // Seçilen ve yazılan bilgileri alıyoruz.
            int markaId = Convert.ToInt32(cmbMarka.SelectedValue);
            string modelAdi = txtModelAdi.Text.Trim();
            string kasaTipi = cmbKasaTipi.SelectedItem.ToString()!;
            string yakitTipi = cmbYakitTipi.SelectedItem.ToString()!;
            string vitesTipi = cmbVitesTipi.SelectedItem.ToString()!;

            try
            {
                // Yeni modeli seçilen markaya bağlı olarak kaydediyoruz.
                string sorgu = """
        INSERT INTO modeller
            (marka_id, model_adi, kasa_tipi, yakit_tipi, vites_tipi)
        VALUES
            (@markaId, @modelAdi, @kasaTipi, @yakitTipi, @vitesTipi)
        """;

                DbHelper.ExecuteNonQuery(
                    sorgu,
                    new NpgsqlParameter("markaId", markaId),
                    new NpgsqlParameter("modelAdi", modelAdi),
                    new NpgsqlParameter("kasaTipi", kasaTipi),
                    new NpgsqlParameter("yakitTipi", yakitTipi),
                    new NpgsqlParameter("vitesTipi", vitesTipi)
                );

                MessageBox.Show("Model başarıyla eklendi.");

                // Yeni giriş için model adı kutusunu temizliyoruz.
                txtModelAdi.Clear();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Model eklenemedi: " + hata.Message);
            }
        }

        private void dgvModeller_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Başlık satırına veya yeni kayıt satırına tıklanırsa işlem yapmıyoruz.
            if (e.RowIndex < 0 || dgvModeller.Rows[e.RowIndex].IsNewRow)
            {
                return;
            }

            // Tıklanan satırı alıyoruz.
            DataGridViewRow satir = dgvModeller.Rows[e.RowIndex];

            // Model bilgilerini ilgili kutulara yerleştiriyoruz.
            txtModelAdi.Text = satir.Cells["model_adi"].Value?.ToString() ?? "";

            cmbMarka.SelectedIndex = cmbMarka.FindStringExact(
                satir.Cells["marka_adi"].Value?.ToString() ?? "");

            cmbKasaTipi.SelectedItem =
                satir.Cells["kasa_tipi"].Value?.ToString();

            cmbYakitTipi.SelectedItem =
                satir.Cells["yakit_tipi"].Value?.ToString();

            cmbVitesTipi.SelectedItem =
                satir.Cells["vites_tipi"].Value?.ToString();
        }

        private void btnModelGuncelle_Click(object sender, EventArgs e)
        {
            // Güncellenecek geçerli bir model seçilip seçilmediğini kontrol ediyoruz.
            if (dgvModeller.CurrentRow == null ||
                dgvModeller.CurrentRow.IsNewRow ||
                dgvModeller.CurrentRow.Cells["model_id"].Value == null ||
                dgvModeller.CurrentRow.Cells["model_id"].Value == DBNull.Value)
            {
                MessageBox.Show("Lütfen tablodan bir model seçin.");
                return;
            }

            // Gerekli bilgilerin doldurulup doldurulmadığını kontrol ediyoruz.
            if (cmbMarka.SelectedValue == null ||
                string.IsNullOrWhiteSpace(txtModelAdi.Text) ||
                cmbKasaTipi.SelectedItem == null ||
                cmbYakitTipi.SelectedItem == null ||
                cmbVitesTipi.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bütün model bilgilerini doldurun.");
                return;
            }

            // Seçilen modelin numarasını ve formdaki bilgileri alıyoruz.
            int modelId = Convert.ToInt32(
                dgvModeller.CurrentRow.Cells["model_id"].Value);

            int markaId = Convert.ToInt32(cmbMarka.SelectedValue);
            string modelAdi = txtModelAdi.Text.Trim();
            string kasaTipi = cmbKasaTipi.SelectedItem.ToString()!;
            string yakitTipi = cmbYakitTipi.SelectedItem.ToString()!;
            string vitesTipi = cmbVitesTipi.SelectedItem.ToString()!;

            try
            {
                // Sadece seçilen modelin bilgilerini güncelliyoruz.
                string sorgu = """
        UPDATE modeller
        SET marka_id = @markaId,
            model_adi = @modelAdi,
            kasa_tipi = @kasaTipi,
            yakit_tipi = @yakitTipi,
            vites_tipi = @vitesTipi
        WHERE model_id = @modelId
        """;

                int etkilenenSatir = DbHelper.ExecuteNonQuery(
                    sorgu,
                    new NpgsqlParameter("markaId", markaId),
                    new NpgsqlParameter("modelAdi", modelAdi),
                    new NpgsqlParameter("kasaTipi", kasaTipi),
                    new NpgsqlParameter("yakitTipi", yakitTipi),
                    new NpgsqlParameter("vitesTipi", vitesTipi),
                    new NpgsqlParameter("modelId", modelId)
                );

                if (etkilenenSatir == 0)
                {
                    MessageBox.Show("Güncellenecek model bulunamadı.");
                    return;
                }

                MessageBox.Show("Model güncellendi.");
            }
            catch (Exception hata)
            {
                MessageBox.Show("Model güncellenemedi: " + hata.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Tabloda geçerli bir model seçilip seçilmediğini kontrol ediyoruz.
            if (dgvModeller.CurrentRow == null ||
                dgvModeller.CurrentRow.IsNewRow ||
                dgvModeller.CurrentRow.Cells["model_id"].Value == null ||
                dgvModeller.CurrentRow.Cells["model_id"].Value == DBNull.Value)
            {
                MessageBox.Show("Lütfen tablodan silinecek modeli seçin.");
                return;
            }

            // Seçilen modelin numarasını ve adını alıyoruz.
            int modelId = Convert.ToInt32(
                dgvModeller.CurrentRow.Cells["model_id"].Value);

            string modelAdi = dgvModeller.CurrentRow.Cells["model_adi"]
                .Value?.ToString() ?? "";

            // Silme işleminden önce kullanıcıya soruyoruz.
            DialogResult onay = MessageBox.Show(
                $"{modelAdi} modelini silmek istiyor musunuz?",
                "Model Sil",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (onay != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // Modele bağlı araç yoksa modeli siliyoruz.
                string sorgu = """
        DELETE FROM modeller
        WHERE model_id = @modelId
          AND NOT EXISTS (
              SELECT 1
              FROM araclar
              WHERE araclar.model_id = modeller.model_id
          )
        """;

                int etkilenenSatir = DbHelper.ExecuteNonQuery(
                    sorgu,
                    new NpgsqlParameter("modelId", modelId)
                );

                if (etkilenenSatir == 0)
                {
                    MessageBox.Show(
                        "Model bulunamadı veya modele bağlı araç olduğu için silinemedi."
                    );
                    return;
                }

                MessageBox.Show("Model silindi.");
            }
            catch (Exception hata)
            {
                MessageBox.Show("Model silinemedi: " + hata.Message);
            }
        }
    }
}
