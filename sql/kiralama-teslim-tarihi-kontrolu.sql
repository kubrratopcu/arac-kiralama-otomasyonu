-- Alış tarihi gelmemiş bir kiralamanın tamamlanmasını engeller.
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

DROP TRIGGER IF EXISTS trg_kiralama_teslim_tarihi_kontrolu ON public.kiralamalar;
CREATE TRIGGER trg_kiralama_teslim_tarihi_kontrolu
BEFORE UPDATE OF kiralama_durumu, alis_tarihi ON public.kiralamalar
FOR EACH ROW
EXECUTE FUNCTION public.fn_kiralama_teslim_tarihi_kontrolu();
