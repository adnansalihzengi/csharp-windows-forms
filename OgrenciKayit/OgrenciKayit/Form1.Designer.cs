namespace OgrenciKayit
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
            this.groupBoxOgrenci = new System.Windows.Forms.GroupBox();
            this.comboBoxSinif = new System.Windows.Forms.ComboBox();
            this.textBoxNo = new System.Windows.Forms.TextBox();
            this.labelGirisNo = new System.Windows.Forms.Label();
            this.buttonGuncelle = new System.Windows.Forms.Button();
            this.buttonAra = new System.Windows.Forms.Button();
            this.buttonSil = new System.Windows.Forms.Button();
            this.buttonIptal = new System.Windows.Forms.Button();
            this.buttonEkle = new System.Windows.Forms.Button();
            this.textBoxSoyad = new System.Windows.Forms.TextBox();
            this.textBoxAd = new System.Windows.Forms.TextBox();
            this.labelGirisSinif = new System.Windows.Forms.Label();
            this.labelGirisSoyad = new System.Windows.Forms.Label();
            this.labelGirisAd = new System.Windows.Forms.Label();
            this.labelSayiBaslik = new System.Windows.Forms.Label();
            this.labelOgrenciSayisi = new System.Windows.Forms.Label();
            this.buttonListeyiGizle = new System.Windows.Forms.Button();
            this.groupBoxListe = new System.Windows.Forms.GroupBox();
            this.listViewOgrenciler = new System.Windows.Forms.ListView();
            this.columnHeaderNo = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderAd = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderSoyad = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderSinif = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.labelSoyadBaslik = new System.Windows.Forms.Label();
            this.labelNoBaslik = new System.Windows.Forms.Label();
            this.labelKayitNoBaslik = new System.Windows.Forms.Label();
            this.labelSoyad = new System.Windows.Forms.Label();
            this.labelNo = new System.Windows.Forms.Label();
            this.labelKayitNo = new System.Windows.Forms.Label();
            this.labelAdBaslik = new System.Windows.Forms.Label();
            this.labelAd = new System.Windows.Forms.Label();
            this.buttonIlkKayit = new System.Windows.Forms.Button();
            this.labelSinifBaslik = new System.Windows.Forms.Label();
            this.buttonOncekiKayit = new System.Windows.Forms.Button();
            this.labelSinif = new System.Windows.Forms.Label();
            this.buttonSonrakiKayit = new System.Windows.Forms.Button();
            this.buttonSonKayit = new System.Windows.Forms.Button();
            this.groupBoxBilgiler = new System.Windows.Forms.GroupBox();
            this.groupBoxOgrenci.SuspendLayout();
            this.groupBoxListe.SuspendLayout();
            this.groupBoxBilgiler.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxOgrenci
            // 
            this.groupBoxOgrenci.Controls.Add(this.comboBoxSinif);
            this.groupBoxOgrenci.Controls.Add(this.textBoxNo);
            this.groupBoxOgrenci.Controls.Add(this.labelGirisNo);
            this.groupBoxOgrenci.Controls.Add(this.buttonGuncelle);
            this.groupBoxOgrenci.Controls.Add(this.buttonAra);
            this.groupBoxOgrenci.Controls.Add(this.buttonSil);
            this.groupBoxOgrenci.Controls.Add(this.buttonIptal);
            this.groupBoxOgrenci.Controls.Add(this.buttonEkle);
            this.groupBoxOgrenci.Controls.Add(this.textBoxSoyad);
            this.groupBoxOgrenci.Controls.Add(this.textBoxAd);
            this.groupBoxOgrenci.Controls.Add(this.labelGirisSinif);
            this.groupBoxOgrenci.Controls.Add(this.labelGirisSoyad);
            this.groupBoxOgrenci.Controls.Add(this.labelGirisAd);
            this.groupBoxOgrenci.Location = new System.Drawing.Point(13, 13);
            this.groupBoxOgrenci.Name = "groupBoxOgrenci";
            this.groupBoxOgrenci.Size = new System.Drawing.Size(466, 141);
            this.groupBoxOgrenci.TabIndex = 0;
            this.groupBoxOgrenci.TabStop = false;
            this.groupBoxOgrenci.Text = "Öğrenci Bilgileri";
            // 
            // comboBoxSinif
            // 
            this.comboBoxSinif.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxSinif.FormattingEnabled = true;
            this.comboBoxSinif.Items.AddRange(new object[] {
            "9",
            "10",
            "11",
            "12"});
            this.comboBoxSinif.Location = new System.Drawing.Point(79, 103);
            this.comboBoxSinif.Name = "comboBoxSinif";
            this.comboBoxSinif.Size = new System.Drawing.Size(74, 24);
            this.comboBoxSinif.TabIndex = 3;
            // 
            // textBoxNo
            // 
            this.textBoxNo.Location = new System.Drawing.Point(79, 24);
            this.textBoxNo.Name = "textBoxNo";
            this.textBoxNo.Size = new System.Drawing.Size(74, 22);
            this.textBoxNo.TabIndex = 1;
            // 
            // labelGirisNo
            // 
            this.labelGirisNo.AutoSize = true;
            this.labelGirisNo.Location = new System.Drawing.Point(6, 26);
            this.labelGirisNo.Name = "labelGirisNo";
            this.labelGirisNo.Size = new System.Drawing.Size(31, 16);
            this.labelGirisNo.TabIndex = 0;
            this.labelGirisNo.Text = "No :";
            // 
            // buttonGuncelle
            // 
            this.buttonGuncelle.Enabled = false;
            this.buttonGuncelle.Location = new System.Drawing.Point(264, 76);
            this.buttonGuncelle.Name = "buttonGuncelle";
            this.buttonGuncelle.Size = new System.Drawing.Size(106, 54);
            this.buttonGuncelle.TabIndex = 2;
            this.buttonGuncelle.Text = "GÜNCELLE";
            this.buttonGuncelle.UseVisualStyleBackColor = true;
            this.buttonGuncelle.Click += new System.EventHandler(this.buttonGuncelle_Click);
            // 
            // buttonAra
            // 
            this.buttonAra.Location = new System.Drawing.Point(330, 11);
            this.buttonAra.Name = "buttonAra";
            this.buttonAra.Size = new System.Drawing.Size(60, 59);
            this.buttonAra.TabIndex = 2;
            this.buttonAra.Text = "ARA";
            this.buttonAra.UseVisualStyleBackColor = true;
            this.buttonAra.Click += new System.EventHandler(this.buttonAra_Click);
            // 
            // buttonSil
            // 
            this.buttonSil.Location = new System.Drawing.Point(396, 11);
            this.buttonSil.Name = "buttonSil";
            this.buttonSil.Size = new System.Drawing.Size(60, 59);
            this.buttonSil.TabIndex = 2;
            this.buttonSil.Text = "SİL";
            this.buttonSil.UseVisualStyleBackColor = true;
            this.buttonSil.Click += new System.EventHandler(this.buttonSil_Click);
            // 
            // buttonIptal
            // 
            this.buttonIptal.Enabled = false;
            this.buttonIptal.Location = new System.Drawing.Point(376, 76);
            this.buttonIptal.Name = "buttonIptal";
            this.buttonIptal.Size = new System.Drawing.Size(80, 54);
            this.buttonIptal.TabIndex = 2;
            this.buttonIptal.Text = "İPTAL";
            this.buttonIptal.UseVisualStyleBackColor = true;
            this.buttonIptal.Click += new System.EventHandler(this.buttonIptal_Click);
            // 
            // buttonEkle
            // 
            this.buttonEkle.Location = new System.Drawing.Point(264, 11);
            this.buttonEkle.Name = "buttonEkle";
            this.buttonEkle.Size = new System.Drawing.Size(60, 59);
            this.buttonEkle.TabIndex = 2;
            this.buttonEkle.Text = "EKLE";
            this.buttonEkle.UseVisualStyleBackColor = true;
            this.buttonEkle.Click += new System.EventHandler(this.buttonEkle_Click);
            // 
            // textBoxSoyad
            // 
            this.textBoxSoyad.Location = new System.Drawing.Point(79, 77);
            this.textBoxSoyad.Name = "textBoxSoyad";
            this.textBoxSoyad.Size = new System.Drawing.Size(179, 22);
            this.textBoxSoyad.TabIndex = 1;
            // 
            // textBoxAd
            // 
            this.textBoxAd.Location = new System.Drawing.Point(79, 50);
            this.textBoxAd.Name = "textBoxAd";
            this.textBoxAd.Size = new System.Drawing.Size(179, 22);
            this.textBoxAd.TabIndex = 1;
            // 
            // labelGirisSinif
            // 
            this.labelGirisSinif.AutoSize = true;
            this.labelGirisSinif.Location = new System.Drawing.Point(6, 107);
            this.labelGirisSinif.Name = "labelGirisSinif";
            this.labelGirisSinif.Size = new System.Drawing.Size(38, 16);
            this.labelGirisSinif.TabIndex = 0;
            this.labelGirisSinif.Text = "Sınıf :";
            // 
            // labelGirisSoyad
            // 
            this.labelGirisSoyad.AutoSize = true;
            this.labelGirisSoyad.Location = new System.Drawing.Point(6, 80);
            this.labelGirisSoyad.Name = "labelGirisSoyad";
            this.labelGirisSoyad.Size = new System.Drawing.Size(53, 16);
            this.labelGirisSoyad.TabIndex = 0;
            this.labelGirisSoyad.Text = "Soyad :";
            // 
            // labelGirisAd
            // 
            this.labelGirisAd.AutoSize = true;
            this.labelGirisAd.Location = new System.Drawing.Point(6, 55);
            this.labelGirisAd.Name = "labelGirisAd";
            this.labelGirisAd.Size = new System.Drawing.Size(30, 16);
            this.labelGirisAd.TabIndex = 0;
            this.labelGirisAd.Text = "Ad :";
            // 
            // labelSayiBaslik
            // 
            this.labelSayiBaslik.AutoSize = true;
            this.labelSayiBaslik.Location = new System.Drawing.Point(19, 439);
            this.labelSayiBaslik.Name = "labelSayiBaslik";
            this.labelSayiBaslik.Size = new System.Drawing.Size(138, 16);
            this.labelSayiBaslik.TabIndex = 2;
            this.labelSayiBaslik.Text = "Kayıtlı Öğrenci Sayısı :";
            // 
            // labelOgrenciSayisi
            // 
            this.labelOgrenciSayisi.AutoSize = true;
            this.labelOgrenciSayisi.Location = new System.Drawing.Point(190, 439);
            this.labelOgrenciSayisi.Name = "labelOgrenciSayisi";
            this.labelOgrenciSayisi.Size = new System.Drawing.Size(0, 16);
            this.labelOgrenciSayisi.TabIndex = 2;
            // 
            // buttonListeyiGizle
            // 
            this.buttonListeyiGizle.Location = new System.Drawing.Point(406, 426);
            this.buttonListeyiGizle.Name = "buttonListeyiGizle";
            this.buttonListeyiGizle.Size = new System.Drawing.Size(63, 43);
            this.buttonListeyiGizle.TabIndex = 3;
            this.buttonListeyiGizle.Text = "<<<<";
            this.buttonListeyiGizle.UseVisualStyleBackColor = true;
            this.buttonListeyiGizle.Click += new System.EventHandler(this.buttonListeyiGizle_Click);
            // 
            // groupBoxListe
            // 
            this.groupBoxListe.Controls.Add(this.listViewOgrenciler);
            this.groupBoxListe.Location = new System.Drawing.Point(522, 13);
            this.groupBoxListe.Name = "groupBoxListe";
            this.groupBoxListe.Size = new System.Drawing.Size(689, 456);
            this.groupBoxListe.TabIndex = 4;
            this.groupBoxListe.TabStop = false;
            this.groupBoxListe.Text = "Öğrenci Listesi";
            // 
            // listViewOgrenciler
            // 
            this.listViewOgrenciler.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeaderNo,
            this.columnHeaderAd,
            this.columnHeaderSoyad,
            this.columnHeaderSinif});
            this.listViewOgrenciler.FullRowSelect = true;
            this.listViewOgrenciler.GridLines = true;
            this.listViewOgrenciler.HideSelection = false;
            this.listViewOgrenciler.Location = new System.Drawing.Point(18, 33);
            this.listViewOgrenciler.MultiSelect = false;
            this.listViewOgrenciler.Name = "listViewOgrenciler";
            this.listViewOgrenciler.Size = new System.Drawing.Size(657, 417);
            this.listViewOgrenciler.TabIndex = 0;
            this.listViewOgrenciler.UseCompatibleStateImageBehavior = false;
            this.listViewOgrenciler.View = System.Windows.Forms.View.Details;
            this.listViewOgrenciler.SelectedIndexChanged += new System.EventHandler(this.listViewOgrenciler_SelectedIndexChanged);
            // 
            // columnHeaderNo
            // 
            this.columnHeaderNo.Text = "No";
            this.columnHeaderNo.Width = 80;
            // 
            // columnHeaderAd
            // 
            this.columnHeaderAd.Text = "Ad";
            this.columnHeaderAd.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeaderAd.Width = 150;
            // 
            // columnHeaderSoyad
            // 
            this.columnHeaderSoyad.Text = "Soyad";
            this.columnHeaderSoyad.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeaderSoyad.Width = 150;
            // 
            // columnHeaderSinif
            // 
            this.columnHeaderSinif.Text = "Sınıf";
            this.columnHeaderSinif.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeaderSinif.Width = 100;
            // 
            // labelSoyadBaslik
            // 
            this.labelSoyadBaslik.AutoSize = true;
            this.labelSoyadBaslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelSoyadBaslik.ForeColor = System.Drawing.Color.DarkRed;
            this.labelSoyadBaslik.Location = new System.Drawing.Point(6, 134);
            this.labelSoyadBaslik.Name = "labelSoyadBaslik";
            this.labelSoyadBaslik.Size = new System.Drawing.Size(87, 25);
            this.labelSoyadBaslik.TabIndex = 0;
            this.labelSoyadBaslik.Text = "Soyad :";
            // 
            // labelNoBaslik
            // 
            this.labelNoBaslik.AutoSize = true;
            this.labelNoBaslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelNoBaslik.ForeColor = System.Drawing.Color.DarkRed;
            this.labelNoBaslik.Location = new System.Drawing.Point(6, 75);
            this.labelNoBaslik.Name = "labelNoBaslik";
            this.labelNoBaslik.Size = new System.Drawing.Size(52, 25);
            this.labelNoBaslik.TabIndex = 0;
            this.labelNoBaslik.Text = "No :";
            // 
            // labelKayitNoBaslik
            // 
            this.labelKayitNoBaslik.AutoSize = true;
            this.labelKayitNoBaslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelKayitNoBaslik.ForeColor = System.Drawing.Color.DarkRed;
            this.labelKayitNoBaslik.Location = new System.Drawing.Point(6, 41);
            this.labelKayitNoBaslik.Name = "labelKayitNoBaslik";
            this.labelKayitNoBaslik.Size = new System.Drawing.Size(107, 25);
            this.labelKayitNoBaslik.TabIndex = 0;
            this.labelKayitNoBaslik.Text = "Kayıt No :";
            // 
            // labelSoyad
            // 
            this.labelSoyad.AutoSize = true;
            this.labelSoyad.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelSoyad.Location = new System.Drawing.Point(144, 135);
            this.labelSoyad.Name = "labelSoyad";
            this.labelSoyad.Size = new System.Drawing.Size(0, 25);
            this.labelSoyad.TabIndex = 0;
            // 
            // labelNo
            // 
            this.labelNo.AutoSize = true;
            this.labelNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelNo.Location = new System.Drawing.Point(144, 73);
            this.labelNo.Name = "labelNo";
            this.labelNo.Size = new System.Drawing.Size(0, 25);
            this.labelNo.TabIndex = 0;
            // 
            // labelKayitNo
            // 
            this.labelKayitNo.AutoSize = true;
            this.labelKayitNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelKayitNo.Location = new System.Drawing.Point(144, 41);
            this.labelKayitNo.Name = "labelKayitNo";
            this.labelKayitNo.Size = new System.Drawing.Size(0, 25);
            this.labelKayitNo.TabIndex = 0;
            // 
            // labelAdBaslik
            // 
            this.labelAdBaslik.AutoSize = true;
            this.labelAdBaslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelAdBaslik.ForeColor = System.Drawing.Color.DarkRed;
            this.labelAdBaslik.Location = new System.Drawing.Point(6, 104);
            this.labelAdBaslik.Name = "labelAdBaslik";
            this.labelAdBaslik.Size = new System.Drawing.Size(52, 25);
            this.labelAdBaslik.TabIndex = 0;
            this.labelAdBaslik.Text = "Ad :";
            // 
            // labelAd
            // 
            this.labelAd.AutoSize = true;
            this.labelAd.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelAd.Location = new System.Drawing.Point(144, 105);
            this.labelAd.Name = "labelAd";
            this.labelAd.Size = new System.Drawing.Size(0, 25);
            this.labelAd.TabIndex = 0;
            // 
            // buttonIlkKayit
            // 
            this.buttonIlkKayit.Enabled = false;
            this.buttonIlkKayit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.buttonIlkKayit.Location = new System.Drawing.Point(11, 201);
            this.buttonIlkKayit.Name = "buttonIlkKayit";
            this.buttonIlkKayit.Size = new System.Drawing.Size(90, 52);
            this.buttonIlkKayit.TabIndex = 2;
            this.buttonIlkKayit.Text = "İLK KAYIT";
            this.buttonIlkKayit.UseVisualStyleBackColor = true;
            this.buttonIlkKayit.Click += new System.EventHandler(this.buttonIlkKayit_Click);
            // 
            // labelSinifBaslik
            // 
            this.labelSinifBaslik.AutoSize = true;
            this.labelSinifBaslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelSinifBaslik.ForeColor = System.Drawing.Color.DarkRed;
            this.labelSinifBaslik.Location = new System.Drawing.Point(6, 165);
            this.labelSinifBaslik.Name = "labelSinifBaslik";
            this.labelSinifBaslik.Size = new System.Drawing.Size(68, 25);
            this.labelSinifBaslik.TabIndex = 0;
            this.labelSinifBaslik.Text = "Sınıf :";
            // 
            // buttonOncekiKayit
            // 
            this.buttonOncekiKayit.Enabled = false;
            this.buttonOncekiKayit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.buttonOncekiKayit.Location = new System.Drawing.Point(118, 201);
            this.buttonOncekiKayit.Name = "buttonOncekiKayit";
            this.buttonOncekiKayit.Size = new System.Drawing.Size(100, 52);
            this.buttonOncekiKayit.TabIndex = 2;
            this.buttonOncekiKayit.Text = "ÖNCEKİ KAYIT";
            this.buttonOncekiKayit.UseVisualStyleBackColor = true;
            this.buttonOncekiKayit.Click += new System.EventHandler(this.buttonOncekiKayit_Click);
            // 
            // labelSinif
            // 
            this.labelSinif.AutoSize = true;
            this.labelSinif.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelSinif.Location = new System.Drawing.Point(144, 166);
            this.labelSinif.Name = "labelSinif";
            this.labelSinif.Size = new System.Drawing.Size(0, 25);
            this.labelSinif.TabIndex = 0;
            // 
            // buttonSonrakiKayit
            // 
            this.buttonSonrakiKayit.Enabled = false;
            this.buttonSonrakiKayit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.buttonSonrakiKayit.Location = new System.Drawing.Point(224, 201);
            this.buttonSonrakiKayit.Name = "buttonSonrakiKayit";
            this.buttonSonrakiKayit.Size = new System.Drawing.Size(100, 52);
            this.buttonSonrakiKayit.TabIndex = 2;
            this.buttonSonrakiKayit.Text = "SONRAKİ KAYIT";
            this.buttonSonrakiKayit.UseVisualStyleBackColor = true;
            this.buttonSonrakiKayit.Click += new System.EventHandler(this.buttonSonrakiKayit_Click);
            // 
            // buttonSonKayit
            // 
            this.buttonSonKayit.Enabled = false;
            this.buttonSonKayit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.buttonSonKayit.Location = new System.Drawing.Point(330, 201);
            this.buttonSonKayit.Name = "buttonSonKayit";
            this.buttonSonKayit.Size = new System.Drawing.Size(100, 52);
            this.buttonSonKayit.TabIndex = 2;
            this.buttonSonKayit.Text = "SON KAYIT";
            this.buttonSonKayit.UseVisualStyleBackColor = true;
            this.buttonSonKayit.Click += new System.EventHandler(this.buttonSonKayit_Click);
            // 
            // groupBoxBilgiler
            // 
            this.groupBoxBilgiler.Controls.Add(this.buttonSonKayit);
            this.groupBoxBilgiler.Controls.Add(this.buttonSonrakiKayit);
            this.groupBoxBilgiler.Controls.Add(this.labelSinif);
            this.groupBoxBilgiler.Controls.Add(this.buttonOncekiKayit);
            this.groupBoxBilgiler.Controls.Add(this.labelSinifBaslik);
            this.groupBoxBilgiler.Controls.Add(this.buttonIlkKayit);
            this.groupBoxBilgiler.Controls.Add(this.labelAd);
            this.groupBoxBilgiler.Controls.Add(this.labelAdBaslik);
            this.groupBoxBilgiler.Controls.Add(this.labelKayitNo);
            this.groupBoxBilgiler.Controls.Add(this.labelNo);
            this.groupBoxBilgiler.Controls.Add(this.labelSoyad);
            this.groupBoxBilgiler.Controls.Add(this.labelKayitNoBaslik);
            this.groupBoxBilgiler.Controls.Add(this.labelNoBaslik);
            this.groupBoxBilgiler.Controls.Add(this.labelSoyadBaslik);
            this.groupBoxBilgiler.Location = new System.Drawing.Point(13, 161);
            this.groupBoxBilgiler.Name = "groupBoxBilgiler";
            this.groupBoxBilgiler.Size = new System.Drawing.Size(466, 259);
            this.groupBoxBilgiler.TabIndex = 1;
            this.groupBoxBilgiler.TabStop = false;
            this.groupBoxBilgiler.Text = "Bilgileri Göster";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1223, 477);
            this.Controls.Add(this.groupBoxListe);
            this.Controls.Add(this.buttonListeyiGizle);
            this.Controls.Add(this.labelOgrenciSayisi);
            this.Controls.Add(this.labelSayiBaslik);
            this.Controls.Add(this.groupBoxBilgiler);
            this.Controls.Add(this.groupBoxOgrenci);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "Form1";
            this.Text = "Öğrenci Kaydet";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBoxOgrenci.ResumeLayout(false);
            this.groupBoxOgrenci.PerformLayout();
            this.groupBoxListe.ResumeLayout(false);
            this.groupBoxBilgiler.ResumeLayout(false);
            this.groupBoxBilgiler.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxOgrenci;
        private System.Windows.Forms.ComboBox comboBoxSinif;
        private System.Windows.Forms.TextBox textBoxNo;
        private System.Windows.Forms.Label labelGirisNo;
        private System.Windows.Forms.Button buttonGuncelle;
        private System.Windows.Forms.Button buttonAra;
        private System.Windows.Forms.Button buttonSil;
        private System.Windows.Forms.Button buttonEkle;
        private System.Windows.Forms.TextBox textBoxSoyad;
        private System.Windows.Forms.TextBox textBoxAd;
        private System.Windows.Forms.Label labelGirisSinif;
        private System.Windows.Forms.Label labelGirisSoyad;
        private System.Windows.Forms.Label labelGirisAd;
        private System.Windows.Forms.Label labelSayiBaslik;
        private System.Windows.Forms.Label labelOgrenciSayisi;
        private System.Windows.Forms.Button buttonIptal;
        private System.Windows.Forms.Button buttonListeyiGizle;
        private System.Windows.Forms.GroupBox groupBoxListe;
        private System.Windows.Forms.ListView listViewOgrenciler;
        private System.Windows.Forms.ColumnHeader columnHeaderNo;
        private System.Windows.Forms.ColumnHeader columnHeaderAd;
        private System.Windows.Forms.ColumnHeader columnHeaderSoyad;
        private System.Windows.Forms.ColumnHeader columnHeaderSinif;
        private System.Windows.Forms.Label labelSoyadBaslik;
        private System.Windows.Forms.Label labelNoBaslik;
        private System.Windows.Forms.Label labelKayitNoBaslik;
        private System.Windows.Forms.Label labelSoyad;
        private System.Windows.Forms.Label labelNo;
        private System.Windows.Forms.Label labelKayitNo;
        private System.Windows.Forms.Label labelAdBaslik;
        private System.Windows.Forms.Label labelAd;
        private System.Windows.Forms.Button buttonIlkKayit;
        private System.Windows.Forms.Label labelSinifBaslik;
        private System.Windows.Forms.Button buttonOncekiKayit;
        private System.Windows.Forms.Label labelSinif;
        private System.Windows.Forms.Button buttonSonrakiKayit;
        private System.Windows.Forms.Button buttonSonKayit;
        private System.Windows.Forms.GroupBox groupBoxBilgiler;
    }
}

