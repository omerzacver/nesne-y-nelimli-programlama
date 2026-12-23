namespace TeknikServisTakip.Models
{
    public class Bilgisayar : Cihaz, IBakimYapilabilir
    {
        private int _ram;

        // GB cinsinden
        public int Ram
        {
            get { return _ram; }
            set
            {
                if (value <= 0 || value > 4096)
                    throw new IsKuraliException("Bilgisayar için RAM bilgisi zorunludur (1 - 4096 GB).");
                _ram = value;
            }
        }

        public string Islemci { get; set; }

        public Bilgisayar(string marka, string model, string seriNo, int ram)
            : this(marka, model, seriNo, ram, "")
        {
        }

        public Bilgisayar(string marka, string model, string seriNo, int ram, string islemci)
            : base(marka, model, seriNo)
        {
            Ram = ram;
            Islemci = (islemci ?? "").Trim();
        }

        public override CihazTuru Tur
        {
            get { return CihazTuru.Bilgisayar; }
        }

        // Örnek: "16|Intel i5"
        public override string EkBilgi
        {
            get { return $"{Ram}|{Islemci}"; }
        }

        public override string BilgiGetir()
        {
            string islemci = Islemci == "" ? "" : $", {Islemci}";
            return $"Bilgisayar: {base.BilgiGetir()} - {Ram} GB RAM{islemci}";
        }

        public int BakimPeriyoduAy
        {
            get { return 6; }
        }

        public string BakimOnerisi()
        {
            return $"{BakimPeriyoduAy} ayda bir fan temizliği ve termal macun değişimi önerilir.";
        }
    }
}
