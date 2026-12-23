namespace TeknikServisTakip.Models
{
    /// <summary>
    /// Periyodik bakımı yapılabilen cihazların uyması gereken sözleşme.
    /// Interface sadece "ne yapılacağını" söyler, "nasıl yapılacağını" sınıflar yazar.
    /// </summary>
    public interface IBakimYapilabilir
    {
        int BakimPeriyoduAy { get; }

        string BakimOnerisi();
    }
}
