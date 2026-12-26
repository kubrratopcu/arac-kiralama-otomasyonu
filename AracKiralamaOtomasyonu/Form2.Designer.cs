namespace AracKiralamaOtomasyonu
{
    partial class Form2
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            button1 = new Button();
            baslik = new Label();
            aciklama = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 119);
            label1.Name = "label1";
            label1.Size = new Size(130, 37);
            label1.TabIndex = 0;
            label1.Text = "Ad Soyad";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(32, 187);
            label2.Name = "label2";
            label2.Size = new Size(106, 37);
            label2.TabIndex = 1;
            label2.Text = "E-Posta";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(32, 255);
            label3.Name = "label3";
            label3.Size = new Size(69, 37);
            label3.TabIndex = 2;
            label3.Text = "Şifre";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(32, 323);
            label4.Name = "label4";
            label4.Size = new Size(153, 37);
            label4.TabIndex = 3;
            label4.Text = "Şifre Tekrarı";
            // 
            // textBox1
            // 
            textBox1.AccessibleName = "Şifre tekrarı";
            textBox1.Location = new Point(32, 349);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(358, 43);
            textBox1.TabIndex = 7;
            textBox1.UseSystemPasswordChar = true;
            // 
            // textBox2
            // 
            textBox2.AccessibleName = "Şifre";
            textBox2.Location = new Point(32, 281);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(358, 43);
            textBox2.TabIndex = 6;
            textBox2.UseSystemPasswordChar = true;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // textBox3
            // 
            textBox3.AccessibleName = "E-posta";
            textBox3.Location = new Point(32, 213);
            textBox3.MaxLength = 100;
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(358, 43);
            textBox3.TabIndex = 5;
            // 
            // textBox4
            // 
            textBox4.AccessibleName = "Ad soyad";
            textBox4.Location = new Point(32, 145);
            textBox4.MaxLength = 100;
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(358, 43);
            textBox4.TabIndex = 4;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(249, 181, 87);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 197, 116);
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.FromArgb(36, 40, 46);
            button1.Location = new Point(32, 407);
            button1.Name = "button1";
            button1.Size = new Size(358, 43);
            button1.TabIndex = 8;
            button1.Text = "Kayıt Ol";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // baslik
            // 
            baslik.AutoSize = true;
            baslik.Font = new Font("Segoe UI Semibold", 22F);
            baslik.Location = new Point(28, 22);
            baslik.Name = "baslik";
            baslik.Size = new Size(401, 78);
            baslik.TabIndex = 0;
            baslik.Text = "Hesap oluştur";
            // 
            // aciklama
            // 
            aciklama.AutoSize = true;
            aciklama.ForeColor = Color.FromArgb(88, 94, 100);
            aciklama.Location = new Point(31, 74);
            aciklama.Name = "aciklama";
            aciklama.Size = new Size(379, 37);
            aciklama.TabIndex = 1;
            aciklama.Text = "Şifren en az 8 karakter olmalı.";
            // 
            // Form2
            // 
            AcceptButton = button1;
            AutoScaleDimensions = new SizeF(192F, 192F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(1272, 708);
            Controls.Add(baslik);
            Controls.Add(aciklama);
            Controls.Add(button1);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(36, 40, 46);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form2";
            Text = "Araç Kiralama – Kayıt Ol";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private Button button1;
        private Label baslik;
        private Label aciklama;
    }
}
