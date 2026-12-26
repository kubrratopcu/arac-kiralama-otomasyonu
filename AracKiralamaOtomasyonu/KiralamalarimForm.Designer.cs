namespace AracKiralamaOtomasyonu
{
    partial class KiralamalarimForm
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
            dgvKiralamalarim = new DataGridView();
            btnKiralamalariListele = new Button();
            btnKiralamaIptal = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvKiralamalarim).BeginInit();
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
            markaAlt.Text = "Kiralamalarım";
            //
            // sayfaBaslik
            //
            sayfaBaslik.AutoSize = true;
            sayfaBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            sayfaBaslik.ForeColor = Color.FromArgb(17, 32, 49);
            sayfaBaslik.Location = new Point(230, 30);
            sayfaBaslik.Text = "Kiralamalarım";
            //
            // dgvKiralamalarim
            // 
            dgvKiralamalarim.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKiralamalarim.Location = new Point(230, 160);
            dgvKiralamalarim.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvKiralamalarim.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKiralamalarim.BackgroundColor = Color.White;
            dgvKiralamalarim.BorderStyle = BorderStyle.None;
            dgvKiralamalarim.Name = "dgvKiralamalarim";
            dgvKiralamalarim.RowHeadersWidth = 51;
            dgvKiralamalarim.Size = new Size(840, 380);
            dgvKiralamalarim.TabIndex = 0;
            // 
            // btnKiralamalariListele
            // 
            btnKiralamalariListele.BackColor = Color.FromArgb(0, 101, 86);
            btnKiralamalariListele.ForeColor = Color.White;
            btnKiralamalariListele.FlatStyle = FlatStyle.Flat;
            btnKiralamalariListele.FlatAppearance.BorderSize = 0;
            btnKiralamalariListele.Location = new Point(230, 95);
            btnKiralamalariListele.Name = "btnKiralamalariListele";
            btnKiralamalariListele.Size = new Size(205, 40);
            btnKiralamalariListele.TabIndex = 1;
            btnKiralamalariListele.Text = "Kiralamalarımı Listele";
            btnKiralamalariListele.UseVisualStyleBackColor = false;
            btnKiralamalariListele.Click += btnKiralamalariListele_Click;
            // 
            // btnKiralamaIptal
            // 
            btnKiralamaIptal.BackColor = Color.White;
            btnKiralamaIptal.ForeColor = Color.FromArgb(111, 50, 50);
            btnKiralamaIptal.FlatStyle = FlatStyle.Flat;
            btnKiralamaIptal.FlatAppearance.BorderColor = Color.FromArgb(190, 155, 155);
            btnKiralamaIptal.Location = new Point(450, 95);
            btnKiralamaIptal.Name = "btnKiralamaIptal";
            btnKiralamaIptal.Size = new Size(185, 40);
            btnKiralamaIptal.TabIndex = 2;
            btnKiralamaIptal.Text = "Kiralamayı İptal Et";
            btnKiralamaIptal.UseVisualStyleBackColor = false;
            btnKiralamaIptal.Click += btnKiralamaIptal_Click;
            // 
            // KiralamalarimForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 247, 248);
            ClientSize = new Size(1100, 620);
            MinimumSize = new Size(1118, 667);
            Font = new Font("Segoe UI", 9F);
            Controls.Add(btnKiralamaIptal);
            Controls.Add(btnKiralamalariListele);
            Controls.Add(dgvKiralamalarim);
            Controls.Add(sayfaBaslik);
            Controls.Add(yanPanel);
            Name = "KiralamalarimForm";
            Text = "Kiralamalarım";
            ((System.ComponentModel.ISupportInitialize)dgvKiralamalarim).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel yanPanel;
        private Label markaBaslik;
        private Label markaAlt;
        private Label sayfaBaslik;
        private DataGridView dgvKiralamalarim;
        private Button btnKiralamalariListele;
        private Button btnKiralamaIptal;
    }
}