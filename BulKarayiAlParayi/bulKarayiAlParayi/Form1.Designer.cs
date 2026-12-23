namespace bulKarayiAlParayi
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.pictureBoxKart1 = new System.Windows.Forms.PictureBox();
            this.pictureBoxKart2 = new System.Windows.Forms.PictureBox();
            this.pictureBoxKart3 = new System.Windows.Forms.PictureBox();
            this.buttonYenile = new System.Windows.Forms.Button();
            this.buttonBaslat = new System.Windows.Forms.Button();
            this.labelSureBaslik = new System.Windows.Forms.Label();
            this.labelKalanSure = new System.Windows.Forms.Label();
            this.labelPuanBaslik = new System.Windows.Forms.Label();
            this.labelToplamPuan = new System.Windows.Forms.Label();
            this.listBoxKartlar = new System.Windows.Forms.ListBox();
            this.listBoxKarisikKartlar = new System.Windows.Forms.ListBox();
            this.timerSure = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxKart1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxKart2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxKart3)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBoxKart1
            // 
            this.pictureBoxKart1.Enabled = false;
            this.pictureBoxKart1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBoxKart1.Image")));
            this.pictureBoxKart1.Location = new System.Drawing.Point(58, 60);
            this.pictureBoxKart1.Margin = new System.Windows.Forms.Padding(5);
            this.pictureBoxKart1.Name = "pictureBoxKart1";
            this.pictureBoxKart1.Size = new System.Drawing.Size(248, 426);
            this.pictureBoxKart1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxKart1.TabIndex = 0;
            this.pictureBoxKart1.TabStop = false;
            this.pictureBoxKart1.Click += new System.EventHandler(this.pictureBoxKart1_Click);
            // 
            // pictureBoxKart2
            // 
            this.pictureBoxKart2.Enabled = false;
            this.pictureBoxKart2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBoxKart2.Image")));
            this.pictureBoxKart2.Location = new System.Drawing.Point(338, 60);
            this.pictureBoxKart2.Margin = new System.Windows.Forms.Padding(5);
            this.pictureBoxKart2.Name = "pictureBoxKart2";
            this.pictureBoxKart2.Size = new System.Drawing.Size(248, 426);
            this.pictureBoxKart2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxKart2.TabIndex = 0;
            this.pictureBoxKart2.TabStop = false;
            this.pictureBoxKart2.Click += new System.EventHandler(this.pictureBoxKart2_Click);
            // 
            // pictureBoxKart3
            // 
            this.pictureBoxKart3.Enabled = false;
            this.pictureBoxKart3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBoxKart3.Image")));
            this.pictureBoxKart3.Location = new System.Drawing.Point(618, 60);
            this.pictureBoxKart3.Margin = new System.Windows.Forms.Padding(5);
            this.pictureBoxKart3.Name = "pictureBoxKart3";
            this.pictureBoxKart3.Size = new System.Drawing.Size(248, 426);
            this.pictureBoxKart3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxKart3.TabIndex = 0;
            this.pictureBoxKart3.TabStop = false;
            this.pictureBoxKart3.Click += new System.EventHandler(this.pictureBoxKart3_Click);
            // 
            // buttonYenile
            // 
            this.buttonYenile.Enabled = false;
            this.buttonYenile.Location = new System.Drawing.Point(367, 517);
            this.buttonYenile.Margin = new System.Windows.Forms.Padding(5);
            this.buttonYenile.Name = "buttonYenile";
            this.buttonYenile.Size = new System.Drawing.Size(177, 67);
            this.buttonYenile.TabIndex = 1;
            this.buttonYenile.Text = "YENİLE";
            this.buttonYenile.UseVisualStyleBackColor = true;
            this.buttonYenile.Click += new System.EventHandler(this.buttonYenile_Click);
            // 
            // buttonBaslat
            // 
            this.buttonBaslat.Location = new System.Drawing.Point(915, 74);
            this.buttonBaslat.Margin = new System.Windows.Forms.Padding(5);
            this.buttonBaslat.Name = "buttonBaslat";
            this.buttonBaslat.Size = new System.Drawing.Size(224, 63);
            this.buttonBaslat.TabIndex = 1;
            this.buttonBaslat.Text = "BAŞLAT";
            this.buttonBaslat.UseVisualStyleBackColor = true;
            this.buttonBaslat.Click += new System.EventHandler(this.buttonBaslat_Click);
            // 
            // labelSureBaslik
            // 
            this.labelSureBaslik.AutoSize = true;
            this.labelSureBaslik.Location = new System.Drawing.Point(924, 196);
            this.labelSureBaslik.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.labelSureBaslik.Name = "labelSureBaslik";
            this.labelSureBaslik.Size = new System.Drawing.Size(143, 29);
            this.labelSureBaslik.TabIndex = 2;
            this.labelSureBaslik.Text = "Kalan Süre :";
            // 
            // labelKalanSure
            // 
            this.labelKalanSure.AutoSize = true;
            this.labelKalanSure.Location = new System.Drawing.Point(1071, 196);
            this.labelKalanSure.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.labelKalanSure.Name = "labelKalanSure";
            this.labelKalanSure.Size = new System.Drawing.Size(70, 29);
            this.labelKalanSure.TabIndex = 2;
            this.labelKalanSure.Text = "20 sn";
            // 
            // labelPuanBaslik
            // 
            this.labelPuanBaslik.AutoSize = true;
            this.labelPuanBaslik.Location = new System.Drawing.Point(924, 299);
            this.labelPuanBaslik.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.labelPuanBaslik.Name = "labelPuanBaslik";
            this.labelPuanBaslik.Size = new System.Drawing.Size(169, 29);
            this.labelPuanBaslik.TabIndex = 2;
            this.labelPuanBaslik.Text = "Toplam Puan :";
            // 
            // labelToplamPuan
            // 
            this.labelToplamPuan.AutoSize = true;
            this.labelToplamPuan.Location = new System.Drawing.Point(1099, 299);
            this.labelToplamPuan.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.labelToplamPuan.Name = "labelToplamPuan";
            this.labelToplamPuan.Size = new System.Drawing.Size(26, 29);
            this.labelToplamPuan.TabIndex = 2;
            this.labelToplamPuan.Text = "0";
            // 
            // listBoxKartlar
            // 
            this.listBoxKartlar.FormattingEnabled = true;
            this.listBoxKartlar.ItemHeight = 29;
            this.listBoxKartlar.Location = new System.Drawing.Point(915, 359);
            this.listBoxKartlar.Margin = new System.Windows.Forms.Padding(5);
            this.listBoxKartlar.Name = "listBoxKartlar";
            this.listBoxKartlar.Size = new System.Drawing.Size(116, 236);
            this.listBoxKartlar.TabIndex = 3;
            this.listBoxKartlar.Visible = false;
            // 
            // listBoxKarisikKartlar
            // 
            this.listBoxKarisikKartlar.FormattingEnabled = true;
            this.listBoxKarisikKartlar.ItemHeight = 29;
            this.listBoxKarisikKartlar.Location = new System.Drawing.Point(1044, 359);
            this.listBoxKarisikKartlar.Margin = new System.Windows.Forms.Padding(5);
            this.listBoxKarisikKartlar.Name = "listBoxKarisikKartlar";
            this.listBoxKarisikKartlar.Size = new System.Drawing.Size(116, 236);
            this.listBoxKarisikKartlar.TabIndex = 3;
            this.listBoxKarisikKartlar.Visible = false;
            // 
            // timerSure
            // 
            this.timerSure.Interval = 1000;
            this.timerSure.Tick += new System.EventHandler(this.timerSure_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(14F, 29F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1188, 627);
            this.Controls.Add(this.listBoxKarisikKartlar);
            this.Controls.Add(this.listBoxKartlar);
            this.Controls.Add(this.labelToplamPuan);
            this.Controls.Add(this.labelKalanSure);
            this.Controls.Add(this.labelPuanBaslik);
            this.Controls.Add(this.labelSureBaslik);
            this.Controls.Add(this.buttonBaslat);
            this.Controls.Add(this.buttonYenile);
            this.Controls.Add(this.pictureBoxKart3);
            this.Controls.Add(this.pictureBoxKart2);
            this.Controls.Add(this.pictureBoxKart1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Oyun";
            this.TopMost = true;
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxKart1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxKart2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxKart3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBoxKart1;
        private System.Windows.Forms.PictureBox pictureBoxKart2;
        private System.Windows.Forms.PictureBox pictureBoxKart3;
        private System.Windows.Forms.Button buttonYenile;
        private System.Windows.Forms.Button buttonBaslat;
        private System.Windows.Forms.Label labelSureBaslik;
        private System.Windows.Forms.Label labelKalanSure;
        private System.Windows.Forms.Label labelPuanBaslik;
        private System.Windows.Forms.Label labelToplamPuan;
        private System.Windows.Forms.ListBox listBoxKartlar;
        private System.Windows.Forms.ListBox listBoxKarisikKartlar;
        private System.Windows.Forms.Timer timerSure;
    }
}

