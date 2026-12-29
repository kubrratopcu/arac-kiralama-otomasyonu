# arac-kiralama-otomasyonu
BMT-311 Veritabanı Yönetim Sistemleri Projesi - Çevrimiçi Araç Kiralama ve Filo Yönetim Sistemi

## WinForms uygulamasını çalıştırma

Ana proje `AracKiralamaOtomasyonu/AracKiralamaOtomasyonu.csproj` dosyasıdır. Visual Studio’da bu dosyayı açın. `db-connection.local.txt` dosyasına kendi PostgreSQL bağlantı dizenizi yazın. Yerel bağlantı dosyası Git tarafından dışlanır.

Yeni bir `arac_kiralama` veritabanı için `database.sql` dosyasını bir kez çalıştırın. Mevcut kurulumlarda `sql/filo-trigger-guncelleme.sql` ve ardından `sql/dogrudan-kiralama-guncelleme.sql` dosyasını çalıştırın. Yeni kiralamalar doğrudan aktif olur, önceki bekleyen kayıtlar korunur. Mevcut kurulumlardan kullanılmayan telefon ve ehliyet sütunlarını kaldırmak için `sql/kullanici-alanlari-guncelleme.sql` dosyasını çalıştırın. `sql/filo-trigger-test.sql` durum geçişlerini geçici kayıtlarla sınar ve değişiklikleri geri alır.

Örnek yönetici `admin@rentacar.com` ilk kurulumda parola belirlenene kadar giriş yapamaz. İlk parolayı yerelde ayarlamak için depo kökünde PowerShell 7.4 veya üzeriyle `./sql/admin-parolasi-ayarla.ps1` çalıştırın. `UPDATE 1` parolanın ayarlandığını bildirir. `UPDATE 0` hesabın bulunmadığını veya parolanın zaten ayarlandığını gösterir. Müşteri denemesi için giriş ekranında **Kayıt Ol** düğmesini kullanın.

## Kübra modülleri

- Giriş ve kayıt, parola özeti, admin ve müşteri panelleri
- Marka ve araç ekleme, listeleme, düzenleme, silme
- Marka, şube, durum ve metin filtreli müşteri vitrini
- Toplam ve durumlara göre araç sayıları, şube ve marka dağılımları
