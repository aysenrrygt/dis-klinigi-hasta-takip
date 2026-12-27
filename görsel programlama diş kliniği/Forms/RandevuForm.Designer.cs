namespace DisKlinigi.Forms
{
    partial class RandevuForm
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            pnlGiris = new Panel();
            btnTemizle = new FontAwesome.Sharp.IconButton();
            btnSil = new FontAwesome.Sharp.IconButton();
            btnGuncelle = new FontAwesome.Sharp.IconButton();
            btnKaydet = new FontAwesome.Sharp.IconButton();
            txtAciklama = new TextBox();
            lblAciklama = new Label();
            cmbDurum = new ComboBox();
            lblDurum = new Label();
            dtpSaat = new DateTimePicker();
            dtpTarih = new DateTimePicker();
            lblTarih = new Label();
            cmbDoktor = new ComboBox();
            lblDoktor = new Label();
            cmbBrans = new ComboBox();
            lblBrans = new Label();
            txtHastaNotlari = new TextBox();
            lblHastaNotlari = new Label();
            cmbHasta = new ComboBox();
            lblHasta = new Label();
            lblGirisBaslik = new Label();
            pnlListe = new Panel();
            dgvRandevular = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colRandevuTarihi = new DataGridViewTextBoxColumn();
            colHastaAdSoyad = new DataGridViewTextBoxColumn();
            colDoktorAdSoyad = new DataGridViewTextBoxColumn();
            colDurum = new DataGridViewTextBoxColumn();
            colToplamTutar = new DataGridViewTextBoxColumn();
            colAciklama = new DataGridViewTextBoxColumn();
            pnlHizmetler = new Panel();
            lblToplamTutar = new Label();
            btnHizmetCikar = new FontAwesome.Sharp.IconButton();
            dgvRandevuHizmetleri = new DataGridView();
            colRhId = new DataGridViewTextBoxColumn();
            colRhHizmet = new DataGridViewTextBoxColumn();
            colRhAdet = new DataGridViewTextBoxColumn();
            colRhBirimFiyat = new DataGridViewTextBoxColumn();
            colRhTutar = new DataGridViewTextBoxColumn();
            btnHizmetEkle = new FontAwesome.Sharp.IconButton();
            nudAdet = new NumericUpDown();
            lblAdet = new Label();
            cmbHizmet = new ComboBox();
            lblHizmet = new Label();
            lblHizmetBaslik = new Label();
            pnlArama = new Panel();
            txtAra = new TextBox();
            lblAra = new Label();
            pnlGiris.SuspendLayout();
            pnlListe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRandevular).BeginInit();
            pnlHizmetler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRandevuHizmetleri).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudAdet).BeginInit();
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
            pnlGiris.Controls.Add(txtAciklama);
            pnlGiris.Controls.Add(lblAciklama);
            pnlGiris.Controls.Add(cmbDurum);
            pnlGiris.Controls.Add(lblDurum);
            pnlGiris.Controls.Add(dtpSaat);
            pnlGiris.Controls.Add(dtpTarih);
            pnlGiris.Controls.Add(lblTarih);
            pnlGiris.Controls.Add(cmbDoktor);
            pnlGiris.Controls.Add(lblDoktor);
            pnlGiris.Controls.Add(cmbBrans);
            pnlGiris.Controls.Add(lblBrans);
            pnlGiris.Controls.Add(txtHastaNotlari);
            pnlGiris.Controls.Add(lblHastaNotlari);
            pnlGiris.Controls.Add(cmbHasta);
            pnlGiris.Controls.Add(lblHasta);
            pnlGiris.Controls.Add(lblGirisBaslik);
            pnlGiris.Dock = DockStyle.Left;
            pnlGiris.Location = new Point(16, 16);
            pnlGiris.Name = "pnlGiris";
            pnlGiris.Size = new Size(320, 568);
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
            btnTemizle.Location = new Point(164, 464);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(140, 40);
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
            btnSil.Location = new Point(16, 464);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(140, 40);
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
            btnGuncelle.Location = new Point(164, 416);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(140, 40);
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
            btnKaydet.Location = new Point(16, 416);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(140, 40);
            btnKaydet.TabIndex = 7;
            btnKaydet.Text = " Kaydet";
            btnKaydet.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;
            //
            // txtAciklama
            //
            txtAciklama.AcceptsReturn = true;
            txtAciklama.Location = new Point(96, 340);
            txtAciklama.MaxLength = 255;
            txtAciklama.Multiline = true;
            txtAciklama.Name = "txtAciklama";
            txtAciklama.PlaceholderText = "Örn. Dolgu, kontrol...";
            txtAciklama.ScrollBars = ScrollBars.Vertical;
            txtAciklama.Size = new Size(208, 56);
            txtAciklama.TabIndex = 6;
            //
            // lblAciklama
            //
            lblAciklama.AutoSize = true;
            lblAciklama.Location = new Point(16, 344);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.Size = new Size(77, 23);
            lblAciklama.TabIndex = 17;
            lblAciklama.Text = "Açıklama";
            //
            // cmbDurum
            //
            cmbDurum.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDurum.FormattingEnabled = true;
            cmbDurum.Location = new Point(96, 302);
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Size = new Size(208, 31);
            cmbDurum.TabIndex = 5;
            //
            // lblDurum
            //
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(16, 306);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(61, 23);
            lblDurum.TabIndex = 16;
            lblDurum.Text = "Durum";
            //
            // dtpSaat
            //
            dtpSaat.CustomFormat = "HH:mm";
            dtpSaat.Format = DateTimePickerFormat.Custom;
            dtpSaat.Location = new Point(220, 264);
            dtpSaat.Name = "dtpSaat";
            dtpSaat.ShowUpDown = true;
            dtpSaat.Size = new Size(84, 30);
            dtpSaat.TabIndex = 4;
            //
            // dtpTarih
            //
            dtpTarih.Format = DateTimePickerFormat.Short;
            dtpTarih.Location = new Point(96, 264);
            dtpTarih.Name = "dtpTarih";
            dtpTarih.Size = new Size(118, 30);
            dtpTarih.TabIndex = 3;
            //
            // lblTarih
            //
            lblTarih.AutoSize = true;
            lblTarih.Location = new Point(16, 268);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(46, 23);
            lblTarih.TabIndex = 15;
            lblTarih.Text = "Tarih";
            //
            // cmbDoktor
            //
            cmbDoktor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDoktor.DropDownWidth = 360;
            cmbDoktor.FormattingEnabled = true;
            cmbDoktor.Location = new Point(96, 226);
            cmbDoktor.Name = "cmbDoktor";
            cmbDoktor.Size = new Size(208, 31);
            cmbDoktor.TabIndex = 2;
            //
            // lblDoktor
            //
            lblDoktor.AutoSize = true;
            lblDoktor.Location = new Point(16, 230);
            lblDoktor.Name = "lblDoktor";
            lblDoktor.Size = new Size(60, 23);
            lblDoktor.TabIndex = 14;
            lblDoktor.Text = "Doktor";
            //
            // cmbBrans
            //
            cmbBrans.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBrans.DropDownWidth = 300;
            cmbBrans.FormattingEnabled = true;
            cmbBrans.Location = new Point(96, 188);
            cmbBrans.Name = "cmbBrans";
            cmbBrans.Size = new Size(208, 31);
            cmbBrans.TabIndex = 1;
            cmbBrans.SelectedIndexChanged += cmbBrans_SelectedIndexChanged;
            //
            // lblBrans
            //
            lblBrans.AutoSize = true;
            lblBrans.Location = new Point(16, 192);
            lblBrans.Name = "lblBrans";
            lblBrans.Size = new Size(54, 23);
            lblBrans.TabIndex = 13;
            lblBrans.Text = "Branş";
            //
            // txtHastaNotlari
            //
            txtHastaNotlari.Location = new Point(96, 98);
            txtHastaNotlari.Multiline = true;
            txtHastaNotlari.Name = "txtHastaNotlari";
            txtHastaNotlari.PlaceholderText = "Kayıtlı not yok";
            txtHastaNotlari.ReadOnly = true;
            txtHastaNotlari.ScrollBars = ScrollBars.Vertical;
            txtHastaNotlari.Size = new Size(208, 80);
            txtHastaNotlari.TabIndex = 12;
            txtHastaNotlari.TabStop = false;
            //
            // lblHastaNotlari
            //
            lblHastaNotlari.AutoSize = true;
            lblHastaNotlari.Location = new Point(16, 102);
            lblHastaNotlari.Name = "lblHastaNotlari";
            lblHastaNotlari.Size = new Size(57, 23);
            lblHastaNotlari.TabIndex = 18;
            lblHastaNotlari.Text = "Notlar";
            //
            // cmbHasta
            //
            cmbHasta.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHasta.DropDownWidth = 260;
            cmbHasta.FormattingEnabled = true;
            cmbHasta.Location = new Point(96, 60);
            cmbHasta.Name = "cmbHasta";
            cmbHasta.Size = new Size(208, 31);
            cmbHasta.TabIndex = 0;
            cmbHasta.SelectedIndexChanged += cmbHasta_SelectedIndexChanged;
            //
            // lblHasta
            //
            lblHasta.AutoSize = true;
            lblHasta.Location = new Point(16, 64);
            lblHasta.Name = "lblHasta";
            lblHasta.Size = new Size(51, 23);
            lblHasta.TabIndex = 11;
            lblHasta.Text = "Hasta";
            //
            // lblGirisBaslik
            //
            lblGirisBaslik.AutoSize = true;
            lblGirisBaslik.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblGirisBaslik.Location = new Point(14, 14);
            lblGirisBaslik.Name = "lblGirisBaslik";
            lblGirisBaslik.Size = new Size(190, 30);
            lblGirisBaslik.TabIndex = 19;
            lblGirisBaslik.Text = "Randevu Bilgileri";
            //
            // pnlListe
            //
            pnlListe.Controls.Add(dgvRandevular);
            pnlListe.Controls.Add(pnlHizmetler);
            pnlListe.Controls.Add(pnlArama);
            pnlListe.Dock = DockStyle.Fill;
            pnlListe.Location = new Point(336, 16);
            pnlListe.Name = "pnlListe";
            pnlListe.Padding = new Padding(16, 0, 0, 0);
            pnlListe.Size = new Size(594, 568);
            pnlListe.TabIndex = 1;
            //
            // dgvRandevular
            //
            dgvRandevular.AllowUserToAddRows = false;
            dgvRandevular.AllowUserToDeleteRows = false;
            dgvRandevular.AllowUserToResizeRows = false;
            dgvRandevular.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.Padding = new Padding(6, 0, 0, 0);
            dgvRandevular.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvRandevular.ColumnHeadersHeight = 40;
            dgvRandevular.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRandevular.Columns.AddRange(new DataGridViewColumn[] { colId, colRandevuTarihi, colHastaAdSoyad, colDoktorAdSoyad, colDurum, colToplamTutar, colAciklama });
            dgvRandevular.Dock = DockStyle.Fill;
            dgvRandevular.Location = new Point(16, 56);
            dgvRandevular.MultiSelect = false;
            dgvRandevular.Name = "dgvRandevular";
            dgvRandevular.ReadOnly = true;
            dgvRandevular.RowHeadersVisible = false;
            dgvRandevular.RowTemplate.Height = 34;
            dgvRandevular.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRandevular.Size = new Size(578, 272);
            dgvRandevular.TabIndex = 1;
            dgvRandevular.CellClick += dgvRandevular_CellClick;
            dgvRandevular.DataBindingComplete += dgvRandevular_DataBindingComplete;
            //
            // colId
            //
            colId.DataPropertyName = "Id";
            colId.HeaderText = "Id";
            colId.Name = "colId";
            colId.ReadOnly = true;
            colId.Visible = false;
            //
            // colRandevuTarihi
            //
            colRandevuTarihi.DataPropertyName = "RandevuTarihi";
            dataGridViewCellStyle2.Format = "dd.MM.yyyy HH:mm";
            colRandevuTarihi.DefaultCellStyle = dataGridViewCellStyle2;
            colRandevuTarihi.FillWeight = 90F;
            colRandevuTarihi.HeaderText = "Tarih / Saat";
            colRandevuTarihi.Name = "colRandevuTarihi";
            colRandevuTarihi.ReadOnly = true;
            //
            // colHastaAdSoyad
            //
            colHastaAdSoyad.DataPropertyName = "HastaAdSoyad";
            colHastaAdSoyad.HeaderText = "Hasta";
            colHastaAdSoyad.Name = "colHastaAdSoyad";
            colHastaAdSoyad.ReadOnly = true;
            //
            // colDoktorAdSoyad
            //
            colDoktorAdSoyad.DataPropertyName = "DoktorAdSoyad";
            colDoktorAdSoyad.HeaderText = "Doktor";
            colDoktorAdSoyad.Name = "colDoktorAdSoyad";
            colDoktorAdSoyad.ReadOnly = true;
            //
            // colDurum
            //
            colDurum.DataPropertyName = "Durum";
            colDurum.FillWeight = 70F;
            colDurum.HeaderText = "Durum";
            colDurum.Name = "colDurum";
            colDurum.ReadOnly = true;
            //
            // colToplamTutar
            //
            colToplamTutar.DataPropertyName = "ToplamTutar";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Format = "N2";
            colToplamTutar.DefaultCellStyle = dataGridViewCellStyle3;
            colToplamTutar.FillWeight = 75F;
            colToplamTutar.HeaderText = "Toplam (TL)";
            colToplamTutar.Name = "colToplamTutar";
            colToplamTutar.ReadOnly = true;
            //
            // colAciklama
            //
            colAciklama.DataPropertyName = "Aciklama";
            colAciklama.FillWeight = 120F;
            colAciklama.HeaderText = "Açıklama";
            colAciklama.Name = "colAciklama";
            colAciklama.ReadOnly = true;
            //
            // pnlHizmetler
            //
            pnlHizmetler.Controls.Add(lblToplamTutar);
            pnlHizmetler.Controls.Add(btnHizmetCikar);
            pnlHizmetler.Controls.Add(dgvRandevuHizmetleri);
            pnlHizmetler.Controls.Add(btnHizmetEkle);
            pnlHizmetler.Controls.Add(nudAdet);
            pnlHizmetler.Controls.Add(lblAdet);
            pnlHizmetler.Controls.Add(cmbHizmet);
            pnlHizmetler.Controls.Add(lblHizmet);
            pnlHizmetler.Controls.Add(lblHizmetBaslik);
            pnlHizmetler.Dock = DockStyle.Bottom;
            pnlHizmetler.Location = new Point(16, 328);
            pnlHizmetler.Name = "pnlHizmetler";
            pnlHizmetler.Size = new Size(578, 240);
            pnlHizmetler.TabIndex = 2;
            //
            // lblToplamTutar
            //
            lblToplamTutar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblToplamTutar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblToplamTutar.Location = new Point(258, 206);
            lblToplamTutar.Name = "lblToplamTutar";
            lblToplamTutar.Size = new Size(320, 28);
            lblToplamTutar.TabIndex = 8;
            lblToplamTutar.Text = "Toplam Tutar: 0,00 TL";
            lblToplamTutar.TextAlign = ContentAlignment.MiddleRight;
            //
            // btnHizmetCikar
            //
            btnHizmetCikar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnHizmetCikar.FlatAppearance.BorderSize = 0;
            btnHizmetCikar.FlatStyle = FlatStyle.Flat;
            btnHizmetCikar.IconChar = FontAwesome.Sharp.IconChar.Minus;
            btnHizmetCikar.IconColor = Color.White;
            btnHizmetCikar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnHizmetCikar.IconSize = 16;
            btnHizmetCikar.Location = new Point(0, 204);
            btnHizmetCikar.Name = "btnHizmetCikar";
            btnHizmetCikar.Size = new Size(100, 32);
            btnHizmetCikar.TabIndex = 4;
            btnHizmetCikar.Text = " Çıkar";
            btnHizmetCikar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnHizmetCikar.UseVisualStyleBackColor = false;
            btnHizmetCikar.Click += btnHizmetCikar_Click;
            //
            // dgvRandevuHizmetleri
            //
            dgvRandevuHizmetleri.AllowUserToAddRows = false;
            dgvRandevuHizmetleri.AllowUserToDeleteRows = false;
            dgvRandevuHizmetleri.AllowUserToResizeRows = false;
            dgvRandevuHizmetleri.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRandevuHizmetleri.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle4.Padding = new Padding(6, 0, 0, 0);
            dgvRandevuHizmetleri.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvRandevuHizmetleri.ColumnHeadersHeight = 32;
            dgvRandevuHizmetleri.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRandevuHizmetleri.Columns.AddRange(new DataGridViewColumn[] { colRhId, colRhHizmet, colRhAdet, colRhBirimFiyat, colRhTutar });
            dgvRandevuHizmetleri.Location = new Point(0, 82);
            dgvRandevuHizmetleri.MultiSelect = false;
            dgvRandevuHizmetleri.Name = "dgvRandevuHizmetleri";
            dgvRandevuHizmetleri.ReadOnly = true;
            dgvRandevuHizmetleri.RowHeadersVisible = false;
            dgvRandevuHizmetleri.RowTemplate.Height = 28;
            dgvRandevuHizmetleri.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRandevuHizmetleri.Size = new Size(578, 116);
            dgvRandevuHizmetleri.TabIndex = 3;
            dgvRandevuHizmetleri.DataBindingComplete += dgvRandevuHizmetleri_DataBindingComplete;
            dgvRandevuHizmetleri.SelectionChanged += dgvRandevuHizmetleri_SelectionChanged;
            //
            // colRhId
            //
            colRhId.DataPropertyName = "Id";
            colRhId.HeaderText = "Id";
            colRhId.Name = "colRhId";
            colRhId.ReadOnly = true;
            colRhId.Visible = false;
            //
            // colRhHizmet
            //
            colRhHizmet.DataPropertyName = "HizmetAd";
            colRhHizmet.FillWeight = 170F;
            colRhHizmet.HeaderText = "Hizmet";
            colRhHizmet.Name = "colRhHizmet";
            colRhHizmet.ReadOnly = true;
            //
            // colRhAdet
            //
            colRhAdet.DataPropertyName = "Adet";
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colRhAdet.DefaultCellStyle = dataGridViewCellStyle5;
            colRhAdet.FillWeight = 50F;
            colRhAdet.HeaderText = "Adet";
            colRhAdet.Name = "colRhAdet";
            colRhAdet.ReadOnly = true;
            //
            // colRhBirimFiyat
            //
            colRhBirimFiyat.DataPropertyName = "BirimFiyat";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle6.Format = "N2";
            colRhBirimFiyat.DefaultCellStyle = dataGridViewCellStyle6;
            colRhBirimFiyat.FillWeight = 90F;
            colRhBirimFiyat.HeaderText = "Birim Fiyat (TL)";
            colRhBirimFiyat.Name = "colRhBirimFiyat";
            colRhBirimFiyat.ReadOnly = true;
            //
            // colRhTutar
            //
            colRhTutar.DataPropertyName = "Tutar";
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle7.Format = "N2";
            colRhTutar.DefaultCellStyle = dataGridViewCellStyle7;
            colRhTutar.FillWeight = 80F;
            colRhTutar.HeaderText = "Tutar (TL)";
            colRhTutar.Name = "colRhTutar";
            colRhTutar.ReadOnly = true;
            //
            // btnHizmetEkle
            //
            btnHizmetEkle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnHizmetEkle.FlatAppearance.BorderSize = 0;
            btnHizmetEkle.FlatStyle = FlatStyle.Flat;
            btnHizmetEkle.IconChar = FontAwesome.Sharp.IconChar.Plus;
            btnHizmetEkle.IconColor = Color.White;
            btnHizmetEkle.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnHizmetEkle.IconSize = 16;
            btnHizmetEkle.Location = new Point(492, 40);
            btnHizmetEkle.Name = "btnHizmetEkle";
            btnHizmetEkle.Size = new Size(86, 34);
            btnHizmetEkle.TabIndex = 2;
            btnHizmetEkle.Text = " Ekle";
            btnHizmetEkle.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnHizmetEkle.UseVisualStyleBackColor = false;
            btnHizmetEkle.Click += btnHizmetEkle_Click;
            //
            // nudAdet
            //
            nudAdet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            nudAdet.Location = new Point(424, 42);
            nudAdet.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            nudAdet.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudAdet.Name = "nudAdet";
            nudAdet.Size = new Size(60, 30);
            nudAdet.TabIndex = 1;
            nudAdet.TextAlign = HorizontalAlignment.Center;
            nudAdet.Value = new decimal(new int[] { 1, 0, 0, 0 });
            nudAdet.Enter += HizmetGirisi_Enter;
            nudAdet.Leave += HizmetGirisi_Leave;
            //
            // lblAdet
            //
            lblAdet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblAdet.AutoSize = true;
            lblAdet.Location = new Point(374, 46);
            lblAdet.Name = "lblAdet";
            lblAdet.Size = new Size(48, 23);
            lblAdet.TabIndex = 6;
            lblAdet.Text = "Adet:";
            //
            // cmbHizmet
            //
            cmbHizmet.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbHizmet.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHizmet.DropDownWidth = 380;
            cmbHizmet.FormattingEnabled = true;
            cmbHizmet.Location = new Point(68, 42);
            cmbHizmet.Name = "cmbHizmet";
            cmbHizmet.Size = new Size(298, 31);
            cmbHizmet.TabIndex = 0;
            cmbHizmet.Enter += HizmetGirisi_Enter;
            cmbHizmet.Leave += HizmetGirisi_Leave;
            //
            // lblHizmet
            //
            lblHizmet.AutoSize = true;
            lblHizmet.Location = new Point(0, 46);
            lblHizmet.Name = "lblHizmet";
            lblHizmet.Size = new Size(65, 23);
            lblHizmet.TabIndex = 5;
            lblHizmet.Text = "Hizmet:";
            //
            // lblHizmetBaslik
            //
            lblHizmetBaslik.AutoSize = true;
            lblHizmetBaslik.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblHizmetBaslik.Location = new Point(0, 10);
            lblHizmetBaslik.Name = "lblHizmetBaslik";
            lblHizmetBaslik.Size = new Size(199, 25);
            lblHizmetBaslik.TabIndex = 7;
            lblHizmetBaslik.Text = "Randevunun Hizmetleri";
            //
            // pnlArama
            //
            pnlArama.Controls.Add(txtAra);
            pnlArama.Controls.Add(lblAra);
            pnlArama.Dock = DockStyle.Top;
            pnlArama.Location = new Point(16, 0);
            pnlArama.Name = "pnlArama";
            pnlArama.Size = new Size(578, 56);
            pnlArama.TabIndex = 0;
            //
            // txtAra
            //
            txtAra.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAra.Location = new Point(130, 8);
            txtAra.Name = "txtAra";
            txtAra.PlaceholderText = "Hasta veya doktor adı yazın...";
            txtAra.Size = new Size(448, 30);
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
            // RandevuForm
            //
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(946, 600);
            Controls.Add(pnlListe);
            Controls.Add(pnlGiris);
            Font = new Font("Segoe UI", 10F);
            Name = "RandevuForm";
            Padding = new Padding(16);
            Text = "Randevu İşlemleri";
            Load += RandevuForm_Load;
            pnlGiris.ResumeLayout(false);
            pnlGiris.PerformLayout();
            pnlListe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRandevular).EndInit();
            pnlHizmetler.ResumeLayout(false);
            pnlHizmetler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRandevuHizmetleri).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudAdet).EndInit();
            pnlArama.ResumeLayout(false);
            pnlArama.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlGiris;
        private Label lblGirisBaslik;
        private Label lblHasta;
        private ComboBox cmbHasta;
        private Label lblHastaNotlari;
        private TextBox txtHastaNotlari;
        private Label lblBrans;
        private ComboBox cmbBrans;
        private Label lblDoktor;
        private ComboBox cmbDoktor;
        private Label lblTarih;
        private DateTimePicker dtpTarih;
        private DateTimePicker dtpSaat;
        private Label lblDurum;
        private ComboBox cmbDurum;
        private Label lblAciklama;
        private TextBox txtAciklama;
        private FontAwesome.Sharp.IconButton btnKaydet;
        private FontAwesome.Sharp.IconButton btnGuncelle;
        private FontAwesome.Sharp.IconButton btnSil;
        private FontAwesome.Sharp.IconButton btnTemizle;
        private Panel pnlListe;
        private Panel pnlArama;
        private Label lblAra;
        private TextBox txtAra;
        private DataGridView dgvRandevular;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colRandevuTarihi;
        private DataGridViewTextBoxColumn colHastaAdSoyad;
        private DataGridViewTextBoxColumn colDoktorAdSoyad;
        private DataGridViewTextBoxColumn colDurum;
        private DataGridViewTextBoxColumn colToplamTutar;
        private DataGridViewTextBoxColumn colAciklama;
        private Panel pnlHizmetler;
        private Label lblHizmetBaslik;
        private Label lblHizmet;
        private ComboBox cmbHizmet;
        private Label lblAdet;
        private NumericUpDown nudAdet;
        private FontAwesome.Sharp.IconButton btnHizmetEkle;
        private DataGridView dgvRandevuHizmetleri;
        private DataGridViewTextBoxColumn colRhId;
        private DataGridViewTextBoxColumn colRhHizmet;
        private DataGridViewTextBoxColumn colRhAdet;
        private DataGridViewTextBoxColumn colRhBirimFiyat;
        private DataGridViewTextBoxColumn colRhTutar;
        private FontAwesome.Sharp.IconButton btnHizmetCikar;
        private Label lblToplamTutar;
    }
}
