namespace TrenUcreti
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
            this.groupBoxYon = new System.Windows.Forms.GroupBox();
            this.comboBoxInis = new System.Windows.Forms.ComboBox();
            this.comboBoxBinis = new System.Windows.Forms.ComboBox();
            this.labelInis = new System.Windows.Forms.Label();
            this.labelBinis = new System.Windows.Forms.Label();
            this.radioButtonHalkaliGebze = new System.Windows.Forms.RadioButton();
            this.radioButtonGebzeHalkali = new System.Windows.Forms.RadioButton();
            this.groupBoxYolcu = new System.Windows.Forms.GroupBox();
            this.labelIndirimNotu = new System.Windows.Forms.Label();
            this.textBoxOgrenciSayisi = new System.Windows.Forms.TextBox();
            this.labelOgrenciSayisi = new System.Windows.Forms.Label();
            this.textBoxYolcuSayisi = new System.Windows.Forms.TextBox();
            this.labelYolcuSayisi = new System.Windows.Forms.Label();
            this.groupBoxTutar = new System.Windows.Forms.GroupBox();
            this.labelToplamUcret = new System.Windows.Forms.Label();
            this.labelDurakSayisi = new System.Windows.Forms.Label();
            this.labelDurakBaslik = new System.Windows.Forms.Label();
            this.labelUcretBaslik = new System.Windows.Forms.Label();
            this.buttonKapat = new System.Windows.Forms.Button();
            this.buttonHesapla = new System.Windows.Forms.Button();
            this.groupBoxYon.SuspendLayout();
            this.groupBoxYolcu.SuspendLayout();
            this.groupBoxTutar.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxYon
            // 
            this.groupBoxYon.Controls.Add(this.comboBoxInis);
            this.groupBoxYon.Controls.Add(this.comboBoxBinis);
            this.groupBoxYon.Controls.Add(this.labelInis);
            this.groupBoxYon.Controls.Add(this.labelBinis);
            this.groupBoxYon.Controls.Add(this.radioButtonHalkaliGebze);
            this.groupBoxYon.Controls.Add(this.radioButtonGebzeHalkali);
            this.groupBoxYon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBoxYon.Location = new System.Drawing.Point(11, 10);
            this.groupBoxYon.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBoxYon.Name = "groupBoxYon";
            this.groupBoxYon.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBoxYon.Size = new System.Drawing.Size(399, 130);
            this.groupBoxYon.TabIndex = 0;
            this.groupBoxYon.TabStop = false;
            this.groupBoxYon.Text = "Yön Seçme";
            // 
            // comboBoxInis
            // 
            this.comboBoxInis.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxInis.FormattingEnabled = true;
            this.comboBoxInis.Location = new System.Drawing.Point(124, 92);
            this.comboBoxInis.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.comboBoxInis.Name = "comboBoxInis";
            this.comboBoxInis.Size = new System.Drawing.Size(207, 24);
            this.comboBoxInis.TabIndex = 4;
            // 
            // comboBoxBinis
            // 
            this.comboBoxBinis.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxBinis.FormattingEnabled = true;
            this.comboBoxBinis.Location = new System.Drawing.Point(124, 63);
            this.comboBoxBinis.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.comboBoxBinis.Name = "comboBoxBinis";
            this.comboBoxBinis.Size = new System.Drawing.Size(207, 24);
            this.comboBoxBinis.TabIndex = 2;
            // 
            // labelInis
            // 
            this.labelInis.AutoSize = true;
            this.labelInis.Location = new System.Drawing.Point(24, 100);
            this.labelInis.Name = "labelInis";
            this.labelInis.Size = new System.Drawing.Size(79, 16);
            this.labelInis.TabIndex = 2;
            this.labelInis.Text = "İniş Durağı : ";
            // 
            // labelBinis
            // 
            this.labelBinis.AutoSize = true;
            this.labelBinis.Location = new System.Drawing.Point(24, 66);
            this.labelBinis.Name = "labelBinis";
            this.labelBinis.Size = new System.Drawing.Size(88, 16);
            this.labelBinis.TabIndex = 2;
            this.labelBinis.Text = "Biniş Durağı : ";
            // 
            // radioButtonHalkaliGebze
            // 
            this.radioButtonHalkaliGebze.AutoSize = true;
            this.radioButtonHalkaliGebze.Location = new System.Drawing.Point(226, 26);
            this.radioButtonHalkaliGebze.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.radioButtonHalkaliGebze.Name = "radioButtonHalkaliGebze";
            this.radioButtonHalkaliGebze.Size = new System.Drawing.Size(135, 20);
            this.radioButtonHalkaliGebze.TabIndex = 1;
            this.radioButtonHalkaliGebze.TabStop = true;
            this.radioButtonHalkaliGebze.Text = "Halkalı ---> Gebze";
            this.radioButtonHalkaliGebze.UseVisualStyleBackColor = true;
            this.radioButtonHalkaliGebze.CheckedChanged += new System.EventHandler(this.radioButtonHalkaliGebze_CheckedChanged);
            // 
            // radioButtonGebzeHalkali
            // 
            this.radioButtonGebzeHalkali.AutoSize = true;
            this.radioButtonGebzeHalkali.Location = new System.Drawing.Point(28, 26);
            this.radioButtonGebzeHalkali.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.radioButtonGebzeHalkali.Name = "radioButtonGebzeHalkali";
            this.radioButtonGebzeHalkali.Size = new System.Drawing.Size(135, 20);
            this.radioButtonGebzeHalkali.TabIndex = 0;
            this.radioButtonGebzeHalkali.TabStop = true;
            this.radioButtonGebzeHalkali.Text = "Gebze ---> Halkalı";
            this.radioButtonGebzeHalkali.UseVisualStyleBackColor = true;
            this.radioButtonGebzeHalkali.CheckedChanged += new System.EventHandler(this.radioButtonGebzeHalkali_CheckedChanged);
            // 
            // groupBoxYolcu
            // 
            this.groupBoxYolcu.Controls.Add(this.labelIndirimNotu);
            this.groupBoxYolcu.Controls.Add(this.textBoxOgrenciSayisi);
            this.groupBoxYolcu.Controls.Add(this.labelOgrenciSayisi);
            this.groupBoxYolcu.Controls.Add(this.textBoxYolcuSayisi);
            this.groupBoxYolcu.Controls.Add(this.labelYolcuSayisi);
            this.groupBoxYolcu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBoxYolcu.Location = new System.Drawing.Point(11, 145);
            this.groupBoxYolcu.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBoxYolcu.Name = "groupBoxYolcu";
            this.groupBoxYolcu.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBoxYolcu.Size = new System.Drawing.Size(399, 90);
            this.groupBoxYolcu.TabIndex = 0;
            this.groupBoxYolcu.TabStop = false;
            this.groupBoxYolcu.Text = "Yolcu ";
            // 
            // labelIndirimNotu
            // 
            this.labelIndirimNotu.AutoSize = true;
            this.labelIndirimNotu.Location = new System.Drawing.Point(216, 56);
            this.labelIndirimNotu.Name = "labelIndirimNotu";
            this.labelIndirimNotu.Size = new System.Drawing.Size(131, 16);
            this.labelIndirimNotu.TabIndex = 8;
            this.labelIndirimNotu.Text = "Öğrenci %52 İndirimli";
            // 
            // textBoxOgrenciSayisi
            // 
            this.textBoxOgrenciSayisi.Location = new System.Drawing.Point(121, 50);
            this.textBoxOgrenciSayisi.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxOgrenciSayisi.Name = "textBoxOgrenciSayisi";
            this.textBoxOgrenciSayisi.Size = new System.Drawing.Size(89, 22);
            this.textBoxOgrenciSayisi.TabIndex = 7;
            this.textBoxOgrenciSayisi.Text = "0";
            // 
            // labelOgrenciSayisi
            // 
            this.labelOgrenciSayisi.AutoSize = true;
            this.labelOgrenciSayisi.Location = new System.Drawing.Point(13, 53);
            this.labelOgrenciSayisi.Name = "labelOgrenciSayisi";
            this.labelOgrenciSayisi.Size = new System.Drawing.Size(106, 16);
            this.labelOgrenciSayisi.TabIndex = 2;
            this.labelOgrenciSayisi.Text = "Öğrenci Sayısı  : ";
            // 
            // textBoxYolcuSayisi
            // 
            this.textBoxYolcuSayisi.Location = new System.Drawing.Point(121, 25);
            this.textBoxYolcuSayisi.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxYolcuSayisi.Name = "textBoxYolcuSayisi";
            this.textBoxYolcuSayisi.Size = new System.Drawing.Size(89, 22);
            this.textBoxYolcuSayisi.TabIndex = 5;
            this.textBoxYolcuSayisi.Text = "0";
            // 
            // labelYolcuSayisi
            // 
            this.labelYolcuSayisi.AutoSize = true;
            this.labelYolcuSayisi.Location = new System.Drawing.Point(13, 27);
            this.labelYolcuSayisi.Name = "labelYolcuSayisi";
            this.labelYolcuSayisi.Size = new System.Drawing.Size(93, 16);
            this.labelYolcuSayisi.TabIndex = 2;
            this.labelYolcuSayisi.Text = "Yolcu Sayısı  : ";
            // 
            // groupBoxTutar
            // 
            this.groupBoxTutar.Controls.Add(this.labelToplamUcret);
            this.groupBoxTutar.Controls.Add(this.labelDurakSayisi);
            this.groupBoxTutar.Controls.Add(this.labelDurakBaslik);
            this.groupBoxTutar.Controls.Add(this.labelUcretBaslik);
            this.groupBoxTutar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBoxTutar.Location = new System.Drawing.Point(11, 240);
            this.groupBoxTutar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBoxTutar.Name = "groupBoxTutar";
            this.groupBoxTutar.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBoxTutar.Size = new System.Drawing.Size(399, 109);
            this.groupBoxTutar.TabIndex = 0;
            this.groupBoxTutar.TabStop = false;
            this.groupBoxTutar.Text = "Ödenecek Tutar";
            // 
            // labelToplamUcret
            // 
            this.labelToplamUcret.AutoSize = true;
            this.labelToplamUcret.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelToplamUcret.ForeColor = System.Drawing.Color.DarkRed;
            this.labelToplamUcret.Location = new System.Drawing.Point(198, 32);
            this.labelToplamUcret.Name = "labelToplamUcret";
            this.labelToplamUcret.Size = new System.Drawing.Size(30, 25);
            this.labelToplamUcret.TabIndex = 2;
            this.labelToplamUcret.Text = "0 ";
            // 
            // labelDurakSayisi
            // 
            this.labelDurakSayisi.AutoSize = true;
            this.labelDurakSayisi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelDurakSayisi.Location = new System.Drawing.Point(198, 70);
            this.labelDurakSayisi.Name = "labelDurakSayisi";
            this.labelDurakSayisi.Size = new System.Drawing.Size(36, 25);
            this.labelDurakSayisi.TabIndex = 2;
            this.labelDurakSayisi.Text = "12";
            // 
            // labelDurakBaslik
            // 
            this.labelDurakBaslik.AutoSize = true;
            this.labelDurakBaslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelDurakBaslik.Location = new System.Drawing.Point(29, 70);
            this.labelDurakBaslik.Name = "labelDurakBaslik";
            this.labelDurakBaslik.Size = new System.Drawing.Size(147, 25);
            this.labelDurakBaslik.TabIndex = 2;
            this.labelDurakBaslik.Text = "Durak Sayısı :";
            // 
            // labelUcretBaslik
            // 
            this.labelUcretBaslik.AutoSize = true;
            this.labelUcretBaslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelUcretBaslik.Location = new System.Drawing.Point(16, 32);
            this.labelUcretBaslik.Name = "labelUcretBaslik";
            this.labelUcretBaslik.Size = new System.Drawing.Size(166, 25);
            this.labelUcretBaslik.TabIndex = 2;
            this.labelUcretBaslik.Text = "Toplam Ücret  : ";
            // 
            // buttonKapat
            // 
            this.buttonKapat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonKapat.Location = new System.Drawing.Point(305, 353);
            this.buttonKapat.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.buttonKapat.Name = "buttonKapat";
            this.buttonKapat.Size = new System.Drawing.Size(103, 31);
            this.buttonKapat.TabIndex = 9;
            this.buttonKapat.Text = "Kapat";
            this.buttonKapat.UseVisualStyleBackColor = true;
            this.buttonKapat.Click += new System.EventHandler(this.buttonKapat_Click);
            // 
            // buttonHesapla
            // 
            this.buttonHesapla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonHesapla.Location = new System.Drawing.Point(169, 353);
            this.buttonHesapla.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.buttonHesapla.Name = "buttonHesapla";
            this.buttonHesapla.Size = new System.Drawing.Size(109, 31);
            this.buttonHesapla.TabIndex = 8;
            this.buttonHesapla.Text = "Hesapla";
            this.buttonHesapla.UseVisualStyleBackColor = true;
            this.buttonHesapla.Click += new System.EventHandler(this.buttonHesapla_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, 395);
            this.Controls.Add(this.buttonHesapla);
            this.Controls.Add(this.buttonKapat);
            this.Controls.Add(this.groupBoxTutar);
            this.Controls.Add(this.groupBoxYolcu);
            this.Controls.Add(this.groupBoxYon);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form1";
            this.Text = "Marmaray Bilet Ücreti ";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBoxYon.ResumeLayout(false);
            this.groupBoxYon.PerformLayout();
            this.groupBoxYolcu.ResumeLayout(false);
            this.groupBoxYolcu.PerformLayout();
            this.groupBoxTutar.ResumeLayout(false);
            this.groupBoxTutar.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxYon;
        private System.Windows.Forms.ComboBox comboBoxInis;
        private System.Windows.Forms.ComboBox comboBoxBinis;
        private System.Windows.Forms.Label labelInis;
        private System.Windows.Forms.Label labelBinis;
        private System.Windows.Forms.RadioButton radioButtonHalkaliGebze;
        private System.Windows.Forms.RadioButton radioButtonGebzeHalkali;
        private System.Windows.Forms.GroupBox groupBoxYolcu;
        private System.Windows.Forms.TextBox textBoxOgrenciSayisi;
        private System.Windows.Forms.Label labelOgrenciSayisi;
        private System.Windows.Forms.TextBox textBoxYolcuSayisi;
        private System.Windows.Forms.Label labelYolcuSayisi;
        private System.Windows.Forms.GroupBox groupBoxTutar;
        private System.Windows.Forms.Label labelToplamUcret;
        private System.Windows.Forms.Label labelUcretBaslik;
        private System.Windows.Forms.Button buttonKapat;
        private System.Windows.Forms.Button buttonHesapla;
        private System.Windows.Forms.Label labelIndirimNotu;
        private System.Windows.Forms.Label labelDurakSayisi;
        private System.Windows.Forms.Label labelDurakBaslik;
    }
}

