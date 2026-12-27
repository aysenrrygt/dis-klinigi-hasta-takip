namespace DisKlinigi.Forms
{
    partial class HastaForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            pnlGiris = new Panel();
            btnTemizle = new FontAwesome.Sharp.IconButton();
            btnSil = new FontAwesome.Sharp.IconButton();
            btnGuncelle = new FontAwesome.Sharp.IconButton();
            btnKaydet = new FontAwesome.Sharp.IconButton();
            txtNotlar = new TextBox();
            lblNotlar = new Label();
            cmbCinsiyet = new ComboBox();
            lblCinsiyet = new Label();
            dtpDogumTarihi = new DateTimePicker();
            lblDogumTarihi = new Label();
            txtTelefon = new TextBox();
            lblTelefon = new Label();
            txtSoyad = new TextBox();
            lblSoyad = new Label();
            txtAd = new TextBox();
            lblAd = new Label();
            txtTcKimlikNo = new TextBox();
            lblTcKimlikNo = new Label();
            lblGirisBaslik = new Label();
            pnlListe = new Panel();
            dgvHastalar = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colTcKimlikNo = new DataGridViewTextBoxColumn();
            colAd = new DataGridViewTextBoxColumn();
            colSoyad = new DataGridViewTextBoxColumn();
            colTelefon = new DataGridViewTextBoxColumn();
            colDogumTarihi = new DataGridViewTextBoxColumn();
            colCinsiyet = new DataGridViewTextBoxColumn();
            pnlArama = new Panel();
            txtAra = new TextBox();
            lblAra = new Label();
            pnlGiris.SuspendLayout();
            pnlListe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHastalar).BeginInit();
            pnlArama.SuspendLayout();
            SuspendLayout();
            //
            // pnlGiris
            //
            pnlGiris.AutoScroll = true;
            pnlGiris.Controls.Add(btnTemizle);
            pnlGiris.Controls.Add(btnSil);
            pnlGiris.Controls.Add(btnGuncelle);
            pnlGiris.Controls.Add(btnKaydet);
            pnlGiris.Controls.Add(txtNotlar);
            pnlGiris.Controls.Add(lblNotlar);
            pnlGiris.Controls.Add(cmbCinsiyet);
            pnlGiris.Controls.Add(lblCinsiyet);
            pnlGiris.Controls.Add(dtpDogumTarihi);
            pnlGiris.Controls.Add(lblDogumTarihi);
            pnlGiris.Controls.Add(txtTelefon);
            pnlGiris.Controls.Add(lblTelefon);
            pnlGiris.Controls.Add(txtSoyad);
            pnlGiris.Controls.Add(lblSoyad);
            pnlGiris.Controls.Add(txtAd);
            pnlGiris.Controls.Add(lblAd);
            pnlGiris.Controls.Add(txtTcKimlikNo);
            pnlGiris.Controls.Add(lblTcKimlikNo);
            pnlGiris.Controls.Add(lblGirisBaslik);
            pnlGiris.Dock = DockStyle.Left;
            pnlGiris.Location = new Point(16, 16);
            pnlGiris.Name = "pnlGiris";
            pnlGiris.Size = new Size(300, 568);
            pnlGiris.TabIndex = 0;
            //
            // btnTemizle
            //
            btnTemizle.FlatAppearance.BorderSize = 0;
            btnTemizle.FlatStyle = FlatStyle.Flat;
            btnTemizle.IconChar = FontAwesome.Sharp.IconChar.Eraser;
            btnTemizle.IconColor = Color.White;
            btnTemizle.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnTemizle.IconSize = 18;
            btnTemizle.Location = new Point(154, 500);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(130, 40);
            btnTemizle.TabIndex = 10;
            btnTemizle.Text = " Temizle";
            btnTemizle.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnTemizle.UseVisualStyleBackColor = false;
            btnTemizle.Click += btnTemizle_Click;
            //
            // btnSil
            //
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.IconChar = FontAwesome.Sharp.IconChar.TrashCan;
            btnSil.IconColor = Color.White;
            btnSil.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnSil.IconSize = 18;
            btnSil.Location = new Point(16, 500);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(130, 40);
            btnSil.TabIndex = 9;
            btnSil.Text = " Sil";
            btnSil.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += btnSil_Click;
            //
            // btnGuncelle
            //
            btnGuncelle.FlatAppearance.BorderSize = 0;
            btnGuncelle.FlatStyle = FlatStyle.Flat;
            btnGuncelle.IconChar = FontAwesome.Sharp.IconChar.PenToSquare;
            btnGuncelle.IconColor = Color.White;
            btnGuncelle.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnGuncelle.IconSize = 18;
            btnGuncelle.Location = new Point(154, 452);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(130, 40);
            btnGuncelle.TabIndex = 8;
            btnGuncelle.Text = " Güncelle";
            btnGuncelle.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnGuncelle.UseVisualStyleBackColor = false;
            btnGuncelle.Click += btnGuncelle_Click;
            //
            // btnKaydet
            //
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.IconChar = FontAwesome.Sharp.IconChar.FloppyDisk;
            btnKaydet.IconColor = Color.White;
            btnKaydet.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnKaydet.IconSize = 18;
            btnKaydet.Location = new Point(16, 452);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(130, 40);
            btnKaydet.TabIndex = 7;
            btnKaydet.Text = " Kaydet";
            btnKaydet.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;
            //
            // txtNotlar
            //
            txtNotlar.AcceptsReturn = true;
            txtNotlar.Location = new Point(16, 382);
            txtNotlar.MaxLength = 1000;
            txtNotlar.Multiline = true;
            txtNotlar.Name = "txtNotlar";
            txtNotlar.PlaceholderText = "Alerji, kronik hastalık, kullandığı ilaç...";
            txtNotlar.ScrollBars = ScrollBars.Vertical;
            txtNotlar.Size = new Size(268, 56);
            txtNotlar.TabIndex = 6;
            //
            // lblNotlar
            //
            lblNotlar.AutoSize = true;
            lblNotlar.Location = new Point(16, 358);
            lblNotlar.Name = "lblNotlar";
            lblNotlar.Size = new Size(205, 23);
            lblNotlar.TabIndex = 17;
            lblNotlar.Text = "Hastalık Bilgisi / Notlar";
            //
            // cmbCinsiyet
            //
            cmbCinsiyet.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCinsiyet.DropDownWidth = 160;
            cmbCinsiyet.FormattingEnabled = true;
            cmbCinsiyet.Location = new Point(154, 322);
            cmbCinsiyet.Name = "cmbCinsiyet";
            cmbCinsiyet.Size = new Size(130, 31);
            cmbCinsiyet.TabIndex = 5;
            //
            // lblCinsiyet
            //
            lblCinsiyet.AutoSize = true;
            lblCinsiyet.Location = new Point(154, 298);
            lblCinsiyet.Name = "lblCinsiyet";
            lblCinsiyet.Size = new Size(70, 23);
            lblCinsiyet.TabIndex = 16;
            lblCinsiyet.Text = "Cinsiyet";
            //
            // dtpDogumTarihi
            //
            dtpDogumTarihi.Format = DateTimePickerFormat.Short;
            dtpDogumTarihi.Location = new Point(16, 322);
            dtpDogumTarihi.Name = "dtpDogumTarihi";
            dtpDogumTarihi.Size = new Size(130, 30);
            dtpDogumTarihi.TabIndex = 4;
            //
            // lblDogumTarihi
            //
            lblDogumTarihi.AutoSize = true;
            lblDogumTarihi.Location = new Point(16, 298);
            lblDogumTarihi.Name = "lblDogumTarihi";
            lblDogumTarihi.Size = new Size(112, 23);
            lblDogumTarihi.TabIndex = 14;
            lblDogumTarihi.Text = "Doğum Tarihi";
            //
            // txtTelefon
            //
            txtTelefon.Location = new Point(16, 262);
            txtTelefon.MaxLength = 11;
            txtTelefon.Name = "txtTelefon";
            txtTelefon.PlaceholderText = "05XXXXXXXXX";
            txtTelefon.Size = new Size(268, 30);
            txtTelefon.TabIndex = 3;
            txtTelefon.KeyPress += SadeceRakam_KeyPress;
            //
            // lblTelefon
            //
            lblTelefon.AutoSize = true;
            lblTelefon.Location = new Point(16, 238);
            lblTelefon.Name = "lblTelefon";
            lblTelefon.Size = new Size(64, 23);
            lblTelefon.TabIndex = 13;
            lblTelefon.Text = "Telefon";
            //
            // txtSoyad
            //
            txtSoyad.Location = new Point(16, 202);
            txtSoyad.MaxLength = 50;
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(268, 30);
            txtSoyad.TabIndex = 2;
            //
            // lblSoyad
            //
            lblSoyad.AutoSize = true;
            lblSoyad.Location = new Point(16, 178);
            lblSoyad.Name = "lblSoyad";
            lblSoyad.Size = new Size(56, 23);
            lblSoyad.TabIndex = 12;
            lblSoyad.Text = "Soyad";
            //
            // txtAd
            //
            txtAd.Location = new Point(16, 142);
            txtAd.MaxLength = 50;
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(268, 30);
            txtAd.TabIndex = 1;
            //
            // lblAd
            //
            lblAd.AutoSize = true;
            lblAd.Location = new Point(16, 118);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(31, 23);
            lblAd.TabIndex = 11;
            lblAd.Text = "Ad";
            //
            // txtTcKimlikNo
            //
            txtTcKimlikNo.Location = new Point(16, 82);
            txtTcKimlikNo.MaxLength = 11;
            txtTcKimlikNo.Name = "txtTcKimlikNo";
            txtTcKimlikNo.Size = new Size(268, 30);
            txtTcKimlikNo.TabIndex = 0;
            txtTcKimlikNo.KeyPress += SadeceRakam_KeyPress;
            //
            // lblTcKimlikNo
            //
            lblTcKimlikNo.AutoSize = true;
            lblTcKimlikNo.Location = new Point(16, 58);
            lblTcKimlikNo.Name = "lblTcKimlikNo";
            lblTcKimlikNo.Size = new Size(108, 23);
            lblTcKimlikNo.TabIndex = 15;
            lblTcKimlikNo.Text = "TC Kimlik No";
            //
            // lblGirisBaslik
            //
            lblGirisBaslik.AutoSize = true;
            lblGirisBaslik.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblGirisBaslik.Location = new Point(14, 14);
            lblGirisBaslik.Name = "lblGirisBaslik";
            lblGirisBaslik.Size = new Size(165, 30);
            lblGirisBaslik.TabIndex = 18;
            lblGirisBaslik.Text = "Hasta Bilgileri";
            //
            // pnlListe
            //
            pnlListe.Controls.Add(dgvHastalar);
            pnlListe.Controls.Add(pnlArama);
            pnlListe.Dock = DockStyle.Fill;
            pnlListe.Location = new Point(316, 16);
            pnlListe.Name = "pnlListe";
            pnlListe.Padding = new Padding(16, 0, 0, 0);
            pnlListe.Size = new Size(614, 568);
            pnlListe.TabIndex = 1;
            //
            // dgvHastalar
            //
            dgvHastalar.AllowUserToAddRows = false;
            dgvHastalar.AllowUserToDeleteRows = false;
            dgvHastalar.AllowUserToResizeRows = false;
            dgvHastalar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.Padding = new Padding(6, 0, 0, 0);
            dgvHastalar.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvHastalar.ColumnHeadersHeight = 40;
            dgvHastalar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvHastalar.Columns.AddRange(new DataGridViewColumn[] { colId, colTcKimlikNo, colAd, colSoyad, colTelefon, colDogumTarihi, colCinsiyet });
            dgvHastalar.Dock = DockStyle.Fill;
            dgvHastalar.Location = new Point(16, 56);
            dgvHastalar.MultiSelect = false;
            dgvHastalar.Name = "dgvHastalar";
            dgvHastalar.ReadOnly = true;
            dgvHastalar.RowHeadersVisible = false;
            dgvHastalar.RowTemplate.Height = 34;
            dgvHastalar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHastalar.Size = new Size(598, 512);
            dgvHastalar.TabIndex = 1;
            dgvHastalar.CellClick += dgvHastalar_CellClick;
            dgvHastalar.DataBindingComplete += dgvHastalar_DataBindingComplete;
            //
            // colId
            //
            colId.DataPropertyName = "Id";
            colId.HeaderText = "Id";
            colId.Name = "colId";
            colId.ReadOnly = true;
            colId.Visible = false;
            //
            // colTcKimlikNo
            //
            colTcKimlikNo.DataPropertyName = "TcKimlikNo";
            colTcKimlikNo.HeaderText = "TC Kimlik No";
            colTcKimlikNo.Name = "colTcKimlikNo";
            colTcKimlikNo.ReadOnly = true;
            //
            // colAd
            //
            colAd.DataPropertyName = "Ad";
            colAd.HeaderText = "Ad";
            colAd.Name = "colAd";
            colAd.ReadOnly = true;
            //
            // colSoyad
            //
            colSoyad.DataPropertyName = "Soyad";
            colSoyad.HeaderText = "Soyad";
            colSoyad.Name = "colSoyad";
            colSoyad.ReadOnly = true;
            //
            // colTelefon
            //
            colTelefon.DataPropertyName = "Telefon";
            colTelefon.HeaderText = "Telefon";
            colTelefon.Name = "colTelefon";
            colTelefon.ReadOnly = true;
            //
            // colDogumTarihi
            //
            colDogumTarihi.DataPropertyName = "DogumTarihi";
            dataGridViewCellStyle2.Format = "dd.MM.yyyy";
            colDogumTarihi.DefaultCellStyle = dataGridViewCellStyle2;
            colDogumTarihi.HeaderText = "Doğum Tarihi";
            colDogumTarihi.Name = "colDogumTarihi";
            colDogumTarihi.ReadOnly = true;
            //
            // colCinsiyet
            //
            colCinsiyet.DataPropertyName = "Cinsiyet";
            colCinsiyet.HeaderText = "Cinsiyet";
            colCinsiyet.Name = "colCinsiyet";
            colCinsiyet.ReadOnly = true;
            //
            // pnlArama
            //
            pnlArama.Controls.Add(txtAra);
            pnlArama.Controls.Add(lblAra);
            pnlArama.Dock = DockStyle.Top;
            pnlArama.Location = new Point(16, 0);
            pnlArama.Name = "pnlArama";
            pnlArama.Size = new Size(598, 56);
            pnlArama.TabIndex = 0;
            //
            // txtAra
            //
            txtAra.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAra.Location = new Point(130, 8);
            txtAra.Name = "txtAra";
            txtAra.PlaceholderText = "Hasta adı veya soyadı yazın...";
            txtAra.Size = new Size(468, 30);
            txtAra.TabIndex = 0;
            txtAra.TextChanged += txtAra_TextChanged;
            txtAra.Enter += txtAra_Enter;
            txtAra.Leave += txtAra_Leave;
            //
            // lblAra
            //
            lblAra.AutoSize = true;
            lblAra.Location = new Point(0, 11);
            lblAra.Name = "lblAra";
            lblAra.Size = new Size(116, 23);
            lblAra.TabIndex = 1;
            lblAra.Text = "Ada göre ara:";
            //
            // HastaForm
            //
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(946, 600);
            Controls.Add(pnlListe);
            Controls.Add(pnlGiris);
            Font = new Font("Segoe UI", 10F);
            Name = "HastaForm";
            Padding = new Padding(16);
            Text = "Hasta İşlemleri";
            Load += HastaForm_Load;
            pnlGiris.ResumeLayout(false);
            pnlGiris.PerformLayout();
            pnlListe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHastalar).EndInit();
            pnlArama.ResumeLayout(false);
            pnlArama.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlGiris;
        private Label lblGirisBaslik;
        private Label lblTcKimlikNo;
        private TextBox txtTcKimlikNo;
        private Label lblAd;
        private TextBox txtAd;
        private Label lblSoyad;
        private TextBox txtSoyad;
        private Label lblTelefon;
        private TextBox txtTelefon;
        private Label lblDogumTarihi;
        private DateTimePicker dtpDogumTarihi;
        private Label lblCinsiyet;
        private ComboBox cmbCinsiyet;
        private Label lblNotlar;
        private TextBox txtNotlar;
        private FontAwesome.Sharp.IconButton btnKaydet;
        private FontAwesome.Sharp.IconButton btnGuncelle;
        private FontAwesome.Sharp.IconButton btnSil;
        private FontAwesome.Sharp.IconButton btnTemizle;
        private Panel pnlListe;
        private Panel pnlArama;
        private Label lblAra;
        private TextBox txtAra;
        private DataGridView dgvHastalar;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colTcKimlikNo;
        private DataGridViewTextBoxColumn colAd;
        private DataGridViewTextBoxColumn colSoyad;
        private DataGridViewTextBoxColumn colTelefon;
        private DataGridViewTextBoxColumn colDogumTarihi;
        private DataGridViewTextBoxColumn colCinsiyet;
    }
}
