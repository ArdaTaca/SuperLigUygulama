namespace SuperLigUygulama
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.dgvTakimlar = new System.Windows.Forms.DataGridView();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnEkle = new System.Windows.Forms.Button();
            this.txtTakimAd = new System.Windows.Forms.TextBox();
            this.lblTakimAd = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dgvFikstur = new System.Windows.Forms.DataGridView();
            this.cmbHafta = new System.Windows.Forms.ComboBox();
            this.lblHafta = new System.Windows.Forms.Label();
            this.btnFiksturOlustur = new System.Windows.Forms.Button();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.btnSkorKaydet = new System.Windows.Forms.Button();
            this.nudDepGol = new System.Windows.Forms.NumericUpDown();
            this.lblDeplasman = new System.Windows.Forms.Label();
            this.nudEvGol = new System.Windows.Forms.NumericUpDown();
            this.lblEvSahibi = new System.Windows.Forms.Label();
            this.lblSeciliMac = new System.Windows.Forms.Label();
            this.dgvOynanmamis = new System.Windows.Forms.DataGridView();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.dgvPuan = new System.Windows.Forms.DataGridView();
            this.btnYenile = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTakimlar)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFikstur)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDepGol)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEvGol)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOynanmamis)).BeginInit();
            this.tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPuan)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1315, 596);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.dgvTakimlar);
            this.tabPage1.Controls.Add(this.btnSil);
            this.tabPage1.Controls.Add(this.btnEkle);
            this.tabPage1.Controls.Add(this.txtTakimAd);
            this.tabPage1.Controls.Add(this.lblTakimAd);
            this.tabPage1.Location = new System.Drawing.Point(4, 34);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1307, 558);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Takımlar";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // dgvTakimlar
            // 
            this.dgvTakimlar.AllowUserToAddRows = false;
            this.dgvTakimlar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTakimlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTakimlar.Location = new System.Drawing.Point(20, 75);
            this.dgvTakimlar.MultiSelect = false;
            this.dgvTakimlar.Name = "dgvTakimlar";
            this.dgvTakimlar.ReadOnly = true;
            this.dgvTakimlar.RowHeadersWidth = 51;
            this.dgvTakimlar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTakimlar.Size = new System.Drawing.Size(620, 460);
            this.dgvTakimlar.TabIndex = 4;
            // 
            // btnSil
            // 
            this.btnSil.Location = new System.Drawing.Point(530, 20);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(110, 38);
            this.btnSil.TabIndex = 3;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = true;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnEkle
            // 
            this.btnEkle.Location = new System.Drawing.Point(410, 20);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(110, 38);
            this.btnEkle.TabIndex = 2;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.UseVisualStyleBackColor = true;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // txtTakimAd
            // 
            this.txtTakimAd.Location = new System.Drawing.Point(140, 24);
            this.txtTakimAd.Name = "txtTakimAd";
            this.txtTakimAd.Size = new System.Drawing.Size(250, 30);
            this.txtTakimAd.TabIndex = 1;
            // 
            // lblTakimAd
            // 
            this.lblTakimAd.AutoSize = true;
            this.lblTakimAd.Location = new System.Drawing.Point(20, 27);
            this.lblTakimAd.Name = "lblTakimAd";
            this.lblTakimAd.Size = new System.Drawing.Size(103, 25);
            this.lblTakimAd.TabIndex = 0;
            this.lblTakimAd.Text = "Takım adı:";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.dgvFikstur);
            this.tabPage2.Controls.Add(this.cmbHafta);
            this.tabPage2.Controls.Add(this.lblHafta);
            this.tabPage2.Controls.Add(this.btnFiksturOlustur);
            this.tabPage2.Location = new System.Drawing.Point(4, 34);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1307, 558);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Fikstür";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvFikstur
            // 
            this.dgvFikstur.AllowUserToAddRows = false;
            this.dgvFikstur.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFikstur.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFikstur.Location = new System.Drawing.Point(20, 75);
            this.dgvFikstur.MultiSelect = false;
            this.dgvFikstur.Name = "dgvFikstur";
            this.dgvFikstur.ReadOnly = true;
            this.dgvFikstur.RowHeadersWidth = 51;
            this.dgvFikstur.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFikstur.Size = new System.Drawing.Size(1000, 460);
            this.dgvFikstur.TabIndex = 3;
            // 
            // cmbHafta
            // 
            this.cmbHafta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHafta.FormattingEnabled = true;
            this.cmbHafta.Location = new System.Drawing.Point(325, 23);
            this.cmbHafta.Name = "cmbHafta";
            this.cmbHafta.Size = new System.Drawing.Size(120, 33);
            this.cmbHafta.TabIndex = 2;
            // 
            // lblHafta
            // 
            this.lblHafta.AutoSize = true;
            this.lblHafta.Location = new System.Drawing.Point(250, 27);
            this.lblHafta.Name = "lblHafta";
            this.lblHafta.Size = new System.Drawing.Size(64, 25);
            this.lblHafta.TabIndex = 1;
            this.lblHafta.Text = "Hafta:";
            // 
            // btnFiksturOlustur
            // 
            this.btnFiksturOlustur.Location = new System.Drawing.Point(20, 20);
            this.btnFiksturOlustur.Name = "btnFiksturOlustur";
            this.btnFiksturOlustur.Size = new System.Drawing.Size(200, 38);
            this.btnFiksturOlustur.TabIndex = 0;
            this.btnFiksturOlustur.Text = "Fikstür oluştur";
            this.btnFiksturOlustur.UseVisualStyleBackColor = true;
            this.btnFiksturOlustur.Click += new System.EventHandler(this.btnFiksturOlustur_Click);
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.btnSkorKaydet);
            this.tabPage3.Controls.Add(this.nudDepGol);
            this.tabPage3.Controls.Add(this.lblDeplasman);
            this.tabPage3.Controls.Add(this.nudEvGol);
            this.tabPage3.Controls.Add(this.lblEvSahibi);
            this.tabPage3.Controls.Add(this.lblSeciliMac);
            this.tabPage3.Controls.Add(this.dgvOynanmamis);
            this.tabPage3.Location = new System.Drawing.Point(4, 34);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(1307, 558);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Skor gir";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // btnSkorKaydet
            // 
            this.btnSkorKaydet.Location = new System.Drawing.Point(750, 185);
            this.btnSkorKaydet.Name = "btnSkorKaydet";
            this.btnSkorKaydet.Size = new System.Drawing.Size(200, 38);
            this.btnSkorKaydet.TabIndex = 6;
            this.btnSkorKaydet.Text = "Skoru kaydet";
            this.btnSkorKaydet.UseVisualStyleBackColor = true;
            // 
            // nudDepGol
            // 
            this.nudDepGol.Location = new System.Drawing.Point(980, 130);
            this.nudDepGol.Name = "nudDepGol";
            this.nudDepGol.Size = new System.Drawing.Size(80, 30);
            this.nudDepGol.TabIndex = 5;
            // 
            // lblDeplasman
            // 
            this.lblDeplasman.AutoSize = true;
            this.lblDeplasman.Location = new System.Drawing.Point(750, 132);
            this.lblDeplasman.Name = "lblDeplasman";
            this.lblDeplasman.Size = new System.Drawing.Size(111, 25);
            this.lblDeplasman.TabIndex = 4;
            this.lblDeplasman.Text = "Deplasman";
            // 
            // nudEvGol
            // 
            this.nudEvGol.Location = new System.Drawing.Point(980, 80);
            this.nudEvGol.Name = "nudEvGol";
            this.nudEvGol.Size = new System.Drawing.Size(80, 30);
            this.nudEvGol.TabIndex = 3;
            // 
            // lblEvSahibi
            // 
            this.lblEvSahibi.AutoSize = true;
            this.lblEvSahibi.Location = new System.Drawing.Point(750, 82);
            this.lblEvSahibi.Name = "lblEvSahibi";
            this.lblEvSahibi.Size = new System.Drawing.Size(91, 25);
            this.lblEvSahibi.TabIndex = 2;
            this.lblEvSahibi.Text = "Ev sahibi";
            // 
            // lblSeciliMac
            // 
            this.lblSeciliMac.AutoSize = true;
            this.lblSeciliMac.Location = new System.Drawing.Point(750, 25);
            this.lblSeciliMac.Name = "lblSeciliMac";
            this.lblSeciliMac.Size = new System.Drawing.Size(205, 25);
            this.lblSeciliMac.TabIndex = 1;
            this.lblSeciliMac.Text = "Listeden bir maç seçin";
            // 
            // dgvOynanmamis
            // 
            this.dgvOynanmamis.AllowUserToAddRows = false;
            this.dgvOynanmamis.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOynanmamis.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOynanmamis.Location = new System.Drawing.Point(20, 20);
            this.dgvOynanmamis.MultiSelect = false;
            this.dgvOynanmamis.Name = "dgvOynanmamis";
            this.dgvOynanmamis.ReadOnly = true;
            this.dgvOynanmamis.RowHeadersWidth = 51;
            this.dgvOynanmamis.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOynanmamis.Size = new System.Drawing.Size(700, 515);
            this.dgvOynanmamis.TabIndex = 0;
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.dgvPuan);
            this.tabPage4.Controls.Add(this.btnYenile);
            this.tabPage4.Location = new System.Drawing.Point(4, 34);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage4.Size = new System.Drawing.Size(1307, 558);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "Puan tablosu";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // dgvPuan
            // 
            this.dgvPuan.AllowUserToAddRows = false;
            this.dgvPuan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPuan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPuan.Location = new System.Drawing.Point(20, 75);
            this.dgvPuan.MultiSelect = false;
            this.dgvPuan.Name = "dgvPuan";
            this.dgvPuan.ReadOnly = true;
            this.dgvPuan.RowHeadersWidth = 51;
            this.dgvPuan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPuan.Size = new System.Drawing.Size(1000, 460);
            this.dgvPuan.TabIndex = 1;
            // 
            // btnYenile
            // 
            this.btnYenile.Location = new System.Drawing.Point(20, 20);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(120, 38);
            this.btnYenile.TabIndex = 0;
            this.btnYenile.Text = "Yenile";
            this.btnYenile.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1315, 596);
            this.Controls.Add(this.tabControl1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Turnuva Yönetimi";
            this.Load += new System.EventHandler(this.Form1_Load_1);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTakimlar)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFikstur)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDepGol)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEvGol)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOynanmamis)).EndInit();
            this.tabPage4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPuan)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.Label lblTakimAd;
        private System.Windows.Forms.TextBox txtTakimAd;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.DataGridView dgvTakimlar;
        private System.Windows.Forms.Button btnFiksturOlustur;
        private System.Windows.Forms.Label lblHafta;
        private System.Windows.Forms.ComboBox cmbHafta;
        private System.Windows.Forms.DataGridView dgvFikstur;
        private System.Windows.Forms.DataGridView dgvOynanmamis;
        private System.Windows.Forms.Label lblSeciliMac;
        private System.Windows.Forms.Label lblEvSahibi;
        private System.Windows.Forms.NumericUpDown nudEvGol;
        private System.Windows.Forms.Label lblDeplasman;
        private System.Windows.Forms.NumericUpDown nudDepGol;
        private System.Windows.Forms.Button btnSkorKaydet;
        private System.Windows.Forms.Button btnYenile;
        private System.Windows.Forms.DataGridView dgvPuan;
    }
}
