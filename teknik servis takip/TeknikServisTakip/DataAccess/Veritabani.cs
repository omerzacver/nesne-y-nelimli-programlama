using System.Globalization;
using Microsoft.Data.Sqlite;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.DataAccess
{
    /// <summary>
    /// Bütün SQL işlemleri bu sınıftadır; formlar SQL bilmez, sadece buradaki metotları çağırır.
    /// - Her bağlantı using ile açılır, blok bitince (hata olsa bile) otomatik kapanır.
    /// - Kullanıcıdan gelen değerler her zaman parametre (@ad) olarak gönderilir.
    /// </summary>
    public static class Veritabani
    {
        private const int BenzersizlikHatasi = 2067;   // SQLITE_CONSTRAINT_UNIQUE
        private const string TarihBicimi = "yyyy-MM-dd";

        // Dosya C:\Users\<kullanıcı>\AppData\Local\TeknikServisTakip klasöründe durur.
        // Proje klasörü OneDrive'da olsa bile eşitleme sırasında kilitlenmez, derleme silmez.
        private static readonly string Klasor = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "TeknikServisTakip");

        public static readonly string DosyaYolu = Path.Combine(Klasor, "teknikservis.db");

        private static readonly string BaglantiCumlesi = new SqliteConnectionStringBuilder
        {
            DataSource = DosyaYolu,
            ForeignKeys = true
        }.ToString();

        // ---------- Kurulum ----------

        /// <summary>Tabloları oluşturur. Veritabanı yeni oluşturulduysa örnek kayıtları ekler.</summary>
        public static void Hazirla()
        {
            Directory.CreateDirectory(Klasor);

            Calistir("Veritabanı hazırlanamadı.", baglanti =>
            {
                using var islem = baglanti.BeginTransaction();

                using var kontrol = Komut(baglanti, islem,
                    "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = 'Musteriler'");
                bool yeniVeritabani = Convert.ToInt32(kontrol.ExecuteScalar()) == 0;

                ScriptCalistir(baglanti, islem, "olustur.sql");
                if (yeniVeritabani)
                    ScriptCalistir(baglanti, islem, "ornek_veri.sql");

                islem.Commit();
            });
        }

        // ---------- Müşteri ----------

        public static void MusteriEkle(Musteri musteri)
        {
            Calistir("Müşteri kaydedilemedi.", baglanti =>
            {
                using var komut = Komut(baglanti, null,
                    @"INSERT INTO Musteriler (AdSoyad, Telefon, Eposta, Adres)
                      VALUES (@adSoyad, @telefon, @eposta, @adres);
                      SELECT last_insert_rowid();");
                komut.Parameters.AddWithValue("@adSoyad", musteri.AdSoyad);
                komut.Parameters.AddWithValue("@telefon", musteri.Telefon);
                komut.Parameters.AddWithValue("@eposta", musteri.Eposta);
                komut.Parameters.AddWithValue("@adres", musteri.Adres);

                musteri.Id = Convert.ToInt32(komut.ExecuteScalar());
            });
        }

        public static List<Musteri> MusterileriGetir()
        {
            var liste = new List<Musteri>();

            Calistir("Müşteriler okunamadı.", baglanti =>
            {
                using var komut = Komut(baglanti, null,
                    "SELECT Id, AdSoyad, Telefon, Eposta, Adres FROM Musteriler ORDER BY Id DESC");
                using var okuyucu = komut.ExecuteReader();

                while (okuyucu.Read())
                {
                    liste.Add(new Musteri(
                        okuyucu.GetInt32(0),
                        okuyucu.GetString(1),
                        okuyucu.GetString(2),
                        okuyucu.GetString(3),
                        okuyucu.GetString(4)));
                }
            });

            return liste;
        }

        // ---------- Personel ----------

        public static List<Personel> PersonelleriGetir()
        {
            var liste = new List<Personel>();

            Calistir("Personeller okunamadı.", baglanti =>
            {
                using var komut = Komut(baglanti, null,
                    "SELECT Id, AdSoyad, Telefon, PersonelNo, Uzmanlik FROM Personeller ORDER BY PersonelNo");
                using var okuyucu = komut.ExecuteReader();

                while (okuyucu.Read())
                {
                    liste.Add(new Personel(
                        okuyucu.GetInt32(0),
                        okuyucu.GetString(1),
                        okuyucu.GetString(2),
                        okuyucu.GetString(3),
                        okuyucu.GetString(4)));
                }
            });

            return liste;
        }

        // ---------- Cihaz ----------

        /// <summary>Polimorfizm: liste Cihaz türündedir ama içinde Bilgisayar, Telefon ve Tablet nesneleri bulunur.</summary>
        public static List<Cihaz> CihazlariGetir()
        {
            var liste = new List<Cihaz>();

            Calistir("Cihazlar okunamadı.", baglanti =>
            {
                using var komut = Komut(baglanti, null,
                    "SELECT Id, MusteriId, CihazTuru, Marka, Model, SeriNo, EkBilgi FROM Cihazlar ORDER BY Id DESC");
                using var okuyucu = komut.ExecuteReader();

                while (okuyucu.Read())
                {
                    Cihaz cihaz = CihazFabrikasi.Olustur(
                        Enum.Parse<CihazTuru>(okuyucu.GetString(2)),
                        okuyucu.GetString(3),
                        okuyucu.GetString(4),
                        okuyucu.GetString(5),
                        okuyucu.GetString(6));
                    cihaz.Id = okuyucu.GetInt32(0);
                    cihaz.MusteriId = okuyucu.GetInt32(1);
                    liste.Add(cihaz);
                }
            });

            return liste;
        }

        // ---------- İş emri ----------

        /// <summary>
        /// İş emrini kaydeder. Cihaz yeniyse (Id = 0) önce cihazı ekler.
        /// İkisi tek transaction içindedir: biri başarısız olursa ikisi de kaydedilmez.
        /// </summary>
        public static void IsEmriEkle(IsEmri emir)
        {
            int cihazId = emir.Cihaz.Id;
            int emirId = 0;

            Calistir("İş emri kaydedilemedi.", baglanti =>
            {
                using var islem = baglanti.BeginTransaction();

                if (cihazId == 0)
                    cihazId = CihazEkle(baglanti, islem, emir);

                using var komut = Komut(baglanti, islem,
                    @"INSERT INTO IsEmirleri
                        (CihazId, PersonelId, ArizaAciklamasi, Durum, TeslimTarihi, TahminiUcret, YapilanIslem)
                      VALUES
                        (@cihazId, @personelId, @ariza, @durum, @tarih, @ucret, @yapilan);
                      SELECT last_insert_rowid();");
                komut.Parameters.AddWithValue("@cihazId", cihazId);
                komut.Parameters.AddWithValue("@personelId", emir.Personel.Id);
                komut.Parameters.AddWithValue("@ariza", emir.ArizaAciklamasi);
                komut.Parameters.AddWithValue("@durum", emir.Durum.ToString());
                komut.Parameters.AddWithValue("@tarih",
                    emir.TeslimTarihi.ToString(TarihBicimi, CultureInfo.InvariantCulture));
                komut.Parameters.AddWithValue("@ucret", emir.Ucret);
                komut.Parameters.AddWithValue("@yapilan", emir.YapilanIslem);
                emirId = Convert.ToInt32(komut.ExecuteScalar());

                islem.Commit();
            });

            emir.Cihaz.Id = cihazId;
            emir.Cihaz.MusteriId = emir.Musteri.Id;
            emir.Id = emirId;
        }

        private static int CihazEkle(SqliteConnection baglanti, SqliteTransaction islem, IsEmri emir)
        {
            Cihaz cihaz = emir.Cihaz;

            using var komut = Komut(baglanti, islem,
                @"INSERT INTO Cihazlar (MusteriId, CihazTuru, Marka, Model, SeriNo, EkBilgi)
                  VALUES (@musteriId, @tur, @marka, @model, @seriNo, @ekBilgi);
                  SELECT last_insert_rowid();");
            komut.Parameters.AddWithValue("@musteriId", emir.Musteri.Id);
            komut.Parameters.AddWithValue("@tur", cihaz.Tur.ToString());
            komut.Parameters.AddWithValue("@marka", cihaz.Marka);
            komut.Parameters.AddWithValue("@model", cihaz.Model);
            komut.Parameters.AddWithValue("@seriNo", cihaz.SeriNo);
            komut.Parameters.AddWithValue("@ekBilgi", cihaz.EkBilgi);

            try
            {
                return Convert.ToInt32(komut.ExecuteScalar());
            }
            catch (SqliteException hata) when (hata.SqliteExtendedErrorCode == BenzersizlikHatasi)
            {
                // SeriNo sütunu UNIQUE olduğu için aynı seri no ikinci kez eklenemez.
                throw new IsKuraliException($"\"{cihaz.SeriNo}\" seri numaralı cihaz zaten kayıtlı.");
            }
        }

        public static List<IsEmri> IsEmirleriniGetir()
        {
            var liste = new List<IsEmri>();

            // Müşteri, cihaz ve personel nesnelerini Id ile bulabilmek için sözlüğe alıyoruz.
            var musteriler = MusterileriGetir().ToDictionary(m => m.Id);
            var personeller = PersonelleriGetir().ToDictionary(p => p.Id);
            var cihazlar = CihazlariGetir().ToDictionary(c => c.Id);

            Calistir("İş emirleri okunamadı.", baglanti =>
            {
                using var komut = Komut(baglanti, null,
                    @"SELECT Id, CihazId, PersonelId, ArizaAciklamasi, TahminiUcret,
                             TeslimTarihi, Durum, YapilanIslem
                      FROM IsEmirleri ORDER BY Id DESC");
                using var okuyucu = komut.ExecuteReader();

                while (okuyucu.Read())
                {
                    Cihaz cihaz = cihazlar[okuyucu.GetInt32(1)];

                    liste.Add(new IsEmri(
                        okuyucu.GetInt32(0),
                        musteriler[cihaz.MusteriId],
                        cihaz,
                        personeller[okuyucu.GetInt32(2)],
                        okuyucu.GetString(3),
                        okuyucu.GetDecimal(4),
                        DateTime.ParseExact(okuyucu.GetString(5), TarihBicimi, CultureInfo.InvariantCulture),
                        Enum.Parse<IsEmriDurumu>(okuyucu.GetString(6)),
                        okuyucu.GetString(7)));
                }
            });

            return liste;
        }

        public static void IsEmriGuncelle(IsEmri emir)
        {
            Calistir("İş emri güncellenemedi.", baglanti =>
            {
                using var komut = Komut(baglanti, null,
                    "UPDATE IsEmirleri SET Durum = @durum, YapilanIslem = @yapilan WHERE Id = @id");
                komut.Parameters.AddWithValue("@durum", emir.Durum.ToString());
                komut.Parameters.AddWithValue("@yapilan", emir.YapilanIslem);
                komut.Parameters.AddWithValue("@id", emir.Id);
                komut.ExecuteNonQuery();
            });
        }

        /// <summary>Dashboard için: her durumda kaç iş emri var?</summary>
        public static Dictionary<IsEmriDurumu, int> DurumSayilariniGetir()
        {
            var sayilar = new Dictionary<IsEmriDurumu, int>();
            foreach (IsEmriDurumu durum in Enum.GetValues<IsEmriDurumu>())
                sayilar[durum] = 0;

            Calistir("İş emri sayıları okunamadı.", baglanti =>
            {
                using var komut = Komut(baglanti, null, "SELECT Durum, COUNT(*) FROM IsEmirleri GROUP BY Durum");
                using var okuyucu = komut.ExecuteReader();

                while (okuyucu.Read())
                    sayilar[Enum.Parse<IsEmriDurumu>(okuyucu.GetString(0))] = okuyucu.GetInt32(1);
            });

            return sayilar;
        }

        // ---------- Yardımcı metotlar ----------

        // Bağlantıyı açar, verilen işi yapar, bağlantıyı kapatır.
        // Teknik hatayı anlaşılır mesaja çevirme işi de tek yerde, burada yapılır.
        private static void Calistir(string hataMesaji, Action<SqliteConnection> yapilacakIs)
        {
            try
            {
                using var baglanti = new SqliteConnection(BaglantiCumlesi);
                baglanti.Open();
                yapilacakIs(baglanti);
            }
            catch (SqliteException hata)
            {
                throw new VeritabaniException(
                    $"{hataMesaji}\nVeritabanı dosyasına erişilebildiğinden emin olup tekrar deneyin.\n\nTeknik ayrıntı: {hata.Message}",
                    hata);
            }
        }

        private static SqliteCommand Komut(SqliteConnection baglanti, SqliteTransaction islem, string sql)
        {
            var komut = baglanti.CreateCommand();
            komut.Transaction = islem;
            komut.CommandText = sql;
            return komut;
        }

        private static void ScriptCalistir(SqliteConnection baglanti, SqliteTransaction islem, string scriptAdi)
        {
            using var akis = typeof(Veritabani).Assembly.GetManifestResourceStream(scriptAdi);
            using var okuyucu = new StreamReader(akis);
            using var komut = Komut(baglanti, islem, okuyucu.ReadToEnd());
            komut.ExecuteNonQuery();
        }
    }
}
