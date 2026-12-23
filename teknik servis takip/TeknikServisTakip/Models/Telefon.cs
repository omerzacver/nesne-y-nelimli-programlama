namespace TeknikServisTakip.Models
{
    public class Telefon : Cihaz, IBakimYapilabilir
    {
        private string _isletimSistemi = "";

        public string IsletimSistemi
        {
            get { return _isletimSistemi; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new IsKuraliException("Telefon için işletim sistemi zorunludur.");
                _isletimSistemi = value.Trim();
            }
        }

        public Telefon(string marka, string model, string seriNo, string isletimSistemi)
            : base(marka, model, seriNo)
        {
            IsletimSistemi = isletimSistemi;
        }

        public override CihazTuru Tur
        {
            get { return CihazTuru.Telefon; }
        }

        public override string EkBilgi
        {
            get { return IsletimSistemi; }
        }

        public override string BilgiGetir()
        {
            return $"Telefon: {base.BilgiGetir()} - {IsletimSistemi}";
        }

        public int BakimPeriyoduAy
        {
            get { return 12; }
        }

        public string BakimOnerisi()
        {
            return $"{BakimPeriyoduAy} ayda bir batarya sağlığı kontrolü ve şarj soketi temizliği önerilir.";
        }
    }
}
