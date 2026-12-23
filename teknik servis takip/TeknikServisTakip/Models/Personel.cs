namespace TeknikServisTakip.Models
{
    public class Personel : Kisi
    {
        private string _personelNo = "";

        public string PersonelNo
        {
            get { return _personelNo; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new IsKuraliException("Personel numarası boş olamaz.");

                _personelNo = value.Trim();
            }
        }

        public string Uzmanlik { get; set; } = "";

        public Personel()
        {
        }

        // Uzmanlık verilmezse "Genel" kabul edilir. this(...) ile alttaki constructor'a zincirlenir.
        public Personel(int id, string adSoyad, string telefon, string personelNo)
            : this(id, adSoyad, telefon, personelNo, "Genel")
        {
        }

        public Personel(int id, string adSoyad, string telefon, string personelNo, string uzmanlik)
            : base(id, adSoyad, telefon)
        {
            PersonelNo = personelNo;
            Uzmanlik = uzmanlik;
        }

        public override string BilgiGetir()
        {
            return $"{PersonelNo} - {AdSoyad} ({Uzmanlik})";
        }
    }
}
