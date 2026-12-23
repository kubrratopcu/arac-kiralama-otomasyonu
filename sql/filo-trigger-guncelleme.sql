-- Mevcut kurulumlarda yalnızca trigger fonksiyonunu günceller.
-- Var olan trg_kiralama_durum_degisimi aynı fonksiyonu çağırmaya devam eder.
CREATE OR REPLACE FUNCTION public.fn_arac_durum_guncelle()
RETURNS TRIGGER AS $$
BEGIN
    -- Yalnızca aktif kiralama araç durumunu değiştirir.
    IF NEW.arac_id IS NULL OR (
        NEW.kiralama_durumu IS DISTINCT FROM 'AKTIF'
        AND (TG_OP = 'INSERT' OR OLD.kiralama_durumu IS DISTINCT FROM 'AKTIF')
    ) THEN
        RETURN NEW;
    END IF;

    -- Aynı araçtaki eşzamanlı durum değişikliklerini sıraya koyar.
    PERFORM 1 FROM public.araclar WHERE arac_id = NEW.arac_id FOR NO KEY UPDATE;

    IF EXISTS (
        SELECT 1 FROM public.kiralamalar
        WHERE arac_id = NEW.arac_id AND kiralama_durumu = 'AKTIF'
    ) THEN
        UPDATE public.araclar SET durum = 'KIRADA'
        WHERE arac_id = NEW.arac_id AND durum IS DISTINCT FROM 'KIRADA';
    ELSE
        UPDATE public.araclar SET durum = 'MUSAIT'
        WHERE arac_id = NEW.arac_id AND durum = 'KIRADA';
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;
