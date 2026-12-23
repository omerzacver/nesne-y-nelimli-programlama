using System.Globalization;
using TeknikServisTakip.DataAccess;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.Forms
{
    /// <summary>Cihaz kaydı ve iş emri oluşturma ekranı.</summary>
    public partial class FrmIsEmri : Form
    {
        private List<Cihaz> _cihazlar = new List<Cihaz>();

        public FrmIsEmri()
        {
            InitializeComponent();
        }

        private void FrmIsEmri_Load(object sender, EventArgs e)
        {
            foreach (CihazTuru tur in Enum.GetValues<CihazTuru>())
                cmbCihazTuru.Items.Add(tur);

            // Sıralama enum ile aynı olduğu için SelectedIndex doğrudan duruma çevrilebilir.
            foreach (IsEmriDurumu durum in Enum.GetValues<IsEmriDurumu>())
                cmbDurum.Items.Add(durum.Metin());

            VerileriYukle();
            Temizle();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                var musteri = cmbMusteri.SelectedItem as Musteri;
                if (musteri == null)
                    throw new IsKuraliException("Lütfen bir müşteri seçin.");

                var personel = cmbPersonel.SelectedItem as Personel;
                if (personel == null)
                    throw new IsKuraliException("Lütfen bir personel seçin.");

                Cihaz cihaz = rdoYeniCihaz.Checked ? YeniCihazOlustur() : cmbCihaz.SelectedItem as Cihaz;

                var emir = new IsEmri(musteri, cihaz, personel, txtAriza.Text, UcretiOku(), dtpTeslimTarihi.Value);
                emir.DurumDegistir((IsEmriDurumu)cmbDurum.SelectedIndex, txtYapilanIslem.Text);

                Veritabani.IsEmriEkle(emir);

                VerileriYukle();
                Temizle();
                Mesaj.Basarili($"{emir.Id} numaralı iş emri oluşturuldu.");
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

        // Seçilen türe göre Bilgisayar, Telefon veya Tablet nesnesi oluşturur.
        private Cihaz YeniCihazOlustur()
        {
            if (cmbCihazTuru.SelectedItem == null)
                throw new IsKuraliException("Lütfen cihaz türünü seçin.");

            switch ((CihazTuru)cmbCihazTuru.SelectedItem)
            {
                case CihazTuru.Bilgisayar:
                    // TryParse: sayı yazılmazsa program çökmez, false döner.
                    if (!int.TryParse(txtRam.Text.Trim(), out int ram))
                        throw new IsKuraliException("RAM zorunludur ve tam sayı olmalıdır. Örnek: 16");
                    return new Bilgisayar(txtMarka.Text, txtModel.Text, txtSeriNo.Text, ram, txtIslemci.Text);

                case CihazTuru.Telefon:
                    return new Telefon(txtMarka.Text, txtModel.Text, txtSeriNo.Text, txtIsletimSistemi.Text);

                default:
                    return new Tablet(txtMarka.Text, txtModel.Text, txtSeriNo.Text, txtIsletimSistemi.Text);
            }
        }

        private decimal UcretiOku()
        {
            // Binlik ayırıcıya izin vermiyoruz: "1500.50" yanlışlıkla 150050 olarak okunmasın.
            NumberStyles bicim = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;

            if (!decimal.TryParse(txtUcret.Text.Trim(), bicim, CultureInfo.GetCultureInfo("tr-TR"), out decimal ucret))
                throw new IsKuraliException("Tahmini ücret sayı olmalıdır. Kuruş için virgül kullanın. Örnek: 1500,50");

            return ucret;
        }

        private void VerileriYukle()
        {
            try
            {
                cmbMusteri.Items.Clear();
                foreach (Musteri musteri in Veritabani.MusterileriGetir())
                    cmbMusteri.Items.Add(musteri);

                cmbPersonel.Items.Clear();
                foreach (Personel personel in Veritabani.PersonelleriGetir())
                    cmbPersonel.Items.Add(personel);

                _cihazlar = Veritabani.CihazlariGetir();
            }
            catch (VeritabaniException hata)
            {
                Mesaj.Hata(hata.Message);
            }
        }

        // Kayıtlı cihaz listesinde sadece seçili müşterinin cihazları görünür.
        private void MusterininCihazlariniGoster()
        {
            cmbCihaz.Items.Clear();
            if (cmbMusteri.SelectedItem is Musteri musteri)
            {
                foreach (Cihaz cihaz in _cihazlar.Where(c => c.MusteriId == musteri.Id))
                    cmbCihaz.Items.Add(cihaz);
            }
        }

        private void cmbMusteri_SelectedIndexChanged(object sender, EventArgs e)
        {
            MusterininCihazlariniGoster();
        }

        private void rdoYeniCihaz_CheckedChanged(object sender, EventArgs e)
        {
            AlanlariAyarla();
        }

        private void cmbCihazTuru_SelectedIndexChanged(object sender, EventArgs e)
        {
            AlanlariAyarla();
        }

        // Yeni/kayıtlı cihaz seçimine ve cihaz türüne göre alanları açar, kapatır.
        private void AlanlariAyarla()
        {
            bool yeniCihaz = rdoYeniCihaz.Checked;
            cmbCihaz.Enabled = !yeniCihaz;
            pnlYeniCihaz.Enabled = yeniCihaz;

            bool bilgisayar = cmbCihazTuru.SelectedItem is CihazTuru tur && tur == CihazTuru.Bilgisayar;
            lblRam.Visible = txtRam.Visible = bilgisayar;
            lblIslemci.Visible = txtIslemci.Visible = bilgisayar;
            lblIsletimSistemi.Visible = txtIsletimSistemi.Visible = !bilgisayar;
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void Temizle()
        {
            cmbMusteri.SelectedIndex = -1;
            cmbPersonel.SelectedIndex = -1;
            MusterininCihazlariniGoster();

            rdoYeniCihaz.Checked = true;
            cmbCihazTuru.SelectedIndex = 0;
            txtMarka.Clear();
            txtModel.Clear();
            txtSeriNo.Clear();
            txtRam.Clear();
            txtIslemci.Clear();
            txtIsletimSistemi.Clear();

            cmbDurum.SelectedIndex = 0;
            dtpTeslimTarihi.Value = DateTime.Today;
            txtUcret.Clear();
            txtAriza.Clear();
            txtYapilanIslem.Clear();

            AlanlariAyarla();
            cmbMusteri.Focus();
        }
    }
}
