namespace AracKiralamaOtomasyonu;

public partial class LoginForm : Form
{
    private void Gorsel_Paint(object? sender, PaintEventArgs e) => ArayuzTema.GorselBoyama(sender, e);

    public LoginForm()
    {
        // Önce formdaki kutuları ve düğmeyi oluştur.
        InitializeComponent();

        // Düğmeye tıklanınca çalışacak metodu bağla.
        btnGiris.Click += BtnGiris_Click;
        btnKayitAc.Click += BtnKayitAc_Click;
        Load += (_, _) => KimlikGorunumu.Kur(
    this, txtEmail, txtSifre, btnGiris,
    goz: button1, kayitBaglantisi: btnKayitAc);
    }

    // Windows 11 başlık çubuğu renkleri için DWM COLORREF alır.
    [System.Runtime.InteropServices.DllImport("dwmapi.dll", ExactSpelling = true)]
    private static extern int DwmSetWindowAttribute(IntPtr pencere, int ozellik, in int deger, int boyut);

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000) || SystemInformation.HighContrast)
            return;

        const int baslikRengi = 35;
        const int baslikYaziRengi = 36;
        int zemin = ColorTranslator.ToWin32(ArayuzTema.Grafit);
        int metin = ColorTranslator.ToWin32(Color.White);
        _ = DwmSetWindowAttribute(Handle, baslikRengi, in zemin, sizeof(int));
        _ = DwmSetWindowAttribute(Handle, baslikYaziRengi, in metin, sizeof(int));
    }

    private void BtnKayitAc_Click(object? sender, EventArgs e)
    {
        // Kayıt penceresi kapanınca kullanıcı giriş ekranına döner.
        using var kayitFormu = new Form2();
        kayitFormu.Text = "Araç Kiralama – Kayıt Ol";
        kayitFormu.StartPosition = FormStartPosition.CenterParent;
        kayitFormu.ShowDialog(this);
    }

    private void BtnGiris_Click(object? sender, EventArgs e)
    {
        // E-postanın kenarındaki boşlukları temizle, şifreyi olduğu gibi al.
        string email = txtEmail.Text.Trim();
        string sifre = txtSifre.Text;

        if (email.Length == 0 || sifre.Length == 0)
        {
            MessageBox.Show("Lütfen e-posta ve şifreni gir.");
            return;
        }

        try
        {
            // E-posta SQL'e ayrı bir parametre olarak gönderilir.
            const string sql = """
                SELECT kullanici_id, ad_soyad, rol, sifre
                FROM public.kullanicilar
                WHERE email = @email;
                """;
            var emailParametresi = new Npgsql.NpgsqlParameter("email", email);
            var sonuc = DbHelper.GetDataTable(sql, emailParametresi);

            // Hesap yoksa sonuç tablosunun ilk satırına erişmeden dur.
            if (sonuc.Rows.Count == 0
                || !ParolaGuvenligi.Dogrula(sifre, (string)sonuc.Rows[0]["sifre"]))
            {
                MessageBox.Show("E-posta veya şifre hatalı.");
                return;
            }

            var satir = sonuc.Rows[0];
            var oturum = new OturumBilgisi(
                (int)satir["kullanici_id"], (string)satir["ad_soyad"], (string)satir["rol"]);
            if (oturum.Rol is not ("ADMIN" or "MUSTERI"))
            {
                MessageBox.Show("Bu hesabın rolü desteklenmiyor.");
                return;
            }

            // Panel kapanınca parola temizlenmiş olarak giriş ekranına dön.
            using var panel = new AnaPanel(oturum);
            txtSifre.Clear();
            Hide();
            try { panel.ShowDialog(this); }
            finally { Show(); txtSifre.Focus(); }
        }
        catch (Exception hata) when (hata is Npgsql.NpgsqlException or TypeInitializationException)
        {
            MessageBox.Show("Veritabanına erişilemedi. Lütfen bağlantıyı kontrol et.");
        }
    }

    private void button1_Click(object sender, EventArgs e)
    {
    
        // Şifre gizliyse göster, görünüyorsa tekrar gizle.
        txtSifre.UseSystemPasswordChar = !txtSifre.UseSystemPasswordChar;
    
}
}
