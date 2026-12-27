namespace AracKiralamaOtomasyonu
{
    partial class KiralamaForm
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
            cmbArac = new ComboBox();
            cmbAlisSubesi = new ComboBox();
            cmbTeslimSubesi = new ComboBox();
            dtpAlis = new DateTimePicker();
            dtpTeslim = new DateTimePicker();
            lblToplamUcret = new Label();
            btnKiralamaOlustu = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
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
            markaAlt.Text = "Kiralama";
            //
            // sayfaBaslik
            //
            sayfaBaslik.AutoSize = true;
            sayfaBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            sayfaBaslik.ForeColor = Color.FromArgb(17, 32, 49);
            sayfaBaslik.Location = new Point(230, 30);
            sayfaBaslik.Text = "Araç Kiralama";
            //
            // cmbArac
            // 
            cmbArac.FormattingEnabled = true;
            cmbArac.Location = new Point(230, 128);
            cmbArac.Name = "cmbArac";
            cmbArac.Size = new Size(350, 28);
            cmbArac.DropDownWidth = 350;
            cmbArac.TabIndex = 0;
            cmbArac.UseWaitCursor = false;
            // 
            // cmbAlisSubesi
            // 
            cmbAlisSubesi.FormattingEnabled = true;
            cmbAlisSubesi.Location = new Point(230, 216);
            cmbAlisSubesi.Name = "cmbAlisSubesi";
            cmbAlisSubesi.Size = new Size(250, 28);
            cmbAlisSubesi.TabIndex = 1;
            // 
            // cmbTeslimSubesi
            // 
            cmbTeslimSubesi.FormattingEnabled = true;
            cmbTeslimSubesi.Location = new Point(520, 216);
            cmbTeslimSubesi.Name = "cmbTeslimSubesi";
            cmbTeslimSubesi.Size = new Size(250, 28);
            cmbTeslimSubesi.TabIndex = 2;
            // 
            // dtpAlis
            // 
            dtpAlis.Location = new Point(230, 306);
            dtpAlis.Name = "dtpAlis";
            dtpAlis.Size = new Size(250, 27);
            dtpAlis.TabIndex = 3;
            // 
            // dtpTeslim
            // 
            dtpTeslim.Location = new Point(520, 306);
            dtpTeslim.Name = "dtpTeslim";
            dtpTeslim.Size = new Size(250, 27);
            dtpTeslim.TabIndex = 4;
            // 
            // lblToplamUcret
            // 
            lblToplamUcret.AutoSize = true;
            lblToplamUcret.Location = new Point(230, 386);
            lblToplamUcret.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblToplamUcret.ForeColor = Color.FromArgb(17, 32, 49);
            lblToplamUcret.Name = "lblToplamUcret";
            lblToplamUcret.Size = new Size(130, 20);
            lblToplamUcret.TabIndex = 5;
            lblToplamUcret.Text = "Toplam ücret: 0 TL";
            // 
            // btnKiralamaOlustu
            // 
            btnKiralamaOlustu.BackColor = Color.FromArgb(0, 101, 86);
            btnKiralamaOlustu.ForeColor = Color.White;
            btnKiralamaOlustu.FlatStyle = FlatStyle.Flat;
            btnKiralamaOlustu.FlatAppearance.BorderSize = 0;
            btnKiralamaOlustu.Location = new Point(230, 450);
            btnKiralamaOlustu.Name = "btnKiralamaOlustu";
            btnKiralamaOlustu.Size = new Size(200, 42);
            btnKiralamaOlustu.TabIndex = 6;
            btnKiralamaOlustu.Text = "Kiralamayı başlat";
            btnKiralamaOlustu.UseVisualStyleBackColor = false;
            btnKiralamaOlustu.Click += this.btnKiralamaOlustu_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(230, 100);
            label1.Name = "label1";
            label1.Size = new Size(85, 20);
            label1.TabIndex = 7;
            label1.Text = "Araç seçimi";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(230, 188);
            label2.Name = "label2";
            label2.Size = new Size(124, 20);
            label2.TabIndex = 8;
            label2.Text = "Alış şubesi seçimi";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(520, 188);
            label3.Name = "label3";
            label3.Size = new Size(142, 20);
            label3.TabIndex = 9;
            label3.Text = "Teslim şubesi seçimi";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(230, 278);
            label4.Name = "label4";
            label4.Size = new Size(71, 20);
            label4.TabIndex = 10;
            label4.Text = "Alış tarihi";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(520, 278);
            label5.Name = "label5";
            label5.Size = new Size(89, 20);
            label5.TabIndex = 11;
            label5.Text = "Teslim tarihi";
            // 
            // KiralamaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 247, 248);
            ClientSize = new Size(1000, 620);
            MinimumSize = new Size(1018, 667);
            Font = new Font("Segoe UI", 9F);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnKiralamaOlustu);
            Controls.Add(lblToplamUcret);
            Controls.Add(dtpTeslim);
            Controls.Add(dtpAlis);
            Controls.Add(cmbTeslimSubesi);
            Controls.Add(cmbAlisSubesi);
            Controls.Add(cmbArac);
            Controls.Add(sayfaBaslik);
            Controls.Add(yanPanel);
            Name = "KiralamaForm";
            Text = "Araç Kiralama";
            Load += KiralamaForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel yanPanel;
        private Label markaBaslik;
        private Label markaAlt;
        private Label sayfaBaslik;
        private ComboBox cmbArac;
        private ComboBox cmbAlisSubesi;
        private ComboBox cmbTeslimSubesi;
        private DateTimePicker dtpAlis;
        private DateTimePicker dtpTeslim;
        private Label lblToplamUcret;
        private Button btnKiralamaOlustu;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
    }
}