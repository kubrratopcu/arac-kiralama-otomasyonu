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
        private DataTable? modeller;
        private DataTable? markalar;
        private int? seciliModelId;
        private bool secimYukleniyor;
        private bool yeniModelGiriliyor;
        private readonly TextBox yeniModelAdi = new() { MaxLength = 50, Dock = DockStyle.Fill, AccessibleName = "Yeni model adı" };
        private readonly Button yeni = new() { Text = "Yeni model" };

        public ModelForm()
        {
            InitializeComponent();
            cmbMarka.DropDownStyle = cmbKasaTipi.DropDownStyle = cmbYakitTipi.DropDownStyle =
                cmbVitesTipi.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbModelAdi.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbModelAdi.MaxDropDownItems = 12;
            cmbKasaTipi.Items.AddRange(["SUV", "Sedan", "Hatchback"]);
            cmbYakitTipi.Items.AddRange(["Benzin", "Dizel", "Hibrit", "Elektrik"]);
            cmbVitesTipi.Items.AddRange(["Otomatik", "Manuel"]);
            btnModelListele.Text = "Yenile";
            var modelAlani = new Panel { Height = cmbModelAdi.PreferredHeight };
            cmbModelAdi.Dock = DockStyle.Fill;
            cmbModelAdi.AccessibleName = "Model adı";
            modelAlani.Controls.Add(cmbModelAdi);
            modelAlani.Controls.Add(yeniModelAdi);
            void ModelAlaniBoyutlandir() =>
                modelAlani.Height = Math.Max(cmbModelAdi.PreferredHeight, yeniModelAdi.PreferredHeight);
            cmbModelAdi.FontChanged += (_, _) => ModelAlaniBoyutlandir();
            Shown += (_, _) => ModelAlaniBoyutlandir();
            DpiChanged += (_, _) => ModelAlaniBoyutlandir();
            yeni.Click += (_, _) =>
            {
                if (yeniModelGiriliyor) MarkaModelleriniGoster();
                else if (cmbMarka.SelectedValue is int)
                {
                    YeniModelModu(true);
                    SecimiTemizle();
                    yeniModelAdi.Focus();
                }
            };
            var alanlar = ModulArayuzu.Alanlar((label1, cmbMarka), (label2, modelAlani),
                (label3, cmbKasaTipi), (label4, cmbYakitTipi), (label5, cmbVitesTipi));
            ModulArayuzu.Kur(this, "Model yönetimi", "Kayıtlı modelleri görmek için marka seçin.",
                alanlar, ModulArayuzu.Islemler(btnModelGuncelle, yeni, btnModelEkle, btnModelSil, btnModelListele), dgvModeller);
            YeniModelModu(false);

            cmbMarka.SelectedIndexChanged += (_, _) =>
            {
                if (secimYukleniyor) return;
                MarkaModelleriniGoster();
            };
            cmbModelAdi.SelectionChangeCommitted += (_, _) =>
            {
                if (cmbModelAdi.SelectedItem is DataRowView secili) ModeliSec(secili.Row);
            };
            dgvModeller.DataBindingComplete += (_, _) =>
            {
                if (dgvModeller.Columns["model_id"] is { } modelId) modelId.Visible = false;
                if (dgvModeller.Columns["marka_id"] is { } markaId) markaId.Visible = false;
            };
            Disposed += (_, _) =>
            {
                modeller?.Dispose();
                markalar?.Dispose();
            };
            SecimiTemizle();
        }

        private void ModelForm_Load(object sender, EventArgs e) => FiloArayuzu.Islem(this, () =>
        {
            markalar = FiloVeri.Markalar();
            FiloArayuzu.Bagla(cmbMarka, markalar);
            cmbMarka.SelectedIndex = -1;
            ListeyiYukle();
        });

        private void btnModelListele_Click(object sender, EventArgs e) => FiloArayuzu.Islem(this, ListeyiYukle);

        private void ListeyiYukle()
        {
            var veri = DbHelper.GetDataTable("""
                SELECT m.model_id, m.marka_id, b.marka_adi, m.model_adi, m.kasa_tipi, m.yakit_tipi, m.vites_tipi
                FROM public.modeller m LEFT JOIN public.markalar b USING (marka_id)
                ORDER BY b.marka_adi, m.model_adi, m.model_id
                """);
            var eski = modeller;
            modeller = veri;
            dgvModeller.DataSource = veri;
            MarkaModelleriniGoster();
            eski?.Dispose();
        }

        private void MarkaModelleriniGoster()
        {
            YeniModelModu(false);
            ModelSecenekleriniYukle();
            SecimiTemizle();
            if (cmbModelAdi.Items.Count == 0) return;
            cmbModelAdi.SelectedIndex = 0;
            if (cmbModelAdi.SelectedItem is DataRowView model) ModeliSec(model.Row);
        }

        private void YeniModelModu(bool etkin)
        {
            yeniModelGiriliyor = etkin;
            yeniModelAdi.Visible = etkin;
            cmbModelAdi.Visible = !etkin;
            label2.Text = etkin ? "Yeni model adı" : "Model adı";
            yeni.Text = etkin ? "Vazgeç" : "Yeni model";
        }

        private void ModelSecenekleriniYukle()
        {
            cmbModelAdi.DataSource = null;
            cmbModelAdi.Enabled = false;
            if (modeller is null || cmbMarka.SelectedValue is not int markaId) return;
            cmbModelAdi.DisplayMember = "model_adi";
            cmbModelAdi.ValueMember = "model_id";
            cmbModelAdi.DataSource = new DataView(modeller) { RowFilter = $"marka_id = {markaId}" };
            cmbModelAdi.Enabled = cmbModelAdi.Items.Count > 0;
        }

        private void SecimiTemizle()
        {
            seciliModelId = null;
            cmbModelAdi.SelectedIndex = -1;
            yeniModelAdi.Clear();
            cmbKasaTipi.SelectedIndex = cmbYakitTipi.SelectedIndex = cmbVitesTipi.SelectedIndex = -1;
            dgvModeller.ClearSelection();
            EylemleriGuncelle();
        }

        private void EylemleriGuncelle()
        {
            yeni.Enabled = cmbMarka.SelectedValue is int;
            btnModelEkle.Enabled = yeni.Enabled && yeniModelGiriliyor;
            btnModelGuncelle.Enabled = btnModelSil.Enabled = seciliModelId.HasValue;
        }

        private void ModeliSec(DataRow satir)
        {
            secimYukleniyor = true;
            try
            {
                int? markaId = satir.Field<int?>("marka_id");
                if (!Equals(cmbMarka.SelectedValue, markaId))
                {
                    if (markaId.HasValue) cmbMarka.SelectedValue = markaId.Value;
                    else cmbMarka.SelectedIndex = -1;
                    ModelSecenekleriniYukle();
                }

                YeniModelModu(false);
                seciliModelId = satir.Field<int>("model_id");
                if (cmbModelAdi.DataSource is not null) cmbModelAdi.SelectedValue = seciliModelId.Value;
                OzelligiSec(cmbKasaTipi, satir.Field<string>("kasa_tipi"));
                OzelligiSec(cmbYakitTipi, satir.Field<string>("yakit_tipi"));
                OzelligiSec(cmbVitesTipi, satir.Field<string>("vites_tipi"));
                foreach (DataGridViewRow kayit in dgvModeller.Rows)
                    kayit.Selected = kayit.DataBoundItem is DataRowView gorunum && ReferenceEquals(satir, gorunum.Row);
                EylemleriGuncelle();
            }
            finally { secimYukleniyor = false; }
        }

        private static void OzelligiSec(ComboBox kutu, string? deger)
        {
            if (deger is not null && !kutu.Items.Contains(deger)) kutu.Items.Add(deger);
            kutu.SelectedItem = deger;
        }

        private void btnModelEkle_Click(object sender, EventArgs e)
        {
            if (!yeniModelGiriliyor) return;
            if (cmbMarka.SelectedValue == null ||
                string.IsNullOrWhiteSpace(yeniModelAdi.Text) ||
                cmbKasaTipi.SelectedItem == null ||
                cmbYakitTipi.SelectedItem == null ||
                cmbVitesTipi.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bütün model bilgilerini doldurun.");
                return;
            }

            // Seçilen ve yazılan bilgileri alıyoruz.
            int markaId = Convert.ToInt32(cmbMarka.SelectedValue);
            string modelAdi = yeniModelAdi.Text.Trim();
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

                ListeyiYukle();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Model eklenemedi: " + hata.Message);
            }
        }

        private void dgvModeller_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvModeller.Rows[e.RowIndex].DataBoundItem is DataRowView secili)
                ModeliSec(secili.Row);
        }

        private void btnModelGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliModelId is not int modelId) return;

            // Gerekli bilgilerin doldurulup doldurulmadığını kontrol ediyoruz.
            if (cmbMarka.SelectedValue == null ||
                cmbKasaTipi.SelectedItem == null ||
                cmbYakitTipi.SelectedItem == null ||
                cmbVitesTipi.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bütün model bilgilerini doldurun.");
                return;
            }

            string kasaTipi = cmbKasaTipi.SelectedItem.ToString()!;
            string yakitTipi = cmbYakitTipi.SelectedItem.ToString()!;
            string vitesTipi = cmbVitesTipi.SelectedItem.ToString()!;

            try
            {
                // Sadece seçilen modelin bilgilerini güncelliyoruz.
                string sorgu = """
        UPDATE modeller
        SET kasa_tipi = @kasaTipi,
            yakit_tipi = @yakitTipi,
            vites_tipi = @vitesTipi
        WHERE model_id = @modelId
        """;

                int etkilenenSatir = DbHelper.ExecuteNonQuery(
                    sorgu,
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
                ListeyiYukle();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Model güncellenemedi: " + hata.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (seciliModelId is not int modelId) return;
            string modelAdi = modeller!.AsEnumerable().FirstOrDefault(s => s.Field<int>("model_id") == modelId)
                ?.Field<string>("model_adi") ?? "Seçili model";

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
                ListeyiYukle();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Model silinemedi: " + hata.Message);
            }
        }
    }
}
