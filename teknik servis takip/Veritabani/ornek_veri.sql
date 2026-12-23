-- Veritabanı ilk kez oluşturulduğunda eklenen örnek kayıtlar (kişiler hayalidir)

INSERT INTO Personeller (AdSoyad, Telefon, PersonelNo, Uzmanlik) VALUES
    ('Kemal Aydın',  '05550001001', 'P-001', 'Bilgisayar Donanımı'),
    ('Selin Koç',    '05550001002', 'P-002', 'Telefon ve Tablet'),
    ('Burak Şahin',  '05550001003', 'P-003', 'Yazılım');

INSERT INTO Musteriler (AdSoyad, Telefon, Eposta, Adres) VALUES
    ('Ayşe Yıldız',  '05550002001', 'ayse@example.com',  'Kadıköy, İstanbul'),
    ('Mehmet Demir', '05550002002', 'mehmet@example.com', 'Beşiktaş, İstanbul'),
    ('İrem Çelik',   '05550002003', '',                   'Üsküdar, İstanbul');

INSERT INTO Cihazlar (MusteriId, CihazTuru, Marka, Model, SeriNo, EkBilgi) VALUES
    (1, 'Bilgisayar', 'Lenovo',  'ThinkPad E15', 'LNV-10001', '16|Intel i5'),
    (2, 'Telefon',    'Samsung', 'Galaxy S23',   'SMS-20001', 'Android 14'),
    (3, 'Tablet',     'Apple',   'iPad Air',     'APL-30001', 'iPadOS 17'),
    (1, 'Telefon',    'Apple',   'iPhone 13',    'APL-20002', 'iOS 17');

INSERT INTO IsEmirleri (CihazId, PersonelId, ArizaAciklamasi, Durum, TeslimTarihi, TahminiUcret, YapilanIslem) VALUES
    (1, 1, 'Açılışta mavi ekran hatası veriyor',   'Inceleniyor',   '2026-12-18', 1500,   ''),
    (2, 2, 'Ekranı kırık, dokunmatik çalışmıyor',  'ParcaBekliyor', '2026-12-19', 4250.5, 'Yeni ekran sipariş edildi'),
    (3, 2, 'Şarj olmuyor, kablo takınca ısınıyor', 'Bekliyor',      '2026-12-21', 900,    ''),
    (4, 2, 'Bataryası çok hızlı bitiyor',          'Tamamlandi',    '2026-12-15', 1750,   'Batarya değiştirildi');
