namespace AracKiralamaOtomasyonu
{
    partial class ModelForm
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
            dgvModeller = new DataGridView();
            btnModelListele = new Button();
            cmbMarka = new ComboBox();
            cmbKasaTipi = new ComboBox();
            cmbModelAdi = new ComboBox();
            cmbYakitTipi = new ComboBox();
            cmbVitesTipi = new ComboBox();
            btnModelEkle = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            btnModelGuncelle = new Button();
            btnModelSil = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvModeller).BeginInit();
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
            markaAlt.ForeColor = Color.FromArgb(146, 212, 195);
            markaAlt.Location = new Point(24, 124);
            markaAlt.Text = "Model yönetimi";
            //
            // sayfaBaslik
            //
            sayfaBaslik.AutoSize = true;
            sayfaBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            sayfaBaslik.ForeColor = Color.FromArgb(17, 32, 49);
            sayfaBaslik.Location = new Point(230, 30);
            sayfaBaslik.Text = "Model Yönetimi";
            //
            // dgvModeller
            // 
            dgvModeller.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvModeller.Location = new Point(230, 315);
            dgvModeller.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvModeller.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvModeller.BackgroundColor = Color.White;
            dgvModeller.BorderStyle = BorderStyle.None;
            dgvModeller.Name = "dgvModeller";
            dgvModeller.RowHeadersWidth = 51;
            dgvModeller.Size = new Size(890, 260);
            dgvModeller.TabIndex = 0;
            dgvModeller.CellClick += dgvModeller_CellClick;
            // 
            // btnModelListele
            // 
            btnModelListele.BackColor = Color.FromArgb(0, 101, 86);
            btnModelListele.ForeColor = Color.White;
            btnModelListele.FlatStyle = FlatStyle.Flat;
            btnModelListele.FlatAppearance.BorderSize = 0;
            btnModelListele.Location = new Point(230, 258);
            btnModelListele.Name = "btnModelListele";
            btnModelListele.Size = new Size(175, 40);
            btnModelListele.TabIndex = 1;
            btnModelListele.Text = "Modelleri Listele";
            btnModelListele.UseVisualStyleBackColor = false;
            btnModelListele.Click += btnModelListele_Click;
            // 
            // cmbMarka
            // 
            cmbMarka.FormattingEnabled = true;
            cmbMarka.Location = new Point(230, 128);
            cmbMarka.Name = "cmbMarka";
            cmbMarka.Size = new Size(151, 28);
            cmbMarka.TabIndex = 2;
            // 
            // cmbKasaTipi
            // 
            cmbKasaTipi.FormattingEnabled = true;
            cmbKasaTipi.Location = new Point(580, 128);
            cmbKasaTipi.Name = "cmbKasaTipi";
            cmbKasaTipi.Size = new Size(151, 28);
            cmbKasaTipi.TabIndex = 3;
            // 
            // cmbModelAdi
            // 
            cmbModelAdi.Location = new Point(405, 128);
            cmbModelAdi.Name = "cmbModelAdi";
            cmbModelAdi.Size = new Size(151, 27);
            cmbModelAdi.TabIndex = 4;
            // 
            // cmbYakitTipi
            // 
            cmbYakitTipi.FormattingEnabled = true;
            cmbYakitTipi.Location = new Point(755, 128);
            cmbYakitTipi.Name = "cmbYakitTipi";
            cmbYakitTipi.Size = new Size(151, 28);
            cmbYakitTipi.TabIndex = 5;
            // 
            // cmbVitesTipi
            // 
            cmbVitesTipi.FormattingEnabled = true;
            cmbVitesTipi.Location = new Point(930, 128);
            cmbVitesTipi.Name = "cmbVitesTipi";
            cmbVitesTipi.Size = new Size(151, 28);
            cmbVitesTipi.TabIndex = 6;
            // 
            // btnModelEkle
            // 
            btnModelEkle.BackColor = Color.FromArgb(0, 101, 86);
            btnModelEkle.ForeColor = Color.White;
            btnModelEkle.FlatStyle = FlatStyle.Flat;
            btnModelEkle.FlatAppearance.BorderSize = 0;
            btnModelEkle.Location = new Point(230, 195);
            btnModelEkle.Name = "btnModelEkle";
            btnModelEkle.Size = new Size(145, 40);
            btnModelEkle.TabIndex = 7;
            btnModelEkle.Text = "Model Ekle";
            btnModelEkle.UseVisualStyleBackColor = false;
            btnModelEkle.Click += btnModelEkle_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(230, 100);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 8;
            label1.Text = "Marka";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(405, 100);
            label2.Name = "label2";
            label2.Size = new Size(77, 20);
            label2.TabIndex = 9;
            label2.Text = "Model adı";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(580, 100);
            label3.Name = "label3";
            label3.Size = new Size(66, 20);
            label3.TabIndex = 10;
            label3.Text = "Kasa tipi";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(755, 100);
            label4.Name = "label4";
            label4.Size = new Size(66, 20);
            label4.TabIndex = 11;
            label4.Text = "Yakıt tipi";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(930, 100);
            label5.Name = "label5";
            label5.Size = new Size(41, 20);
            label5.TabIndex = 12;
            label5.Text = "Vites";
            // 
            // btnModelGuncelle
            // 
            btnModelGuncelle.BackColor = Color.FromArgb(26, 57, 73);
            btnModelGuncelle.ForeColor = Color.White;
            btnModelGuncelle.FlatStyle = FlatStyle.Flat;
            btnModelGuncelle.FlatAppearance.BorderSize = 0;
            btnModelGuncelle.Location = new Point(390, 195);
            btnModelGuncelle.Name = "btnModelGuncelle";
            btnModelGuncelle.Size = new Size(155, 40);
            btnModelGuncelle.TabIndex = 13;
            btnModelGuncelle.Text = "Model Güncelle";
            btnModelGuncelle.UseVisualStyleBackColor = false;
            btnModelGuncelle.Click += btnModelGuncelle_Click;
            // 
            // btnModelSil
            // 
            btnModelSil.BackColor = Color.White;
            btnModelSil.ForeColor = Color.FromArgb(111, 50, 50);
            btnModelSil.FlatStyle = FlatStyle.Flat;
            btnModelSil.FlatAppearance.BorderColor = Color.FromArgb(190, 155, 155);
            btnModelSil.Location = new Point(560, 195);
            btnModelSil.Name = "btnModelSil";
            btnModelSil.Size = new Size(145, 40);
            btnModelSil.TabIndex = 14;
            btnModelSil.Text = "Model Sil";
            btnModelSil.UseVisualStyleBackColor = false;
            btnModelSil.Click += button1_Click;
            // 
            // ModelForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 247, 248);
            ClientSize = new Size(1150, 620);
            MinimumSize = new Size(1168, 667);
            Font = new Font("Segoe UI", 9F);
            Controls.Add(btnModelSil);
            Controls.Add(btnModelGuncelle);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnModelEkle);
            Controls.Add(cmbVitesTipi);
            Controls.Add(cmbYakitTipi);
            Controls.Add(cmbModelAdi);
            Controls.Add(cmbKasaTipi);
            Controls.Add(cmbMarka);
            Controls.Add(btnModelListele);
            Controls.Add(dgvModeller);
            Controls.Add(sayfaBaslik);
            Controls.Add(yanPanel);
            Name = "ModelForm";
            Text = "Model Yönetimi";
            Load += ModelForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvModeller).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel yanPanel;
        private Label markaBaslik;
        private Label markaAlt;
        private Label sayfaBaslik;
        private DataGridView dgvModeller;
        private Button btnModelListele;
        private ComboBox cmbMarka;
        private ComboBox cmbKasaTipi;
        private ComboBox cmbModelAdi;
        private ComboBox cmbYakitTipi;
        private ComboBox cmbVitesTipi;
        private Button btnModelEkle;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button btnModelGuncelle;
        private Button btnModelSil;
    }
}