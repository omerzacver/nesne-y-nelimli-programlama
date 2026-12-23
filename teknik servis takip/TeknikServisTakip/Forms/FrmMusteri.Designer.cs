namespace TeknikServisTakip.Forms
{
    partial class FrmMusteri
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
            colId = new DataGridViewTextBoxColumn();
            colAdSoyad = new DataGridViewTextBoxColumn();
            colTelefon = new DataGridViewTextBoxColumn();
            colEposta = new DataGridViewTextBoxColumn();
            colAdres = new DataGridViewTextBoxColumn();
            pnlBaslik = new Panel();
            lblBaslik = new Label();
            lblAltBaslik = new Label();
            lblAdSoyad = new Label();
            txtAdSoyad = new TextBox();
            lblTelefon = new Label();
            txtTelefon = new TextBox();
            lblEposta = new Label();
            txtEposta = new TextBox();
            lblAdres = new Label();
            txtAdres = new TextBox();
            btnKaydet = new Button();
            btnTemizle = new Button();
            dgvMusteriler = new DataGridView();
            pnlBaslik.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMusteriler).BeginInit();
            SuspendLayout();
            // 
            // pnlBaslik
            // 
            pnlBaslik.Controls.Add(lblBaslik);
            pnlBaslik.Controls.Add(lblAltBaslik);
            pnlBaslik.Location = new Point(0, 0);
            pnlBaslik.Name = "pnlBaslik";
            pnlBaslik.Size = new Size(980, 70);
            pnlBaslik.BackColor = Color.FromArgb(31, 58, 77);
            pnlBaslik.Dock = DockStyle.Top;
            // 
            // lblBaslik
            // 
            lblBaslik.Location = new Point(20, 9);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(120, 22);
            lblBaslik.Text = "Müşteri Yönetimi";
            lblBaslik.AutoSize = true;
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            // 
            // lblAltBaslik
            // 
            lblAltBaslik.Location = new Point(22, 41);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.Size = new Size(120, 22);
            lblAltBaslik.Text = "Yeni müşteri ekleyin, kayıtlı müşterileri görün";
            lblAltBaslik.AutoSize = true;
            lblAltBaslik.ForeColor = Color.FromArgb(190, 205, 215);
            // 
            // lblAdSoyad
            // 
            lblAdSoyad.Location = new Point(20, 90);
            lblAdSoyad.Name = "lblAdSoyad";
            lblAdSoyad.Size = new Size(120, 22);
            lblAdSoyad.Text = "Ad Soyad *";
            lblAdSoyad.AutoSize = true;
            // 
            // txtAdSoyad
            // 
            txtAdSoyad.Location = new Point(20, 113);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.Size = new Size(280, 25);
            txtAdSoyad.TabIndex = 0;
            txtAdSoyad.MaxLength = 80;
            // 
            // lblTelefon
            // 
            lblTelefon.Location = new Point(20, 152);
            lblTelefon.Name = "lblTelefon";
            lblTelefon.Size = new Size(120, 22);
            lblTelefon.Text = "Telefon *";
            lblTelefon.AutoSize = true;
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(20, 175);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(280, 25);
            txtTelefon.TabIndex = 1;
            txtTelefon.MaxLength = 20;
            // 
            // lblEposta
            // 
            lblEposta.Location = new Point(20, 214);
            lblEposta.Name = "lblEposta";
            lblEposta.Size = new Size(120, 22);
            lblEposta.Text = "E-posta";
            lblEposta.AutoSize = true;
            // 
            // txtEposta
            // 
            txtEposta.Location = new Point(20, 237);
            txtEposta.Name = "txtEposta";
            txtEposta.Size = new Size(280, 25);
            txtEposta.TabIndex = 2;
            txtEposta.MaxLength = 100;
            // 
            // lblAdres
            // 
            lblAdres.Location = new Point(20, 276);
            lblAdres.Name = "lblAdres";
            lblAdres.Size = new Size(120, 22);
            lblAdres.Text = "Adres";
            lblAdres.AutoSize = true;
            // 
            // txtAdres
            // 
            txtAdres.Location = new Point(20, 299);
            txtAdres.Name = "txtAdres";
            txtAdres.Size = new Size(280, 70);
            txtAdres.TabIndex = 3;
            txtAdres.MaxLength = 250;
            txtAdres.Multiline = true;
            txtAdres.ScrollBars = ScrollBars.Vertical;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(20, 385);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(160, 40);
            btnKaydet.TabIndex = 4;
            btnKaydet.Text = "Kaydet";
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
            btnTemizle.Location = new Point(190, 385);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(110, 40);
            btnTemizle.TabIndex = 5;
            btnTemizle.Text = "Temizle";
            btnTemizle.BackColor = Color.FromArgb(225, 229, 233);
            btnTemizle.ForeColor = Color.FromArgb(31, 58, 77);
            btnTemizle.FlatStyle = FlatStyle.Flat;
            btnTemizle.FlatAppearance.BorderSize = 0;
            btnTemizle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnTemizle.UseVisualStyleBackColor = false;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // dgvMusteriler
            // 
            dgvMusteriler.Columns.AddRange(new DataGridViewColumn[] { colId, colAdSoyad, colTelefon, colEposta, colAdres });
            dgvMusteriler.Location = new Point(325, 90);
            dgvMusteriler.Name = "dgvMusteriler";
            dgvMusteriler.Size = new Size(635, 410);
            dgvMusteriler.TabIndex = 6;
            dgvMusteriler.AllowUserToAddRows = false;
            dgvMusteriler.AllowUserToDeleteRows = false;
            dgvMusteriler.AllowUserToResizeRows = false;
            dgvMusteriler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMusteriler.BackgroundColor = Color.White;
            dgvMusteriler.BorderStyle = BorderStyle.FixedSingle;
            dgvMusteriler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMusteriler.MultiSelect = false;
            dgvMusteriler.ReadOnly = true;
            dgvMusteriler.RowHeadersVisible = false;
            dgvMusteriler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMusteriler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // colId
            // 
            colId.FillWeight = 35F;
            colId.HeaderText = "No";
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // colAdSoyad
            // 
            colAdSoyad.FillWeight = 110F;
            colAdSoyad.HeaderText = "Ad Soyad";
            colAdSoyad.Name = "colAdSoyad";
            colAdSoyad.ReadOnly = true;
            // 
            // colTelefon
            // 
            colTelefon.FillWeight = 90F;
            colTelefon.HeaderText = "Telefon";
            colTelefon.Name = "colTelefon";
            colTelefon.ReadOnly = true;
            // 
            // colEposta
            // 
            colEposta.FillWeight = 130F;
            colEposta.HeaderText = "E-posta";
            colEposta.Name = "colEposta";
            colEposta.ReadOnly = true;
            // 
            // colAdres
            // 
            colAdres.FillWeight = 130F;
            colAdres.HeaderText = "Adres";
            colAdres.Name = "colAdres";
            colAdres.ReadOnly = true;
            // 
            // FrmMusteri
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(245, 246, 248);
            ClientSize = new Size(980, 520);
            Controls.Add(pnlBaslik);
            Controls.Add(lblAdSoyad);
            Controls.Add(txtAdSoyad);
            Controls.Add(lblTelefon);
            Controls.Add(txtTelefon);
            Controls.Add(lblEposta);
            Controls.Add(txtEposta);
            Controls.Add(lblAdres);
            Controls.Add(txtAdres);
            Controls.Add(btnKaydet);
            Controls.Add(btnTemizle);
            Controls.Add(dgvMusteriler);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(920, 480);
            Name = "FrmMusteri";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Müşteri Yönetimi";
            Load += FrmMusteri_Load;
            pnlBaslik.ResumeLayout(false);
            pnlBaslik.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMusteriler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colAdSoyad;
        private DataGridViewTextBoxColumn colTelefon;
        private DataGridViewTextBoxColumn colEposta;
        private DataGridViewTextBoxColumn colAdres;
        private Panel pnlBaslik;
        private Label lblBaslik;
        private Label lblAltBaslik;
        private Label lblAdSoyad;
        private TextBox txtAdSoyad;
        private Label lblTelefon;
        private TextBox txtTelefon;
        private Label lblEposta;
        private TextBox txtEposta;
        private Label lblAdres;
        private TextBox txtAdres;
        private Button btnKaydet;
        private Button btnTemizle;
        private DataGridView dgvMusteriler;
    }
}
