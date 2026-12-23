namespace TeknikServisTakip.Models
{
    public class Musteri : Kisi
    {
        private string _eposta = "";

        // E-posta isteğe bağlıdır; yazılırsa biçimi doğru olmalıdır.
        public string Eposta
        {
            get { return _eposta; }
            set
            {
                string eposta = (value ?? "").Trim();

                if (eposta != "" && !EpostaGecerliMi(eposta))
                    throw new IsKuraliException("E-posta geçersiz. Örnek: ad@site.com");

                _eposta = eposta;
            }
        }

        public string Adres { get; set; } = "";

        public Musteri()
        {
        }

        // base(...): ortak bilgileri temel sınıfın (Kisi) constructor'ına gönderir.
        public Musteri(int id, string adSoyad, string telefon, string eposta, string adres)
            : base(id, adSoyad, telefon)
        {
            Eposta = eposta;
            Adres = (adres ?? "").Trim();
        }

        public override string BilgiGetir()
        {
            return $"{AdSoyad} ({Telefon})";
        }

        private static bool EpostaGecerliMi(string eposta)
        {
            string[] parcalar = eposta.Split('@');

            return parcalar.Length == 2
                && parcalar[0] != ""
                && parcalar[1].Contains('.')
                && !parcalar[1].StartsWith('.')
                && !parcalar[1].EndsWith('.')
                && !eposta.Contains(' ');
        }
    }
}
