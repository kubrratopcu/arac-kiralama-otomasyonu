-- 1. TABLOLAR (3NF Normalizasyonuna Uygun)

CREATE TABLE kullanicilar (
    kullanici_id SERIAL PRIMARY KEY,
    ad_soyad VARCHAR(100) NOT NULL,
    email VARCHAR(100) UNIQUE NOT NULL,
    sifre VARCHAR(100) NOT NULL,
    telefon VARCHAR(20),
    ehliyet_no VARCHAR(30),
    rol VARCHAR(20) NOT NULL CHECK (rol IN ('ADMIN', 'MUSTERI'))
);

CREATE TABLE subeler (
    sube_id SERIAL PRIMARY KEY,
    sube_adi VARCHAR(100) NOT NULL,
    sehir VARCHAR(50) NOT NULL,
    adres TEXT
);

CREATE TABLE markalar (
    marka_id SERIAL PRIMARY KEY,
    marka_adi VARCHAR(50) UNIQUE NOT NULL
);

CREATE TABLE modeller (
    model_id SERIAL PRIMARY KEY,
    marka_id INT REFERENCES markalar(marka_id) ON DELETE CASCADE,
    model_adi VARCHAR(50) NOT NULL,
    kasa_tipi VARCHAR(30) NOT NULL, -- SUV, Sedan, Hatchback
    yakit_tipi VARCHAR(30) NOT NULL, -- Benzin, Dizel, Hibrit, Elektrik
    vites_tipi VARCHAR(30) NOT NULL -- Otomatik, Manuel
);

CREATE TABLE araclar (
    arac_id SERIAL PRIMARY KEY,
    model_id INT REFERENCES modeller(model_id) ON DELETE CASCADE,
    sube_id INT REFERENCES subeler(sube_id) ON DELETE SET NULL,
    plaka VARCHAR(20) UNIQUE NOT NULL,
    gunluk_ucret DECIMAL(10, 2) NOT NULL,
    kilometre INT DEFAULT 0,
    gorsel_url VARCHAR(255),
    durum VARCHAR(20) DEFAULT 'MUSAIT' CHECK (durum IN ('MUSAIT', 'KIRADA', 'BAKIMDA'))
);

CREATE TABLE kiralamalar (
    kiralama_id SERIAL PRIMARY KEY,
    kullanici_id INT REFERENCES kullanicilar(kullanici_id) ON DELETE CASCADE,
    arac_id INT REFERENCES araclar(arac_id) ON DELETE CASCADE,
    alis_sube_id INT REFERENCES subeler(sube_id),
    teslim_sube_id INT REFERENCES subeler(sube_id),
    alis_tarihi DATE NOT NULL,
    teslim_tarihi DATE NOT NULL,
    toplam_ucret DECIMAL(10, 2) NOT NULL,
    arac_teslim_edildi BOOLEAN NOT NULL DEFAULT FALSE,
    kiralama_durumu VARCHAR(20) DEFAULT 'ONAY_BEKLIYOR' CHECK (kiralama_durumu IN ('ONAY_BEKLIYOR', 'AKTIF', 'TAMAMLANDI', 'IPTAL'))
);

-- 2. TRIGGER (Kiralama durumu değişince aracın durumunu otomatik günceller)

CREATE OR REPLACE FUNCTION public.fn_arac_durum_guncelle()
RETURNS TRIGGER AS $$
BEGIN
    IF NEW.arac_id IS NULL THEN
        RETURN NEW;
    END IF;

    -- Aynı araçtaki eşzamanlı durum değişikliklerini sıraya koyar.
    PERFORM 1 FROM public.araclar WHERE arac_id = NEW.arac_id FOR NO KEY UPDATE;

    IF EXISTS (
        SELECT 1 FROM public.kiralamalar
        WHERE arac_id = NEW.arac_id AND kiralama_durumu = 'AKTIF' AND arac_teslim_edildi
    ) THEN
        UPDATE public.araclar SET durum = 'KIRADA'
        WHERE arac_id = NEW.arac_id AND durum = 'MUSAIT';
    ELSE
        UPDATE public.araclar SET durum = 'MUSAIT'
        WHERE arac_id = NEW.arac_id AND durum = 'KIRADA';
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_kiralama_durum_degisimi
AFTER INSERT OR UPDATE OF kiralama_durumu, arac_teslim_edildi ON kiralamalar
FOR EACH ROW
EXECUTE FUNCTION public.fn_arac_durum_guncelle();

-- Teslim işlemini ve henüz teslim edilmemiş aracın geri alınmasını kontrol eder.
CREATE OR REPLACE FUNCTION public.fn_kiralama_teslim_kontrolu()
RETURNS trigger AS $$
BEGIN
    IF NEW.arac_teslim_edildi AND NOT OLD.arac_teslim_edildi THEN
        IF NEW.kiralama_durumu <> 'AKTIF' OR NEW.alis_tarihi > CURRENT_DATE THEN
            RAISE EXCEPTION 'Araç yalnızca alış tarihi gelen aktif kiralamada teslim edilebilir.';
        END IF;
        PERFORM 1 FROM public.araclar WHERE arac_id = NEW.arac_id FOR NO KEY UPDATE;
        IF NOT EXISTS (SELECT 1 FROM public.araclar WHERE arac_id = NEW.arac_id AND durum = 'MUSAIT')
           OR EXISTS (SELECT 1 FROM public.kiralamalar WHERE arac_id = NEW.arac_id
                      AND kiralama_id <> NEW.kiralama_id AND kiralama_durumu = 'AKTIF' AND arac_teslim_edildi) THEN
            RAISE EXCEPTION 'Araç şu anda teslim için müsait değil.';
        END IF;
    END IF;
    IF NEW.kiralama_durumu = 'TAMAMLANDI' AND OLD.kiralama_durumu IS DISTINCT FROM 'TAMAMLANDI'
       AND NOT OLD.arac_teslim_edildi THEN
        RAISE EXCEPTION 'Müşteriye teslim edilmemiş araç teslim alınamaz.';
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_kiralama_teslim_kontrolu
BEFORE UPDATE OF kiralama_durumu, arac_teslim_edildi ON public.kiralamalar
FOR EACH ROW EXECUTE FUNCTION public.fn_kiralama_teslim_kontrolu();

-- Alış tarihi gelmeden kiralamanın tamamlanmasını engeller.
CREATE OR REPLACE FUNCTION public.fn_kiralama_teslim_tarihi_kontrolu()
RETURNS trigger AS $$
BEGIN
    IF NEW.kiralama_durumu = 'TAMAMLANDI' AND NEW.alis_tarihi > CURRENT_DATE THEN
        RAISE EXCEPTION 'Alış tarihi gelmeden kiralama tamamlanamaz.'
            USING ERRCODE = '23514', CONSTRAINT = 'kiralama_alis_tarihi_kontrolu';
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_kiralama_teslim_tarihi_kontrolu
BEFORE UPDATE OF kiralama_durumu, alis_tarihi ON public.kiralamalar
FOR EACH ROW
EXECUTE FUNCTION public.fn_kiralama_teslim_tarihi_kontrolu();

-- 3. STORED PROCEDURE (Tarih çakışması kontrolü ve kiralama oluşturma)

CREATE OR REPLACE PROCEDURE public.sp_kiralama_olustur(
    p_kullanici_id INT,
    p_arac_id INT,
    p_alis_sube_id INT,
    p_teslim_sube_id INT,
    p_alis_tarihi DATE,
    p_teslim_tarihi DATE
)
LANGUAGE plpgsql
AS $$
DECLARE
    v_gunluk_ucret DECIMAL(10, 2);
BEGIN
    IF p_alis_tarihi IS NULL OR p_teslim_tarihi IS NULL OR p_teslim_tarihi <= p_alis_tarihi THEN
        RAISE EXCEPTION 'Teslim tarihi alış tarihinden sonra olmalıdır.';
    END IF;

    -- Aynı araç için eşzamanlı kiralamaları sıraya al.
    SELECT gunluk_ucret INTO v_gunluk_ucret
    FROM public.araclar
    WHERE arac_id = p_arac_id AND durum = 'MUSAIT'
    FOR NO KEY UPDATE;

    IF NOT FOUND THEN
        RAISE EXCEPTION 'Bu araç artık müsait değil.';
    END IF;

    IF EXISTS (
        SELECT 1 FROM public.kiralamalar
        WHERE arac_id = p_arac_id
          AND kiralama_durumu IN ('ONAY_BEKLIYOR', 'AKTIF')
          AND p_alis_tarihi <= teslim_tarihi AND p_teslim_tarihi >= alis_tarihi
    ) THEN
        RAISE EXCEPTION 'Seçilen tarihler arasında bu araç zaten kiralanmış.';
    END IF;

    INSERT INTO public.kiralamalar
        (kullanici_id, arac_id, alis_sube_id, teslim_sube_id, alis_tarihi, teslim_tarihi, toplam_ucret, kiralama_durumu)
    VALUES
        (p_kullanici_id, p_arac_id, p_alis_sube_id, p_teslim_sube_id, p_alis_tarihi, p_teslim_tarihi,
         (p_teslim_tarihi - p_alis_tarihi) * v_gunluk_ucret, 'AKTIF');
END;
$$;

-- 4. ÖRNEK TEST VERİLERİ

INSERT INTO kullanicilar (ad_soyad, email, sifre, telefon, ehliyet_no, rol) VALUES
('Kübra Admin', 'admin@rentacar.com', 'PAROLA_BELIRLENMEDI', '05551112233', 'B12345', 'ADMIN'),
('Beyza Müşteri', 'beyza@mail.com', 'PAROLA_BELIRLENMEDI', '05554445566', 'B67890', 'MUSTERI');

INSERT INTO subeler (sube_adi, sehir, adres) VALUES
('Esenboğa Havalimanı Şubesi', 'Ankara', 'Çubuk / Ankara'),
('Kızılay Merkez Şubesi', 'Ankara', 'Atatürk Bulvarı No:45 Çankaya');

INSERT INTO markalar (marka_adi) VALUES ('Renault'), ('Fiat'), ('BMW'), ('Toyota');

INSERT INTO modeller (marka_id, model_adi, kasa_tipi, yakit_tipi, vites_tipi) VALUES
(1, 'Clio', 'Hatchback', 'Benzin', 'Otomatik'),
(2, 'Egea', 'Sedan', 'Dizel', 'Manuel'),
(3, '320i', 'Sedan', 'Benzin', 'Otomatik'),
(4, 'Corolla', 'Sedan', 'Hibrit', 'Otomatik');

INSERT INTO araclar (model_id, sube_id, plaka, gunluk_ucret, kilometre, gorsel_url, durum) VALUES
(1, 1, '06 ABC 101', 1200.00, 25000, 'https://upload.wikimedia.org/wikipedia/commons/8/88/Renault_Clio_V_%2848049695191%29.jpg', 'MUSAIT'),
(2, 2, '06 XYZ 202', 1100.00, 42000, 'https://upload.wikimedia.org/wikipedia/commons/e/e6/Fiat_Tipo_Sedan_F.jpg', 'MUSAIT'),
(3, 1, '06 BMW 320', 3200.00, 15000, 'https://images.unsplash.com/photo-1555215695-3004980ad54e?w=500', 'MUSAIT'),
(4, 2, '06 TOY 404', 1800.00, 18500, 'https://images.unsplash.com/photo-1623869675781-80aa31012a5a?w=500', 'MUSAIT');
