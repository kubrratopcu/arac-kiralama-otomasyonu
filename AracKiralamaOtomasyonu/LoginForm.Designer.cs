namespace AracKiralamaOtomasyonu;

partial class LoginForm
{
    private TextBox txtEmail = null!;
    private TextBox txtSifre = null!;
    private Button btnGiris = null!;
    private Button btnKayitAc = null!;

    private void InitializeComponent()
    {
        lblBaslik = new Label();
        lblEmail = new Label();
        lblSifre = new Label();
        lblAciklama = new Label();
        lblMarka = new Label();
        lblMarkaAlti = new Label();
        markaPaneli = new Panel();
        gorsel = new Panel();
        txtEmail = new TextBox();
        txtSifre = new TextBox();
        btnGiris = new Button();
        btnKayitAc = new Button();
        button1 = new Button();
        markaPaneli.SuspendLayout();
        SuspendLayout();
        // 
        // lblBaslik
        // 
        lblBaslik.AutoSize = true;
        lblBaslik.Font = new Font("Segoe UI Semibold", 23F);
        lblBaslik.Location = new Point(351, 42);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(278, 84);
        lblBaslik.TabIndex = 1;
        lblBaslik.Text = "Giriş yap";
        // 
        // lblEmail
        // 
        lblEmail.AutoSize = true;
        lblEmail.Location = new Point(354, 145);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new Size(108, 37);
        lblEmail.TabIndex = 0;
        lblEmail.Text = "E-posta";
        // 
        // lblSifre
        // 
        lblSifre.AutoSize = true;
        lblSifre.Location = new Point(354, 218);
        lblSifre.Name = "lblSifre";
        lblSifre.Size = new Size(69, 37);
        lblSifre.TabIndex = 2;
        lblSifre.Text = "Şifre";
        // 
        // lblAciklama
        // 
        lblAciklama.AutoSize = true;
        lblAciklama.ForeColor = Color.FromArgb(88, 94, 100);
        lblAciklama.Location = new Point(354, 96);
        lblAciklama.Name = "lblAciklama";
        lblAciklama.Size = new Size(454, 37);
        lblAciklama.TabIndex = 2;
        lblAciklama.Text = "Devam etmek için hesabına giriş yap.";
        // 
        // lblMarka
        // 
        lblMarka.AutoSize = true;
        lblMarka.Font = new Font("Segoe UI Semibold", 25F);
        lblMarka.ForeColor = Color.White;
        lblMarka.Location = new Point(30, 38);
        lblMarka.Name = "lblMarka";
        lblMarka.Size = new Size(459, 89);
        lblMarka.TabIndex = 0;
        lblMarka.Text = "Araç Kiralama";
        // 
        // lblMarkaAlti
        // 
        lblMarkaAlti.AutoSize = true;
        lblMarkaAlti.ForeColor = Color.FromArgb(222, 224, 228);
        lblMarkaAlti.Location = new Point(35, 97);
        lblMarkaAlti.Name = "lblMarkaAlti";
        lblMarkaAlti.Size = new Size(291, 37);
        lblMarkaAlti.TabIndex = 1;
        lblMarkaAlti.Text = "Filo ve kiralama sistemi";
        // 
        // markaPaneli
        // 
        markaPaneli.BackColor = Color.FromArgb(29, 33, 39);
        markaPaneli.Controls.Add(lblMarka);
        markaPaneli.Controls.Add(lblMarkaAlti);
        markaPaneli.Controls.Add(gorsel);
        markaPaneli.Dock = DockStyle.Left;
        markaPaneli.Location = new Point(0, 0);
        markaPaneli.Name = "markaPaneli";
        markaPaneli.Size = new Size(308, 626);
        markaPaneli.TabIndex = 0;
        // 
        // gorsel
        // 
        gorsel.Location = new Point(13, 178);
        gorsel.Name = "gorsel";
        gorsel.Size = new Size(281, 144);
        gorsel.TabIndex = 2;
        gorsel.Paint += Gorsel_Paint;
        // 
        // txtEmail
        // 
        txtEmail.AccessibleName = "E-posta";
        txtEmail.Location = new Point(354, 170);
        txtEmail.MaxLength = 100;
        txtEmail.Name = "txtEmail";
        txtEmail.PlaceholderText = "ornek@eposta.com";
        txtEmail.Size = new Size(330, 43);
        txtEmail.TabIndex = 1;
        // 
        // txtSifre
        // 
        txtSifre.AccessibleName = "Şifre";
        txtSifre.Location = new Point(354, 243);
        txtSifre.Name = "txtSifre";
        txtSifre.Size = new Size(275, 43);
        txtSifre.TabIndex = 3;
        txtSifre.UseSystemPasswordChar = true;
        // 
        // btnGiris
        // 
        btnGiris.BackColor = Color.FromArgb(249, 181, 87);
        btnGiris.Cursor = Cursors.Hand;
        btnGiris.FlatAppearance.BorderSize = 0;
        btnGiris.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 197, 116);
        btnGiris.FlatStyle = FlatStyle.Flat;
        btnGiris.Font = new Font("Segoe UI Semibold", 10F);
        btnGiris.ForeColor = Color.FromArgb(36, 40, 46);
        btnGiris.Location = new Point(354, 297);
        btnGiris.Name = "btnGiris";
        btnGiris.Size = new Size(330, 43);
        btnGiris.TabIndex = 4;
        btnGiris.Text = "Giriş Yap";
        btnGiris.UseVisualStyleBackColor = false;
        // 
        // btnKayitAc
        // 
        btnKayitAc.BackColor = Color.White;
        btnKayitAc.Cursor = Cursors.Hand;
        btnKayitAc.FlatAppearance.BorderSize = 0;
        btnKayitAc.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 246, 242);
        btnKayitAc.FlatStyle = FlatStyle.Flat;
        btnKayitAc.ForeColor = Color.FromArgb(136, 68, 13);
        btnKayitAc.Location = new Point(354, 353);
        btnKayitAc.Name = "btnKayitAc";
        btnKayitAc.Size = new Size(330, 38);
        btnKayitAc.TabIndex = 5;
        btnKayitAc.Text = "Hesabın yok mu?  Kayıt ol";
        btnKayitAc.UseVisualStyleBackColor = false;
        // 
        // button1
        // 
        button1.Location = new Point(635, 243);
        button1.Name = "button1";
        button1.Size = new Size(55, 43);
        button1.TabIndex = 6;
        button1.Text = "👁";
        button1.UseVisualStyleBackColor = true;
        button1.Click += button1_Click;
        // 
        // LoginForm
        // 
        AcceptButton = btnGiris;
        AccessibleName = "Şifreyi göster";
        AutoScaleDimensions = new SizeF(192F, 192F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        ClientSize = new Size(1119, 626);
        Controls.Add(button1);
        Controls.Add(markaPaneli);
        Controls.Add(lblBaslik);
        Controls.Add(lblAciklama);
        Controls.Add(lblEmail);
        Controls.Add(txtEmail);
        Controls.Add(lblSifre);
        Controls.Add(txtSifre);
        Controls.Add(btnGiris);
        Controls.Add(btnKayitAc);
        Font = new Font("Segoe UI", 10F);
        ForeColor = Color.FromArgb(36, 40, 46);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Araç Kiralama – Giriş";
        markaPaneli.ResumeLayout(false);
        markaPaneli.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblBaslik;
    private Label lblEmail;
    private Label lblSifre;
    private Label lblAciklama;
    private Label lblMarka;
    private Label lblMarkaAlti;
    private Panel markaPaneli;
    private Panel gorsel;
    protected internal Button button1;
}
