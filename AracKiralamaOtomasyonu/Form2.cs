using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AracKiralamaOtomasyonu
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            Load += (_, _) => KimlikGorunumu.Kur(
    this, textBox3, textBox2, button1,
    adSoyad: textBox4, sifreTekrar: textBox1);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Tasarımdaki kutuların sırası ad, e-posta, şifre ve şifre tekrarı.
            string adSoyad = textBox4.Text.Trim();
            string email = textBox3.Text.Trim();
            string sifre = textBox2.Text;
            string sifreTekrar = textBox1.Text;

            if (adSoyad.Length == 0 || email.Length == 0
                || sifre.Length == 0 || sifreTekrar.Length == 0)
            {
                MessageBox.Show("Lütfen tüm alanları doldur.");
                return;
            }

            if (adSoyad.Length > 100 || email.Length > 100
                || !System.Net.Mail.MailAddress.TryCreate(email, out var adres)
                || adres.Address != email)
            {
                MessageBox.Show("Ad soyad ve e-posta bilgilerini kontrol et.");
                return;
            }

            if (sifre.Length < ParolaGuvenligi.EnAzKarakterSayisi || sifre != sifreTekrar)
            {
                MessageBox.Show($"Şifre en az {ParolaGuvenligi.EnAzKarakterSayisi} karakter olmalı ve iki şifre eşleşmeli.");
                return;
            }

            try
            {
                // Parolanın özetini üret ve yeni hesabı müşteri rolüyle kaydet.
                string sifreOzeti = ParolaGuvenligi.OzetOlustur(sifre);

                const string sql = """
        INSERT INTO public.kullanicilar (ad_soyad, email, sifre, rol)
        VALUES (@ad_soyad, @email, @sifre, 'MUSTERI')
        ON CONFLICT (email) DO NOTHING;
        """;

                int eklenenSatir = DbHelper.ExecuteNonQuery(
                    sql,
                    new Npgsql.NpgsqlParameter("ad_soyad", adSoyad),
                    new Npgsql.NpgsqlParameter("email", email),
                    new Npgsql.NpgsqlParameter("sifre", sifreOzeti));

                if (eklenenSatir == 0)
                {
                    MessageBox.Show("Bu e-posta adresi zaten kayıtlı.");
                    return;
                }

                MessageBox.Show("Kayıt başarılı. Şimdi giriş yapabilirsin.");
                Close();
            }
            catch (Npgsql.NpgsqlException)
            {
                MessageBox.Show("Kayıt yapılamadı. Veritabanı bağlantısını kontrol et.");
            }

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
