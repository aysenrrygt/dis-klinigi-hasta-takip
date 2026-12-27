namespace DisKlinigi.Forms
{
    partial class HizmetForm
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
            chkAktif = new CheckBox();
            txtFiyat = new TextBox();
            lblFiyat = new Label();
            cmbKategori = new ComboBox();
            lblKategori = new Label();
            txtAd = new TextBox();
            lblAd = new Label();
            lblGirisBaslik = new Label();
            pnlListe = new Panel();
            dgvHizmetler = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colAd = new DataGridViewTextBoxColumn();
            colKategori = new DataGridViewTextBoxColumn();
            colFiyat = new DataGridViewTextBoxColumn();
            colAktif = new DataGridViewCheckBoxColumn();
            pnlArama = new Panel();
            cmbKategoriSuz = new ComboBox();
            lblKategoriSuz = new Label();
            txtAra = new TextBox();
            lblAra = new Label();
            pnlGiris.SuspendLayout();
            pnlListe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHizmetler).BeginInit();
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
            pnlGiris.Controls.Add(chkAktif);
            pnlGiris.Controls.Add(txtFiyat);
            pnlGiris.Controls.Add(lblFiyat);
            pnlGiris.Controls.Add(cmbKategori);
            pnlGiris.Controls.Add(lblKategori);
            pnlGiris.Controls.Add(txtAd);
            pnlGiris.Controls.Add(lblAd);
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
            btnTemizle.Location = new Point(154, 338);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(130, 40);
            btnTemizle.TabIndex = 7;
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
            btnSil.Location = new Point(16, 338);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(130, 40);
            btnSil.TabIndex = 6;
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
            btnGuncelle.Location = new Point(154, 290);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(130, 40);
            btnGuncelle.TabIndex = 5;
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
            btnKaydet.Location = new Point(16, 290);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(130, 40);
            btnKaydet.TabIndex = 4;
            btnKaydet.Text = " Kaydet";
            btnKaydet.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;
            //
            // chkAktif
            //
            chkAktif.AutoSize = true;
            chkAktif.Checked = true;
            chkAktif.CheckState = CheckState.Checked;
            chkAktif.Location = new Point(16, 244);
            chkAktif.Name = "chkAktif";
            chkAktif.Size = new Size(246, 27);
            chkAktif.TabIndex = 3;
            chkAktif.Text = "Aktif (randevuya eklenebilir)";
            chkAktif.UseVisualStyleBackColor = true;
            //
            // txtFiyat
            //
            txtFiyat.Location = new Point(16, 202);
            txtFiyat.Name = "txtFiyat";
            txtFiyat.Size = new Size(268, 30);
            txtFiyat.TabIndex = 2;
            txtFiyat.TextAlign = HorizontalAlignment.Right;
            //
            // lblFiyat
            //
            lblFiyat.AutoSize = true;
            lblFiyat.Location = new Point(16, 178);
            lblFiyat.Name = "lblFiyat";
            lblFiyat.Size = new Size(181, 23);
            lblFiyat.TabIndex = 10;
            lblFiyat.Text = "Fiyat (TL, KDV dahil)";
            //
            // cmbKategori
            //
            cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Location = new Point(16, 142);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(268, 31);
            cmbKategori.TabIndex = 1;
            //
            // lblKategori
            //
            lblKategori.AutoSize = true;
            lblKategori.Location = new Point(16, 118);
            lblKategori.Name = "lblKategori";
            lblKategori.Size = new Size(74, 23);
            lblKategori.TabIndex = 9;
            lblKategori.Text = "Kategori";
            //
            // txtAd
            //
            txtAd.Location = new Point(16, 82);
            txtAd.MaxLength = 100;
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(268, 30);
            txtAd.TabIndex = 0;
            //
            // lblAd
            //
            lblAd.AutoSize = true;
            lblAd.Location = new Point(16, 58);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(94, 23);
            lblAd.TabIndex = 8;
            lblAd.Text = "Hizmet Adı";
            //
            // lblGirisBaslik
            //
            lblGirisBaslik.AutoSize = true;
            lblGirisBaslik.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblGirisBaslik.Location = new Point(14, 14);
            lblGirisBaslik.Name = "lblGirisBaslik";
            lblGirisBaslik.Size = new Size(184, 30);
            lblGirisBaslik.TabIndex = 11;
            lblGirisBaslik.Text = "Hizmet Bilgileri";
            //
            // pnlListe
            //
            pnlListe.Controls.Add(dgvHizmetler);
            pnlListe.Controls.Add(pnlArama);
            pnlListe.Dock = DockStyle.Fill;
            pnlListe.Location = new Point(316, 16);
            pnlListe.Name = "pnlListe";
            pnlListe.Padding = new Padding(16, 0, 0, 0);
            pnlListe.Size = new Size(614, 568);
            pnlListe.TabIndex = 1;
            //
            // dgvHizmetler
            //
            dgvHizmetler.AllowUserToAddRows = false;
            dgvHizmetler.AllowUserToDeleteRows = false;
            dgvHizmetler.AllowUserToResizeRows = false;
            dgvHizmetler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.Padding = new Padding(6, 0, 0, 0);
            dgvHizmetler.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvHizmetler.ColumnHeadersHeight = 40;
            dgvHizmetler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvHizmetler.Columns.AddRange(new DataGridViewColumn[] { colId, colAd, colKategori, colFiyat, colAktif });
            dgvHizmetler.Dock = DockStyle.Fill;
            dgvHizmetler.Location = new Point(16, 56);
            dgvHizmetler.MultiSelect = false;
            dgvHizmetler.Name = "dgvHizmetler";
            dgvHizmetler.ReadOnly = true;
            dgvHizmetler.RowHeadersVisible = false;
            dgvHizmetler.RowTemplate.Height = 34;
            dgvHizmetler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHizmetler.Size = new Size(598, 512);
            dgvHizmetler.TabIndex = 1;
            dgvHizmetler.CellClick += dgvHizmetler_CellClick;
            dgvHizmetler.DataBindingComplete += dgvHizmetler_DataBindingComplete;
            //
            // colId
            //
            colId.DataPropertyName = "Id";
            colId.HeaderText = "Id";
            colId.Name = "colId";
            colId.ReadOnly = true;
            colId.Visible = false;
            //
            // colAd
            //
            colAd.DataPropertyName = "Ad";
            colAd.FillWeight = 160F;
            colAd.HeaderText = "Hizmet";
            colAd.Name = "colAd";
            colAd.ReadOnly = true;
            //
            // colKategori
            //
            colKategori.DataPropertyName = "Kategori";
            colKategori.HeaderText = "Kategori";
            colKategori.Name = "colKategori";
            colKategori.ReadOnly = true;
            //
            // colFiyat
            //
            colFiyat.DataPropertyName = "Fiyat";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.Format = "N2";
            colFiyat.DefaultCellStyle = dataGridViewCellStyle2;
            colFiyat.HeaderText = "Fiyat (TL)";
            colFiyat.Name = "colFiyat";
            colFiyat.ReadOnly = true;
            //
            // colAktif
            //
            colAktif.DataPropertyName = "Aktif";
            colAktif.FillWeight = 50F;
            colAktif.HeaderText = "Aktif";
            colAktif.Name = "colAktif";
            colAktif.ReadOnly = true;
            //
            // pnlArama
            //
            pnlArama.Controls.Add(cmbKategoriSuz);
            pnlArama.Controls.Add(lblKategoriSuz);
            pnlArama.Controls.Add(txtAra);
            pnlArama.Controls.Add(lblAra);
            pnlArama.Dock = DockStyle.Top;
            pnlArama.Location = new Point(16, 0);
            pnlArama.Name = "pnlArama";
            pnlArama.Size = new Size(598, 56);
            pnlArama.TabIndex = 0;
            //
            // cmbKategoriSuz
            //
            cmbKategoriSuz.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbKategoriSuz.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategoriSuz.FormattingEnabled = true;
            cmbKategoriSuz.Location = new Point(428, 8);
            cmbKategoriSuz.Name = "cmbKategoriSuz";
            cmbKategoriSuz.Size = new Size(170, 31);
            cmbKategoriSuz.TabIndex = 1;
            cmbKategoriSuz.SelectedIndexChanged += cmbKategoriSuz_SelectedIndexChanged;
            //
            // lblKategoriSuz
            //
            lblKategoriSuz.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblKategoriSuz.AutoSize = true;
            lblKategoriSuz.Location = new Point(342, 11);
            lblKategoriSuz.Name = "lblKategoriSuz";
            lblKategoriSuz.Size = new Size(79, 23);
            lblKategoriSuz.TabIndex = 3;
            lblKategoriSuz.Text = "Kategori:";
            //
            // txtAra
            //
            txtAra.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAra.Location = new Point(130, 8);
            txtAra.Name = "txtAra";
            txtAra.PlaceholderText = "Hizmet adı yazın...";
            txtAra.Size = new Size(198, 30);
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
            lblAra.TabIndex = 2;
            lblAra.Text = "Ada göre ara:";
            //
            // HizmetForm
            //
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(946, 600);
            Controls.Add(pnlListe);
            Controls.Add(pnlGiris);
            Font = new Font("Segoe UI", 10F);
            Name = "HizmetForm";
            Padding = new Padding(16);
            Text = "Hizmetler / Fiyat Listesi";
            Load += HizmetForm_Load;
            pnlGiris.ResumeLayout(false);
            pnlGiris.PerformLayout();
            pnlListe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHizmetler).EndInit();
            pnlArama.ResumeLayout(false);
            pnlArama.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlGiris;
        private Label lblGirisBaslik;
        private Label lblAd;
        private TextBox txtAd;
        private Label lblKategori;
        private ComboBox cmbKategori;
        private Label lblFiyat;
        private TextBox txtFiyat;
        private CheckBox chkAktif;
        private FontAwesome.Sharp.IconButton btnKaydet;
        private FontAwesome.Sharp.IconButton btnGuncelle;
        private FontAwesome.Sharp.IconButton btnSil;
        private FontAwesome.Sharp.IconButton btnTemizle;
        private Panel pnlListe;
        private Panel pnlArama;
        private Label lblAra;
        private TextBox txtAra;
        private Label lblKategoriSuz;
        private ComboBox cmbKategoriSuz;
        private DataGridView dgvHizmetler;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colAd;
        private DataGridViewTextBoxColumn colKategori;
        private DataGridViewTextBoxColumn colFiyat;
        private DataGridViewCheckBoxColumn colAktif;
    }
}
