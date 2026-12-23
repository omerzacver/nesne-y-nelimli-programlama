namespace TeknikServisTakip.Forms
{
    partial class FrmAna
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
            btnMusteri = new Button();
            btnIsEmri = new Button();
            btnTakip = new Button();
            lblOzet = new Label();
            pnlToplam = new Panel();
            lblToplamSayi = new Label();
            lblToplam = new Label();
            pnlBekliyor = new Panel();
            lblBekliyorSayi = new Label();
            lblBekliyor = new Label();
            pnlInceleniyor = new Panel();
            lblInceleniyorSayi = new Label();
            lblInceleniyor = new Label();
            pnlParca = new Panel();
            lblParcaSayi = new Label();
            lblParca = new Label();
            pnlTamamlandi = new Panel();
            lblTamamlandiSayi = new Label();
            lblTamamlandi = new Label();
            lblCihazlar = new Label();
            lstCihazlar = new ListBox();
            pnlBaslik.SuspendLayout();
            pnlToplam.SuspendLayout();
            pnlBekliyor.SuspendLayout();
            pnlInceleniyor.SuspendLayout();
            pnlParca.SuspendLayout();
            pnlTamamlandi.SuspendLayout();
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
            lblBaslik.Text = "Akıllı Teknik Servis";
            lblBaslik.AutoSize = true;
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            // 
            // lblAltBaslik
            // 
            lblAltBaslik.Location = new Point(22, 41);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.Size = new Size(120, 22);
            lblAltBaslik.Text = "İş emri takip sistemi";
            lblAltBaslik.AutoSize = true;
            lblAltBaslik.ForeColor = Color.FromArgb(190, 205, 215);
            // 
            // btnMusteri
            // 
            btnMusteri.Location = new Point(20, 90);
            btnMusteri.Name = "btnMusteri";
            btnMusteri.Size = new Size(280, 56);
            btnMusteri.TabIndex = 0;
            btnMusteri.Text = "Müşteri Yönetimi";
            btnMusteri.BackColor = Color.FromArgb(214, 104, 30);
            btnMusteri.ForeColor = Color.White;
            btnMusteri.FlatStyle = FlatStyle.Flat;
            btnMusteri.FlatAppearance.BorderSize = 0;
            btnMusteri.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnMusteri.UseVisualStyleBackColor = false;
            btnMusteri.Click += btnMusteri_Click;
            // 
            // btnIsEmri
            // 
            btnIsEmri.Location = new Point(310, 90);
            btnIsEmri.Name = "btnIsEmri";
            btnIsEmri.Size = new Size(280, 56);
            btnIsEmri.TabIndex = 1;
            btnIsEmri.Text = "Yeni İş Emri";
            btnIsEmri.BackColor = Color.FromArgb(214, 104, 30);
            btnIsEmri.ForeColor = Color.White;
            btnIsEmri.FlatStyle = FlatStyle.Flat;
            btnIsEmri.FlatAppearance.BorderSize = 0;
            btnIsEmri.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnIsEmri.UseVisualStyleBackColor = false;
            btnIsEmri.Click += btnIsEmri_Click;
            // 
            // btnTakip
            // 
            btnTakip.Location = new Point(600, 90);
            btnTakip.Name = "btnTakip";
            btnTakip.Size = new Size(280, 56);
            btnTakip.TabIndex = 2;
            btnTakip.Text = "İş Emri Takip";
            btnTakip.BackColor = Color.FromArgb(214, 104, 30);
            btnTakip.ForeColor = Color.White;
            btnTakip.FlatStyle = FlatStyle.Flat;
            btnTakip.FlatAppearance.BorderSize = 0;
            btnTakip.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnTakip.UseVisualStyleBackColor = false;
            btnTakip.Click += btnTakip_Click;
            // 
            // lblOzet
            // 
            lblOzet.Location = new Point(20, 166);
            lblOzet.Name = "lblOzet";
            lblOzet.Size = new Size(120, 22);
            lblOzet.Text = "İş emri özeti";
            lblOzet.AutoSize = true;
            lblOzet.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            // 
            // pnlToplam
            // 
            pnlToplam.Controls.Add(lblToplamSayi);
            pnlToplam.Controls.Add(lblToplam);
            pnlToplam.Location = new Point(20, 196);
            pnlToplam.Name = "pnlToplam";
            pnlToplam.Size = new Size(164, 86);
            pnlToplam.BackColor = Color.White;
            pnlToplam.BorderStyle = BorderStyle.FixedSingle;
            // 
            // lblToplamSayi
            // 
            lblToplamSayi.Location = new Point(10, 6);
            lblToplamSayi.Name = "lblToplamSayi";
            lblToplamSayi.Size = new Size(142, 44);
            lblToplamSayi.Text = "0";
            lblToplamSayi.ForeColor = Color.FromArgb(31, 58, 77);
            lblToplamSayi.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            // 
            // lblToplam
            // 
            lblToplam.Location = new Point(14, 54);
            lblToplam.Name = "lblToplam";
            lblToplam.Size = new Size(120, 22);
            lblToplam.Text = "Toplam";
            lblToplam.AutoSize = true;
            // 
            // pnlBekliyor
            // 
            pnlBekliyor.Controls.Add(lblBekliyorSayi);
            pnlBekliyor.Controls.Add(lblBekliyor);
            pnlBekliyor.Location = new Point(194, 196);
            pnlBekliyor.Name = "pnlBekliyor";
            pnlBekliyor.Size = new Size(164, 86);
            pnlBekliyor.BackColor = Color.White;
            pnlBekliyor.BorderStyle = BorderStyle.FixedSingle;
            // 
            // lblBekliyorSayi
            // 
            lblBekliyorSayi.Location = new Point(10, 6);
            lblBekliyorSayi.Name = "lblBekliyorSayi";
            lblBekliyorSayi.Size = new Size(142, 44);
            lblBekliyorSayi.Text = "0";
            lblBekliyorSayi.ForeColor = Color.FromArgb(176, 126, 12);
            lblBekliyorSayi.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            // 
            // lblBekliyor
            // 
            lblBekliyor.Location = new Point(14, 54);
            lblBekliyor.Name = "lblBekliyor";
            lblBekliyor.Size = new Size(120, 22);
            lblBekliyor.Text = "Bekliyor";
            lblBekliyor.AutoSize = true;
            // 
            // pnlInceleniyor
            // 
            pnlInceleniyor.Controls.Add(lblInceleniyorSayi);
            pnlInceleniyor.Controls.Add(lblInceleniyor);
            pnlInceleniyor.Location = new Point(368, 196);
            pnlInceleniyor.Name = "pnlInceleniyor";
            pnlInceleniyor.Size = new Size(164, 86);
            pnlInceleniyor.BackColor = Color.White;
            pnlInceleniyor.BorderStyle = BorderStyle.FixedSingle;
            // 
            // lblInceleniyorSayi
            // 
            lblInceleniyorSayi.Location = new Point(10, 6);
            lblInceleniyorSayi.Name = "lblInceleniyorSayi";
            lblInceleniyorSayi.Size = new Size(142, 44);
            lblInceleniyorSayi.Text = "0";
            lblInceleniyorSayi.ForeColor = Color.FromArgb(37, 99, 175);
            lblInceleniyorSayi.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            // 
            // lblInceleniyor
            // 
            lblInceleniyor.Location = new Point(14, 54);
            lblInceleniyor.Name = "lblInceleniyor";
            lblInceleniyor.Size = new Size(120, 22);
            lblInceleniyor.Text = "İnceleniyor";
            lblInceleniyor.AutoSize = true;
            // 
            // pnlParca
            // 
            pnlParca.Controls.Add(lblParcaSayi);
            pnlParca.Controls.Add(lblParca);
            pnlParca.Location = new Point(542, 196);
            pnlParca.Name = "pnlParca";
            pnlParca.Size = new Size(164, 86);
            pnlParca.BackColor = Color.White;
            pnlParca.BorderStyle = BorderStyle.FixedSingle;
            // 
            // lblParcaSayi
            // 
            lblParcaSayi.Location = new Point(10, 6);
            lblParcaSayi.Name = "lblParcaSayi";
            lblParcaSayi.Size = new Size(142, 44);
            lblParcaSayi.Text = "0";
            lblParcaSayi.ForeColor = Color.FromArgb(178, 58, 58);
            lblParcaSayi.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            // 
            // lblParca
            // 
            lblParca.Location = new Point(14, 54);
            lblParca.Name = "lblParca";
            lblParca.Size = new Size(120, 22);
            lblParca.Text = "Parça Bekliyor";
            lblParca.AutoSize = true;
            // 
            // pnlTamamlandi
            // 
            pnlTamamlandi.Controls.Add(lblTamamlandiSayi);
            pnlTamamlandi.Controls.Add(lblTamamlandi);
            pnlTamamlandi.Location = new Point(716, 196);
            pnlTamamlandi.Name = "pnlTamamlandi";
            pnlTamamlandi.Size = new Size(164, 86);
            pnlTamamlandi.BackColor = Color.White;
            pnlTamamlandi.BorderStyle = BorderStyle.FixedSingle;
            // 
            // lblTamamlandiSayi
            // 
            lblTamamlandiSayi.Location = new Point(10, 6);
            lblTamamlandiSayi.Name = "lblTamamlandiSayi";
            lblTamamlandiSayi.Size = new Size(142, 44);
            lblTamamlandiSayi.Text = "0";
            lblTamamlandiSayi.ForeColor = Color.FromArgb(38, 128, 78);
            lblTamamlandiSayi.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            // 
            // lblTamamlandi
            // 
            lblTamamlandi.Location = new Point(14, 54);
            lblTamamlandi.Name = "lblTamamlandi";
            lblTamamlandi.Size = new Size(120, 22);
            lblTamamlandi.Text = "Tamamlandı";
            lblTamamlandi.AutoSize = true;
            // 
            // lblCihazlar
            // 
            lblCihazlar.Location = new Point(20, 302);
            lblCihazlar.Name = "lblCihazlar";
            lblCihazlar.Size = new Size(120, 22);
            lblCihazlar.Text = "Kayıtlı cihazlar";
            lblCihazlar.AutoSize = true;
            lblCihazlar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            // 
            // lstCihazlar
            // 
            lstCihazlar.Location = new Point(20, 332);
            lstCihazlar.Name = "lstCihazlar";
            lstCihazlar.Size = new Size(860, 238);
            lstCihazlar.TabIndex = 3;
            lstCihazlar.FormattingEnabled = true;
            lstCihazlar.ItemHeight = 17;
            lstCihazlar.IntegralHeight = false;
            lstCihazlar.HorizontalScrollbar = true;
            // 
            // FrmAna
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(245, 246, 248);
            ClientSize = new Size(900, 590);
            Controls.Add(pnlBaslik);
            Controls.Add(btnMusteri);
            Controls.Add(btnIsEmri);
            Controls.Add(btnTakip);
            Controls.Add(lblOzet);
            Controls.Add(pnlToplam);
            Controls.Add(pnlBekliyor);
            Controls.Add(pnlInceleniyor);
            Controls.Add(pnlParca);
            Controls.Add(pnlTamamlandi);
            Controls.Add(lblCihazlar);
            Controls.Add(lstCihazlar);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmAna";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Teknik Servis Takip";
            Load += FrmAna_Load;
            pnlBaslik.ResumeLayout(false);
            pnlBaslik.PerformLayout();
            pnlToplam.ResumeLayout(false);
            pnlToplam.PerformLayout();
            pnlBekliyor.ResumeLayout(false);
            pnlBekliyor.PerformLayout();
            pnlInceleniyor.ResumeLayout(false);
            pnlInceleniyor.PerformLayout();
            pnlParca.ResumeLayout(false);
            pnlParca.PerformLayout();
            pnlTamamlandi.ResumeLayout(false);
            pnlTamamlandi.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlBaslik;
        private Label lblBaslik;
        private Label lblAltBaslik;
        private Button btnMusteri;
        private Button btnIsEmri;
        private Button btnTakip;
        private Label lblOzet;
        private Panel pnlToplam;
        private Label lblToplamSayi;
        private Label lblToplam;
        private Panel pnlBekliyor;
        private Label lblBekliyorSayi;
        private Label lblBekliyor;
        private Panel pnlInceleniyor;
        private Label lblInceleniyorSayi;
        private Label lblInceleniyor;
        private Panel pnlParca;
        private Label lblParcaSayi;
        private Label lblParca;
        private Panel pnlTamamlandi;
        private Label lblTamamlandiSayi;
        private Label lblTamamlandi;
        private Label lblCihazlar;
        private ListBox lstCihazlar;
    }
}
