using System;
using System.Data; // DataTable (tablo yapıları) kullanabilmek için gerekli kütüphane
using System.IO;   // Yerel bağlantı ayarı dosyasını okuyabilmek için gerekli kütüphane
using Npgsql;      // C# uygulamasını PostgreSQL veritabanına bağlayan sürücü kütüphane

namespace AracKiralamaOtomasyonu
{
    // 'static' tanımladık; böylece her formda 'new DbHelper()' yazmadan 
    // doğrudan 'DbHelper.GetDataTable(...)' şeklinde her yerden çağırabileceğiz.
    public static class DbHelper
    {
        // Bağlantı bilgilerini kaynak koda yazmıyoruz. Böylece şifre GitHub'a gitmez.
        // Bu dosya .gitignore içinde olduğu için yalnızca bu bilgisayarda kalır.
        private const string ConnectionFileName = "db-connection.local.txt";

        // Uygulama açıldığında bağlantı metni bir kez okunur ve tüm formlar aynı bilgiyi kullanır.
        private static readonly string connectionString = LoadConnectionString();

        // Yerel bağlantı dosyasından PostgreSQL bağlantı metnini güvenli biçimde okur.
        private static string LoadConnectionString()
        {
            // AppContext.BaseDirectory, derlenmiş .exe dosyasının bulunduğu klasörü verir.
            string connectionFilePath = Path.Combine(AppContext.BaseDirectory, ConnectionFileName);

            if (!File.Exists(connectionFilePath))
            {
                throw new FileNotFoundException(
                    "Veritabanı bağlantı dosyası bulunamadı. db-connection.local.txt dosyasını oluşturun.",
                    connectionFilePath);
            }

            // Dosyada yalnızca tek bir PostgreSQL bağlantı metni bulunur.
            string localConnectionString = File.ReadAllText(connectionFilePath).Trim();

            if (string.IsNullOrWhiteSpace(localConnectionString))
            {
                throw new InvalidOperationException("Veritabanı bağlantı dosyası boş bırakılamaz.");
            }

            return localConnectionString;
        }


        // Veritabanı ile aramızda yeni bir bağlantı köprüsü kuran temel metot
        public static NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(connectionString);
        }

        // 1. METOT: VERİ ÇEKME (SELECT İŞLEMLERİ)
        // Örnek kullanım: Araçları listeleme, giriş kontrolü yapma, raporları çekme.
        // Parametreler (NpgsqlParameter): SQL Injection saldırılarını önlemek için değerleri güvenli taşır.
        public static DataTable GetDataTable(string query, params NpgsqlParameter[] parameters)
        {
            // 'using' bloğu: İşlem bitince veya hata çıkınca veritabanı bağlantısını RAM'den otomatik temizler.
            using (var conn = GetConnection())
            {
                conn.Open(); // PostgreSQL bağlantısını açar

                // Gönderdiğimiz SQL sorgusunu açık olan bağlantıya tanımlar
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    // Eğer sorguya dışarıdan parametre (örn: @email, @sifre) gönderildiyse komuta ekler
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    // NpgsqlDataAdapter: Veritabanından gelen satırları C# tablosuna dönüştüren köprüdür
                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable(); // C# tarafında boş bir sanal tablo oluşturur
                        adapter.Fill(dt);               // Veritabanından gelen sonuçları bu tablonun içine doldurur
                        return dt;                      // Dolu tabloyu çağıran ekrana (örneğin DataGridView'a) geri gönderir
                    }
                }
            }
        }

        internal static async Task<DataTable> GetDataTableAsync(string query, CancellationToken cancellationToken,
            params NpgsqlParameter[] parameters)
        {
            await using var connection = GetConnection();
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var command = new NpgsqlCommand(query, connection);
            command.Parameters.AddRange(parameters);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            var table = new DataTable();
            try
            {
                for (int i = 0; i < reader.FieldCount; i++)
                    table.Columns.Add(reader.GetName(i), reader.GetFieldType(i));

                table.BeginLoadData();
                var values = new object[reader.FieldCount];
                while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                {
                    reader.GetValues(values);
                    table.Rows.Add(values);
                }
                table.EndLoadData();
                table.AcceptChanges();
                return table;
            }
            catch
            {
                table.Dispose();
                throw;
            }
        }

        internal static async Task<int> ExecuteNonQueryAsync(string query, params NpgsqlParameter[] parameters)
        {
            await using var connection = GetConnection();
            await connection.OpenAsync().ConfigureAwait(false);
            await using var command = new NpgsqlCommand(query, connection);
            command.Parameters.AddRange(parameters);
            return await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }

        // 2. METOT: VERİ DEĞİŞTİRME (INSERT, UPDATE, DELETE ve STORED PROCEDURE ÇAĞIRMA)
        // Geriye 'int' döndürür: Veritabanında kaç satırın bu işlemden etkilendiğini bildirir.
        public static int ExecuteNonQuery(string query, params NpgsqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            {
                conn.Open(); // PostgreSQL bağlantısını açar

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    // Parametre varsa (örn: yeni araç bilgileri veya kiralama tarihleri) komuta ekler
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    // Sorguyu veritabanında çalıştırır ve etkilenen satır sayısını döndürür
                    return cmd.ExecuteNonQuery();
                }
            }
        }
    }
} 
