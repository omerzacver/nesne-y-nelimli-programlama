namespace TeknikServisTakip.Models
{
    public class Tablet : Cihaz, IBakimYapilabilir
    {
        private string _isletimSistemi = "";

        public string IsletimSistemi
        {
            get { return _isletimSistemi; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new IsKuraliException("Tablet için işletim sistemi zorunludur.");
                _isletimSistemi = value.Trim();
            }
        }

        public Tablet(string marka, string model, string seriNo, string isletimSistemi)
            : base(marka, model, seriNo)
        {
            IsletimSistemi = isletimSistemi;
        }

        public override CihazTuru Tur
        {
            get { return CihazTuru.Tablet; }
        }

        public override string EkBilgi
        {
            get { return IsletimSistemi; }
        }

        public override string BilgiGetir()
        {
            return $"Tablet: {base.BilgiGetir()} - {IsletimSistemi}";
        }

        public int BakimPeriyoduAy
        {
            get { return 12; }
        }

        public string BakimOnerisi()
        {
            return $"{BakimPeriyoduAy} ayda bir batarya kontrolü ve ekran temizliği önerilir.";
        }
    }
}
