-- Önce arac-musteriye-teslim.sql ile teslim alanını oluşturun.
-- Mevcut kurulumlarda yalnızca trigger fonksiyonunu günceller.
-- Var olan trg_kiralama_durum_degisimi aynı fonksiyonu çağırmaya devam eder.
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
