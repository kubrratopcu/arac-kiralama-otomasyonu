namespace AracKiralamaOtomasyonu;

partial class LoginForm
{
    private TextBox txtEmail = null!;
    private TextBox txtSifre = null!;
    private Button btnGiris = null!;
    private Button btnKayitAc = null!;

    private void InitializeComponent()
    {
        Label lblBaslik = new Label();
        Label lblEmail = new Label();
        Label lblSifre = new Label();
        Label lblAciklama = new Label();
        Label lblMarka = new Label();
        Label lblMarkaAlti = new Label();
        Panel markaPaneli = new Panel();
        Panel gorsel = new Panel();
        txtEmail = new TextBox();
        txtSifre = new TextBox();
        btnGiris = new Button();
        btnKayitAc = new Button();
        SuspendLayout();

        markaPaneli.BackColor = Color.FromArgb(17, 31, 47);
        markaPaneli.Dock = DockStyle.Left;
        markaPaneli.Width = 308;
        lblMarka.AutoSize = true;
        lblMarka.ForeColor = Color.White;
        lblMarka.Font = new Font("Segoe UI Semibold", 25F);
        lblMarka.Location = new Point(30, 38);
        lblMarka.Text = "Araç Kiralama";
        lblMarkaAlti.AutoSize = true;
        lblMarkaAlti.ForeColor = Color.FromArgb(173, 241, 211);
        lblMarkaAlti.Location = new Point(35, 97);
        lblMarkaAlti.Text = "Filo ve kiralama sistemi";
        gorsel.Location = new Point(13, 178);
        gorsel.Size = new Size(281, 144);
        gorsel.Paint += Gorsel_Paint;
        markaPaneli.Controls.Add(lblMarka);
        markaPaneli.Controls.Add(lblMarkaAlti);
        markaPaneli.Controls.Add(gorsel);
        markaPaneli.TabStop = false;

        lblBaslik.AutoSize = true;
        lblBaslik.Font = new Font("Segoe UI Semibold", 23F);
        lblBaslik.Location = new Point(351, 42);
        lblBaslik.Text = "Giriş yap";

        lblAciklama.AutoSize = true;
        lblAciklama.ForeColor = Color.FromArgb(82, 99, 116);
        lblAciklama.Location = new Point(354, 96);
        lblAciklama.Text = "Devam etmek için hesabına giriş yap.";

        lblEmail.AutoSize = true;
        lblEmail.Location = new Point(354, 145);
        lblEmail.Text = "E-posta";
        lblEmail.TabIndex = 0;

        txtEmail.Location = new Point(354, 170);
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new Size(330, 29);
        txtEmail.MaxLength = 100;
        txtEmail.PlaceholderText = "ornek@eposta.com";
        txtEmail.AccessibleName = "E-posta";
        txtEmail.TabIndex = 1;

        lblSifre.AutoSize = true;
        lblSifre.Location = new Point(354, 218);
        lblSifre.Text = "Şifre";
        lblSifre.TabIndex = 2;

        txtSifre.Location = new Point(354, 243);
        txtSifre.Name = "txtSifre";
        txtSifre.Size = new Size(330, 29);
        txtSifre.AccessibleName = "Şifre";
        txtSifre.TabIndex = 3;
        txtSifre.UseSystemPasswordChar = true;

        btnGiris.BackColor = Color.FromArgb(0, 102, 87);
        btnGiris.FlatStyle = FlatStyle.Flat;
        btnGiris.FlatAppearance.BorderSize = 0;
        btnGiris.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 84, 72);
        btnGiris.ForeColor = Color.White;
        btnGiris.Font = new Font("Segoe UI Semibold", 10F);
        btnGiris.Location = new Point(354, 297);
        btnGiris.Name = "btnGiris";
        btnGiris.Size = new Size(330, 43);
        btnGiris.TabIndex = 4;
        btnGiris.Text = "Giriş Yap";
        btnGiris.UseVisualStyleBackColor = false;
        btnGiris.Cursor = Cursors.Hand;

        btnKayitAc.Location = new Point(354, 353);
        btnKayitAc.Name = "btnKayitAc";
        btnKayitAc.Size = new Size(330, 38);
        btnKayitAc.TabIndex = 5;
        btnKayitAc.Text = "Hesabın yok mu?  Kayıt ol";
        btnKayitAc.FlatStyle = FlatStyle.Flat;
        btnKayitAc.FlatAppearance.BorderSize = 0;
        btnKayitAc.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 247, 248);
        btnKayitAc.BackColor = Color.White;
        btnKayitAc.ForeColor = Color.FromArgb(0, 102, 87);
        btnKayitAc.UseVisualStyleBackColor = false;
        btnKayitAc.Cursor = Cursors.Hand;

        AcceptButton = btnGiris;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        ClientSize = new Size(733, 436);
        Font = new Font("Segoe UI", 10F);
        ForeColor = Color.FromArgb(17, 31, 47);
        Controls.Add(markaPaneli);
        Controls.Add(lblBaslik);
        Controls.Add(lblAciklama);
        Controls.Add(lblEmail);
        Controls.Add(txtEmail);
        Controls.Add(lblSifre);
        Controls.Add(txtSifre);
        Controls.Add(btnGiris);
        Controls.Add(btnKayitAc);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Araç Kiralama – Giriş";
        ResumeLayout(false);
        PerformLayout();
    }
}
