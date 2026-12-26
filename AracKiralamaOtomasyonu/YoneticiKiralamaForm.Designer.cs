namespace AracKiralamaOtomasyonu
{
    partial class YoneticiKiralamaForm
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
            dgvKiralamalar = new DataGridView();
            btnListele = new Button();
            btnTeslimEt = new Button();
            btnTeslimAl = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvKiralamalar).BeginInit();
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
            markaAlt.Text = "Yönetici paneli";
            //
            // sayfaBaslik
            //
            sayfaBaslik.AutoSize = true;
            sayfaBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            sayfaBaslik.ForeColor = Color.FromArgb(17, 32, 49);
            sayfaBaslik.Location = new Point(230, 30);
            sayfaBaslik.Text = "Kiralama Yönetimi";
            //
            // dgvKiralamalar
            // 
            dgvKiralamalar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKiralamalar.Location = new Point(230, 160);
            dgvKiralamalar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvKiralamalar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvKiralamalar.BackgroundColor = Color.White;
            dgvKiralamalar.BorderStyle = BorderStyle.None;
            dgvKiralamalar.Name = "dgvKiralamalar";
            dgvKiralamalar.RowHeadersWidth = 51;
            dgvKiralamalar.Size = new Size(840, 380);
            dgvKiralamalar.TabIndex = 0;
            // 
            // btnListele
            // 
            btnListele.BackColor = Color.FromArgb(0, 101, 86);
            btnListele.ForeColor = Color.White;
            btnListele.FlatStyle = FlatStyle.Flat;
            btnListele.FlatAppearance.BorderSize = 0;
            btnListele.Location = new Point(230, 95);
            btnListele.Name = "btnListele";
            btnListele.Size = new Size(175, 40);
            btnListele.TabIndex = 1;
            btnListele.Text = "Kiralamaları Listele";
            btnListele.UseVisualStyleBackColor = false;
            btnListele.Click += btnListele_Click;
            // 
            // btnTeslimEt
            // 
            btnTeslimEt.BackColor = Color.FromArgb(26, 57, 73);
            btnTeslimEt.ForeColor = Color.White;
            btnTeslimEt.FlatStyle = FlatStyle.Flat;
            btnTeslimEt.FlatAppearance.BorderSize = 0;
            btnTeslimEt.Location = new Point(420, 95);
            btnTeslimEt.Name = "btnTeslimEt";
            btnTeslimEt.Size = new Size(190, 40);
            btnTeslimEt.TabIndex = 2;
            btnTeslimEt.Text = "Onayla ve Teslim Et";
            btnTeslimEt.UseVisualStyleBackColor = false;
            btnTeslimEt.Click += btnTeslimEt_Click;
            // 
            // btnTeslimAl
            // 
            btnTeslimAl.BackColor = Color.White;
            btnTeslimAl.ForeColor = Color.FromArgb(17, 32, 49);
            btnTeslimAl.FlatStyle = FlatStyle.Flat;
            btnTeslimAl.FlatAppearance.BorderColor = Color.FromArgb(26, 57, 73);
            btnTeslimAl.Location = new Point(625, 95);
            btnTeslimAl.Name = "btnTeslimAl";
            btnTeslimAl.Size = new Size(175, 40);
            btnTeslimAl.TabIndex = 3;
            btnTeslimAl.Text = "Aracı Teslim Al";
            btnTeslimAl.UseVisualStyleBackColor = false;
            btnTeslimAl.Click += btnTeslimAl_Click;
            // 
            // YoneticiKiralamaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 247, 248);
            ClientSize = new Size(1100, 620);
            MinimumSize = new Size(1118, 667);
            Font = new Font("Segoe UI", 9F);
            Controls.Add(btnTeslimAl);
            Controls.Add(btnTeslimEt);
            Controls.Add(btnListele);
            Controls.Add(dgvKiralamalar);
            Controls.Add(sayfaBaslik);
            Controls.Add(yanPanel);
            Name = "YoneticiKiralamaForm";
            Text = "Kiralama Yönetimi";
            ((System.ComponentModel.ISupportInitialize)dgvKiralamalar).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel yanPanel;
        private Label markaBaslik;
        private Label markaAlt;
        private Label sayfaBaslik;
        private DataGridView dgvKiralamalar;
        private Button btnListele;
        private Button btnTeslimEt;
        private Button btnTeslimAl;
    }
}
