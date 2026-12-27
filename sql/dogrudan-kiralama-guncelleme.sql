-- Yeni kiralamalar onay beklemeden başlar. Eski kayıtların durumunu değiştirmez.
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
