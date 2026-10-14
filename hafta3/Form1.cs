namespace hafta3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Seçili bir veya birden fazla öğeyi listBox3'e ekler
            foreach (var item in listBox2.SelectedItems)
            {
                listBox3.Items.Add(item);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Listede şehir var mı kontrol et
            if (listBox2.Items.Count == 0)
            {
                MessageBox.Show("2. liste boş!");
                return;
            }

            string enUzunSehir = "";

            // 2. listedeki tüm şehirleri tek tek tara
            foreach (var item in listBox2.Items)
            {
                string sehir = item.ToString();

                // Mevcut kelime öncekinden daha uzunsa güncelle
                if (sehir.Length > enUzunSehir.Length)
                {
                    enUzunSehir = sehir;
                }
            }

            // Bulunan en uzun şehri 3. listeye ekle
            listBox3.Items.Add(enUzunSehir);
        }
    }
}
