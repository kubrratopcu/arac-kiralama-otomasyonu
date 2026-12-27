namespace AracKiralamaOtomasyonu;

internal static class KimlikGorunumu
{
    internal static void Kur(
        Form form, TextBox email, TextBox sifre, Button anaDugme,
        Button? goz = null, Button? kayitBaglantisi = null,
        TextBox? adSoyad = null, TextBox? sifreTekrar = null)
    {
        bool kayitEkrani = adSoyad != null && sifreTekrar != null;
        Color formZemini = Color.White;
        Color metinRengi = ArayuzTema.Metin;
        Color aciklamaRengi = ArayuzTema.Soluk;

        // Ölçüleri Windows'un ekran ölçeğine göre ayarla.
        int Olcek(int deger) => (int)Math.Round(deger * form.DeviceDpi / 96.0);

        form.SuspendLayout();
        form.AutoScaleMode = AutoScaleMode.None;
        form.Font = new Font("Segoe UI", 10F);
        form.BackColor = formZemini;
        form.ForeColor = metinRengi;

        // Mevcut kutuları ve düğmeleri koru. Tıklama olayları bunlara bağlı.
        Control?[] korunacaklar =
            [email, sifre, anaDugme, goz, kayitBaglantisi, adSoyad, sifreTekrar];

        foreach (Control? kontrol in korunacaklar)
            kontrol?.Parent?.Controls.Remove(kontrol);

        foreach (Control eskiKontrol in form.Controls.Cast<Control>().ToArray())
            eskiKontrol.Dispose();

        var ekran = Screen.FromControl(form).WorkingArea;
        form.ClientSize = new Size(
            Math.Min(Olcek(960), ekran.Width - Olcek(32)),
            Math.Min(Olcek(kayitEkrani ? 590 : 490), ekran.Height - Olcek(72)));

        var pencere = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = Padding.Empty
        };
        pencere.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 49F));
        pencere.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 51F));
        pencere.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var sol = new YuzeyKarti
        {
            Dock = DockStyle.Fill,
            BackColor = ArayuzTema.Grafit, Kapak = true,
            Padding = new Padding(Olcek(26)),
            Margin = new Padding(Olcek(10), Olcek(10), 0, Olcek(10)),
            ColumnCount = 1,
            RowCount = 4
        };
        sol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        sol.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        sol.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        sol.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        sol.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        sol.Controls.Add(new Panel
        {
            BackColor = ArayuzTema.VurguZemini,
            Size = new Size(Olcek(44), Olcek(5)),
            Margin = new Padding(0, 0, 0, Olcek(12))
        }, 0, 0);
        sol.Controls.Add(Etiket("Araç\nKiralama", 24, Color.White, true), 0, 1);
        sol.Controls.Add(Etiket("Filo ve kiralama sistemi", 10, ArayuzTema.KoyuPanelMetni), 0, 2);
        // Paketlenen vitrin fotoğrafı bulunamadığında araç çizimini göster.
        var kapakAdresi = new Uri("https://upload.wikimedia.org/wikipedia/commons/9/9b/2020_Peugeot_208_GT_Line_Front.jpg");
        Control kapak = AracGorseli.YerelFotografYolu(kapakAdresi) is not null
            ? new AracGorseli(kapakAdresi, kapla: true) { AccessibleName = "Peugeot 208" }
            : new AracCizimi();
        kapak.Dock = DockStyle.Fill;
        kapak.Margin = new Padding(0, Olcek(18), 0, 0);
        sol.Controls.Add(kapak, 0, 3);

        var sag = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = formZemini,
            Margin = Padding.Empty
        };
        var alanlar = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            RowCount = 0,
            Padding = new Padding(Olcek(34), Olcek(kayitEkrani ? 24 : 42), Olcek(34), Olcek(22))
        };
        alanlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        void Satir(Control kontrol)
        {
            int sira = alanlar.RowCount++;
            kontrol.TabIndex = sira;
            alanlar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            alanlar.Controls.Add(kontrol, 0, sira);
        }

        void Alan(string baslik, TextBox kutu, Button? ekDugme = null)
        {
            Satir(Etiket(baslik, 10, metinRengi, true));
            kutu.AccessibleName = baslik;
            kutu.BackColor = ArayuzTema.Zemin;
            kutu.ForeColor = metinRengi;
            kutu.BorderStyle = BorderStyle.FixedSingle;
            kutu.Dock = DockStyle.Top;
            kutu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            kutu.Margin = new Padding(0, 0, 0, Olcek(12));

            if (ekDugme == null)
            {
                Satir(kutu);
                return;
            }

            var satir = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 2,
                RowCount = 1,
                Margin = Padding.Empty
            };
            satir.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            satir.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Olcek(48)));
            satir.Controls.Add(kutu, 0, 0);

            ArayuzTema.Dugme(ekDugme);
            ekDugme.Text = "👁";
            ekDugme.AccessibleName = "Şifreyi göster veya gizle";
            ekDugme.Size = new Size(Olcek(42), kutu.PreferredHeight);
            ekDugme.Margin = new Padding(Olcek(6), 0, 0, 0);
            satir.Controls.Add(ekDugme, 1, 0);
            Satir(satir);
        }

        Satir(Etiket(kayitEkrani ? "Hesap oluştur" : "Giriş yap",
            25, metinRengi, true));
        Satir(Etiket(kayitEkrani ? $"Şifren en az {ParolaGuvenligi.EnAzKarakterSayisi} karakter olmalı."
            : "E-posta adresin ve şifrenle giriş yap.", 10, aciklamaRengi));

        if (adSoyad != null) Alan("Ad Soyad", adSoyad);
        Alan("E-posta", email);
        Button GozOlustur(TextBox kutu)
        {
            var dugme = new Button();

            // Bu göz yalnızca kendisine verilen şifre kutusunu değiştirir.
            dugme.Click += (_, _) =>
            {
                kutu.UseSystemPasswordChar = !kutu.UseSystemPasswordChar;
            };

            return dugme;
        }
        // Form ilk açıldığında iki şifre alanı da gizli başlasın.
        sifre.UseSystemPasswordChar = true;
        if (sifreTekrar != null)
            sifreTekrar.UseSystemPasswordChar = true;

        Alan("Şifre", sifre, kayitEkrani ? GozOlustur(sifre) : goz);

        if (sifreTekrar != null)
            Alan("Şifre Tekrarı", sifreTekrar, GozOlustur(sifreTekrar));

        ArayuzTema.Dugme(anaDugme, true);
        anaDugme.Dock = DockStyle.Top;
        anaDugme.Height = Olcek(42);
        anaDugme.Margin = new Padding(0, Olcek(7), 0, Olcek(8));
        Satir(anaDugme);

        if (kayitBaglantisi != null)
        {
            ArayuzTema.Dugme(kayitBaglantisi);
            kayitBaglantisi.FlatAppearance.BorderSize = 0;
            kayitBaglantisi.BackColor = formZemini;
            kayitBaglantisi.ForeColor = ArayuzTema.Vurgu;
            kayitBaglantisi.Dock = DockStyle.Top;
            kayitBaglantisi.Height = Olcek(34);
            Satir(kayitBaglantisi);
        }

        sag.Controls.Add(alanlar);
        pencere.Controls.Add(sol, 0, 0);
        pencere.Controls.Add(sag, 1, 0);
        form.Controls.Add(pencere);
        form.AcceptButton = anaDugme;
        form.ResumeLayout(true);
    }

    private static Label Etiket(string metin, float boyut, Color renk, bool kalin = false) => new()
    {
        Text = metin,
        AutoSize = true,
        ForeColor = renk,
        Font = new Font("Segoe UI", boyut, kalin ? FontStyle.Bold : FontStyle.Regular),
        Margin = new Padding(0, 4, 0, 6)
    };
}