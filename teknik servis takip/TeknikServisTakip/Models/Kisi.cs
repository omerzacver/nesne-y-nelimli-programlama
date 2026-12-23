using System.Diagnostics;

namespace TeknikServisTakip.Models
{
    /// <summary>Musteri ve Personel için temel sınıf.</summary>
    public class Kisi
    {
        // Kapsülleme: alanlar private, dışarıdan erişim sadece property ile.
        private string _adSoyad = "";
        private string _telefon = "";

        public int Id { get; set; }

        public string AdSoyad
        {
            get { return _adSoyad; }
            set
            {
                string ad = (value ?? "").Trim();

                if (ad.Length < 3)
                    throw new IsKuraliException("Ad soyad boş olamaz, en az 3 karakter olmalıdır.");
                if (ad.Any(char.IsDigit))
                    throw new IsKuraliException("Ad soyad içinde rakam olamaz.");

                _adSoyad = ad;
            }
        }

        public string Telefon
        {
            get { return _telefon; }
            set { _telefon = TelefonuDogrula(value); }
        }

        // Parametresiz constructor
        public Kisi()
        {
            Debug.WriteLine($"[Constructor] {GetType().Name} nesnesi oluşturuldu.");
        }

        // Parametreli constructor. this() önce yukarıdaki constructor'ı çalıştırır (constructor chaining).
        public Kisi(int id, string adSoyad, string telefon) : this()
        {
            Id = id;
            AdSoyad = adSoyad;   // alan yerine property kullanıyoruz ki doğrulama çalışsın
            Telefon = telefon;
        }

        // virtual: alt sınıflar bu metodu override edebilir.
        public virtual string BilgiGetir()
        {
            return $"{AdSoyad} - {Telefon}";
        }

        // ComboBox bir nesneyi gösterirken ToString() çağırır.
        public override string ToString()
        {
            return BilgiGetir();
        }

        private static string TelefonuDogrula(string deger)
        {
            string metin = (deger ?? "").Trim();

            if (metin == "")
                throw new IsKuraliException("Telefon boş olamaz.");
            if (metin.Any(k => !char.IsAsciiDigit(k) && !" ()-+".Contains(k)))
                throw new IsKuraliException("Telefon sadece rakamlardan oluşmalıdır.");

            string rakamlar = new string(metin.Where(char.IsAsciiDigit).ToArray());

            // 90555..., 555... ve 0555... yazımlarının hepsini 0555... biçimine çeviriyoruz.
            if (rakamlar.Length == 12 && rakamlar.StartsWith("90"))
                rakamlar = rakamlar.Substring(1);
            else if (rakamlar.Length == 10 && rakamlar[0] != '0')
                rakamlar = "0" + rakamlar;

            if (rakamlar.Length != 11 || rakamlar[0] != '0' || rakamlar[1] == '0')
                throw new IsKuraliException("Telefon geçersiz. Örnek: 0555 123 45 67");
            if (rakamlar.Substring(1).Distinct().Count() == 1)
                throw new IsKuraliException("Telefon aynı rakamın tekrarı olamaz.");

            return rakamlar;
        }
    }
}
