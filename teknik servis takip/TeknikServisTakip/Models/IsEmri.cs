namespace TeknikServisTakip.Models
{
    /// <summary>Müşteri, cihaz ve personel nesnelerini bir araya getiren sınıf.</summary>
    public class IsEmri
    {
        private const int EnAzArizaUzunlugu = 10;

        private string _arizaAciklamasi = "";
        private decimal _ucret;
        private IsEmriDurumu _durum = IsEmriDurumu.Bekliyor;
        private string _yapilanIslem = "";

        public int Id { get; set; }
        public DateTime TeslimTarihi { get; set; }

        // Sadece okunur: iş emri oluştuktan sonra başka müşteriye/cihaza bağlanamaz.
        public Musteri Musteri { get; }
        public Cihaz Cihaz { get; }
        public Personel Personel { get; }

        public string ArizaAciklamasi
        {
            get { return _arizaAciklamasi; }
            set
            {
                string aciklama = (value ?? "").Trim();
                if (aciklama.Length < EnAzArizaUzunlugu)
                    throw new IsKuraliException($"Arıza açıklaması en az {EnAzArizaUzunlugu} karakter olmalıdır.");
                _arizaAciklamasi = aciklama;
            }
        }

        public decimal Ucret
        {
            get { return _ucret; }
            set
            {
                if (value < 0)
                    throw new IsKuraliException("Tahmini ücret 0'dan küçük olamaz.");
                _ucret = value;
            }
        }

        // Veri gizleme: Durum ve YapilanIslem için set yok.
        // Değiştirmenin tek yolu kuralları kontrol eden DurumDegistir() metodudur.
        public IsEmriDurumu Durum
        {
            get { return _durum; }
        }

        public string YapilanIslem
        {
            get { return _yapilanIslem; }
        }

        // Yeni iş emri: durumu her zaman "Bekliyor" olarak başlar.
        public IsEmri(Musteri musteri, Cihaz cihaz, Personel personel,
                      string arizaAciklamasi, decimal ucret, DateTime teslimTarihi)
        {
            Musteri = musteri ?? throw new IsKuraliException("Lütfen bir müşteri seçin.");
            Cihaz = cihaz ?? throw new IsKuraliException("Lütfen bir cihaz seçin.");
            Personel = personel ?? throw new IsKuraliException("Lütfen bir personel seçin.");
            ArizaAciklamasi = arizaAciklamasi;
            Ucret = ucret;
            TeslimTarihi = teslimTarihi.Date;
        }

        // Veritabanından okunan iş emri: id, durum ve yapılan işlem de bellidir.
        public IsEmri(int id, Musteri musteri, Cihaz cihaz, Personel personel,
                      string arizaAciklamasi, decimal ucret, DateTime teslimTarihi,
                      IsEmriDurumu durum, string yapilanIslem)
            : this(musteri, cihaz, personel, arizaAciklamasi, ucret, teslimTarihi)
        {
            Id = id;
            _durum = durum;
            _yapilanIslem = yapilanIslem ?? "";
        }

        public void DurumDegistir(IsEmriDurumu yeniDurum, string yapilanIslem)
        {
            string islem = (yapilanIslem ?? "").Trim();

            // Sadece "Bekliyor"u yasaklasaydık Tamamlandı -> İnceleniyor -> Bekliyor yoluyla
            // kural aşılabilirdi. Bu yüzden tamamlanan iş emri hiçbir eski duruma dönemez.
            if (_durum == IsEmriDurumu.Tamamlandi && yeniDurum != IsEmriDurumu.Tamamlandi)
                throw new IsKuraliException(
                    $"Tamamlanmış bir iş emri tekrar \"{yeniDurum.Metin()}\" durumuna alınamaz.");

            if (yeniDurum == IsEmriDurumu.Tamamlandi && islem == "")
                throw new IsKuraliException("İş emri tamamlanırken Yapılan İşlem alanı boş bırakılamaz.");

            _durum = yeniDurum;
            _yapilanIslem = islem;
        }
    }
}
