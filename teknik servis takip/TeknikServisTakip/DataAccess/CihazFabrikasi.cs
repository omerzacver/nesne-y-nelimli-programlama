using TeknikServisTakip.Models;

namespace TeknikServisTakip.DataAccess
{
    /// <summary>Cihazlar tablosundaki bir satırdan doğru türde nesne üretir.</summary>
    public static class CihazFabrikasi
    {
        public static Cihaz Olustur(CihazTuru tur, string marka, string model, string seriNo, string ekBilgi)
        {
            switch (tur)
            {
                case CihazTuru.Bilgisayar:
                    string[] parcalar = ekBilgi.Split('|', 2);   // "16|Intel i5"
                    int.TryParse(parcalar[0], out int ram);
                    string islemci = parcalar.Length > 1 ? parcalar[1] : "";
                    return new Bilgisayar(marka, model, seriNo, ram, islemci);

                case CihazTuru.Telefon:
                    return new Telefon(marka, model, seriNo, ekBilgi);

                case CihazTuru.Tablet:
                    return new Tablet(marka, model, seriNo, ekBilgi);

                default:
                    throw new IsKuraliException("Bilinmeyen cihaz türü.");
            }
        }
    }
}
