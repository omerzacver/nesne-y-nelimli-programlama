namespace TeknikServisTakip.Forms
{
    partial class FrmTakip
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            colNo = new DataGridViewTextBoxColumn();
            colMusteri = new DataGridViewTextBoxColumn();
            colCihaz = new DataGridViewTextBoxColumn();
            colSeriNo = new DataGridViewTextBoxColumn();
            colAriza = new DataGridViewTextBoxColumn();
            colPersonel = new DataGridViewTextBoxColumn();
            colDurum = new DataGridViewTextBoxColumn();
            colTeslim = new DataGridViewTextBoxColumn();
            colUcret = new DataGridViewTextBoxColumn();
            colYapilan = new DataGridViewTextBoxColumn();
            pnlBaslik = new Panel();
            lblBaslik = new Label();
            lblAltBaslik = new Label();
            lblArama = new Label();
            txtArama = new TextBox();
            lblDurumFiltre = new Label();
            cmbDurumFiltre = new ComboBox();
            lblKayitSayisi = new Label();
            dgvIsEmirleri = new DataGridView();
            pnlGuncelle = new Panel();
            lblSecili = new Label();
            lblBakim = new Label();
            lblYeniDurum = new Label();
            cmbYeniDurum = new ComboBox();
            lblYapilanIslem = new Label();
            txtYapilanIslem = new TextBox();
            btnGuncelle = new Button();
            pnlBaslik.SuspendLayout();
            pnlGuncelle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvIsEmirleri).BeginInit();
            SuspendLayout();
            // 
            // pnlBaslik
            // 
            pnlBaslik.Controls.Add(lblBaslik);
            pnlBaslik.Controls.Add(lblAltBaslik);
            pnlBaslik.Location = new Point(0, 0);
            pnlBaslik.Name = "pnlBaslik";
            pnlBaslik.Size = new Size(1260, 70);
            pnlBaslik.BackColor = Color.FromArgb(31, 58, 77);
            pnlBaslik.Dock = DockStyle.Top;
            // 
            // lblBaslik
            // 
            lblBaslik.Location = new Point(20, 9);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(120, 22);
            lblBaslik.Text = "İş Emri Takip";
            lblBaslik.AutoSize = true;
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            // 
            // lblAltBaslik
            // 
            lblAltBaslik.Location = new Point(22, 41);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.Size = new Size(120, 22);
            lblAltBaslik.Text = "Listeleyin, arayın, durum güncelleyin";
            lblAltBaslik.AutoSize = true;
            lblAltBaslik.ForeColor = Color.FromArgb(190, 205, 215);
            // 
            // lblArama
            // 
            lblArama.Location = new Point(20, 84);
            lblArama.Name = "lblArama";
            lblArama.Size = new Size(120, 22);
            lblArama.Text = "Müşteri adı veya seri no ara";
            lblArama.AutoSize = true;
            // 
            // txtArama
            // 
            txtArama.Location = new Point(20, 107);
            txtArama.Name = "txtArama";
            txtArama.Size = new Size(330, 25);
            txtArama.TabIndex = 0;
            txtArama.MaxLength = 100;
            txtArama.TextChanged += txtArama_TextChanged;
            // 
            // lblDurumFiltre
            // 
            lblDurumFiltre.Location = new Point(370, 84);
            lblDurumFiltre.Name = "lblDurumFiltre";
            lblDurumFiltre.Size = new Size(120, 22);
            lblDurumFiltre.Text = "Durum filtresi";
            lblDurumFiltre.AutoSize = true;
            // 
            // cmbDurumFiltre
            // 
            cmbDurumFiltre.Location = new Point(370, 107);
            cmbDurumFiltre.Name = "cmbDurumFiltre";
            cmbDurumFiltre.Size = new Size(200, 25);
            cmbDurumFiltre.TabIndex = 1;
            cmbDurumFiltre.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDurumFiltre.FormattingEnabled = true;
            cmbDurumFiltre.SelectedIndexChanged += cmbDurumFiltre_SelectedIndexChanged;
            // 
            // lblKayitSayisi
            // 
            lblKayitSayisi.Location = new Point(590, 111);
            lblKayitSayisi.Name = "lblKayitSayisi";
            lblKayitSayisi.Size = new Size(120, 22);
            lblKayitSayisi.Text = "0 kayıt";
            lblKayitSayisi.AutoSize = true;
            // 
            // dgvIsEmirleri
            // 
            dgvIsEmirleri.Columns.AddRange(new DataGridViewColumn[] { colNo, colMusteri, colCihaz, colSeriNo, colAriza, colPersonel, colDurum, colTeslim, colUcret, colYapilan });
            dgvIsEmirleri.Location = new Point(20, 146);
            dgvIsEmirleri.Name = "dgvIsEmirleri";
            dgvIsEmirleri.Size = new Size(1220, 310);
            dgvIsEmirleri.TabIndex = 2;
            dgvIsEmirleri.AllowUserToAddRows = false;
            dgvIsEmirleri.AllowUserToDeleteRows = false;
            dgvIsEmirleri.AllowUserToResizeRows = false;
            dgvIsEmirleri.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvIsEmirleri.BackgroundColor = Color.White;
            dgvIsEmirleri.BorderStyle = BorderStyle.FixedSingle;
            dgvIsEmirleri.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvIsEmirleri.MultiSelect = false;
            dgvIsEmirleri.ReadOnly = true;
            dgvIsEmirleri.RowHeadersVisible = false;
            dgvIsEmirleri.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvIsEmirleri.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvIsEmirleri.SelectionChanged += dgvIsEmirleri_SelectionChanged;
            // 
            // colNo
            // 
            colNo.FillWeight = 35F;
            colNo.HeaderText = "No";
            colNo.Name = "colNo";
            colNo.ReadOnly = true;
            // 
            // colMusteri
            // 
            colMusteri.FillWeight = 105F;
            colMusteri.HeaderText = "Müşteri";
            colMusteri.Name = "colMusteri";
            colMusteri.ReadOnly = true;
            // 
            // colCihaz
            // 
            colCihaz.FillWeight = 150F;
            colCihaz.HeaderText = "Cihaz";
            colCihaz.Name = "colCihaz";
            colCihaz.ReadOnly = true;
            // 
            // colSeriNo
            // 
            colSeriNo.FillWeight = 85F;
            colSeriNo.HeaderText = "Seri No";
            colSeriNo.Name = "colSeriNo";
            colSeriNo.ReadOnly = true;
            // 
            // colAriza
            // 
            colAriza.FillWeight = 225F;
            colAriza.HeaderText = "Arıza";
            colAriza.Name = "colAriza";
            colAriza.ReadOnly = true;
            // 
            // colPersonel
            // 
            colPersonel.FillWeight = 85F;
            colPersonel.HeaderText = "Personel";
            colPersonel.Name = "colPersonel";
            colPersonel.ReadOnly = true;
            // 
            // colDurum
            // 
            colDurum.FillWeight = 90F;
            colDurum.HeaderText = "Durum";
            colDurum.Name = "colDurum";
            colDurum.ReadOnly = true;
            // 
            // colTeslim
            // 
            colTeslim.FillWeight = 85F;
            colTeslim.HeaderText = "Teslim Tarihi";
            colTeslim.Name = "colTeslim";
            colTeslim.ReadOnly = true;
            // 
            // colUcret
            // 
            colUcret.FillWeight = 90F;
            colUcret.HeaderText = "Tahmini Ücret";
            colUcret.Name = "colUcret";
            colUcret.ReadOnly = true;
            // 
            // colYapilan
            // 
            colYapilan.FillWeight = 140F;
            colYapilan.HeaderText = "Yapılan İşlem";
            colYapilan.Name = "colYapilan";
            colYapilan.ReadOnly = true;
            // 
            // pnlGuncelle
            // 
            pnlGuncelle.Controls.Add(lblSecili);
            pnlGuncelle.Controls.Add(lblBakim);
            pnlGuncelle.Controls.Add(lblYeniDurum);
            pnlGuncelle.Controls.Add(cmbYeniDurum);
            pnlGuncelle.Controls.Add(lblYapilanIslem);
            pnlGuncelle.Controls.Add(txtYapilanIslem);
            pnlGuncelle.Controls.Add(btnGuncelle);
            pnlGuncelle.Location = new Point(20, 472);
            pnlGuncelle.Name = "pnlGuncelle";
            pnlGuncelle.Size = new Size(1220, 150);
            pnlGuncelle.BackColor = Color.White;
            pnlGuncelle.BorderStyle = BorderStyle.FixedSingle;
            pnlGuncelle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // lblSecili
            // 
            lblSecili.Location = new Point(14, 10);
            lblSecili.Name = "lblSecili";
            lblSecili.Size = new Size(120, 22);
            lblSecili.Text = "Güncellemek için listeden bir iş emri seçin.";
            lblSecili.AutoSize = true;
            lblSecili.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            // 
            // lblBakim
            // 
            lblBakim.Location = new Point(14, 34);
            lblBakim.Name = "lblBakim";
            lblBakim.Size = new Size(120, 22);
            lblBakim.Text = "";
            lblBakim.AutoSize = true;
            lblBakim.ForeColor = Color.FromArgb(95, 105, 115);
            // 
            // lblYeniDurum
            // 
            lblYeniDurum.Location = new Point(14, 68);
            lblYeniDurum.Name = "lblYeniDurum";
            lblYeniDurum.Size = new Size(120, 22);
            lblYeniDurum.Text = "Yeni Durum";
            lblYeniDurum.AutoSize = true;
            // 
            // cmbYeniDurum
            // 
            cmbYeniDurum.Location = new Point(14, 92);
            cmbYeniDurum.Name = "cmbYeniDurum";
            cmbYeniDurum.Size = new Size(200, 25);
            cmbYeniDurum.TabIndex = 3;
            cmbYeniDurum.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbYeniDurum.FormattingEnabled = true;
            // 
            // lblYapilanIslem
            // 
            lblYapilanIslem.Location = new Point(234, 68);
            lblYapilanIslem.Name = "lblYapilanIslem";
            lblYapilanIslem.Size = new Size(120, 22);
            lblYapilanIslem.Text = "Yapılan İşlem (Tamamlandı için zorunlu)";
            lblYapilanIslem.AutoSize = true;
            // 
            // txtYapilanIslem
            // 
            txtYapilanIslem.Location = new Point(234, 92);
            txtYapilanIslem.Name = "txtYapilanIslem";
            txtYapilanIslem.Size = new Size(740, 44);
            txtYapilanIslem.TabIndex = 4;
            txtYapilanIslem.MaxLength = 500;
            txtYapilanIslem.Multiline = true;
            txtYapilanIslem.ScrollBars = ScrollBars.Vertical;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(994, 92);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(210, 44);
            btnGuncelle.TabIndex = 5;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.BackColor = Color.FromArgb(214, 104, 30);
            btnGuncelle.ForeColor = Color.White;
            btnGuncelle.FlatStyle = FlatStyle.Flat;
            btnGuncelle.FlatAppearance.BorderSize = 0;
            btnGuncelle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGuncelle.UseVisualStyleBackColor = false;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // FrmTakip
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(245, 246, 248);
            ClientSize = new Size(1260, 640);
            Controls.Add(pnlBaslik);
            Controls.Add(lblArama);
            Controls.Add(txtArama);
            Controls.Add(lblDurumFiltre);
            Controls.Add(cmbDurumFiltre);
            Controls.Add(lblKayitSayisi);
            Controls.Add(dgvIsEmirleri);
            Controls.Add(pnlGuncelle);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(1200, 600);
            Name = "FrmTakip";
            StartPosition = FormStartPosition.CenterParent;
            Text = "İş Emri Takip";
            Load += FrmTakip_Load;
            pnlBaslik.ResumeLayout(false);
            pnlBaslik.PerformLayout();
            pnlGuncelle.ResumeLayout(false);
            pnlGuncelle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvIsEmirleri).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridViewTextBoxColumn colNo;
        private DataGridViewTextBoxColumn colMusteri;
        private DataGridViewTextBoxColumn colCihaz;
        private DataGridViewTextBoxColumn colSeriNo;
        private DataGridViewTextBoxColumn colAriza;
        private DataGridViewTextBoxColumn colPersonel;
        private DataGridViewTextBoxColumn colDurum;
        private DataGridViewTextBoxColumn colTeslim;
        private DataGridViewTextBoxColumn colUcret;
        private DataGridViewTextBoxColumn colYapilan;
        private Panel pnlBaslik;
        private Label lblBaslik;
        private Label lblAltBaslik;
        private Label lblArama;
        private TextBox txtArama;
        private Label lblDurumFiltre;
        private ComboBox cmbDurumFiltre;
        private Label lblKayitSayisi;
        private DataGridView dgvIsEmirleri;
        private Panel pnlGuncelle;
        private Label lblSecili;
        private Label lblBakim;
        private Label lblYeniDurum;
        private ComboBox cmbYeniDurum;
        private Label lblYapilanIslem;
        private TextBox txtYapilanIslem;
        private Button btnGuncelle;
    }
}
