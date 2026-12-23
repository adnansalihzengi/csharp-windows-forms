namespace listboxOrnek06102025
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
            this.listBoxMeyve = new System.Windows.Forms.ListBox();
            this.buttonTemizle = new System.Windows.Forms.Button();
            this.buttonSil = new System.Windows.Forms.Button();
            this.buttonEkle = new System.Windows.Forms.Button();
            this.buttonKontrolEt = new System.Windows.Forms.Button();
            this.buttonElemanSayisi = new System.Windows.Forms.Button();
            this.buttonSirasiniBul = new System.Windows.Forms.Button();
            this.buttonArayaEkle = new System.Windows.Forms.Button();
            this.buttonSeciliElemaniGoster = new System.Windows.Forms.Button();
            this.buttonSeciliIndeksiGoster = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // listBoxMeyve
            // 
            this.listBoxMeyve.FormattingEnabled = true;
            this.listBoxMeyve.ItemHeight = 29;
            this.listBoxMeyve.Items.AddRange(new object[] {
            "ELMA",
            "KİRAZ",
            "ARMUT",
            "ÇİLEK",
            "MUZ",
            "KARPUZ",
            "KAVUN"});
            this.listBoxMeyve.Location = new System.Drawing.Point(37, 24);
            this.listBoxMeyve.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.listBoxMeyve.Name = "listBoxMeyve";
            this.listBoxMeyve.Size = new System.Drawing.Size(177, 468);
            this.listBoxMeyve.TabIndex = 0;
            // 
            // buttonTemizle
            // 
            this.buttonTemizle.Location = new System.Drawing.Point(249, 35);
            this.buttonTemizle.Name = "buttonTemizle";
            this.buttonTemizle.Size = new System.Drawing.Size(127, 63);
            this.buttonTemizle.TabIndex = 1;
            this.buttonTemizle.Text = "TEMİZLE";
            this.buttonTemizle.UseVisualStyleBackColor = true;
            this.buttonTemizle.Click += new System.EventHandler(this.buttonTemizle_Click);
            // 
            // buttonSil
            // 
            this.buttonSil.Location = new System.Drawing.Point(249, 104);
            this.buttonSil.Name = "buttonSil";
            this.buttonSil.Size = new System.Drawing.Size(127, 63);
            this.buttonSil.TabIndex = 2;
            this.buttonSil.Text = "SİL";
            this.buttonSil.UseVisualStyleBackColor = true;
            this.buttonSil.Click += new System.EventHandler(this.buttonSil_Click);
            // 
            // buttonEkle
            // 
            this.buttonEkle.Location = new System.Drawing.Point(382, 35);
            this.buttonEkle.Name = "buttonEkle";
            this.buttonEkle.Size = new System.Drawing.Size(127, 63);
            this.buttonEkle.TabIndex = 1;
            this.buttonEkle.Text = "EKLE";
            this.buttonEkle.UseVisualStyleBackColor = true;
            this.buttonEkle.Click += new System.EventHandler(this.buttonEkle_Click);
            // 
            // buttonKontrolEt
            // 
            this.buttonKontrolEt.Location = new System.Drawing.Point(382, 104);
            this.buttonKontrolEt.Name = "buttonKontrolEt";
            this.buttonKontrolEt.Size = new System.Drawing.Size(200, 63);
            this.buttonKontrolEt.TabIndex = 3;
            this.buttonKontrolEt.Text = "KONTROL ET";
            this.buttonKontrolEt.UseVisualStyleBackColor = true;
            this.buttonKontrolEt.Click += new System.EventHandler(this.buttonKontrolEt_Click);
            // 
            // buttonElemanSayisi
            // 
            this.buttonElemanSayisi.Location = new System.Drawing.Point(249, 173);
            this.buttonElemanSayisi.Name = "buttonElemanSayisi";
            this.buttonElemanSayisi.Size = new System.Drawing.Size(260, 63);
            this.buttonElemanSayisi.TabIndex = 4;
            this.buttonElemanSayisi.Text = "ELEMAN SAYISI";
            this.buttonElemanSayisi.UseVisualStyleBackColor = true;
            this.buttonElemanSayisi.Click += new System.EventHandler(this.buttonElemanSayisi_Click);
            // 
            // buttonSirasiniBul
            // 
            this.buttonSirasiniBul.Location = new System.Drawing.Point(249, 242);
            this.buttonSirasiniBul.Name = "buttonSirasiniBul";
            this.buttonSirasiniBul.Size = new System.Drawing.Size(333, 63);
            this.buttonSirasiniBul.TabIndex = 5;
            this.buttonSirasiniBul.Text = "ELEMAN SIRASINA BUL";
            this.buttonSirasiniBul.UseVisualStyleBackColor = true;
            this.buttonSirasiniBul.Click += new System.EventHandler(this.buttonSirasiniBul_Click);
            // 
            // buttonArayaEkle
            // 
            this.buttonArayaEkle.Location = new System.Drawing.Point(249, 311);
            this.buttonArayaEkle.Name = "buttonArayaEkle";
            this.buttonArayaEkle.Size = new System.Drawing.Size(333, 63);
            this.buttonArayaEkle.TabIndex = 6;
            this.buttonArayaEkle.Text = "ARAYA EKLE";
            this.buttonArayaEkle.UseVisualStyleBackColor = true;
            this.buttonArayaEkle.Click += new System.EventHandler(this.buttonArayaEkle_Click);
            // 
            // buttonSeciliElemaniGoster
            // 
            this.buttonSeciliElemaniGoster.Location = new System.Drawing.Point(249, 380);
            this.buttonSeciliElemaniGoster.Name = "buttonSeciliElemaniGoster";
            this.buttonSeciliElemaniGoster.Size = new System.Drawing.Size(333, 63);
            this.buttonSeciliElemaniGoster.TabIndex = 7;
            this.buttonSeciliElemaniGoster.Text = "SEÇİLİ ELEMANI GÖSTER";
            this.buttonSeciliElemaniGoster.UseVisualStyleBackColor = true;
            this.buttonSeciliElemaniGoster.Click += new System.EventHandler(this.buttonSeciliElemaniGoster_Click);
            // 
            // buttonSeciliIndeksiGoster
            // 
            this.buttonSeciliIndeksiGoster.Location = new System.Drawing.Point(249, 449);
            this.buttonSeciliIndeksiGoster.Name = "buttonSeciliIndeksiGoster";
            this.buttonSeciliIndeksiGoster.Size = new System.Drawing.Size(333, 63);
            this.buttonSeciliIndeksiGoster.TabIndex = 8;
            this.buttonSeciliIndeksiGoster.Text = "SEÇİLİ İNDEKSİ GÖSTER";
            this.buttonSeciliIndeksiGoster.UseVisualStyleBackColor = true;
            this.buttonSeciliIndeksiGoster.Click += new System.EventHandler(this.buttonSeciliIndeksiGoster_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(14F, 29F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(619, 533);
            this.Controls.Add(this.buttonSeciliIndeksiGoster);
            this.Controls.Add(this.buttonSeciliElemaniGoster);
            this.Controls.Add(this.buttonArayaEkle);
            this.Controls.Add(this.buttonSirasiniBul);
            this.Controls.Add(this.buttonElemanSayisi);
            this.Controls.Add(this.buttonKontrolEt);
            this.Controls.Add(this.buttonSil);
            this.Controls.Add(this.buttonEkle);
            this.Controls.Add(this.buttonTemizle);
            this.Controls.Add(this.listBoxMeyve);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox listBoxMeyve;
        private System.Windows.Forms.Button buttonTemizle;
        private System.Windows.Forms.Button buttonSil;
        private System.Windows.Forms.Button buttonEkle;
        private System.Windows.Forms.Button buttonKontrolEt;
        private System.Windows.Forms.Button buttonElemanSayisi;
        private System.Windows.Forms.Button buttonSirasiniBul;
        private System.Windows.Forms.Button buttonArayaEkle;
        private System.Windows.Forms.Button buttonSeciliElemaniGoster;
        private System.Windows.Forms.Button buttonSeciliIndeksiGoster;
    }
}

