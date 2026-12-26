using System;
using System.Collections.Generic;
using System.Text;

namespace AracKiralamaOtomasyonu
{
    // Oturumda yalnızca kullanıcının kimliği, adı ve rolü taşınır.
    internal sealed record OturumBilgisi(int KullaniciId, string AdSoyad, string Rol);
}
