-- Teslim edilme bilgisini kiralamanın durumundan ayrı tutar.
DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_schema = 'public'
                   AND table_name = 'kiralamalar' AND column_name = 'arac_teslim_edildi') THEN
        ALTER TABLE public.kiralamalar ADD COLUMN arac_teslim_edildi boolean NOT NULL DEFAULT false;
        -- Eski kayıtlar için yalnızca başlangıcı gelmiş ve kirada görünen araçları işaretle.
        UPDATE public.kiralamalar k SET arac_teslim_edildi = true
        FROM public.araclar a
        WHERE a.arac_id = k.arac_id AND k.kiralama_durumu = 'AKTIF'
          AND k.alis_tarihi <= CURRENT_DATE AND a.durum = 'KIRADA';
        UPDATE public.kiralamalar SET arac_teslim_edildi = true
        WHERE kiralama_durumu = 'TAMAMLANDI' AND alis_tarihi <= CURRENT_DATE;
    END IF;
END $$;

CREATE OR REPLACE FUNCTION public.fn_kiralama_teslim_kontrolu()
RETURNS trigger AS $$
BEGIN
    -- Teslim yalnızca aktif kiralama için ve alış tarihi geldiğinde yapılabilir.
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

DROP TRIGGER IF EXISTS trg_kiralama_teslim_kontrolu ON public.kiralamalar;
CREATE TRIGGER trg_kiralama_teslim_kontrolu
BEFORE UPDATE OF kiralama_durumu, arac_teslim_edildi ON public.kiralamalar
FOR EACH ROW EXECUTE FUNCTION public.fn_kiralama_teslim_kontrolu();

CREATE OR REPLACE FUNCTION public.fn_arac_durum_guncelle()
RETURNS trigger AS $$
BEGIN
    IF NEW.arac_id IS NULL THEN RETURN NEW; END IF;
    PERFORM 1 FROM public.araclar WHERE arac_id = NEW.arac_id FOR NO KEY UPDATE;
    IF EXISTS (SELECT 1 FROM public.kiralamalar WHERE arac_id = NEW.arac_id
               AND kiralama_durumu = 'AKTIF' AND arac_teslim_edildi) THEN
        UPDATE public.araclar SET durum = 'KIRADA' WHERE arac_id = NEW.arac_id AND durum = 'MUSAIT';
    ELSE
        UPDATE public.araclar SET durum = 'MUSAIT' WHERE arac_id = NEW.arac_id AND durum = 'KIRADA';
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

DROP TRIGGER IF EXISTS trg_kiralama_durum_degisimi ON public.kiralamalar;
CREATE TRIGGER trg_kiralama_durum_degisimi
AFTER INSERT OR UPDATE OF kiralama_durumu, arac_teslim_edildi ON public.kiralamalar
FOR EACH ROW EXECUTE FUNCTION public.fn_arac_durum_guncelle();

-- Teslim edilmemiş aktif rezervasyonlardan kaynaklanan eski araç durumlarını düzelt.
UPDATE public.araclar a SET durum = 'MUSAIT'
WHERE a.durum = 'KIRADA'
  AND EXISTS (SELECT 1 FROM public.kiralamalar k WHERE k.arac_id = a.arac_id AND k.kiralama_durumu = 'AKTIF')
  AND NOT EXISTS (SELECT 1 FROM public.kiralamalar k WHERE k.arac_id = a.arac_id AND k.kiralama_durumu = 'AKTIF' AND k.arac_teslim_edildi);
