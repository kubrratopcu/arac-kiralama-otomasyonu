namespace AracKiralamaOtomasyonu;
using Npgsql;

public partial class SubeForm : Form
{
    public SubeForm()
    {
        InitializeComponent();
        var alanlar = ModulArayuzu.Alanlar((lblSubeAdi, txtSubeAdi), (lblSehir, txtSehir), (lblAdres, txtAdres));
        ModulArayuzu.Kur(this, "Şube yönetimi", "Şubeleri ekleyin, listeleyin veya güncelleyin.",
            alanlar, ModulArayuzu.Islemler(btnEkle, btnListele, btnGuncelle, btnSil), dgvSubeler);
    }

    private void textBox1_TextChanged(object sender, EventArgs e)
    {

    }

    private void btnListele_Click(object sender, EventArgs e)
    {
        // Şubeleri veritabanından okuyup ekrandaki tabloya aktarıyoruz.
        string sorgu = "SELECT sube_id, sube_adi, sehir, adres " +
            " FROM subeler" +
            " ORDER BY sube_adi";
        dgvSubeler.DataSource = DbHelper.GetDataTable(sorgu);
    }

    private void button1_Click(object sender, EventArgs e)
    {
        // Kullanıcının girdiği şube adı ve şehri alıyoruz.
        string subeAdi = txtSubeAdi.Text.Trim();
        string sehir = txtSehir.Text.Trim();

        // Adres alanı boş bırakılabilir.
        string adres = txtAdres.Text.Trim();

        // Zorunlu alanları kontrol ediyoruz.
        if (string.IsNullOrWhiteSpace(subeAdi) ||
            string.IsNullOrWhiteSpace(sehir))
        {
            MessageBox.Show("Şube adı ve şehir alanlarını doldurun.");
            return;
        }

        try
        {
            // Yeni şubeyi kaydedecek SQL sorgusunu hazırlıyoruz.
            string sorgu = """
        INSERT INTO subeler (sube_adi, sehir, adres)
        VALUES (@subeAdi, @sehir, @adres)
        """;

            // Kullanıcının yazdığı bilgileri sorguya parametre olarak gönderiyoruz.
            DbHelper.ExecuteNonQuery(
                sorgu,
                new NpgsqlParameter("subeAdi", subeAdi),
                new NpgsqlParameter("sehir", sehir),
                new NpgsqlParameter("adres", adres)
            );

            // İşlem tamamlandığında kullanıcıya bilgi veriyoruz.
            MessageBox.Show("Şube başarıyla eklendi.");

            // Yeni işlem için giriş kutularını temizliyoruz.
            txtSubeAdi.Clear();
            txtSehir.Clear();
            txtAdres.Clear();

            // Güncel şube listesini tekrar gösteriyoruz.
            dgvSubeler.DataSource = DbHelper.GetDataTable(
                "SELECT sube_id, sube_adi, sehir, adres" +
                " FROM subeler " +
                "ORDER BY sube_adi"
            );
        }
        catch (Exception hata)
        {
            // Bağlantı veya kayıt sırasında hata oluşursa mesajını gösteriyoruz.
            MessageBox.Show("Şube eklenemedi: " + hata.Message);
        }


    }

    private void dgvSubeler_Click(object sender, EventArgs e)
    {

    }

    private void dgvSubeler_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        // Başlık satırına tıklanırsa işlem yapmıyoruz.
        if (e.RowIndex < 0)
        {
            return;
        }

        // Tıklanan satırı alıyoruz.
        DataGridViewRow secilenSatir = dgvSubeler.Rows[e.RowIndex];

        // Satırdaki bilgileri giriş kutularına aktarıyoruz.
        txtSubeAdi.Text = secilenSatir.Cells["sube_adi"].Value?.ToString() ?? "";
        txtSehir.Text = secilenSatir.Cells["sehir"].Value?.ToString() ?? "";
        txtAdres.Text = secilenSatir.Cells["adres"].Value?.ToString() ?? "";
    }

    private void btnGuncelle_Click(object sender, EventArgs e)
    {
        // Tabloda bir satır seçilip seçilmediğini kontrol ediyoruz.
        if (dgvSubeler.CurrentRow == null ||
            dgvSubeler.CurrentRow.IsNewRow ||
            dgvSubeler.CurrentRow.Cells["sube_id"].Value == null ||
            dgvSubeler.CurrentRow.Cells["sube_id"].Value == DBNull.Value)
        {
            MessageBox.Show("Lütfen güncellenecek şubeyi tablodan seçin.");
            return;
        }

        // Seçilen şubenin numarasını ve kutulardaki bilgileri alıyoruz.
        int subeId = Convert.ToInt32(
            dgvSubeler.CurrentRow.Cells["sube_id"].Value);

        string subeAdi = txtSubeAdi.Text.Trim();
        string sehir = txtSehir.Text.Trim();
        string adres = txtAdres.Text.Trim();

        // Şube adı ve şehir boş bırakılamaz.
        if (string.IsNullOrWhiteSpace(subeAdi) ||
            string.IsNullOrWhiteSpace(sehir))
        {
            MessageBox.Show("Şube adı ve şehir alanlarını doldurun.");
            return;
        }

        try
        {
            // Sadece seçilen şubenin bilgilerini güncelliyoruz.
            string sorgu = """
        UPDATE subeler
        SET sube_adi = @subeAdi,
            sehir = @sehir,
            adres = @adres
        WHERE sube_id = @subeId
        """;

            // Bilgileri sorguya parametre olarak gönderiyoruz.
            int etkilenenSatir = DbHelper.ExecuteNonQuery(
                sorgu,
                new NpgsqlParameter("subeAdi", subeAdi),
                new NpgsqlParameter("sehir", sehir),
                new NpgsqlParameter("adres", adres),
                new NpgsqlParameter("subeId", subeId)
            );

            // Kayıt bulunamadıysa kullanıcıya bilgi veriyoruz.
            if (etkilenenSatir == 0)
            {
                MessageBox.Show("Güncellenecek şube bulunamadı.");
                return;
            }

            MessageBox.Show("Şube güncellendi.");
        }
        catch (Exception hata)
        {
            MessageBox.Show("Şube güncellenemedi: " + hata.Message);
            return;
        }

        try
        {
            // Güncel kayıtları tekrar listeliyoruz.
            dgvSubeler.DataSource = DbHelper.GetDataTable(
                "SELECT sube_id, sube_adi, sehir, adres " +
                "FROM subeler ORDER BY sube_adi"
            );
        }
        catch (Exception hata)
        {
            // Güncelleme başarılı olsa bile listeleme ayrı bir işlem.
            MessageBox.Show("Şube güncellendi, ancak liste yenilenemedi: " + hata.Message);
        }
    }

    private void btnSil_Click(object sender, EventArgs e)
    {
        // Silinecek geçerli bir satır olup olmadığını kontrol ediyoruz.
        if (dgvSubeler.CurrentRow == null ||
            dgvSubeler.CurrentRow.IsNewRow ||
            dgvSubeler.CurrentRow.Cells["sube_id"].Value == null ||
            dgvSubeler.CurrentRow.Cells["sube_id"].Value == DBNull.Value)
        {
            MessageBox.Show("Lütfen silinecek şubeyi tablodan seçin.");
            return;
        }

        // Seçilen şubenin numarasını ve adını alıyoruz.
        int subeId = Convert.ToInt32(
            dgvSubeler.CurrentRow.Cells["sube_id"].Value);

        string subeAdi = dgvSubeler.CurrentRow.Cells["sube_adi"]
            .Value?.ToString() ?? "";

        // Silme işleminden önce kullanıcıdan onay istiyoruz.
        DialogResult onay = MessageBox.Show(
            $"{subeAdi} şubesini silmek istiyor musunuz?",
            "Şube Sil",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        );

        // Kullanıcı Hayır derse işlemi durduruyoruz.
        if (onay != DialogResult.Yes)
        {
            return;
        }

        try
        {
            // Yalnızca seçilen şubeyi siliyoruz.
            string sorgu = "DELETE FROM subeler WHERE sube_id = @subeId";

            int etkilenenSatir = DbHelper.ExecuteNonQuery(
                sorgu,
                new NpgsqlParameter("subeId", subeId)
            );

            if (etkilenenSatir == 0)
            {
                MessageBox.Show("Silinecek şube bulunamadı.");
                return;
            }

            MessageBox.Show("Şube silindi.");
        }
        catch (PostgresException hata) when (hata.SqlState == "23503")
        {
            // Şube bir kiralama kaydında kullanılıyorsa silinemez.
            MessageBox.Show("Bu şube kiralama kayıtlarında kullanıldığı için silinemez.");
            return;
        }
        catch (Exception hata)
        {
            MessageBox.Show("Şube silinemedi: " + hata.Message);
            return;
        }

        try
        {
            // Silme işleminden sonra listeyi yeniliyoruz.
            dgvSubeler.DataSource = DbHelper.GetDataTable(
                "SELECT sube_id, sube_adi, sehir, adres " +
                "FROM subeler ORDER BY sube_adi"
            );
        }
        catch (Exception hata)
        {
            MessageBox.Show("Şube silindi, ancak liste yenilenemedi: " + hata.Message);
        }
    }
}
