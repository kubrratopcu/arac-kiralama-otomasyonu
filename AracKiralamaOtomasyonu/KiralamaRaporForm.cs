using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AracKiralamaOtomasyonu
{
    public partial class KiralamaRaporForm : Form
    {
        public KiralamaRaporForm()
        {
            InitializeComponent();
            var alanlar = ModulArayuzu.Alanlar((label1, cmbRapor));
            ModulArayuzu.Kur(this, "Kiralama raporları", "Gelir, araç ve müşteri raporlarından birini seçin.",
                alanlar, ModulArayuzu.Islemler(btnRaporGoster), dgvRapor);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Önce bir rapor seçilip seçilmediğini kontrol ediyoruz.
            if (cmbRapor.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen bir rapor seçin.");
                return;
            }

            // Seçilen rapora göre çalıştırılacak SQL sorgusunu belirliyoruz.
            string sorgu = "";

            switch (cmbRapor.SelectedIndex)
            {
                case 0:
                    // Bütün kiralama kayıtlarını sayıyoruz.
                    sorgu = """
            SELECT COUNT(*) AS toplam_kiralama
            FROM kiralamalar
            """;
                    break;

                case 1:
                    // Yalnızca tamamlanan kiralamaların ücretlerini topluyoruz.
                    sorgu = """
            SELECT COALESCE(SUM(toplam_ucret), 0) AS toplam_gelir
            FROM kiralamalar
            WHERE kiralama_durumu = 'TAMAMLANDI'
            """;
                    break;

                case 2:
                    // Kiralamaları alış tarihlerinin yılı ve ayına göre sayıyoruz.
                    sorgu = """
            SELECT TO_CHAR(alis_tarihi, 'YYYY-MM') AS ay,
                   COUNT(*) AS kiralama_sayisi
            FROM kiralamalar
            GROUP BY TO_CHAR(alis_tarihi, 'YYYY-MM')
            ORDER BY ay
            """;
                    break;

                case 3:
                    // Araçları kiralanma sayılarına göre sıralıyoruz.
                    sorgu = """
            SELECT a.plaka,
                   ma.marka_adi,
                   mo.model_adi,
                   COUNT(*) AS kiralama_sayisi
            FROM kiralamalar k
            JOIN araclar a ON k.arac_id = a.arac_id
            LEFT JOIN modeller mo ON a.model_id = mo.model_id
            LEFT JOIN markalar ma ON mo.marka_id = ma.marka_id
            GROUP BY a.arac_id, a.plaka, ma.marka_adi, mo.model_adi
            ORDER BY kiralama_sayisi DESC, a.plaka
            """;
                    break;

                case 4:
                    // Her müşterinin kiralama sayısını gösteriyoruz.
                    sorgu = """
            SELECT u.kullanici_id,
                   u.ad_soyad,
                   COUNT(k.kiralama_id) AS kiralama_sayisi
            FROM kullanicilar u
            LEFT JOIN kiralamalar k ON k.kullanici_id = u.kullanici_id
            WHERE u.rol = 'MUSTERI'
            GROUP BY u.kullanici_id, u.ad_soyad
            ORDER BY kiralama_sayisi DESC, u.ad_soyad
            """;
                    break;
            }

            try
            {
                // Sorgunun sonucunu tablodaki verilere bağlıyoruz.
                dgvRapor.DataSource = DbHelper.GetDataTable(sorgu);
            }
            catch (Exception hata)
            {
                MessageBox.Show("Rapor yüklenemedi: " + hata.Message);
            }
        }

        private void KiralamaRaporForm_Load(object sender, EventArgs e)
        {
            // Raporda seçilebilecek sorguları listeye ekliyoruz.
            cmbRapor.Items.Add("Toplam kiralama sayısı");
            cmbRapor.Items.Add("Tamamlanan kiralamaların geliri");
            cmbRapor.Items.Add("Aylara göre kiralama sayısı");
            cmbRapor.Items.Add("En çok kiralanan araçlar");
            cmbRapor.Items.Add("Müşterilere göre kiralama sayısı");

            // Kullanıcının listeden seçim yapmasını sağlıyoruz.
            cmbRapor.DropDownStyle = ComboBoxStyle.DropDownList;
        }
    }
}
