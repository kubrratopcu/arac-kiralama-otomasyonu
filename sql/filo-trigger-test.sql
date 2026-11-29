-- Geçici kayıtların tamamı en sonda geri alınır.
BEGIN;
DO $test$
DECLARE
    arac integer := -981152;
    kira1 integer := -981153;
    kira2 integer := -981154;
    bekleyen integer := -981155;
BEGIN
    INSERT INTO public.araclar(arac_id, plaka, gunluk_ucret, durum)
    VALUES (arac, 'FILO-TRIGGER-TEST', 100, 'BAKIMDA');

    INSERT INTO public.kiralamalar(kiralama_id, arac_id, alis_tarihi, teslim_tarihi, toplam_ucret, kiralama_durumu)
    VALUES (bekleyen, arac, CURRENT_DATE, CURRENT_DATE + 1, 100, 'ONAY_BEKLIYOR');
    UPDATE public.kiralamalar SET kiralama_durumu = 'IPTAL' WHERE kiralama_id = bekleyen;
    IF (SELECT durum FROM public.araclar WHERE arac_id = arac) IS DISTINCT FROM 'BAKIMDA' THEN
        RAISE EXCEPTION 'Bekleyen kiralama iptalinde bakım durumu korunmalı';
    END IF;

    UPDATE public.araclar SET durum = 'MUSAIT' WHERE arac_id = arac;
    INSERT INTO public.kiralamalar(kiralama_id, arac_id, alis_tarihi, teslim_tarihi, toplam_ucret, kiralama_durumu)
    VALUES (kira1, arac, CURRENT_DATE, CURRENT_DATE + 1, 100, 'ONAY_BEKLIYOR');
    IF (SELECT durum FROM public.araclar WHERE arac_id = arac) IS DISTINCT FROM 'MUSAIT' THEN
        RAISE EXCEPTION 'Bekleyen kiralama araç durumunu değiştirmemeli';
    END IF;

    UPDATE public.kiralamalar SET kiralama_durumu = 'AKTIF' WHERE kiralama_id = kira1;
    IF (SELECT durum FROM public.araclar WHERE arac_id = arac) IS DISTINCT FROM 'KIRADA' THEN
        RAISE EXCEPTION 'Aktif kiralama aracı KIRADA yapmalı';
    END IF;

    -- Durum bütünlüğünü sınamak için aynı araçta ikinci aktif kayıt oluştur.
    INSERT INTO public.kiralamalar(kiralama_id, arac_id, alis_tarihi, teslim_tarihi, toplam_ucret, kiralama_durumu)
    VALUES (kira2, arac, CURRENT_DATE + 2, CURRENT_DATE + 3, 100, 'AKTIF');
    UPDATE public.kiralamalar SET kiralama_durumu = 'TAMAMLANDI' WHERE kiralama_id = kira1;
    IF (SELECT durum FROM public.araclar WHERE arac_id = arac) IS DISTINCT FROM 'KIRADA' THEN
        RAISE EXCEPTION 'Başka aktif kiralama varken araç KIRADA kalmalı';
    END IF;

    UPDATE public.kiralamalar SET kiralama_durumu = 'IPTAL' WHERE kiralama_id = kira2;
    IF (SELECT durum FROM public.araclar WHERE arac_id = arac) IS DISTINCT FROM 'MUSAIT' THEN
        RAISE EXCEPTION 'Son aktif kiralama iptalinde araç MUSAIT olmalı';
    END IF;

    UPDATE public.kiralamalar SET kiralama_durumu = 'AKTIF' WHERE kiralama_id = kira2;
    UPDATE public.kiralamalar SET kiralama_durumu = 'TAMAMLANDI' WHERE kiralama_id = kira2;
    IF (SELECT durum FROM public.araclar WHERE arac_id = arac) IS DISTINCT FROM 'MUSAIT' THEN
        RAISE EXCEPTION 'Son aktif kiralama tamamlandığında araç MUSAIT olmalı';
    END IF;
    RAISE NOTICE 'Altı trigger senaryosu başarılı.';
END;
$test$;
ROLLBACK;
