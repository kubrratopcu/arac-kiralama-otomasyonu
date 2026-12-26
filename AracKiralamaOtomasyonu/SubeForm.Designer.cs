namespace AracKiralamaOtomasyonu;

partial class SubeForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        yanPanel = new Panel();
        markaBaslik = new Label();
        markaAlt = new Label();
        textBox1 = new TextBox();
        dgvSubeler = new DataGridView();
        btnListele = new Button();
        lblSubeAdi = new Label();
        lblSehir = new Label();
        lblAdres = new Label();
        txtSubeAdi = new TextBox();
        txtSehir = new TextBox();
        txtAdres = new TextBox();
        btnEkle = new Button();
        btnGuncelle = new Button();
        btnSil = new Button();
        ((System.ComponentModel.ISupportInitialize)dgvSubeler).BeginInit();
        SuspendLayout();
        // 
        // yanPanel
        //
        yanPanel.BackColor = Color.FromArgb(17, 32, 49);
        yanPanel.Dock = DockStyle.Left;
        yanPanel.Size = new Size(190, 650);
        yanPanel.Controls.Add(markaBaslik);
        yanPanel.Controls.Add(markaAlt);
        //
        // markaBaslik
        //
        markaBaslik.AutoSize = true;
        markaBaslik.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        markaBaslik.ForeColor = Color.White;
        markaBaslik.Location = new Point(22, 38);
        markaBaslik.Text = "Araç\nKiralama";
        //
        // markaAlt
        //
        markaAlt.AutoSize = true;
        markaAlt.Font = new Font("Segoe UI", 9F);
        markaAlt.ForeColor = Color.FromArgb(146, 212, 195);
        markaAlt.Location = new Point(24, 124);
        markaAlt.Text = "Şube yönetimi";
        //
        // textBox1
        // 
        textBox1.BackColor = Color.FromArgb(244, 247, 248);
        textBox1.ForeColor = Color.FromArgb(17, 32, 49);
        textBox1.BorderStyle = BorderStyle.None;
        textBox1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        textBox1.Location = new Point(230, 30);
        textBox1.Name = "textBox1";
        textBox1.ReadOnly = true;
        textBox1.Size = new Size(300, 32);
        textBox1.TabIndex = 0;
        textBox1.TabStop = false;
        textBox1.Text = "Şube Yönetimi";
        textBox1.TextChanged += textBox1_TextChanged;
        // 
        // dgvSubeler
        // 
        dgvSubeler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvSubeler.BackgroundColor = Color.White;
        dgvSubeler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvSubeler.Location = new Point(230, 315);
        dgvSubeler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvSubeler.BorderStyle = BorderStyle.None;
        dgvSubeler.Name = "dgvSubeler";
        dgvSubeler.RowHeadersWidth = 51;
        dgvSubeler.Size = new Size(740, 260);
        dgvSubeler.TabIndex = 1;
        dgvSubeler.TabStop = false;
        dgvSubeler.CellClick += dgvSubeler_CellClick;
        dgvSubeler.Click += dgvSubeler_Click;
        // 
        // btnListele
        // 
        btnListele.BackColor = Color.FromArgb(0, 101, 86);
        btnListele.FlatAppearance.BorderSize = 0;
        btnListele.FlatStyle = FlatStyle.Flat;
        btnListele.ForeColor = Color.White;
        btnListele.Location = new Point(230, 258);
        btnListele.Name = "btnListele";
        btnListele.Size = new Size(170, 40);
        btnListele.TabIndex = 2;
        btnListele.Text = "Şubeleri Listele";
        btnListele.UseVisualStyleBackColor = false;
        btnListele.Click += btnListele_Click;
        // 
        // lblSubeAdi
        // 
        lblSubeAdi.AutoSize = true;
        lblSubeAdi.Location = new Point(230, 100);
        lblSubeAdi.Name = "lblSubeAdi";
        lblSubeAdi.Size = new Size(69, 20);
        lblSubeAdi.TabIndex = 3;
        lblSubeAdi.Text = "Şube Adı";
        // 
        // lblSehir
        // 
        lblSehir.AutoSize = true;
        lblSehir.Location = new Point(475, 100);
        lblSehir.Name = "lblSehir";
        lblSehir.Size = new Size(42, 20);
        lblSehir.TabIndex = 4;
        lblSehir.Text = "Şehir";
        // 
        // lblAdres
        // 
        lblAdres.AutoSize = true;
        lblAdres.Location = new Point(720, 100);
        lblAdres.Name = "lblAdres";
        lblAdres.Size = new Size(47, 20);
        lblAdres.TabIndex = 5;
        lblAdres.Text = "Adres";
        // 
        // txtSubeAdi
        // 
        txtSubeAdi.Location = new Point(230, 128);
        txtSubeAdi.Name = "txtSubeAdi";
        txtSubeAdi.Size = new Size(220, 27);
        txtSubeAdi.TabIndex = 6;
        // 
        // txtSehir
        // 
        txtSehir.Location = new Point(475, 128);
        txtSehir.Name = "txtSehir";
        txtSehir.Size = new Size(220, 27);
        txtSehir.TabIndex = 7;
        // 
        // txtAdres
        // 
        txtAdres.Location = new Point(720, 128);
        txtAdres.Name = "txtAdres";
        txtAdres.Size = new Size(250, 27);
        txtAdres.TabIndex = 8;
        // 
        // btnEkle
        // 
        btnEkle.BackColor = Color.FromArgb(0, 101, 86);
        btnEkle.ForeColor = Color.White;
        btnEkle.FlatStyle = FlatStyle.Flat;
        btnEkle.FlatAppearance.BorderSize = 0;
        btnEkle.Location = new Point(230, 195);
        btnEkle.Name = "btnEkle";
        btnEkle.Size = new Size(145, 40);
        btnEkle.TabIndex = 9;
        btnEkle.Text = "Şube Ekle";
        btnEkle.UseVisualStyleBackColor = false;
        btnEkle.Click += button1_Click;
        // 
        // btnGuncelle
        // 
        btnGuncelle.BackColor = Color.FromArgb(26, 57, 73);
        btnGuncelle.ForeColor = Color.White;
        btnGuncelle.FlatStyle = FlatStyle.Flat;
        btnGuncelle.FlatAppearance.BorderSize = 0;
        btnGuncelle.Location = new Point(390, 195);
        btnGuncelle.Name = "btnGuncelle";
        btnGuncelle.Size = new Size(155, 40);
        btnGuncelle.TabIndex = 10;
        btnGuncelle.Text = "Şube Güncelle";
        btnGuncelle.UseVisualStyleBackColor = false;
        btnGuncelle.Click += btnGuncelle_Click;
        // 
        // btnSil
        // 
        btnSil.BackColor = Color.White;
        btnSil.ForeColor = Color.FromArgb(111, 50, 50);
        btnSil.FlatStyle = FlatStyle.Flat;
        btnSil.FlatAppearance.BorderColor = Color.FromArgb(190, 155, 155);
        btnSil.Location = new Point(560, 195);
        btnSil.Name = "btnSil";
        btnSil.Size = new Size(145, 40);
        btnSil.TabIndex = 11;
        btnSil.Text = "Şube Sil";
        btnSil.UseVisualStyleBackColor = false;
        btnSil.Click += btnSil_Click;
        // 
        // SubeForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 247, 248);
        ClientSize = new Size(1000, 620);
        MinimumSize = new Size(1018, 667);
        Font = new Font("Segoe UI", 9F);
        Controls.Add(btnSil);
        Controls.Add(btnGuncelle);
        Controls.Add(btnEkle);
        Controls.Add(txtAdres);
        Controls.Add(txtSehir);
        Controls.Add(txtSubeAdi);
        Controls.Add(lblAdres);
        Controls.Add(lblSehir);
        Controls.Add(lblSubeAdi);
        Controls.Add(btnListele);
        Controls.Add(dgvSubeler);
        Controls.Add(textBox1);
        Controls.Add(yanPanel);
        Name = "SubeForm";
        Text = "Şube Yönetimi";
        ((System.ComponentModel.ISupportInitialize)dgvSubeler).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel yanPanel;
    private Label markaBaslik;
    private Label markaAlt;
    private TextBox textBox1;
    private DataGridView dgvSubeler;
    private Button btnListele;
    private Label lblSubeAdi;
    private Label lblSehir;
    private Label lblAdres;
    private TextBox txtSubeAdi;
    private TextBox txtSehir;
    private TextBox txtAdres;
    private Button btnEkle;
    private Button btnGuncelle;
    private Button btnSil;
}
