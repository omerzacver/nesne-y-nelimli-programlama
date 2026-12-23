namespace TeknikServisTakip.Forms
{
    partial class FrmIsEmri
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
            pnlBaslik = new Panel();
            lblBaslik = new Label();
            lblAltBaslik = new Label();
            lblMusteri = new Label();
            cmbMusteri = new ComboBox();
            rdoYeniCihaz = new RadioButton();
            rdoKayitliCihaz = new RadioButton();
            cmbCihaz = new ComboBox();
            pnlYeniCihaz = new Panel();
            lblCihazTuru = new Label();
            cmbCihazTuru = new ComboBox();
            lblMarka = new Label();
            txtMarka = new TextBox();
            lblModel = new Label();
            txtModel = new TextBox();
            lblSeriNo = new Label();
            txtSeriNo = new TextBox();
            lblRam = new Label();
            txtRam = new TextBox();
            lblIslemci = new Label();
            txtIslemci = new TextBox();
            lblIsletimSistemi = new Label();
            txtIsletimSistemi = new TextBox();
            lblPersonel = new Label();
            cmbPersonel = new ComboBox();
            lblTeslimTarihi = new Label();
            dtpTeslimTarihi = new DateTimePicker();
            lblDurum = new Label();
            cmbDurum = new ComboBox();
            lblUcret = new Label();
            txtUcret = new TextBox();
            lblAriza = new Label();
            txtAriza = new TextBox();
            lblYapilanIslem = new Label();
            txtYapilanIslem = new TextBox();
            btnKaydet = new Button();
            btnTemizle = new Button();
            pnlBaslik.SuspendLayout();
            pnlYeniCihaz.SuspendLayout();
            SuspendLayout();
            // 
            // pnlBaslik
            // 
            pnlBaslik.Controls.Add(lblBaslik);
            pnlBaslik.Controls.Add(lblAltBaslik);
            pnlBaslik.Location = new Point(0, 0);
            pnlBaslik.Name = "pnlBaslik";
            pnlBaslik.Size = new Size(900, 70);
            pnlBaslik.BackColor = Color.FromArgb(31, 58, 77);
            pnlBaslik.Dock = DockStyle.Top;
            // 
            // lblBaslik
            // 
            lblBaslik.Location = new Point(20, 9);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(120, 22);
            lblBaslik.Text = "Yeni İş Emri";
            lblBaslik.AutoSize = true;
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            // 
            // lblAltBaslik
            // 
            lblAltBaslik.Location = new Point(22, 41);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.Size = new Size(120, 22);
            lblAltBaslik.Text = "Cihazı kaydedin ve iş emrini oluşturun";
            lblAltBaslik.AutoSize = true;
            lblAltBaslik.ForeColor = Color.FromArgb(190, 205, 215);
            // 
            // lblMusteri
            // 
            lblMusteri.Location = new Point(20, 88);
            lblMusteri.Name = "lblMusteri";
            lblMusteri.Size = new Size(120, 22);
            lblMusteri.Text = "Müşteri *";
            lblMusteri.AutoSize = true;
            // 
            // cmbMusteri
            // 
            cmbMusteri.Location = new Point(20, 111);
            cmbMusteri.Name = "cmbMusteri";
            cmbMusteri.Size = new Size(410, 25);
            cmbMusteri.TabIndex = 0;
            cmbMusteri.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMusteri.FormattingEnabled = true;
            cmbMusteri.SelectedIndexChanged += cmbMusteri_SelectedIndexChanged;
            // 
            // rdoYeniCihaz
            // 
            rdoYeniCihaz.Location = new Point(20, 150);
            rdoYeniCihaz.Name = "rdoYeniCihaz";
            rdoYeniCihaz.Size = new Size(120, 24);
            rdoYeniCihaz.TabIndex = 1;
            rdoYeniCihaz.Text = "Yeni cihaz";
            rdoYeniCihaz.AutoSize = true;
            rdoYeniCihaz.Checked = true;
            rdoYeniCihaz.TabStop = true;
            rdoYeniCihaz.CheckedChanged += rdoYeniCihaz_CheckedChanged;
            // 
            // rdoKayitliCihaz
            // 
            rdoKayitliCihaz.Location = new Point(150, 150);
            rdoKayitliCihaz.Name = "rdoKayitliCihaz";
            rdoKayitliCihaz.Size = new Size(200, 24);
            rdoKayitliCihaz.TabIndex = 2;
            rdoKayitliCihaz.Text = "Müşterinin kayıtlı cihazı";
            rdoKayitliCihaz.AutoSize = true;
            // 
            // cmbCihaz
            // 
            cmbCihaz.Location = new Point(20, 180);
            cmbCihaz.Name = "cmbCihaz";
            cmbCihaz.Size = new Size(410, 25);
            cmbCihaz.TabIndex = 3;
            cmbCihaz.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCihaz.FormattingEnabled = true;
            // 
            // pnlYeniCihaz
            // 
            pnlYeniCihaz.Controls.Add(lblCihazTuru);
            pnlYeniCihaz.Controls.Add(cmbCihazTuru);
            pnlYeniCihaz.Controls.Add(lblMarka);
            pnlYeniCihaz.Controls.Add(txtMarka);
            pnlYeniCihaz.Controls.Add(lblModel);
            pnlYeniCihaz.Controls.Add(txtModel);
            pnlYeniCihaz.Controls.Add(lblSeriNo);
            pnlYeniCihaz.Controls.Add(txtSeriNo);
            pnlYeniCihaz.Controls.Add(lblRam);
            pnlYeniCihaz.Controls.Add(txtRam);
            pnlYeniCihaz.Controls.Add(lblIslemci);
            pnlYeniCihaz.Controls.Add(txtIslemci);
            pnlYeniCihaz.Controls.Add(lblIsletimSistemi);
            pnlYeniCihaz.Controls.Add(txtIsletimSistemi);
            pnlYeniCihaz.Location = new Point(20, 220);
            pnlYeniCihaz.Name = "pnlYeniCihaz";
            pnlYeniCihaz.Size = new Size(410, 290);
            pnlYeniCihaz.BackColor = Color.White;
            pnlYeniCihaz.BorderStyle = BorderStyle.FixedSingle;
            // 
            // lblCihazTuru
            // 
            lblCihazTuru.Location = new Point(14, 10);
            lblCihazTuru.Name = "lblCihazTuru";
            lblCihazTuru.Size = new Size(120, 22);
            lblCihazTuru.Text = "Cihaz Türü *";
            lblCihazTuru.AutoSize = true;
            // 
            // cmbCihazTuru
            // 
            cmbCihazTuru.Location = new Point(14, 33);
            cmbCihazTuru.Name = "cmbCihazTuru";
            cmbCihazTuru.Size = new Size(380, 25);
            cmbCihazTuru.TabIndex = 4;
            cmbCihazTuru.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCihazTuru.FormattingEnabled = true;
            cmbCihazTuru.SelectedIndexChanged += cmbCihazTuru_SelectedIndexChanged;
            // 
            // lblMarka
            // 
            lblMarka.Location = new Point(14, 72);
            lblMarka.Name = "lblMarka";
            lblMarka.Size = new Size(120, 22);
            lblMarka.Text = "Marka *";
            lblMarka.AutoSize = true;
            // 
            // txtMarka
            // 
            txtMarka.Location = new Point(14, 95);
            txtMarka.Name = "txtMarka";
            txtMarka.Size = new Size(180, 25);
            txtMarka.TabIndex = 5;
            txtMarka.MaxLength = 50;
            // 
            // lblModel
            // 
            lblModel.Location = new Point(214, 72);
            lblModel.Name = "lblModel";
            lblModel.Size = new Size(120, 22);
            lblModel.Text = "Model *";
            lblModel.AutoSize = true;
            // 
            // txtModel
            // 
            txtModel.Location = new Point(214, 95);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(180, 25);
            txtModel.TabIndex = 6;
            txtModel.MaxLength = 50;
            // 
            // lblSeriNo
            // 
            lblSeriNo.Location = new Point(14, 134);
            lblSeriNo.Name = "lblSeriNo";
            lblSeriNo.Size = new Size(120, 22);
            lblSeriNo.Text = "Seri No * (5-20 karakter)";
            lblSeriNo.AutoSize = true;
            // 
            // txtSeriNo
            // 
            txtSeriNo.Location = new Point(14, 157);
            txtSeriNo.Name = "txtSeriNo";
            txtSeriNo.Size = new Size(380, 25);
            txtSeriNo.TabIndex = 7;
            txtSeriNo.MaxLength = 30;
            // 
            // lblRam
            // 
            lblRam.Location = new Point(14, 196);
            lblRam.Name = "lblRam";
            lblRam.Size = new Size(120, 22);
            lblRam.Text = "RAM (GB) *";
            lblRam.AutoSize = true;
            // 
            // txtRam
            // 
            txtRam.Location = new Point(14, 219);
            txtRam.Name = "txtRam";
            txtRam.Size = new Size(180, 25);
            txtRam.TabIndex = 8;
            txtRam.MaxLength = 10;
            // 
            // lblIslemci
            // 
            lblIslemci.Location = new Point(214, 196);
            lblIslemci.Name = "lblIslemci";
            lblIslemci.Size = new Size(120, 22);
            lblIslemci.Text = "İşlemci";
            lblIslemci.AutoSize = true;
            // 
            // txtIslemci
            // 
            txtIslemci.Location = new Point(214, 219);
            txtIslemci.Name = "txtIslemci";
            txtIslemci.Size = new Size(180, 25);
            txtIslemci.TabIndex = 9;
            txtIslemci.MaxLength = 50;
            // 
            // lblIsletimSistemi
            // 
            lblIsletimSistemi.Location = new Point(14, 196);
            lblIsletimSistemi.Name = "lblIsletimSistemi";
            lblIsletimSistemi.Size = new Size(120, 22);
            lblIsletimSistemi.Text = "İşletim Sistemi *";
            lblIsletimSistemi.AutoSize = true;
            // 
            // txtIsletimSistemi
            // 
            txtIsletimSistemi.Location = new Point(14, 219);
            txtIsletimSistemi.Name = "txtIsletimSistemi";
            txtIsletimSistemi.Size = new Size(380, 25);
            txtIsletimSistemi.TabIndex = 10;
            txtIsletimSistemi.MaxLength = 50;
            // 
            // lblPersonel
            // 
            lblPersonel.Location = new Point(470, 88);
            lblPersonel.Name = "lblPersonel";
            lblPersonel.Size = new Size(120, 22);
            lblPersonel.Text = "Sorumlu Personel *";
            lblPersonel.AutoSize = true;
            // 
            // cmbPersonel
            // 
            cmbPersonel.Location = new Point(470, 111);
            cmbPersonel.Name = "cmbPersonel";
            cmbPersonel.Size = new Size(410, 25);
            cmbPersonel.TabIndex = 11;
            cmbPersonel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPersonel.FormattingEnabled = true;
            // 
            // lblTeslimTarihi
            // 
            lblTeslimTarihi.Location = new Point(470, 150);
            lblTeslimTarihi.Name = "lblTeslimTarihi";
            lblTeslimTarihi.Size = new Size(120, 22);
            lblTeslimTarihi.Text = "Teslim Tarihi *";
            lblTeslimTarihi.AutoSize = true;
            // 
            // dtpTeslimTarihi
            // 
            dtpTeslimTarihi.Location = new Point(470, 173);
            dtpTeslimTarihi.Name = "dtpTeslimTarihi";
            dtpTeslimTarihi.Size = new Size(195, 25);
            dtpTeslimTarihi.TabIndex = 12;
            dtpTeslimTarihi.Format = DateTimePickerFormat.Short;
            // 
            // lblDurum
            // 
            lblDurum.Location = new Point(685, 150);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(120, 22);
            lblDurum.Text = "Durum *";
            lblDurum.AutoSize = true;
            // 
            // cmbDurum
            // 
            cmbDurum.Location = new Point(685, 173);
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Size = new Size(195, 25);
            cmbDurum.TabIndex = 13;
            cmbDurum.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDurum.FormattingEnabled = true;
            // 
            // lblUcret
            // 
            lblUcret.Location = new Point(470, 212);
            lblUcret.Name = "lblUcret";
            lblUcret.Size = new Size(120, 22);
            lblUcret.Text = "Tahmini Ücret (TL) *";
            lblUcret.AutoSize = true;
            // 
            // txtUcret
            // 
            txtUcret.Location = new Point(470, 235);
            txtUcret.Name = "txtUcret";
            txtUcret.Size = new Size(195, 25);
            txtUcret.TabIndex = 14;
            txtUcret.MaxLength = 12;
            // 
            // lblAriza
            // 
            lblAriza.Location = new Point(470, 274);
            lblAriza.Name = "lblAriza";
            lblAriza.Size = new Size(120, 22);
            lblAriza.Text = "Arıza Açıklaması * (en az 10 karakter)";
            lblAriza.AutoSize = true;
            // 
            // txtAriza
            // 
            txtAriza.Location = new Point(470, 297);
            txtAriza.Name = "txtAriza";
            txtAriza.Size = new Size(410, 90);
            txtAriza.TabIndex = 15;
            txtAriza.MaxLength = 500;
            txtAriza.Multiline = true;
            txtAriza.ScrollBars = ScrollBars.Vertical;
            // 
            // lblYapilanIslem
            // 
            lblYapilanIslem.Location = new Point(470, 400);
            lblYapilanIslem.Name = "lblYapilanIslem";
            lblYapilanIslem.Size = new Size(120, 22);
            lblYapilanIslem.Text = "Yapılan İşlem (durum Tamamlandı ise zorunlu)";
            lblYapilanIslem.AutoSize = true;
            // 
            // txtYapilanIslem
            // 
            txtYapilanIslem.Location = new Point(470, 423);
            txtYapilanIslem.Name = "txtYapilanIslem";
            txtYapilanIslem.Size = new Size(410, 87);
            txtYapilanIslem.TabIndex = 16;
            txtYapilanIslem.MaxLength = 500;
            txtYapilanIslem.Multiline = true;
            txtYapilanIslem.ScrollBars = ScrollBars.Vertical;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(685, 540);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(195, 44);
            btnKaydet.TabIndex = 17;
            btnKaydet.Text = "İş Emrini Kaydet";
            btnKaydet.BackColor = Color.FromArgb(214, 104, 30);
            btnKaydet.ForeColor = Color.White;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(555, 540);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(120, 44);
            btnTemizle.TabIndex = 18;
            btnTemizle.Text = "Temizle";
            btnTemizle.BackColor = Color.FromArgb(225, 229, 233);
            btnTemizle.ForeColor = Color.FromArgb(31, 58, 77);
            btnTemizle.FlatStyle = FlatStyle.Flat;
            btnTemizle.FlatAppearance.BorderSize = 0;
            btnTemizle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnTemizle.UseVisualStyleBackColor = false;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // FrmIsEmri
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(245, 246, 248);
            ClientSize = new Size(900, 610);
            Controls.Add(pnlBaslik);
            Controls.Add(lblMusteri);
            Controls.Add(cmbMusteri);
            Controls.Add(rdoYeniCihaz);
            Controls.Add(rdoKayitliCihaz);
            Controls.Add(cmbCihaz);
            Controls.Add(pnlYeniCihaz);
            Controls.Add(lblPersonel);
            Controls.Add(cmbPersonel);
            Controls.Add(lblTeslimTarihi);
            Controls.Add(dtpTeslimTarihi);
            Controls.Add(lblDurum);
            Controls.Add(cmbDurum);
            Controls.Add(lblUcret);
            Controls.Add(txtUcret);
            Controls.Add(lblAriza);
            Controls.Add(txtAriza);
            Controls.Add(lblYapilanIslem);
            Controls.Add(txtYapilanIslem);
            Controls.Add(btnKaydet);
            Controls.Add(btnTemizle);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmIsEmri";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Yeni İş Emri";
            Load += FrmIsEmri_Load;
            pnlBaslik.ResumeLayout(false);
            pnlBaslik.PerformLayout();
            pnlYeniCihaz.ResumeLayout(false);
            pnlYeniCihaz.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlBaslik;
        private Label lblBaslik;
        private Label lblAltBaslik;
        private Label lblMusteri;
        private ComboBox cmbMusteri;
        private RadioButton rdoYeniCihaz;
        private RadioButton rdoKayitliCihaz;
        private ComboBox cmbCihaz;
        private Panel pnlYeniCihaz;
        private Label lblCihazTuru;
        private ComboBox cmbCihazTuru;
        private Label lblMarka;
        private TextBox txtMarka;
        private Label lblModel;
        private TextBox txtModel;
        private Label lblSeriNo;
        private TextBox txtSeriNo;
        private Label lblRam;
        private TextBox txtRam;
        private Label lblIslemci;
        private TextBox txtIslemci;
        private Label lblIsletimSistemi;
        private TextBox txtIsletimSistemi;
        private Label lblPersonel;
        private ComboBox cmbPersonel;
        private Label lblTeslimTarihi;
        private DateTimePicker dtpTeslimTarihi;
        private Label lblDurum;
        private ComboBox cmbDurum;
        private Label lblUcret;
        private TextBox txtUcret;
        private Label lblAriza;
        private TextBox txtAriza;
        private Label lblYapilanIslem;
        private TextBox txtYapilanIslem;
        private Button btnKaydet;
        private Button btnTemizle;
    }
}
