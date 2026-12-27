namespace DisKlinigi.Forms
{
    partial class DoktorForm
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
            pnlGiris = new Panel();
            btnTemizle = new FontAwesome.Sharp.IconButton();
            btnSil = new FontAwesome.Sharp.IconButton();
            btnGuncelle = new FontAwesome.Sharp.IconButton();
            btnKaydet = new FontAwesome.Sharp.IconButton();
            txtTelefon = new TextBox();
            lblTelefon = new Label();
            cmbBrans = new ComboBox();
            lblBrans = new Label();
            txtSoyad = new TextBox();
            lblSoyad = new Label();
            txtAd = new TextBox();
            lblAd = new Label();
            lblGirisBaslik = new Label();
            pnlListe = new Panel();
            dgvDoktorlar = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colAd = new DataGridViewTextBoxColumn();
            colSoyad = new DataGridViewTextBoxColumn();
            colBransAd = new DataGridViewTextBoxColumn();
            colTelefon = new DataGridViewTextBoxColumn();
            pnlArama = new Panel();
            txtAra = new TextBox();
            lblAra = new Label();
            pnlGiris.SuspendLayout();
            pnlListe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDoktorlar).BeginInit();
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
            pnlGiris.Controls.Add(txtTelefon);
            pnlGiris.Controls.Add(lblTelefon);
            pnlGiris.Controls.Add(cmbBrans);
            pnlGiris.Controls.Add(lblBrans);
            pnlGiris.Controls.Add(txtSoyad);
            pnlGiris.Controls.Add(lblSoyad);
            pnlGiris.Controls.Add(txtAd);
            pnlGiris.Controls.Add(lblAd);
            pnlGiris.Controls.Add(lblGirisBaslik);
            pnlGiris.Dock = DockStyle.Left;
            pnlGiris.Location = new Point(16, 16);
            pnlGiris.Name = "pnlGiris";
            pnlGiris.Size = new Size(300, 528);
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
            btnTemizle.Location = new Point(154, 366);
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
            btnSil.Location = new Point(16, 366);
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
            btnGuncelle.Location = new Point(154, 318);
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
            btnKaydet.Location = new Point(16, 318);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(130, 40);
            btnKaydet.TabIndex = 4;
            btnKaydet.Text = " Kaydet";
            btnKaydet.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;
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
            lblTelefon.TabIndex = 11;
            lblTelefon.Text = "Telefon";
            //
            // cmbBrans
            //
            cmbBrans.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBrans.DropDownWidth = 300;
            cmbBrans.FormattingEnabled = true;
            cmbBrans.Location = new Point(16, 202);
            cmbBrans.Name = "cmbBrans";
            cmbBrans.Size = new Size(268, 31);
            cmbBrans.TabIndex = 2;
            //
            // lblBrans
            //
            lblBrans.AutoSize = true;
            lblBrans.Location = new Point(16, 178);
            lblBrans.Name = "lblBrans";
            lblBrans.Size = new Size(54, 23);
            lblBrans.TabIndex = 10;
            lblBrans.Text = "Branş";
            //
            // txtSoyad
            //
            txtSoyad.Location = new Point(16, 142);
            txtSoyad.MaxLength = 50;
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(268, 30);
            txtSoyad.TabIndex = 1;
            //
            // lblSoyad
            //
            lblSoyad.AutoSize = true;
            lblSoyad.Location = new Point(16, 118);
            lblSoyad.Name = "lblSoyad";
            lblSoyad.Size = new Size(56, 23);
            lblSoyad.TabIndex = 9;
            lblSoyad.Text = "Soyad";
            //
            // txtAd
            //
            txtAd.Location = new Point(16, 82);
            txtAd.MaxLength = 50;
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(268, 30);
            txtAd.TabIndex = 0;
            //
            // lblAd
            //
            lblAd.AutoSize = true;
            lblAd.Location = new Point(16, 58);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(31, 23);
            lblAd.TabIndex = 8;
            lblAd.Text = "Ad";
            //
            // lblGirisBaslik
            //
            lblGirisBaslik.AutoSize = true;
            lblGirisBaslik.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblGirisBaslik.Location = new Point(14, 14);
            lblGirisBaslik.Name = "lblGirisBaslik";
            lblGirisBaslik.Size = new Size(176, 30);
            lblGirisBaslik.TabIndex = 12;
            lblGirisBaslik.Text = "Doktor Bilgileri";
            //
            // pnlListe
            //
            pnlListe.Controls.Add(dgvDoktorlar);
            pnlListe.Controls.Add(pnlArama);
            pnlListe.Dock = DockStyle.Fill;
            pnlListe.Location = new Point(316, 16);
            pnlListe.Name = "pnlListe";
            pnlListe.Padding = new Padding(16, 0, 0, 0);
            pnlListe.Size = new Size(614, 528);
            pnlListe.TabIndex = 1;
            //
            // dgvDoktorlar
            //
            dgvDoktorlar.AllowUserToAddRows = false;
            dgvDoktorlar.AllowUserToDeleteRows = false;
            dgvDoktorlar.AllowUserToResizeRows = false;
            dgvDoktorlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.Padding = new Padding(6, 0, 0, 0);
            dgvDoktorlar.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvDoktorlar.ColumnHeadersHeight = 40;
            dgvDoktorlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDoktorlar.Columns.AddRange(new DataGridViewColumn[] { colId, colAd, colSoyad, colBransAd, colTelefon });
            dgvDoktorlar.Dock = DockStyle.Fill;
            dgvDoktorlar.Location = new Point(16, 56);
            dgvDoktorlar.MultiSelect = false;
            dgvDoktorlar.Name = "dgvDoktorlar";
            dgvDoktorlar.ReadOnly = true;
            dgvDoktorlar.RowHeadersVisible = false;
            dgvDoktorlar.RowTemplate.Height = 34;
            dgvDoktorlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDoktorlar.Size = new Size(598, 472);
            dgvDoktorlar.TabIndex = 1;
            dgvDoktorlar.CellClick += dgvDoktorlar_CellClick;
            dgvDoktorlar.DataBindingComplete += dgvDoktorlar_DataBindingComplete;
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
            // colBransAd
            //
            colBransAd.DataPropertyName = "BransAd";
            colBransAd.FillWeight = 140F;
            colBransAd.HeaderText = "Branş";
            colBransAd.Name = "colBransAd";
            colBransAd.ReadOnly = true;
            //
            // colTelefon
            //
            colTelefon.DataPropertyName = "Telefon";
            colTelefon.HeaderText = "Telefon";
            colTelefon.Name = "colTelefon";
            colTelefon.ReadOnly = true;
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
            txtAra.PlaceholderText = "Doktor adı veya soyadı yazın...";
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
            // DoktorForm
            //
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(946, 560);
            Controls.Add(pnlListe);
            Controls.Add(pnlGiris);
            Font = new Font("Segoe UI", 10F);
            Name = "DoktorForm";
            Padding = new Padding(16);
            Text = "Doktor İşlemleri";
            Load += DoktorForm_Load;
            pnlGiris.ResumeLayout(false);
            pnlGiris.PerformLayout();
            pnlListe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDoktorlar).EndInit();
            pnlArama.ResumeLayout(false);
            pnlArama.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlGiris;
        private Label lblGirisBaslik;
        private Label lblAd;
        private TextBox txtAd;
        private Label lblSoyad;
        private TextBox txtSoyad;
        private Label lblBrans;
        private ComboBox cmbBrans;
        private Label lblTelefon;
        private TextBox txtTelefon;
        private FontAwesome.Sharp.IconButton btnKaydet;
        private FontAwesome.Sharp.IconButton btnGuncelle;
        private FontAwesome.Sharp.IconButton btnSil;
        private FontAwesome.Sharp.IconButton btnTemizle;
        private Panel pnlListe;
        private Panel pnlArama;
        private Label lblAra;
        private TextBox txtAra;
        private DataGridView dgvDoktorlar;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colAd;
        private DataGridViewTextBoxColumn colSoyad;
        private DataGridViewTextBoxColumn colBransAd;
        private DataGridViewTextBoxColumn colTelefon;
    }
}
