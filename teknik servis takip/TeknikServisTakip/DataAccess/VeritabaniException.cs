namespace TeknikServisTakip.DataAccess
{
    /// <summary>
    /// Veritabanı hatalarını kullanıcının anlayacağı bir mesajla formlara taşır.
    /// Asıl teknik hata InnerException içinde saklanır.
    /// </summary>
    public class VeritabaniException : Exception
    {
        public VeritabaniException(string mesaj, Exception asilHata) : base(mesaj, asilHata)
        {
        }
    }
}
