-- Teknik Servis Takip - tablo oluşturma scripti (SQLite)

CREATE TABLE IF NOT EXISTS Musteriler (
    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
    AdSoyad   TEXT NOT NULL,
    Telefon   TEXT NOT NULL,
    Eposta    TEXT NOT NULL DEFAULT '',
    Adres     TEXT NOT NULL DEFAULT ''
);

CREATE TABLE IF NOT EXISTS Personeller (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    AdSoyad     TEXT NOT NULL,
    Telefon     TEXT NOT NULL,
    PersonelNo  TEXT NOT NULL UNIQUE,
    Uzmanlik    TEXT NOT NULL DEFAULT ''
);

-- 1 müşteri -> N cihaz
CREATE TABLE IF NOT EXISTS Cihazlar (
    Id         INTEGER PRIMARY KEY AUTOINCREMENT,
    MusteriId  INTEGER NOT NULL,
    CihazTuru  TEXT NOT NULL CHECK (CihazTuru IN ('Bilgisayar', 'Telefon', 'Tablet')),
    Marka      TEXT NOT NULL,
    Model      TEXT NOT NULL,
    SeriNo     TEXT NOT NULL UNIQUE,
    EkBilgi    TEXT NOT NULL,
    FOREIGN KEY (MusteriId) REFERENCES Musteriler (Id)
);

-- 1 cihaz -> N iş emri, 1 personel -> N iş emri
CREATE TABLE IF NOT EXISTS IsEmirleri (
    Id               INTEGER PRIMARY KEY AUTOINCREMENT,
    CihazId          INTEGER NOT NULL,
    PersonelId       INTEGER NOT NULL,
    ArizaAciklamasi  TEXT NOT NULL,
    Durum            TEXT NOT NULL CHECK (Durum IN ('Bekliyor', 'Inceleniyor', 'ParcaBekliyor', 'Tamamlandi')),
    TeslimTarihi     TEXT NOT NULL,
    TahminiUcret     NUMERIC NOT NULL CHECK (TahminiUcret >= 0),
    YapilanIslem     TEXT NOT NULL DEFAULT '',
    FOREIGN KEY (CihazId) REFERENCES Cihazlar (Id),
    FOREIGN KEY (PersonelId) REFERENCES Personeller (Id)
);
