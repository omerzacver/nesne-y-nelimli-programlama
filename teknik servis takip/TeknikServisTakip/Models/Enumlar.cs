namespace TeknikServisTakip.Models
{
    public enum CihazTuru
    {
        Bilgisayar,
        Telefon,
        Tablet
    }

    public enum IsEmriDurumu
    {
        Bekliyor,
        Inceleniyor,
        ParcaBekliyor,
        Tamamlandi
    }

    /// <summary>
    /// Enum isimlerinde boşluk ve Türkçe harf kullanmadık.
    /// Ekranda görünecek yazıyı bu extension metot verir.
    /// </summary>
    public static class EnumMetinleri
    {
        public static string Metin(this IsEmriDurumu durum)
        {
            switch (durum)
            {
                case IsEmriDurumu.Bekliyor: return "Bekliyor";
                case IsEmriDurumu.Inceleniyor: return "İnceleniyor";
                case IsEmriDurumu.ParcaBekliyor: return "Parça Bekliyor";
                case IsEmriDurumu.Tamamlandi: return "Tamamlandı";
                default: return durum.ToString();
            }
        }
    }
}
