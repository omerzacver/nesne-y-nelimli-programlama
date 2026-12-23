AKILLI TEKNİK SERVİS VE İŞ EMRİ TAKİP SİSTEMİ
C# WinForms Nesne Yönelimli Programlama Ödevi
Hazırlayan: Ömer Yasin Ekici - 363425022

NASIL ÇALIŞTIRILIR
1. TeknikServisTakip.sln dosyasını Visual Studio 2022 veya daha yenisiyle açın.
2. F5'e basın. İlk açılışta NuGet paketi (Microsoft.Data.Sqlite) indirileceği için internet gerekir.
Veritabanı kurulumu gerekmez: teknikservis.db ilk açılışta
%LOCALAPPDATA%\TeknikServisTakip klasöründe otomatik oluşur ve örnek kayıtlar eklenir.
Baştan başlamak için program kapalıyken bu dosyayı silmek yeterlidir.

KULLANILAN VERİTABANI
SQLite. Tablolar: Musteriler, Personeller, Cihazlar, IsEmirleri.
1 müşteri -> N cihaz, 1 cihaz -> N iş emri, 1 personel -> N iş emri (3 foreign key).
Oluşturma scripti: Veritabani\olustur.sql    Örnek veritabanı: Veritabani\teknikservis.db

SINIFLAR VE KALITIM
Kisi (temel)            -> Musteri, Personel
Cihaz (temel, abstract) -> Bilgisayar, Telefon, Tablet
IsEmri                  : Musteri + Cihaz + Personel nesnelerini birlikte kullanır
IBakimYapilabilir       : Bilgisayar, Telefon ve Tablet'in uyguladığı interface
CihazTuru, IsEmriDurumu : enum

KLASÖRLER
Models      Sınıflar ve iş kuralları
DataAccess  Veritabani sınıfı (bütün SQL burada) ve SQL scriptleri
Forms       FrmAna (dashboard), FrmMusteri, FrmIsEmri, FrmTakip

NOT
Tamamlanan iş emri sadece "Bekliyor"a değil, hiçbir eski duruma dönemez.
Aksi halde Tamamlandı -> İnceleniyor -> Bekliyor yoluyla kural aşılabilirdi.
