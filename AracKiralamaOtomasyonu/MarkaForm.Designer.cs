namespace AracKiralamaOtomasyonu
{
    partial class MarkaForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            yanPanel = new Panel();
            markaBaslik = new Label();
            markaAlt = new Label();
            sayfaBaslik = new Label();
            dgvMarkalar = new DataGridView();
            btnMarkaListele = new Button();
            lblMarkaAdi = new Label();
            txtMarkaAdi = new TextBox();
            btnMarkaEkle = new Button();
            btnMarkaGuncelle = new Button();
            btnMarkaSil = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvMarkalar).BeginInit();
            SuspendLayout();
            // 
            // yanPanel
            //
            yanPanel.BackColor = Color.FromArgb(17, 32, 49);
            yanPanel.Dock = DockStyle.Left;
            yanPanel.Size = new Size(190, 620);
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
            markaAlt.ForeColor = Color.FromArgb(146, 212, 195);
            markaAlt.Location = new Point(24, 124);
            markaAlt.Text = "Marka yönetimi";
            //
            // sayfaBaslik
            //
            sayfaBaslik.AutoSize = true;
            sayfaBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            sayfaBaslik.ForeColor = Color.FromArgb(17, 32, 49);
            sayfaBaslik.Location = new Point(230, 30);
            sayfaBaslik.Text = "Marka Yönetimi";
            //
            // dgvMarkalar
            // 
            dgvMarkalar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMarkalar.Location = new Point(230, 315);
            dgvMarkalar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvMarkalar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMarkalar.BackgroundColor = Color.White;
            dgvMarkalar.BorderStyle = BorderStyle.None;
            dgvMarkalar.Name = "dgvMarkalar";
            dgvMarkalar.RowHeadersWidth = 51;
            dgvMarkalar.Size = new Size(740, 260);
            dgvMarkalar.TabIndex = 0;
            dgvMarkalar.CellClick += dgvMarkalar_CellClick;
            // 
            // btnMarkaListele
            // 
            btnMarkaListele.BackColor = Color.FromArgb(0, 101, 86);
            btnMarkaListele.ForeColor = Color.White;
            btnMarkaListele.FlatStyle = FlatStyle.Flat;
            btnMarkaListele.FlatAppearance.BorderSize = 0;
            btnMarkaListele.Location = new Point(230, 258);
            btnMarkaListele.Name = "btnMarkaListele";
            btnMarkaListele.Size = new Size(175, 40);
            btnMarkaListele.TabIndex = 1;
            btnMarkaListele.Text = "Markaları Listele";
            btnMarkaListele.UseVisualStyleBackColor = false;
            btnMarkaListele.Click += btnMarkaListele_Click;
            // 
            // lblMarkaAdi
            // 
            lblMarkaAdi.AutoSize = true;
            lblMarkaAdi.Location = new Point(230, 100);
            lblMarkaAdi.Name = "lblMarkaAdi";
            lblMarkaAdi.Size = new Size(75, 20);
            lblMarkaAdi.TabIndex = 2;
            lblMarkaAdi.Text = "Marka adı";
            // 
            // txtMarkaAdi
            // 
            txtMarkaAdi.Location = new Point(230, 128);
            txtMarkaAdi.Name = "txtMarkaAdi";
            txtMarkaAdi.Size = new Size(300, 27);
            txtMarkaAdi.TabIndex = 3;
            // 
            // btnMarkaEkle
            // 
            btnMarkaEkle.BackColor = Color.FromArgb(0, 101, 86);
            btnMarkaEkle.ForeColor = Color.White;
            btnMarkaEkle.FlatStyle = FlatStyle.Flat;
            btnMarkaEkle.FlatAppearance.BorderSize = 0;
            btnMarkaEkle.Location = new Point(230, 195);
            btnMarkaEkle.Name = "btnMarkaEkle";
            btnMarkaEkle.Size = new Size(145, 40);
            btnMarkaEkle.TabIndex = 4;
            btnMarkaEkle.Text = "Marka Ekle";
            btnMarkaEkle.UseVisualStyleBackColor = false;
            btnMarkaEkle.Click += btnMarkaEkle_Click;
            // 
            // btnMarkaGuncelle
            // 
            btnMarkaGuncelle.BackColor = Color.FromArgb(26, 57, 73);
            btnMarkaGuncelle.ForeColor = Color.White;
            btnMarkaGuncelle.FlatStyle = FlatStyle.Flat;
            btnMarkaGuncelle.FlatAppearance.BorderSize = 0;
            btnMarkaGuncelle.Location = new Point(390, 195);
            btnMarkaGuncelle.Name = "btnMarkaGuncelle";
            btnMarkaGuncelle.Size = new Size(155, 40);
            btnMarkaGuncelle.TabIndex = 5;
            btnMarkaGuncelle.Text = "Marka Güncelle";
            btnMarkaGuncelle.UseVisualStyleBackColor = false;
            btnMarkaGuncelle.Click += btnMarkaGuncelle_Click;
            // 
            // btnMarkaSil
            // 
            btnMarkaSil.BackColor = Color.White;
            btnMarkaSil.ForeColor = Color.FromArgb(111, 50, 50);
            btnMarkaSil.FlatStyle = FlatStyle.Flat;
            btnMarkaSil.FlatAppearance.BorderColor = Color.FromArgb(190, 155, 155);
            btnMarkaSil.Location = new Point(560, 195);
            btnMarkaSil.Name = "btnMarkaSil";
            btnMarkaSil.Size = new Size(145, 40);
            btnMarkaSil.TabIndex = 6;
            btnMarkaSil.Text = "Marka Sil";
            btnMarkaSil.UseVisualStyleBackColor = false;
            btnMarkaSil.Click += button1_Click;
            // 
            // MarkaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 247, 248);
            ClientSize = new Size(1000, 620);
            MinimumSize = new Size(1018, 667);
            Font = new Font("Segoe UI", 9F);
            Controls.Add(btnMarkaSil);
            Controls.Add(btnMarkaGuncelle);
            Controls.Add(btnMarkaEkle);
            Controls.Add(txtMarkaAdi);
            Controls.Add(lblMarkaAdi);
            Controls.Add(btnMarkaListele);
            Controls.Add(dgvMarkalar);
            Controls.Add(sayfaBaslik);
            Controls.Add(yanPanel);
            Name = "MarkaForm";
            Text = "Marka Yönetimi";
            ((System.ComponentModel.ISupportInitialize)dgvMarkalar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel yanPanel;
        private Label markaBaslik;
        private Label markaAlt;
        private Label sayfaBaslik;
        private DataGridView dgvMarkalar;
        private Button btnMarkaListele;
        private Label lblMarkaAdi;
        private TextBox txtMarkaAdi;
        private Button btnMarkaEkle;
        private Button btnMarkaGuncelle;
        private Button btnMarkaSil;
    }
}