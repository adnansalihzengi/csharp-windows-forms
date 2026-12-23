namespace rastgeleOgrenciAtama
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
            this.labelBaslik = new System.Windows.Forms.Label();
            this.labelSinifListesi = new System.Windows.Forms.Label();
            this.labelGrup1 = new System.Windows.Forms.Label();
            this.labelGrup2 = new System.Windows.Forms.Label();
            this.listBoxSinifListesi = new System.Windows.Forms.ListBox();
            this.listBoxGrup1 = new System.Windows.Forms.ListBox();
            this.listBoxGrup2 = new System.Windows.Forms.ListBox();
            this.buttonRastgeleAta = new System.Windows.Forms.Button();
            this.buttonRastgeleGrup2 = new System.Windows.Forms.Button();
            this.buttonRastgeleGrup1 = new System.Windows.Forms.Button();
            this.buttonGrup2yeTasi = new System.Windows.Forms.Button();
            this.buttonGrup1eTasi = new System.Windows.Forms.Button();
            this.labelGrup1SayiBaslik = new System.Windows.Forms.Label();
            this.labelGrup1Sayisi = new System.Windows.Forms.Label();
            this.labelGrup2SayiBaslik = new System.Windows.Forms.Label();
            this.labelGrup2Sayisi = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // labelBaslik
            // 
            this.labelBaslik.Location = new System.Drawing.Point(47, 9);
            this.labelBaslik.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.labelBaslik.Name = "labelBaslik";
            this.labelBaslik.Size = new System.Drawing.Size(798, 94);
            this.labelBaslik.TabIndex = 0;
            this.labelBaslik.Text = "SINIF GRUP DAĞILIMI";
            this.labelBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelSinifListesi
            // 
            this.labelSinifListesi.AutoSize = true;
            this.labelSinifListesi.Location = new System.Drawing.Point(23, 111);
            this.labelSinifListesi.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.labelSinifListesi.Name = "labelSinifListesi";
            this.labelSinifListesi.Size = new System.Drawing.Size(169, 29);
            this.labelSinifListesi.TabIndex = 1;
            this.labelSinifListesi.Text = "SINIF LİSTESİ";
            // 
            // labelGrup1
            // 
            this.labelGrup1.AutoSize = true;
            this.labelGrup1.Location = new System.Drawing.Point(256, 111);
            this.labelGrup1.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.labelGrup1.Name = "labelGrup1";
            this.labelGrup1.Size = new System.Drawing.Size(106, 29);
            this.labelGrup1.TabIndex = 2;
            this.labelGrup1.Text = "1. GRUP";
            // 
            // labelGrup2
            // 
            this.labelGrup2.AutoSize = true;
            this.labelGrup2.Location = new System.Drawing.Point(647, 111);
            this.labelGrup2.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.labelGrup2.Name = "labelGrup2";
            this.labelGrup2.Size = new System.Drawing.Size(106, 29);
            this.labelGrup2.TabIndex = 3;
            this.labelGrup2.Text = "2. GRUP";
            // 
            // listBoxSinifListesi
            // 
            this.listBoxSinifListesi.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.listBoxSinifListesi.FormattingEnabled = true;
            this.listBoxSinifListesi.ItemHeight = 20;
            this.listBoxSinifListesi.Items.AddRange(new object[] {
            "Öğrenci 1",
            "Öğrenci 2",
            "Öğrenci 3",
            "Öğrenci 4",
            "Öğrenci 5",
            "Öğrenci 6",
            "Öğrenci 7",
            "Öğrenci 8",
            "Öğrenci 9",
            "Öğrenci 10",
            "Öğrenci 11",
            "Öğrenci 12",
            "Öğrenci 13",
            "Öğrenci 14",
            "Öğrenci 15",
            "Öğrenci 16",
            "Öğrenci 17",
            "Öğrenci 18",
            "Öğrenci 19",
            "Öğrenci 20",
            "Öğrenci 21",
            "Öğrenci 22",
            "Öğrenci 23",
            "Öğrenci 24",
            "Öğrenci 25",
            "Öğrenci 26",
            "Öğrenci 27",
            "Öğrenci 28",
            "Öğrenci 29",
            "Öğrenci 30",
            "Öğrenci 31",
            "Öğrenci 32"});
            this.listBoxSinifListesi.Location = new System.Drawing.Point(28, 147);
            this.listBoxSinifListesi.Margin = new System.Windows.Forms.Padding(5);
            this.listBoxSinifListesi.Name = "listBoxSinifListesi";
            this.listBoxSinifListesi.Size = new System.Drawing.Size(223, 404);
            this.listBoxSinifListesi.TabIndex = 4;
            // 
            // listBoxGrup1
            // 
            this.listBoxGrup1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.listBoxGrup1.FormattingEnabled = true;
            this.listBoxGrup1.ItemHeight = 20;
            this.listBoxGrup1.Location = new System.Drawing.Point(261, 145);
            this.listBoxGrup1.Margin = new System.Windows.Forms.Padding(5);
            this.listBoxGrup1.Name = "listBoxGrup1";
            this.listBoxGrup1.Size = new System.Drawing.Size(207, 404);
            this.listBoxGrup1.TabIndex = 5;
            // 
            // listBoxGrup2
            // 
            this.listBoxGrup2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.listBoxGrup2.FormattingEnabled = true;
            this.listBoxGrup2.ItemHeight = 20;
            this.listBoxGrup2.Location = new System.Drawing.Point(652, 147);
            this.listBoxGrup2.Margin = new System.Windows.Forms.Padding(5);
            this.listBoxGrup2.Name = "listBoxGrup2";
            this.listBoxGrup2.Size = new System.Drawing.Size(207, 404);
            this.listBoxGrup2.TabIndex = 6;
            // 
            // buttonRastgeleAta
            // 
            this.buttonRastgeleAta.FlatAppearance.BorderSize = 2;
            this.buttonRastgeleAta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonRastgeleAta.Location = new System.Drawing.Point(28, 593);
            this.buttonRastgeleAta.Margin = new System.Windows.Forms.Padding(5);
            this.buttonRastgeleAta.Name = "buttonRastgeleAta";
            this.buttonRastgeleAta.Size = new System.Drawing.Size(207, 91);
            this.buttonRastgeleAta.TabIndex = 7;
            this.buttonRastgeleAta.Text = "RASTGELE ÖĞRENCİ ATA";
            this.buttonRastgeleAta.UseVisualStyleBackColor = true;
            this.buttonRastgeleAta.Click += new System.EventHandler(this.buttonRastgeleAta_Click);
            // 
            // buttonRastgeleGrup2
            // 
            this.buttonRastgeleGrup2.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.buttonRastgeleGrup2.FlatAppearance.BorderSize = 2;
            this.buttonRastgeleGrup2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonRastgeleGrup2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.buttonRastgeleGrup2.Location = new System.Drawing.Point(263, 593);
            this.buttonRastgeleGrup2.Margin = new System.Windows.Forms.Padding(5);
            this.buttonRastgeleGrup2.Name = "buttonRastgeleGrup2";
            this.buttonRastgeleGrup2.Size = new System.Drawing.Size(205, 91);
            this.buttonRastgeleGrup2.TabIndex = 8;
            this.buttonRastgeleGrup2.Text = "RASTGELE 2. GRUBA ÖĞRENCİ ATA";
            this.buttonRastgeleGrup2.UseVisualStyleBackColor = true;
            this.buttonRastgeleGrup2.Click += new System.EventHandler(this.buttonRastgeleGrup2_Click);
            // 
            // buttonRastgeleGrup1
            // 
            this.buttonRastgeleGrup1.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.buttonRastgeleGrup1.FlatAppearance.BorderSize = 2;
            this.buttonRastgeleGrup1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonRastgeleGrup1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.buttonRastgeleGrup1.Location = new System.Drawing.Point(652, 593);
            this.buttonRastgeleGrup1.Margin = new System.Windows.Forms.Padding(5);
            this.buttonRastgeleGrup1.Name = "buttonRastgeleGrup1";
            this.buttonRastgeleGrup1.Size = new System.Drawing.Size(207, 91);
            this.buttonRastgeleGrup1.TabIndex = 9;
            this.buttonRastgeleGrup1.Text = "RASTGELE 1. GRUBA ÖĞRENCİ ATA";
            this.buttonRastgeleGrup1.UseVisualStyleBackColor = true;
            this.buttonRastgeleGrup1.Click += new System.EventHandler(this.buttonRastgeleGrup1_Click);
            // 
            // buttonGrup2yeTasi
            // 
            this.buttonGrup2yeTasi.Location = new System.Drawing.Point(495, 232);
            this.buttonGrup2yeTasi.Margin = new System.Windows.Forms.Padding(5);
            this.buttonGrup2yeTasi.Name = "buttonGrup2yeTasi";
            this.buttonGrup2yeTasi.Size = new System.Drawing.Size(131, 57);
            this.buttonGrup2yeTasi.TabIndex = 10;
            this.buttonGrup2yeTasi.Text = ">";
            this.buttonGrup2yeTasi.UseVisualStyleBackColor = true;
            this.buttonGrup2yeTasi.Click += new System.EventHandler(this.buttonGrup2yeTasi_Click);
            // 
            // buttonGrup1eTasi
            // 
            this.buttonGrup1eTasi.Location = new System.Drawing.Point(495, 312);
            this.buttonGrup1eTasi.Margin = new System.Windows.Forms.Padding(5);
            this.buttonGrup1eTasi.Name = "buttonGrup1eTasi";
            this.buttonGrup1eTasi.Size = new System.Drawing.Size(131, 57);
            this.buttonGrup1eTasi.TabIndex = 10;
            this.buttonGrup1eTasi.Text = "<";
            this.buttonGrup1eTasi.UseVisualStyleBackColor = true;
            this.buttonGrup1eTasi.Click += new System.EventHandler(this.buttonGrup1eTasi_Click);
            // 
            // labelGrup1SayiBaslik
            // 
            this.labelGrup1SayiBaslik.AutoSize = true;
            this.labelGrup1SayiBaslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelGrup1SayiBaslik.Location = new System.Drawing.Point(240, 556);
            this.labelGrup1SayiBaslik.Name = "labelGrup1SayiBaslik";
            this.labelGrup1SayiBaslik.Size = new System.Drawing.Size(193, 20);
            this.labelGrup1SayiBaslik.TabIndex = 11;
            this.labelGrup1SayiBaslik.Text = "Gruptaki Eleman Sayısı :";
            // 
            // labelGrup1Sayisi
            // 
            this.labelGrup1Sayisi.AutoSize = true;
            this.labelGrup1Sayisi.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelGrup1Sayisi.Location = new System.Drawing.Point(439, 556);
            this.labelGrup1Sayisi.Name = "labelGrup1Sayisi";
            this.labelGrup1Sayisi.Size = new System.Drawing.Size(18, 20);
            this.labelGrup1Sayisi.TabIndex = 11;
            this.labelGrup1Sayisi.Text = "0";
            // 
            // labelGrup2SayiBaslik
            // 
            this.labelGrup2SayiBaslik.AutoSize = true;
            this.labelGrup2SayiBaslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelGrup2SayiBaslik.Location = new System.Drawing.Point(639, 556);
            this.labelGrup2SayiBaslik.Name = "labelGrup2SayiBaslik";
            this.labelGrup2SayiBaslik.Size = new System.Drawing.Size(193, 20);
            this.labelGrup2SayiBaslik.TabIndex = 11;
            this.labelGrup2SayiBaslik.Text = "Gruptaki Eleman Sayısı :";
            // 
            // labelGrup2Sayisi
            // 
            this.labelGrup2Sayisi.AutoSize = true;
            this.labelGrup2Sayisi.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelGrup2Sayisi.Location = new System.Drawing.Point(838, 556);
            this.labelGrup2Sayisi.Name = "labelGrup2Sayisi";
            this.labelGrup2Sayisi.Size = new System.Drawing.Size(18, 20);
            this.labelGrup2Sayisi.TabIndex = 11;
            this.labelGrup2Sayisi.Text = "0";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(14F, 29F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(873, 698);
            this.Controls.Add(this.labelGrup2Sayisi);
            this.Controls.Add(this.labelGrup1Sayisi);
            this.Controls.Add(this.labelGrup2SayiBaslik);
            this.Controls.Add(this.labelGrup1SayiBaslik);
            this.Controls.Add(this.buttonGrup1eTasi);
            this.Controls.Add(this.buttonGrup2yeTasi);
            this.Controls.Add(this.buttonRastgeleGrup1);
            this.Controls.Add(this.buttonRastgeleGrup2);
            this.Controls.Add(this.buttonRastgeleAta);
            this.Controls.Add(this.listBoxGrup2);
            this.Controls.Add(this.listBoxGrup1);
            this.Controls.Add(this.listBoxSinifListesi);
            this.Controls.Add(this.labelGrup2);
            this.Controls.Add(this.labelGrup1);
            this.Controls.Add(this.labelSinifListesi);
            this.Controls.Add(this.labelBaslik);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ÖĞRENCİ DAĞILIMI";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelBaslik;
        private System.Windows.Forms.Label labelSinifListesi;
        private System.Windows.Forms.Label labelGrup1;
        private System.Windows.Forms.Label labelGrup2;
        private System.Windows.Forms.ListBox listBoxSinifListesi;
        private System.Windows.Forms.ListBox listBoxGrup1;
        private System.Windows.Forms.ListBox listBoxGrup2;
        private System.Windows.Forms.Button buttonRastgeleAta;
        private System.Windows.Forms.Button buttonRastgeleGrup2;
        private System.Windows.Forms.Button buttonRastgeleGrup1;
        private System.Windows.Forms.Button buttonGrup2yeTasi;
        private System.Windows.Forms.Button buttonGrup1eTasi;
        private System.Windows.Forms.Label labelGrup1SayiBaslik;
        private System.Windows.Forms.Label labelGrup1Sayisi;
        private System.Windows.Forms.Label labelGrup2SayiBaslik;
        private System.Windows.Forms.Label labelGrup2Sayisi;
    }
}

