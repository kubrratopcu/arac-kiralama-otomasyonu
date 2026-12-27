using System.Data;
using Npgsql;
using NpgsqlTypes;

namespace AracKiralamaOtomasyonu;

internal static class FiloVeri
{
    private const string MarkaSorgusu = "SELECT marka_id AS id, marka_adi AS ad FROM public.markalar ORDER BY marka_adi;";
    private const string SubeSorgusu = "SELECT sube_id AS id, sube_adi AS ad FROM public.subeler ORDER BY sube_adi;";

    internal static DataTable Markalar() => DbHelper.GetDataTable(MarkaSorgusu);
    internal static Task<DataTable> MarkalarAsync(CancellationToken iptal) => DbHelper.GetDataTableAsync(MarkaSorgusu, iptal);
    internal static Task<DataTable> SubelerAsync(CancellationToken iptal) => DbHelper.GetDataTableAsync(SubeSorgusu, iptal);

    internal static Task<DataTable> VitrinFiltreleriAsync(CancellationToken iptal) => DbHelper.GetDataTableAsync("""
        WITH secenekler AS (
            SELECT DISTINCT m.vites_tipi, m.kasa_tipi
            FROM public.modeller m
            WHERE EXISTS (SELECT 1 FROM public.araclar a WHERE a.model_id = m.model_id)
        )
        SELECT 'marka' AS tur, marka_id AS id, marka_adi AS ad FROM public.markalar
        UNION ALL SELECT 'sube', sube_id, sube_adi FROM public.subeler
        UNION ALL SELECT DISTINCT 'vites', 0, vites_tipi FROM secenekler
        UNION ALL SELECT DISTINCT 'kasa', 0, kasa_tipi FROM secenekler
        ORDER BY tur, ad
        """, iptal);

    private const string ModelSorgusu = """
        SELECT m.model_id AS id, concat_ws(' ', b.marka_adi, m.model_adi) AS ad
        FROM public.modeller m LEFT JOIN public.markalar b USING (marka_id)
        ORDER BY ad, id;
        """;

    internal static Task<DataTable> ModellerAsync(CancellationToken iptal) => DbHelper.GetDataTableAsync(ModelSorgusu, iptal);

    internal static DataTable Subeler() => DbHelper.GetDataTable(SubeSorgusu);

    internal static int MarkaKaydet(int? id, string ad) => id is int marka
        ? DbHelper.ExecuteNonQuery("UPDATE public.markalar SET marka_adi=@ad WHERE marka_id=@id;",
            new("ad", ad), new("id", marka))
        : DbHelper.ExecuteNonQuery("INSERT INTO public.markalar(marka_adi) VALUES (@ad);", new NpgsqlParameter("ad", ad));

    internal static DataTable Araclar(int? marka = null, int? sube = null, string? durum = null, string arama = "") =>
        AraclariGetir(marka, sube, durum, arama, null, null, null);

    internal static Task<DataTable> AraclarAsync(CancellationToken iptal, string? durum = null) =>
        DbHelper.GetDataTableAsync(AracSorgusu, iptal, AracParametreleri(null, null, durum, "", null, null, null));

    internal static DataTable VitrinAraclari(int? marka, int? sube, string? durum, string arama,
        string? vites, string? kasa, VitrinSecimi secim) =>
        AraclariGetir(marka, sube, durum, arama, vites, kasa, secim);

    internal static Task<DataTable> VitrinAraclariAsync(int? marka, int? sube, string? durum, string arama,
        string? vites, string? kasa, VitrinSecimi secim, CancellationToken iptal) =>
        DbHelper.GetDataTableAsync(AracSorgusu, iptal, AracParametreleri(marka, sube, durum, arama, vites, kasa, secim));

    private static DataTable AraclariGetir(int? marka, int? sube, string? durum, string arama,
        string? vites, string? kasa, VitrinSecimi? secim) =>
        DbHelper.GetDataTable(AracSorgusu, AracParametreleri(marka, sube, durum, arama, vites, kasa, secim));

    private const string AracSorgusu = """
        SELECT a.arac_id, a.model_id, a.sube_id, a.plaka, a.gunluk_ucret, a.kilometre,
               a.gorsel_url, a.durum, b.marka_adi, m.model_adi, s.sube_adi,
               m.kasa_tipi, m.yakit_tipi, m.vites_tipi
        FROM public.araclar a
        LEFT JOIN public.modeller m USING (model_id)
        LEFT JOIN public.markalar b USING (marka_id)
        LEFT JOIN public.subeler s USING (sube_id)
        WHERE (@marka IS NULL OR b.marka_id=@marka)
          AND (@sube IS NULL OR a.sube_id=@sube)
          AND (@durum IS NULL OR a.durum=@durum)
          AND (@arama = '' OR strpos(lower(concat_ws(' ', b.marka_adi, m.model_adi, a.plaka)), lower(@arama)) > 0)
          AND (@vites IS NULL OR m.vites_tipi=@vites)
          AND (@kasa IS NULL OR m.kasa_tipi=@kasa)
          AND (@alis IS NULL OR a.durum <> 'MUSAIT' OR NOT EXISTS (
              SELECT 1 FROM public.kiralamalar k
              WHERE k.arac_id = a.arac_id AND k.kiralama_durumu IN ('ONAY_BEKLIYOR', 'AKTIF')
                AND @alis <= k.teslim_tarihi AND @teslim >= k.alis_tarihi
          ))
        ORDER BY CASE WHEN @alis IS NOT NULL THEN a.gunluk_ucret END, a.plaka;
        """;

    private static NpgsqlParameter[] AracParametreleri(int? marka, int? sube, string? durum, string arama,
        string? vites, string? kasa, VitrinSecimi? secim) =>
        [Parametre("marka", NpgsqlDbType.Integer, marka),
             Parametre("sube", NpgsqlDbType.Integer, sube),
             Parametre("durum", NpgsqlDbType.Varchar, durum), new("arama", arama),
             Parametre("vites", NpgsqlDbType.Varchar, vites), Parametre("kasa", NpgsqlDbType.Varchar, kasa),
             Parametre("alis", NpgsqlDbType.Date, secim?.Alis), Parametre("teslim", NpgsqlDbType.Date, secim?.Teslim)];

    internal static int AracKaydet(int? id, int model, int sube, string plaka, decimal ucret, int km, string? gorsel, string durum)
    {
        var parametreler = new List<NpgsqlParameter>
        {
            new("model", model), new("sube", sube), new("plaka", plaka),
            new("ucret", ucret), new("km", km), Parametre("gorsel", NpgsqlDbType.Varchar, gorsel),
            new("durum", durum)
        };
        if (id is not int arac)
            return DbHelper.ExecuteNonQuery("""
                INSERT INTO public.araclar(model_id, sube_id, plaka, gunluk_ucret, kilometre, gorsel_url, durum)
                VALUES (@model, @sube, @plaka, @ucret, @km, @gorsel, @durum);
                """, parametreler.ToArray());

        // Kirada durumunu kiralama trigger'ı yönetir.
        parametreler.Add(new("id", arac));
        return DbHelper.ExecuteNonQuery("""
            UPDATE public.araclar
            SET model_id=@model, sube_id=@sube, plaka=@plaka, gunluk_ucret=@ucret,
                kilometre=@km, gorsel_url=@gorsel,
                durum=CASE WHEN durum='KIRADA' OR @durum='KIRADA' THEN durum ELSE @durum END
            WHERE arac_id=@id;
            """, parametreler.ToArray());
    }

    internal static bool MarkaSil(int id) => IliskiKorumaliSil(id,
        "SELECT 1 FROM public.markalar WHERE marka_id=@id FOR UPDATE;",
        "SELECT 1 FROM public.modeller WHERE marka_id=@id LIMIT 1;",
        "DELETE FROM public.markalar WHERE marka_id=@id;");

    internal static bool AracSil(int id) => IliskiKorumaliSil(id,
        "SELECT 1 FROM public.araclar WHERE arac_id=@id FOR UPDATE;",
        "SELECT 1 FROM public.kiralamalar WHERE arac_id=@id LIMIT 1;",
        "DELETE FROM public.araclar WHERE arac_id=@id;");

    private static bool IliskiKorumaliSil(int id, string kilit, string bagli, string sil)
    {
        // Eşzamanlı eklemelerin FK kilidini bekle, ardından bağlı kayıtları kontrol et.
        using var baglanti = DbHelper.GetConnection();
        baglanti.Open();
        using var islem = baglanti.BeginTransaction();
        using var komut = new NpgsqlCommand(kilit, baglanti, islem);
        komut.Parameters.AddWithValue("id", id);
        if (komut.ExecuteScalar() is null) return false;
        komut.CommandText = bagli;
        if (komut.ExecuteScalar() is not null) return false;
        komut.CommandText = sil;
        bool silindi = komut.ExecuteNonQuery() == 1;
        islem.Commit();
        return silindi;
    }

    private static NpgsqlParameter Parametre(string ad, NpgsqlDbType tip, object? deger) =>
        new(ad, tip) { Value = deger ?? DBNull.Value };
}
