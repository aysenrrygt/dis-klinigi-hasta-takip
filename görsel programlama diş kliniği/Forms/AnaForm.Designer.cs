namespace DisKlinigi.Forms
{
    partial class AnaForm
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
            pnlMenu = new Panel();
            btnHizmetler = new FontAwesome.Sharp.IconButton();
            btnRandevular = new FontAwesome.Sharp.IconButton();
            btnDoktorlar = new FontAwesome.Sharp.IconButton();
            btnHastalar = new FontAwesome.Sharp.IconButton();
            pnlLogo = new Panel();
            lblLogo = new Label();
            icoLogo = new FontAwesome.Sharp.IconPictureBox();
            btnCikis = new FontAwesome.Sharp.IconButton();
            pnlBaslik = new Panel();
            lblBaslik = new Label();
            pnlIcerik = new Panel();
            pnlMenu.SuspendLayout();
            pnlLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)icoLogo).BeginInit();
            pnlBaslik.SuspendLayout();
            SuspendLayout();
            //
            // pnlMenu
            //
            pnlMenu.Controls.Add(btnHizmetler);
            pnlMenu.Controls.Add(btnRandevular);
            pnlMenu.Controls.Add(btnDoktorlar);
            pnlMenu.Controls.Add(btnHastalar);
            pnlMenu.Controls.Add(pnlLogo);
            pnlMenu.Controls.Add(btnCikis);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(220, 653);
            pnlMenu.TabIndex = 0;
            //
            // btnHizmetler
            //
            btnHizmetler.Dock = DockStyle.Top;
            btnHizmetler.FlatAppearance.BorderSize = 0;
            btnHizmetler.FlatStyle = FlatStyle.Flat;
            btnHizmetler.IconChar = FontAwesome.Sharp.IconChar.Tags;
            btnHizmetler.IconColor = Color.White;
            btnHizmetler.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnHizmetler.IconSize = 24;
            btnHizmetler.ImageAlign = ContentAlignment.MiddleLeft;
            btnHizmetler.Location = new Point(0, 236);
            btnHizmetler.Name = "btnHizmetler";
            btnHizmetler.Padding = new Padding(20, 0, 0, 0);
            btnHizmetler.Size = new Size(220, 52);
            btnHizmetler.TabIndex = 3;
            btnHizmetler.Text = "  Hizmetler";
            btnHizmetler.TextAlign = ContentAlignment.MiddleLeft;
            btnHizmetler.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnHizmetler.UseVisualStyleBackColor = false;
            btnHizmetler.Click += btnHizmetler_Click;
            //
            // btnRandevular
            //
            btnRandevular.Dock = DockStyle.Top;
            btnRandevular.FlatAppearance.BorderSize = 0;
            btnRandevular.FlatStyle = FlatStyle.Flat;
            btnRandevular.IconChar = FontAwesome.Sharp.IconChar.CalendarCheck;
            btnRandevular.IconColor = Color.White;
            btnRandevular.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnRandevular.IconSize = 24;
            btnRandevular.ImageAlign = ContentAlignment.MiddleLeft;
            btnRandevular.Location = new Point(0, 184);
            btnRandevular.Name = "btnRandevular";
            btnRandevular.Padding = new Padding(20, 0, 0, 0);
            btnRandevular.Size = new Size(220, 52);
            btnRandevular.TabIndex = 2;
            btnRandevular.Text = "  Randevular";
            btnRandevular.TextAlign = ContentAlignment.MiddleLeft;
            btnRandevular.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnRandevular.UseVisualStyleBackColor = false;
            btnRandevular.Click += btnRandevular_Click;
            //
            // btnDoktorlar
            //
            btnDoktorlar.Dock = DockStyle.Top;
            btnDoktorlar.FlatAppearance.BorderSize = 0;
            btnDoktorlar.FlatStyle = FlatStyle.Flat;
            btnDoktorlar.IconChar = FontAwesome.Sharp.IconChar.UserDoctor;
            btnDoktorlar.IconColor = Color.White;
            btnDoktorlar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnDoktorlar.IconSize = 24;
            btnDoktorlar.ImageAlign = ContentAlignment.MiddleLeft;
            btnDoktorlar.Location = new Point(0, 132);
            btnDoktorlar.Name = "btnDoktorlar";
            btnDoktorlar.Padding = new Padding(20, 0, 0, 0);
            btnDoktorlar.Size = new Size(220, 52);
            btnDoktorlar.TabIndex = 1;
            btnDoktorlar.Text = "  Doktorlar";
            btnDoktorlar.TextAlign = ContentAlignment.MiddleLeft;
            btnDoktorlar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDoktorlar.UseVisualStyleBackColor = false;
            btnDoktorlar.Click += btnDoktorlar_Click;
            //
            // btnHastalar
            //
            btnHastalar.Dock = DockStyle.Top;
            btnHastalar.FlatAppearance.BorderSize = 0;
            btnHastalar.FlatStyle = FlatStyle.Flat;
            btnHastalar.IconChar = FontAwesome.Sharp.IconChar.UserInjured;
            btnHastalar.IconColor = Color.White;
            btnHastalar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnHastalar.IconSize = 24;
            btnHastalar.ImageAlign = ContentAlignment.MiddleLeft;
            btnHastalar.Location = new Point(0, 80);
            btnHastalar.Name = "btnHastalar";
            btnHastalar.Padding = new Padding(20, 0, 0, 0);
            btnHastalar.Size = new Size(220, 52);
            btnHastalar.TabIndex = 0;
            btnHastalar.Text = "  Hastalar";
            btnHastalar.TextAlign = ContentAlignment.MiddleLeft;
            btnHastalar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnHastalar.UseVisualStyleBackColor = false;
            btnHastalar.Click += btnHastalar_Click;
            //
            // pnlLogo
            //
            pnlLogo.Controls.Add(lblLogo);
            pnlLogo.Controls.Add(icoLogo);
            pnlLogo.Dock = DockStyle.Top;
            pnlLogo.Location = new Point(0, 0);
            pnlLogo.Name = "pnlLogo";
            pnlLogo.Size = new Size(220, 80);
            pnlLogo.TabIndex = 5;
            //
            // lblLogo
            //
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblLogo.Location = new Point(62, 24);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(126, 32);
            lblLogo.TabIndex = 1;
            lblLogo.Text = "Diş Kliniği";
            //
            // icoLogo
            //
            icoLogo.BackColor = Color.Transparent;
            icoLogo.IconChar = FontAwesome.Sharp.IconChar.Tooth;
            icoLogo.IconColor = Color.White;
            icoLogo.IconFont = FontAwesome.Sharp.IconFont.Auto;
            icoLogo.IconSize = 32;
            icoLogo.Location = new Point(22, 24);
            icoLogo.Name = "icoLogo";
            icoLogo.Size = new Size(32, 32);
            icoLogo.TabIndex = 0;
            icoLogo.TabStop = false;
            //
            // btnCikis
            //
            btnCikis.Dock = DockStyle.Bottom;
            btnCikis.FlatAppearance.BorderSize = 0;
            btnCikis.FlatStyle = FlatStyle.Flat;
            btnCikis.IconChar = FontAwesome.Sharp.IconChar.RightFromBracket;
            btnCikis.IconColor = Color.White;
            btnCikis.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnCikis.IconSize = 24;
            btnCikis.ImageAlign = ContentAlignment.MiddleLeft;
            btnCikis.Location = new Point(0, 601);
            btnCikis.Name = "btnCikis";
            btnCikis.Padding = new Padding(20, 0, 0, 0);
            btnCikis.Size = new Size(220, 52);
            btnCikis.TabIndex = 4;
            btnCikis.Text = "  Çıkış";
            btnCikis.TextAlign = ContentAlignment.MiddleLeft;
            btnCikis.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCikis.UseVisualStyleBackColor = false;
            btnCikis.Click += btnCikis_Click;
            //
            // pnlBaslik
            //
            pnlBaslik.Controls.Add(lblBaslik);
            pnlBaslik.Dock = DockStyle.Top;
            pnlBaslik.Location = new Point(220, 0);
            pnlBaslik.Name = "pnlBaslik";
            pnlBaslik.Size = new Size(962, 64);
            pnlBaslik.TabIndex = 1;
            //
            // lblBaslik
            //
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblBaslik.Location = new Point(24, 16);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(238, 32);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Diş Kliniği Hasta Takip";
            //
            // pnlIcerik
            //
            pnlIcerik.Dock = DockStyle.Fill;
            pnlIcerik.Location = new Point(220, 64);
            pnlIcerik.Name = "pnlIcerik";
            pnlIcerik.Size = new Size(962, 589);
            pnlIcerik.TabIndex = 2;
            //
            // AnaForm
            //
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1182, 653);
            Controls.Add(pnlIcerik);
            Controls.Add(pnlBaslik);
            Controls.Add(pnlMenu);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(1100, 700);
            Name = "AnaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Diş Kliniği Hasta Takip";
            Load += AnaForm_Load;
            pnlMenu.ResumeLayout(false);
            pnlLogo.ResumeLayout(false);
            pnlLogo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)icoLogo).EndInit();
            pnlBaslik.ResumeLayout(false);
            pnlBaslik.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMenu;
        private Panel pnlLogo;
        private Label lblLogo;
        private FontAwesome.Sharp.IconPictureBox icoLogo;
        private FontAwesome.Sharp.IconButton btnHastalar;
        private FontAwesome.Sharp.IconButton btnDoktorlar;
        private FontAwesome.Sharp.IconButton btnRandevular;
        private FontAwesome.Sharp.IconButton btnHizmetler;
        private FontAwesome.Sharp.IconButton btnCikis;
        private Panel pnlBaslik;
        private Label lblBaslik;
        private Panel pnlIcerik;
    }
}
