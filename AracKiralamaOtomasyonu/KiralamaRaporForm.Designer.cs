namespace AracKiralamaOtomasyonu
{
    partial class KiralamaRaporForm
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
            cmbRapor = new ComboBox();
            btnRaporGoster = new Button();
            dgvRapor = new DataGridView();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvRapor).BeginInit();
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
            sayfaBaslik.Text = "Kiralama Raporları";
            //
            // cmbRapor
            // 
            cmbRapor.FormattingEnabled = true;
            cmbRapor.Location = new Point(230, 128);
            cmbRapor.Name = "cmbRapor";
            cmbRapor.Size = new Size(380, 28);
            cmbRapor.DropDownWidth = 380;
            cmbRapor.TabIndex = 0;
            // 
            // btnRaporGoster
            // 
            btnRaporGoster.BackColor = Color.FromArgb(0, 101, 86);
            btnRaporGoster.ForeColor = Color.White;
            btnRaporGoster.FlatStyle = FlatStyle.Flat;
            btnRaporGoster.FlatAppearance.BorderSize = 0;
            btnRaporGoster.Location = new Point(630, 121);
            btnRaporGoster.Name = "btnRaporGoster";
            btnRaporGoster.Size = new Size(155, 40);
            btnRaporGoster.TabIndex = 1;
            btnRaporGoster.Text = "Raporu Göster";
            btnRaporGoster.UseVisualStyleBackColor = false;
            btnRaporGoster.Click += button1_Click;
            // 
            // dgvRapor
            // 
            dgvRapor.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRapor.Location = new Point(230, 195);
            dgvRapor.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRapor.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvRapor.BackgroundColor = Color.White;
            dgvRapor.BorderStyle = BorderStyle.None;
            dgvRapor.Name = "dgvRapor";
            dgvRapor.RowHeadersWidth = 51;
            dgvRapor.Size = new Size(840, 345);
            dgvRapor.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(230, 100);
            label1.Name = "label1";
            label1.Size = new Size(74, 20);
            label1.TabIndex = 3;
            label1.Text = "Rapor seç";
            // 
            // KiralamaRaporForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 247, 248);
            ClientSize = new Size(1100, 620);
            MinimumSize = new Size(1118, 667);
            Font = new Font("Segoe UI", 9F);
            Controls.Add(label1);
            Controls.Add(dgvRapor);
            Controls.Add(btnRaporGoster);
            Controls.Add(cmbRapor);
            Controls.Add(sayfaBaslik);
            Controls.Add(yanPanel);
            Name = "KiralamaRaporForm";
            Text = "Kiralama Raporları";
            Load += KiralamaRaporForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRapor).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel yanPanel;
        private Label markaBaslik;
        private Label markaAlt;
        private Label sayfaBaslik;
        private ComboBox cmbRapor;
        private Button btnRaporGoster;
        private DataGridView dgvRapor;
        private Label label1;
    }
}