using System.Security.Cryptography;

namespace AracKiralamaOtomasyonu;

internal static class ParolaGuvenligi
{
    internal const int EnAzKarakterSayisi = 8;
    private const string Surum = "v1";
    private const int TekrarSayisi = 600_000;
    private const int TuzBoyutu = 16;
    private const int OzetBoyutu = 32;

    public static string OzetOlustur(string parola)
    {
        // Her parola kaydı için rastgele bir tuz üret.
        byte[] tuz = RandomNumberGenerator.GetBytes(TuzBoyutu);
        byte[] ozet = Hesapla(parola, tuz);

        // Veritabanına sürüm, tuz ve özet birlikte yazılır.
        return $"{Surum}${Convert.ToBase64String(tuz)}${Convert.ToBase64String(ozet)}";
    }

    public static bool Dogrula(string parola, string kayitliDeger)
    {
        string[] parcalar = kayitliDeger.Split('$');

        // Eski düz metin parolaları ve tanınmayan biçimleri reddet.
        if (parcalar.Length != 3 || parcalar[0] != Surum)
            return false;

        byte[] tuz = new byte[TuzBoyutu];
        byte[] kayitliOzet = new byte[OzetBoyutu];

        // Kayıtlı tuzu ve özeti metinden baytlara çevir.
        if (!Convert.TryFromBase64String(parcalar[1], tuz, out int tuzUzunlugu)
            || tuzUzunlugu != TuzBoyutu
            || !Convert.TryFromBase64String(parcalar[2], kayitliOzet, out int ozetUzunlugu)
            || ozetUzunlugu != OzetBoyutu)
        {
            return false;
        }

        // Aynı tuzla özeti yeniden hesapla ve kayıtlı özetle karşılaştır.
        byte[] girilenOzet = Hesapla(parola, tuz);
        return CryptographicOperations.FixedTimeEquals(girilenOzet, kayitliOzet);
    }

    private static byte[] Hesapla(string parola, byte[] tuz)
    {
        // PBKDF2, parola tahminlerini yavaşlatmak için çok sayıda tekrar yapar.
        return Rfc2898DeriveBytes.Pbkdf2(
            parola, tuz, TekrarSayisi, HashAlgorithmName.SHA256, OzetBoyutu);
    }
}