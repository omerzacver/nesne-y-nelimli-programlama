namespace TeknikServisTakip.Models
{
    /// <summary>
    /// Bir doğrulama veya iş kuralı bozulduğunda fırlatılır.
    /// Formlar bu hatayı yakalayıp mesajı kullanıcıya gösterir.
    /// </summary>
    public class IsKuraliException : Exception
    {
        public IsKuraliException(string mesaj) : base(mesaj)
        {
        }
    }
}
