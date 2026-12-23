using System.Diagnostics;

namespace TeknikServisTakip.Models
{
    /// <summary>
    /// Bütün cihazların temel sınıfı.
    /// abstract olduğu için "new Cihaz()" yazılamaz; Bilgisayar, Telefon veya Tablet oluşturulur.
    /// </summary>
    public abstract class Cihaz
    {
        private string _marka = "";
        private string _model = "";
        private string _seriNo = "";

        public int Id { get; set; }
        public int MusteriId { get; set; }

        public string Marka
        {
            get { return _marka; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new IsKuraliException("Marka boş olamaz.");
                _marka = value.Trim();
            }
        }

        public string Model
        {
            get { return _model; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new IsKuraliException("Model boş olamaz.");
                _model = value.Trim();
            }
        }

        // Veri gizleme: seri no herkes tarafından okunur ama set private olduğu için
        // dışarıdan değiştirilemez. Sadece constructor'da bir kez verilir.
        public string SeriNo
        {
            get { return _seriNo; }
            private set
            {
                string seriNo = (value ?? "").Trim().ToUpperInvariant();

                if (seriNo.Length < 5 || seriNo.Length > 20)
                    throw new IsKuraliException("Seri no 5 ile 20 karakter arasında olmalıdır.");
                if (seriNo.Any(k => !char.IsAsciiLetterOrDigit(k) && k != '-'))
                    throw new IsKuraliException("Seri no sadece İngilizce harf, rakam ve tire (-) içerebilir.");

                _seriNo = seriNo;
            }
        }

        // abstract: her alt sınıf bunları kendisi yazmak zorundadır.
        public abstract CihazTuru Tur { get; }
        public abstract string EkBilgi { get; }   // veritabanındaki EkBilgi sütununa yazılır

        protected Cihaz(string marka, string model, string seriNo)
        {
            Marka = marka;
            Model = model;
            SeriNo = seriNo;
            Debug.WriteLine($"[Constructor] {GetType().Name} nesnesi oluşturuldu: {SeriNo}");
        }

        public virtual string BilgiGetir()
        {
            return $"{Marka} {Model} (Seri No: {SeriNo})";
        }

        public override string ToString()
        {
            return BilgiGetir();
        }
    }
}
