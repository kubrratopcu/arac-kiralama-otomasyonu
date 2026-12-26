# Bu araç yalnızca yerel örnek admin hesabının ilk parolasını ayarlar.
# PowerShell 7.4 veya üzeri ile çalıştırılır.
$ErrorActionPreference = 'Stop'
$ayarYolu = Join-Path $PSScriptRoot '..\AracKiralamaOtomasyonu\db-connection.local.txt'
$ayar = [System.Data.Common.DbConnectionStringBuilder]::new()
$ayar.set_ConnectionString((Get-Content -Raw -LiteralPath $ayarYolu).Trim())
if ($ayar['Host'] -notin @('localhost', '127.0.0.1', '::1') -or $ayar['Database'] -ne 'arac_kiralama') {
    throw 'Bu araç yalnızca yerel arac_kiralama veritabanı için kullanılır.'
}
$psql = Get-Command psql.exe -ErrorAction SilentlyContinue
$psqlYolu = if ($psql) { $psql.Source } else { 'C:\Program Files\PostgreSQL\18\bin\psql.exe' }
if (-not (Test-Path -LiteralPath $psqlYolu)) {
    throw 'psql.exe bulunamadı. PostgreSQL bin klasörünü PATH listesine ekleyin.'
}

$gizli = Read-Host 'Örnek admin için yeni parola (en az 12 karakter)' -AsSecureString
$onay = Read-Host 'Yeni parolayı tekrar girin' -AsSecureString
$parola = [System.Net.NetworkCredential]::new('', $gizli).Password
if ($parola.Length -lt 12 -or $parola -cne [System.Net.NetworkCredential]::new('', $onay).Password) {
    throw 'Parola en az 12 karakter olmalı ve iki giriş eşleşmeli.'
}
$tuz = [System.Security.Cryptography.RandomNumberGenerator]::GetBytes(16)
$ozet = [System.Security.Cryptography.Rfc2898DeriveBytes]::Pbkdf2(
    $parola, $tuz, 600000, [System.Security.Cryptography.HashAlgorithmName]::SHA256, 32)
$kayit = 'v1${0}${1}' -f [Convert]::ToBase64String($tuz), [Convert]::ToBase64String($ozet)
$parola = $null

# Yalnızca özet SQL'e girer. Daha önce ayarlanmış parola korunur.
$sql = @'
UPDATE public.kullanicilar SET sifre = '__PAROLA_OZETI__'
WHERE email = 'admin@rentacar.com' AND rol = 'ADMIN' AND sifre NOT LIKE 'v1$%';
'@
$eskiPgParolasi = $env:PGPASSWORD
try {
    $env:PGPASSWORD = $ayar['Password']
    $port = if ($ayar.ContainsKey('Port')) { $ayar['Port'] } else { 5432 }
    $sql.Replace('__PAROLA_OZETI__', $kayit) |
        & $psqlYolu -X -w -v ON_ERROR_STOP=1 -h ($ayar['Host']) -p $port -U ($ayar['Username']) -d ($ayar['Database']) -f -
    if ($LASTEXITCODE -ne 0) { throw 'Admin parolası ayarlanamadı.' }
}
finally {
    $env:PGPASSWORD = $eskiPgParolasi
}
