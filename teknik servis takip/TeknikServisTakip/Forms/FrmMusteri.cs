using TeknikServisTakip.DataAccess;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.Forms
{
    /// <summary>Müşteri ekleme ve listeleme ekranı.</summary>
    public partial class FrmMusteri : Form
    {
        public FrmMusteri()
        {
            InitializeComponent();
        }

        private void FrmMusteri_Load(object sender, EventArgs e)
        {
            MusterileriListele();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                // Bilgiler hatalıysa Musteri sınıfındaki property'ler hata fırlatır ve kayıt yapılmaz.
                var musteri = new Musteri(0, txtAdSoyad.Text, txtTelefon.Text, txtEposta.Text, txtAdres.Text);
                Veritabani.MusteriEkle(musteri);

                Temizle();
                MusterileriListele();
                Mesaj.Basarili($"{musteri.AdSoyad} kaydedildi.");
            }
            catch (IsKuraliException hata)
            {
                Mesaj.Uyari(hata.Message);
            }
            catch (VeritabaniException hata)
            {
                Mesaj.Hata(hata.Message);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void MusterileriListele()
        {
            try
            {
                dgvMusteriler.Rows.Clear();
                foreach (Musteri musteri in Veritabani.MusterileriGetir())
                {
                    dgvMusteriler.Rows.Add(musteri.Id, musteri.AdSoyad, musteri.Telefon,
                                           musteri.Eposta, musteri.Adres);
                }
                dgvMusteriler.ClearSelection();
            }
            catch (VeritabaniException hata)
            {
                Mesaj.Hata(hata.Message);
            }
        }

        private void Temizle()
        {
            txtAdSoyad.Clear();
            txtTelefon.Clear();
            txtEposta.Clear();
            txtAdres.Clear();
            txtAdSoyad.Focus();
        }
    }
}
